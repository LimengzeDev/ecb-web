using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Text;

namespace System.Windows.Forms
{
	// Token: 0x02000191 RID: 401
	[ToolboxBitmap(typeof(DataGridViewButtonColumn), "DataGridViewButtonColumn.bmp")]
	public class DataGridViewButtonColumn : DataGridViewColumn
	{
		// Token: 0x060019D5 RID: 6613 RVA: 0x000812A4 File Offset: 0x0007F4A4
		public DataGridViewButtonColumn() : base(new DataGridViewButtonCell())
		{
			this.DefaultCellStyle = new DataGridViewCellStyle
			{
				AlignmentInternal = DataGridViewContentAlignment.MiddleCenter
			};
		}

		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x060019D6 RID: 6614 RVA: 0x000812D1 File Offset: 0x0007F4D1
		// (set) Token: 0x060019D7 RID: 6615 RVA: 0x000812D9 File Offset: 0x0007F4D9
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
				if (value != null && !(value is DataGridViewButtonCell))
				{
					throw new InvalidCastException(SR.GetString("DataGridViewTypeColumn_WrongCellTemplateType", new object[]
					{
						"System.Windows.Forms.DataGridViewButtonCell"
					}));
				}
				base.CellTemplate = value;
			}
		}

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x060019D8 RID: 6616 RVA: 0x0008130B File Offset: 0x0007F50B
		// (set) Token: 0x060019D9 RID: 6617 RVA: 0x00081313 File Offset: 0x0007F513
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

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x060019DA RID: 6618 RVA: 0x0008131C File Offset: 0x0007F51C
		// (set) Token: 0x060019DB RID: 6619 RVA: 0x00081348 File Offset: 0x0007F548
		[DefaultValue(FlatStyle.Standard)]
		[SRCategory("CatAppearance")]
		[SRDescription("DataGridView_ButtonColumnFlatStyleDescr")]
		public FlatStyle FlatStyle
		{
			get
			{
				if (this.CellTemplate == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewColumn_CellTemplateRequired"));
				}
				return ((DataGridViewButtonCell)this.CellTemplate).FlatStyle;
			}
			set
			{
				if (this.FlatStyle != value)
				{
					((DataGridViewButtonCell)this.CellTemplate).FlatStyle = value;
					if (base.DataGridView != null)
					{
						DataGridViewRowCollection rows = base.DataGridView.Rows;
						int count = rows.Count;
						for (int i = 0; i < count; i++)
						{
							DataGridViewRow dataGridViewRow = rows.SharedRow(i);
							DataGridViewButtonCell dataGridViewButtonCell = dataGridViewRow.Cells[base.Index] as DataGridViewButtonCell;
							if (dataGridViewButtonCell != null)
							{
								dataGridViewButtonCell.FlatStyleInternal = value;
							}
						}
						base.DataGridView.OnColumnCommonChange(base.Index);
					}
				}
			}
		}

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x060019DC RID: 6620 RVA: 0x000813D3 File Offset: 0x0007F5D3
		// (set) Token: 0x060019DD RID: 6621 RVA: 0x000813DC File Offset: 0x0007F5DC
		[DefaultValue(null)]
		[SRCategory("CatAppearance")]
		[SRDescription("DataGridView_ButtonColumnTextDescr")]
		public string Text
		{
			get
			{
				return this.text;
			}
			set
			{
				if (!string.Equals(value, this.text, StringComparison.Ordinal))
				{
					this.text = value;
					if (base.DataGridView != null)
					{
						if (this.UseColumnTextForButtonValue)
						{
							base.DataGridView.OnColumnCommonChange(base.Index);
							return;
						}
						DataGridViewRowCollection rows = base.DataGridView.Rows;
						int count = rows.Count;
						for (int i = 0; i < count; i++)
						{
							DataGridViewRow dataGridViewRow = rows.SharedRow(i);
							DataGridViewButtonCell dataGridViewButtonCell = dataGridViewRow.Cells[base.Index] as DataGridViewButtonCell;
							if (dataGridViewButtonCell != null && dataGridViewButtonCell.UseColumnTextForButtonValue)
							{
								base.DataGridView.OnColumnCommonChange(base.Index);
								return;
							}
						}
						base.DataGridView.InvalidateColumn(base.Index);
					}
				}
			}
		}

		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x060019DE RID: 6622 RVA: 0x00081496 File Offset: 0x0007F696
		// (set) Token: 0x060019DF RID: 6623 RVA: 0x000814C0 File Offset: 0x0007F6C0
		[DefaultValue(false)]
		[SRCategory("CatAppearance")]
		[SRDescription("DataGridView_ButtonColumnUseColumnTextForButtonValueDescr")]
		public bool UseColumnTextForButtonValue
		{
			get
			{
				if (this.CellTemplate == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewColumn_CellTemplateRequired"));
				}
				return ((DataGridViewButtonCell)this.CellTemplate).UseColumnTextForButtonValue;
			}
			set
			{
				if (this.UseColumnTextForButtonValue != value)
				{
					((DataGridViewButtonCell)this.CellTemplate).UseColumnTextForButtonValueInternal = value;
					if (base.DataGridView != null)
					{
						DataGridViewRowCollection rows = base.DataGridView.Rows;
						int count = rows.Count;
						for (int i = 0; i < count; i++)
						{
							DataGridViewRow dataGridViewRow = rows.SharedRow(i);
							DataGridViewButtonCell dataGridViewButtonCell = dataGridViewRow.Cells[base.Index] as DataGridViewButtonCell;
							if (dataGridViewButtonCell != null)
							{
								dataGridViewButtonCell.UseColumnTextForButtonValueInternal = value;
							}
						}
						base.DataGridView.OnColumnCommonChange(base.Index);
					}
				}
			}
		}

		// Token: 0x060019E0 RID: 6624 RVA: 0x0008154C File Offset: 0x0007F74C
		public override object Clone()
		{
			Type type = base.GetType();
			DataGridViewButtonColumn dataGridViewButtonColumn;
			if (type == DataGridViewButtonColumn.columnType)
			{
				dataGridViewButtonColumn = new DataGridViewButtonColumn();
			}
			else
			{
				dataGridViewButtonColumn = (DataGridViewButtonColumn)Activator.CreateInstance(type);
			}
			if (dataGridViewButtonColumn != null)
			{
				base.CloneInternal(dataGridViewButtonColumn);
				dataGridViewButtonColumn.Text = this.text;
			}
			return dataGridViewButtonColumn;
		}

		// Token: 0x060019E1 RID: 6625 RVA: 0x00081598 File Offset: 0x0007F798
		private bool ShouldSerializeDefaultCellStyle()
		{
			if (!base.HasDefaultCellStyle)
			{
				return false;
			}
			DataGridViewCellStyle defaultCellStyle = this.DefaultCellStyle;
			return !defaultCellStyle.BackColor.IsEmpty || !defaultCellStyle.ForeColor.IsEmpty || !defaultCellStyle.SelectionBackColor.IsEmpty || !defaultCellStyle.SelectionForeColor.IsEmpty || defaultCellStyle.Font != null || !defaultCellStyle.IsNullValueDefault || !defaultCellStyle.IsDataSourceNullValueDefault || !string.IsNullOrEmpty(defaultCellStyle.Format) || !defaultCellStyle.FormatProvider.Equals(CultureInfo.CurrentCulture) || defaultCellStyle.Alignment != DataGridViewContentAlignment.MiddleCenter || defaultCellStyle.WrapMode != DataGridViewTriState.NotSet || defaultCellStyle.Tag != null || !defaultCellStyle.Padding.Equals(Padding.Empty);
		}

		// Token: 0x060019E2 RID: 6626 RVA: 0x00081674 File Offset: 0x0007F874
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append("DataGridViewButtonColumn { Name=");
			stringBuilder.Append(base.Name);
			stringBuilder.Append(", Index=");
			stringBuilder.Append(base.Index.ToString(CultureInfo.CurrentCulture));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}

		// Token: 0x04000BD7 RID: 3031
		private static Type columnType = typeof(DataGridViewButtonColumn);

		// Token: 0x04000BD8 RID: 3032
		private string text;
	}
}
