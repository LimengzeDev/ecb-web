using System;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x0200033D RID: 829
	[ControlBuilder(typeof(HtmlEmptyTagControlBuilder))]
	public class HtmlTrack : HtmlControl
	{
		// Token: 0x06002645 RID: 9797 RVA: 0x0007DE44 File Offset: 0x0007C044
		public HtmlTrack() : base("track")
		{
		}

		// Token: 0x17000A9C RID: 2716
		// (get) Token: 0x06002646 RID: 9798 RVA: 0x0007DE54 File Offset: 0x0007C054
		// (set) Token: 0x06002647 RID: 9799 RVA: 0x0007DD88 File Offset: 0x0007BF88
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

		// Token: 0x06002648 RID: 9800 RVA: 0x0007DE24 File Offset: 0x0007C024
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			base.PreProcessRelativeReferenceAttribute(writer, "src");
			base.RenderAttributes(writer);
			writer.Write(" /");
		}
	}
}
