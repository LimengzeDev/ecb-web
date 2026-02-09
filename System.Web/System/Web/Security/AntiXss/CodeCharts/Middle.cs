using System;
using System.Collections;

namespace System.Web.Security.AntiXss.CodeCharts
{
	// Token: 0x02000620 RID: 1568
	internal static class Middle
	{
		// Token: 0x06004E6A RID: 20074 RVA: 0x00110E20 File Offset: 0x0010F020
		public static bool IsFlagSet(MidCodeCharts flags, MidCodeCharts flagToCheck)
		{
			return (flags & flagToCheck) > MidCodeCharts.None;
		}

		// Token: 0x06004E6B RID: 20075 RVA: 0x0011167E File Offset: 0x0010F87E
		public static IEnumerable GreekExtended()
		{
			return CodeChartHelper.GetRange(7936, 8190, (int i) => i == 7958 || i == 7959 || i == 7966 || i == 7967 || i == 8006 || i == 8007 || i == 8014 || i == 8015 || i == 8024 || i == 8026 || i == 8028 || i == 8030 || i == 8062 || i == 8063 || i == 8117 || i == 8133 || i == 8148 || i == 8149 || i == 8156 || i == 8176 || i == 8177 || i == 8181);
		}

		// Token: 0x06004E6C RID: 20076 RVA: 0x001116AE File Offset: 0x0010F8AE
		public static IEnumerable GeneralPunctuation()
		{
			return CodeChartHelper.GetRange(8192, 8303, (int i) => i >= 8293 && i <= 8297);
		}

		// Token: 0x06004E6D RID: 20077 RVA: 0x001116DE File Offset: 0x0010F8DE
		public static IEnumerable SuperscriptsAndSubscripts()
		{
			return CodeChartHelper.GetRange(8304, 8340, (int i) => i == 8306 || i == 8307 || i == 8335);
		}

		// Token: 0x06004E6E RID: 20078 RVA: 0x0011170E File Offset: 0x0010F90E
		public static IEnumerable CurrencySymbols()
		{
			return CodeChartHelper.GetRange(8352, 8376);
		}

		// Token: 0x06004E6F RID: 20079 RVA: 0x0011171F File Offset: 0x0010F91F
		public static IEnumerable CombiningDiacriticalMarksForSymbols()
		{
			return CodeChartHelper.GetRange(8400, 8432);
		}

		// Token: 0x06004E70 RID: 20080 RVA: 0x00111730 File Offset: 0x0010F930
		public static IEnumerable LetterlikeSymbols()
		{
			return CodeChartHelper.GetRange(8448, 8527);
		}

		// Token: 0x06004E71 RID: 20081 RVA: 0x00111741 File Offset: 0x0010F941
		public static IEnumerable NumberForms()
		{
			return CodeChartHelper.GetRange(8528, 8585);
		}

		// Token: 0x06004E72 RID: 20082 RVA: 0x00111752 File Offset: 0x0010F952
		public static IEnumerable Arrows()
		{
			return CodeChartHelper.GetRange(8592, 8703);
		}

		// Token: 0x06004E73 RID: 20083 RVA: 0x00111763 File Offset: 0x0010F963
		public static IEnumerable MathematicalOperators()
		{
			return CodeChartHelper.GetRange(8704, 8959);
		}

		// Token: 0x06004E74 RID: 20084 RVA: 0x00111774 File Offset: 0x0010F974
		public static IEnumerable MiscellaneousTechnical()
		{
			return CodeChartHelper.GetRange(8960, 9192);
		}

		// Token: 0x06004E75 RID: 20085 RVA: 0x00111785 File Offset: 0x0010F985
		public static IEnumerable ControlPictures()
		{
			return CodeChartHelper.GetRange(9216, 9254);
		}

		// Token: 0x06004E76 RID: 20086 RVA: 0x00111796 File Offset: 0x0010F996
		public static IEnumerable OpticalCharacterRecognition()
		{
			return CodeChartHelper.GetRange(9280, 9290);
		}

		// Token: 0x06004E77 RID: 20087 RVA: 0x001117A7 File Offset: 0x0010F9A7
		public static IEnumerable EnclosedAlphanumerics()
		{
			return CodeChartHelper.GetRange(9312, 9471);
		}

		// Token: 0x06004E78 RID: 20088 RVA: 0x001117B8 File Offset: 0x0010F9B8
		public static IEnumerable BoxDrawing()
		{
			return CodeChartHelper.GetRange(9472, 9599);
		}

		// Token: 0x06004E79 RID: 20089 RVA: 0x001117C9 File Offset: 0x0010F9C9
		public static IEnumerable BlockElements()
		{
			return CodeChartHelper.GetRange(9600, 9631);
		}

