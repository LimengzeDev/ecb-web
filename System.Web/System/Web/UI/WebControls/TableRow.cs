using System;
using System.ComponentModel;
using System.Globalization;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004EB RID: 1259
	[Bindable(false)]
	[DefaultProperty("Cells")]
	[ParseChildren(true, "Cells")]
	[ToolboxItem(false)]
	[Designer("System.Web.UI.Design.WebControls.PreviewControlDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public class TableRow : WebControl
	{
		// Token: 0x06003ECA RID: 16074 RVA: 0x000CA0B8 File Offset: 0x000C82B8
		public TableRow() : base(HtmlTextWriterTag.Tr)
		{
			base.PreventAutoID();
		}

		// Token: 0x1700124C RID: 4684
		// (get) Token: 0x06003ECB RID: 16075 RVA: 0x000CA0C8 File Offset: 0x000C82C8
		[MergableProperty(false)]
		[WebSysDescription("TableRow_Cells")]
		[PersistenceMode(PersistenceMode.InnerDefaultProperty)]
		public virtual TableCellCollection Cells
		{
			get
			{
				if (this.cells == null)
				{
					this.cells = new TableCellCollection(this);
				}
				return this.cells;
			}
		}

		// Token: 0x1700124D RID: 4685
		// (get) Token: 0x06003ECC RID: 16076 RVA: 0x000C9658 File Offset: 0x000C7858
		// (set) Token: 0x06003ECD RID: 16077 RVA: 0x000C9674 File Offset: 0x000C7874
		[WebCategory("Layout")]
		[DefaultValue(HorizontalAlign.NotSet)]
		[WebSysDescription("TableItem_HorizontalAlign")]
		public virtual HorizontalAlign HorizontalAlign
		{
			get
			{
				if (!base.ControlStyleCreated)
				{
					return HorizontalAlign.NotSet;
				}
				return ((TableItemStyle)base.ControlStyle).HorizontalAlign;
			}
			set
			{
				((TableItemStyle)base.ControlStyle).HorizontalAlign = value;
			}
		}

		// Token: 0x1700124E RID: 4686
		// (get) Token: 0x06003ECE RID: 16078 RVA: 0x000851EC File Offset: 0x000833EC
		public override bool SupportsDisabledAttribute
		{
			get
			{
				return this.RenderingCompatibility < VersionUtil.Framework40;
			}
		}

		// Token: 0x1700124F RID: 4687
		// (get) Token: 0x06003ECF RID: 16079 RVA: 0x000CA0E4 File Offset: 0x000C82E4
		// (set) Token: 0x06003ED0 RID: 16080 RVA: 0x000CA110 File Offset: 0x000C8310
		[WebCategory("Accessibility")]
		[DefaultValue(TableRowSection.TableBody)]
		[WebSysDescription("TableRow_TableSection")]
		public virtual TableRowSection TableSection
		{
			get
			{
				object obj = this.ViewState["TableSection"];
				if (obj != null)
				{
					return (TableRowSection)obj;
				}
				return TableRowSection.TableBody;
			}
			set
			{
				if (value < TableRowSection.TableHeader || value > TableRowSection.TableFooter)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["TableSection"] = value;
				if (value != TableRowSection.TableBody)
				{
					Control parent = this.Parent;
					if (parent != null)
					{
						Table table = parent as Table;
						if (table != null)
						{
							table.HasRowSections = true;
						}
					}
				}
			}
		}

		// Token: 0x17001250 RID: 4688
		// (get) Token: 0x06003ED1 RID: 16081 RVA: 0x000C972B File Offset: 0x000C792B
		// (set) Token: 0x06003ED2 RID: 16082 RVA: 0x000C9747 File Offset: 0x000C7947
		[WebCategory("Layout")]
		[DefaultValue(VerticalAlign.NotSet)]
		[WebSysDescription("TableItem_VerticalAlign")]
		public virtual VerticalAlign VerticalAlign
		{
			get
			{
				if (!base.ControlStyleCreated)
				{
					return VerticalAlign.NotSet;
				}
				return ((TableItemStyle)base.ControlStyle).VerticalAlign;
			}
			set
			{
				((TableItemStyle)base.ControlStyle).VerticalAlign = value;
			}
		}

		// Token: 0x06003ED3 RID: 16083 RVA: 0x000C9915 File Offset: 0x000C7B15
		protected override Style CreateControlStyle()
		{
			return new TableItemStyle(this.ViewState);
		}

		// Token: 0x06003ED4 RID: 16084 RVA: 0x000CA165 File Offset: 0x000C8365
		protected override ControlCollection CreateControlCollection()
		{
			return new TableRow.CellControlCollection(this);
		}

		// Token: 0x04002418 RID: 9240
		private TableCellCollection cells;

		// Token: 0x020009C9 RID: 2505
		protected class CellControlCollection : ControlCollection
		{
			// Token: 0x06006C62 RID: 27746 RVA: 0x00061BA0 File Offset: 0x0005FDA0
			internal CellControlCollection(Control owner) : base(owner)
			{
			}

			// Token: 0x06006C63 RID: 27747 RVA: 0x0018389C File Offset: 0x00181A9C
			public override void Add(Control child)
			{
				if (child is TableCell)
				{
					base.Add(child);
					return;
				}
				throw new ArgumentException(SR.GetString("Cannot_Have_Children_Of_Type", new object[]
				{
					"TableRow",
					child.GetType().Name.ToString(CultureInfo.InvariantCulture)
				}));
			}

			// Token: 0x06006C64 RID: 27748 RVA: 0x001838F0 File Offset: 0x00181AF0
			public override void AddAt(int index, Control child)
			{
				if (child is TableCell)
				{
					base.AddAt(index, child);
					return;
				}
				throw new ArgumentException(SR.GetString("Cannot_Have_Children_Of_Type", new object[]
				{
					"TableRow",
					child.GetType().Name.ToString(CultureInfo.InvariantCulture)
				}));
			}
		}
	}
}
