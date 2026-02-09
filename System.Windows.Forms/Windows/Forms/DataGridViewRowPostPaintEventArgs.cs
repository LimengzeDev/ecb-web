using System;
using System.Drawing;

namespace System.Windows.Forms
{
	// Token: 0x02000202 RID: 514
	public class DataGridViewRowPostPaintEventArgs : EventArgs
	{
		// Token: 0x06001F58 RID: 8024 RVA: 0x0009E67C File Offset: 0x0009C87C
		public DataGridViewRowPostPaintEventArgs(DataGridView dataGridView, Graphics graphics, Rectangle clipBounds, Rectangle rowBounds, int rowIndex, DataGridViewElementStates rowState, string errorText, DataGridViewCellStyle inheritedRowStyle, bool isFirstDisplayedRow, bool isLastVisibleRow)
		{
			if (dataGridView == null)
			{
				throw new ArgumentNullException("dataGridView");
			}
			if (graphics == null)
			{
				throw new ArgumentNullException("graphics");
			}
			if (inheritedRowStyle == null)
			{
				throw new ArgumentNullException("inheritedRowStyle");
			}
			this.dataGridView = dataGridView;
			this.graphics = graphics;
			this.clipBounds = clipBounds;
			this.rowBounds = rowBounds;
			this.rowIndex = rowIndex;
			this.rowState = rowState;
			this.errorText = errorText;
			this.inheritedRowStyle = inheritedRowStyle;
			this.isFirstDisplayedRow = isFirstDisplayedRow;
			this.isLastVisibleRow = isLastVisibleRow;
		}

		// Token: 0x06001F59 RID: 8025 RVA: 0x0009E707 File Offset: 0x0009C907
		internal DataGridViewRowPostPaintEventArgs(DataGridView dataGridView)
		{
			this.dataGridView = dataGridView;
		}

		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x06001F5A RID: 8026 RVA: 0x0009E716 File Offset: 0x0009C916
		// (set) Token: 0x06001F5B RID: 8027 RVA: 0x0009E71E File Offset: 0x0009C91E
		public Rectangle ClipBounds
		{
			get
			{
				return this.clipBounds;
			}
			set
			{
				this.clipBounds = value;
			}
		}

		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x06001F5C RID: 8028 RVA: 0x0009E727 File Offset: 0x0009C927
		public string ErrorText
		{
			get
			{
				return this.errorText;
			}
		}

		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x06001F5D RID: 8029 RVA: 0x0009E72F File Offset: 0x0009C92F
		public Graphics Graphics
		{
			get
			{
				return this.graphics;
			}
		}

		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x06001F5E RID: 8030 RVA: 0x0009E737 File Offset: 0x0009C937
		public DataGridViewCellStyle InheritedRowStyle
		{
			get
			{
				return this.inheritedRowStyle;
			}
		}

		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x06001F5F RID: 8031 RVA: 0x0009E73F File Offset: 0x0009C93F
		public bool IsFirstDisplayedRow
		{
			get
			{
				return this.isFirstDisplayedRow;
			}
		}

		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x06001F60 RID: 8032 RVA: 0x0009E747 File Offset: 0x0009C947
		public bool IsLastVisibleRow
		{
			get
			{
				return this.isLastVisibleRow;
			}
		}

		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x06001F61 RID: 8033 RVA: 0x0009E74F File Offset: 0x0009C94F
		public Rectangle RowBounds
		{
			get
			{
				return this.rowBounds;
			}
		}

		// Token: 0x1700076B RID: 1899
		// (get) Token: 0x06001F62 RID: 8034 RVA: 0x0009E757 File Offset: 0x0009C957
		public int RowIndex
		{
			get
			{
				return this.rowIndex;
			}
		}

		// Token: 0x1700076C RID: 1900
		// (get) Token: 0x06001F63 RID: 8035 RVA: 0x0009E75F File Offset: 0x0009C95F
		public DataGridViewElementStates State
		{
			get
			{
				return this.rowState;
			}
		}

		// Token: 0x06001F64 RID: 8036 RVA: 0x0009E768 File Offset: 0x0009C968
		public void DrawFocus(Rectangle bounds, bool cellsPaintSelectionBackground)
		{
			if (this.rowIndex < 0 || this.rowIndex >= this.dataGridView.Rows.Count)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewElementPaintingEventArgs_RowIndexOutOfRange"));
			}
			this.dataGridView.Rows.SharedRow(this.rowIndex).DrawFocus(this.graphics, this.clipBounds, bounds, this.rowIndex, this.rowState, this.inheritedRowStyle, cellsPaintSelectionBackground);
		}

