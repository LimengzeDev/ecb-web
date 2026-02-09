using System;
using System.Collections;
using System.Linq;

namespace System.Web.Security.AntiXss.CodeCharts
{
	// Token: 0x02000622 RID: 1570
	internal static class UpperMiddle
	{
		// Token: 0x06004EA1 RID: 20129 RVA: 0x00110E20 File Offset: 0x0010F020
		public static bool IsFlagSet(UpperMidCodeCharts flags, UpperMidCodeCharts flagToCheck)
		{
			return (flags & flagToCheck) > UpperMidCodeCharts.None;
		}

		// Token: 0x06004EA2 RID: 20130 RVA: 0x00111CBD File Offset: 0x0010FEBD
		public static IEnumerable CyrillicExtendedA()
		{
			return CodeChartHelper.GetRange(11744, 11775);
		}

		// Token: 0x06004EA3 RID: 20131 RVA: 0x00111CCE File Offset: 0x0010FECE
		public static IEnumerable SupplementalPunctuation()
		{
			return CodeChartHelper.GetRange(11776, 11825);
		}

		// Token: 0x06004EA4 RID: 20132 RVA: 0x00111CDF File Offset: 0x0010FEDF
		public static IEnumerable CjkRadicalsSupplement()
		{
			return CodeChartHelper.GetRange(11904, 12019, (int i) => i == 11930);
		}

		// Token: 0x06004EA5 RID: 20133 RVA: 0x00111D0F File Offset: 0x0010FF0F
		public static IEnumerable KangxiRadicals()
		{
			return CodeChartHelper.GetRange(12032, 12245);
		}

		// Token: 0x06004EA6 RID: 20134 RVA: 0x00111D20 File Offset: 0x0010FF20
		public static IEnumerable IdeographicDescriptionCharacters()
		{
			return CodeChartHelper.GetRange(12272, 12283);
		}

		// Token: 0x06004EA7 RID: 20135 RVA: 0x00111D31 File Offset: 0x0010FF31
		public static IEnumerable CjkSymbolsAndPunctuation()
		{
			return CodeChartHelper.GetRange(12288, 12351);
		}

		// Token: 0x06004EA8 RID: 20136 RVA: 0x00111D42 File Offset: 0x0010FF42
		public static IEnumerable Hiragana()
		{
			return CodeChartHelper.GetRange(12353, 12447, (int i) => i == 12439 || i == 12440);
		}

		// Token: 0x06004EA9 RID: 20137 RVA: 0x00111D72 File Offset: 0x0010FF72
		public static IEnumerable Katakana()
		{
			return CodeChartHelper.GetRange(12448, 12543);
		}

		// Token: 0x06004EAA RID: 20138 RVA: 0x00111D83 File Offset: 0x0010FF83
		public static IEnumerable Bopomofo()
		{
			return CodeChartHelper.GetRange(12549, 12589);
		}

		// Token: 0x06004EAB RID: 20139 RVA: 0x00111D94 File Offset: 0x0010FF94
		public static IEnumerable HangulCompatibilityJamo()
		{
			return CodeChartHelper.GetRange(12593, 12686);
		}

		// Token: 0x06004EAC RID: 20140 RVA: 0x00111DA5 File Offset: 0x0010FFA5
		public static IEnumerable Kanbun()
		{
			return CodeChartHelper.GetRange(12688, 12703);
		}

		// Token: 0x06004EAD RID: 20141 RVA: 0x00111DB6 File Offset: 0x0010FFB6
		public static IEnumerable BopomofoExtended()
		{
			return CodeChartHelper.GetRange(12704, 12727);
		}

		// Token: 0x06004EAE RID: 20142 RVA: 0x00111DC7 File Offset: 0x0010FFC7
		public static IEnumerable CjkStrokes()
		{
			return CodeChartHelper.GetRange(12736, 12771);
		}

		// Token: 0x06004EAF RID: 20143 RVA: 0x00111DD8 File Offset: 0x0010FFD8
		public static IEnumerable KatakanaPhoneticExtensions()
		{
			return CodeChartHelper.GetRange(12784, 12799);
		}

