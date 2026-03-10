namespace WariosWoods;

[Flags]
public enum WoodsROMValidity {
	AllGood = 0,
	BadSize = 1,
	BadHash = 2,
	NotEvenWoods = 4,
}
