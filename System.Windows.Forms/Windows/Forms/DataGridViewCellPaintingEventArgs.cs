using System;
using System.ComponentModel;
using System.Drawing;

namespace System.Windows.Forms
{
	// Token: 0x0200019F RID: 415
	public class DataGridViewCellPaintingEventArgs : HandledEventArgs
	{
		// Token: 0x06001B0B RID: 6923 RVA: 0x00087398 File Offset: 0x00085598
		public DataGridViewCellPaintingEventArgs(DataGridView dataGridView, Graphics graphics, Rectangle clipBounds, Rectangle cellBounds, int rowIndex, int columnIndex, DataGridViewElementStates cellState, object value, object formattedValue, string errorText, DataGridViewCellStyle cellStyle, DataGridViewAdvancedBorderStyle advancedBorderStyle, DataGridViewPaintParts paintParts)
		{
			if (dataGridView == null)
			{
				throw new ArgumentNullException("dataGridView");
			}
			if (graphics == null)
			{
				throw new ArgumentNullException("graphics");
			}
			if (cellStyle == null)
			{
				throw new ArgumentNullException("cellStyle");
			}
			if ((paintParts & ~DataGridViewPaintParts.All) != DataGridViewPaintParts.None)
			{
				throw new ArgumentException(SR.GetString("DataGridView_InvalidDataGridViewPaintPartsCombination", new object[]
				{
					"paintParts"
				}));
			}
			this.graphics = graphics;
			this.clipBounds = clipBounds;
			this.cellBounds = cellBounds;
			this.rowIndex = rowIndex;
			this.columnIndex = columnIndex;
			this.cellState = cellState;
			this.value = value;
			this.formattedValue = formattedValue;
			this.errorText = errorText;
			this.cellStyle = cellStyle;
			this.advancedBorderStyle = advancedBorderStyle;
			this.paintParts = paintParts;
		}

		// Token: 0x06001B0C RID: 6924 RVA: 0x00087459 File Offset: 0x00085659
		internal DataGridViewCellPaintingEventArgs(DataGridView dataGridView)
		{
			this.dataGridView = dataGridView;
		}

		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x06001B0D RID: 6925 RVA: 0x00087468 File Offset: 0x00085668
		public DataGridViewAdvancedBorderStyle AdvancedBorderStyle
		{
			get
			{
				return this.advancedBorderStyle;
			}
		}

		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x06001B0E RID: 6926 RVA: 0x00087470 File Offset: 0x00085670
		public Rectangle CellBounds
		{
			get
			{
				return this.cellBounds;
			}
		}

		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x06001B0F RID: 6927 RVA: 0x00087478 File Offset: 0x00085678
		public DataGridViewCellStyle CellStyle
		{
			get
			{
				return this.cellStyle;
			}
		}

		// Token: 0x1700062C RID: 1580
		// (get) Token: 0x06001B10 RID: 6928 RVA: 0x00087480 File Offset: 0x00085680
		public Rectangle ClipBounds
		{
			get
			{
				return this.clipBounds;
			}
		}

		// Token: 0x1700062D RID: 1581
		// (get) Token: 0x06001B11 RID: 6929 RVA: 0x00087488 File Offset: 0x00085688
		public int ColumnIndex
		{
			get
			{
				return this.columnIndex;
			}
		}

		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x06001B12 RID: 6930 RVA: 0x00087490 File Offset: 0x00085690
		public string ErrorText
		{
			get
			{
				return this.errorText;
			}
		}

		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x06001B13 RID: 6931 RVA: 0x00087498 File Offset: 0x00085698
		public object FormattedValue
		{
			get
			{
				return this.formattedValue;
			}
		}

