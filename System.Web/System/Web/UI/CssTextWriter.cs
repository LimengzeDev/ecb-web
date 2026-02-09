using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.Util;

namespace System.Web.UI
{
	// Token: 0x0200026B RID: 619
	internal sealed class CssTextWriter : TextWriter
	{
		// Token: 0x06001D63 RID: 7523 RVA: 0x0005F894 File Offset: 0x0005DA94
		static CssTextWriter()
		{
			CssTextWriter.RegisterAttribute("background-color", HtmlTextWriterStyle.BackgroundColor);
			CssTextWriter.RegisterAttribute("background-image", HtmlTextWriterStyle.BackgroundImage, true, true);
			CssTextWriter.RegisterAttribute("border-collapse", HtmlTextWriterStyle.BorderCollapse);
			CssTextWriter.RegisterAttribute("border-color", HtmlTextWriterStyle.BorderColor);
			CssTextWriter.RegisterAttribute("border-style", HtmlTextWriterStyle.BorderStyle);
			CssTextWriter.RegisterAttribute("border-width", HtmlTextWriterStyle.BorderWidth);
			CssTextWriter.RegisterAttribute("color", HtmlTextWriterStyle.Color);
			CssTextWriter.RegisterAttribute("cursor", HtmlTextWriterStyle.Cursor);
			CssTextWriter.RegisterAttribute("direction", HtmlTextWriterStyle.Direction);
			CssTextWriter.RegisterAttribute("display", HtmlTextWriterStyle.Display);
			CssTextWriter.RegisterAttribute("filter", HtmlTextWriterStyle.Filter);
			CssTextWriter.RegisterAttribute("font-family", HtmlTextWriterStyle.FontFamily, true);
			CssTextWriter.RegisterAttribute("font-size", HtmlTextWriterStyle.FontSize);
			CssTextWriter.RegisterAttribute("font-style", HtmlTextWriterStyle.FontStyle);
			CssTextWriter.RegisterAttribute("font-variant", HtmlTextWriterStyle.FontVariant);
			CssTextWriter.RegisterAttribute("font-weight", HtmlTextWriterStyle.FontWeight);
			CssTextWriter.RegisterAttribute("height", HtmlTextWriterStyle.Height);
			CssTextWriter.RegisterAttribute("left", HtmlTextWriterStyle.Left);
			CssTextWriter.RegisterAttribute("list-style-image", HtmlTextWriterStyle.ListStyleImage, true, true);
			CssTextWriter.RegisterAttribute("list-style-type", HtmlTextWriterStyle.ListStyleType);
			CssTextWriter.RegisterAttribute("margin", HtmlTextWriterStyle.Margin);
			CssTextWriter.RegisterAttribute("margin-bottom", HtmlTextWriterStyle.MarginBottom);
			CssTextWriter.RegisterAttribute("margin-left", HtmlTextWriterStyle.MarginLeft);
			CssTextWriter.RegisterAttribute("margin-right", HtmlTextWriterStyle.MarginRight);
			CssTextWriter.RegisterAttribute("margin-top", HtmlTextWriterStyle.MarginTop);
			CssTextWriter.RegisterAttribute("overflow-x", HtmlTextWriterStyle.OverflowX);
			CssTextWriter.RegisterAttribute("overflow-y", HtmlTextWriterStyle.OverflowY);
			CssTextWriter.RegisterAttribute("overflow", HtmlTextWriterStyle.Overflow);
			CssTextWriter.RegisterAttribute("padding", HtmlTextWriterStyle.Padding);
			CssTextWriter.RegisterAttribute("padding-bottom", HtmlTextWriterStyle.PaddingBottom);
			CssTextWriter.RegisterAttribute("padding-left", HtmlTextWriterStyle.PaddingLeft);
			CssTextWriter.RegisterAttribute("padding-right", HtmlTextWriterStyle.PaddingRight);
			CssTextWriter.RegisterAttribute("padding-top", HtmlTextWriterStyle.PaddingTop);
			CssTextWriter.RegisterAttribute("position", HtmlTextWriterStyle.Position);
			CssTextWriter.RegisterAttribute("text-align", HtmlTextWriterStyle.TextAlign);
			CssTextWriter.RegisterAttribute("text-decoration", HtmlTextWriterStyle.TextDecoration);
			CssTextWriter.RegisterAttribute("text-overflow", HtmlTextWriterStyle.TextOverflow);
			CssTextWriter.RegisterAttribute("top", HtmlTextWriterStyle.Top);
			CssTextWriter.RegisterAttribute("vertical-align", HtmlTextWriterStyle.VerticalAlign);
			CssTextWriter.RegisterAttribute("visibility", HtmlTextWriterStyle.Visibility);
			CssTextWriter.RegisterAttribute("width", HtmlTextWriterStyle.Width);
			CssTextWriter.RegisterAttribute("white-space", HtmlTextWriterStyle.WhiteSpace);
			CssTextWriter.RegisterAttribute("z-index", HtmlTextWriterStyle.ZIndex);
		}

