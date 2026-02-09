using System;
using System.Collections;

namespace NPOI.POIFS.Dev
{
	// Token: 0x02000072 RID: 114
	public interface POIFSViewable
	{
		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000389 RID: 905
		bool PreferArray { get; }

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x0600038A RID: 906
		string ShortDescription { get; }

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x0600038B RID: 907
		Array ViewableArray { get; }

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x0600038C RID: 908
		IEnumerator ViewableIterator { get; }
	}
}