		// Token: 0x17000630 RID: 1584
		// (get) Token: 0x06001B14 RID: 6932 RVA: 0x000874A0 File Offset: 0x000856A0
		public Graphics Graphics
		{
			get
			{
				return this.graphics;
			}
		}

		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x06001B15 RID: 6933 RVA: 0x000874A8 File Offset: 0x000856A8
		public DataGridViewPaintParts PaintParts
		{
			get
			{
				return this.paintParts;
			}
		}

		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x06001B16 RID: 6934 RVA: 0x000874B0 File Offset: 0x000856B0
		public int RowIndex
		{
			get
			{
				return this.rowIndex;
			}
		}

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x06001B17 RID: 6935 RVA: 0x000874B8 File Offset: 0x000856B8
		public DataGridViewElementStates State
		{
			get
			{
				return this.cellState;
			}
		}

		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x06001B18 RID: 6936 RVA: 0x000874C0 File Offset: 0x000856C0
		public object Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x06001B19 RID: 6937 RVA: 0x000874C8 File Offset: 0x000856C8
		public void Paint(Rectangle clipBounds, DataGridViewPaintParts paintParts)
		{
			if (this.rowIndex < -1 || this.rowIndex >= this.dataGridView.Rows.Count)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewElementPaintingEventArgs_RowIndexOutOfRange"));
			}
			if (this.columnIndex < -1 || this.columnIndex >= this.dataGridView.Columns.Count)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewElementPaintingEventArgs_ColumnIndexOutOfRange"));
			}
			this.dataGridView.GetCellInternal(this.columnIndex, this.rowIndex).PaintInternal(this.graphics, clipBounds, this.cellBounds, this.rowIndex, this.cellState, this.value, this.formattedValue, this.errorText, this.cellStyle, this.advancedBorderStyle, paintParts);
		}

		// Token: 0x06001B1A RID: 6938 RVA: 0x0008758C File Offset: 0x0008578C
		public void PaintBackground(Rectangle clipBounds, bool cellsPaintSelectionBackground)
		{
			if (this.rowIndex < -1 || this.rowIndex >= this.dataGridView.Rows.Count)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewElementPaintingEventArgs_RowIndexOutOfRange"));
			}
			if (this.columnIndex < -1 || this.columnIndex >= this.dataGridView.Columns.Count)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewElementPaintingEventArgs_ColumnIndexOutOfRange"));
			}
			DataGridViewPaintParts dataGridViewPaintParts = DataGridViewPaintParts.Background | DataGridViewPaintParts.Border;
			if (cellsPaintSelectionBackground)
			{
				dataGridViewPaintParts |= DataGridViewPaintParts.SelectionBackground;
			}
			this.dataGridView.GetCellInternal(this.columnIndex, this.rowIndex).PaintInternal(this.graphics, clipBounds, this.cellBounds, this.rowIndex, this.cellState, this.value, this.formattedValue, this.errorText, this.cellStyle, this.advancedBorderStyle, dataGridViewPaintParts);
		}

		// Token: 0x06001B1B RID: 6939 RVA: 0x0008765C File Offset: 0x0008585C
		public void PaintContent(Rectangle clipBounds)
		{
			if (this.rowIndex < -1 || this.rowIndex >= this.dataGridView.Rows.Count)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewElementPaintingEventArgs_RowIndexOutOfRange"));
			}
			if (this.columnIndex < -1 || this.columnIndex >= this.dataGridView.Columns.Count)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewElementPaintingEventArgs_ColumnIndexOutOfRange"));
			}
			this.dataGridView.GetCellInternal(this.columnIndex, this.rowIndex).PaintInternal(this.graphics, clipBounds, this.cellBounds, this.rowIndex, this.cellState, this.value, this.formattedValue, this.errorText, this.cellStyle, this.advancedBorderStyle, DataGridViewPaintParts.ContentBackground | DataGridViewPaintParts.ContentForeground | DataGridViewPaintParts.ErrorIcon);
		}

		// Token: 0x06001B1C RID: 6940 RVA: 0x00087720 File Offset: 0x00085920
		internal void SetProperties(Graphics graphics, Rectangle clipBounds, Rectangle cellBounds, int rowIndex, int columnIndex, DataGridViewElementStates cellState, object value, object formattedValue, string errorText, DataGridViewCellStyle cellStyle, DataGridViewAdvancedBorderStyle advancedBorderStyle, DataGridViewPaintParts paintParts)
		{
			this.graphics = graphics;
			this.clipBounds = clipBounds;
			this.cellBounds = cellBounds;
			this.rowIndex = rowIndex;
			this.columnIndex = columnIndex;
			this.cellState = cellState;
			this.value = value;
			this.formattedValue = formattedValue;
			this.errorText = errorText;
			this.cellStyle = cellStyle;
			this.advancedBorderStyle = advancedBorderStyle;
			this.paintParts = paintParts;
			base.Handled = false;
		}

		// Token: 0x04000C1C RID: 3100
		private DataGridView dataGridView;

		// Token: 0x04000C1D RID: 3101
		private Graphics graphics;

		// Token: 0x04000C1E RID: 3102
		private Rectangle clipBounds;

		// Token: 0x04000C1F RID: 3103
		private Rectangle cellBounds;

		// Token: 0x04000C20 RID: 3104
		private int rowIndex;

		// Token: 0x04000C21 RID: 3105
		private int columnIndex;

		// Token: 0x04000C22 RID: 3106
		private DataGridViewElementStates cellState;

		// Token: 0x04000C23 RID: 3107
		private object value;

		// Token: 0x04000C24 RID: 3108
		private object formattedValue;

		// Token: 0x04000C25 RID: 3109
		private string errorText;

		// Token: 0x04000C26 RID: 3110
		private DataGridViewCellStyle cellStyle;

		// Token: 0x04000C27 RID: 3111
		private DataGridViewAdvancedBorderStyle advancedBorderStyle;

		// Token: 0x04000C28 RID: 3112
		private DataGridViewPaintParts paintParts;
	}
}
