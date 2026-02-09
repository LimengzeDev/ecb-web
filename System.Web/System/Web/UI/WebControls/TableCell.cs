using System;
using System.ComponentModel;
using System.Globalization;
using System.Text;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004E4 RID: 1252
	[Bindable(false)]
	[ControlBuilder(typeof(TableCellControlBuilder))]
	[DefaultProperty("Text")]
	[ParseChildren(false)]
	[ToolboxItem(false)]
	[Designer("System.Web.UI.Design.WebControls.PreviewControlDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public class TableCell : WebControl
	{
		// Token: 0x06003E84 RID: 16004 RVA: 0x000C9581 File Offset: 0x000C7781
		public TableCell() : this(HtmlTextWriterTag.Td)
		{
		}

		// Token: 0x06003E85 RID: 16005 RVA: 0x000C958B File Offset: 0x000C778B
		internal TableCell(HtmlTextWriterTag tagKey) : base(tagKey)
		{
			base.PreventAutoID();
		}

		// Token: 0x17001236 RID: 4662
		// (get) Token: 0x06003E86 RID: 16006 RVA: 0x000C959C File Offset: 0x000C779C
		// (set) Token: 0x06003E87 RID: 16007 RVA: 0x000C95D4 File Offset: 0x000C77D4
		[DefaultValue(null)]
		[TypeConverter(typeof(StringArrayConverter))]
		[WebCategory("Accessibility")]
		[WebSysDescription("TableCell_AssociatedHeaderCellID")]
		public virtual string[] AssociatedHeaderCellID
		{
			get
			{
				object obj = this.ViewState["AssociatedHeaderCellID"];
				if (obj == null)
				{
					return new string[0];
				}
				return (string[])((string[])obj).Clone();
			}
			set
			{
				if (value != null)
				{
					this.ViewState["AssociatedHeaderCellID"] = (string[])value.Clone();
					return;
				}
				this.ViewState["AssociatedHeaderCellID"] = null;
			}
		}

		// Token: 0x17001237 RID: 4663
		// (get) Token: 0x06003E88 RID: 16008 RVA: 0x000C9608 File Offset: 0x000C7808
		// (set) Token: 0x06003E89 RID: 16009 RVA: 0x000C9631 File Offset: 0x000C7831
		[WebCategory("Appearance")]
		[DefaultValue(0)]
		[WebSysDescription("TableCell_ColumnSpan")]
		public virtual int ColumnSpan
		{
			get
			{
				object obj = this.ViewState["ColumnSpan"];
				if (obj != null)
				{
					return (int)obj;
				}
				return 0;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["ColumnSpan"] = value;
			}
		}

		// Token: 0x17001238 RID: 4664
		// (get) Token: 0x06003E8A RID: 16010 RVA: 0x000C9658 File Offset: 0x000C7858
		// (set) Token: 0x06003E8B RID: 16011 RVA: 0x000C9674 File Offset: 0x000C7874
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

		// Token: 0x17001239 RID: 4665
		// (get) Token: 0x06003E8C RID: 16012 RVA: 0x000851EC File Offset: 0x000833EC
		public override bool SupportsDisabledAttribute
		{
			get
			{
				return this.RenderingCompatibility < VersionUtil.Framework40;
			}
		}

		// Token: 0x1700123A RID: 4666
		// (get) Token: 0x06003E8D RID: 16013 RVA: 0x000C9688 File Offset: 0x000C7888
		// (set) Token: 0x06003E8E RID: 16014 RVA: 0x000C96B1 File Offset: 0x000C78B1
		[WebCategory("Layout")]
		[DefaultValue(0)]
		[WebSysDescription("TableCell_RowSpan")]
		public virtual int RowSpan
		{
			get
			{
				object obj = this.ViewState["RowSpan"];
				if (obj != null)
				{
					return (int)obj;
				}
				return 0;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["RowSpan"] = value;
			}
		}

		// Token: 0x1700123B RID: 4667
		// (get) Token: 0x06003E8F RID: 16015 RVA: 0x000C96D8 File Offset: 0x000C78D8
		// (set) Token: 0x06003E90 RID: 16016 RVA: 0x000C9705 File Offset: 0x000C7905
		[Localizable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[PersistenceMode(PersistenceMode.InnerDefaultProperty)]
		[WebSysDescription("TableCell_Text")]
		public virtual string Text
		{
			get
			{
				object obj = this.ViewState["Text"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				if (this.HasControls())
				{
					this.Controls.Clear();
				}
				this.ViewState["Text"] = value;
			}
		}

		// Token: 0x1700123C RID: 4668
		// (get) Token: 0x06003E91 RID: 16017 RVA: 0x000C972B File Offset: 0x000C792B
		// (set) Token: 0x06003E92 RID: 16018 RVA: 0x000C9747 File Offset: 0x000C7947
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

		// Token: 0x1700123D RID: 4669
		// (get) Token: 0x06003E93 RID: 16019 RVA: 0x000C975A File Offset: 0x000C795A
		// (set) Token: 0x06003E94 RID: 16020 RVA: 0x000C9776 File Offset: 0x000C7976
		[WebCategory("Layout")]
		[DefaultValue(true)]
		[WebSysDescription("TableCell_Wrap")]
		public virtual bool Wrap
		{
			get
			{
				return !base.ControlStyleCreated || ((TableItemStyle)base.ControlStyle).Wrap;
			}
			set
			{
				((TableItemStyle)base.ControlStyle).Wrap = value;
			}
		}

		// Token: 0x06003E95 RID: 16021 RVA: 0x000C978C File Offset: 0x000C798C
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			base.AddAttributesToRender(writer);
			int num = this.ColumnSpan;
			if (num > 0)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Colspan, num.ToString(NumberFormatInfo.InvariantInfo));
			}
			num = this.RowSpan;
			if (num > 0)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Rowspan, num.ToString(NumberFormatInfo.InvariantInfo));
			}
			string[] associatedHeaderCellID = this.AssociatedHeaderCellID;
			if (associatedHeaderCellID.Length != 0)
			{
				bool flag = true;
				StringBuilder stringBuilder = new StringBuilder();
				Control namingContainer = this.NamingContainer;
				foreach (string text in associatedHeaderCellID)
				{
					TableHeaderCell tableHeaderCell = namingContainer.FindControl(text) as TableHeaderCell;
					if (tableHeaderCell == null)
					{
						throw new HttpException(SR.GetString("TableCell_AssociatedHeaderCellNotFound", new object[]
						{
							text
						}));
					}
					if (flag)
					{
						flag = false;
					}
					else
					{
						stringBuilder.Append(" ");
					}
					stringBuilder.Append(tableHeaderCell.ClientID);
				}
				string value = stringBuilder.ToString();
				if (!string.IsNullOrEmpty(value))
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Headers, value);
				}
			}
		}

		// Token: 0x06003E96 RID: 16022 RVA: 0x000C9884 File Offset: 0x000C7A84
		protected override void AddParsedSubObject(object obj)
		{
			if (this.HasControls())
			{
				base.AddParsedSubObject(obj);
				return;
			}
			if (obj is LiteralControl)
			{
				if (this._textSetByAddParsedSubObject)
				{
					this.Text += ((LiteralControl)obj).Text;
				}
				else
				{
					this.Text = ((LiteralControl)obj).Text;
				}
				this._textSetByAddParsedSubObject = true;
				return;
			}
			string text = this.Text;
			if (text.Length != 0)
			{
				this.Text = string.Empty;
				base.AddParsedSubObject(new LiteralControl(text));
			}
			base.AddParsedSubObject(obj);
		}

		// Token: 0x06003E97 RID: 16023 RVA: 0x000C9915 File Offset: 0x000C7B15
		protected override Style CreateControlStyle()
		{
			return new TableItemStyle(this.ViewState);
		}

		// Token: 0x06003E98 RID: 16024 RVA: 0x000C9922 File Offset: 0x000C7B22
		protected internal override void RenderContents(HtmlTextWriter writer)
		{
			if (base.HasRenderingData())
			{
				base.RenderContents(writer);
				return;
			}
			writer.Write(this.Text);
		}

		// Token: 0x0400240F RID: 9231
		private bool _textSetByAddParsedSubObject;
	}
}
