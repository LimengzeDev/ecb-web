using System;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x02000339 RID: 825
	[ControlBuilder(typeof(HtmlEmptyTagControlBuilder))]
	public class HtmlArea : HtmlControl
	{
		// Token: 0x06002635 RID: 9781 RVA: 0x0007DCE1 File Offset: 0x0007BEE1
		public HtmlArea() : base("area")
		{
		}

		// Token: 0x17000A98 RID: 2712
		// (get) Token: 0x06002636 RID: 9782 RVA: 0x0007DCF0 File Offset: 0x0007BEF0
		// (set) Token: 0x06002637 RID: 9783 RVA: 0x0007DD18 File Offset: 0x0007BF18
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[UrlProperty]
		public string Href
		{
			get
			{
				string text = base.Attributes["href"];
				return text ?? string.Empty;
			}
			set
			{
				base.Attributes["href"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		// Token: 0x06002638 RID: 9784 RVA: 0x0007DD30 File Offset: 0x0007BF30
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			base.PreProcessRelativeReferenceAttribute(writer, "href");
			base.RenderAttributes(writer);
			writer.Write(" /");
		}
	}
}
