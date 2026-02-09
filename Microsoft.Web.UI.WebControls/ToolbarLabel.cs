using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Web.UI.WebControls.Design;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x02000019 RID: 25
	public class ToolbarLabel : ToolbarItem
	{
		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000143 RID: 323 RVA: 0x00006C78 File Offset: 0x00005C78
		// (set) Token: 0x06000144 RID: 324 RVA: 0x00006CA8 File Offset: 0x00005CA8
		[Category("Appearance")]
		[DefaultValue("")]
		[PersistenceMode(PersistenceMode.Attribute)]
		[ResDescription("ItemText")]
		public string Text
		{
			get
			{
				object obj = base.ViewState["Text"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["Text"] = value;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000145 RID: 325 RVA: 0x00006CC8 File Offset: 0x00005CC8
		// (set) Token: 0x06000146 RID: 326 RVA: 0x00006CF8 File Offset: 0x00005CF8
		[PersistenceMode(PersistenceMode.Attribute)]
		[Editor(typeof(ObjectImageUrlEditor), typeof(UITypeEditor))]
		[Category("Appearance")]
		[ResDescription("ItemImageUrl")]
		[DefaultValue("")]
		public string ImageUrl
		{
			get
			{
				object obj = base.ViewState["Image"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["Image"] = value;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000147 RID: 327 RVA: 0x00006D18 File Offset: 0x00005D18
		protected override string UpLevelTag
		{
			get
			{
				return "ToolbarLabel";
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000148 RID: 328 RVA: 0x00006D2C File Offset: 0x00005D2C
		protected override bool HasUpLevelContent
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00006D3C File Offset: 0x00005D3C
		protected override void WriteItemAttributes(HtmlTextWriter writer)
		{
			base.WriteItemAttributes(writer);
			if (this.ImageUrl != string.Empty)
			{
				writer.WriteAttribute("imageUrl", this.ImageUrl);
			}
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00006D74 File Offset: 0x00005D74
		protected override void UpLevelContent(HtmlTextWriter writer)
		{
			if (this.Text != string.Empty)
			{
				writer.Write(this.Text);
				return;
			}
			if (this.ImageUrl == string.Empty)
			{
				writer.Write("&nbsp;");
			}
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00006DC0 File Offset: 0x00005DC0
		protected override void RenderDownLevelPath(HtmlTextWriter writer)
		{
			HtmlInlineWriter htmlInlineWriter = (writer is HtmlInlineWriter) ? ((HtmlInlineWriter)writer) : new HtmlInlineWriter(writer);
			if (!this.Enabled)
			{
				htmlInlineWriter.AddAttribute(HtmlTextWriterAttribute.Disabled, "true");
			}
			if (this.ToolTip != string.Empty)
			{
				htmlInlineWriter.AddAttribute(HtmlTextWriterAttribute.Title, this.ToolTip);
			}
			base.RenderDownLevelPath(htmlInlineWriter);
			writer.WriteLine();
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00006E28 File Offset: 0x00005E28
		protected override void DownLevelContent(HtmlTextWriter writer)
		{
			this.RenderContents(writer);
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00006E3C File Offset: 0x00005E3C
		protected override void DesignerContent(HtmlTextWriter writer)
		{
			this.RenderContents(writer);
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00006E50 File Offset: 0x00005E50
		private void RenderContents(HtmlTextWriter writer)
		{
			bool flag = this.ImageUrl != string.Empty && this.Text != string.Empty;
			if (flag)
			{
				FontInfo font = this.ParentToolbar.Font;
				if (this.CurrentStyle["font"] == null)
				{
					string[] names = font.Names;
					if (names.Length > 0 && this.CurrentStyle["font-family"] == null)
					{
						string text = string.Empty;
						for (int i = 0; i < names.Length; i++)
						{
							if (i > 0)
							{
								text += ",";
							}
							text += names[i];
						}
						writer.AddStyleAttribute(HtmlTextWriterStyle.FontFamily, text);
					}
					if (!font.Size.IsEmpty && this.CurrentStyle["font-size"] == null)
					{
						writer.AddStyleAttribute(HtmlTextWriterStyle.FontSize, font.Size.ToString(CultureInfo.InvariantCulture));
					}
					if (font.Bold && this.CurrentStyle["font-weight"] == null)
					{
						writer.AddStyleAttribute(HtmlTextWriterStyle.FontWeight, "bold");
					}
					if (font.Italic && this.CurrentStyle["font-style"] == null)
					{
						writer.AddStyleAttribute(HtmlTextWriterStyle.FontStyle, "italic");
					}
				}
				bool underline = font.Underline;
				bool overline = font.Overline;
				bool strikeout = font.Strikeout;
				string text2 = string.Empty;
				if (underline)
				{
					text2 = "underline";
				}
				if (overline)
				{
					text2 += " overline";
				}
				if (strikeout)
				{
					text2 += " line-through";
				}
				if (text2.Length > 0 && this.CurrentStyle["text-decoration"] == null)
				{
					writer.AddStyleAttribute(HtmlTextWriterStyle.TextDecoration, text2);
				}
				writer.AddAttribute(HtmlTextWriterAttribute.Border, "0");
				writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
				writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
				writer.RenderBeginTag(HtmlTextWriterTag.Table);
				writer.RenderBeginTag(HtmlTextWriterTag.Tr);
				writer.AddAttribute(HtmlTextWriterAttribute.Nowrap, null);
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
			}
			if (this.ImageUrl != string.Empty)
			{
				this.RenderImage(writer, this.ImageUrl);
			}
			if (flag)
			{
				writer.RenderEndTag();
				writer.AddAttribute(HtmlTextWriterAttribute.Nowrap, null);
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
			}
			if (this.Text != string.Empty)
			{
				this.RenderText(writer, this.Text);
			}
			else if (this.ImageUrl == string.Empty)
			{
				this.RenderText(writer, "&nbsp;");
			}
			if (flag)
			{
				writer.RenderEndTag();
				writer.RenderEndTag();
				writer.RenderEndTag();
			}
		}

		// Token: 0x0600014F RID: 335 RVA: 0x000070D8 File Offset: 0x000060D8
		protected virtual void RenderImage(HtmlTextWriter writer, string imageUrl)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Src, imageUrl);
			writer.AddAttribute(HtmlTextWriterAttribute.Border, "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Align, "absmiddle");
			writer.RenderBeginTag(HtmlTextWriterTag.Img);
			writer.RenderEndTag();
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00007114 File Offset: 0x00006114
		protected virtual void RenderText(HtmlTextWriter writer, string text)
		{
			writer.Write(text);
		}
	}
}
