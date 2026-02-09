using System;
using System.Collections;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x0200050E RID: 1294
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	internal class ArraySubsetEnumerator : IEnumerator
	{
		// Token: 0x06003111 RID: 12561 RVA: 0x000DE2DC File Offset: 0x000DC4DC
		public ArraySubsetEnumerator(Array array, int count)
		{
			this.array = array;
			this.total = count;
			this.current = -1;
		}

		// Token: 0x06003112 RID: 12562 RVA: 0x000DE2F9 File Offset: 0x000DC4F9
		public bool MoveNext()
		{
			if (this.current < this.total - 1)
			{
				this.current++;
				return true;
			}
			return false;
		}

		// Token: 0x06003113 RID: 12563 RVA: 0x000DE31C File Offset: 0x000DC51C
		public void Reset()
		{
			this.current = -1;
		}

		// Token: 0x17000BFA RID: 3066
		// (get) Token: 0x06003114 RID: 12564 RVA: 0x000DE325 File Offset: 0x000DC525
		public object Current
		{
			get
			{
				if (this.current == -1)
				{
					throw new InvalidOperationException();
				}
				return this.array.GetValue(this.current);
			}
		}

		// Token: 0x040028E6 RID: 10470
		private Array array;

		// Token: 0x040028E7 RID: 10471
		private int total;

		// Token: 0x040028E8 RID: 10472
		private int current;
	}
}
