using System;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x0200033B RID: 827
	public class HtmlIframe : HtmlContainerControl
	{
		// Token: 0x0600263D RID: 9789 RVA: 0x0007DDB5 File Offset: 0x0007BFB5
		public HtmlIframe() : base("iframe")
		{
		}

		// Token: 0x17000A9A RID: 2714
		// (get) Token: 0x0600263E RID: 9790 RVA: 0x0007DDC4 File Offset: 0x0007BFC4
		// (set) Token: 0x0600263F RID: 9791 RVA: 0x0007DD88 File Offset: 0x0007BF88
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[UrlProperty]
		public string Src
		{
			get
			{
				string text = base.Attributes["src"];
				return text ?? string.Empty;
			}
			set
			{
				base.Attributes["src"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		// Token: 0x06002640 RID: 9792 RVA: 0x0007DDA0 File Offset: 0x0007BFA0
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			base.PreProcessRelativeReferenceAttribute(writer, "src");
			base.RenderAttributes(writer);
		}
	}
}
