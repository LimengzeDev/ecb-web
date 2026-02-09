using System;
using System.Collections;
using System.ComponentModel;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	// Token: 0x02000119 RID: 281
	public class AutoCompleteStringCollection : IList, ICollection, IEnumerable
	{
		// Token: 0x17000215 RID: 533
		public string this[int index]
		{
			get
			{
				return (string)this.data[index];
			}
			set
			{
				this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Remove, this.data[index]));
				this.data[index] = value;
				this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Add, value));
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000630 RID: 1584 RVA: 0x00011CE3 File Offset: 0x0000FEE3
		public int Count
		{
			get
			{
				return this.data.Count;
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000631 RID: 1585 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		bool IList.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000632 RID: 1586 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06000633 RID: 1587 RVA: 0x00011CF0 File Offset: 0x0000FEF0
		// (remove) Token: 0x06000634 RID: 1588 RVA: 0x00011D09 File Offset: 0x0000FF09
		public event CollectionChangeEventHandler CollectionChanged
		{
			add
			{
				this.onCollectionChanged = (CollectionChangeEventHandler)Delegate.Combine(this.onCollectionChanged, value);
			}
			remove
			{
				this.onCollectionChanged = (CollectionChangeEventHandler)Delegate.Remove(this.onCollectionChanged, value);
			}
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x00011D22 File Offset: 0x0000FF22
		protected void OnCollectionChanged(CollectionChangeEventArgs e)
		{
			if (this.onCollectionChanged != null)
			{
				this.onCollectionChanged(this, e);
			}
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x00011D3C File Offset: 0x0000FF3C
		public int Add(string value)
		{
			int result = this.data.Add(value);
			this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Add, value));
			return result;
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x00011D64 File Offset: 0x0000FF64
		public void AddRange(string[] value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this.data.AddRange(value);
			this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Refresh, null));
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x00011D8D File Offset: 0x0000FF8D
		public void Clear()
		{
			this.data.Clear();
			this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Refresh, null));
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x00011DA7 File Offset: 0x0000FFA7
		public bool Contains(string value)
		{
			return this.data.Contains(value);
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x00011DB5 File Offset: 0x0000FFB5
		public void CopyTo(string[] array, int index)
		{
			this.data.CopyTo(array, index);
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x00011DC4 File Offset: 0x0000FFC4
		public int IndexOf(string value)
		{
			return this.data.IndexOf(value);
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x00011DD2 File Offset: 0x0000FFD2
		public void Insert(int index, string value)
		{
			this.data.Insert(index, value);
			this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Add, value));
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x0600063D RID: 1597 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x0600063E RID: 1598 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x00011DEE File Offset: 0x0000FFEE
		public void Remove(string value)
		{
			this.data.Remove(value);
			this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Remove, value));
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x00011E0C File Offset: 0x0001000C
		public void RemoveAt(int index)
		{
			string element = (string)this.data[index];
			this.data.RemoveAt(index);
			this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Remove, element));
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000641 RID: 1601 RVA: 0x000069ED File Offset: 0x00004BED
		public object SyncRoot
		{
			[HostProtection(SecurityAction.LinkDemand, Synchronization = true)]
			get
			{
				return this;
			}
		}

		// Token: 0x1700021C RID: 540
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				this[index] = (string)value;
			}
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x00011E5C File Offset: 0x0001005C
		int IList.Add(object value)
		{
			return this.Add((string)value);
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x00011E6A File Offset: 0x0001006A
		bool IList.Contains(object value)
		{
			return this.Contains((string)value);
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x00011E78 File Offset: 0x00010078
		int IList.IndexOf(object value)
		{
			return this.IndexOf((string)value);
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x00011E86 File Offset: 0x00010086
		void IList.Insert(int index, object value)
		{
			this.Insert(index, (string)value);
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x00011E95 File Offset: 0x00010095
		void IList.Remove(object value)
		{
			this.Remove((string)value);
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x00011DB5 File Offset: 0x0000FFB5
		void ICollection.CopyTo(Array array, int index)
		{
			this.data.CopyTo(array, index);
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x00011EA3 File Offset: 0x000100A3
		public IEnumerator GetEnumerator()
		{
			return this.data.GetEnumerator();
		}

		// Token: 0x04000563 RID: 1379
		private CollectionChangeEventHandler onCollectionChanged;

		// Token: 0x04000564 RID: 1380
		private ArrayList data = new ArrayList();
	}
}