		// Token: 0x06001D64 RID: 7524 RVA: 0x0005FAB9 File Offset: 0x0005DCB9
		public CssTextWriter(TextWriter writer)
		{
			this._writer = writer;
		}

		// Token: 0x1700084E RID: 2126
		// (get) Token: 0x06001D65 RID: 7525 RVA: 0x0005FAC8 File Offset: 0x0005DCC8
		public override Encoding Encoding
		{
			get
			{
				return this._writer.Encoding;
			}
		}

		// Token: 0x1700084F RID: 2127
		// (get) Token: 0x06001D66 RID: 7526 RVA: 0x0005FAD5 File Offset: 0x0005DCD5
		// (set) Token: 0x06001D67 RID: 7527 RVA: 0x0005FAE2 File Offset: 0x0005DCE2
		public override string NewLine
		{
			get
			{
				return this._writer.NewLine;
			}
			set
			{
				this._writer.NewLine = value;
			}
		}

		// Token: 0x06001D68 RID: 7528 RVA: 0x0005FAF0 File Offset: 0x0005DCF0
		public override void Close()
		{
			this._writer.Close();
		}

		// Token: 0x06001D69 RID: 7529 RVA: 0x0005FAFD File Offset: 0x0005DCFD
		public override void Flush()
		{
			this._writer.Flush();
		}

		// Token: 0x06001D6A RID: 7530 RVA: 0x0005FB0C File Offset: 0x0005DD0C
		public static HtmlTextWriterStyle GetStyleKey(string styleName)
		{
			if (!string.IsNullOrEmpty(styleName))
			{
				object obj = CssTextWriter.attrKeyLookupTable[styleName.ToLower(CultureInfo.InvariantCulture)];
				if (obj != null)
				{
					return (HtmlTextWriterStyle)obj;
				}
			}
			return (HtmlTextWriterStyle)(-1);
		}

		// Token: 0x06001D6B RID: 7531 RVA: 0x0005FB42 File Offset: 0x0005DD42
		public static string GetStyleName(HtmlTextWriterStyle styleKey)
		{
			if (styleKey >= HtmlTextWriterStyle.BackgroundColor && styleKey < (HtmlTextWriterStyle)CssTextWriter.attrNameLookupArray.Length)
			{
				return CssTextWriter.attrNameLookupArray[(int)styleKey].name;
			}
			return string.Empty;
		}

		// Token: 0x06001D6C RID: 7532 RVA: 0x0005FB68 File Offset: 0x0005DD68
		public static bool IsStyleEncoded(HtmlTextWriterStyle styleKey)
		{
			return styleKey < HtmlTextWriterStyle.BackgroundColor || styleKey >= (HtmlTextWriterStyle)CssTextWriter.attrNameLookupArray.Length || CssTextWriter.attrNameLookupArray[(int)styleKey].encode;
		}

		// Token: 0x06001D6D RID: 7533 RVA: 0x0005FB8A File Offset: 0x0005DD8A
		internal static void RegisterAttribute(string name, HtmlTextWriterStyle key)
		{
			CssTextWriter.RegisterAttribute(name, key, false, false);
		}

		// Token: 0x06001D6E RID: 7534 RVA: 0x0005FB95 File Offset: 0x0005DD95
		internal static void RegisterAttribute(string name, HtmlTextWriterStyle key, bool encode)
		{
			CssTextWriter.RegisterAttribute(name, key, encode, false);
		}

		// Token: 0x06001D6F RID: 7535 RVA: 0x0005FBA0 File Offset: 0x0005DDA0
		internal static void RegisterAttribute(string name, HtmlTextWriterStyle key, bool encode, bool isUrl)
		{
			string key2 = name.ToLower(CultureInfo.InvariantCulture);
			CssTextWriter.attrKeyLookupTable.Add(key2, key);
			if (key < (HtmlTextWriterStyle)CssTextWriter.attrNameLookupArray.Length)
			{
				CssTextWriter.attrNameLookupArray[(int)key] = new CssTextWriter.AttributeInformation(name, encode, isUrl);
			}
		}

		// Token: 0x06001D70 RID: 7536 RVA: 0x0005FBE7 File Offset: 0x0005DDE7
		public override void Write(string s)
		{
			this._writer.Write(s);
		}

		// Token: 0x06001D71 RID: 7537 RVA: 0x0005FBF5 File Offset: 0x0005DDF5
		public override void Write(bool value)
		{
			this._writer.Write(value);
		}

		// Token: 0x06001D72 RID: 7538 RVA: 0x0005FC03 File Offset: 0x0005DE03
		public override void Write(char value)
		{
			this._writer.Write(value);
		}

