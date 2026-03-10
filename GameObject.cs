namespace WariosWoods;

public class GameObject {
	public ObjectType EntityType { get; set; } = ObjectType.Nothing;

	public ObjectColor Color { get; set; } = ObjectColor.Green;

	public int Row { get; init; }
	public int Column { get; init; }

	public override string ToString() => EntityType switch {
		ObjectType.Nothing => "Empty",
		ObjectType.Breakfast => "Random Breakfast",
		_ => $"{Color} {EntityType}"
	};

	public byte GetDataByte() => EntityType switch {
		ObjectType.Nothing => 0x00,
		ObjectType.Breakfast => 0x01,
		_ => (byte) ((byte) EntityType | (byte) Color),
	};
}
