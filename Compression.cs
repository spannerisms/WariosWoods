namespace WariosWoods;

/// <summary>
/// Contains methods for compressing and decompressing data using the game's native algorithm.
/// </summary>
public static class Compression {
	internal const byte CompressionSentinel = 0xFF;
	internal const int MaxSize = 32;
	internal const int MaxExtSize = 1024;
	internal const int MaxRelativeDistance = 254;

	/// <summary>
	/// Decompresses a block of data.
	/// </summary>
	/// <param name="data">The data containing the compressed block.</param>
	/// <param name="offset">The offset into the data where the compressed block begins.</param>
	/// <returns>A new array of <see langword="bytes"/> with the decompressed data.</returns>
	public static byte[] Decompress(ReadOnlySpan<byte> data, int offset) {
		List<byte> ret = new(data.Length * 2);

		while (true) {
			byte commandbyte = data[offset++];

			if (commandbyte is CompressionSentinel) {
				break;
			}

			int size, pastRead;
			byte command = commandbyte;

			if (commandbyte >= 0xE0) { // expanded
				command <<= 3;
				command &= 0xE0;
				size = commandbyte & 0x03;
				size <<= 8;
				size |= data[offset++];
			} else { // not expanded
				command &= 0xE0;
				size = commandbyte & 0x1F;
			}

			size++;

			switch (command) {

				case 0x00: // raw data
					ret.AddRange(data.Slice(offset, size));
					offset += size;
					break;

				case 0x20: // repeating byte
					byte repbyte = data[offset++];
					ret.AddRange(Enumerable.Repeat(repbyte, size));
					break;

				case 0x40: // repeating word
					bool even = true;
					byte evenbyte = data[offset++];
					byte oddbyte = data[offset++];

					for (int i = 0; i < size; i++, even = !even) {
						ret.Add(even ? evenbyte : oddbyte);
					}

					break;

				case 0x60: // arithmetic sequence
					byte incbyte = data[offset++];

					for (int i = 0; i < size; i++, incbyte++) {
						ret.Add(incbyte);
					}

					break;

				case 0x80: // copy from past
					pastRead = data[offset++] | (data[offset++] << 8);

					for (int i = 0; i < size; i++) {
						ret.Add(ret[pastRead++]);
					}

					break;

				case 0xA0: // copy from past flipped
					pastRead = data[offset++] | (data[offset++] << 8);

					for (int i = 0; i < size; i++) {
						byte pastReadyte = ret[pastRead++];
						pastReadyte ^= 0xFF;
						ret.Add(pastReadyte);
					}

					break;

				case 0xC0: // copy from past relative
					pastRead = ret.Count - data[offset++];

					for (int i = 0; i < size; i++) {
						ret.Add(ret[pastRead++]);
					}

					break;

				case 0xE0: // copy from past flipped relative
					pastRead = ret.Count - data[offset++];

					for (int i = 0; i < size; i++) {
						byte pastReadyte = ret[pastRead++];
						pastReadyte ^= 0xFF;
						ret.Add(pastReadyte);
					}

					break;
			}
		}

		return [.. ret];

	}

	/// <summary>
	/// 
	/// </summary>
	/// <param name="data">The data to compress.</param>
	/// <returns>A new array of <see langword="bytes"/> with the compressed data.</returns>
	public static byte[] Compress(ReadOnlySpan<byte> data) {
		List<byte> retc = [];
		int len = data.Length;

		int readAt = 0;
		Block_Literals literals = new();

		while (readAt < len) {
			ICompressionBlock best = Block_ByteRepeat.FindBlockAt(data, readAt);
			ICompressionBlock test = Block_WordRepeat.FindBlockAt(data, readAt);
			if (test.RealSize > best.RealSize) {
				best = test;
			}

			test = Block_Arithmetic.FindBlockAt(data, readAt);
			if (test.RealSize > best.RealSize) {
				best = test;
			}

			Block_CopyPast pastTest = Block_CopyPast.FindBlockAt(data, readAt);
			test = pastTest.GetRelativeVersionIfBetter();
			if (test.RealSize > best.RealSize) {
				best = test;
			}

			Block_CopyPastFlipped pastFlippedTest = Block_CopyPastFlipped.FindBlockAt(data, readAt);
			test = pastFlippedTest.GetRelativeVersionIfBetter();

			if (test.RealSize > best.RealSize) {
				best = test;
			}

			if (best.RealSize < 2) {
				literals.Add(data[readAt++]);
			} else {
				literals.AddToOutput(retc);
				literals.Clear();

				best.AddToOutput(retc);

				readAt += best.Length;
			}
		}

		literals.AddToOutput(retc);

		return [.. retc, CompressionSentinel];
	}
}
