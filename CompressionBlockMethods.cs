namespace WariosWoods;

internal interface ICompressionBlock {
	public abstract int PayloadSize { get; }
	public abstract byte HeaderByte { get; }
	public abstract byte ExtendedHeaderByte { get; }

	public int RealSize => Length - PayloadSize;
	public int Length { get; }

	public abstract void AddToOutput(List<byte> list);
}

internal static class CompressionBlockMethods {
	public static int AddNextHeaderToList(this ICompressionBlock cblock, ref int remaining, List<byte> list) {
		int size = remaining >= Compression.MaxExtSize ? Compression.MaxExtSize : remaining;

		remaining -= size;

		if (size-- > Compression.MaxSize) {
			byte sizeL = (byte) (size >> 8);
			sizeL |= cblock.ExtendedHeaderByte;
			list.Add(sizeL);
			list.Add((byte) size);
		} else {
			list.Add((byte) (cblock.HeaderByte | size));
		}

		return size + 1;
	}
}

internal class Block_Literals : ICompressionBlock {
	public int PayloadSize => _values.Count;
	public byte HeaderByte => 0x00;
	public byte ExtendedHeaderByte => 0xE0;
	public int Length => _values.Count;

	private readonly List<byte> _values = [];
	public List<byte> Values => _values;

	public void Add(byte b) {
		_values.Add(b);
	}

	public void Clear() {
		_values.Clear();
	}

	public void AddToOutput(List<byte> list) {
		int remaining = _values.Count;
		int backrem = 0;

		while (remaining > 0) {
			int sizeAdd = this.AddNextHeaderToList(ref remaining, list);
			list.AddRange(_values.GetRange(backrem, sizeAdd));

			backrem += sizeAdd;
		}
	}
}

internal readonly struct Block_ByteRepeat(int length, byte value) : ICompressionBlock {
	public int PayloadSize => 1;
	public byte HeaderByte => 0x20;
	public byte ExtendedHeaderByte => 0xE4;
	private readonly int _length = length;
	public int Length => _length;

	public readonly byte Value = value;

	public static Block_ByteRepeat FindBlockAt(ReadOnlySpan<byte> data, int offset) {
		int len = data.Length;
		byte btest = data[offset];
		int start = offset;
		for (; offset < len; offset++) {
			if (btest != data[offset]) break;
		}

		return new(length: offset - start, value: btest);
	}

	public void AddToOutput(List<byte> list) {
		int remaining = _length;

		while (remaining > 0) {
			this.AddNextHeaderToList(ref remaining, list);

			list.Add(Value);
		}
	}
}

internal readonly struct Block_WordRepeat(int length, byte low, byte high) : ICompressionBlock {
	public int PayloadSize => 2;
	public byte HeaderByte => 0x40;
	public byte ExtendedHeaderByte => 0xE8;
	private readonly int _length = length;
	public int Length => _length;

	public readonly byte Low = low;
	public readonly byte High = high;

	public static Block_WordRepeat FindBlockAt(ReadOnlySpan<byte> data, int offset) {
		int len = data.Length;
		int start = offset;

		if (offset == (len - 1)) {
			return new(length: -9999, low: 0x00, high: 0x00);
		}

		byte wtestl = data[offset+0];
		byte wtesth = data[offset+1];
		bool parity = false;

		for (; offset < len; offset++, parity = !parity) {
			byte test = parity ? wtesth : wtestl;

			if (test != data[offset]) break;
		}

		return new(length: offset - start, low: wtestl, high: wtesth);
	}

	public void AddToOutput(List<byte> list) {
		int remaining = _length;

		while (remaining > 0) {
			this.AddNextHeaderToList(ref remaining, list);

			list.Add(Low);
			list.Add(High);
		}
	}
}

internal readonly struct Block_Arithmetic(int length, byte startvalue) : ICompressionBlock {
	public int PayloadSize => 1;
	public byte HeaderByte => 0x60;
	public byte ExtendedHeaderByte => 0xEC;
	private readonly int _length = length;
	public int Length => _length;
	public readonly byte StartValue = startvalue;

	public static Block_Arithmetic FindBlockAt(ReadOnlySpan<byte> data, int offset) {
		int len = data.Length;

		byte atest = data[offset];
		byte a0 = atest;

		int start = offset;

		for (; offset < len; offset++) {
			if (atest != data[offset]) break;
			atest++;
		}

		return new(length: offset - start, startvalue: a0);
	}

	public void AddToOutput(List<byte> list) {
		int remaining = _length;

		while (remaining > 0) {
			this.AddNextHeaderToList(ref remaining, list);

			list.Add(StartValue);
		}
	}

}

