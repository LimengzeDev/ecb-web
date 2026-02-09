using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;
using System.Text;

namespace System.Windows.Forms
{
	// Token: 0x020001B8 RID: 440
	[Designer("System.Windows.Forms.Design.DataGridViewComboBoxColumnDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ToolboxBitmap(typeof(DataGridViewComboBoxColumn), "DataGridViewComboBoxColumn.bmp")]
	public class DataGridViewComboBoxColumn : DataGridViewColumn
	{
		// Token: 0x06001CD4 RID: 7380 RVA: 0x00092C1D File Offset: 0x00090E1D
		public DataGridViewComboBoxColumn() : base(new DataGridViewComboBoxCell())
		{
			((DataGridViewComboBoxCell)base.CellTemplate).TemplateComboBoxColumn = this;
		}

		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x06001CD5 RID: 7381 RVA: 0x00092C3B File Offset: 0x00090E3B
		// (set) Token: 0x06001CD6 RID: 7382 RVA: 0x00092C60 File Offset: 0x00090E60
		[Browsable(true)]
		[DefaultValue(true)]
		[SRCategory("CatBehavior")]
		[SRDescription("DataGridView_ComboBoxColumnAutoCompleteDescr")]
		public bool AutoComplete
		{
			get
			{
				if (this.ComboBoxCellTemplate == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewColumn_CellTemplateRequired"));
				}
				return this.ComboBoxCellTemplate.AutoComplete;
			}
			set
			{
				if (this.AutoComplete != value)
				{
					this.ComboBoxCellTemplate.AutoComplete = value;
					if (base.DataGridView != null)
					{
						DataGridViewRowCollection rows = base.DataGridView.Rows;
						int count = rows.Count;
						for (int i = 0; i < count; i++)
						{
							DataGridViewRow dataGridViewRow = rows.SharedRow(i);
							DataGridViewComboBoxCell dataGridViewComboBoxCell = dataGridViewRow.Cells[base.Index] as DataGridViewComboBoxCell;
							if (dataGridViewComboBoxCell != null)
							{
								dataGridViewComboBoxCell.AutoComplete = value;
							}
						}
					}
				}
			}
		}

		// Token: 0x170006C8 RID: 1736
		// (get) Token: 0x06001CD7 RID: 7383 RVA: 0x000812D1 File Offset: 0x0007F4D1
		// (set) Token: 0x06001CD8 RID: 7384 RVA: 0x00092CD8 File Offset: 0x00090ED8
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
				DataGridViewComboBoxCell dataGridViewComboBoxCell = value as DataGridViewComboBoxCell;
				if (value != null && dataGridViewComboBoxCell == null)
				{
					throw new InvalidCastException(SR.GetString("DataGridViewTypeColumn_WrongCellTemplateType", new object[]
					{
						"System.Windows.Forms.DataGridViewComboBoxCell"
					}));
				}
				base.CellTemplate = value;
				if (value != null)
				{
					dataGridViewComboBoxCell.TemplateComboBoxColumn = this;
				}
			}
		}

		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x06001CD9 RID: 7385 RVA: 0x00092D21 File Offset: 0x00090F21
		private DataGridViewComboBoxCell ComboBoxCellTemplate
		{
			get
			{
				return (DataGridViewComboBoxCell)this.CellTemplate;
			}
		}

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x06001CDA RID: 7386 RVA: 0x00092D2E File Offset: 0x00090F2E
		// (set) Token: 0x06001CDB RID: 7387 RVA: 0x00092D54 File Offset: 0x00090F54
		[DefaultValue(null)]
		[SRCategory("CatData")]
		[SRDescription("DataGridView_ComboBoxColumnDataSourceDescr")]
		[RefreshProperties(RefreshProperties.Repaint)]
		[AttributeProvider(typeof(IListSource))]
		public object DataSource
		{
			get
			{
				if (this.ComboBoxCellTemplate == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewColumn_CellTemplateRequired"));
				}
				return this.ComboBoxCellTemplate.DataSource;
			}
			set
			{
				if (this.ComboBoxCellTemplate == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewColumn_CellTemplateRequired"));
				}
				this.ComboBoxCellTemplate.DataSource = value;
				if (base.DataGridView != null)
				{
					DataGridViewRowCollection rows = base.DataGridView.Rows;
					int count = rows.Count;
					for (int i = 0; i < count; i++)
					{
						DataGridViewRow dataGridViewRow = rows.SharedRow(i);
						DataGridViewComboBoxCell dataGridViewComboBoxCell = dataGridViewRow.Cells[base.Index] as DataGridViewComboBoxCell;
						if (dataGridViewComboBoxCell != null)
						{
							dataGridViewComboBoxCell.DataSource = value;
						}
					}
					base.DataGridView.OnColumnCommonChange(base.Index);
				}
			}
		}

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x06001CDC RID: 7388 RVA: 0x00092DE9 File Offset: 0x00090FE9
		// (set) Token: 0x06001CDD RID: 7389 RVA: 0x00092E10 File Offset: 0x00091010
		[DefaultValue("")]
		[SRCategory("CatData")]
		[SRDescription("DataGridView_ComboBoxColumnDisplayMemberDescr")]
		[TypeConverter("System.Windows.Forms.Design.DataMemberFieldConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[Editor("System.Windows.Forms.Design.DataMemberFieldEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		public string DisplayMember
		{
			get
			{
				if (this.ComboBoxCellTemplate == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewColumn_CellTemplateRequired"));
				}
				return this.ComboBoxCellTemplate.DisplayMember;
			}
			set
			{
				if (this.ComboBoxCellTemplate == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewColumn_CellTemplateRequired"));
				}
				this.ComboBoxCellTemplate.DisplayMember = value;
				if (base.DataGridView != null)
				{
					DataGridViewRowCollection rows = base.DataGridView.Rows;
					int count = rows.Count;
					for (int i = 0; i < count; i++)
					{
						DataGridViewRow dataGridViewRow = rows.SharedRow(i);
						DataGridViewComboBoxCell dataGridViewComboBoxCell = dataGridViewRow.Cells[base.Index] as DataGridViewComboBoxCell;
						if (dataGridViewComboBoxCell != null)
						{
							dataGridViewComboBoxCell.DisplayMember = value;
						}
					}
					base.DataGridView.OnColumnCommonChange(base.Index);
				}
			}
		}

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x06001CDE RID: 7390 RVA: 0x00092EA5 File Offset: 0x000910A5
		// (set) Token: 0x06001CDF RID: 7391 RVA: 0x00092ECC File Offset: 0x000910CC
		[DefaultValue(DataGridViewComboBoxDisplayStyle.DropDownButton)]
		[SRCategory("CatAppearance")]
		[SRDescription("DataGridView_ComboBoxColumnDisplayStyleDescr")]
		public DataGridViewComboBoxDisplayStyle DisplayStyle
		{
			get
			{
				if (this.ComboBoxCellTemplate == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewColumn_CellTemplateRequired"));
				}
				return this.ComboBoxCellTemplate.DisplayStyle;
			}
			set
			{
				if (this.ComboBoxCellTemplate == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewColumn_CellTemplateRequired"));
				}
				this.ComboBoxCellTemplate.DisplayStyle = value;
				if (base.DataGridView != null)
				{
					DataGridViewRowCollection rows = base.DataGridView.Rows;
					int count = rows.Count;
					for (int i = 0; i < count; i++)
					{
						DataGridViewRow dataGridViewRow = rows.SharedRow(i);
						DataGridViewComboBoxCell dataGridViewComboBoxCell = dataGridViewRow.Cells[base.Index] as DataGridViewComboBoxCell;
						if (dataGridViewComboBoxCell != null)
						{
							dataGridViewComboBoxCell.DisplayStyleInternal = value;
						}
					}
					base.DataGridView.InvalidateColumn(base.Index);
				}
			}
		}

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x06001CE0 RID: 7392 RVA: 0x00092F61 File Offset: 0x00091161
		// (set) Token: 0x06001CE1 RID: 7393 RVA: 0x00092F88 File Offset: 0x00091188
		[DefaultValue(false)]
		[SRCategory("CatAppearance")]
		[SRDescription("DataGridView_ComboBoxColumnDisplayStyleForCurrentCellOnlyDescr")]
		public bool DisplayStyleForCurrentCellOnly
		{
			get
			{
				if (this.ComboBoxCellTemplate == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewColumn_CellTemplateRequired"));
				}
				return this.ComboBoxCellTemplate.DisplayStyleForCurrentCellOnly;
			}
			set
			{
				if (this.ComboBoxCellTemplate == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewColumn_CellTemplateRequired"));
				}
				this.ComboBoxCellTemplate.DisplayStyleForCurrentCellOnly = value;
				if (base.DataGridView != null)
				{
					DataGridViewRowCollection rows = base.DataGridView.Rows;
					int count = rows.Count;
					for (int i = 0; i < count; i++)
					{
						DataGridViewRow dataGridViewRow = rows.SharedRow(i);
						DataGridViewComboBoxCell dataGridViewComboBoxCell = dataGridViewRow.Cells[base.Index] as DataGridViewComboBoxCell;
						if (dataGridViewComboBoxCell != null)
						{
							dataGridViewComboBoxCell.DisplayStyleForCurrentCellOnlyInternal = value;
						}
					}
					base.DataGridView.InvalidateColumn(base.Index);
				}
			}
		}

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x06001CE2 RID: 7394 RVA: 0x0009301D File Offset: 0x0009121D
		// (set) Token: 0x06001CE3 RID: 7395 RVA: 0x00093044 File Offset: 0x00091244
		[DefaultValue(1)]
		[SRCategory("CatBehavior")]
		[SRDescription("DataGridView_ComboBoxColumnDropDownWidthDescr")]
		public int DropDownWidth
		{
			get
			{
				if (this.ComboBoxCellTemplate == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewColumn_CellTemplateRequired"));
				}
				return this.ComboBoxCellTemplate.DropDownWidth;
			}
			set
			{
				if (this.DropDownWidth != value)
				{
					this.ComboBoxCellTemplate.DropDownWidth = value;
					if (base.DataGridView != null)
					{
						DataGridViewRowCollection rows = base.DataGridView.Rows;
						int count = rows.Count;
						for (int i = 0; i < count; i++)
						{
							DataGridViewRow dataGridViewRow = rows.SharedRow(i);
							DataGridViewComboBoxCell dataGridViewComboBoxCell = dataGridViewRow.Cells[base.Index] as DataGridViewComboBoxCell;
							if (dataGridViewComboBoxCell != null)
							{
								dataGridViewComboBoxCell.DropDownWidth = value;
							}
						}
					}
				}
			}
		}

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x06001CE4 RID: 7396 RVA: 0x000930B9 File Offset: 0x000912B9
		// (set) Token: 0x06001CE5 RID: 7397 RVA: 0x000930E4 File Offset: 0x000912E4
		[DefaultValue(FlatStyle.Standard)]
		[SRCategory("CatAppearance")]
		[SRDescription("DataGridView_ComboBoxColumnFlatStyleDescr")]
		public FlatStyle FlatStyle
		{
			get
			{
				if (this.CellTemplate == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewColumn_CellTemplateRequired"));
				}
				return ((DataGridViewComboBoxCell)this.CellTemplate).FlatStyle;
			}
			set
			{
				if (this.FlatStyle != value)
				{
					((DataGridViewComboBoxCell)this.CellTemplate).FlatStyle = value;
					if (base.DataGridView != null)
					{
						DataGridViewRowCollection rows = base.DataGridView.Rows;
						int count = rows.Count;
						for (int i = 0; i < count; i++)
						{
							DataGridViewRow dataGridViewRow = rows.SharedRow(i);
							DataGridViewComboBoxCell dataGridViewComboBoxCell = dataGridViewRow.Cells[base.Index] as DataGridViewComboBoxCell;
							if (dataGridViewComboBoxCell != null)
							{
								dataGridViewComboBoxCell.FlatStyleInternal = value;
							}
						}
						base.DataGridView.OnColumnCommonChange(base.Index);
					}
				}
			}
		}

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x06001CE6 RID: 7398 RVA: 0x0009316F File Offset: 0x0009136F
		[Editor("System.Windows.Forms.Design.StringCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[SRCategory("CatData")]
		[SRDescription("DataGridView_ComboBoxColumnItemsDescr")]
		public DataGridViewComboBoxCell.ObjectCollection Items
		{
			get
			{
				if (this.ComboBoxCellTemplate == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewColumn_CellTemplateRequired"));
				}
				return this.ComboBoxCellTemplate.GetItems(base.DataGridView);
			}
		}

		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x06001CE7 RID: 7399 RVA: 0x0009319A File Offset: 0x0009139A
		// (set) Token: 0x06001CE8 RID: 7400 RVA: 0x000931C0 File Offset: 0x000913C0
		[DefaultValue("")]
		[SRCategory("CatData")]
		[SRDescription("DataGridView_ComboBoxColumnValueMemberDescr")]
		[TypeConverter("System.Windows.Forms.Design.DataMemberFieldConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[Editor("System.Windows.Forms.Design.DataMemberFieldEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		public string ValueMember
		{
			get
			{
				if (this.ComboBoxCellTemplate == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewColumn_CellTemplateRequired"));
				}
				return this.ComboBoxCellTemplate.ValueMember;
			}
			set
			{
				if (this.ComboBoxCellTemplate == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewColumn_CellTemplateRequired"));
				}
				this.ComboBoxCellTemplate.ValueMember = value;
				if (base.DataGridView != null)
				{
					DataGridViewRowCollection rows = base.DataGridView.Rows;
					int count = rows.Count;
					for (int i = 0; i < count; i++)
					{
						DataGridViewRow dataGridViewRow = rows.SharedRow(i);
						DataGridViewComboBoxCell dataGridViewComboBoxCell = dataGridViewRow.Cells[base.Index] as DataGridViewComboBoxCell;
						if (dataGridViewComboBoxCell != null)
						{
							dataGridViewComboBoxCell.ValueMember = value;
						}
					}
					base.DataGridView.OnColumnCommonChange(base.Index);
				}
			}
		}

		// Token: 0x170006D2 RID: 1746
		// (get) Token: 0x06001CE9 RID: 7401 RVA: 0x00093255 File Offset: 0x00091455
		// (set) Token: 0x06001CEA RID: 7402 RVA: 0x0009327C File Offset: 0x0009147C
		[DefaultValue(8)]
		[SRCategory("CatBehavior")]
		[SRDescription("DataGridView_ComboBoxColumnMaxDropDownItemsDescr")]
		public int MaxDropDownItems
		{
			get
			{
				if (this.ComboBoxCellTemplate == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewColumn_CellTemplateRequired"));
				}
				return this.ComboBoxCellTemplate.MaxDropDownItems;
			}
			set
			{
				if (this.MaxDropDownItems != value)
				{
					this.ComboBoxCellTemplate.MaxDropDownItems = value;
					if (base.DataGridView != null)
					{
						DataGridViewRowCollection rows = base.DataGridView.Rows;
						int count = rows.Count;
						for (int i = 0; i < count; i++)
						{
							DataGridViewRow dataGridViewRow = rows.SharedRow(i);
							DataGridViewComboBoxCell dataGridViewComboBoxCell = dataGridViewRow.Cells[base.Index] as DataGridViewComboBoxCell;
							if (dataGridViewComboBoxCell != null)
							{
								dataGridViewComboBoxCell.MaxDropDownItems = value;
							}
						}
					}
				}
			}
		}

		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x06001CEB RID: 7403 RVA: 0x000932F1 File Offset: 0x000914F1
		// (set) Token: 0x06001CEC RID: 7404 RVA: 0x00093318 File Offset: 0x00091518
		[DefaultValue(false)]
		[SRCategory("CatBehavior")]
		[SRDescription("DataGridView_ComboBoxColumnSortedDescr")]
		public bool Sorted
		{
			get
			{
				if (this.ComboBoxCellTemplate == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewColumn_CellTemplateRequired"));
				}
				return this.ComboBoxCellTemplate.Sorted;
			}
			set
			{
				if (this.Sorted != value)
				{
					this.ComboBoxCellTemplate.Sorted = value;
					if (base.DataGridView != null)
					{
						DataGridViewRowCollection rows = base.DataGridView.Rows;
						int count = rows.Count;
						for (int i = 0; i < count; i++)
						{
							DataGridViewRow dataGridViewRow = rows.SharedRow(i);
							DataGridViewComboBoxCell dataGridViewComboBoxCell = dataGridViewRow.Cells[base.Index] as DataGridViewComboBoxCell;
							if (dataGridViewComboBoxCell != null)
							{
								dataGridViewComboBoxCell.Sorted = value;
							}
						}
					}
				}
			}
		}

		// Token: 0x06001CED RID: 7405 RVA: 0x00093390 File Offset: 0x00091590
		public override object Clone()
		{
			Type type = base.GetType();
			DataGridViewComboBoxColumn dataGridViewComboBoxColumn;
			if (type == DataGridViewComboBoxColumn.columnType)
			{
				dataGridViewComboBoxColumn = new DataGridViewComboBoxColumn();
			}
			else
			{
				dataGridViewComboBoxColumn = (DataGridViewComboBoxColumn)Activator.CreateInstance(type);
			}
			if (dataGridViewComboBoxColumn != null)
			{
				base.CloneInternal(dataGridViewComboBoxColumn);
				((DataGridViewComboBoxCell)dataGridViewComboBoxColumn.CellTemplate).TemplateComboBoxColumn = dataGridViewComboBoxColumn;
			}
			return dataGridViewComboBoxColumn;
		}

		// Token: 0x06001CEE RID: 7406 RVA: 0x000933E4 File Offset: 0x000915E4
		internal void OnItemsCollectionChanged()
		{
			if (base.DataGridView != null)
			{
				DataGridViewRowCollection rows = base.DataGridView.Rows;
				int count = rows.Count;
				object[] items = ((DataGridViewComboBoxCell)this.CellTemplate).Items.InnerArray.ToArray();
				for (int i = 0; i < count; i++)
				{
					DataGridViewRow dataGridViewRow = rows.SharedRow(i);
					DataGridViewComboBoxCell dataGridViewComboBoxCell = dataGridViewRow.Cells[base.Index] as DataGridViewComboBoxCell;
					if (dataGridViewComboBoxCell != null)
					{
						dataGridViewComboBoxCell.Items.ClearInternal();
						dataGridViewComboBoxCell.Items.AddRangeInternal(items);
					}
				}
				base.DataGridView.OnColumnCommonChange(base.Index);
			}
		}

		// Token: 0x06001CEF RID: 7407 RVA: 0x00093488 File Offset: 0x00091688
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append("DataGridViewComboBoxColumn { Name=");
			stringBuilder.Append(base.Name);
			stringBuilder.Append(", Index=");
			stringBuilder.Append(base.Index.ToString(CultureInfo.CurrentCulture));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}

		// Token: 0x04000CD7 RID: 3287
		private static Type columnType = typeof(DataGridViewComboBoxColumn);
	}
}
