using System;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x0200033E RID: 830
	public class HtmlVideo : HtmlContainerControl
	{
		// Token: 0x06002649 RID: 9801 RVA: 0x0007DE7C File Offset: 0x0007C07C
		public HtmlVideo() : base("video")
		{
		}

		// Token: 0x17000A9D RID: 2717
		// (get) Token: 0x0600264A RID: 9802 RVA: 0x0007DE8C File Offset: 0x0007C08C
		// (set) Token: 0x0600264B RID: 9803 RVA: 0x0007DEB4 File Offset: 0x0007C0B4
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[UrlProperty]
		public string Poster
		{
			get
			{
				string text = base.Attributes["poster"];
				return text ?? string.Empty;
			}
			set
			{
				base.Attributes["poster"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		// Token: 0x17000A9E RID: 2718
		// (get) Token: 0x0600264C RID: 9804 RVA: 0x0007DECC File Offset: 0x0007C0CC
		// (set) Token: 0x0600264D RID: 9805 RVA: 0x0007DD88 File Offset: 0x0007BF88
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

		// Token: 0x0600264E RID: 9806 RVA: 0x0007DEF4 File Offset: 0x0007C0F4
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			base.PreProcessRelativeReferenceAttribute(writer, "src");
			base.PreProcessRelativeReferenceAttribute(writer, "poster");
			base.RenderAttributes(writer);
		}
	}
}
