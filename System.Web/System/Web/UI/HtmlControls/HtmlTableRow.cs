using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x0200035D RID: 861
	[ParseChildren(true, "Cells")]
	public class HtmlTableRow : HtmlContainerControl
	{
		// Token: 0x060027D8 RID: 10200 RVA: 0x00081296 File Offset: 0x0007F496
		public HtmlTableRow() : base("tr")
		{
		}

		// Token: 0x17000B04 RID: 2820
		// (get) Token: 0x060027D9 RID: 10201 RVA: 0x000812A4 File Offset: 0x0007F4A4
		// (set) Token: 0x060027DA RID: 10202 RVA: 0x0007ECEC File Offset: 0x0007CEEC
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

		// Token: 0x17000B05 RID: 2821
		// (get) Token: 0x060027DB RID: 10203 RVA: 0x000812CC File Offset: 0x0007F4CC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual HtmlTableCellCollection Cells
		{
			get
			{
				if (this.cells == null)
				{
					this.cells = new HtmlTableCellCollection(this);
				}
				return this.cells;
			}
		}

		// Token: 0x17000B06 RID: 2822
		// (get) Token: 0x060027DC RID: 10204 RVA: 0x000812E8 File Offset: 0x0007F4E8
		// (set) Token: 0x060027DD RID: 10205 RVA: 0x00080D98 File Offset: 0x0007EF98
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

		// Token: 0x17000B07 RID: 2823
		// (get) Token: 0x060027DE RID: 10206 RVA: 0x00081310 File Offset: 0x0007F510
		// (set) Token: 0x060027DF RID: 10207 RVA: 0x00080E08 File Offset: 0x0007F008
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

		// Token: 0x17000B08 RID: 2824
		// (get) Token: 0x060027E0 RID: 10208 RVA: 0x00081338 File Offset: 0x0007F538
		// (set) Token: 0x060027E1 RID: 10209 RVA: 0x00080ED8 File Offset: 0x0007F0D8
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

		// Token: 0x17000B09 RID: 2825
		// (get) Token: 0x060027E2 RID: 10210 RVA: 0x000800BF File Offset: 0x0007E2BF
		// (set) Token: 0x060027E3 RID: 10211 RVA: 0x000800BF File Offset: 0x0007E2BF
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

		// Token: 0x17000B0A RID: 2826
		// (get) Token: 0x060027E4 RID: 10212 RVA: 0x000800E4 File Offset: 0x0007E2E4
		// (set) Token: 0x060027E5 RID: 10213 RVA: 0x000800E4 File Offset: 0x0007E2E4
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

		// Token: 0x17000B0B RID: 2827
		// (get) Token: 0x060027E6 RID: 10214 RVA: 0x00081360 File Offset: 0x0007F560
		// (set) Token: 0x060027E7 RID: 10215 RVA: 0x00081168 File Offset: 0x0007F368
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

		// Token: 0x060027E8 RID: 10216 RVA: 0x00081388 File Offset: 0x0007F588
		protected internal override void RenderChildren(HtmlTextWriter writer)
		{
			writer.WriteLine();
			int indent = writer.Indent;
			writer.Indent = indent + 1;
			base.RenderChildren(writer);
			indent = writer.Indent;
			writer.Indent = indent - 1;
		}

		// Token: 0x060027E9 RID: 10217 RVA: 0x00080F86 File Offset: 0x0007F186
		protected override void RenderEndTag(HtmlTextWriter writer)
		{
			base.RenderEndTag(writer);
			writer.WriteLine();
		}

		// Token: 0x060027EA RID: 10218 RVA: 0x000813C2 File Offset: 0x0007F5C2
		protected override ControlCollection CreateControlCollection()
		{
			return new HtmlTableRow.HtmlTableCellControlCollection(this);
		}

		// Token: 0x04001DDB RID: 7643
		private HtmlTableCellCollection cells;

		// Token: 0x02000992 RID: 2450
		protected class HtmlTableCellControlCollection : ControlCollection
		{
			// Token: 0x06006A78 RID: 27256 RVA: 0x00061BA0 File Offset: 0x0005FDA0
			internal HtmlTableCellControlCollection(Control owner) : base(owner)
			{
			}

			// Token: 0x06006A79 RID: 27257 RVA: 0x0017BDFC File Offset: 0x00179FFC
			public override void Add(Control child)
			{
				if (child is HtmlTableCell)
				{
					base.Add(child);
					return;
				}
				throw new ArgumentException(SR.GetString("Cannot_Have_Children_Of_Type", new object[]
				{
					"HtmlTableRow",
					child.GetType().Name.ToString(CultureInfo.InvariantCulture)
				}));
			}

			// Token: 0x06006A7A RID: 27258 RVA: 0x0017BE50 File Offset: 0x0017A050
			public override void AddAt(int index, Control child)
			{
				if (child is HtmlTableCell)
				{
					base.AddAt(index, child);
					return;
				}
				throw new ArgumentException(SR.GetString("Cannot_Have_Children_Of_Type", new object[]
				{
					"HtmlTableRow",
					child.GetType().Name.ToString(CultureInfo.InvariantCulture)
				}));
			}
		}
	}
}
