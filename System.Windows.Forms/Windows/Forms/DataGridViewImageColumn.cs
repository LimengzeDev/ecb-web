using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Text;

namespace System.Windows.Forms
{
	// Token: 0x020001F0 RID: 496
	[ToolboxBitmap(typeof(DataGridViewImageColumn), "DataGridViewImageColumn.bmp")]
	public class DataGridViewImageColumn : DataGridViewColumn
	{
		// Token: 0x06001E0A RID: 7690 RVA: 0x000956D9 File Offset: 0x000938D9
		public DataGridViewImageColumn() : this(false)
		{
		}

		// Token: 0x06001E0B RID: 7691 RVA: 0x000956E4 File Offset: 0x000938E4
		public DataGridViewImageColumn(bool valuesAreIcons) : base(new DataGridViewImageCell(valuesAreIcons))
		{
			DataGridViewCellStyle dataGridViewCellStyle = new DataGridViewCellStyle();
			dataGridViewCellStyle.AlignmentInternal = DataGridViewContentAlignment.MiddleCenter;
			if (valuesAreIcons)
			{
				dataGridViewCellStyle.NullValue = DataGridViewImageCell.ErrorIcon;
			}
			else
			{
				dataGridViewCellStyle.NullValue = DataGridViewImageCell.ErrorBitmap;
			}
			this.DefaultCellStyle = dataGridViewCellStyle;
		}

		// Token: 0x17000707 RID: 1799
		// (get) Token: 0x06001E0C RID: 7692 RVA: 0x000812D1 File Offset: 0x0007F4D1
		// (set) Token: 0x06001E0D RID: 7693 RVA: 0x0009572D File Offset: 0x0009392D
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override DataGridViewCell CellTemplate
		{
			get
			{
				return base.CellTemplate;
			}
			set
			{
				if (value != null && !(value is DataGridViewImageCell))
				{
					throw new InvalidCastException(SR.GetString("DataGridViewTypeColumn_WrongCellTemplateType", new object[]
					{
						"System.Windows.Forms.DataGridViewImageCell"
					}));
				}
				base.CellTemplate = value;
			}
		}

		// Token: 0x17000708 RID: 1800
		// (get) Token: 0x06001E0E RID: 7694 RVA: 0x0008130B File Offset: 0x0007F50B
		// (set) Token: 0x06001E0F RID: 7695 RVA: 0x00081313 File Offset: 0x0007F513
		[Browsable(true)]
		[SRCategory("CatAppearance")]
		[SRDescription("DataGridView_ColumnDefaultCellStyleDescr")]
		public override DataGridViewCellStyle DefaultCellStyle
		{
			get
			{
				return base.DefaultCellStyle;
			}
			set
			{
				base.DefaultCellStyle = value;
			}
		}

		// Token: 0x17000709 RID: 1801
		// (get) Token: 0x06001E10 RID: 7696 RVA: 0x0009575F File Offset: 0x0009395F
		// (set) Token: 0x06001E11 RID: 7697 RVA: 0x00095784 File Offset: 0x00093984
		[Browsable(true)]
		[DefaultValue("")]
		[SRCategory("CatAppearance")]
		[SRDescription("DataGridViewImageColumn_DescriptionDescr")]
		public string Description
		{
			get
			{
				if (this.CellTemplate == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewColumn_CellTemplateRequired"));
				}
				return this.ImageCellTemplate.Description;
			}
			set
			{
				if (this.CellTemplate == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewColumn_CellTemplateRequired"));
				}
				this.ImageCellTemplate.Description = value;
				if (base.DataGridView != null)
				{
					DataGridViewRowCollection rows = base.DataGridView.Rows;
					int count = rows.Count;
					for (int i = 0; i < count; i++)
					{
						DataGridViewRow dataGridViewRow = rows.SharedRow(i);
						DataGridViewImageCell dataGridViewImageCell = dataGridViewRow.Cells[base.Index] as DataGridViewImageCell;
						if (dataGridViewImageCell != null)
						{
							dataGridViewImageCell.Description = value;
						}
					}
				}
			}
		}

