using System;
using System.Globalization;

namespace System.Windows.Forms
{
	// Token: 0x02000205 RID: 517
	public class DataGridViewRowsRemovedEventArgs : EventArgs
	{
		// Token: 0x06001F83 RID: 8067 RVA: 0x0009EEC4 File Offset: 0x0009D0C4
		public DataGridViewRowsRemovedEventArgs(int rowIndex, int rowCount)
		{
			if (rowIndex < 0)
			{
				throw new ArgumentOutOfRangeException("rowIndex", SR.GetString("InvalidLowBoundArgumentEx", new object[]
				{
					"rowIndex",
					rowIndex.ToString(CultureInfo.CurrentCulture),
					0.ToString(CultureInfo.CurrentCulture)
				}));
			}
			if (rowCount < 1)
			{
				throw new ArgumentOutOfRangeException("rowCount", SR.GetString("InvalidLowBoundArgumentEx", new object[]
				{
					"rowCount",
					rowCount.ToString(CultureInfo.CurrentCulture),
					1.ToString(CultureInfo.CurrentCulture)
				}));
			}
			this.rowIndex = rowIndex;
			this.rowCount = rowCount;
		}

		// Token: 0x17000779 RID: 1913
		// (get) Token: 0x06001F84 RID: 8068 RVA: 0x0009EF73 File Offset: 0x0009D173
		public int RowIndex
		{
			get
			{
				return this.rowIndex;
			}
		}

		// Token: 0x1700077A RID: 1914
		// (get) Token: 0x06001F85 RID: 8069 RVA: 0x0009EF7B File Offset: 0x0009D17B
		public int RowCount
		{
			get
			{
				return this.rowCount;
			}
		}

		// Token: 0x04000DAD RID: 3501
		private int rowIndex;

		// Token: 0x04000DAE RID: 3502
		private int rowCount;
	}
}
