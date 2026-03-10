global using System.Collections.Immutable;
global using System.Drawing;

using System.Runtime.CompilerServices;

namespace WariosWoods;

#nullable disable
/// <summary>
/// Encapsulates and contains functionality for reading and manipulating a stream of bytes as a Wario's Woods binary image.
/// </summary>
public partial class WoodsROM {
	public const int VanillaSize = 0x10_0000;
	/// <summary>
	/// The SHA256 hash of the vanilla ROM.
	/// </summary>
	public const string VanillaHash = "BE420715152394E0E4A25AB10931B67F92F910CFCF7793E31DFEE1C6334808E5";

	/// <summary>
	/// The 21-character ASCII name of the vanilla ROM present in its header.
	/// </summary>
	// 21 characters, space padded:   "012345678901234567890"
	public const string GoodRomName = "WARIO'S WOODS        ";

	/// <summary>
	/// The preferred filename when written to disk.
	/// </summary>
	public const string PreferredFilename = "Wario's Woods (SNES)";

	public const string RoundName = "Round Game";
	public const string VsComName = "VS COM";
	public const string Vs2P = "VS 2P";
	public const string TimeRaceName = "Time Race";
	public const string LessonName = "Lesson";

	public const string MoreLevelsAName = "Round Game";
	public const string MoreLevelsBName = "Round Game";
	public const string MoreLevelsCName = "Round Game";
	public const string MoreLevelsDName = "Round Game";

	public const int CreditsLineLength = 22;


	private static readonly Range LevelDataA = new(0x858200, 0x85C7FD);
	private static readonly Range LevelDataB = new(0x85D181, 0x85D277);
	private static readonly Range LevelDataC = new(0x85CC31, 0x85D171);
	private static readonly Range LevelDataD = new(0x85DCFF, 0x85F000);
	private static readonly Range LevelDataE = new(0x85FAAA, 0x85FFFF);

	private record LevelSet(string Name, int PointersAddress, int Count) {
		public Level[] Levels { get; } = new Level[Count];
	}


	/// <summary>
	/// The number of distinct rounds in Round Game.
	/// </summary>
	public const int NumberOfRounds = 129;

	/// <summary>
	/// Location of ROM metadata used by this library.
	/// </summary>
	public const int HackedMetaData = 0x80FF00;

	public const ushort HackedMarker = 0xBEBE;
	public const int HackedFlag = HackedMetaData + 0;

	private readonly byte[] stream = new byte[VanillaSize];

	public byte[] Stream => stream;

	public int Length => Stream.Length;

	/// <summary>
	/// Read or write a single byte at SNES lorom address <paramref name="a"/>.
	/// </summary>
	public byte this[int a] {
		get => stream[SNESToPC(a)];
		set => stream[SNESToPC(a)] = value;
	}

	private readonly LevelSet RoundGameLevels = new(RoundName, 0x858000, 256);
	private readonly LevelSet MoreLevelsA = new(MoreLevelsAName, 0x85CBDD, 42);
	private readonly LevelSet MoreLevelsB = new(MoreLevelsBName, 0x85D171, 8);
	private readonly LevelSet MoreLevelsC = new(MoreLevelsCName, 0x85C93D, 336);
	private readonly LevelSet MoreLevelsD = new(MoreLevelsDName, 0x85C7FD, 160);

	public Round[] AllRounds { get; } = new Round[NumberOfRounds];

	public Level[] AllRoundLevels => RoundGameLevels.Levels;

	public string Path { get; init; }

	public string[] CreditsLines { get; } = new string[9];

	public WoodsROM(byte[] s) {
		Array.Copy(s, stream, s.Length);

		bool vanilla = Read16(HackedFlag) is not HackedMarker;

		for (int i = 0; i < NumberOfRounds; i++) {
			int rl = Addresses.RoundData + i * 7;

			byte monsters = this[rl + 2];
			var m1 = MonsterTypes.GetTypeFromByte((byte) (monsters & 0xF)) ?? MonsterType.Squeak;
			var m2 = MonsterTypes.GetTypeFromByte((byte) (monsters >> 4)) ?? MonsterType.Squeak;
			byte coinsLost = 8;

			if (i < 99) {
				coinsLost = this[0x88B7FA + i];
			}

			AllRounds[i] = new Round(i + 1) {
				LevelA = this[rl + 0],
				LevelB = this[rl + 1],
				Speed = this[rl + 3],
				MonsterTypesGRWP = m1,
				MonsterTypesBYKT = m2,
				Map = this[rl + 4],
				Aggro = this[rl + 5],
				Gold = this[rl + 6],
				CoinsLost = coinsLost,
			};

		}

		// read every level
		ReadLevelSet(RoundGameLevels);
//		ReadLevelSet(MoreLevelsA);
//		ReadLevelSet(MoreLevelsB);
//		ReadLevelSet(MoreLevelsC);
//		ReadLevelSet(MoreLevelsD);


		for (int i = 0; i < 9; i++) {
			var line = new char[CreditsLineLength];
			for (int a = Addresses.CreditsText + i * (CreditsLineLength+1), j = 0; j < CreditsLineLength; a++, j++) {
				line[j] = (char) this[a];
			}
			CreditsLines[i] = new(line);
		}

		void ReadLevelSet(LevelSet levels) {
			int count = levels.Count;
			if (vanilla && levels == RoundGameLevels) {
				count = 252;
			}

			int lc = 0;
			int ptrtable = levels.PointersAddress;
			for (; lc < count; lc++) {
				var ret = levels.Levels[lc] = new(lc);
				int pointer = Read16(ptrtable) | 0x850000;
				ptrtable += 2;
				int rows = this[pointer++];

				for (int lrow = 11 - rows; rows > 0; rows--, lrow++) {
					for (int lcol = 0; lcol < 7; lcol++) {
						byte m = this[pointer++];
						ret[lrow, lcol].EntityType = GetTypeFromByte(m);
						ret[lrow, lcol].Color = (ObjectColor) (m & 0x7);
					}
				}
			}

			
			for (; lc < levels.Count; lc++) {
				levels.Levels[lc] = new(lc);
			}
		}

	}

