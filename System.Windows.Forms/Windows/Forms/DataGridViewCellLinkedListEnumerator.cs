using System;
using System.Collections;

namespace System.Windows.Forms
{
	// Token: 0x0200019C RID: 412
	internal class DataGridViewCellLinkedListEnumerator : IEnumerator
	{
		// Token: 0x06001B00 RID: 6912 RVA: 0x0008729B File Offset: 0x0008549B
		public DataGridViewCellLinkedListEnumerator(DataGridViewCellLinkedListElement headElement)
		{
			this.headElement = headElement;
			this.reset = true;
		}

		// Token: 0x17000624 RID: 1572
		// (get) Token: 0x06001B01 RID: 6913 RVA: 0x000872B1 File Offset: 0x000854B1
		object IEnumerator.Current
		{
			get
			{
				return this.current.DataGridViewCell;
			}
		}

		// Token: 0x06001B02 RID: 6914 RVA: 0x000872BE File Offset: 0x000854BE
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

		// Token: 0x06001B03 RID: 6915 RVA: 0x000872F7 File Offset: 0x000854F7
		void IEnumerator.Reset()
		{
			this.reset = true;
			this.current = null;
		}

		// Token: 0x04000C15 RID: 3093
		private DataGridViewCellLinkedListElement headElement;

		// Token: 0x04000C16 RID: 3094
		private DataGridViewCellLinkedListElement current;

		// Token: 0x04000C17 RID: 3095
		private bool reset;
	}
}