		// Token: 0x06004E7A RID: 20090 RVA: 0x001117DA File Offset: 0x0010F9DA
		public static IEnumerable GeometricShapes()
		{
			return CodeChartHelper.GetRange(9632, 9727);
		}

		// Token: 0x06004E7B RID: 20091 RVA: 0x001117EB File Offset: 0x0010F9EB
		public static IEnumerable MiscellaneousSymbols()
		{
			return CodeChartHelper.GetRange(9728, 9983, (int i) => i == 9934 || i == 9954 || (i >= 9956 && i <= 9959));
		}

		// Token: 0x06004E7C RID: 20092 RVA: 0x0011181B File Offset: 0x0010FA1B
		public static IEnumerable Dingbats()
		{
			return CodeChartHelper.GetRange(9985, 10174, (int i) => i == 9989 || i == 9994 || i == 9995 || i == 10024 || i == 10060 || i == 10062 || i == 10067 || i == 10068 || i == 10069 || i == 10079 || i == 10080 || i == 10133 || i == 10134 || i == 10135 || i == 10160);
		}

		// Token: 0x06004E7D RID: 20093 RVA: 0x0011184B File Offset: 0x0010FA4B
		public static IEnumerable MiscellaneousMathematicalSymbolsA()
		{
			return CodeChartHelper.GetRange(10176, 10223, (int i) => i == 10187 || i == 10189 || i == 10190 || i == 10191);
		}

		// Token: 0x06004E7E RID: 20094 RVA: 0x0011187B File Offset: 0x0010FA7B
		public static IEnumerable SupplementalArrowsA()
		{
			return CodeChartHelper.GetRange(10224, 10239);
		}

		// Token: 0x06004E7F RID: 20095 RVA: 0x0011188C File Offset: 0x0010FA8C
		public static IEnumerable BraillePatterns()
		{
			return CodeChartHelper.GetRange(10240, 10495);
		}

		// Token: 0x06004E80 RID: 20096 RVA: 0x0011189D File Offset: 0x0010FA9D
		public static IEnumerable SupplementalArrowsB()
		{
			return CodeChartHelper.GetRange(10496, 10623);
		}

		// Token: 0x06004E81 RID: 20097 RVA: 0x001118AE File Offset: 0x0010FAAE
		public static IEnumerable MiscellaneousMathematicalSymbolsB()
		{
			return CodeChartHelper.GetRange(10624, 10751);
		}

		// Token: 0x06004E82 RID: 20098 RVA: 0x001118BF File Offset: 0x0010FABF
		public static IEnumerable SupplementalMathematicalOperators()
		{
			return CodeChartHelper.GetRange(10752, 11007);
		}

		// Token: 0x06004E83 RID: 20099 RVA: 0x001118D0 File Offset: 0x0010FAD0
		public static IEnumerable MiscellaneousSymbolsAndArrows()
		{
			return CodeChartHelper.GetRange(11008, 11097, (int i) => i == 11085 || i == 11086 || i == 11087);
		}

		// Token: 0x06004E84 RID: 20100 RVA: 0x00111900 File Offset: 0x0010FB00
		public static IEnumerable Glagolitic()
		{
			return CodeChartHelper.GetRange(11264, 11358, (int i) => i == 11311);
		}

		// Token: 0x06004E85 RID: 20101 RVA: 0x00111930 File Offset: 0x0010FB30
		public static IEnumerable LatinExtendedC()
		{
			return CodeChartHelper.GetRange(11360, 11391);
		}

		// Token: 0x06004E86 RID: 20102 RVA: 0x00111941 File Offset: 0x0010FB41
		public static IEnumerable Coptic()
		{
			return CodeChartHelper.GetRange(11392, 11519, (int i) => i >= 11506 && i <= 11512);
		}

		// Token: 0x06004E87 RID: 20103 RVA: 0x00111971 File Offset: 0x0010FB71
		public static IEnumerable GeorgianSupplement()
		{
			return CodeChartHelper.GetRange(11520, 11557);
		}

		// Token: 0x06004E88 RID: 20104 RVA: 0x00111982 File Offset: 0x0010FB82
		public static IEnumerable Tifinagh()
		{
			return CodeChartHelper.GetRange(11568, 11631, (int i) => i >= 11622 && i <= 11630);
		}

		// Token: 0x06004E89 RID: 20105 RVA: 0x001119B2 File Offset: 0x0010FBB2
		public static IEnumerable EthiopicExtended()
		{
			return CodeChartHelper.GetRange(11648, 11742, (int i) => (i >= 11671 && i <= 11679) || i == 11687 || i == 11695 || i == 11703 || i == 11711 || i == 11719 || i == 11727 || i == 11735 || i == 11743);
		}
	}
}