	private static ObjectType GetTypeFromByte(byte b) {
		if (b is 0x01) {
			return ObjectType.Breakfast;
		}

		return (b & 0xF0) switch {
			0x10 => ObjectType.Bomb,
			0x50 => ObjectType.Diamond,
			0x90 => ObjectType.Monster,
			0xF0 => ObjectType.Fancy,
			_ => ObjectType.Nothing
		};
	}

	public const string LegalCreditsCharacters = "AaBbCcDdEeFfGgHhIiJjKkLlMmNnOoPpQqRrSsTtUuVvWwXxYyZz -.!?'\"/";
	public void CleanUpText() {
		for (int i = 0; i < CreditsLines.Length; i++) {
			var lineNew = CreditsLines[i]?.TrimEnd() ?? "";
			lineNew = new([.. lineNew.Where(LegalCreditsCharacters.Contains)]);

			CreditsLines[i] = lineNew.Length switch {
				> CreditsLineLength => lineNew[0..CreditsLineLength],
				< CreditsLineLength => lineNew.PadRight(CreditsLineLength),
				CreditsLineLength => lineNew
			};
		}
	}

	public void MakeFinalNecessaryPatches() {
		CleanUpText();
		// write credits text
		byte num = 0x81;
		int writeAt = Addresses.CreditsText;
		foreach (var line in CreditsLines) {
			foreach (var c in line) {
				this[writeAt++] = (byte) c;
			}
			this[writeAt++] = num switch {
				0x89 => 0x00,
				_ => num,
			};
			num++;
		}

		// mark as a hack
		Write16(HackedFlag, HackedMarker);


		// calculate checksum - do last
		stream[0x7FDC] = 0xFF;
		stream[0x7FDD] = 0xFF;
		stream[0x7FDE] = 0x00;
		stream[0x7FDF] = 0x00;

		ushort cksm = 0x0000;
		foreach (var b in stream) {
			cksm += b;
		}

		Write16(0x00FFDE, cksm);
		cksm ^= 0xFFFF;
		Write16(0x00FFDC, cksm);
	}

	public bool CommitChanges() {
		var backup = stream[..];

		try {
			SaveEveryLevel();
			SaveEveryRound();
			MakeFinalNecessaryPatches();
		} catch (WoodsException) {
			Array.Copy(backup, stream, stream.Length);
			throw;
		}

		return true;
	}

	/// <summary>
	/// Saves the ROM to
	/// </summary>
	public void Save() {
		Save(Path);
	}

	public void Save(string filename) {
		using var se = new FileStream(filename, FileMode.Create, FileAccess.Write);

		se.Write(stream, 0, stream.Length);
	}


	private void SaveEveryRound() {

		int writeAddr = Addresses.RoundData;

		foreach (var r in AllRounds) {
			Write8Continuous(ref writeAddr, r.GetGameData());

			if (r.RoundNumber < 100) {
				this[0x88B7FA + r.RoundNumber - 1] = r.CoinsLost;
			}
		}
	}

	private void SaveEveryLevel() {
		int cur, curend;
		int curblock = 0;

		Range[] datablocks = [
			LevelDataA,
			LevelDataB,
			LevelDataC,
			LevelDataD,
		];

		NextBlock();

		WriteLevelSet(RoundGameLevels);
//		WriteLevelSet(MoreLevelsA);
//		WriteLevelSet(MoreLevelsB);
//		WriteLevelSet(MoreLevelsC);
//		WriteLevelSet(MoreLevelsD);
		
		void WriteLevelSet(LevelSet levels) {
			int pointerAddr = levels.PointersAddress;
			foreach (var l in levels.Levels) {
				if (l is null) continue;

				var levelData = l.GetGameData();

				if (cur + levelData.Length >= curend) {
					NextBlock();
				}

				Write16iContinuous(ref pointerAddr, cur & 0xFFFF);

				Write8Continuous(ref cur, levelData);
			}
		}

		void NextBlock() {
			if (curblock >= datablocks.Length) {
				throw new WoodsException("Too much level data.");
			}

			var r = datablocks[curblock++];
			cur = r.Start.Value;
			curend = r.End.Value;
		}
	}