		// Token: 0x1700070A RID: 1802
		// (get) Token: 0x06001E12 RID: 7698 RVA: 0x00095808 File Offset: 0x00093A08
		// (set) Token: 0x06001E13 RID: 7699 RVA: 0x00095810 File Offset: 0x00093A10
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Icon Icon
		{
			get
			{
				return this.icon;
			}
			set
			{
				this.icon = value;
				if (base.DataGridView != null)
				{
					base.DataGridView.OnColumnCommonChange(base.Index);
				}
			}
		}

		// Token: 0x1700070B RID: 1803
		// (get) Token: 0x06001E14 RID: 7700 RVA: 0x00095832 File Offset: 0x00093A32
		// (set) Token: 0x06001E15 RID: 7701 RVA: 0x0009583A File Offset: 0x00093A3A
		[DefaultValue(null)]
		[SRCategory("CatAppearance")]
		[SRDescription("DataGridViewImageColumn_ImageDescr")]
		public Image Image
		{
			get
			{
				return this.image;
			}
			set
			{
				this.image = value;
				if (base.DataGridView != null)
				{
					base.DataGridView.OnColumnCommonChange(base.Index);
				}
			}
		}

		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x06001E16 RID: 7702 RVA: 0x0009585C File Offset: 0x00093A5C
		private DataGridViewImageCell ImageCellTemplate
		{
			get
			{
				return (DataGridViewImageCell)this.CellTemplate;
			}
		}

		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x06001E17 RID: 7703 RVA: 0x0009586C File Offset: 0x00093A6C
		// (set) Token: 0x06001E18 RID: 7704 RVA: 0x000958A4 File Offset: 0x00093AA4
		[DefaultValue(DataGridViewImageCellLayout.Normal)]
		[SRCategory("CatAppearance")]
		[SRDescription("DataGridViewImageColumn_ImageLayoutDescr")]
		public DataGridViewImageCellLayout ImageLayout
		{
			get
			{
				if (this.CellTemplate == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewColumn_CellTemplateRequired"));
				}
				DataGridViewImageCellLayout dataGridViewImageCellLayout = this.ImageCellTemplate.ImageLayout;
				if (dataGridViewImageCellLayout == DataGridViewImageCellLayout.NotSet)
				{
					dataGridViewImageCellLayout = DataGridViewImageCellLayout.Normal;
				}
				return dataGridViewImageCellLayout;
			}
			set
			{
				if (this.ImageLayout != value)
				{
					this.ImageCellTemplate.ImageLayout = value;
					if (base.DataGridView != null)
					{
						DataGridViewRowCollection rows = base.DataGridView.Rows;
						int count = rows.Count;
						for (int i = 0; i < count; i++)
						{
							DataGridViewRow dataGridViewRow = rows.SharedRow(i);
							DataGridViewImageCell dataGridViewImageCell = dataGridViewRow.Cells[base.Index] as DataGridViewImageCell;
							if (dataGridViewImageCell != null)
							{
								dataGridViewImageCell.ImageLayoutInternal = value;
							}
						}
						base.DataGridView.OnColumnCommonChange(base.Index);
					}
				}
			}
		}

		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x06001E19 RID: 7705 RVA: 0x0009592A File Offset: 0x00093B2A
		// (set) Token: 0x06001E1A RID: 7706 RVA: 0x00095950 File Offset: 0x00093B50
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool ValuesAreIcons
		{
			get
			{
				if (this.ImageCellTemplate == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewColumn_CellTemplateRequired"));
				}
				return this.ImageCellTemplate.ValueIsIcon;
			}
			set
			{
				if (this.ValuesAreIcons != value)
				{
					this.ImageCellTemplate.ValueIsIconInternal = value;
					if (base.DataGridView != null)
					{
						DataGridViewRowCollection rows = base.DataGridView.Rows;
						int count = rows.Count;
						for (int i = 0; i < count; i++)
						{
							DataGridViewRow dataGridViewRow = rows.SharedRow(i);
							DataGridViewImageCell dataGridViewImageCell = dataGridViewRow.Cells[base.Index] as DataGridViewImageCell;
							if (dataGridViewImageCell != null)
							{
								dataGridViewImageCell.ValueIsIconInternal = value;
							}
						}
						base.DataGridView.OnColumnCommonChange(base.Index);
					}
					if (value && this.DefaultCellStyle.NullValue is Bitmap && (Bitmap)this.DefaultCellStyle.NullValue == DataGridViewImageCell.ErrorBitmap)
					{
						this.DefaultCellStyle.NullValue = DataGridViewImageCell.ErrorIcon;
						return;
					}
					if (!value && this.DefaultCellStyle.NullValue is Icon && (Icon)this.DefaultCellStyle.NullValue == DataGridViewImageCell.ErrorIcon)
					{
						this.DefaultCellStyle.NullValue = DataGridViewImageCell.ErrorBitmap;
					}
				}
			}
		}

