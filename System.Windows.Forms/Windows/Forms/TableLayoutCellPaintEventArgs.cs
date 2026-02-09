using System;
using System.Drawing;

namespace System.Windows.Forms
{
	// Token: 0x02000388 RID: 904
	public class TableLayoutCellPaintEventArgs : PaintEventArgs
	{
		// Token: 0x060038E1 RID: 14561 RVA: 0x000FEA83 File Offset: 0x000FCC83
		public TableLayoutCellPaintEventArgs(Graphics g, Rectangle clipRectangle, Rectangle cellBounds, int column, int row) : base(g, clipRectangle)
		{
			this.bounds = cellBounds;
			this.row = row;
			this.column = column;
		}

		// Token: 0x17000E36 RID: 3638
		// (get) Token: 0x060038E2 RID: 14562 RVA: 0x000FEAA4 File Offset: 0x000FCCA4
		public Rectangle CellBounds
		{
			get
			{
				return this.bounds;
			}
		}

		// Token: 0x17000E37 RID: 3639
		// (get) Token: 0x060038E3 RID: 14563 RVA: 0x000FEAAC File Offset: 0x000FCCAC
		public int Row
		{
			get
			{
				return this.row;
			}
		}

		// Token: 0x17000E38 RID: 3640
		// (get) Token: 0x060038E4 RID: 14564 RVA: 0x000FEAB4 File Offset: 0x000FCCB4
		public int Column
		{
			get
			{
				return this.column;
			}
		}

		// Token: 0x0400227D RID: 8829
		private Rectangle bounds;

		// Token: 0x0400227E RID: 8830
		private int row;

		// Token: 0x0400227F RID: 8831
		private int column;
	}
}
