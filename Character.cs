namespace WariosWoods;

/// <summary>
/// Encapsulates data pertaining to the puzzle participants.
/// </summary>
public class Character {
	public string Name { get; }

	/// <summary>
	/// Gets the vanilla location of this character's compressed graphics data.
	/// </summary>
	public int GraphicsPointer { get; }
	
	public readonly int[] _palette;

	/// <summary>
	/// Returns a new read-only span containing the 15-bit colors for this character's palette.
	/// <para>
	/// Note that this does not include the white at the beginning of the palette,
	/// as it is not part of the ROM data.
	/// </para>
	/// </summary>
	public ReadOnlySpan<int> Palette => new(_palette);

	private Character(string name, int gfxptr, int[] pal) {
		Name = name;
		GraphicsPointer = gfxptr;
		_palette = pal;
	}

	public override string ToString() => Name;

	/// <summary>
	/// Contains a list starting Toad followed by every VS COM character in the order in which they are challenged.
	/// </summary>
	public static ImmutableArray<Character> ListOf { get; }
	static Character() {
		ListOf = [Toad, Katsini, Galrog, HarleyQ, SamSpook, Sven, Parrotor, MssrBoo, Aqualea, Razor, TadRock, Thak, Lizardon, Sarissa, Mangylox, Dedar, Carlton, HarryH, Wario];
	}


	/// <summary>
	/// Toad
	/// </summary>
	public static readonly Character Toad = new ("Toad", gfxptr: 0x96BD74,
			pal: [0x7E54, 0x4E7F, 0x1995, 0x001F, 0x7E20, 0x0009]);

	/// <summary>
	/// Katsini
	/// </summary>
	public static readonly Character Katsini = new ("Katsini", gfxptr: 0x97F3B8,
			pal: [0x7D95, 0x3DA5, 0x001F, 0x0012, 0x03FF, 0x2104]);

	/// <summary>
	/// Galrog
	/// </summary>
	public static readonly Character Galrog = new ("Galrog", gfxptr: 0x9886F1,
			pal: [0x4E76, 0x39D0, 0x210A, 0x737F, 0x7FFC, 0x14A7]);

	/// <summary>
	/// HarleyQ
	/// </summary>
	public static readonly Character HarleyQ = new ("Harley Q", gfxptr: 0x989ADF,
			pal: [0x7E53, 0x281F, 0x47E4, 0x03FF, 0x3CC7, 0x016B]);

	/// <summary>
	/// SamSpook
	/// </summary>
	public static readonly Character SamSpook = new ("SamSpook", gfxptr: 0x98AE0A,
			pal: [0x2BF4, 0x023F, 0x5520, 0x7DC0, 0x162B, 0x30C0]);

	/// <summary>
	/// Sven
	/// </summary>
	public static readonly Character Sven = new ("Sven", gfxptr: 0x98C147,
			pal: [0x192C, 0x101F, 0x0ABF, 0x7F76, 0x01D6, 0x0009]);

	/// <summary>
	/// Parrotor
	/// </summary>
	public static readonly Character Parrotor = new ("Parrotor", gfxptr: 0x98D4B5,
			pal: [0x7E5F, 0x241F, 0x13ED, 0x0268, 0x2547, 0x0009]);

	/// <summary>
	/// MssrBoo
	/// </summary>
	public static readonly Character MssrBoo = new ("Mssr Boo", gfxptr: 0x98EAB1,
			pal: [0x60EA, 0x001F, 0x7F15, 0x7DF0, 0x0000, 0x0016]);

	/// <summary>
	/// Aqualea
	/// </summary>
	public static readonly Character Aqualea = new ("Aqualea", gfxptr: 0x98FCD6,
			pal: [0x7C1F, 0x4E7F, 0x1995, 0x7E20, 0x4010, 0x2104]);

	/// <summary>
	/// Razor
	/// </summary>
	public static readonly Character Razor = new ("Razor", gfxptr: 0x99903F,
			pal: [0x7FF1, 0x281F, 0x2944, 0x5EE6, 0x34D7, 0x0009]);

	/// <summary>
	/// TadRock
	/// </summary>
	public static readonly Character TadRock = new ("Tad Rock", gfxptr: 0x99A368,
			pal: [0x4FE0, 0x37FF, 0x2A80, 0x7DD6, 0x0275, 0x0015]);

	/// <summary>
	/// Thak
	/// </summary>
	public static readonly Character Thak = new ("Thak", gfxptr: 0x99B7DD,
			pal: [0x7F2E, 0x7D83, 0x7E69, 0x0D51, 0x1A5F, 0x4C00]);

	/// <summary>
	/// Lizardon
	/// </summary>
	public static readonly Character Lizardon = new ("Lizardon", gfxptr: 0x99CCEC,
			pal: [0x7D96, 0x03FF, 0x7131, 0x5E10, 0x608B, 0x0165]);

	/// <summary>
	/// Sarissa the lady.
	/// <para>
	/// And "Ladies first" isn't just a polite remark.
	/// </para>
	/// </summary>
	public static readonly Character Sarissa = new ("Sarissa", gfxptr: 0x99DF9A,
			pal: [0x4F03, 0x2C1F, 0x7D2B, 0x5B9F, 0x3203, 0x4444]);

	/// <summary>
	/// Mangylox
	/// </summary>
	public static readonly Character Mangylox = new ("Mangylox", gfxptr: 0x99F220,
			pal: [0x015F, 0x033F, 0x03FF, 0x00BF, 0x63E0, 0x004B]);

	/// <summary>
	/// Dedar
	/// </summary>
	public static readonly Character Dedar = new ("Dedar", gfxptr: 0x9A854C,
			pal: [0x4385, 0x18FF, 0x2660, 0x0017, 0x03FF, 0x0009]);

	/// <summary>
	/// Carlton
	/// </summary>
	public static readonly Character Carlton = new ("Carlton", gfxptr: 0x9A96E3,
			pal: [0x5A30, 0x7E1F, 0x3569, 0x7B16, 0x3506, 0x0009]);

	/// <summary>
	/// HarryH
	/// </summary>
	public static readonly Character HarryH = new ("Harry H", gfxptr: 0x9AAAF9,
			pal: [0x431F, 0x001F, 0x29D5, 0x55EE, 0x7C00, 0x0009]);

	/// <summary>
	/// Wario
	/// </summary>
	public static readonly Character Wario = new ("Wario", gfxptr: 0x9ABE4D,
			pal: [0x7ED6, 0x631F, 0x3D98, 0x401F, 0x229F, 0x08EC]);
}
