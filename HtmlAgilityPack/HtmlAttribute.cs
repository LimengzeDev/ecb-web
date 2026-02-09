using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace HtmlAgilityPack
{
	// Token: 0x02000009 RID: 9
	[DebuggerDisplay("Name: {OriginalName}, Value: {Value}")]
	public class HtmlAttribute : IComparable
	{
		// Token: 0x060000AC RID: 172 RVA: 0x0000606C File Offset: 0x0000426C
		internal HtmlAttribute(HtmlDocument ownerdocument)
		{
			this._ownerdocument = ownerdocument;
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000AD RID: 173 RVA: 0x00006082 File Offset: 0x00004282
		// (set) Token: 0x060000AE RID: 174 RVA: 0x0000608A File Offset: 0x0000428A
		public int Line
		{
			get
			{
				return this._line;
			}
			internal set
			{
				this._line = value;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000AF RID: 175 RVA: 0x00006093 File Offset: 0x00004293
		public int LinePosition
		{
			get
			{
				return this._lineposition;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x0000609B File Offset: 0x0000429B
		// (set) Token: 0x060000B1 RID: 177 RVA: 0x000060D2 File Offset: 0x000042D2
		public string Name
		{
			get
			{
				if (this._name == null)
				{
					this._name = this._ownerdocument._text.Substring(this._namestartindex, this._namelength);
				}
				return this._name.ToLower();
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this._name = value;
				if (this._ownernode != null)
				{
					this._ownernode._innerchanged = true;
					this._ownernode._outerchanged = true;
				}
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x00006109 File Offset: 0x00004309
		public string OriginalName
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x00006111 File Offset: 0x00004311
		public HtmlDocument OwnerDocument
		{
			get
			{
				return this._ownerdocument;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x00006119 File Offset: 0x00004319
		public HtmlNode OwnerNode
		{
			get
			{
				return this._ownernode;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x00006121 File Offset: 0x00004321
		// (set) Token: 0x060000B6 RID: 182 RVA: 0x00006129 File Offset: 0x00004329
		public AttributeValueQuote QuoteType
		{
			get
			{
				return this._quoteType;
			}
			set
			{
				this._quoteType = value;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x00006132 File Offset: 0x00004332
		public int StreamPosition
		{
			get
			{
				return this._streamposition;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x0000613A File Offset: 0x0000433A
		// (set) Token: 0x060000B9 RID: 185 RVA: 0x0000616C File Offset: 0x0000436C
		public string Value
		{
			get
			{
				if (this._value == null)
				{
					this._value = this._ownerdocument._text.Substring(this._valuestartindex, this._valuelength);
				}
				return this._value;
			}
			set
			{
				this._value = value;
				if (this._ownernode != null)
				{
					this._ownernode._innerchanged = true;
					this._ownernode._outerchanged = true;
				}
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000BA RID: 186 RVA: 0x00006195 File Offset: 0x00004395
		internal string XmlName
		{
			get
			{
				return HtmlDocument.GetXmlName(this.Name);
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000BB RID: 187 RVA: 0x000061A2 File Offset: 0x000043A2
		internal string XmlValue
		{
			get
			{
				return this.Value;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000BC RID: 188 RVA: 0x000061AC File Offset: 0x000043AC
		public string XPath
		{
			get
			{
				string str = (this.OwnerNode == null) ? "/" : (this.OwnerNode.XPath + "/");
				return str + this.GetRelativeXpath();
			}
		}

		// Token: 0x060000BD RID: 189 RVA: 0x000061EC File Offset: 0x000043EC
		public int CompareTo(object obj)
		{
			HtmlAttribute htmlAttribute = obj as HtmlAttribute;
			if (htmlAttribute == null)
			{
				throw new ArgumentException("obj");
			}
			return this.Name.CompareTo(htmlAttribute.Name);
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00006220 File Offset: 0x00004420
		public HtmlAttribute Clone()
		{
			return new HtmlAttribute(this._ownerdocument)
			{
				Name = this.Name,
				Value = this.Value
			};
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00006252 File Offset: 0x00004452
		public void Remove()
		{
			this._ownernode.Attributes.Remove(this);
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00006268 File Offset: 0x00004468
		private string GetRelativeXpath()
		{
			if (this.OwnerNode == null)
			{
				return this.Name;
			}
			int num = 1;
			foreach (HtmlAttribute htmlAttribute in ((IEnumerable<HtmlAttribute>)this.OwnerNode.Attributes))
			{
				if (!(htmlAttribute.Name != this.Name))
				{
					if (htmlAttribute == this)
					{
						break;
					}
					num++;
				}
			}
			return string.Concat(new object[]
			{
				"@",
				this.Name,
				"[",
				num,
				"]"
			});
		}

		// Token: 0x04000033 RID: 51
		private int _line;

		// Token: 0x04000034 RID: 52
		internal int _lineposition;

		// Token: 0x04000035 RID: 53
		internal string _name;

		// Token: 0x04000036 RID: 54
		internal int _namelength;

		// Token: 0x04000037 RID: 55
		internal int _namestartindex;

		// Token: 0x04000038 RID: 56
		internal HtmlDocument _ownerdocument;

		// Token: 0x04000039 RID: 57
		internal HtmlNode _ownernode;

		// Token: 0x0400003A RID: 58
		private AttributeValueQuote _quoteType = AttributeValueQuote.DoubleQuote;

		// Token: 0x0400003B RID: 59
		internal int _streamposition;

		// Token: 0x0400003C RID: 60
		internal string _value;

		// Token: 0x0400003D RID: 61
		internal int _valuelength;

		// Token: 0x0400003E RID: 62
		internal int _valuestartindex;
	}
}
