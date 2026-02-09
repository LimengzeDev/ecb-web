using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x0200035A RID: 858
	[ParseChildren(true, "Rows")]
	public class HtmlTable : HtmlContainerControl
	{
		// Token: 0x0600279D RID: 10141 RVA: 0x00080D3A File Offset: 0x0007EF3A
		public HtmlTable() : base("table")
		{
		}

		// Token: 0x17000AEB RID: 2795
		// (get) Token: 0x0600279E RID: 10142 RVA: 0x00080D48 File Offset: 0x0007EF48
		// (set) Token: 0x0600279F RID: 10143 RVA: 0x0007ECEC File Offset: 0x0007CEEC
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

		// Token: 0x17000AEC RID: 2796
		// (get) Token: 0x060027A0 RID: 10144 RVA: 0x00080D70 File Offset: 0x0007EF70
		// (set) Token: 0x060027A1 RID: 10145 RVA: 0x00080D98 File Offset: 0x0007EF98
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

		// Token: 0x17000AED RID: 2797
		// (get) Token: 0x060027A2 RID: 10146 RVA: 0x00080DB0 File Offset: 0x0007EFB0
		// (set) Token: 0x060027A3 RID: 10147 RVA: 0x0007ED32 File Offset: 0x0007CF32
		[WebCategory("Appearance")]
		[DefaultValue(-1)]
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

		// Token: 0x17000AEE RID: 2798
		// (get) Token: 0x060027A4 RID: 10148 RVA: 0x00080DE0 File Offset: 0x0007EFE0
		// (set) Token: 0x060027A5 RID: 10149 RVA: 0x00080E08 File Offset: 0x0007F008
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

		// Token: 0x17000AEF RID: 2799
		// (get) Token: 0x060027A6 RID: 10150 RVA: 0x00080E20 File Offset: 0x0007F020
		// (set) Token: 0x060027A7 RID: 10151 RVA: 0x00080E4E File Offset: 0x0007F04E
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int CellPadding
		{
			get
			{
				string text = base.Attributes["cellpadding"];
				if (text == null)
				{
					return -1;
				}
				return int.Parse(text, CultureInfo.InvariantCulture);
			}
			set
			{
				base.Attributes["cellpadding"] = HtmlControl.MapIntegerAttributeToString(value);
			}
		}

		// Token: 0x17000AF0 RID: 2800
		// (get) Token: 0x060027A8 RID: 10152 RVA: 0x00080E68 File Offset: 0x0007F068
		// (set) Token: 0x060027A9 RID: 10153 RVA: 0x00080E96 File Offset: 0x0007F096
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int CellSpacing
		{
			get
			{
				string text = base.Attributes["cellspacing"];
				if (text == null)
				{
					return -1;
				}
				return int.Parse(text, CultureInfo.InvariantCulture);
			}
			set
			{
				base.Attributes["cellspacing"] = HtmlControl.MapIntegerAttributeToString(value);
			}
		}

		// Token: 0x17000AF1 RID: 2801
		// (get) Token: 0x060027AA RID: 10154 RVA: 0x000800BF File Offset: 0x0007E2BF
		// (set) Token: 0x060027AB RID: 10155 RVA: 0x000800BF File Offset: 0x0007E2BF
		public override string InnerHtml
		{
			get
			{
				throw new NotSupportedException(SR.GetString("InnerHtml_not_supported", new object[]
				{
					base.GetType().Name
				}));
			}
			set
			{
				throw new NotSupportedException(SR.GetString("InnerHtml_not_supported", new object[]
				{
					base.GetType().Name
				}));
			}
		}

		// Token: 0x17000AF2 RID: 2802
		// (get) Token: 0x060027AC RID: 10156 RVA: 0x000800E4 File Offset: 0x0007E2E4
		// (set) Token: 0x060027AD RID: 10157 RVA: 0x000800E4 File Offset: 0x0007E2E4
		public override string InnerText
		{
			get
			{
				throw new NotSupportedException(SR.GetString("InnerText_not_supported", new object[]
				{
					base.GetType().Name
				}));
			}
			set
			{
				throw new NotSupportedException(SR.GetString("InnerText_not_supported", new object[]
				{
					base.GetType().Name
				}));
			}
		}

		// Token: 0x17000AF3 RID: 2803
		// (get) Token: 0x060027AE RID: 10158 RVA: 0x00080EB0 File Offset: 0x0007F0B0
		// (set) Token: 0x060027AF RID: 10159 RVA: 0x00080ED8 File Offset: 0x0007F0D8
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

		// Token: 0x17000AF4 RID: 2804
		// (get) Token: 0x060027B0 RID: 10160 RVA: 0x00080EF0 File Offset: 0x0007F0F0
		// (set) Token: 0x060027B1 RID: 10161 RVA: 0x00080F18 File Offset: 0x0007F118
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

		// Token: 0x17000AF5 RID: 2805
		// (get) Token: 0x060027B2 RID: 10162 RVA: 0x00080F30 File Offset: 0x0007F130
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[IgnoreUnknownContent]
		public virtual HtmlTableRowCollection Rows
		{
			get
			{
				if (this.rows == null)
				{
					this.rows = new HtmlTableRowCollection(this);
				}
				return this.rows;
			}
		}

		// Token: 0x060027B3 RID: 10163 RVA: 0x00080F4C File Offset: 0x0007F14C
		protected internal override void RenderChildren(HtmlTextWriter writer)
		{
			writer.WriteLine();
			int indent = writer.Indent;
			writer.Indent = indent + 1;
			base.RenderChildren(writer);
			indent = writer.Indent;
			writer.Indent = indent - 1;
		}

		// Token: 0x060027B4 RID: 10164 RVA: 0x00080F86 File Offset: 0x0007F186
		protected override void RenderEndTag(HtmlTextWriter writer)
		{
			base.RenderEndTag(writer);
			writer.WriteLine();
		}

		// Token: 0x060027B5 RID: 10165 RVA: 0x00080F95 File Offset: 0x0007F195
		protected override ControlCollection CreateControlCollection()
		{
			return new HtmlTable.HtmlTableRowControlCollection(this);
		}

		// Token: 0x04001DD9 RID: 7641
		private HtmlTableRowCollection rows;

		// Token: 0x02000991 RID: 2449
		protected class HtmlTableRowControlCollection : ControlCollection
		{
			// Token: 0x06006A75 RID: 27253 RVA: 0x00061BA0 File Offset: 0x0005FDA0
			internal HtmlTableRowControlCollection(Control owner) : base(owner)
			{
			}

			// Token: 0x06006A76 RID: 27254 RVA: 0x0017BD54 File Offset: 0x00179F54
			public override void Add(Control child)
			{
				if (child is HtmlTableRow)
				{
					base.Add(child);
					return;
				}
				throw new ArgumentException(SR.GetString("Cannot_Have_Children_Of_Type", new object[]
				{
					"HtmlTable",
					child.GetType().Name.ToString(CultureInfo.InvariantCulture)
				}));
			}

			// Token: 0x06006A77 RID: 27255 RVA: 0x0017BDA8 File Offset: 0x00179FA8
			public override void AddAt(int index, Control child)
			{
				if (child is HtmlTableRow)
				{
					base.AddAt(index, child);
					return;
				}
				throw new ArgumentException(SR.GetString("Cannot_Have_Children_Of_Type", new object[]
				{
					"HtmlTable",
					child.GetType().Name.ToString(CultureInfo.InvariantCulture)
				}));
			}
		}
	}
}
