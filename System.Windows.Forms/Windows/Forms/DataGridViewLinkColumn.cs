using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Text;

namespace System.Windows.Forms
{
	// Token: 0x020001F5 RID: 501
	[ToolboxBitmap(typeof(DataGridViewLinkColumn), "DataGridViewLinkColumn.bmp")]
	public class DataGridViewLinkColumn : DataGridViewColumn
	{
		// Token: 0x06001E69 RID: 7785 RVA: 0x000974A0 File Offset: 0x000956A0
		public DataGridViewLinkColumn() : base(new DataGridViewLinkCell())
		{
		}

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x06001E6A RID: 7786 RVA: 0x000974AD File Offset: 0x000956AD
		// (set) Token: 0x06001E6B RID: 7787 RVA: 0x000974D8 File Offset: 0x000956D8
		[SRCategory("CatAppearance")]
		[SRDescription("DataGridView_LinkColumnActiveLinkColorDescr")]
		public Color ActiveLinkColor
		{
			get
			{
				if (this.CellTemplate == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewColumn_CellTemplateRequired"));
				}
				return ((DataGridViewLinkCell)this.CellTemplate).ActiveLinkColor;
			}
			set
			{
				if (!this.ActiveLinkColor.Equals(value))
				{
					((DataGridViewLinkCell)this.CellTemplate).ActiveLinkColorInternal = value;
					if (base.DataGridView != null)
					{
						DataGridViewRowCollection rows = base.DataGridView.Rows;
						int count = rows.Count;
						for (int i = 0; i < count; i++)
						{
							DataGridViewRow dataGridViewRow = rows.SharedRow(i);
							DataGridViewLinkCell dataGridViewLinkCell = dataGridViewRow.Cells[base.Index] as DataGridViewLinkCell;
							if (dataGridViewLinkCell != null)
							{
								dataGridViewLinkCell.ActiveLinkColorInternal = value;
							}
						}
						base.DataGridView.InvalidateColumn(base.Index);
					}
				}
			}
		}

		// Token: 0x06001E6C RID: 7788 RVA: 0x00097578 File Offset: 0x00095778
		private bool ShouldSerializeActiveLinkColor()
		{
			if (SystemInformation.HighContrast && AccessibilityImprovements.Level2)
			{
				return !this.ActiveLinkColor.Equals(SystemColors.HotTrack);
			}
			return !this.ActiveLinkColor.Equals(LinkUtilities.IEActiveLinkColor);
		}

