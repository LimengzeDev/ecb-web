using System;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x0200020B RID: 523
	public class DataGridViewSortCompareEventArgs : HandledEventArgs
	{
		// Token: 0x06001FD2 RID: 8146 RVA: 0x0009F202 File Offset: 0x0009D402
		public DataGridViewSortCompareEventArgs(DataGridViewColumn dataGridViewColumn, object cellValue1, object cellValue2, int rowIndex1, int rowIndex2)
		{
			this.dataGridViewColumn = dataGridViewColumn;
			this.cellValue1 = cellValue1;
			this.cellValue2 = cellValue2;
			this.rowIndex1 = rowIndex1;
			this.rowIndex2 = rowIndex2;
		}

		// Token: 0x17000795 RID: 1941
		// (get) Token: 0x06001FD3 RID: 8147 RVA: 0x0009F22F File Offset: 0x0009D42F
		public object CellValue1
		{
			get
			{
				return this.cellValue1;
			}
		}

		// Token: 0x17000796 RID: 1942
		// (get) Token: 0x06001FD4 RID: 8148 RVA: 0x0009F237 File Offset: 0x0009D437
		public object CellValue2
		{
			get
			{
				return this.cellValue2;
			}
		}

		// Token: 0x17000797 RID: 1943
		// (get) Token: 0x06001FD5 RID: 8149 RVA: 0x0009F23F File Offset: 0x0009D43F
		public DataGridViewColumn Column
		{
			get
			{
				return this.dataGridViewColumn;
			}
		}

		// Token: 0x17000798 RID: 1944
		// (get) Token: 0x06001FD6 RID: 8150 RVA: 0x0009F247 File Offset: 0x0009D447
		public int RowIndex1
		{
			get
			{
				return this.rowIndex1;
			}
		}

		// Token: 0x17000799 RID: 1945
		// (get) Token: 0x06001FD7 RID: 8151 RVA: 0x0009F24F File Offset: 0x0009D44F
		public int RowIndex2
		{
			get
			{
				return this.rowIndex2;
			}
		}

		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x06001FD8 RID: 8152 RVA: 0x0009F257 File Offset: 0x0009D457
		// (set) Token: 0x06001FD9 RID: 8153 RVA: 0x0009F25F File Offset: 0x0009D45F
		public int SortResult
		{
			get
			{
				return this.sortResult;
			}
			set
			{
				this.sortResult = value;
			}
		}

		// Token: 0x04000DBA RID: 3514
		private DataGridViewColumn dataGridViewColumn;

		// Token: 0x04000DBB RID: 3515
		private object cellValue1;

		// Token: 0x04000DBC RID: 3516
		private object cellValue2;

		// Token: 0x04000DBD RID: 3517
		private int sortResult;

		// Token: 0x04000DBE RID: 3518
		private int rowIndex1;

		// Token: 0x04000DBF RID: 3519
		private int rowIndex2;
	}
}