		// Token: 0x06001D73 RID: 7539 RVA: 0x0005FC11 File Offset: 0x0005DE11
		public override void Write(char[] buffer)
		{
			this._writer.Write(buffer);
		}

		// Token: 0x06001D74 RID: 7540 RVA: 0x0005FC1F File Offset: 0x0005DE1F
		public override void Write(char[] buffer, int index, int count)
		{
			this._writer.Write(buffer, index, count);
		}

		// Token: 0x06001D75 RID: 7541 RVA: 0x0005FC2F File Offset: 0x0005DE2F
		public override void Write(double value)
		{
			this._writer.Write(value);
		}

		// Token: 0x06001D76 RID: 7542 RVA: 0x0005FC3D File Offset: 0x0005DE3D
		public override void Write(float value)
		{
			this._writer.Write(value);
		}

		// Token: 0x06001D77 RID: 7543 RVA: 0x0005FC4B File Offset: 0x0005DE4B
		public override void Write(int value)
		{
			this._writer.Write(value);
		}

		// Token: 0x06001D78 RID: 7544 RVA: 0x0005FC59 File Offset: 0x0005DE59
		public override void Write(long value)
		{
			this._writer.Write(value);
		}

		// Token: 0x06001D79 RID: 7545 RVA: 0x0005FC67 File Offset: 0x0005DE67
		public override void Write(object value)
		{
			this._writer.Write(value);
		}

		// Token: 0x06001D7A RID: 7546 RVA: 0x0005FC75 File Offset: 0x0005DE75
		public override void Write(string format, object arg0)
		{
			this._writer.Write(format, arg0);
		}

		// Token: 0x06001D7B RID: 7547 RVA: 0x0005FC84 File Offset: 0x0005DE84
		public override void Write(string format, object arg0, object arg1)
		{
			this._writer.Write(format, arg0, arg1);
		}

		// Token: 0x06001D7C RID: 7548 RVA: 0x0005FC94 File Offset: 0x0005DE94
		public override void Write(string format, params object[] arg)
		{
			this._writer.Write(format, arg);
		}

		// Token: 0x06001D7D RID: 7549 RVA: 0x0005FCA3 File Offset: 0x0005DEA3
		public void WriteAttribute(string name, string value)
		{
			CssTextWriter.WriteAttribute(this._writer, CssTextWriter.GetStyleKey(name), name, value);
		}

		// Token: 0x06001D7E RID: 7550 RVA: 0x0005FCB8 File Offset: 0x0005DEB8
		public void WriteAttribute(HtmlTextWriterStyle key, string value)
		{
			CssTextWriter.WriteAttribute(this._writer, key, CssTextWriter.GetStyleName(key), value);
		}

		// Token: 0x06001D7F RID: 7551 RVA: 0x0005FCD0 File Offset: 0x0005DED0
		private static void WriteAttribute(TextWriter writer, HtmlTextWriterStyle key, string name, string value)
		{
			writer.Write(name);
			writer.Write(':');
			bool flag = false;
			if (key != (HtmlTextWriterStyle)(-1))
			{
				flag = CssTextWriter.attrNameLookupArray[(int)key].isUrl;
			}
			if (!flag)
			{
				writer.Write(value);
			}
			else
			{
				CssTextWriter.WriteUrlAttribute(writer, value);
			}
			writer.Write(';');
		}

		// Token: 0x06001D80 RID: 7552 RVA: 0x0005FD20 File Offset: 0x0005DF20
		internal static void WriteAttributes(TextWriter writer, RenderStyle[] styles, int count)
		{
			for (int i = 0; i < count; i++)
			{
				RenderStyle renderStyle = styles[i];
				CssTextWriter.WriteAttribute(writer, renderStyle.key, renderStyle.name, renderStyle.value);
			}
		}

		// Token: 0x06001D81 RID: 7553 RVA: 0x0005FD59 File Offset: 0x0005DF59
		public void WriteBeginCssRule(string selector)
		{
			this._writer.Write(selector);
			this._writer.Write(" { ");
		}

		// Token: 0x06001D82 RID: 7554 RVA: 0x0005FD77 File Offset: 0x0005DF77
		public void WriteEndCssRule()
		{
			this._writer.WriteLine(" }");
		}

		// Token: 0x06001D83 RID: 7555 RVA: 0x0005FD89 File Offset: 0x0005DF89
		public override void WriteLine(string s)
		{
			this._writer.WriteLine(s);
		}

		// Token: 0x06001D84 RID: 7556 RVA: 0x0005FD97 File Offset: 0x0005DF97
		public override void WriteLine()
		{
			this._writer.WriteLine();
		}

