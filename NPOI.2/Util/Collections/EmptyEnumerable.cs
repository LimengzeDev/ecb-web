using System;
using System.Collections;

namespace NPOI.Util.Collections
{
	// Token: 0x020002B1 RID: 689
	public sealed class EmptyEnumerable : IEnumerable
	{
		// Token: 0x06001932 RID: 6450 RVA: 0x00046AB2 File Offset: 0x00044CB2
		private EmptyEnumerable()
		{
		}

		// Token: 0x06001933 RID: 6451 RVA: 0x00046ABA File Offset: 0x00044CBA
		public IEnumerator GetEnumerator()
		{
			return EmptyEnumerator.Instance;
		}

		// Token: 0x04000BF1 RID: 3057
		public static readonly IEnumerable Instance = new EmptyEnumerable();
	}
}
