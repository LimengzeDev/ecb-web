using System;

namespace System.Data.Common
{
	// Token: 0x020002D6 RID: 726
	internal sealed class LoadAdapter : DataAdapter
	{
		// Token: 0x06002D24 RID: 11556 RVA: 0x001243CC File Offset: 0x001237CC
		internal LoadAdapter()
		{
		}

		// Token: 0x06002D25 RID: 11557 RVA: 0x001243E0 File Offset: 0x001237E0
		internal int FillFromReader(DataTable[] dataTables, IDataReader dataReader, int startRecord, int maxRecords)
		{
			return this.Fill(dataTables, dataReader, startRecord, maxRecords);
		}
	}
}
