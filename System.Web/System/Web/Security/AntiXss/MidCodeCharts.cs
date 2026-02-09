using System;

namespace System.Web.Security.AntiXss
{
	// Token: 0x02000614 RID: 1556
	[Flags]
	public enum MidCodeCharts : long
	{
		// Token: 0x040029DD RID: 10717
		None = 0L,
		// Token: 0x040029DE RID: 10718
		GreekExtended = 1L,
		// Token: 0x040029DF RID: 10719
		GeneralPunctuation = 2L,
		// Token: 0x040029E0 RID: 10720
		SuperscriptsAndSubscripts = 4L,
		// Token: 0x040029E1 RID: 10721
		CurrencySymbols = 8L,
		// Token: 0x040029E2 RID: 10722
		CombiningDiacriticalMarksForSymbols = 16L,
		// Token: 0x040029E3 RID: 10723
		LetterlikeSymbols = 32L,
		// Token: 0x040029E4 RID: 10724
		NumberForms = 64L,
		// Token: 0x040029E5 RID: 10725
		Arrows = 128L,
		// Token: 0x040029E6 RID: 10726
		MathematicalOperators = 256L,
		// Token: 0x040029E7 RID: 10727
		MiscellaneousTechnical = 512L,
		// Token: 0x040029E8 RID: 10728
		ControlPictures = 1024L,
		// Token: 0x040029E9 RID: 10729
		OpticalCharacterRecognition = 2048L,
		// Token: 0x040029EA RID: 10730
		EnclosedAlphanumerics = 4096L,
		// Token: 0x040029EB RID: 10731
		BoxDrawing = 8192L,
		// Token: 0x040029EC RID: 10732
		BlockElements = 16384L,
		// Token: 0x040029ED RID: 10733
		GeometricShapes = 32768L,
		// Token: 0x040029EE RID: 10734
		MiscellaneousSymbols = 65536L,
		// Token: 0x040029EF RID: 10735
		Dingbats = 131072L,
		// Token: 0x040029F0 RID: 10736
		MiscellaneousMathematicalSymbolsA = 262144L,
		// Token: 0x040029F1 RID: 10737
		SupplementalArrowsA = 524288L,
		// Token: 0x040029F2 RID: 10738
		BraillePatterns = 1048576L,
		// Token: 0x040029F3 RID: 10739
		SupplementalArrowsB = 2097152L,
		// Token: 0x040029F4 RID: 10740
		MiscellaneousMathematicalSymbolsB = 4194304L,
		// Token: 0x040029F5 RID: 10741
		SupplementalMathematicalOperators = 8388608L,
		// Token: 0x040029F6 RID: 10742
		MiscellaneousSymbolsAndArrows = 16777216L,
		// Token: 0x040029F7 RID: 10743
		Glagolitic = 33554432L,
		// Token: 0x040029F8 RID: 10744
		LatinExtendedC = 67108864L,
		// Token: 0x040029F9 RID: 10745
		Coptic = 134217728L,
		// Token: 0x040029FA RID: 10746
		GeorgianSupplement = 268435456L,
		// Token: 0x040029FB RID: 10747
		Tifinagh = 536870912L,
		// Token: 0x040029FC RID: 10748
		EthiopicExtended = 16384L
	}
}
