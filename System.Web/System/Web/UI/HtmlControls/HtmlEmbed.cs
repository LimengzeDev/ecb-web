using System;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x0200033A RID: 826
	public class HtmlEmbed : HtmlContainerControl
	{
		// Token: 0x06002639 RID: 9785 RVA: 0x0007DD50 File Offset: 0x0007BF50
		public HtmlEmbed() : base("embed")
		{
		}

		// Token: 0x17000A99 RID: 2713
		// (get) Token: 0x0600263A RID: 9786 RVA: 0x0007DD60 File Offset: 0x0007BF60
		// (set) Token: 0x0600263B RID: 9787 RVA: 0x0007DD88 File Offset: 0x0007BF88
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

		// Token: 0x0600263C RID: 9788 RVA: 0x0007DDA0 File Offset: 0x0007BFA0
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			base.PreProcessRelativeReferenceAttribute(writer, "src");
			base.RenderAttributes(writer);
		}
	}
}
