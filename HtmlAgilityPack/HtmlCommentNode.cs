using System;

namespace HtmlAgilityPack
{
	// Token: 0x02000007 RID: 7
	public class HtmlCommentNode : HtmlNode
	{
		// Token: 0x0600009D RID: 157 RVA: 0x00005AD8 File Offset: 0x00003CD8
		internal HtmlCommentNode(HtmlDocument ownerdocument, int index) : base(HtmlNodeType.Comment, ownerdocument, index)
		{
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600009E RID: 158 RVA: 0x00005AE3 File Offset: 0x00003CE3
		// (set) Token: 0x0600009F RID: 159 RVA: 0x00005AFA File Offset: 0x00003CFA
		public string Comment
		{
			get
			{
				if (this._comment == null)
				{
					return base.InnerHtml;
				}
				return this._comment;
			}
			set
			{
				this._comment = value;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x00005B03 File Offset: 0x00003D03
		// (set) Token: 0x060000A1 RID: 161 RVA: 0x00005B1A File Offset: 0x00003D1A
		public override string InnerHtml
		{
			get
			{
				if (this._comment == null)
				{
					return base.InnerHtml;
				}
				return this._comment;
			}
			set
			{
				this._comment = value;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000A2 RID: 162 RVA: 0x00005B23 File Offset: 0x00003D23
		public override string OuterHtml
		{
			get
			{
				if (this._comment == null)
				{
					return base.OuterHtml;
				}
				return "<!--" + this._comment + "-->";
			}
		}

		// Token: 0x04000030 RID: 48
		private string _comment;
	}
}