		// Token: 0x06001F65 RID: 8037 RVA: 0x0009E7E4 File Offset: 0x0009C9E4
		public void PaintCells(Rectangle clipBounds, DataGridViewPaintParts paintParts)
		{
			if (this.rowIndex < 0 || this.rowIndex >= this.dataGridView.Rows.Count)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewElementPaintingEventArgs_RowIndexOutOfRange"));
			}
			this.dataGridView.Rows.SharedRow(this.rowIndex).PaintCells(this.graphics, clipBounds, this.rowBounds, this.rowIndex, this.rowState, this.isFirstDisplayedRow, this.isLastVisibleRow, paintParts);
		}

		// Token: 0x06001F66 RID: 8038 RVA: 0x0009E864 File Offset: 0x0009CA64
		public void PaintCellsBackground(Rectangle clipBounds, bool cellsPaintSelectionBackground)
		{
			if (this.rowIndex < 0 || this.rowIndex >= this.dataGridView.Rows.Count)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewElementPaintingEventArgs_RowIndexOutOfRange"));
			}
			DataGridViewPaintParts dataGridViewPaintParts = DataGridViewPaintParts.Background | DataGridViewPaintParts.Border;
			if (cellsPaintSelectionBackground)
			{
				dataGridViewPaintParts |= DataGridViewPaintParts.SelectionBackground;
			}
			this.dataGridView.Rows.SharedRow(this.rowIndex).PaintCells(this.graphics, clipBounds, this.rowBounds, this.rowIndex, this.rowState, this.isFirstDisplayedRow, this.isLastVisibleRow, dataGridViewPaintParts);
		}

		// Token: 0x06001F67 RID: 8039 RVA: 0x0009E8F0 File Offset: 0x0009CAF0
		public void PaintCellsContent(Rectangle clipBounds)
		{
			if (this.rowIndex < 0 || this.rowIndex >= this.dataGridView.Rows.Count)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewElementPaintingEventArgs_RowIndexOutOfRange"));
			}
			this.dataGridView.Rows.SharedRow(this.rowIndex).PaintCells(this.graphics, clipBounds, this.rowBounds, this.rowIndex, this.rowState, this.isFirstDisplayedRow, this.isLastVisibleRow, DataGridViewPaintParts.ContentBackground | DataGridViewPaintParts.ContentForeground | DataGridViewPaintParts.ErrorIcon);
		}

		// Token: 0x06001F68 RID: 8040 RVA: 0x0009E970 File Offset: 0x0009CB70
		public void PaintHeader(bool paintSelectionBackground)
		{
			DataGridViewPaintParts dataGridViewPaintParts = DataGridViewPaintParts.Background | DataGridViewPaintParts.Border | DataGridViewPaintParts.ContentBackground | DataGridViewPaintParts.ContentForeground | DataGridViewPaintParts.ErrorIcon;
			if (paintSelectionBackground)
			{
				dataGridViewPaintParts |= DataGridViewPaintParts.SelectionBackground;
			}
			this.PaintHeader(dataGridViewPaintParts);
		}

		// Token: 0x06001F69 RID: 8041 RVA: 0x0009E990 File Offset: 0x0009CB90
		public void PaintHeader(DataGridViewPaintParts paintParts)
		{
			if (this.rowIndex < 0 || this.rowIndex >= this.dataGridView.Rows.Count)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewElementPaintingEventArgs_RowIndexOutOfRange"));
			}
			this.dataGridView.Rows.SharedRow(this.rowIndex).PaintHeader(this.graphics, this.clipBounds, this.rowBounds, this.rowIndex, this.rowState, this.isFirstDisplayedRow, this.isLastVisibleRow, paintParts);
		}

		// Token: 0x06001F6A RID: 8042 RVA: 0x0009EA14 File Offset: 0x0009CC14
		internal void SetProperties(Graphics graphics, Rectangle clipBounds, Rectangle rowBounds, int rowIndex, DataGridViewElementStates rowState, string errorText, DataGridViewCellStyle inheritedRowStyle, bool isFirstDisplayedRow, bool isLastVisibleRow)
		{
			this.graphics = graphics;
			this.clipBounds = clipBounds;
			this.rowBounds = rowBounds;
			this.rowIndex = rowIndex;
			this.rowState = rowState;
			this.errorText = errorText;
			this.inheritedRowStyle = inheritedRowStyle;
			this.isFirstDisplayedRow = isFirstDisplayedRow;
			this.isLastVisibleRow = isLastVisibleRow;
		}

		// Token: 0x04000D96 RID: 3478
		private DataGridView dataGridView;

		// Token: 0x04000D97 RID: 3479
		private Graphics graphics;

		// Token: 0x04000D98 RID: 3480
		private Rectangle clipBounds;

		// Token: 0x04000D99 RID: 3481
		private Rectangle rowBounds;

		// Token: 0x04000D9A RID: 3482
		private DataGridViewCellStyle inheritedRowStyle;

		// Token: 0x04000D9B RID: 3483
		private int rowIndex;

		// Token: 0x04000D9C RID: 3484
		private DataGridViewElementStates rowState;

		// Token: 0x04000D9D RID: 3485
		private string errorText;

		// Token: 0x04000D9E RID: 3486
		private bool isFirstDisplayedRow;

		// Token: 0x04000D9F RID: 3487
		private bool isLastVisibleRow;
	}
}
