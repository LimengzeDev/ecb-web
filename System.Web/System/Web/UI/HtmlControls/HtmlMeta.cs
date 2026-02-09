using System;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x02000357 RID: 855
	[ControlBuilder(typeof(HtmlEmptyTagControlBuilder))]
	public class HtmlMeta : HtmlControl
	{
		// Token: 0x06002756 RID: 10070 RVA: 0x0007FDE2 File Offset: 0x0007DFE2
		public HtmlMeta() : base("meta")
		{
		}

		// Token: 0x17000AD6 RID: 2774
		// (get) Token: 0x06002757 RID: 10071 RVA: 0x0007FDF0 File Offset: 0x0007DFF0
		// (set) Token: 0x06002758 RID: 10072 RVA: 0x0007FE18 File Offset: 0x0007E018
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual string Content
		{
			get
			{
				string text = base.Attributes["content"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["content"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		// Token: 0x17000AD7 RID: 2775
		// (get) Token: 0x06002759 RID: 10073 RVA: 0x0007FE30 File Offset: 0x0007E030
		// (set) Token: 0x0600275A RID: 10074 RVA: 0x0007FE58 File Offset: 0x0007E058
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual string HttpEquiv
		{
			get
			{
				string text = base.Attributes["http-equiv"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["http-equiv"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		// Token: 0x17000AD8 RID: 2776
		// (get) Token: 0x0600275B RID: 10075 RVA: 0x0007FE70 File Offset: 0x0007E070
		// (set) Token: 0x0600275C RID: 10076 RVA: 0x0007E0E4 File Offset: 0x0007C2E4
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual string Name
		{
			get
			{
				string text = base.Attributes["name"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["name"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		// Token: 0x17000AD9 RID: 2777
		// (get) Token: 0x0600275D RID: 10077 RVA: 0x0007FE98 File Offset: 0x0007E098
		// (set) Token: 0x0600275E RID: 10078 RVA: 0x0007FEC0 File Offset: 0x0007E0C0
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual string Scheme
		{
			get
			{
				string text = base.Attributes["scheme"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["scheme"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		// Token: 0x0600275F RID: 10079 RVA: 0x0007FED8 File Offset: 0x0007E0D8
		protected internal override void Render(HtmlTextWriter writer)
		{
			if (base.EnableLegacyRendering)
			{
				base.Render(writer);
				return;
			}
			writer.WriteBeginTag(this.TagName);
			this.RenderAttributes(writer);
			writer.Write(" />");
		}
	}
}
