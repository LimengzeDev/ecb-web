using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Text;

namespace System.Windows.Forms
{
	// Token: 0x020001AC RID: 428
	[ToolboxBitmap(typeof(DataGridViewCheckBoxColumn), "DataGridViewCheckBoxColumn.bmp")]
	public class DataGridViewCheckBoxColumn : DataGridViewColumn
	{
		// Token: 0x06001BB5 RID: 7093 RVA: 0x0008AD51 File Offset: 0x00088F51
		public DataGridViewCheckBoxColumn() : this(false)
		{
		}

		// Token: 0x06001BB6 RID: 7094 RVA: 0x0008AD5C File Offset: 0x00088F5C
		public DataGridViewCheckBoxColumn(bool threeState) : base(new DataGridViewCheckBoxCell(threeState))
		{
			DataGridViewCellStyle dataGridViewCellStyle = new DataGridViewCellStyle();
			dataGridViewCellStyle.AlignmentInternal = DataGridViewContentAlignment.MiddleCenter;
			if (threeState)
			{
				dataGridViewCellStyle.NullValue = CheckState.Indeterminate;
			}
			else
			{
				dataGridViewCellStyle.NullValue = false;
			}
			this.DefaultCellStyle = dataGridViewCellStyle;
		}

		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x06001BB7 RID: 7095 RVA: 0x000812D1 File Offset: 0x0007F4D1
		// (set) Token: 0x06001BB8 RID: 7096 RVA: 0x0008ADA7 File Offset: 0x00088FA7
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
				if (value != null && !(value is DataGridViewCheckBoxCell))
				{
					throw new InvalidCastException(SR.GetString("DataGridViewTypeColumn_WrongCellTemplateType", new object[]
					{
						"System.Windows.Forms.DataGridViewCheckBoxCell"
					}));
				}
				base.CellTemplate = value;
			}
		}

		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x06001BB9 RID: 7097 RVA: 0x0008ADD9 File Offset: 0x00088FD9
		private DataGridViewCheckBoxCell CheckBoxCellTemplate
		{
			get
			{
				return (DataGridViewCheckBoxCell)this.CellTemplate;
			}
		}

		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x06001BBA RID: 7098 RVA: 0x0008130B File Offset: 0x0007F50B
		// (set) Token: 0x06001BBB RID: 7099 RVA: 0x00081313 File Offset: 0x0007F513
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

		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x06001BBC RID: 7100 RVA: 0x0008ADE6 File Offset: 0x00088FE6
		// (set) Token: 0x06001BBD RID: 7101 RVA: 0x0008AE0C File Offset: 0x0008900C
		[DefaultValue(null)]
		[SRCategory("CatData")]
		[SRDescription("DataGridView_CheckBoxColumnFalseValueDescr")]
		[TypeConverter(typeof(StringConverter))]
		public object FalseValue
		{
			get
			{
				if (this.CheckBoxCellTemplate == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewColumn_CellTemplateRequired"));
				}
				return this.CheckBoxCellTemplate.FalseValue;
			}
			set
			{
				if (this.FalseValue != value)
				{
					this.CheckBoxCellTemplate.FalseValueInternal = value;
					if (base.DataGridView != null)
					{
						DataGridViewRowCollection rows = base.DataGridView.Rows;
						int count = rows.Count;
						for (int i = 0; i < count; i++)
						{
							DataGridViewRow dataGridViewRow = rows.SharedRow(i);
							DataGridViewCheckBoxCell dataGridViewCheckBoxCell = dataGridViewRow.Cells[base.Index] as DataGridViewCheckBoxCell;
							if (dataGridViewCheckBoxCell != null)
							{
								dataGridViewCheckBoxCell.FalseValueInternal = value;
							}
						}
						base.DataGridView.InvalidateColumn(base.Index);
					}
				}
			}
		}

		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x06001BBE RID: 7102 RVA: 0x0008AE92 File Offset: 0x00089092
		// (set) Token: 0x06001BBF RID: 7103 RVA: 0x0008AEB8 File Offset: 0x000890B8
		[DefaultValue(FlatStyle.Standard)]
		[SRCategory("CatAppearance")]
		[SRDescription("DataGridView_CheckBoxColumnFlatStyleDescr")]
		public FlatStyle FlatStyle
		{
			get
			{
				if (this.CheckBoxCellTemplate == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewColumn_CellTemplateRequired"));
				}
				return this.CheckBoxCellTemplate.FlatStyle;
			}
			set
			{
				if (this.FlatStyle != value)
				{
					this.CheckBoxCellTemplate.FlatStyle = value;
					if (base.DataGridView != null)
					{
						DataGridViewRowCollection rows = base.DataGridView.Rows;
						int count = rows.Count;
						for (int i = 0; i < count; i++)
						{
							DataGridViewRow dataGridViewRow = rows.SharedRow(i);
							DataGridViewCheckBoxCell dataGridViewCheckBoxCell = dataGridViewRow.Cells[base.Index] as DataGridViewCheckBoxCell;
							if (dataGridViewCheckBoxCell != null)
							{
								dataGridViewCheckBoxCell.FlatStyleInternal = value;
							}
						}
						base.DataGridView.OnColumnCommonChange(base.Index);
					}
				}
			}
		}

		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x06001BC0 RID: 7104 RVA: 0x0008AF3E File Offset: 0x0008913E
		// (set) Token: 0x06001BC1 RID: 7105 RVA: 0x0008AF64 File Offset: 0x00089164
		[DefaultValue(null)]
		[SRCategory("CatData")]
		[SRDescription("DataGridView_CheckBoxColumnIndeterminateValueDescr")]
		[TypeConverter(typeof(StringConverter))]
		public object IndeterminateValue
		{
			get
			{
				if (this.CheckBoxCellTemplate == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewColumn_CellTemplateRequired"));
				}
				return this.CheckBoxCellTemplate.IndeterminateValue;
			}
			set
			{
				if (this.IndeterminateValue != value)
				{
					this.CheckBoxCellTemplate.IndeterminateValueInternal = value;
					if (base.DataGridView != null)
					{
						DataGridViewRowCollection rows = base.DataGridView.Rows;
						int count = rows.Count;
						for (int i = 0; i < count; i++)
						{
							DataGridViewRow dataGridViewRow = rows.SharedRow(i);
							DataGridViewCheckBoxCell dataGridViewCheckBoxCell = dataGridViewRow.Cells[base.Index] as DataGridViewCheckBoxCell;
							if (dataGridViewCheckBoxCell != null)
							{
								dataGridViewCheckBoxCell.IndeterminateValueInternal = value;
							}
						}
						base.DataGridView.InvalidateColumn(base.Index);
					}
				}
			}
		}

		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x06001BC2 RID: 7106 RVA: 0x0008AFEA File Offset: 0x000891EA
		// (set) Token: 0x06001BC3 RID: 7107 RVA: 0x0008B010 File Offset: 0x00089210
		[DefaultValue(false)]
		[SRCategory("CatBehavior")]
		[SRDescription("DataGridView_CheckBoxColumnThreeStateDescr")]
		public bool ThreeState
		{
			get
			{
				if (this.CheckBoxCellTemplate == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewColumn_CellTemplateRequired"));
				}
				return this.CheckBoxCellTemplate.ThreeState;
			}
			set
			{
				if (this.ThreeState != value)
				{
					this.CheckBoxCellTemplate.ThreeStateInternal = value;
					if (base.DataGridView != null)
					{
						DataGridViewRowCollection rows = base.DataGridView.Rows;
						int count = rows.Count;
						for (int i = 0; i < count; i++)
						{
							DataGridViewRow dataGridViewRow = rows.SharedRow(i);
							DataGridViewCheckBoxCell dataGridViewCheckBoxCell = dataGridViewRow.Cells[base.Index] as DataGridViewCheckBoxCell;
							if (dataGridViewCheckBoxCell != null)
							{
								dataGridViewCheckBoxCell.ThreeStateInternal = value;
							}
						}
						base.DataGridView.InvalidateColumn(base.Index);
					}
					if (value && this.DefaultCellStyle.NullValue is bool && !(bool)this.DefaultCellStyle.NullValue)
					{
						this.DefaultCellStyle.NullValue = CheckState.Indeterminate;
						return;
					}
					if (!value && this.DefaultCellStyle.NullValue is CheckState && (CheckState)this.DefaultCellStyle.NullValue == CheckState.Indeterminate)
					{
						this.DefaultCellStyle.NullValue = false;
					}
				}
			}
		}

		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x06001BC4 RID: 7108 RVA: 0x0008B10B File Offset: 0x0008930B
		// (set) Token: 0x06001BC5 RID: 7109 RVA: 0x0008B130 File Offset: 0x00089330
		[DefaultValue(null)]
		[SRCategory("CatData")]
		[SRDescription("DataGridView_CheckBoxColumnTrueValueDescr")]
		[TypeConverter(typeof(StringConverter))]
		public object TrueValue
		{
			get
			{
				if (this.CheckBoxCellTemplate == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewColumn_CellTemplateRequired"));
				}
				return this.CheckBoxCellTemplate.TrueValue;
			}
			set
			{
				if (this.TrueValue != value)
				{
					this.CheckBoxCellTemplate.TrueValueInternal = value;
					if (base.DataGridView != null)
					{
						DataGridViewRowCollection rows = base.DataGridView.Rows;
						int count = rows.Count;
						for (int i = 0; i < count; i++)
						{
							DataGridViewRow dataGridViewRow = rows.SharedRow(i);
							DataGridViewCheckBoxCell dataGridViewCheckBoxCell = dataGridViewRow.Cells[base.Index] as DataGridViewCheckBoxCell;
							if (dataGridViewCheckBoxCell != null)
							{
								dataGridViewCheckBoxCell.TrueValueInternal = value;
							}
						}
						base.DataGridView.InvalidateColumn(base.Index);
					}
				}
			}
		}

		// Token: 0x06001BC6 RID: 7110 RVA: 0x0008B1B8 File Offset: 0x000893B8
		private bool ShouldSerializeDefaultCellStyle()
		{
			DataGridViewCheckBoxCell dataGridViewCheckBoxCell = this.CellTemplate as DataGridViewCheckBoxCell;
			if (dataGridViewCheckBoxCell == null)
			{
				return true;
			}
			object obj;
			if (dataGridViewCheckBoxCell.ThreeState)
			{
				obj = CheckState.Indeterminate;
			}
			else
			{
				obj = false;
			}
			if (!base.HasDefaultCellStyle)
			{
				return false;
			}
			DataGridViewCellStyle defaultCellStyle = this.DefaultCellStyle;
			return !defaultCellStyle.BackColor.IsEmpty || !defaultCellStyle.ForeColor.IsEmpty || !defaultCellStyle.SelectionBackColor.IsEmpty || !defaultCellStyle.SelectionForeColor.IsEmpty || defaultCellStyle.Font != null || !defaultCellStyle.NullValue.Equals(obj) || !defaultCellStyle.IsDataSourceNullValueDefault || !string.IsNullOrEmpty(defaultCellStyle.Format) || !defaultCellStyle.FormatProvider.Equals(CultureInfo.CurrentCulture) || defaultCellStyle.Alignment != DataGridViewContentAlignment.MiddleCenter || defaultCellStyle.WrapMode != DataGridViewTriState.NotSet || defaultCellStyle.Tag != null || !defaultCellStyle.Padding.Equals(Padding.Empty);
		}

		// Token: 0x06001BC7 RID: 7111 RVA: 0x0008B2C4 File Offset: 0x000894C4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append("DataGridViewCheckBoxColumn { Name=");
			stringBuilder.Append(base.Name);
			stringBuilder.Append(", Index=");
			stringBuilder.Append(base.Index.ToString(CultureInfo.CurrentCulture));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}
}
