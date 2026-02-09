using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200044D RID: 1101
	internal sealed class LabelLiteral : Literal
	{
		// Token: 0x06003532 RID: 13618 RVA: 0x000AC67D File Offset: 0x000AA87D
		internal LabelLiteral(Control forControl)
		{
			this._for = forControl;
		}

		// Token: 0x17000F75 RID: 3957
		// (get) Token: 0x06003533 RID: 13619 RVA: 0x000AC68C File Offset: 0x000AA88C
		// (set) Token: 0x06003534 RID: 13620 RVA: 0x000AC694 File Offset: 0x000AA894
		internal bool RenderAsLabel
		{
			get
			{
				return this._renderAsLabel;
			}
			set
			{
				this._renderAsLabel = value;
			}
		}

		// Token: 0x06003535 RID: 13621 RVA: 0x000AC6A0 File Offset: 0x000AA8A0
		protected internal override void Render(HtmlTextWriter writer)
		{
			if (this.RenderAsLabel)
			{
				writer.Write("<asp:label runat=\"server\" AssociatedControlID=\"");
				writer.Write(this._for.ID);
				writer.Write("\" ID=\"");
				writer.Write(this._for.ID);
				writer.Write("Label\">");
				writer.Write(base.Text);
				writer.Write("</asp:label>");
				return;
			}
			writer.AddAttribute(HtmlTextWriterAttribute.For, this._for.ClientID);
			writer.RenderBeginTag(HtmlTextWriterTag.Label);
			base.Render(writer);
			writer.RenderEndTag();
		}

		// Token: 0x040021B7 RID: 8631
		internal Control _for;

		// Token: 0x040021B8 RID: 8632
		internal bool _renderAsLabel;
	}
}
