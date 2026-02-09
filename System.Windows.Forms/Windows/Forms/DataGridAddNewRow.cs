using System;
using System.Drawing;

namespace System.Windows.Forms
{
	// Token: 0x0200016B RID: 363
	internal class DataGridAddNewRow : DataGridRow
	{
		// Token: 0x06001289 RID: 4745 RVA: 0x00046F00 File Offset: 0x00045100
		public DataGridAddNewRow(DataGrid dGrid, DataGridTableStyle gridTable, int rowNum) : base(dGrid, gridTable, rowNum)
		{
		}

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x0600128A RID: 4746 RVA: 0x00046F0B File Offset: 0x0004510B
		// (set) Token: 0x0600128B RID: 4747 RVA: 0x00046F13 File Offset: 0x00045113
		public bool DataBound
		{
			get
			{
				return this.dataBound;
			}
			set
			{
				this.dataBound = value;
			}
		}

		// Token: 0x0600128C RID: 4748 RVA: 0x00046F1C File Offset: 0x0004511C
		public override void OnEdit()
		{
			if (!this.DataBound)
			{
				base.DataGrid.AddNewRow();
			}
		}

		// Token: 0x0600128D RID: 4749 RVA: 0x00046F31 File Offset: 0x00045131
		public override void OnRowLeave()
		{
			if (this.DataBound)
			{
				this.DataBound = false;
			}
		}

		// Token: 0x0600128E RID: 4750 RVA: 0x0000704A File Offset: 0x0000524A
		internal override void LoseChildFocus(Rectangle rowHeader, bool alignToRight)
		{
		}

		// Token: 0x0600128F RID: 4751 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		internal override bool ProcessTabKey(Keys keyData, Rectangle rowHeaders, bool alignToRight)
		{
			return false;
		}

		// Token: 0x06001290 RID: 4752 RVA: 0x00046F42 File Offset: 0x00045142
		public override int Paint(Graphics g, Rectangle bounds, Rectangle trueRowBounds, int firstVisibleColumn, int columnCount)
		{
			return this.Paint(g, bounds, trueRowBounds, firstVisibleColumn, columnCount, false);
		}

		// Token: 0x06001291 RID: 4753 RVA: 0x00046F54 File Offset: 0x00045154
		public override int Paint(Graphics g, Rectangle bounds, Rectangle trueRowBounds, int firstVisibleColumn, int columnCount, bool alignToRight)
		{
			Rectangle bounds2 = bounds;
			DataGridLineStyle gridLineStyle;
			if (this.dgTable.IsDefault)
			{
				gridLineStyle = base.DataGrid.GridLineStyle;
			}
			else
			{
				gridLineStyle = this.dgTable.GridLineStyle;
			}
			int num = (base.DataGrid == null) ? 0 : ((gridLineStyle == DataGridLineStyle.Solid) ? 1 : 0);
			bounds2.Height -= num;
			int num2 = base.PaintData(g, bounds2, firstVisibleColumn, columnCount, alignToRight);
			if (num > 0)
			{
				this.PaintBottomBorder(g, bounds, num2, num, alignToRight);
			}
			return num2;
		}

		// Token: 0x06001292 RID: 4754 RVA: 0x00046FD0 File Offset: 0x000451D0
		protected override void PaintCellContents(Graphics g, Rectangle cellBounds, DataGridColumnStyle column, Brush backBr, Brush foreBrush, bool alignToRight)
		{
			if (this.DataBound)
			{
				CurrencyManager listManager = base.DataGrid.ListManager;
				column.Paint(g, cellBounds, listManager, base.RowNumber, alignToRight);
				return;
			}
			base.PaintCellContents(g, cellBounds, column, backBr, foreBrush, alignToRight);
		}

		// Token: 0x04000958 RID: 2392
		private bool dataBound;
	}
}
