using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004E1 RID: 1249
	[DefaultProperty("Rows")]
	[ParseChildren(true, "Rows")]
	[Designer("System.Web.UI.Design.WebControls.TableDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[SupportsEventValidation]
	public class Table : WebControl, IPostBackEventHandler
	{
		// Token: 0x06003E68 RID: 15976 RVA: 0x00088B72 File Offset: 0x00086D72
		public Table() : base(HtmlTextWriterTag.Table)
		{
		}

		// Token: 0x1700122C RID: 4652
		// (get) Token: 0x06003E69 RID: 15977 RVA: 0x0009621D File Offset: 0x0009441D
		// (set) Token: 0x06003E6A RID: 15978 RVA: 0x0009623D File Offset: 0x0009443D
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebSysDescription("Table_BackImageUrl")]
		public virtual string BackImageUrl
		{
			get
			{
				if (!base.ControlStyleCreated)
				{
					return string.Empty;
				}
				return ((TableStyle)base.ControlStyle).BackImageUrl;
			}
			set
			{
				((TableStyle)base.ControlStyle).BackImageUrl = value;
			}
		}

		// Token: 0x1700122D RID: 4653
		// (get) Token: 0x06003E6B RID: 15979 RVA: 0x000C921C File Offset: 0x000C741C
		// (set) Token: 0x06003E6C RID: 15980 RVA: 0x00085445 File Offset: 0x00083645
		[DefaultValue("")]
		[Localizable(true)]
		[WebCategory("Accessibility")]
		[WebSysDescription("Table_Caption")]
		public virtual string Caption
		{
			get
			{
				string text = (string)this.ViewState["Caption"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["Caption"] = value;
			}
		}

		// Token: 0x1700122E RID: 4654
		// (get) Token: 0x06003E6D RID: 15981 RVA: 0x000C924C File Offset: 0x000C744C
		// (set) Token: 0x06003E6E RID: 15982 RVA: 0x00085481 File Offset: 0x00083681
		[DefaultValue(TableCaptionAlign.NotSet)]
		[WebCategory("Accessibility")]
		[WebSysDescription("WebControl_CaptionAlign")]
		public virtual TableCaptionAlign CaptionAlign
		{
			get
			{
				object obj = this.ViewState["CaptionAlign"];
				if (obj == null)
				{
					return TableCaptionAlign.NotSet;
				}
				return (TableCaptionAlign)obj;
			}
			set
			{
				if (value < TableCaptionAlign.NotSet || value > TableCaptionAlign.Right)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["CaptionAlign"] = value;
			}
		}

		// Token: 0x1700122F RID: 4655
		// (get) Token: 0x06003E6F RID: 15983 RVA: 0x000854AC File Offset: 0x000836AC
		// (set) Token: 0x06003E70 RID: 15984 RVA: 0x000854C8 File Offset: 0x000836C8
		[WebCategory("Appearance")]
		[DefaultValue(-1)]
		[WebSysDescription("Table_CellPadding")]
		public virtual int CellPadding
		{
			get
			{
				if (!base.ControlStyleCreated)
				{
					return -1;
				}
				return ((TableStyle)base.ControlStyle).CellPadding;
			}
			set
			{
				((TableStyle)base.ControlStyle).CellPadding = value;
			}
		}

		// Token: 0x17001230 RID: 4656
		// (get) Token: 0x06003E71 RID: 15985 RVA: 0x0008E4EC File Offset: 0x0008C6EC
		// (set) Token: 0x06003E72 RID: 15986 RVA: 0x000854F7 File Offset: 0x000836F7
		[WebCategory("Appearance")]
		[DefaultValue(-1)]
		[WebSysDescription("Table_CellSpacing")]
		public virtual int CellSpacing
		{
			get
			{
				if (!base.ControlStyleCreated)
				{
					return -1;
				}
				return ((TableStyle)base.ControlStyle).CellSpacing;
			}
			set
			{
				((TableStyle)base.ControlStyle).CellSpacing = value;
			}
		}

		// Token: 0x17001231 RID: 4657
		// (get) Token: 0x06003E73 RID: 15987 RVA: 0x00098D24 File Offset: 0x00096F24
		// (set) Token: 0x06003E74 RID: 15988 RVA: 0x000856BA File Offset: 0x000838BA
		[WebCategory("Appearance")]
		[DefaultValue(GridLines.None)]
		[WebSysDescription("Table_GridLines")]
		public virtual GridLines GridLines
		{
			get
			{
				if (!base.ControlStyleCreated)
				{
					return GridLines.None;
				}
				return ((TableStyle)base.ControlStyle).GridLines;
			}
			set
			{
				((TableStyle)base.ControlStyle).GridLines = value;
			}
		}

		// Token: 0x17001232 RID: 4658
		// (get) Token: 0x06003E75 RID: 15989 RVA: 0x000C9275 File Offset: 0x000C7475
		// (set) Token: 0x06003E76 RID: 15990 RVA: 0x000C927D File Offset: 0x000C747D
		internal bool HasRowSections
		{
			get
			{
				return this._hasRowSections;
			}
			set
			{
				this._hasRowSections = value;
			}
		}

		// Token: 0x17001233 RID: 4659
		// (get) Token: 0x06003E77 RID: 15991 RVA: 0x000856CD File Offset: 0x000838CD
		// (set) Token: 0x06003E78 RID: 15992 RVA: 0x000856E9 File Offset: 0x000838E9
		[WebCategory("Layout")]
		[DefaultValue(HorizontalAlign.NotSet)]
		[WebSysDescription("Table_HorizontalAlign")]
		public virtual HorizontalAlign HorizontalAlign
		{
			get
			{
				if (!base.ControlStyleCreated)
				{
					return HorizontalAlign.NotSet;
				}
				return ((TableStyle)base.ControlStyle).HorizontalAlign;
			}
			set
			{
				((TableStyle)base.ControlStyle).HorizontalAlign = value;
			}
		}

		// Token: 0x17001234 RID: 4660
		// (get) Token: 0x06003E79 RID: 15993 RVA: 0x000851EC File Offset: 0x000833EC
		public override bool SupportsDisabledAttribute
		{
			get
			{
				return this.RenderingCompatibility < VersionUtil.Framework40;
			}
		}

		// Token: 0x17001235 RID: 4661
		// (get) Token: 0x06003E7A RID: 15994 RVA: 0x000C9286 File Offset: 0x000C7486
		[MergableProperty(false)]
		[WebSysDescription("Table_Rows")]
		[PersistenceMode(PersistenceMode.InnerDefaultProperty)]
		public virtual TableRowCollection Rows
		{
			get
			{
				if (this._rows == null)
				{
					this._rows = new TableRowCollection(this);
				}
				return this._rows;
			}
		}

		// Token: 0x06003E7B RID: 15995 RVA: 0x000C92A4 File Offset: 0x000C74A4
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			base.AddAttributesToRender(writer);
			if (base.ControlStyleCreated && (base.EnableLegacyRendering || writer is Html32TextWriter))
			{
				Color borderColor = this.BorderColor;
				if (!borderColor.IsEmpty)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Bordercolor, ColorTranslator.ToHtml(borderColor));
				}
			}
			string value = "0";
			bool flag = false;
			if (base.ControlStyleCreated)
			{
				Unit borderWidth = this.BorderWidth;
				GridLines gridLines = this.GridLines;
				if (gridLines != GridLines.None)
				{
					if (borderWidth.IsEmpty || borderWidth.Type != UnitType.Pixel)
					{
						value = "1";
						flag = true;
					}
					else
					{
						value = ((int)borderWidth.Value).ToString(NumberFormatInfo.InvariantInfo);
					}
				}
			}
			if (this.RenderingCompatibility < VersionUtil.Framework40 || flag)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Border, value);
			}
		}

		// Token: 0x06003E7C RID: 15996 RVA: 0x000C9360 File Offset: 0x000C7560
		protected override ControlCollection CreateControlCollection()
		{
			return new Table.RowControlCollection(this);
		}

		// Token: 0x06003E7D RID: 15997 RVA: 0x0008E649 File Offset: 0x0008C849
		protected override Style CreateControlStyle()
		{
			return new TableStyle(this.ViewState);
		}

		// Token: 0x06003E7E RID: 15998 RVA: 0x000C9368 File Offset: 0x000C7568
		protected virtual void RaisePostBackEvent(string argument)
		{
			base.ValidateEvent(this.UniqueID, argument);
			if (base.AdapterInternal != null)
			{
				IPostBackEventHandler postBackEventHandler = base.AdapterInternal as IPostBackEventHandler;
				if (postBackEventHandler != null)
				{
					postBackEventHandler.RaisePostBackEvent(argument);
				}
			}
		}

		// Token: 0x06003E7F RID: 15999 RVA: 0x000C93A0 File Offset: 0x000C75A0
		public override void RenderBeginTag(HtmlTextWriter writer)
		{
			base.RenderBeginTag(writer);
			string caption = this.Caption;
			if (caption.Length != 0)
			{
				TableCaptionAlign captionAlign = this.CaptionAlign;
				if (captionAlign != TableCaptionAlign.NotSet)
				{
					string value = "Right";
					switch (captionAlign)
					{
					case TableCaptionAlign.Top:
						value = "Top";
						break;
					case TableCaptionAlign.Bottom:
						value = "Bottom";
						break;
					case TableCaptionAlign.Left:
						value = "Left";
						break;
					}
					writer.AddAttribute(HtmlTextWriterAttribute.Align, value);
				}
				writer.RenderBeginTag(HtmlTextWriterTag.Caption);
				writer.Write(caption);
				writer.RenderEndTag();
			}
		}

		// Token: 0x06003E80 RID: 16000 RVA: 0x000C941C File Offset: 0x000C761C
		protected internal override void RenderContents(HtmlTextWriter writer)
		{
			TableRowCollection rows = this.Rows;
			int count = rows.Count;
			if (count > 0)
			{
				if (this.HasRowSections)
				{
					TableRowSection tableRowSection = TableRowSection.TableHeader;
					bool flag = false;
					foreach (object obj in rows)
					{
						TableRow tableRow = (TableRow)obj;
						if (tableRow.TableSection < tableRowSection)
						{
							throw new HttpException(SR.GetString("Table_SectionsMustBeInOrder", new object[]
							{
								this.ID
							}));
						}
						if (tableRowSection < tableRow.TableSection || (tableRow.TableSection == TableRowSection.TableHeader && !flag))
						{
							if (flag)
							{
								writer.RenderEndTag();
							}
							tableRowSection = tableRow.TableSection;
							flag = true;
							switch (tableRowSection)
							{
							case TableRowSection.TableHeader:
								writer.RenderBeginTag(HtmlTextWriterTag.Thead);
								break;
							case TableRowSection.TableBody:
								writer.RenderBeginTag(HtmlTextWriterTag.Tbody);
								break;
							case TableRowSection.TableFooter:
								writer.RenderBeginTag(HtmlTextWriterTag.Tfoot);
								break;
							}
						}
						tableRow.RenderControl(writer);
					}
					writer.RenderEndTag();
					return;
				}
				foreach (object obj2 in rows)
				{
					TableRow tableRow2 = (TableRow)obj2;
					tableRow2.RenderControl(writer);
				}
			}
		}

		// Token: 0x06003E81 RID: 16001 RVA: 0x000C9578 File Offset: 0x000C7778
		void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
		{
			this.RaisePostBackEvent(eventArgument);
		}

		// Token: 0x04002407 RID: 9223
		private TableRowCollection _rows;

		// Token: 0x04002408 RID: 9224
		private bool _hasRowSections;

		// Token: 0x020009C8 RID: 2504
		protected class RowControlCollection : ControlCollection
		{
			// Token: 0x06006C5F RID: 27743 RVA: 0x00061BA0 File Offset: 0x0005FDA0
			internal RowControlCollection(Control owner) : base(owner)
			{
			}

			// Token: 0x06006C60 RID: 27744 RVA: 0x001837F4 File Offset: 0x001819F4
			public override void Add(Control child)
			{
				if (child is TableRow)
				{
					base.Add(child);
					return;
				}
				throw new ArgumentException(SR.GetString("Cannot_Have_Children_Of_Type", new object[]
				{
					"Table",
					child.GetType().Name.ToString(CultureInfo.InvariantCulture)
				}));
			}

			// Token: 0x06006C61 RID: 27745 RVA: 0x00183848 File Offset: 0x00181A48
			public override void AddAt(int index, Control child)
			{
				if (child is TableRow)
				{
					base.AddAt(index, child);
					return;
				}
				throw new ArgumentException(SR.GetString("Cannot_Have_Children_Of_Type", new object[]
				{
					"Table",
					child.GetType().Name.ToString(CultureInfo.InvariantCulture)
				}));
			}
		}
	}
}
