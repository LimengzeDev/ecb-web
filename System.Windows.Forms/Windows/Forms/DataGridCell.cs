using System;
using System.Globalization;

namespace System.Windows.Forms
{
	// Token: 0x0200016E RID: 366
	public struct DataGridCell
	{
		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x06001302 RID: 4866 RVA: 0x000486F4 File Offset: 0x000468F4
		// (set) Token: 0x06001303 RID: 4867 RVA: 0x000486FC File Offset: 0x000468FC
		public int ColumnNumber
		{
			get
			{
				return this.columnNumber;
			}
			set
			{
				this.columnNumber = value;
			}
		}

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x06001304 RID: 4868 RVA: 0x00048705 File Offset: 0x00046905
		// (set) Token: 0x06001305 RID: 4869 RVA: 0x0004870D File Offset: 0x0004690D
		public int RowNumber
		{
			get
			{
				return this.rowNumber;
			}
			set
			{
				this.rowNumber = value;
			}
		}

		// Token: 0x06001306 RID: 4870 RVA: 0x00048716 File Offset: 0x00046916
		public DataGridCell(int r, int c)
		{
			this.rowNumber = r;
			this.columnNumber = c;
		}

		// Token: 0x06001307 RID: 4871 RVA: 0x00048728 File Offset: 0x00046928
		public override bool Equals(object o)
		{
			if (o is DataGridCell)
			{
				DataGridCell dataGridCell = (DataGridCell)o;
				return dataGridCell.RowNumber == this.RowNumber && dataGridCell.ColumnNumber == this.ColumnNumber;
			}
			return false;
		}

		// Token: 0x06001308 RID: 4872 RVA: 0x00048766 File Offset: 0x00046966
		public override int GetHashCode()
		{
			return (~this.rowNumber * (this.columnNumber + 1) & 16776960) >> 8;
		}

		// Token: 0x06001309 RID: 4873 RVA: 0x00048780 File Offset: 0x00046980
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"DataGridCell {RowNumber = ",
				this.RowNumber.ToString(CultureInfo.CurrentCulture),
				", ColumnNumber = ",
				this.ColumnNumber.ToString(CultureInfo.CurrentCulture),
				"}"
			});
		}

		// Token: 0x04000986 RID: 2438
		private int rowNumber;

		// Token: 0x04000987 RID: 2439
		private int columnNumber;
	}
}
