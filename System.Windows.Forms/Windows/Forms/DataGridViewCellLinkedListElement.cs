using System;

namespace System.Windows.Forms
{
	// Token: 0x0200019D RID: 413
	internal class DataGridViewCellLinkedListElement
	{
		// Token: 0x06001B04 RID: 6916 RVA: 0x00087307 File Offset: 0x00085507
		public DataGridViewCellLinkedListElement(DataGridViewCell dataGridViewCell)
		{
			this.dataGridViewCell = dataGridViewCell;
		}

		// Token: 0x17000625 RID: 1573
		// (get) Token: 0x06001B05 RID: 6917 RVA: 0x00087316 File Offset: 0x00085516
		public DataGridViewCell DataGridViewCell
		{
			get
			{
				return this.dataGridViewCell;
			}
		}

		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x06001B06 RID: 6918 RVA: 0x0008731E File Offset: 0x0008551E
		// (set) Token: 0x06001B07 RID: 6919 RVA: 0x00087326 File Offset: 0x00085526
		public DataGridViewCellLinkedListElement Next
		{
			get
			{
				return this.next;
			}
			set
			{
				this.next = value;
			}
		}

		// Token: 0x04000C18 RID: 3096
		private DataGridViewCell dataGridViewCell;

		// Token: 0x04000C19 RID: 3097
		private DataGridViewCellLinkedListElement next;
	}
}
