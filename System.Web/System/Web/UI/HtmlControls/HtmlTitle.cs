using System;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x02000360 RID: 864
	public class HtmlTitle : HtmlControl
	{
		// Token: 0x0600280D RID: 10253 RVA: 0x00081734 File Offset: 0x0007F934
		public HtmlTitle() : base("title")
		{
		}

		// Token: 0x17000B16 RID: 2838
		// (get) Token: 0x0600280E RID: 10254 RVA: 0x00081741 File Offset: 0x0007F941
		// (set) Token: 0x0600280F RID: 10255 RVA: 0x00081757 File Offset: 0x0007F957
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Localizable(true)]
		[PersistenceMode(PersistenceMode.InnerDefaultProperty)]
		public virtual string Text
		{
			get
			{
				if (this._text == null)
				{
					return string.Empty;
				}
				return this._text;
			}
			set
			{
				this._text = value;
			}
		}

		// Token: 0x06002810 RID: 10256 RVA: 0x00081760 File Offset: 0x0007F960
		protected override void AddParsedSubObject(object obj)
		{
			if (obj is LiteralControl)
			{
				this._text = ((LiteralControl)obj).Text;
				return;
			}
			base.AddParsedSubObject(obj);
		}

		// Token: 0x06002811 RID: 10257 RVA: 0x00059E44 File Offset: 0x00058044
		protected override ControlCollection CreateControlCollection()
		{
			return new ControlCollection(this);
		}

		// Token: 0x06002812 RID: 10258 RVA: 0x00081783 File Offset: 0x0007F983
		protected internal override void Render(HtmlTextWriter writer)
		{
			writer.RenderBeginTag(HtmlTextWriterTag.Title);
			if (this.HasControls() || base.HasRenderDelegate())
			{
				this.RenderChildren(writer);
			}
			else if (this._text != null)
			{
				writer.Write(this._text);
			}
			writer.RenderEndTag();
		}

		// Token: 0x04001DDE RID: 7646
		private string _text;
	}
}
