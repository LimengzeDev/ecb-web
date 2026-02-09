using System;
using System.Collections;

namespace System.Windows.Forms
{
	// Token: 0x0200019B RID: 411
	internal class DataGridViewCellLinkedList : IEnumerable
	{
		// Token: 0x06001AF6 RID: 6902 RVA: 0x00087042 File Offset: 0x00085242
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new DataGridViewCellLinkedListEnumerator(this.headElement);
		}

		// Token: 0x06001AF7 RID: 6903 RVA: 0x0008704F File Offset: 0x0008524F
		public DataGridViewCellLinkedList()
		{
			this.lastAccessedIndex = -1;
		}

		// Token: 0x17000621 RID: 1569
		public DataGridViewCell this[int index]
		{
			get
			{
				if (this.lastAccessedIndex == -1 || index < this.lastAccessedIndex)
				{
					DataGridViewCellLinkedListElement next = this.headElement;
					for (int i = index; i > 0; i--)
					{
						next = next.Next;
					}
					this.lastAccessedElement = next;
					this.lastAccessedIndex = index;
					return next.DataGridViewCell;
				}
				while (this.lastAccessedIndex < index)
				{
					this.lastAccessedElement = this.lastAccessedElement.Next;
					this.lastAccessedIndex++;
				}
				return this.lastAccessedElement.DataGridViewCell;
			}
		}

		// Token: 0x17000622 RID: 1570
		// (get) Token: 0x06001AF9 RID: 6905 RVA: 0x000870E1 File Offset: 0x000852E1
		public int Count
		{
			get
			{
				return this.count;
			}
		}

		// Token: 0x17000623 RID: 1571
		// (get) Token: 0x06001AFA RID: 6906 RVA: 0x000870E9 File Offset: 0x000852E9
		public DataGridViewCell HeadCell
		{
			get
			{
				return this.headElement.DataGridViewCell;
			}
		}

		// Token: 0x06001AFB RID: 6907 RVA: 0x000870F8 File Offset: 0x000852F8
		public void Add(DataGridViewCell dataGridViewCell)
		{
			DataGridViewCellLinkedListElement dataGridViewCellLinkedListElement = new DataGridViewCellLinkedListElement(dataGridViewCell);
			if (this.headElement != null)
			{
				dataGridViewCellLinkedListElement.Next = this.headElement;
			}
			this.headElement = dataGridViewCellLinkedListElement;
			this.count++;
			this.lastAccessedElement = null;
			this.lastAccessedIndex = -1;
		}

		// Token: 0x06001AFC RID: 6908 RVA: 0x00087143 File Offset: 0x00085343
		public void Clear()
		{
			this.lastAccessedElement = null;
			this.lastAccessedIndex = -1;
			this.headElement = null;
			this.count = 0;
		}

		// Token: 0x06001AFD RID: 6909 RVA: 0x00087164 File Offset: 0x00085364
		public bool Contains(DataGridViewCell dataGridViewCell)
		{
			int num = 0;
			DataGridViewCellLinkedListElement next = this.headElement;
			while (next != null)
			{
				if (next.DataGridViewCell == dataGridViewCell)
				{
					this.lastAccessedElement = next;
					this.lastAccessedIndex = num;
					return true;
				}
				next = next.Next;
				num++;
			}
			return false;
		}

		// Token: 0x06001AFE RID: 6910 RVA: 0x000871A4 File Offset: 0x000853A4
		public bool Remove(DataGridViewCell dataGridViewCell)
		{
			DataGridViewCellLinkedListElement dataGridViewCellLinkedListElement = null;
			DataGridViewCellLinkedListElement next = this.headElement;
			while (next != null && next.DataGridViewCell != dataGridViewCell)
			{
				dataGridViewCellLinkedListElement = next;
				next = next.Next;
			}
			if (next.DataGridViewCell == dataGridViewCell)
			{
				DataGridViewCellLinkedListElement next2 = next.Next;
				if (dataGridViewCellLinkedListElement == null)
				{
					this.headElement = next2;
				}
				else
				{
					dataGridViewCellLinkedListElement.Next = next2;
				}
				this.count--;
				this.lastAccessedElement = null;
				this.lastAccessedIndex = -1;
				return true;
			}
			return false;
		}

		// Token: 0x06001AFF RID: 6911 RVA: 0x00087214 File Offset: 0x00085414
		public int RemoveAllCellsAtBand(bool column, int bandIndex)
		{
			int num = 0;
			DataGridViewCellLinkedListElement dataGridViewCellLinkedListElement = null;
			DataGridViewCellLinkedListElement dataGridViewCellLinkedListElement2 = this.headElement;
			while (dataGridViewCellLinkedListElement2 != null)
			{
				if ((column && dataGridViewCellLinkedListElement2.DataGridViewCell.ColumnIndex == bandIndex) || (!column && dataGridViewCellLinkedListElement2.DataGridViewCell.RowIndex == bandIndex))
				{
					DataGridViewCellLinkedListElement next = dataGridViewCellLinkedListElement2.Next;
					if (dataGridViewCellLinkedListElement == null)
					{
						this.headElement = next;
					}
					else
					{
						dataGridViewCellLinkedListElement.Next = next;
					}
					dataGridViewCellLinkedListElement2 = next;
					this.count--;
					this.lastAccessedElement = null;
					this.lastAccessedIndex = -1;
					num++;
				}
				else
				{
					dataGridViewCellLinkedListElement = dataGridViewCellLinkedListElement2;
					dataGridViewCellLinkedListElement2 = dataGridViewCellLinkedListElement2.Next;
				}
			}
			return num;
		}

		// Token: 0x04000C11 RID: 3089
		private DataGridViewCellLinkedListElement lastAccessedElement;

		// Token: 0x04000C12 RID: 3090
		private DataGridViewCellLinkedListElement headElement;

		// Token: 0x04000C13 RID: 3091
		private int count;

		// Token: 0x04000C14 RID: 3092
		private int lastAccessedIndex;
	}
}
