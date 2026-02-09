using System;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x02000356 RID: 854
	[ControlBuilder(typeof(HtmlEmptyTagControlBuilder))]
	public class HtmlLink : HtmlControl
	{
		// Token: 0x06002751 RID: 10065 RVA: 0x0007FD59 File Offset: 0x0007DF59
		public HtmlLink() : base("link")
		{
		}

		// Token: 0x17000AD5 RID: 2773
		// (get) Token: 0x06002752 RID: 10066 RVA: 0x0007FD68 File Offset: 0x0007DF68
		// (set) Token: 0x06002753 RID: 10067 RVA: 0x0007DD18 File Offset: 0x0007BF18
		[WebCategory("Action")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[UrlProperty]
		public virtual string Href
		{
			get
			{
				string text = base.Attributes["href"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["href"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		// Token: 0x06002754 RID: 10068 RVA: 0x0007FD90 File Offset: 0x0007DF90
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			if (!string.IsNullOrEmpty(this.Href))
			{
				base.Attributes["href"] = base.ResolveClientUrl(this.Href);
			}
			base.RenderAttributes(writer);
		}

		// Token: 0x06002755 RID: 10069 RVA: 0x0007FDC2 File Offset: 0x0007DFC2
		protected internal override void Render(HtmlTextWriter writer)
		{
			writer.WriteBeginTag(this.TagName);
			this.RenderAttributes(writer);
			writer.Write(" />");
		}
	}
}
