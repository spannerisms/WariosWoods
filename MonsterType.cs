namespace WariosWoods;

public enum MonsterType : byte {
	Squeak = 0x00,
	Spud = 0x01,
	Fuzz = 0x02,
	Beaker = 0x03,
	Scram = 0x04,
	Dovo = 0x05,
	Spook = 0x06,
}

public class MonsterTypes {
	public static MonsterType? GetTypeFromByte(byte b) => (b & 0xF) switch {
		>= 0 and <= 6 => (MonsterType) b,
		_ => null,
	};
}
