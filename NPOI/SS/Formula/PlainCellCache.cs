using System;
using System.Collections;

namespace NPOI.SS.Formula
{
	// Token: 0x020004D1 RID: 1233
	public class PlainCellCache
	{
		// Token: 0x06002AED RID: 10989 RVA: 0x0008B3F4 File Offset: 0x000895F4
		public PlainCellCache()
		{
			this._plainValueEntriesByLoc = new Hashtable();
		}

		// Token: 0x06002AEE RID: 10990 RVA: 0x0008B407 File Offset: 0x00089607
		public void Put(Loc key, PlainValueCellCacheEntry cce)
		{
			this._plainValueEntriesByLoc[key] = cce;
		}

		// Token: 0x06002AEF RID: 10991 RVA: 0x0008B416 File Offset: 0x00089616
		public void Clear()
		{
			this._plainValueEntriesByLoc.Clear();
		}

		// Token: 0x06002AF0 RID: 10992 RVA: 0x0008B423 File Offset: 0x00089623
		public PlainValueCellCacheEntry Get(Loc key)
		{
			return (PlainValueCellCacheEntry)this._plainValueEntriesByLoc[key];
		}

		// Token: 0x06002AF1 RID: 10993 RVA: 0x0008B436 File Offset: 0x00089636
		public void Remove(Loc key)
		{
			this._plainValueEntriesByLoc.Remove(key);
		}

		// Token: 0x04001404 RID: 5124
		private Hashtable _plainValueEntriesByLoc;
	}
}
