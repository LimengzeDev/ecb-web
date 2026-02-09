using System;
using System.ComponentModel;
using System.Drawing;

namespace System.Windows.Forms
{
	// Token: 0x02000203 RID: 515
	public class DataGridViewRowPrePaintEventArgs : HandledEventArgs
	{
		// Token: 0x06001F6B RID: 8043 RVA: 0x0009EA68 File Offset: 0x0009CC68
		public DataGridViewRowPrePaintEventArgs(DataGridView dataGridView, Graphics graphics, Rectangle clipBounds, Rectangle rowBounds, int rowIndex, DataGridViewElementStates rowState, string errorText, DataGridViewCellStyle inheritedRowStyle, bool isFirstDisplayedRow, bool isLastVisibleRow)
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
			this.paintParts = DataGridViewPaintParts.All;
		}

		// Token: 0x06001F6C RID: 8044 RVA: 0x0009EAFB File Offset: 0x0009CCFB
		internal DataGridViewRowPrePaintEventArgs(DataGridView dataGridView)
		{
			this.dataGridView = dataGridView;
		}

		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x06001F6D RID: 8045 RVA: 0x0009EB0A File Offset: 0x0009CD0A
		// (set) Token: 0x06001F6E RID: 8046 RVA: 0x0009EB12 File Offset: 0x0009CD12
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

		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x06001F6F RID: 8047 RVA: 0x0009EB1B File Offset: 0x0009CD1B
		public string ErrorText
		{
			get
			{
				return this.errorText;
			}
		}

		// Token: 0x1700076F RID: 1903
		// (get) Token: 0x06001F70 RID: 8048 RVA: 0x0009EB23 File Offset: 0x0009CD23
		public Graphics Graphics
		{
			get
			{
				return this.graphics;
			}
		}

		// Token: 0x17000770 RID: 1904
		// (get) Token: 0x06001F71 RID: 8049 RVA: 0x0009EB2B File Offset: 0x0009CD2B
		public DataGridViewCellStyle InheritedRowStyle
		{
			get
			{
				return this.inheritedRowStyle;
			}
		}

		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x06001F72 RID: 8050 RVA: 0x0009EB33 File Offset: 0x0009CD33
		public bool IsFirstDisplayedRow
		{
			get
			{
				return this.isFirstDisplayedRow;
			}
		}

		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x06001F73 RID: 8051 RVA: 0x0009EB3B File Offset: 0x0009CD3B
		public bool IsLastVisibleRow
		{
			get
			{
				return this.isLastVisibleRow;
			}
		}

		// Token: 0x17000773 RID: 1907
		// (get) Token: 0x06001F74 RID: 8052 RVA: 0x0009EB43 File Offset: 0x0009CD43
		// (set) Token: 0x06001F75 RID: 8053 RVA: 0x0009EB4B File Offset: 0x0009CD4B
		public DataGridViewPaintParts PaintParts
		{
			get
			{
				return this.paintParts;
			}
			set
			{
				if ((value & ~DataGridViewPaintParts.All) != DataGridViewPaintParts.None)
				{
					throw new ArgumentException(SR.GetString("DataGridView_InvalidDataGridViewPaintPartsCombination", new object[]
					{
						"value"
					}));
				}
				this.paintParts = value;
			}
		}

		// Token: 0x17000774 RID: 1908
		// (get) Token: 0x06001F76 RID: 8054 RVA: 0x0009EB78 File Offset: 0x0009CD78
		public Rectangle RowBounds
		{
			get
			{
				return this.rowBounds;
			}
		}

		// Token: 0x17000775 RID: 1909
		// (get) Token: 0x06001F77 RID: 8055 RVA: 0x0009EB80 File Offset: 0x0009CD80
		public int RowIndex
		{
			get
			{
				return this.rowIndex;
			}
		}

		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x06001F78 RID: 8056 RVA: 0x0009EB88 File Offset: 0x0009CD88
		public DataGridViewElementStates State
		{
			get
			{
				return this.rowState;
			}
		}

