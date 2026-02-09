using System;
using System.Collections;
using NPOI.Util.Collections;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000382 RID: 898
	public class FontDetails
	{
		// Token: 0x0600214B RID: 8523 RVA: 0x0006178B File Offset: 0x0005F98B
		public FontDetails(string fontName, int height)
		{
			this.fontName = fontName;
			this.height = height;
		}

		// Token: 0x0600214C RID: 8524 RVA: 0x000617AC File Offset: 0x0005F9AC
		public string GetFontName()
		{
			return this.fontName;
		}

		// Token: 0x0600214D RID: 8525 RVA: 0x000617B4 File Offset: 0x0005F9B4
		public int GetHeight()
		{
			return this.height;
		}

		// Token: 0x0600214E RID: 8526 RVA: 0x000617BC File Offset: 0x0005F9BC
		public void AddChar(char c, int width)
		{
			this.charWidths[c] = width;
		}

		// Token: 0x0600214F RID: 8527 RVA: 0x000617D8 File Offset: 0x0005F9D8
		public int GetCharWidth(char c)
		{
			object obj = this.charWidths[c];
			if (obj == null && c != 'W')
			{
				return this.GetCharWidth('W');
			}
			return (int)obj;
		}

		// Token: 0x06002150 RID: 8528 RVA: 0x00061810 File Offset: 0x0005FA10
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

		// Token: 0x06002151 RID: 8529 RVA: 0x0006184D File Offset: 0x0005FA4D
		public static string BuildFontHeightProperty(string fontName)
		{
			return "font." + fontName + ".height";
		}

		// Token: 0x06002152 RID: 8530 RVA: 0x0006185F File Offset: 0x0005FA5F
		public static string BuildFontWidthsProperty(string fontName)
		{
			return "font." + fontName + ".widths";
		}

		// Token: 0x06002153 RID: 8531 RVA: 0x00061871 File Offset: 0x0005FA71
		public static string BuildFontCharsProperty(string fontName)
		{
			return "font." + fontName + ".characters";
		}

		// Token: 0x06002154 RID: 8532 RVA: 0x00061884 File Offset: 0x0005FA84
		public static FontDetails Create(string fontName, Properties fontMetricsProps)
		{
			string text = fontMetricsProps[FontDetails.BuildFontHeightProperty(fontName)];
			string text2 = fontMetricsProps[FontDetails.BuildFontWidthsProperty(fontName)];
			string text3 = fontMetricsProps[FontDetails.BuildFontCharsProperty(fontName)];
			if (text == null || text2 == null || text3 == null)
			{
				throw new ArgumentException("The supplied FontMetrics doesn't know about the font '" + fontName + "', so we can't use it. Please Add it to your font metrics file (see StaticFontMetrics.GetFontDetails");
			}
			int num = int.Parse(text);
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
					fontDetails.AddChar(array[i].Trim()[0], int.Parse(array2[i]));
				}
			}
			return fontDetails;
		}

		// Token: 0x06002155 RID: 8533 RVA: 0x00061968 File Offset: 0x0005FB68
		public int GetStringWidth(string str)
		{
			int num = 0;
			for (int i = 0; i < str.Length; i++)
			{
				num += this.GetCharWidth(str[i]);
			}
			return num;
		}

		// Token: 0x06002156 RID: 8534 RVA: 0x0006199C File Offset: 0x0005FB9C
		private static string[] Split(string text, string separator, int max)
		{
			return text.Split(separator.ToCharArray());
		}

		// Token: 0x04000FD1 RID: 4049
		private string fontName;

		// Token: 0x04000FD2 RID: 4050
		private int height;

		// Token: 0x04000FD3 RID: 4051
		private Hashtable charWidths = new Hashtable();
	}
}
