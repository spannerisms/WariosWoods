namespace WariosWoods;

/// <summary>
/// Contains constants and collections of important SNES addresses in Wario's Woods.
/// </summary>
public static class Addresses {

	public const int RNGTable = 0x83B138;

	/// <summary>
	/// The address of the main gameplay graphics containing Toad and other gameplay elements.
	/// <para>
	/// This is a compressed block of data with a length of 0x16CE bytes.
	/// </para>
	/// </summary>
	public const int PlayerGraphics = 0x96BD74;

	/// <summary>
	/// The address of the overworld sprites used by the Round Game intermission.
	/// <para>
	/// This is a compressed block of data with a length of 0x06F9 bytes.
	/// </para>
	/// </summary>
	public const int RoundOverworldSprites = 0x9DDAEE;

	/// <summary>
	/// The address of the beginning of the round data pointers, with entries up to round 129 (1-based indexing).
	/// </summary>
	public const int RoundDataPointers = 0x85F28F;

	/// <summary>
	/// The address of the round game data, each round consisting of 7 bytes. This block thus amounts to a total of 0x387 bytes.
	/// </summary>
	public const int RoundData = 0x85F391;

	/// <summary>
	/// The ASCII-encoded text used at the end of the Round Game mode. This block is 207 bytes in length.
	/// </summary>
	public const int CreditsText = 0x83D500;

	public const int RoundOverworldPlayerPalette = 0x84942B;
	public const int PlayerPalette = 0x8482EF;

	private static readonly int[] _green_palette_addresses = [0x84826F, 0x84836F, 0x84868B, 0x84878B];
	private static readonly int[] _blue_palette_addresses = [0x84827D, 0x84837D, 0x848699, 0x848799];
	private static readonly int[] _red_palette_addresses = [0x84828F, 0x84838F, 0x8486AB, 0x8487AB];
	private static readonly int[] _yellow_palette_addresses = [0x84829D, 0x84839D, 0x8486B9, 0x8487B9];
	private static readonly int[] _white_palette_addresses = [0x8482AF, 0x8483AF, 0x8486CB, 0x8487CB];
	private static readonly int[] _black_palette_addresses = [0x8482BD, 0x8483BD, 0x8486D9, 0x8487D9];
	private static readonly int[] _pink_palette_addresses = [0x8482CF, 0x8483CF, 0x8486EB, 0x8487EB];
	private static readonly int[] _azure_palette_addresses = [0x8482DD, 0x8483DD, 0x8486F9, 0x8487F9];

	/// <summary>
	/// Returns a new read-only span containing the addresses of every location of the green game object palette.
	/// </summary>
	public static ReadOnlySpan<int> GreenPaletteAddresses => new(_green_palette_addresses);

	/// <summary>
	/// Returns a new read-only span containing the addresses of every location of the blue game object palette.
	/// </summary>
	public static ReadOnlySpan<int> BluePaletteAddresses => new(_blue_palette_addresses);

	/// <summary>
	/// Returns a new read-only span containing the addresses of every location of the red game object palette.
	/// </summary>
	public static ReadOnlySpan<int> RedPaletteAddresses => new(_red_palette_addresses);

	/// <summary>
	/// Returns a new read-only span containing the addresses of every location of the yellow game object palette.
	/// </summary>
	public static ReadOnlySpan<int> YellowPaletteAddresses => new(_yellow_palette_addresses);

	/// <summary>
	/// Returns a new read-only span containing the addresses of every location of the white game object palette.
	/// </summary>
	public static ReadOnlySpan<int> WhitePaletteAddresses => new(_white_palette_addresses);

	/// <summary>
	/// Returns a new read-only span containing the addresses of every location of the black game object palette.
	/// </summary>
	public static ReadOnlySpan<int> BlackPaletteAddresses => new(_black_palette_addresses);

	/// <summary>
	/// Returns a new read-only span containing the addresses of every location of the pink game object palette.
	/// </summary>
	public static ReadOnlySpan<int> PinkPaletteAddresses => new(_pink_palette_addresses);

	/// <summary>
	/// Returns a new read-only span containing the addresses of every location of the azure game object palette.
	/// </summary>
	public static ReadOnlySpan<int> AzurePaletteAddresses => new(_azure_palette_addresses);
}
