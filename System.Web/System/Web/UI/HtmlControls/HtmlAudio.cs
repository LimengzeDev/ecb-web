using System;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x0200033F RID: 831
	public class HtmlAudio : HtmlContainerControl
	{
		// Token: 0x0600264F RID: 9807 RVA: 0x0007DF15 File Offset: 0x0007C115
		public HtmlAudio() : base("audio")
		{
		}

		// Token: 0x17000A9F RID: 2719
		// (get) Token: 0x06002650 RID: 9808 RVA: 0x0007DF24 File Offset: 0x0007C124
		// (set) Token: 0x06002651 RID: 9809 RVA: 0x0007DD88 File Offset: 0x0007BF88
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

		// Token: 0x06002652 RID: 9810 RVA: 0x0007DDA0 File Offset: 0x0007BFA0
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			base.PreProcessRelativeReferenceAttribute(writer, "src");
			base.RenderAttributes(writer);
		}
	}
}
