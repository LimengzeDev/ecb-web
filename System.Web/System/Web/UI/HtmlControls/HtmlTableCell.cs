using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x0200035B RID: 859
	[ConstructorNeedsTag(true)]
	public class HtmlTableCell : HtmlContainerControl
	{
		// Token: 0x060027B6 RID: 10166 RVA: 0x00080F9D File Offset: 0x0007F19D
		public HtmlTableCell() : base("td")
		{
		}

		// Token: 0x060027B7 RID: 10167 RVA: 0x00080FAA File Offset: 0x0007F1AA
		public HtmlTableCell(string tagName) : base(tagName)
		{
		}

		// Token: 0x17000AF6 RID: 2806
		// (get) Token: 0x060027B8 RID: 10168 RVA: 0x00080FB4 File Offset: 0x0007F1B4
		// (set) Token: 0x060027B9 RID: 10169 RVA: 0x0007ECEC File Offset: 0x0007CEEC
		[WebCategory("Layout")]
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

		// Token: 0x17000AF7 RID: 2807
		// (get) Token: 0x060027BA RID: 10170 RVA: 0x00080FDC File Offset: 0x0007F1DC
		// (set) Token: 0x060027BB RID: 10171 RVA: 0x00080D98 File Offset: 0x0007EF98
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string BgColor
		{
			get
			{
				string text = base.Attributes["bgcolor"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["bgcolor"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		// Token: 0x17000AF8 RID: 2808
		// (get) Token: 0x060027BC RID: 10172 RVA: 0x00081004 File Offset: 0x0007F204
		// (set) Token: 0x060027BD RID: 10173 RVA: 0x00080E08 File Offset: 0x0007F008
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string BorderColor
		{
			get
			{
				string text = base.Attributes["bordercolor"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["bordercolor"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		// Token: 0x17000AF9 RID: 2809
		// (get) Token: 0x060027BE RID: 10174 RVA: 0x0008102C File Offset: 0x0007F22C
		// (set) Token: 0x060027BF RID: 10175 RVA: 0x0008105A File Offset: 0x0007F25A
		[WebCategory("Layout")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int ColSpan
		{
			get
			{
				string text = base.Attributes["colspan"];
				if (text == null)
				{
					return -1;
				}
				return int.Parse(text, CultureInfo.InvariantCulture);
			}
			set
			{
				base.Attributes["colspan"] = HtmlControl.MapIntegerAttributeToString(value);
			}
		}

		// Token: 0x17000AFA RID: 2810
		// (get) Token: 0x060027C0 RID: 10176 RVA: 0x00081074 File Offset: 0x0007F274
		// (set) Token: 0x060027C1 RID: 10177 RVA: 0x00080ED8 File Offset: 0x0007F0D8
		[WebCategory("Layout")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string Height
		{
			get
			{
				string text = base.Attributes["height"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["height"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		// Token: 0x17000AFB RID: 2811
		// (get) Token: 0x060027C2 RID: 10178 RVA: 0x0008109C File Offset: 0x0007F29C
		// (set) Token: 0x060027C3 RID: 10179 RVA: 0x000810CA File Offset: 0x0007F2CA
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[TypeConverter(typeof(MinimizableAttributeTypeConverter))]
		public bool NoWrap
		{
			get
			{
				string text = base.Attributes["nowrap"];
				return text != null && text.Equals("nowrap");
			}
			set
			{
				if (value)
				{
					base.Attributes["nowrap"] = "nowrap";
					return;
				}
				base.Attributes["nowrap"] = null;
			}
		}

		// Token: 0x17000AFC RID: 2812
		// (get) Token: 0x060027C4 RID: 10180 RVA: 0x000810F8 File Offset: 0x0007F2F8
		// (set) Token: 0x060027C5 RID: 10181 RVA: 0x00081126 File Offset: 0x0007F326
		[WebCategory("Layout")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int RowSpan
		{
			get
			{
				string text = base.Attributes["rowspan"];
				if (text == null)
				{
					return -1;
				}
				return int.Parse(text, CultureInfo.InvariantCulture);
			}
			set
			{
				base.Attributes["rowspan"] = HtmlControl.MapIntegerAttributeToString(value);
			}
		}

		// Token: 0x17000AFD RID: 2813
		// (get) Token: 0x060027C6 RID: 10182 RVA: 0x00081140 File Offset: 0x0007F340
		// (set) Token: 0x060027C7 RID: 10183 RVA: 0x00081168 File Offset: 0x0007F368
		[WebCategory("Layout")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string VAlign
		{
			get
			{
				string text = base.Attributes["valign"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["valign"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		// Token: 0x17000AFE RID: 2814
		// (get) Token: 0x060027C8 RID: 10184 RVA: 0x00081180 File Offset: 0x0007F380
		// (set) Token: 0x060027C9 RID: 10185 RVA: 0x00080F18 File Offset: 0x0007F118
		[WebCategory("Layout")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string Width
		{
			get
			{
				string text = base.Attributes["width"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["width"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		// Token: 0x060027CA RID: 10186 RVA: 0x00080F86 File Offset: 0x0007F186
		protected override void RenderEndTag(HtmlTextWriter writer)
		{
			base.RenderEndTag(writer);
			writer.WriteLine();
		}
	}
}
