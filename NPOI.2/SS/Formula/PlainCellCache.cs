using System;
using System.Collections;

namespace NPOI.SS.Formula
{
	// Token: 0x0200037A RID: 890
	internal class PlainCellCache
	{
		// Token: 0x060020E8 RID: 8424 RVA: 0x0005F5D0 File Offset: 0x0005D7D0
		public PlainCellCache()
		{
			this._plainValueEntriesByLoc = new Hashtable();
		}

		// Token: 0x060020E9 RID: 8425 RVA: 0x0005F5E3 File Offset: 0x0005D7E3
		public void Put(Loc key, PlainValueCellCacheEntry cce)
		{
			this._plainValueEntriesByLoc[key] = cce;
		}

		// Token: 0x060020EA RID: 8426 RVA: 0x0005F5F2 File Offset: 0x0005D7F2
		public void Clear()
		{
			this._plainValueEntriesByLoc.Clear();
		}

		// Token: 0x060020EB RID: 8427 RVA: 0x0005F5FF File Offset: 0x0005D7FF
		public PlainValueCellCacheEntry Get(Loc key)
		{
			return (PlainValueCellCacheEntry)this._plainValueEntriesByLoc[key];
		}

		// Token: 0x060020EC RID: 8428 RVA: 0x0005F612 File Offset: 0x0005D812
		public void Remove(Loc key)
		{
			this._plainValueEntriesByLoc.Remove(key);
		}

		// Token: 0x04000FB9 RID: 4025
		private Hashtable _plainValueEntriesByLoc;
	}
}