	/*================================================================================================*\
	 * ACCESS ROUTINES
	\*================================================================================================*/
	public Span<byte> AsSpan(int address, int count) => stream.AsSpan(SNESToPC(address), count);
	public ReadOnlySpan<byte> AsReadOnlySpan(int address, int count) => new(stream, SNESToPC(address), count);

	public void Write8(int address, params byte[] bytes) {
		var slice = stream.AsSpan(SNESToPC(address), bytes.Length);

		bytes.AsSpan().CopyTo(slice);
	}

	public void Write8(int address, ReadOnlySpan<byte> bytes) {
		var slice = stream.AsSpan(SNESToPC(address), bytes.Length);

		bytes.CopyTo(slice);
	}

	public void Write8Continuous(ref int address, params byte[] bytes) {
		var slice = stream.AsSpan(SNESToPC(address), bytes.Length);

		bytes.AsSpan().CopyTo(slice);
		address += bytes.Length;
	}

	public byte[] Read8(int address, int count) {
		int addr = SNESToPC(address);

		return stream[addr..(addr + count)];
	}

	public void Write16(int address, params ushort[] words) {
		int addr = SNESToPC(address);
		foreach (var s in words) {
			stream[addr++] = (byte) s;
			stream[addr++] = (byte) (s >> 8);
		}
	}

	public void Write16Continuous(ref int address, params ushort[] words) {
		int a = SNESToPC(address);
		foreach (var s in words) {
			stream[a++] = (byte) s;
			stream[a++] = (byte) (s >> 8);
		}
		address += 2 * words.Length;
	}

	public void Write16i(int address, params int[] words) {
		int addr = SNESToPC(address);
		foreach (var s in words) {
			stream[addr++] = (byte) s;
			stream[addr++] = (byte) (s >> 8);
		}
	}

	public void Write16iContinuous(ref int address, params int[] words) {
		int addr = SNESToPC(address);
		foreach (var s in words) {
			stream[addr++] = (byte) s;
			stream[addr++] = (byte) (s >> 8);
		}
		address += 2 * words.Length;
	}

	public ushort Read16(int address) {
		int a = SNESToPC(address);
		return (ushort) (stream[a] | stream[a + 1] << 8);
	}

	public ushort[] Read16(int address, int count) {
		ushort[] ret = new ushort[count];
		for (int a = SNESToPC(address), i = 0; i < count; a += 2, i++) {
			ret[i] = (ushort) (stream[a] | stream[a + 1] << 8);
		}
		return ret;
	}

	public void Write24(int address, params int[] longs) {
		int addr = SNESToPC(address);
		foreach (int s in longs) {
			stream[addr++] = (byte) s;
			stream[addr++] = (byte) (s >> 8);
			stream[addr++] = (byte) (s >> 16);
		}
	}

	public int[] Read24(int address, int count) {
		int[] ret = new int[count];
		for (int a = SNESToPC(address), i = 0; i < count; a += 3, i++) {
			ret[i] = Stream[a] | Stream[a + 1] << 8 | Stream[a + 2] << 16;
		}
		return ret;
	}

	public void Write32(int address, params uint[] dlongs) {
		int addr = SNESToPC(address);
		foreach (uint s in dlongs) {
			stream[addr++] = (byte) s;
			stream[addr++] = (byte) (s >> 8);
			stream[addr++] = (byte) (s >> 16);
			stream[addr++] = (byte) (s >> 24);
		}
	}

	public uint[] Read32(int address, int count) {
		uint[] ret = new uint[count];
		for (int a = SNESToPC(address), i = 0; i < count; a += 4, i++) {
			ret[i] = (uint) (stream[a] | stream[a + 1] << 8 |
				stream[a + 2] << 16 | stream[a + 2] << 24);
		}
		return ret;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static int SNESToPC(int a) {
		if ((a & 0xFFFF) < 0x8000) {
			throw new ArgumentOutOfRangeException(nameof(a), "Illegal ROM address");
		}

		return a & 0x7FFF | (a & 0x7F0000) >> 1;
	}

	public byte[] Decompress(int address) => Compression.Decompress(stream, SNESToPC(address));

	public static WoodsROMValidity TestIfVanilla(byte[] rom) {
		WoodsROMValidity validity = WoodsROMValidity.AllGood;

		if (rom.Length is not VanillaSize) {
			validity |= WoodsROMValidity.BadSize;
		}

		if (rom.Length < 0x8000) {
			validity |= WoodsROMValidity.NotEvenWoods;
		} else {
			var romName = new ArraySegment<byte>(rom, 0x7FC0, 21).Select(b => (char) b);

			string rname = string.Concat(romName);

			if (rname is not GoodRomName) {
				validity |= WoodsROMValidity.NotEvenWoods;
			}
		}

		byte[] hashSequence = System.Security.Cryptography.SHA256.HashData(rom);

		string check = string.Concat(hashSequence.Select(d => $"{d:X2}"));

		if (check is not VanillaHash) {
			validity |= WoodsROMValidity.BadHash;
		}

		return validity;
	}
}