		// Token: 0x06004EB0 RID: 20144 RVA: 0x00111DE9 File Offset: 0x0010FFE9
		public static IEnumerable EnclosedCjkLettersAndMonths()
		{
			return CodeChartHelper.GetRange(12800, 13054, (int i) => i == 12831);
		}

		// Token: 0x06004EB1 RID: 20145 RVA: 0x00111E19 File Offset: 0x00110019
		public static IEnumerable CjkCompatibility()
		{
			return CodeChartHelper.GetRange(13056, 13311);
		}

		// Token: 0x06004EB2 RID: 20146 RVA: 0x00111E2A File Offset: 0x0011002A
		public static IEnumerable CjkUnifiedIdeographsExtensionA()
		{
			return CodeChartHelper.GetRange(13312, 19893);
		}

		// Token: 0x06004EB3 RID: 20147 RVA: 0x00111E3B File Offset: 0x0011003B
		public static IEnumerable YijingHexagramSymbols()
		{
			return CodeChartHelper.GetRange(19904, 19967);
		}

		// Token: 0x06004EB4 RID: 20148 RVA: 0x00111E4C File Offset: 0x0011004C
		public static IEnumerable CjkUnifiedIdeographs()
		{
			return CodeChartHelper.GetRange(19968, 40907);
		}

		// Token: 0x06004EB5 RID: 20149 RVA: 0x00111E5D File Offset: 0x0011005D
		public static IEnumerable YiSyllables()
		{
			return CodeChartHelper.GetRange(40960, 42124);
		}

		// Token: 0x06004EB6 RID: 20150 RVA: 0x00111E6E File Offset: 0x0011006E
		public static IEnumerable YiRadicals()
		{
			return CodeChartHelper.GetRange(42128, 42182);
		}

		// Token: 0x06004EB7 RID: 20151 RVA: 0x00111E7F File Offset: 0x0011007F
		public static IEnumerable Lisu()
		{
			return CodeChartHelper.GetRange(42192, 42239);
		}

		// Token: 0x06004EB8 RID: 20152 RVA: 0x00111E90 File Offset: 0x00110090
		public static IEnumerable Vai()
		{
			return CodeChartHelper.GetRange(42240, 42539);
		}

		// Token: 0x06004EB9 RID: 20153 RVA: 0x00111EA1 File Offset: 0x001100A1
		public static IEnumerable CyrillicExtendedB()
		{
			return CodeChartHelper.GetRange(42560, 42647, (int i) => i == 42592 || i == 42593 || (i >= 42612 && i <= 42619));
		}

		// Token: 0x06004EBA RID: 20154 RVA: 0x00111ED1 File Offset: 0x001100D1
		public static IEnumerable Bamum()
		{
			return CodeChartHelper.GetRange(42656, 42743);
		}

		// Token: 0x06004EBB RID: 20155 RVA: 0x00111EE2 File Offset: 0x001100E2
		public static IEnumerable ModifierToneLetters()
		{
			return CodeChartHelper.GetRange(42752, 42783);
		}

		// Token: 0x06004EBC RID: 20156 RVA: 0x00111EF3 File Offset: 0x001100F3
		public static IEnumerable LatinExtendedD()
		{
			return CodeChartHelper.GetRange(42784, 42892).Concat(CodeChartHelper.GetRange(43003, 43007));
		}

		// Token: 0x06004EBD RID: 20157 RVA: 0x00111F18 File Offset: 0x00110118
		public static IEnumerable SylotiNagri()
		{
			return CodeChartHelper.GetRange(43008, 43051);
		}

		// Token: 0x06004EBE RID: 20158 RVA: 0x00111F29 File Offset: 0x00110129
		public static IEnumerable CommonIndicNumberForms()
		{
			return CodeChartHelper.GetRange(43056, 43065);
		}

		// Token: 0x06004EBF RID: 20159 RVA: 0x00111F3A File Offset: 0x0011013A
		public static IEnumerable Phagspa()
		{
			return CodeChartHelper.GetRange(43072, 43127);
		}

		// Token: 0x06004EC0 RID: 20160 RVA: 0x00111F4B File Offset: 0x0011014B
		public static IEnumerable Saurashtra()
		{
			return CodeChartHelper.GetRange(43136, 43225, (int i) => i >= 43205 && i <= 43213);
		}
	}
}
