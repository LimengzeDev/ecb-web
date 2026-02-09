using System;
using System.Collections;

namespace System.Data.SqlClient
{
	// Token: 0x020001A7 RID: 423
	internal sealed class Result
	{
		// Token: 0x060018A3 RID: 6307 RVA: 0x000AEFE0 File Offset: 0x000AE3E0
		internal Result(_SqlMetaDataSet metadata)
		{
			this._metadata = metadata;
			this._rowset = new ArrayList();
		}

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x060018A4 RID: 6308 RVA: 0x000AF008 File Offset: 0x000AE408
		internal int Count
		{
			get
			{
				return this._rowset.Count;
			}
		}

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x060018A5 RID: 6309 RVA: 0x000AF020 File Offset: 0x000AE420
		internal _SqlMetaDataSet MetaData
		{
			get
			{
				return this._metadata;
			}
		}

		// Token: 0x17000378 RID: 888
		internal Row this[int index]
		{
			get
			{
				return (Row)this._rowset[index];
			}
		}

		// Token: 0x060018A7 RID: 6311 RVA: 0x000AF054 File Offset: 0x000AE454
		internal void AddRow(Row row)
		{
			this._rowset.Add(row);
		}

		// Token: 0x04000EB3 RID: 3763
		private _SqlMetaDataSet _metadata;

		// Token: 0x04000EB4 RID: 3764
		private ArrayList _rowset;
	}
}
