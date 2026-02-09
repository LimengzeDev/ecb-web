using System;
using System.ComponentModel;
using System.Globalization;
using System.Web.Util;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x0200034A RID: 842
	[ControlBuilder(typeof(HtmlEmptyTagControlBuilder))]
	public class HtmlImage : HtmlControl
	{
		// Token: 0x060026B9 RID: 9913 RVA: 0x0007EC51 File Offset: 0x0007CE51
		public HtmlImage() : base("img")
		{
		}

		// Token: 0x17000AB4 RID: 2740
		// (get) Token: 0x060026BA RID: 9914 RVA: 0x0007EC60 File Offset: 0x0007CE60
		// (set) Token: 0x060026BB RID: 9915 RVA: 0x0007EC88 File Offset: 0x0007CE88
		[WebCategory("Appearance")]
		[Localizable(true)]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string Alt
		{
			get
			{
				string text = base.Attributes["alt"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				if (this.RenderingCompatibility >= VersionUtil.Framework45)
				{
					base.Attributes["alt"] = value;
					return;
				}
				base.Attributes["alt"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		// Token: 0x17000AB5 RID: 2741
		// (get) Token: 0x060026BC RID: 9916 RVA: 0x0007ECC4 File Offset: 0x0007CEC4
		// (set) Token: 0x060026BD RID: 9917 RVA: 0x0007ECEC File Offset: 0x0007CEEC
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string Align
		{
			get
			{
				string text = base.Attributes["align"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["align"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		// Token: 0x17000AB6 RID: 2742
		// (get) Token: 0x060026BE RID: 9918 RVA: 0x0007ED04 File Offset: 0x0007CF04
		// (set) Token: 0x060026BF RID: 9919 RVA: 0x0007ED32 File Offset: 0x0007CF32
		[WebCategory("Appearance")]
		[DefaultValue(0)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int Border
		{
			get
			{
				string text = base.Attributes["border"];
				if (text == null)
				{
					return -1;
				}
				return int.Parse(text, CultureInfo.InvariantCulture);
			}
			set
			{
				base.Attributes["border"] = HtmlControl.MapIntegerAttributeToString(value);
			}
		}

		// Token: 0x17000AB7 RID: 2743
		// (get) Token: 0x060026C0 RID: 9920 RVA: 0x0007ED4C File Offset: 0x0007CF4C
		// (set) Token: 0x060026C1 RID: 9921 RVA: 0x0007ED7A File Offset: 0x0007CF7A
		[WebCategory("Layout")]
		[DefaultValue(100)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int Height
		{
			get
			{
				string text = base.Attributes["height"];
				if (text == null)
				{
					return -1;
				}
				return int.Parse(text, CultureInfo.InvariantCulture);
			}
			set
			{
				base.Attributes["height"] = HtmlControl.MapIntegerAttributeToString(value);
			}
		}

		// Token: 0x17000AB8 RID: 2744
		// (get) Token: 0x060026C2 RID: 9922 RVA: 0x0007ED94 File Offset: 0x0007CF94
		// (set) Token: 0x060026C3 RID: 9923 RVA: 0x0007DD88 File Offset: 0x0007BF88
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[UrlProperty]
		public string Src
		{
			get
			{
				string text = base.Attributes["src"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["src"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		// Token: 0x17000AB9 RID: 2745
		// (get) Token: 0x060026C4 RID: 9924 RVA: 0x0007EDBC File Offset: 0x0007CFBC
		// (set) Token: 0x060026C5 RID: 9925 RVA: 0x0007EDEA File Offset: 0x0007CFEA
		[WebCategory("Layout")]
		[DefaultValue(100)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int Width
		{
			get
			{
				string text = base.Attributes["width"];
				if (text == null)
				{
					return -1;
				}
				return int.Parse(text, CultureInfo.InvariantCulture);
			}
			set
			{
				base.Attributes["width"] = HtmlControl.MapIntegerAttributeToString(value);
			}
		}

		// Token: 0x060026C6 RID: 9926 RVA: 0x0007DE24 File Offset: 0x0007C024
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			base.PreProcessRelativeReferenceAttribute(writer, "src");
			base.RenderAttributes(writer);
			writer.Write(" /");
		}
	}
}
