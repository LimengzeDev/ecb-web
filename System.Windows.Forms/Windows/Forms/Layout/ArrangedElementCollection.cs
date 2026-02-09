using System;
using System.Collections;

namespace System.Windows.Forms.Layout
{
	// Token: 0x020004D6 RID: 1238
	public class ArrangedElementCollection : IList, ICollection, IEnumerable
	{
		// Token: 0x06005214 RID: 21012 RVA: 0x00157430 File Offset: 0x00155630
		internal ArrangedElementCollection()
		{
			this._innerList = new ArrayList(4);
		}

		// Token: 0x06005215 RID: 21013 RVA: 0x00157444 File Offset: 0x00155644
		internal ArrangedElementCollection(ArrayList innerList)
		{
			this._innerList = innerList;
		}

		// Token: 0x06005216 RID: 21014 RVA: 0x00157453 File Offset: 0x00155653
		private ArrangedElementCollection(int size)
		{
			this._innerList = new ArrayList(size);
		}

		// Token: 0x17001416 RID: 5142
		// (get) Token: 0x06005217 RID: 21015 RVA: 0x00157467 File Offset: 0x00155667
		internal ArrayList InnerList
		{
			get
			{
				return this._innerList;
			}
		}

		// Token: 0x17001417 RID: 5143
		internal virtual IArrangedElement this[int index]
		{
			get
			{
				return (IArrangedElement)this.InnerList[index];
			}
		}

		// Token: 0x06005219 RID: 21017 RVA: 0x00157484 File Offset: 0x00155684
		public override bool Equals(object obj)
		{
			ArrangedElementCollection arrangedElementCollection = obj as ArrangedElementCollection;
			if (arrangedElementCollection == null || this.Count != arrangedElementCollection.Count)
			{
				return false;
			}
			for (int i = 0; i < this.Count; i++)
			{
				if (this.InnerList[i] != arrangedElementCollection.InnerList[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600521A RID: 21018 RVA: 0x001574D9 File Offset: 0x001556D9
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x0600521B RID: 21019 RVA: 0x001574E4 File Offset: 0x001556E4
		internal void MoveElement(IArrangedElement element, int fromIndex, int toIndex)
		{
			int num = toIndex - fromIndex;
			if (num == -1 || num == 1)
			{
				this.InnerList[fromIndex] = this.InnerList[toIndex];
			}
			else
			{
				int sourceIndex;
				int destinationIndex;
				if (num > 0)
				{
					sourceIndex = fromIndex + 1;
					destinationIndex = fromIndex;
				}
				else
				{
					sourceIndex = toIndex;
					destinationIndex = toIndex + 1;
					num = -num;
				}
				ArrangedElementCollection.Copy(this, sourceIndex, this, destinationIndex, num);
			}
			this.InnerList[toIndex] = element;
		}

		// Token: 0x0600521C RID: 21020 RVA: 0x00157548 File Offset: 0x00155748
		private static void Copy(ArrangedElementCollection sourceList, int sourceIndex, ArrangedElementCollection destinationList, int destinationIndex, int length)
		{
			if (sourceIndex < destinationIndex)
			{
				sourceIndex += length;
				destinationIndex += length;
				while (length > 0)
				{
					destinationList.InnerList[--destinationIndex] = sourceList.InnerList[--sourceIndex];
					length--;
				}
				return;
			}
			while (length > 0)
			{
				destinationList.InnerList[destinationIndex++] = sourceList.InnerList[sourceIndex++];
				length--;
			}
		}

		// Token: 0x0600521D RID: 21021 RVA: 0x001575C2 File Offset: 0x001557C2
		void IList.Clear()
		{
			this.InnerList.Clear();
		}

		// Token: 0x17001418 RID: 5144
		// (get) Token: 0x0600521E RID: 21022 RVA: 0x001162BC File Offset: 0x001144BC
		bool IList.IsFixedSize
		{
			get
			{
				return this.InnerList.IsFixedSize;
			}
		}

		// Token: 0x0600521F RID: 21023 RVA: 0x00116048 File Offset: 0x00114248
		bool IList.Contains(object value)
		{
			return this.InnerList.Contains(value);
		}

		// Token: 0x17001419 RID: 5145
		// (get) Token: 0x06005220 RID: 21024 RVA: 0x001575CF File Offset: 0x001557CF
		public virtual bool IsReadOnly
		{
			get
			{
				return this.InnerList.IsReadOnly;
			}
		}

		// Token: 0x06005221 RID: 21025 RVA: 0x001575DC File Offset: 0x001557DC
		void IList.RemoveAt(int index)
		{
			this.InnerList.RemoveAt(index);
		}

		// Token: 0x06005222 RID: 21026 RVA: 0x001575EA File Offset: 0x001557EA
		void IList.Remove(object value)
		{
			this.InnerList.Remove(value);
		}

		// Token: 0x06005223 RID: 21027 RVA: 0x001575F8 File Offset: 0x001557F8
		int IList.Add(object value)
		{
			return this.InnerList.Add(value);
		}

		// Token: 0x06005224 RID: 21028 RVA: 0x001163AC File Offset: 0x001145AC
		int IList.IndexOf(object value)
		{
			return this.InnerList.IndexOf(value);
		}

		// Token: 0x06005225 RID: 21029 RVA: 0x0000A2DB File Offset: 0x000084DB
		void IList.Insert(int index, object value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x1700141A RID: 5146
		object IList.this[int index]
		{
			get
			{
				return this.InnerList[index];
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700141B RID: 5147
		// (get) Token: 0x06005228 RID: 21032 RVA: 0x00157606 File Offset: 0x00155806
		public virtual int Count
		{
			get
			{
				return this.InnerList.Count;
			}
		}

		// Token: 0x1700141C RID: 5148
		// (get) Token: 0x06005229 RID: 21033 RVA: 0x00157613 File Offset: 0x00155813
		object ICollection.SyncRoot
		{
			get
			{
				return this.InnerList.SyncRoot;
			}
		}

		// Token: 0x0600522A RID: 21034 RVA: 0x00116589 File Offset: 0x00114789
		public void CopyTo(Array array, int index)
		{
			this.InnerList.CopyTo(array, index);
		}

		// Token: 0x1700141D RID: 5149
		// (get) Token: 0x0600522B RID: 21035 RVA: 0x00157620 File Offset: 0x00155820
		bool ICollection.IsSynchronized
		{
			get
			{
				return this.InnerList.IsSynchronized;
			}
		}

		// Token: 0x0600522C RID: 21036 RVA: 0x0015762D File Offset: 0x0015582D
		public virtual IEnumerator GetEnumerator()
		{
			return this.InnerList.GetEnumerator();
		}

		// Token: 0x04003481 RID: 13441
		internal static ArrangedElementCollection Empty = new ArrangedElementCollection(0);

		// Token: 0x04003482 RID: 13442
		private ArrayList _innerList;
	}
}
