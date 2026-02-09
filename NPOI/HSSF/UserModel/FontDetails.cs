using System;
using System.Collections;
using System.Globalization;
using NPOI.Util.Collections;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x0200033D RID: 829
	public class FontDetails
	{
		// Token: 0x06001F4C RID: 8012 RVA: 0x0006CEF7 File Offset: 0x0006B0F7
		public FontDetails(string fontName, int height)
		{
			this.fontName = fontName;
			this.height = height;
		}

		// Token: 0x06001F4D RID: 8013 RVA: 0x0006CF18 File Offset: 0x0006B118
		public string GetFontName()
		{
			return this.fontName;
		}

		// Token: 0x06001F4E RID: 8014 RVA: 0x0006CF20 File Offset: 0x0006B120
		public int GetHeight()
		{
			return this.height;
		}

		// Token: 0x06001F4F RID: 8015 RVA: 0x0006CF28 File Offset: 0x0006B128
		public void AddChar(char c, int width)
		{
			this.charWidths[c] = width;
		}

		// Token: 0x06001F50 RID: 8016 RVA: 0x0006CF44 File Offset: 0x0006B144
		public int GetCharWidth(char c)
		{
			object obj = this.charWidths[c];
			if (obj != null)
			{
				return (int)obj;
			}
			if ('W' != c)
			{
				return this.GetCharWidth('W');
			}
			return 0;
		}

		// Token: 0x06001F51 RID: 8017 RVA: 0x0006CF7C File Offset: 0x0006B17C
		public void AddChars(char[] Chars, int[] widths)
		{
			for (int i = 0; i < Chars.Length; i++)
			{
				if (Chars[i] != ' ')
				{
					this.charWidths[Chars[i]] = widths[i];
				}
			}
		}

		// Token: 0x06001F52 RID: 8018 RVA: 0x0006CFB9 File Offset: 0x0006B1B9
		public static string BuildFontHeightProperty(string fontName)
		{
			return "font." + fontName + ".height";
		}

		// Token: 0x06001F53 RID: 8019 RVA: 0x0006CFCB File Offset: 0x0006B1CB
		public static string BuildFontWidthsProperty(string fontName)
		{
			return "font." + fontName + ".widths";
		}

		// Token: 0x06001F54 RID: 8020 RVA: 0x0006CFDD File Offset: 0x0006B1DD
		public static string BuildFontCharsProperty(string fontName)
		{
			return "font." + fontName + ".characters";
		}

		// Token: 0x06001F55 RID: 8021 RVA: 0x0006CFF0 File Offset: 0x0006B1F0
		public static FontDetails Create(string fontName, Properties fontMetricsProps)
		{
			string text = fontMetricsProps[FontDetails.BuildFontHeightProperty(fontName)];
			string text2 = fontMetricsProps[FontDetails.BuildFontWidthsProperty(fontName)];
			string text3 = fontMetricsProps[FontDetails.BuildFontCharsProperty(fontName)];
			if (text == null || text2 == null || text3 == null)
			{
				throw new ArgumentException("The supplied FontMetrics doesn't know about the font '" + fontName + "', so we can't use it. Please Add it to your font metrics file (see StaticFontMetrics.GetFontDetails");
			}
			int num = int.Parse(text, CultureInfo.InvariantCulture);
			FontDetails fontDetails = new FontDetails(fontName, num);
			string[] array = FontDetails.Split(text3, ",", -1);
			string[] array2 = FontDetails.Split(text2, ",", -1);
			if (array.Length != array2.Length)
			{
				throw new Exception("Number of Chars does not number of widths for font " + fontName);
			}
			for (int i = 0; i < array2.Length; i++)
			{
				if (array[i].Trim().Length != 0)
				{
					fontDetails.AddChar(array[i].Trim()[0], int.Parse(array2[i], CultureInfo.InvariantCulture));
				}
			}
			return fontDetails;
		}

		// Token: 0x06001F56 RID: 8022 RVA: 0x0006D0DC File Offset: 0x0006B2DC
		public int GetStringWidth(string str)
		{
			int num = 0;
			for (int i = 0; i < str.Length; i++)
			{
				num += this.GetCharWidth(str[i]);
			}
			return num;
		}

		// Token: 0x06001F57 RID: 8023 RVA: 0x0006D110 File Offset: 0x0006B310
		private static string[] Split(string text, string separator, int max)
		{
			return text.Split(separator.ToCharArray());
		}

		// Token: 0x0400115A RID: 4442
		private string fontName;

		// Token: 0x0400115B RID: 4443
		private int height;

		// Token: 0x0400115C RID: 4444
		private Hashtable charWidths = new Hashtable();
	}
}
