using System;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x02000338 RID: 824
	public class HtmlElement : HtmlContainerControl
	{
		// Token: 0x06002631 RID: 9777 RVA: 0x0007DC7C File Offset: 0x0007BE7C
		public HtmlElement() : base("html")
		{
		}

		// Token: 0x17000A97 RID: 2711
		// (get) Token: 0x06002632 RID: 9778 RVA: 0x0007DC8C File Offset: 0x0007BE8C
		// (set) Token: 0x06002633 RID: 9779 RVA: 0x0007DCB4 File Offset: 0x0007BEB4
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[UrlProperty]
		public string Manifest
		{
			get
			{
				string text = base.Attributes["manifest"];
				return text ?? string.Empty;
			}
			set
			{
				base.Attributes["manifest"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		// Token: 0x06002634 RID: 9780 RVA: 0x0007DCCC File Offset: 0x0007BECC
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			base.PreProcessRelativeReferenceAttribute(writer, "manifest");
			base.RenderAttributes(writer);
		}
	}
}
