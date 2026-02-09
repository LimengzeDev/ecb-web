using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000475 RID: 1141
	internal class StyleBlockStyles
	{
		// Token: 0x06003862 RID: 14434 RVA: 0x000B7AFF File Offset: 0x000B5CFF
		public StyleBlockStyles(string selector, StyleBlock styleControl)
		{
			this._selector = selector;
			this._styleControl = styleControl;
		}

		// Token: 0x17001083 RID: 4227
		// (get) Token: 0x06003863 RID: 14435 RVA: 0x000B7B20 File Offset: 0x000B5D20
		public bool Empty
		{
			get
			{
				return this._styles.Count == 0;
			}
		}

		// Token: 0x06003864 RID: 14436 RVA: 0x000B7B30 File Offset: 0x000B5D30
		public StyleBlockStyles AddStyle(HtmlTextWriterStyle styleName, string value)
		{
			this._styles.Add(styleName, value);
			return this;
		}

		// Token: 0x06003865 RID: 14437 RVA: 0x000B7B40 File Offset: 0x000B5D40
		public StyleBlockStyles AddStyle(string styleName, string value)
		{
			this._styles.Add(styleName, value);
			return this;
		}

		// Token: 0x06003866 RID: 14438 RVA: 0x000B7B50 File Offset: 0x000B5D50
		public StyleBlockStyles AddStyles(Style style)
		{
			if (style != null)
			{
				this.AddStyles(style.GetStyleAttributes(this._styleControl));
			}
			return this;
		}

		// Token: 0x06003867 RID: 14439 RVA: 0x000B7B6C File Offset: 0x000B5D6C
		public StyleBlockStyles AddStyles(CssStyleCollection styles)
		{
			if (styles != null)
			{
				foreach (object obj in styles.Keys)
				{
					string key = (string)obj;
					this._styles.Add(key, styles[key]);
				}
			}
			return this;
		}

		// Token: 0x06003868 RID: 14440 RVA: 0x000B7BD8 File Offset: 0x000B5DD8
		public void Render(HtmlTextWriter writer)
		{
			writer.WriteLine("{0} {{ {1} }}", this._selector, this._styles.Value);
		}

		// Token: 0x0400227D RID: 8829
		private string _selector;

		// Token: 0x0400227E RID: 8830
		private StyleBlock _styleControl;

		// Token: 0x0400227F RID: 8831
		private CssStyleCollection _styles = new CssStyleCollection();
	}
}
