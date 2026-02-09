using System;
using System.Collections.Generic;

namespace System.Data.SqlClient
{
	// Token: 0x02000221 RID: 545
	internal sealed class _SqlMetaDataSetCollection : ICloneable
	{
		// Token: 0x0600221C RID: 8732 RVA: 0x000EDF5C File Offset: 0x000ED35C
		internal _SqlMetaDataSetCollection()
		{
			this.altMetaDataSetArray = new List<_SqlMetaDataSet>();
		}

		// Token: 0x0600221D RID: 8733 RVA: 0x000EDF7C File Offset: 0x000ED37C
		internal void SetAltMetaData(_SqlMetaDataSet altMetaDataSet)
		{
			int id = (int)altMetaDataSet.id;
			for (int i = 0; i < this.altMetaDataSetArray.Count; i++)
			{
				if ((int)this.altMetaDataSetArray[i].id == id)
				{
					this.altMetaDataSetArray[i] = altMetaDataSet;
					return;
				}
			}
			this.altMetaDataSetArray.Add(altMetaDataSet);
		}

		// Token: 0x0600221E RID: 8734 RVA: 0x000EDFD4 File Offset: 0x000ED3D4
		internal _SqlMetaDataSet GetAltMetaData(int id)
		{
			foreach (_SqlMetaDataSet sqlMetaDataSet in this.altMetaDataSetArray)
			{
				if ((int)sqlMetaDataSet.id == id)
				{
					return sqlMetaDataSet;
				}
			}
			return null;
		}

		// Token: 0x0600221F RID: 8735 RVA: 0x000EE03C File Offset: 0x000ED43C
		public object Clone()
		{
			_SqlMetaDataSetCollection sqlMetaDataSetCollection = new _SqlMetaDataSetCollection();
			sqlMetaDataSetCollection.metaDataSet = ((this.metaDataSet == null) ? null : ((_SqlMetaDataSet)this.metaDataSet.Clone()));
			foreach (_SqlMetaDataSet sqlMetaDataSet in this.altMetaDataSetArray)
			{
				sqlMetaDataSetCollection.altMetaDataSetArray.Add((_SqlMetaDataSet)sqlMetaDataSet.Clone());
			}
			return sqlMetaDataSetCollection;
		}

		// Token: 0x0400146F RID: 5231
		private readonly List<_SqlMetaDataSet> altMetaDataSetArray;

		// Token: 0x04001470 RID: 5232
		internal _SqlMetaDataSet metaDataSet;
	}
}
