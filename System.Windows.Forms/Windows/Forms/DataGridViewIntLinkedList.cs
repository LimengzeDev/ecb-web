using System;
using System.Collections;

namespace System.Windows.Forms
{
	// Token: 0x020001F1 RID: 497
	internal class DataGridViewIntLinkedList : IEnumerable
	{
		// Token: 0x06001E1F RID: 7711 RVA: 0x00095C2F File Offset: 0x00093E2F
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new DataGridViewIntLinkedListEnumerator(this.headElement);
		}

		// Token: 0x06001E20 RID: 7712 RVA: 0x00095C3C File Offset: 0x00093E3C
		public DataGridViewIntLinkedList()
		{
			this.lastAccessedIndex = -1;
		}

		// Token: 0x06001E21 RID: 7713 RVA: 0x00095C4C File Offset: 0x00093E4C
		public DataGridViewIntLinkedList(DataGridViewIntLinkedList source)
		{
			int num = source.Count;
			for (int i = 0; i < num; i++)
			{
				this.Add(source[i]);
			}
		}

		// Token: 0x1700070F RID: 1807
		public int this[int index]
		{
			get
			{
				if (this.lastAccessedIndex == -1 || index < this.lastAccessedIndex)
				{
					DataGridViewIntLinkedListElement next = this.headElement;
					for (int i = index; i > 0; i--)
					{
						next = next.Next;
					}
					this.lastAccessedElement = next;
					this.lastAccessedIndex = index;
					return next.Int;
				}
				while (this.lastAccessedIndex < index)
				{
					this.lastAccessedElement = this.lastAccessedElement.Next;
					this.lastAccessedIndex++;
				}
				return this.lastAccessedElement.Int;
			}
			set
			{
				if (index != this.lastAccessedIndex)
				{
					int num = this[index];
				}
				this.lastAccessedElement.Int = value;
			}
		}

		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x06001E24 RID: 7716 RVA: 0x00095D2E File Offset: 0x00093F2E
		public int Count
		{
			get
			{
				return this.count;
			}
		}

		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x06001E25 RID: 7717 RVA: 0x00095D36 File Offset: 0x00093F36
		public int HeadInt
		{
			get
			{
				return this.headElement.Int;
			}
		}

		// Token: 0x06001E26 RID: 7718 RVA: 0x00095D44 File Offset: 0x00093F44
		public void Add(int integer)
		{
			DataGridViewIntLinkedListElement dataGridViewIntLinkedListElement = new DataGridViewIntLinkedListElement(integer);
			if (this.headElement != null)
			{
				dataGridViewIntLinkedListElement.Next = this.headElement;
			}
			this.headElement = dataGridViewIntLinkedListElement;
			this.count++;
			this.lastAccessedElement = null;
			this.lastAccessedIndex = -1;
		}

		// Token: 0x06001E27 RID: 7719 RVA: 0x00095D8F File Offset: 0x00093F8F
		public void Clear()
		{
			this.lastAccessedElement = null;
			this.lastAccessedIndex = -1;
			this.headElement = null;
			this.count = 0;
		}

		// Token: 0x06001E28 RID: 7720 RVA: 0x00095DB0 File Offset: 0x00093FB0
		public bool Contains(int integer)
		{
			int num = 0;
			DataGridViewIntLinkedListElement next = this.headElement;
			while (next != null)
			{
				if (next.Int == integer)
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

		// Token: 0x06001E29 RID: 7721 RVA: 0x00095DF0 File Offset: 0x00093FF0
		public int IndexOf(int integer)
		{
			if (this.Contains(integer))
			{
				return this.lastAccessedIndex;
			}
			return -1;
		}

		// Token: 0x06001E2A RID: 7722 RVA: 0x00095E04 File Offset: 0x00094004
		public bool Remove(int integer)
		{
			DataGridViewIntLinkedListElement dataGridViewIntLinkedListElement = null;
			DataGridViewIntLinkedListElement next = this.headElement;
			while (next != null && next.Int != integer)
			{
				dataGridViewIntLinkedListElement = next;
				next = next.Next;
			}
			if (next.Int == integer)
			{
				DataGridViewIntLinkedListElement next2 = next.Next;
				if (dataGridViewIntLinkedListElement == null)
				{
					this.headElement = next2;
				}
				else
				{
					dataGridViewIntLinkedListElement.Next = next2;
				}
				this.count--;
				this.lastAccessedElement = null;
				this.lastAccessedIndex = -1;
				return true;
			}
			return false;
		}

		// Token: 0x06001E2B RID: 7723 RVA: 0x00095E74 File Offset: 0x00094074
		public void RemoveAt(int index)
		{
			DataGridViewIntLinkedListElement dataGridViewIntLinkedListElement = null;
			DataGridViewIntLinkedListElement next = this.headElement;
			while (index > 0)
			{
				dataGridViewIntLinkedListElement = next;
				next = next.Next;
				index--;
			}
			DataGridViewIntLinkedListElement next2 = next.Next;
			if (dataGridViewIntLinkedListElement == null)
			{
				this.headElement = next2;
			}
			else
			{
				dataGridViewIntLinkedListElement.Next = next2;
			}
			this.count--;
			this.lastAccessedElement = null;
			this.lastAccessedIndex = -1;
		}

		// Token: 0x04000D41 RID: 3393
		private DataGridViewIntLinkedListElement lastAccessedElement;

		// Token: 0x04000D42 RID: 3394
		private DataGridViewIntLinkedListElement headElement;

		// Token: 0x04000D43 RID: 3395
		private int count;

		// Token: 0x04000D44 RID: 3396
		private int lastAccessedIndex;
	}
}
