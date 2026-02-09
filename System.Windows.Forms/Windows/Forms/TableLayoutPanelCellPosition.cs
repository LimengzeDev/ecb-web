using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows.Forms
{
	// Token: 0x0200037F RID: 895
	[TypeConverter(typeof(TableLayoutPanelCellPositionTypeConverter))]
	public struct TableLayoutPanelCellPosition
	{
		// Token: 0x06003880 RID: 14464 RVA: 0x000FD9D4 File Offset: 0x000FBBD4
		public TableLayoutPanelCellPosition(int column, int row)
		{
			if (row < -1)
			{
				throw new ArgumentOutOfRangeException("row", SR.GetString("InvalidArgument", new object[]
				{
					"row",
					row.ToString(CultureInfo.CurrentCulture)
				}));
			}
			if (column < -1)
			{
				throw new ArgumentOutOfRangeException("column", SR.GetString("InvalidArgument", new object[]
				{
					"column",
					column.ToString(CultureInfo.CurrentCulture)
				}));
			}
			this.row = row;
			this.column = column;
		}

		// Token: 0x17000E1C RID: 3612
		// (get) Token: 0x06003881 RID: 14465 RVA: 0x000FDA5B File Offset: 0x000FBC5B
		// (set) Token: 0x06003882 RID: 14466 RVA: 0x000FDA63 File Offset: 0x000FBC63
		public int Row
		{
			get
			{
				return this.row;
			}
			set
			{
				this.row = value;
			}
		}

		// Token: 0x17000E1D RID: 3613
		// (get) Token: 0x06003883 RID: 14467 RVA: 0x000FDA6C File Offset: 0x000FBC6C
		// (set) Token: 0x06003884 RID: 14468 RVA: 0x000FDA74 File Offset: 0x000FBC74
		public int Column
		{
			get
			{
				return this.column;
			}
			set
			{
				this.column = value;
			}
		}

		// Token: 0x06003885 RID: 14469 RVA: 0x000FDA80 File Offset: 0x000FBC80
		public override bool Equals(object other)
		{
			if (other is TableLayoutPanelCellPosition)
			{
				TableLayoutPanelCellPosition tableLayoutPanelCellPosition = (TableLayoutPanelCellPosition)other;
				return tableLayoutPanelCellPosition.row == this.row && tableLayoutPanelCellPosition.column == this.column;
			}
			return false;
		}

		// Token: 0x06003886 RID: 14470 RVA: 0x000FDABC File Offset: 0x000FBCBC
		public static bool operator ==(TableLayoutPanelCellPosition p1, TableLayoutPanelCellPosition p2)
		{
			return p1.Row == p2.Row && p1.Column == p2.Column;
		}

		// Token: 0x06003887 RID: 14471 RVA: 0x000FDAE0 File Offset: 0x000FBCE0
		public static bool operator !=(TableLayoutPanelCellPosition p1, TableLayoutPanelCellPosition p2)
		{
			return !(p1 == p2);
		}

		// Token: 0x06003888 RID: 14472 RVA: 0x000FDAEC File Offset: 0x000FBCEC
		public override string ToString()
		{
			return this.Column.ToString(CultureInfo.CurrentCulture) + "," + this.Row.ToString(CultureInfo.CurrentCulture);
		}

		// Token: 0x06003889 RID: 14473 RVA: 0x000FDB29 File Offset: 0x000FBD29
		public override int GetHashCode()
		{
			return WindowsFormsUtils.GetCombinedHashCodes(new int[]
			{
				this.row,
				this.column
			});
		}

		// Token: 0x0400226B RID: 8811
		private int row;

		// Token: 0x0400226C RID: 8812
		private int column;
	}
}
