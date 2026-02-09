using System;
using System.Collections;

namespace System.Data.SqlClient
{
	// Token: 0x020001A8 RID: 424
	internal sealed class BulkCopySimpleResultSet
	{
		// Token: 0x060018A8 RID: 6312 RVA: 0x000AF070 File Offset: 0x000AE470
		internal BulkCopySimpleResultSet()
		{
			this._results = new ArrayList();
		}

		// Token: 0x17000379 RID: 889
		internal Result this[int idx]
		{
			get
			{
				return (Result)this._results[idx];
			}
		}

		// Token: 0x060018AA RID: 6314 RVA: 0x000AF0B0 File Offset: 0x000AE4B0
		internal void SetMetaData(_SqlMetaDataSet metadata)
		{
			this.resultSet = new Result(metadata);
			this._results.Add(this.resultSet);
			this.indexmap = new int[this.resultSet.MetaData.Length];
			for (int i = 0; i < this.indexmap.Length; i++)
			{
				this.indexmap[i] = i;
			}
		}

		// Token: 0x060018AB RID: 6315 RVA: 0x000AF114 File Offset: 0x000AE514
		internal int[] CreateIndexMap()
		{
			return this.indexmap;
		}

		// Token: 0x060018AC RID: 6316 RVA: 0x000AF128 File Offset: 0x000AE528
		internal object[] CreateRowBuffer()
		{
			Row row = new Row(this.resultSet.MetaData.Length);
			this.resultSet.AddRow(row);
			return row.DataFields;
		}

		// Token: 0x04000EB5 RID: 3765
		private ArrayList _results;

		// Token: 0x04000EB6 RID: 3766
		private Result resultSet;

		// Token: 0x04000EB7 RID: 3767
		private int[] indexmap;
	}
}
