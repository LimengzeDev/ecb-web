using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Linq
{
	// Token: 0x02000093 RID: 147
	internal interface IGrouping<TKey, TElement> : IEnumerable<!1>, IEnumerable
	{
		// Token: 0x1700012A RID: 298
		// (get) Token: 0x0600075F RID: 1887
		TKey Key { get; }
	}
}
