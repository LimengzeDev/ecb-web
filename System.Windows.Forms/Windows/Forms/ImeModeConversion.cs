using System;
using System.Collections.Generic;

namespace System.Windows.Forms
{
	// Token: 0x0200015B RID: 347
	public struct ImeModeConversion
	{
		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06000FB2 RID: 4018 RVA: 0x00034D64 File Offset: 0x00032F64
		internal static ImeMode[] ChineseTable
		{
			get
			{
				return ImeModeConversion.chineseTable;
			}
		}

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06000FB3 RID: 4019 RVA: 0x00034D6B File Offset: 0x00032F6B
		internal static ImeMode[] JapaneseTable
		{
			get
			{
				return ImeModeConversion.japaneseTable;
			}
		}

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06000FB4 RID: 4020 RVA: 0x00034D72 File Offset: 0x00032F72
		internal static ImeMode[] KoreanTable
		{
			get
			{
				return ImeModeConversion.koreanTable;
			}
		}

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06000FB5 RID: 4021 RVA: 0x00034D79 File Offset: 0x00032F79
		internal static ImeMode[] UnsupportedTable
		{
			get
			{
				return ImeModeConversion.unsupportedTable;
			}
		}

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06000FB6 RID: 4022 RVA: 0x00034D80 File Offset: 0x00032F80
		internal static ImeMode[] InputLanguageTable
		{
			get
			{
				InputLanguage currentInputLanguage = InputLanguage.CurrentInputLanguage;
				int num = (int)((long)currentInputLanguage.Handle & 65535L);
				if (num <= 2052)
				{
					if (num <= 1041)
					{
						if (num != 1028)
						{
							if (num != 1041)
							{
								goto IL_8A;
							}
							return ImeModeConversion.japaneseTable;
						}
					}
					else
					{
						if (num == 1042)
						{
							goto IL_7E;
						}
						if (num != 2052)
						{
							goto IL_8A;
						}
					}
				}
				else if (num <= 3076)
				{
					if (num == 2066)
					{
						goto IL_7E;
					}
					if (num != 3076)
					{
						goto IL_8A;
					}
				}
				else if (num != 4100 && num != 5124)
				{
					goto IL_8A;
				}
				return ImeModeConversion.chineseTable;
				IL_7E:
				return ImeModeConversion.koreanTable;
				IL_8A:
				return ImeModeConversion.unsupportedTable;
			}
		}

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06000FB7 RID: 4023 RVA: 0x00034E1C File Offset: 0x0003301C
		public static Dictionary<ImeMode, ImeModeConversion> ImeModeConversionBits
		{
			get
			{
				if (ImeModeConversion.imeModeConversionBits == null)
				{
					ImeModeConversion.imeModeConversionBits = new Dictionary<ImeMode, ImeModeConversion>(7);
					ImeModeConversion value;
					value.setBits = 9;
					value.clearBits = 2;
					ImeModeConversion.imeModeConversionBits.Add(ImeMode.Hiragana, value);
					value.setBits = 11;
					value.clearBits = 0;
					ImeModeConversion.imeModeConversionBits.Add(ImeMode.Katakana, value);
					value.setBits = 3;
					value.clearBits = 8;
					ImeModeConversion.imeModeConversionBits.Add(ImeMode.KatakanaHalf, value);
					value.setBits = 8;
					value.clearBits = 3;
					ImeModeConversion.imeModeConversionBits.Add(ImeMode.AlphaFull, value);
					value.setBits = 0;
					value.clearBits = 11;
					ImeModeConversion.imeModeConversionBits.Add(ImeMode.Alpha, value);
					value.setBits = 9;
					value.clearBits = 0;
					ImeModeConversion.imeModeConversionBits.Add(ImeMode.HangulFull, value);
					value.setBits = 1;
					value.clearBits = 8;
					ImeModeConversion.imeModeConversionBits.Add(ImeMode.Hangul, value);
					value.setBits = 1;
					value.clearBits = 10;
					ImeModeConversion.imeModeConversionBits.Add(ImeMode.OnHalf, value);
				}
				return ImeModeConversion.imeModeConversionBits;
			}
		}

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06000FB8 RID: 4024 RVA: 0x00034F2B File Offset: 0x0003312B
		public static bool IsCurrentConversionTableSupported
		{
			get
			{
				return ImeModeConversion.InputLanguageTable != ImeModeConversion.UnsupportedTable;
			}
		}

		// Token: 0x04000842 RID: 2114
		private static Dictionary<ImeMode, ImeModeConversion> imeModeConversionBits;

		// Token: 0x04000843 RID: 2115
		internal int setBits;

		// Token: 0x04000844 RID: 2116
		internal int clearBits;

		// Token: 0x04000845 RID: 2117
		internal const int ImeDisabled = 1;

		// Token: 0x04000846 RID: 2118
		internal const int ImeDirectInput = 2;

		// Token: 0x04000847 RID: 2119
		internal const int ImeClosed = 3;

		// Token: 0x04000848 RID: 2120
		internal const int ImeNativeInput = 4;

		// Token: 0x04000849 RID: 2121
		internal const int ImeNativeFullHiragana = 4;

		// Token: 0x0400084A RID: 2122
		internal const int ImeNativeHalfHiragana = 5;

		// Token: 0x0400084B RID: 2123
		internal const int ImeNativeFullKatakana = 6;

		// Token: 0x0400084C RID: 2124
		internal const int ImeNativeHalfKatakana = 7;

		// Token: 0x0400084D RID: 2125
		internal const int ImeAlphaFull = 8;

		// Token: 0x0400084E RID: 2126
		internal const int ImeAlphaHalf = 9;

		// Token: 0x0400084F RID: 2127
		private static ImeMode[] japaneseTable = new ImeMode[]
		{
			ImeMode.Inherit,
			ImeMode.Disable,
			ImeMode.Off,
			ImeMode.Off,
			ImeMode.Hiragana,
			ImeMode.Hiragana,
			ImeMode.Katakana,
			ImeMode.KatakanaHalf,
			ImeMode.AlphaFull,
			ImeMode.Alpha
		};

		// Token: 0x04000850 RID: 2128
		private static ImeMode[] koreanTable = new ImeMode[]
		{
			ImeMode.Inherit,
			ImeMode.Disable,
			ImeMode.Alpha,
			ImeMode.Alpha,
			ImeMode.HangulFull,
			ImeMode.Hangul,
			ImeMode.HangulFull,
			ImeMode.Hangul,
			ImeMode.AlphaFull,
			ImeMode.Alpha
		};

		// Token: 0x04000851 RID: 2129
		private static ImeMode[] chineseTable = new ImeMode[]
		{
			ImeMode.Inherit,
			ImeMode.Disable,
			ImeMode.Off,
			ImeMode.Close,
			ImeMode.On,
			ImeMode.OnHalf,
			ImeMode.On,
			ImeMode.OnHalf,
			ImeMode.Off,
			ImeMode.Off
		};

		// Token: 0x04000852 RID: 2130
		private static ImeMode[] unsupportedTable = new ImeMode[0];
	}
}