internal readonly struct Block_CopyPast(int length, int source, int dest) : ICompressionBlock {
	public int PayloadSize => 2;
	public byte HeaderByte => 0x80;
	public byte ExtendedHeaderByte => 0xF0;
	private readonly int _length = length;
	public int Length => _length;

	public readonly int DestinationAddress = dest;
	public readonly int SourceAddress = source;
	public int Distance => DestinationAddress - SourceAddress;

	public static Block_CopyPast FindBlockAt(ReadOnlySpan<byte> data, int offset) {
		int bestMatchStart = -99;

		int bestSize = -99;

		int dataLength = data.Length;


		// define a maximum search length
		int maxLength = dataLength - offset;

		if (maxLength > Compression.MaxExtSize) {
			maxLength = Compression.MaxExtSize;
		}

		for (int searchStart = 0; searchStart < offset; searchStart++) {
			int runOffset = offset;

			int searchOffset = searchStart;

			int maxDistance = offset - searchStart;

			if (maxDistance > maxLength) {
				maxDistance = maxLength;
			}

			int searchEnd = searchStart + maxDistance;

			for (; searchOffset < searchEnd; searchOffset++, runOffset++) {
				if (data[searchOffset] != data[runOffset]) {
					break;
				}
			}

			int thisLength = searchOffset - searchStart;

			if (thisLength >= bestSize) { // greater than or equal to optimize for relative version
				bestSize = thisLength;
				bestMatchStart = searchStart;

				if (thisLength >= Compression.MaxExtSize) { // we don't need to search anymore
					break;
				}
			}
		}

		return new(length: bestSize, source: bestMatchStart, dest: offset);
	}

	public ICompressionBlock GetRelativeVersionIfBetter() {
		if (Distance < Compression.MaxRelativeDistance) {
			return new Block_CopyPastRelative(length: _length, distance: (byte) Distance);
		} else {
			return this;
		}
	}

	public void AddToOutput(List<byte> list) {
		int remaining = _length;
		this.AddNextHeaderToList(ref remaining, list);

		list.Add((byte) SourceAddress);
		list.Add((byte) (SourceAddress >> 8));
	}

}

internal readonly struct Block_CopyPastFlipped(int length, int source, int dest) : ICompressionBlock {
	public int PayloadSize => 2;
	public byte HeaderByte => 0xA0;
	public byte ExtendedHeaderByte => 0xF8;
	private readonly int _length = length;
	public int Length => _length;

	public readonly int DestinationAddress = dest;
	public readonly int SourceAddress = source;
	public int Distance => DestinationAddress - SourceAddress;


	public static Block_CopyPastFlipped FindBlockAt(ReadOnlySpan<byte> data, int offset) {
		int bestMatchStart = -99;

		int bestSize = -99;

		int dataLength = data.Length;


		// define a maximum search length
		int maxLength = dataLength - offset;

		if (maxLength > Compression.MaxExtSize) {
			maxLength = Compression.MaxExtSize;
		}

		for (int searchStart = 0; searchStart < offset; searchStart++) {
			int runOffset = offset;

			int searchOffset = searchStart;

			int maxDistance = offset - searchStart;

			if (maxDistance > maxLength) {
				maxDistance = maxLength;
			}

			int searchEnd = searchStart + maxDistance;

			for (; searchOffset < searchEnd; searchOffset++, runOffset++) {
				if ((data[searchOffset] ^ data[runOffset]) != 0xFF) {
					break;
				}
			}

			int thisLength = searchOffset - searchStart;

			if (thisLength >= bestSize) { // greater than or equal to optimize for relative version
				bestSize = thisLength;
				bestMatchStart = searchStart;

				if (thisLength >= Compression.MaxExtSize) { // we don't need to search anymore
					break;
				}
			}
		}

		return new(length: bestSize, source: bestMatchStart, dest: offset);
	}

	public ICompressionBlock GetRelativeVersionIfBetter() {
		// the unextended size token for this command would be 0xE0, but that's the identifier for extended sizes
		// so this command can't actually be used unless you have a big size
		
		if (Distance < Compression.MaxRelativeDistance && _length > Compression.MaxSize) {
			return new Block_CopyPastFlippedRelative(length: _length, distance: (byte) Distance);
		} else {
			return this;
		}
	}
	public void AddToOutput(List<byte> list) {
		int remaining = _length;
		this.AddNextHeaderToList(ref remaining, list);

		list.Add((byte) SourceAddress);
		list.Add((byte) (SourceAddress >> 8));
	}
}

internal readonly struct Block_CopyPastRelative(int length, byte distance) : ICompressionBlock {
	public int PayloadSize => 1;
	public byte HeaderByte => 0xC0;
	public byte ExtendedHeaderByte => 0xF8;
	private readonly int _length = length;
	public int Length => _length;
	public readonly byte Distance = distance;
	public void AddToOutput(List<byte> list) {
		int remaining = _length;
		this.AddNextHeaderToList(ref remaining, list);

		list.Add(Distance);
	}
}

internal readonly struct Block_CopyPastFlippedRelative(int length, byte distance) : ICompressionBlock {
	public int PayloadSize => 1;
	/// <summary>
	/// This header byte is technically impossible to use and should be avoided during compression.
	/// </summary>
	[Obsolete("This command should never be used with the short size command.")]
	public byte HeaderByte => 0xE0;
	public byte ExtendedHeaderByte => 0xFC;
	private readonly int _length = length;
	public int Length => _length;
	public readonly byte Distance = distance;

	public void AddToOutput(List<byte> list) {
		// this can never be used with the normal header
		int size = _length - 1;
		byte sizeL = (byte) (size >> 8);
		sizeL |= ExtendedHeaderByte;
		list.Add(sizeL);
		list.Add((byte) size);
		list.Add(Distance);
	}
}