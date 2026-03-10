namespace WariosWoods;

public class Round {
	public int RoundNumber { get; }

	public Round(int roundNumber) {
		RoundNumber = roundNumber;
	}

	public byte LevelA { get; set; }
	public byte LevelB { get; set; }

	public MonsterType MonsterTypesGRWP { get; set; } = MonsterType.Squeak;

	public MonsterType MonsterTypesBYKT { get; set; } = MonsterType.Squeak;

	public byte Speed { get; set; }

	public byte Map { get; set; }

	public byte Aggro { get; set; }

	public byte Gold { get; set; }

	public byte CoinsLost { get; set; }

	public byte[] GetGameData() {
		return [
			LevelA,
			LevelB,
			(byte) (((byte) MonsterTypesGRWP << 4) | (byte) MonsterTypesBYKT),
			Speed,
			Map,
			Aggro,
			Gold
		];
	}
}