		// Token: 0x06001F79 RID: 8057 RVA: 0x0009EB90 File Offset: 0x0009CD90
		public void DrawFocus(Rectangle bounds, bool cellsPaintSelectionBackground)
		{
			if (this.rowIndex < 0 || this.rowIndex >= this.dataGridView.Rows.Count)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewElementPaintingEventArgs_RowIndexOutOfRange"));
			}
			this.dataGridView.Rows.SharedRow(this.rowIndex).DrawFocus(this.graphics, this.clipBounds, bounds, this.rowIndex, this.rowState, this.inheritedRowStyle, cellsPaintSelectionBackground);
		}

		// Token: 0x06001F7A RID: 8058 RVA: 0x0009EC0C File Offset: 0x0009CE0C
		public void PaintCells(Rectangle clipBounds, DataGridViewPaintParts paintParts)
		{
			if (this.rowIndex < 0 || this.rowIndex >= this.dataGridView.Rows.Count)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewElementPaintingEventArgs_RowIndexOutOfRange"));
			}
			this.dataGridView.Rows.SharedRow(this.rowIndex).PaintCells(this.graphics, clipBounds, this.rowBounds, this.rowIndex, this.rowState, this.isFirstDisplayedRow, this.isLastVisibleRow, paintParts);
		}

		// Token: 0x06001F7B RID: 8059 RVA: 0x0009EC8C File Offset: 0x0009CE8C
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

		// Token: 0x06001F7C RID: 8060 RVA: 0x0009ED18 File Offset: 0x0009CF18
		public void PaintCellsContent(Rectangle clipBounds)
		{
			if (this.rowIndex < 0 || this.rowIndex >= this.dataGridView.Rows.Count)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewElementPaintingEventArgs_RowIndexOutOfRange"));
			}
			this.dataGridView.Rows.SharedRow(this.rowIndex).PaintCells(this.graphics, clipBounds, this.rowBounds, this.rowIndex, this.rowState, this.isFirstDisplayedRow, this.isLastVisibleRow, DataGridViewPaintParts.ContentBackground | DataGridViewPaintParts.ContentForeground | DataGridViewPaintParts.ErrorIcon);
		}

		// Token: 0x06001F7D RID: 8061 RVA: 0x0009ED98 File Offset: 0x0009CF98
		public void PaintHeader(bool paintSelectionBackground)
		{
			DataGridViewPaintParts dataGridViewPaintParts = DataGridViewPaintParts.Background | DataGridViewPaintParts.Border | DataGridViewPaintParts.ContentBackground | DataGridViewPaintParts.ContentForeground | DataGridViewPaintParts.ErrorIcon;
			if (paintSelectionBackground)
			{
				dataGridViewPaintParts |= DataGridViewPaintParts.SelectionBackground;
			}
			this.PaintHeader(dataGridViewPaintParts);
		}

		// Token: 0x06001F7E RID: 8062 RVA: 0x0009EDB8 File Offset: 0x0009CFB8
		public void PaintHeader(DataGridViewPaintParts paintParts)
		{
			if (this.rowIndex < 0 || this.rowIndex >= this.dataGridView.Rows.Count)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewElementPaintingEventArgs_RowIndexOutOfRange"));
			}
			this.dataGridView.Rows.SharedRow(this.rowIndex).PaintHeader(this.graphics, this.clipBounds, this.rowBounds, this.rowIndex, this.rowState, this.isFirstDisplayedRow, this.isLastVisibleRow, paintParts);
		}

		// Token: 0x06001F7F RID: 8063 RVA: 0x0009EE3C File Offset: 0x0009D03C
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
			this.paintParts = DataGridViewPaintParts.All;
			base.Handled = false;
		}

		// Token: 0x04000DA0 RID: 3488
		private DataGridView dataGridView;

		// Token: 0x04000DA1 RID: 3489
		private Graphics graphics;

		// Token: 0x04000DA2 RID: 3490
		private Rectangle clipBounds;

		// Token: 0x04000DA3 RID: 3491
		private Rectangle rowBounds;

		// Token: 0x04000DA4 RID: 3492
		private DataGridViewCellStyle inheritedRowStyle;

		// Token: 0x04000DA5 RID: 3493
		private int rowIndex;

		// Token: 0x04000DA6 RID: 3494
		private DataGridViewElementStates rowState;

		// Token: 0x04000DA7 RID: 3495
		private string errorText;

		// Token: 0x04000DA8 RID: 3496
		private bool isFirstDisplayedRow;

		// Token: 0x04000DA9 RID: 3497
		private bool isLastVisibleRow;

		// Token: 0x04000DAA RID: 3498
		private DataGridViewPaintParts paintParts;
	}
}