		// Token: 0x06001E1B RID: 7707 RVA: 0x00095A54 File Offset: 0x00093C54
		public override object Clone()
		{
			Type type = base.GetType();
			DataGridViewImageColumn dataGridViewImageColumn;
			if (type == DataGridViewImageColumn.columnType)
			{
				dataGridViewImageColumn = new DataGridViewImageColumn();
			}
			else
			{
				dataGridViewImageColumn = (DataGridViewImageColumn)Activator.CreateInstance(type);
			}
			if (dataGridViewImageColumn != null)
			{
				base.CloneInternal(dataGridViewImageColumn);
				dataGridViewImageColumn.Icon = this.icon;
				dataGridViewImageColumn.Image = this.image;
			}
			return dataGridViewImageColumn;
		}

		// Token: 0x06001E1C RID: 7708 RVA: 0x00095AAC File Offset: 0x00093CAC
		private bool ShouldSerializeDefaultCellStyle()
		{
			DataGridViewImageCell dataGridViewImageCell = this.CellTemplate as DataGridViewImageCell;
			if (dataGridViewImageCell == null)
			{
				return true;
			}
			if (!base.HasDefaultCellStyle)
			{
				return false;
			}
			object obj;
			if (dataGridViewImageCell.ValueIsIcon)
			{
				obj = DataGridViewImageCell.ErrorIcon;
			}
			else
			{
				obj = DataGridViewImageCell.ErrorBitmap;
			}
			DataGridViewCellStyle defaultCellStyle = this.DefaultCellStyle;
			return !defaultCellStyle.BackColor.IsEmpty || !defaultCellStyle.ForeColor.IsEmpty || !defaultCellStyle.SelectionBackColor.IsEmpty || !defaultCellStyle.SelectionForeColor.IsEmpty || defaultCellStyle.Font != null || !obj.Equals(defaultCellStyle.NullValue) || !defaultCellStyle.IsDataSourceNullValueDefault || !string.IsNullOrEmpty(defaultCellStyle.Format) || !defaultCellStyle.FormatProvider.Equals(CultureInfo.CurrentCulture) || defaultCellStyle.Alignment != DataGridViewContentAlignment.MiddleCenter || defaultCellStyle.WrapMode != DataGridViewTriState.NotSet || defaultCellStyle.Tag != null || !defaultCellStyle.Padding.Equals(Padding.Empty);
		}

		// Token: 0x06001E1D RID: 7709 RVA: 0x00095BB8 File Offset: 0x00093DB8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append("DataGridViewImageColumn { Name=");
			stringBuilder.Append(base.Name);
			stringBuilder.Append(", Index=");
			stringBuilder.Append(base.Index.ToString(CultureInfo.CurrentCulture));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}

		// Token: 0x04000D3E RID: 3390
		private static Type columnType = typeof(DataGridViewImageColumn);

		// Token: 0x04000D3F RID: 3391
		private Image image;

		// Token: 0x04000D40 RID: 3392
		private Icon icon;
	}
}
