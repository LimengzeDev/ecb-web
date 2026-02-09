using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS.UserModel;
using NPOI.XSSF.Model;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x02000078 RID: 120
	public class XSSFRichTextString : IRichTextString
	{
		// Token: 0x0600075D RID: 1885 RVA: 0x0001B84C File Offset: 0x00019A4C
		public XSSFRichTextString(string str)
		{
			this.st = new CT_Rst();
			this.st.t = str;
			XSSFRichTextString.PreserveSpaces(this.st.t);
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x0001B87C File Offset: 0x00019A7C
		public void SetStylesTableReference(StylesTable stylestable)
		{
			this.styles = stylestable;
			if (this.st.sizeOfRArray() > 0)
			{
				foreach (CT_RElt ct_RElt in this.st.r)
				{
					CT_RPrElt rPr = ct_RElt.rPr;
					if (rPr != null && rPr.SizeOfRFontArray() > 0)
					{
						string val = rPr.GetRFontArray(0).val;
						if (val.StartsWith("#"))
						{
							int idx = int.Parse(val.Substring(1));
							XSSFFont fontAt = this.styles.GetFontAt(idx);
							rPr.rFont = null;
							this.SetRunAttributes(fontAt.GetCTFont(), rPr);
						}
					}
				}
			}
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x0001B944 File Offset: 0x00019B44
		public XSSFRichTextString()
		{
			this.st = new CT_Rst();
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x0001B957 File Offset: 0x00019B57
		public XSSFRichTextString(CT_Rst st)
		{
			this.st = st;
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x0001B968 File Offset: 0x00019B68
		public void ApplyFont(int startIndex, int endIndex, short fontIndex)
		{
			XSSFFont xssffont;
			if (this.styles == null)
			{
				xssffont = new XSSFFont();
				xssffont.FontName = "#" + fontIndex;
			}
			else
			{
				xssffont = this.styles.GetFontAt((int)fontIndex);
			}
			this.ApplyFont(startIndex, endIndex, xssffont);
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x0001B9B4 File Offset: 0x00019BB4
		internal void ApplyFont(SortedDictionary<int, CT_RPrElt> formats, int startIndex, int endIndex, CT_RPrElt fmt)
		{
			List<int> list = new List<int>();
			foreach (int num in formats.Keys)
			{
				if (num >= startIndex && num < endIndex)
				{
					list.Add(num);
				}
			}
			foreach (int key in list)
			{
				formats.Remove(key);
			}
			if (startIndex > 0 && !formats.ContainsKey(startIndex))
			{
				foreach (KeyValuePair<int, CT_RPrElt> keyValuePair in formats)
				{
					if (keyValuePair.Key > startIndex)
					{
						formats[startIndex] = keyValuePair.Value;
						break;
					}
				}
			}
			formats[endIndex] = fmt;
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x0001BAA0 File Offset: 0x00019CA0
		public void ApplyFont(int startIndex, int endIndex, IFont font)
		{
			if (startIndex > endIndex)
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"Start index must be less than end index, but had ",
					startIndex,
					" and ",
					endIndex
				}));
			}
			if (startIndex < 0 || endIndex > this.Length)
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"Start and end index not in range, but had ",
					startIndex,
					" and ",
					endIndex
				}));
			}
			if (startIndex == endIndex)
			{
				return;
			}
			if (this.st.sizeOfRArray() == 0 && this.st.IsSetT())
			{
				this.st.AddNewR().t = this.st.t;
				this.st.unsetT();
			}
			string @string = this.String;
			XSSFFont xssffont = (XSSFFont)font;
			SortedDictionary<int, CT_RPrElt> formatMap = this.GetFormatMap(this.st);
			CT_RPrElt ct_RPrElt = new CT_RPrElt();
			this.SetRunAttributes(xssffont.GetCTFont(), ct_RPrElt);
			this.ApplyFont(formatMap, startIndex, endIndex, ct_RPrElt);
			CT_Rst o = this.buildCTRst(@string, formatMap);
			this.st.Set(o);
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x0001BBC8 File Offset: 0x00019DC8
		internal SortedDictionary<int, CT_RPrElt> GetFormatMap(CT_Rst entry)
		{
			int num = 0;
			SortedDictionary<int, CT_RPrElt> sortedDictionary = new SortedDictionary<int, CT_RPrElt>();
			foreach (CT_RElt ct_RElt in entry.r)
			{
				string t = ct_RElt.t;
				CT_RPrElt rPr = ct_RElt.rPr;
				num += t.Length;
				sortedDictionary[num] = rPr;
			}
			return sortedDictionary;
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x0001BC40 File Offset: 0x00019E40
		public void ApplyFont(IFont font)
		{
			string @string = this.String;
			this.ApplyFont(0, @string.Length, font);
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x0001BC64 File Offset: 0x00019E64
		public void ApplyFont(short fontIndex)
		{
			XSSFFont xssffont;
			if (this.styles == null)
			{
				xssffont = new XSSFFont();
				xssffont.FontName = "#" + fontIndex;
			}
			else
			{
				xssffont = this.styles.GetFontAt((int)fontIndex);
			}
			string @string = this.String;
			this.ApplyFont(0, @string.Length, xssffont);
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x0001BCBC File Offset: 0x00019EBC
		public void Append(string text, XSSFFont font)
		{
			if (this.st.sizeOfRArray() == 0 && this.st.IsSetT())
			{
				CT_RElt ct_RElt = this.st.AddNewR();
				ct_RElt.t = this.st.t;
				XSSFRichTextString.PreserveSpaces(ct_RElt.t);
				this.st.unsetT();
			}
			CT_RElt ct_RElt2 = this.st.AddNewR();
			ct_RElt2.t = text;
			XSSFRichTextString.PreserveSpaces(ct_RElt2.t);
			CT_RPrElt pr = ct_RElt2.AddNewRPr();
			if (font != null)
			{
				this.SetRunAttributes(font.GetCTFont(), pr);
			}
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x0001BD4B File Offset: 0x00019F4B
		public void Append(string text)
		{
			this.Append(text, null);
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x0001BD58 File Offset: 0x00019F58
		private void SetRunAttributes(CT_Font ctFont, CT_RPrElt pr)
		{
			if (ctFont.SizeOfBArray() > 0)
			{
				pr.AddNewB().val = ctFont.GetBArray(0).val;
			}
			if (ctFont.sizeOfUArray() > 0)
			{
				pr.AddNewU().val = ctFont.GetUArray(0).val;
			}
			if (ctFont.sizeOfIArray() > 0)
			{
				pr.AddNewI().val = ctFont.GetIArray(0).val;
			}
			if (ctFont.sizeOfColorArray() > 0)
			{
				CT_Color colorArray = ctFont.GetColorArray(0);
				CT_Color ct_Color = pr.AddNewColor();
				if (colorArray.IsSetAuto())
				{
					ct_Color.auto = colorArray.auto;
					ct_Color.autoSpecified = true;
				}
				if (colorArray.IsSetIndexed())
				{
					ct_Color.indexed = colorArray.indexed;
					ct_Color.indexedSpecified = true;
				}
				if (colorArray.IsSetRgb())
				{
					ct_Color.SetRgb(colorArray.rgb);
					ct_Color.rgbSpecified = true;
				}
				if (colorArray.IsSetTheme())
				{
					ct_Color.theme = colorArray.theme;
					ct_Color.themeSpecified = true;
				}
				if (colorArray.IsSetTint())
				{
					ct_Color.tint = colorArray.tint;
					ct_Color.tintSpecified = true;
				}
			}
			if (ctFont.sizeOfSzArray() > 0)
			{
				pr.AddNewSz().val = ctFont.GetSzArray(0).val;
			}
			if (ctFont.sizeOfNameArray() > 0)
			{
				pr.AddNewRFont().val = ctFont.name.val;
			}
			if (ctFont.sizeOfFamilyArray() > 0)
			{
				pr.AddNewFamily().val = ctFont.GetFamilyArray(0).val;
			}
			if (ctFont.sizeOfSchemeArray() > 0)
			{
				pr.AddNewScheme().val = ctFont.GetSchemeArray(0).val;
			}
			if (ctFont.sizeOfCharsetArray() > 0)
			{
				pr.AddNewCharset().val = ctFont.GetCharsetArray(0).val;
			}
			if (ctFont.sizeOfCondenseArray() > 0)
			{
				pr.AddNewCondense().val = ctFont.GetCondenseArray(0).val;
			}
			if (ctFont.sizeOfExtendArray() > 0)
			{
				pr.AddNewExtend().val = ctFont.GetExtendArray(0).val;
			}
			if (ctFont.sizeOfVertAlignArray() > 0)
			{
				pr.AddNewVertAlign().val = ctFont.GetVertAlignArray(0).val;
			}
			if (ctFont.sizeOfOutlineArray() > 0)
			{
				pr.AddNewOutline().val = ctFont.GetOutlineArray(0).val;
			}
			if (ctFont.sizeOfShadowArray() > 0)
			{
				pr.AddNewShadow().val = ctFont.GetShadowArray(0).val;
			}
			if (ctFont.sizeOfStrikeArray() > 0)
			{
				pr.AddNewStrike().val = ctFont.GetStrikeArray(0).val;
			}
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x0001BFC8 File Offset: 0x0001A1C8
		public void ClearFormatting()
		{
			string @string = this.String;
			this.st.r = null;
			this.st.t = @string;
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x0001BFF4 File Offset: 0x0001A1F4
		public int GetIndexOfFormattingRun(int index)
		{
			if (this.st.sizeOfRArray() == 0)
			{
				return 0;
			}
			int num = 0;
			for (int i = 0; i < this.st.sizeOfRArray(); i++)
			{
				CT_RElt rarray = this.st.GetRArray(i);
				if (i == index)
				{
					return num;
				}
				num += rarray.t.Length;
			}
			return -1;
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x0001C04C File Offset: 0x0001A24C
		public int GetLengthOfFormattingRun(int index)
		{
			if (this.st.sizeOfRArray() == 0 || index >= this.st.sizeOfRArray())
			{
				return -1;
			}
			CT_RElt rarray = this.st.GetRArray(index);
			return rarray.t.Length;
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x0600076D RID: 1901 RVA: 0x0001C090 File Offset: 0x0001A290
		// (set) Token: 0x0600076E RID: 1902 RVA: 0x0001C120 File Offset: 0x0001A320
		public string String
		{
			get
			{
				if (this.st.sizeOfRArray() == 0)
				{
					return XSSFRichTextString.UtfDecode(this.st.t);
				}
				StringBuilder stringBuilder = new StringBuilder();
				foreach (CT_RElt ct_RElt in this.st.r)
				{
					stringBuilder.Append(ct_RElt.t);
				}
				return XSSFRichTextString.UtfDecode(stringBuilder.ToString());
			}
			set
			{
				this.ClearFormatting();
				this.st.t = value;
				XSSFRichTextString.PreserveSpaces(this.st.t);
			}
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x0001C144 File Offset: 0x0001A344
		public override string ToString()
		{
			return this.String;
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000770 RID: 1904 RVA: 0x0001C14C File Offset: 0x0001A34C
		public int Length
		{
			get
			{
				return this.String.Length;
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000771 RID: 1905 RVA: 0x0001C159 File Offset: 0x0001A359
		public int NumFormattingRuns
		{
			get
			{
				return this.st.sizeOfRArray();
			}
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x0001C168 File Offset: 0x0001A368
		public IFont GetFontOfFormattingRun(int index)
		{
			if (this.st.sizeOfRArray() == 0 || index >= this.st.sizeOfRArray())
			{
				return null;
			}
			CT_RElt rarray = this.st.GetRArray(index);
			if (rarray.rPr != null)
			{
				XSSFFont xssffont = new XSSFFont(XSSFRichTextString.ToCTFont(rarray.rPr));
				xssffont.SetThemesTable(this.GetThemesTable());
				return xssffont;
			}
			return null;
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x0001C1C8 File Offset: 0x0001A3C8
		public XSSFFont GetFontAtIndex(int index)
		{
			if (this.st.sizeOfRArray() == 0)
			{
				return null;
			}
			int num = 0;
			for (int i = 0; i < this.st.sizeOfRArray(); i++)
			{
				CT_RElt rarray = this.st.GetRArray(i);
				if (index >= num && index < num + rarray.t.Length)
				{
					XSSFFont xssffont = new XSSFFont(XSSFRichTextString.ToCTFont(rarray.rPr));
					xssffont.SetThemesTable(this.GetThemesTable());
					return xssffont;
				}
				num += rarray.t.Length;
			}
			return null;
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x0001C24B File Offset: 0x0001A44B
		public CT_Rst GetCTRst()
		{
			return this.st;
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x0001C254 File Offset: 0x0001A454
		protected static CT_Font ToCTFont(CT_RPrElt pr)
		{
			CT_Font ct_Font = new CT_Font();
			if (pr.SizeOfBArray() > 0)
			{
				ct_Font.AddNewB().val = pr.GetBArray(0).val;
			}
			if (pr.SizeOfUArray() > 0)
			{
				ct_Font.AddNewU().val = pr.GetUArray(0).val;
			}
			if (pr.SizeOfIArray() > 0)
			{
				ct_Font.AddNewI().val = pr.GetIArray(0).val;
			}
			if (pr.SizeOfColorArray() > 0)
			{
				CT_Color colorArray = pr.GetColorArray(0);
				CT_Color ct_Color = ct_Font.AddNewColor();
				if (colorArray.IsSetAuto())
				{
					ct_Color.auto = colorArray.auto;
					ct_Color.autoSpecified = true;
				}
				if (colorArray.IsSetIndexed())
				{
					ct_Color.indexed = colorArray.indexed;
					ct_Color.indexedSpecified = true;
				}
				if (colorArray.IsSetRgb())
				{
					ct_Color.SetRgb(colorArray.GetRgb());
					ct_Color.rgbSpecified = true;
				}
				if (colorArray.IsSetTheme())
				{
					ct_Color.theme = colorArray.theme;
					ct_Color.themeSpecified = true;
				}
				if (colorArray.IsSetTint())
				{
					ct_Color.tint = colorArray.tint;
					ct_Color.tintSpecified = true;
				}
			}
			if (pr.SizeOfSzArray() > 0)
			{
				ct_Font.AddNewSz().val = pr.GetSzArray(0).val;
			}
			if (pr.SizeOfRFontArray() > 0)
			{
				ct_Font.AddNewName().val = pr.GetRFontArray(0).val;
			}
			if (pr.SizeOfFamilyArray() > 0)
			{
				ct_Font.AddNewFamily().val = pr.GetFamilyArray(0).val;
			}
			if (pr.sizeOfSchemeArray() > 0)
			{
				ct_Font.AddNewScheme().val = pr.GetSchemeArray(0).val;
			}
			if (pr.sizeOfCharsetArray() > 0)
			{
				ct_Font.AddNewCharset().val = pr.GetCharsetArray(0).val;
			}
			if (pr.sizeOfCondenseArray() > 0)
			{
				ct_Font.AddNewCondense().val = pr.GetCondenseArray(0).val;
			}
			if (pr.sizeOfExtendArray() > 0)
			{
				ct_Font.AddNewExtend().val = pr.GetExtendArray(0).val;
			}
			if (pr.sizeOfVertAlignArray() > 0)
			{
				ct_Font.AddNewVertAlign().val = pr.GetVertAlignArray(0).val;
			}
			if (pr.sizeOfOutlineArray() > 0)
			{
				ct_Font.AddNewOutline().val = pr.GetOutlineArray(0).val;
			}
			if (pr.sizeOfShadowArray() > 0)
			{
				ct_Font.AddNewShadow().val = pr.GetShadowArray(0).val;
			}
			if (pr.sizeOfStrikeArray() > 0)
			{
				ct_Font.AddNewStrike().val = pr.GetStrikeArray(0).val;
			}
			return ct_Font;
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x0001C4CC File Offset: 0x0001A6CC
		protected static void PreserveSpaces(string xs)
		{
			if (xs != null && xs.Length > 0)
			{
				char c = xs[0];
				char c2 = xs[xs.Length - 1];
				if (!char.IsWhiteSpace(c))
				{
					char.IsWhiteSpace(c2);
				}
			}
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x0001C510 File Offset: 0x0001A710
		private static string UtfDecode(string value)
		{
			if (value == null)
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder();
			MatchCollection matchCollection = XSSFRichTextString.utfPtrn.Matches(value);
			int num = 0;
			for (int i = 0; i < matchCollection.Count; i++)
			{
				int index = matchCollection[i].Index;
				if (index > num)
				{
					stringBuilder.Append(value.Substring(num, index - num));
				}
				string value2 = matchCollection[i].Groups[1].Value;
				int num2 = int.Parse(value2, NumberStyles.AllowHexSpecifier);
				stringBuilder.Append((char)num2);
				num = matchCollection[i].Index + matchCollection[i].Length;
			}
			stringBuilder.Append(value.Substring(num));
			return stringBuilder.ToString();
		}

		// Token: 0x06000778 RID: 1912 RVA: 0x0001C5CC File Offset: 0x0001A7CC
		public int GetLastKey(SortedDictionary<int, CT_RPrElt>.KeyCollection keys)
		{
			int num = 0;
			foreach (int result in keys)
			{
				if (num == keys.Count - 1)
				{
					return result;
				}
				num++;
			}
			throw new ArgumentOutOfRangeException("GetLastKey failed");
		}

		// Token: 0x06000779 RID: 1913 RVA: 0x0001C634 File Offset: 0x0001A834
		private CT_Rst buildCTRst(string text, SortedDictionary<int, CT_RPrElt> formats)
		{
			if (text.Length != this.GetLastKey(formats.Keys))
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"Text length was ",
					text.Length,
					" but the last format index was ",
					this.GetLastKey(formats.Keys)
				}));
			}
			CT_Rst ct_Rst = new CT_Rst();
			int num = 0;
			foreach (int num2 in formats.Keys)
			{
				CT_RElt ct_RElt = ct_Rst.AddNewR();
				string t = text.Substring(num, num2 - num);
				ct_RElt.t = t;
				XSSFRichTextString.PreserveSpaces(ct_RElt.t);
				CT_RPrElt ct_RPrElt = formats[num2];
				if (ct_RPrElt != null)
				{
					ct_RElt.rPr = ct_RPrElt;
				}
				num = num2;
			}
			return ct_Rst;
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x0001C709 File Offset: 0x0001A909
		private ThemesTable GetThemesTable()
		{
			if (this.styles == null)
			{
				return null;
			}
			return this.styles.GetTheme();
		}

		// Token: 0x040001BC RID: 444
		private static Regex utfPtrn = new Regex("_x([0-9A-F]{4})_");

		// Token: 0x040001BD RID: 445
		private CT_Rst st;

		// Token: 0x040001BE RID: 446
		private StylesTable styles;
	}
}
