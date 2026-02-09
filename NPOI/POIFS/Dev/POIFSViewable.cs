using System;
using System.Collections;

namespace NPOI.POIFS.Dev
{
	// Token: 0x020001FF RID: 511
	public interface POIFSViewable
	{
		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x060012C3 RID: 4803
		bool PreferArray { get; }

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x060012C4 RID: 4804
		string ShortDescription { get; }

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x060012C5 RID: 4805
		Array ViewableArray { get; }

		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x060012C6 RID: 4806
		IEnumerator ViewableIterator { get; }
	}
}
