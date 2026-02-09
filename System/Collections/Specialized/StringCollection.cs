using System;

namespace System.Collections.Specialized
{
	// Token: 0x020003B4 RID: 948
	[Serializable]
	public class StringCollection : IList, ICollection, IEnumerable
	{
		// Token: 0x17000902 RID: 2306
		public string this[int index]
		{
			get
			{
				return (string)this.data[index];
			}
			set
			{
				this.data[index] = value;
			}
		}

		// Token: 0x17000903 RID: 2307
		// (get) Token: 0x060023A4 RID: 9124 RVA: 0x000A83B3 File Offset: 0x000A65B3
		public int Count
		{
			get
			{
				return this.data.Count;
			}
		}

		// Token: 0x17000904 RID: 2308
		// (get) Token: 0x060023A5 RID: 9125 RVA: 0x000A83C0 File Offset: 0x000A65C0
		bool IList.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000905 RID: 2309
		// (get) Token: 0x060023A6 RID: 9126 RVA: 0x000A83C3 File Offset: 0x000A65C3
		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060023A7 RID: 9127 RVA: 0x000A83C6 File Offset: 0x000A65C6
		public int Add(string value)
		{
			return this.data.Add(value);
		}

		// Token: 0x060023A8 RID: 9128 RVA: 0x000A83D4 File Offset: 0x000A65D4
		public void AddRange(string[] value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this.data.AddRange(value);
		}

		// Token: 0x060023A9 RID: 9129 RVA: 0x000A83F0 File Offset: 0x000A65F0
		public void Clear()
		{
			this.data.Clear();
		}

		// Token: 0x060023AA RID: 9130 RVA: 0x000A83FD File Offset: 0x000A65FD
		public bool Contains(string value)
		{
			return this.data.Contains(value);
		}

		// Token: 0x060023AB RID: 9131 RVA: 0x000A840B File Offset: 0x000A660B
		public void CopyTo(string[] array, int index)
		{
			this.data.CopyTo(array, index);
		}

		// Token: 0x060023AC RID: 9132 RVA: 0x000A841A File Offset: 0x000A661A
		public StringEnumerator GetEnumerator()
		{
			return new StringEnumerator(this);
		}

		// Token: 0x060023AD RID: 9133 RVA: 0x000A8422 File Offset: 0x000A6622
		public int IndexOf(string value)
		{
			return this.data.IndexOf(value);
		}

		// Token: 0x060023AE RID: 9134 RVA: 0x000A8430 File Offset: 0x000A6630
		public void Insert(int index, string value)
		{
			this.data.Insert(index, value);
		}

		// Token: 0x17000906 RID: 2310
		// (get) Token: 0x060023AF RID: 9135 RVA: 0x000A843F File Offset: 0x000A663F
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000907 RID: 2311
		// (get) Token: 0x060023B0 RID: 9136 RVA: 0x000A8442 File Offset: 0x000A6642
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060023B1 RID: 9137 RVA: 0x000A8445 File Offset: 0x000A6645
		public void Remove(string value)
		{
			this.data.Remove(value);
		}

		// Token: 0x060023B2 RID: 9138 RVA: 0x000A8453 File Offset: 0x000A6653
		public void RemoveAt(int index)
		{
			this.data.RemoveAt(index);
		}

		// Token: 0x17000908 RID: 2312
		// (get) Token: 0x060023B3 RID: 9139 RVA: 0x000A8461 File Offset: 0x000A6661
		public object SyncRoot
		{
			get
			{
				return this.data.SyncRoot;
			}
		}

		// Token: 0x17000909 RID: 2313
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

		// Token: 0x060023B6 RID: 9142 RVA: 0x000A8486 File Offset: 0x000A6686
		int IList.Add(object value)
		{
			return this.Add((string)value);
		}

		// Token: 0x060023B7 RID: 9143 RVA: 0x000A8494 File Offset: 0x000A6694
		bool IList.Contains(object value)
		{
			return this.Contains((string)value);
		}

		// Token: 0x060023B8 RID: 9144 RVA: 0x000A84A2 File Offset: 0x000A66A2
		int IList.IndexOf(object value)
		{
			return this.IndexOf((string)value);
		}

		// Token: 0x060023B9 RID: 9145 RVA: 0x000A84B0 File Offset: 0x000A66B0
		void IList.Insert(int index, object value)
		{
			this.Insert(index, (string)value);
		}

		// Token: 0x060023BA RID: 9146 RVA: 0x000A84BF File Offset: 0x000A66BF
		void IList.Remove(object value)
		{
			this.Remove((string)value);
		}

		// Token: 0x060023BB RID: 9147 RVA: 0x000A84CD File Offset: 0x000A66CD
		void ICollection.CopyTo(Array array, int index)
		{
			this.data.CopyTo(array, index);
		}

		// Token: 0x060023BC RID: 9148 RVA: 0x000A84DC File Offset: 0x000A66DC
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.data.GetEnumerator();
		}

		// Token: 0x04001FD3 RID: 8147
		private ArrayList data = new ArrayList();
	}
}
