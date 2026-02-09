using System;

namespace System.Data.SqlClient
{
	// Token: 0x020001A6 RID: 422
	internal sealed class Row
	{
		// Token: 0x060018A0 RID: 6304 RVA: 0x000AEF94 File Offset: 0x000AE394
		internal Row(int rowCount)
		{
			this._dataFields = new object[rowCount];
		}

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x060018A1 RID: 6305 RVA: 0x000AEFB4 File Offset: 0x000AE3B4
		internal object[] DataFields
		{
			get
			{
				return this._dataFields;
			}
		}

		// Token: 0x17000375 RID: 885
		internal object this[int index]
		{
			get
			{
				return this._dataFields[index];
			}
		}

		// Token: 0x04000EB2 RID: 3762
		private object[] _dataFields;
	}
}
