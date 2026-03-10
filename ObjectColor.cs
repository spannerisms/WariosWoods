namespace WariosWoods;

public enum ObjectColor : byte {
	Green = 0x00,
	Red = 0x01,
	White = 0x02,
	Pink = 0x03,
	Blue = 0x04,
	Yellow = 0x05,
	Black = 0x06,
	Azure = 0x07,
}

public static class ObjectColors {
	private const int FullAlpha = unchecked((int) 0xFF000000);
	public static ObjectColor? GetColorFromName(string name) => (name.ToLower()) switch {
		"green" => ObjectColor.Green,
		"red" => ObjectColor.Red,
		"white" => ObjectColor.White,
		"pink" => ObjectColor.Pink,
		"blue" => ObjectColor.Blue,
		"yellow" => ObjectColor.Yellow,
		"black" => ObjectColor.Black,
		"azure" => ObjectColor.Azure,
		"any" => null,
		_ => null
	};

	public static readonly int GreenRGB = 0x42CE00;
	public static readonly int RedRGB = 0xFF3129;
	public static readonly int WhiteRGB = 0xF0F0F0;
	public static readonly int PinkRGB = 0xFF84FF;
	public static readonly int BlueRGB = 0x0084FF;
	public static readonly int YellowRGB = 0xF0F020;
	public static readonly int BlackRGB = 0x848484;
	public static readonly int AzureRGB = 0x42D6F8;

	public static readonly Color GreenColor = Color.FromArgb(FullAlpha | GreenRGB);
	public static readonly Color RedColor = Color.FromArgb(FullAlpha | RedRGB);
	public static readonly Color WhiteColor = Color.FromArgb(FullAlpha | WhiteRGB);
	public static readonly Color PinkColor = Color.FromArgb(FullAlpha | PinkRGB);
	public static readonly Color BlueColor = Color.FromArgb(FullAlpha | BlueRGB);
	public static readonly Color YellowColor = Color.FromArgb(FullAlpha | YellowRGB);
	public static readonly Color BlackColor = Color.FromArgb(FullAlpha | BlackRGB);
	public static readonly Color AzureColor = Color.FromArgb(FullAlpha | AzureRGB);

	public static Color ToColor(this ObjectColor color) => color switch {
		ObjectColor.Green => GreenColor,
		ObjectColor.Red => RedColor,
		ObjectColor.White => WhiteColor,
		ObjectColor.Pink => PinkColor,
		ObjectColor.Blue => BlueColor,
		ObjectColor.Yellow => YellowColor,
		ObjectColor.Black => BlackColor,
		ObjectColor.Azure => AzureColor,
		_ => Color.Transparent,
	};
}
