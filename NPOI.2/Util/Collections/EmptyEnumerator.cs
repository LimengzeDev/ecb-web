using System;
using System.Collections;

namespace NPOI.Util.Collections
{
	// Token: 0x020002B2 RID: 690
	public sealed class EmptyEnumerator : IEnumerator
	{
		// Token: 0x06001935 RID: 6453 RVA: 0x00046ACD File Offset: 0x00044CCD
		private EmptyEnumerator()
		{
		}

		// Token: 0x06001936 RID: 6454 RVA: 0x00046AD5 File Offset: 0x00044CD5
		public bool MoveNext()
		{
			return false;
		}

		// Token: 0x06001937 RID: 6455 RVA: 0x00046AD8 File Offset: 0x00044CD8
		public void Reset()
		{
		}

		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x06001938 RID: 6456 RVA: 0x00046ADA File Offset: 0x00044CDA
		public object Current
		{
			get
			{
				throw new InvalidOperationException("No elements");
			}
		}

		// Token: 0x04000BF2 RID: 3058
		public static readonly IEnumerator Instance = new EmptyEnumerator();
	}
}