		// Token: 0x17000728 RID: 1832
		// (get) Token: 0x06001E6D RID: 7789 RVA: 0x000812D1 File Offset: 0x0007F4D1
		// (set) Token: 0x06001E6E RID: 7790 RVA: 0x000975D6 File Offset: 0x000957D6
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
				if (value != null && !(value is DataGridViewLinkCell))
				{
					throw new InvalidCastException(SR.GetString("DataGridViewTypeColumn_WrongCellTemplateType", new object[]
					{
						"System.Windows.Forms.DataGridViewLinkCell"
					}));
				}
				base.CellTemplate = value;
			}
		}

		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x06001E6F RID: 7791 RVA: 0x00097608 File Offset: 0x00095808
		// (set) Token: 0x06001E70 RID: 7792 RVA: 0x00097634 File Offset: 0x00095834
		[DefaultValue(LinkBehavior.SystemDefault)]
		[SRCategory("CatBehavior")]
		[SRDescription("DataGridView_LinkColumnLinkBehaviorDescr")]
		public LinkBehavior LinkBehavior
		{
			get
			{
				if (this.CellTemplate == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewColumn_CellTemplateRequired"));
				}
				return ((DataGridViewLinkCell)this.CellTemplate).LinkBehavior;
			}
			set
			{
				if (!this.LinkBehavior.Equals(value))
				{
					((DataGridViewLinkCell)this.CellTemplate).LinkBehavior = value;
					if (base.DataGridView != null)
					{
						DataGridViewRowCollection rows = base.DataGridView.Rows;
						int count = rows.Count;
						for (int i = 0; i < count; i++)
						{
							DataGridViewRow dataGridViewRow = rows.SharedRow(i);
							DataGridViewLinkCell dataGridViewLinkCell = dataGridViewRow.Cells[base.Index] as DataGridViewLinkCell;
							if (dataGridViewLinkCell != null)
							{
								dataGridViewLinkCell.LinkBehaviorInternal = value;
							}
						}
						base.DataGridView.InvalidateColumn(base.Index);
					}
				}
			}
		}

		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x06001E71 RID: 7793 RVA: 0x000976D4 File Offset: 0x000958D4
		// (set) Token: 0x06001E72 RID: 7794 RVA: 0x00097700 File Offset: 0x00095900
		[SRCategory("CatAppearance")]
		[SRDescription("DataGridView_LinkColumnLinkColorDescr")]
		public Color LinkColor
		{
			get
			{
				if (this.CellTemplate == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewColumn_CellTemplateRequired"));
				}
				return ((DataGridViewLinkCell)this.CellTemplate).LinkColor;
			}
			set
			{
				if (!this.LinkColor.Equals(value))
				{
					((DataGridViewLinkCell)this.CellTemplate).LinkColorInternal = value;
					if (base.DataGridView != null)
					{
						DataGridViewRowCollection rows = base.DataGridView.Rows;
						int count = rows.Count;
						for (int i = 0; i < count; i++)
						{
							DataGridViewRow dataGridViewRow = rows.SharedRow(i);
							DataGridViewLinkCell dataGridViewLinkCell = dataGridViewRow.Cells[base.Index] as DataGridViewLinkCell;
							if (dataGridViewLinkCell != null)
							{
								dataGridViewLinkCell.LinkColorInternal = value;
							}
						}
						base.DataGridView.InvalidateColumn(base.Index);
					}
				}
			}
		}

		// Token: 0x06001E73 RID: 7795 RVA: 0x000977A0 File Offset: 0x000959A0
		private bool ShouldSerializeLinkColor()
		{
			if (SystemInformation.HighContrast && AccessibilityImprovements.Level2)
			{
				return !this.LinkColor.Equals(SystemColors.HotTrack);
			}
			return !this.LinkColor.Equals(LinkUtilities.IELinkColor);
		}

		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x06001E74 RID: 7796 RVA: 0x000977FE File Offset: 0x000959FE
		// (set) Token: 0x06001E75 RID: 7797 RVA: 0x00097808 File Offset: 0x00095A08
		[DefaultValue(null)]
		[SRCategory("CatAppearance")]
		[SRDescription("DataGridView_LinkColumnTextDescr")]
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
						if (this.UseColumnTextForLinkValue)
						{
							base.DataGridView.OnColumnCommonChange(base.Index);
							return;
						}
						DataGridViewRowCollection rows = base.DataGridView.Rows;
						int count = rows.Count;
						for (int i = 0; i < count; i++)
						{
							DataGridViewRow dataGridViewRow = rows.SharedRow(i);
							DataGridViewLinkCell dataGridViewLinkCell = dataGridViewRow.Cells[base.Index] as DataGridViewLinkCell;
							if (dataGridViewLinkCell != null && dataGridViewLinkCell.UseColumnTextForLinkValue)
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

		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x06001E76 RID: 7798 RVA: 0x000978C2 File Offset: 0x00095AC2
		// (set) Token: 0x06001E77 RID: 7799 RVA: 0x000978EC File Offset: 0x00095AEC
		[DefaultValue(true)]
		[SRCategory("CatBehavior")]
		[SRDescription("DataGridView_LinkColumnTrackVisitedStateDescr")]
		public bool TrackVisitedState
		{
			get
			{
				if (this.CellTemplate == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewColumn_CellTemplateRequired"));
				}
				return ((DataGridViewLinkCell)this.CellTemplate).TrackVisitedState;
			}
			set
			{
				if (this.TrackVisitedState != value)
				{
					((DataGridViewLinkCell)this.CellTemplate).TrackVisitedStateInternal = value;
					if (base.DataGridView != null)
					{
						DataGridViewRowCollection rows = base.DataGridView.Rows;
						int count = rows.Count;
						for (int i = 0; i < count; i++)
						{
							DataGridViewRow dataGridViewRow = rows.SharedRow(i);
							DataGridViewLinkCell dataGridViewLinkCell = dataGridViewRow.Cells[base.Index] as DataGridViewLinkCell;
							if (dataGridViewLinkCell != null)
							{
								dataGridViewLinkCell.TrackVisitedStateInternal = value;
							}
						}
						base.DataGridView.InvalidateColumn(base.Index);
					}
				}
			}
		}

		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x06001E78 RID: 7800 RVA: 0x00097977 File Offset: 0x00095B77
		// (set) Token: 0x06001E79 RID: 7801 RVA: 0x000979A4 File Offset: 0x00095BA4
		[DefaultValue(false)]
		[SRCategory("CatAppearance")]
		[SRDescription("DataGridView_LinkColumnUseColumnTextForLinkValueDescr")]
		public bool UseColumnTextForLinkValue
		{
			get
			{
				if (this.CellTemplate == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewColumn_CellTemplateRequired"));
				}
				return ((DataGridViewLinkCell)this.CellTemplate).UseColumnTextForLinkValue;
			}
			set
			{
				if (this.UseColumnTextForLinkValue != value)
				{
					((DataGridViewLinkCell)this.CellTemplate).UseColumnTextForLinkValueInternal = value;
					if (base.DataGridView != null)
					{
						DataGridViewRowCollection rows = base.DataGridView.Rows;
						int count = rows.Count;
						for (int i = 0; i < count; i++)
						{
							DataGridViewRow dataGridViewRow = rows.SharedRow(i);
							DataGridViewLinkCell dataGridViewLinkCell = dataGridViewRow.Cells[base.Index] as DataGridViewLinkCell;
							if (dataGridViewLinkCell != null)
							{
								dataGridViewLinkCell.UseColumnTextForLinkValueInternal = value;
							}
						}
						base.DataGridView.OnColumnCommonChange(base.Index);
					}
				}
			}
		}

		// Token: 0x1700072E RID: 1838
		// (get) Token: 0x06001E7A RID: 7802 RVA: 0x00097A2F File Offset: 0x00095C2F
		// (set) Token: 0x06001E7B RID: 7803 RVA: 0x00097A5C File Offset: 0x00095C5C
		[SRCategory("CatAppearance")]
		[SRDescription("DataGridView_LinkColumnVisitedLinkColorDescr")]
		public Color VisitedLinkColor
		{
			get
			{
				if (this.CellTemplate == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewColumn_CellTemplateRequired"));
				}
				return ((DataGridViewLinkCell)this.CellTemplate).VisitedLinkColor;
			}
			set
			{
				if (!this.VisitedLinkColor.Equals(value))
				{
					((DataGridViewLinkCell)this.CellTemplate).VisitedLinkColorInternal = value;
					if (base.DataGridView != null)
					{
						DataGridViewRowCollection rows = base.DataGridView.Rows;
						int count = rows.Count;
						for (int i = 0; i < count; i++)
						{
							DataGridViewRow dataGridViewRow = rows.SharedRow(i);
							DataGridViewLinkCell dataGridViewLinkCell = dataGridViewRow.Cells[base.Index] as DataGridViewLinkCell;
							if (dataGridViewLinkCell != null)
							{
								dataGridViewLinkCell.VisitedLinkColorInternal = value;
							}
						}
						base.DataGridView.InvalidateColumn(base.Index);
					}
				}
			}
		}

		// Token: 0x06001E7C RID: 7804 RVA: 0x00097AFC File Offset: 0x00095CFC
		private bool ShouldSerializeVisitedLinkColor()
		{
			if (SystemInformation.HighContrast && AccessibilityImprovements.Level2)
			{
				return !this.VisitedLinkColor.Equals(SystemColors.HotTrack);
			}
			return !this.VisitedLinkColor.Equals(LinkUtilities.IEVisitedLinkColor);
		}

		// Token: 0x06001E7D RID: 7805 RVA: 0x00097B5C File Offset: 0x00095D5C
		public override object Clone()
		{
			Type type = base.GetType();
			DataGridViewLinkColumn dataGridViewLinkColumn;
			if (type == DataGridViewLinkColumn.columnType)
			{
				dataGridViewLinkColumn = new DataGridViewLinkColumn();
			}
			else
			{
				dataGridViewLinkColumn = (DataGridViewLinkColumn)Activator.CreateInstance(type);
			}
			if (dataGridViewLinkColumn != null)
			{
				base.CloneInternal(dataGridViewLinkColumn);
				dataGridViewLinkColumn.Text = this.text;
			}
			return dataGridViewLinkColumn;
		}

		// Token: 0x06001E7E RID: 7806 RVA: 0x00097BA8 File Offset: 0x00095DA8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append("DataGridViewLinkColumn { Name=");
			stringBuilder.Append(base.Name);
			stringBuilder.Append(", Index=");
			stringBuilder.Append(base.Index.ToString(CultureInfo.CurrentCulture));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}

		// Token: 0x04000D5E RID: 3422
		private static Type columnType = typeof(DataGridViewLinkColumn);

		// Token: 0x04000D5F RID: 3423
		private string text;
	}
}
