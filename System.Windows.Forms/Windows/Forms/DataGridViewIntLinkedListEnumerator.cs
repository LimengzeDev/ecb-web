using System;
using System.Collections;

namespace System.Windows.Forms
{
	// Token: 0x020001F2 RID: 498
	internal class DataGridViewIntLinkedListEnumerator : IEnumerator
	{
		// Token: 0x06001E2C RID: 7724 RVA: 0x00095ED4 File Offset: 0x000940D4
		public DataGridViewIntLinkedListEnumerator(DataGridViewIntLinkedListElement headElement)
		{
			this.headElement = headElement;
			this.reset = true;
		}

		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x06001E2D RID: 7725 RVA: 0x00095EEA File Offset: 0x000940EA
		object IEnumerator.Current
		{
			get
			{
				return this.current.Int;
			}
		}

		// Token: 0x06001E2E RID: 7726 RVA: 0x00095EFC File Offset: 0x000940FC
		bool IEnumerator.MoveNext()
		{
			if (this.reset)
			{
				this.current = this.headElement;
				this.reset = false;
			}
			else
			{
				this.current = this.current.Next;
			}
			return this.current != null;
		}

		// Token: 0x06001E2F RID: 7727 RVA: 0x00095F35 File Offset: 0x00094135
		void IEnumerator.Reset()
		{
			this.reset = true;
			this.current = null;
		}

		// Token: 0x04000D45 RID: 3397
		private DataGridViewIntLinkedListElement headElement;

		// Token: 0x04000D46 RID: 3398
		private DataGridViewIntLinkedListElement current;

		// Token: 0x04000D47 RID: 3399
		private bool reset;
	}
}