		// Token: 0x06001D85 RID: 7557 RVA: 0x0005FDA4 File Offset: 0x0005DFA4
		public override void WriteLine(bool value)
		{
			this._writer.WriteLine(value);
		}

		// Token: 0x06001D86 RID: 7558 RVA: 0x0005FDB2 File Offset: 0x0005DFB2
		public override void WriteLine(char value)
		{
			this._writer.WriteLine(value);
		}

		// Token: 0x06001D87 RID: 7559 RVA: 0x0005FDC0 File Offset: 0x0005DFC0
		public override void WriteLine(char[] buffer)
		{
			this._writer.WriteLine(buffer);
		}

		// Token: 0x06001D88 RID: 7560 RVA: 0x0005FDCE File Offset: 0x0005DFCE
		public override void WriteLine(char[] buffer, int index, int count)
		{
			this._writer.WriteLine(buffer, index, count);
		}

		// Token: 0x06001D89 RID: 7561 RVA: 0x0005FDDE File Offset: 0x0005DFDE
		public override void WriteLine(double value)
		{
			this._writer.WriteLine(value);
		}

		// Token: 0x06001D8A RID: 7562 RVA: 0x0005FDEC File Offset: 0x0005DFEC
		public override void WriteLine(float value)
		{
			this._writer.WriteLine(value);
		}

		// Token: 0x06001D8B RID: 7563 RVA: 0x0005FDFA File Offset: 0x0005DFFA
		public override void WriteLine(int value)
		{
			this._writer.WriteLine(value);
		}

		// Token: 0x06001D8C RID: 7564 RVA: 0x0005FE08 File Offset: 0x0005E008
		public override void WriteLine(long value)
		{
			this._writer.WriteLine(value);
		}

		// Token: 0x06001D8D RID: 7565 RVA: 0x0005FE16 File Offset: 0x0005E016
		public override void WriteLine(object value)
		{
			this._writer.WriteLine(value);
		}

		// Token: 0x06001D8E RID: 7566 RVA: 0x0005FE24 File Offset: 0x0005E024
		public override void WriteLine(string format, object arg0)
		{
			this._writer.WriteLine(format, arg0);
		}

		// Token: 0x06001D8F RID: 7567 RVA: 0x0005FE33 File Offset: 0x0005E033
		public override void WriteLine(string format, object arg0, object arg1)
		{
			this._writer.WriteLine(format, arg0, arg1);
		}

		// Token: 0x06001D90 RID: 7568 RVA: 0x0005FE43 File Offset: 0x0005E043
		public override void WriteLine(string format, params object[] arg)
		{
			this._writer.WriteLine(format, arg);
		}

		// Token: 0x06001D91 RID: 7569 RVA: 0x0005FE52 File Offset: 0x0005E052
		public override void WriteLine(uint value)
		{
			this._writer.WriteLine(value);
		}

		// Token: 0x06001D92 RID: 7570 RVA: 0x0005FE60 File Offset: 0x0005E060
		internal static void WriteUrlAttribute(TextWriter writer, string url)
		{
			string text = url;
			char[] array = new char[]
			{
				'\'',
				'"'
			};
			char? c = null;
			if (StringUtil.StringStartsWith(url, "url("))
			{
				int startIndex = 4;
				int num = url.Length - 4;
				if (StringUtil.StringEndsWith(url, ')'))
				{
					num--;
				}
				text = url.Substring(startIndex, num).Trim();
			}
			foreach (char c2 in array)
			{
				if (StringUtil.StringStartsWith(text, c2) && StringUtil.StringEndsWith(text, c2))
				{
					text = text.Trim(new char[]
					{
						c2
					});
					c = new char?(c2);
					break;
				}
			}
			writer.Write("url(");
			if (c != null)
			{
				writer.Write(c);
			}
			writer.Write(HttpUtility.UrlPathEncode(text));
			if (c != null)
			{
				writer.Write(c);
			}
			writer.Write(")");
		}

		// Token: 0x04001954 RID: 6484
		private TextWriter _writer;

		// Token: 0x04001955 RID: 6485
		private static Hashtable attrKeyLookupTable = new Hashtable(43);

		// Token: 0x04001956 RID: 6486
		private static CssTextWriter.AttributeInformation[] attrNameLookupArray = new CssTextWriter.AttributeInformation[43];

		// Token: 0x02000967 RID: 2407
		private struct AttributeInformation
		{
			// Token: 0x060069F5 RID: 27125 RVA: 0x00178926 File Offset: 0x00176B26
			public AttributeInformation(string name, bool encode, bool isUrl)
			{
				this.name = name;
				this.encode = encode;
				this.isUrl = isUrl;
			}

			// Token: 0x0400383E RID: 14398
			public string name;

			// Token: 0x0400383F RID: 14399
			public bool isUrl;

			// Token: 0x04003840 RID: 14400
			public bool encode;
		}
	}
}
