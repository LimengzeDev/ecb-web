using System;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x0200033C RID: 828
	[ControlBuilder(typeof(HtmlEmptyTagControlBuilder))]
	public class HtmlSource : HtmlControl
	{
		// Token: 0x06002641 RID: 9793 RVA: 0x0007DDEC File Offset: 0x0007BFEC
		public HtmlSource() : base("source")
		{
		}

		// Token: 0x17000A9B RID: 2715
		// (get) Token: 0x06002642 RID: 9794 RVA: 0x0007DDFC File Offset: 0x0007BFFC
		// (set) Token: 0x06002643 RID: 9795 RVA: 0x0007DD88 File Offset: 0x0007BF88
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

		// Token: 0x06002644 RID: 9796 RVA: 0x0007DE24 File Offset: 0x0007C024
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			base.PreProcessRelativeReferenceAttribute(writer, "src");
			base.RenderAttributes(writer);
			writer.Write(" /");
		}
	}
}
