using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Text;

namespace System.Windows.Forms
{
	// Token: 0x0200020D RID: 525
	[ToolboxBitmap(typeof(DataGridViewTextBoxColumn), "DataGridViewTextBoxColumn.bmp")]
	public class DataGridViewTextBoxColumn : DataGridViewColumn
	{
		// Token: 0x06001FF4 RID: 8180 RVA: 0x000A0172 File Offset: 0x0009E372
		public DataGridViewTextBoxColumn() : base(new DataGridViewTextBoxCell())
		{
			this.SortMode = DataGridViewColumnSortMode.Automatic;
		}

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x06001FF5 RID: 8181 RVA: 0x000812D1 File Offset: 0x0007F4D1
		// (set) Token: 0x06001FF6 RID: 8182 RVA: 0x000A0186 File Offset: 0x0009E386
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
				if (value != null && !(value is DataGridViewTextBoxCell))
				{
					throw new InvalidCastException(SR.GetString("DataGridViewTypeColumn_WrongCellTemplateType", new object[]
					{
						"System.Windows.Forms.DataGridViewTextBoxCell"
					}));
				}
				base.CellTemplate = value;
			}
		}

		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x06001FF7 RID: 8183 RVA: 0x000A01B8 File Offset: 0x0009E3B8
		// (set) Token: 0x06001FF8 RID: 8184 RVA: 0x000A01E0 File Offset: 0x0009E3E0
		[DefaultValue(32767)]
		[SRCategory("CatBehavior")]
		[SRDescription("DataGridView_TextBoxColumnMaxInputLengthDescr")]
		public int MaxInputLength
		{
			get
			{
				if (this.TextBoxCellTemplate == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewColumn_CellTemplateRequired"));
				}
				return this.TextBoxCellTemplate.MaxInputLength;
			}
			set
			{
				if (this.MaxInputLength != value)
				{
					this.TextBoxCellTemplate.MaxInputLength = value;
					if (base.DataGridView != null)
					{
						DataGridViewRowCollection rows = base.DataGridView.Rows;
						int count = rows.Count;
						for (int i = 0; i < count; i++)
						{
							DataGridViewRow dataGridViewRow = rows.SharedRow(i);
							DataGridViewTextBoxCell dataGridViewTextBoxCell = dataGridViewRow.Cells[base.Index] as DataGridViewTextBoxCell;
							if (dataGridViewTextBoxCell != null)
							{
								dataGridViewTextBoxCell.MaxInputLength = value;
							}
						}
					}
				}
			}
		}

		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x06001FF9 RID: 8185 RVA: 0x000A0255 File Offset: 0x0009E455
		// (set) Token: 0x06001FFA RID: 8186 RVA: 0x000A025D File Offset: 0x0009E45D
		[DefaultValue(DataGridViewColumnSortMode.Automatic)]
		public new DataGridViewColumnSortMode SortMode
		{
			get
			{
				return base.SortMode;
			}
			set
			{
				base.SortMode = value;
			}
		}

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x06001FFB RID: 8187 RVA: 0x000A0266 File Offset: 0x0009E466
		private DataGridViewTextBoxCell TextBoxCellTemplate
		{
			get
			{
				return (DataGridViewTextBoxCell)this.CellTemplate;
			}
		}

		// Token: 0x06001FFC RID: 8188 RVA: 0x000A0274 File Offset: 0x0009E474
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append("DataGridViewTextBoxColumn { Name=");
			stringBuilder.Append(base.Name);
			stringBuilder.Append(", Index=");
			stringBuilder.Append(base.Index.ToString(CultureInfo.CurrentCulture));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}

		// Token: 0x04000DD1 RID: 3537
		private const int DATAGRIDVIEWTEXTBOXCOLUMN_maxInputLength = 32767;
	}
}
