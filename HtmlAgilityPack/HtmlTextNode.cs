using System;

namespace HtmlAgilityPack
{
	// Token: 0x02000014 RID: 20
	public class HtmlTextNode : HtmlNode
	{
		// Token: 0x060000E2 RID: 226 RVA: 0x00006704 File Offset: 0x00004904
		internal HtmlTextNode(HtmlDocument ownerdocument, int index) : base(HtmlNodeType.Text, ownerdocument, index)
		{
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x0000670F File Offset: 0x0000490F
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x00006717 File Offset: 0x00004917
		public override string InnerHtml
		{
			get
			{
				return this.OuterHtml;
			}
			set
			{
				this._text = value;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x00006720 File Offset: 0x00004920
		public override string OuterHtml
		{
			get
			{
				if (this._text == null)
				{
					return base.OuterHtml;
				}
				return this._text;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000E6 RID: 230 RVA: 0x00006737 File Offset: 0x00004937
		// (set) Token: 0x060000E7 RID: 231 RVA: 0x0000674E File Offset: 0x0000494E
		public string Text
		{
			get
			{
				if (this._text == null)
				{
					return base.OuterHtml;
				}
				return this._text;
			}
			set
			{
				this._text = value;
			}
		}

		// Token: 0x04000058 RID: 88
		private string _text;
	}
}
