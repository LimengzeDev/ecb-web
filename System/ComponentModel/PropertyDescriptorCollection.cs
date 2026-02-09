using System;
using System.Collections;
using System.Collections.Specialized;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x0200059B RID: 1435
	[HostProtection(SecurityAction.LinkDemand, Synchronization = true)]
	public class PropertyDescriptorCollection : ICollection, IEnumerable, IList, IDictionary
	{
		// Token: 0x06003543 RID: 13635 RVA: 0x000E7714 File Offset: 0x000E5914
		public PropertyDescriptorCollection(PropertyDescriptor[] properties)
		{
			this.properties = properties;
			if (properties == null)
			{
				this.properties = new PropertyDescriptor[0];
				this.propCount = 0;
			}
			else
			{
				this.propCount = properties.Length;
			}
			this.propsOwned = true;
		}

		// Token: 0x06003544 RID: 13636 RVA: 0x000E7752 File Offset: 0x000E5952
		public PropertyDescriptorCollection(PropertyDescriptor[] properties, bool readOnly) : this(properties)
		{
			this.readOnly = readOnly;
		}

		// Token: 0x06003545 RID: 13637 RVA: 0x000E7764 File Offset: 0x000E5964
		private PropertyDescriptorCollection(PropertyDescriptor[] properties, int propCount, string[] namedSort, IComparer comparer)
		{
			this.propsOwned = false;
			if (namedSort != null)
			{
				this.namedSort = (string[])namedSort.Clone();
			}
			this.comparer = comparer;
			this.properties = properties;
			this.propCount = propCount;
			this.needSort = true;
		}

		// Token: 0x17000CFE RID: 3326
		// (get) Token: 0x06003546 RID: 13638 RVA: 0x000E77B6 File Offset: 0x000E59B6
		public int Count
		{
			get
			{
				return this.propCount;
			}
		}

		// Token: 0x17000CFF RID: 3327
		public virtual PropertyDescriptor this[int index]
		{
			get
			{
				if (index >= this.propCount)
				{
					throw new IndexOutOfRangeException();
				}
				this.EnsurePropsOwned();
				return this.properties[index];
			}
		}

		// Token: 0x17000D00 RID: 3328
		public virtual PropertyDescriptor this[string name]
		{
			get
			{
				return this.Find(name, false);
			}
		}

		// Token: 0x06003549 RID: 13641 RVA: 0x000E77E8 File Offset: 0x000E59E8
		public int Add(PropertyDescriptor value)
		{
			if (this.readOnly)
			{
				throw new NotSupportedException();
			}
			this.EnsureSize(this.propCount + 1);
			PropertyDescriptor[] array = this.properties;
			int num = this.propCount;
			this.propCount = num + 1;
			array[num] = value;
			return this.propCount - 1;
		}

		// Token: 0x0600354A RID: 13642 RVA: 0x000E7832 File Offset: 0x000E5A32
		public void Clear()
		{
			if (this.readOnly)
			{
				throw new NotSupportedException();
			}
			this.propCount = 0;
			this.cachedFoundProperties = null;
		}

		// Token: 0x0600354B RID: 13643 RVA: 0x000E7850 File Offset: 0x000E5A50
		public bool Contains(PropertyDescriptor value)
		{
			return this.IndexOf(value) >= 0;
		}

		// Token: 0x0600354C RID: 13644 RVA: 0x000E785F File Offset: 0x000E5A5F
		public void CopyTo(Array array, int index)
		{
			this.EnsurePropsOwned();
			Array.Copy(this.properties, 0, array, index, this.Count);
		}

		// Token: 0x0600354D RID: 13645 RVA: 0x000E787C File Offset: 0x000E5A7C
		private void EnsurePropsOwned()
		{
			if (!this.propsOwned)
			{
				this.propsOwned = true;
				if (this.properties != null)
				{
					PropertyDescriptor[] destinationArray = new PropertyDescriptor[this.Count];
					Array.Copy(this.properties, 0, destinationArray, 0, this.Count);
					this.properties = destinationArray;
				}
			}
			if (this.needSort)
			{
				this.needSort = false;
				this.InternalSort(this.namedSort);
			}
		}

		// Token: 0x0600354E RID: 13646 RVA: 0x000E78E4 File Offset: 0x000E5AE4
		private void EnsureSize(int sizeNeeded)
		{
			if (sizeNeeded <= this.properties.Length)
			{
				return;
			}
			if (this.properties == null || this.properties.Length == 0)
			{
				this.propCount = 0;
				this.properties = new PropertyDescriptor[sizeNeeded];
				return;
			}
			this.EnsurePropsOwned();
			int num = Math.Max(sizeNeeded, this.properties.Length * 2);
			PropertyDescriptor[] destinationArray = new PropertyDescriptor[num];
			Array.Copy(this.properties, 0, destinationArray, 0, this.propCount);
			this.properties = destinationArray;
		}

		// Token: 0x0600354F RID: 13647 RVA: 0x000E795C File Offset: 0x000E5B5C
		public virtual PropertyDescriptor Find(string name, bool ignoreCase)
		{
			PropertyDescriptor result;
			lock (this)
			{
				PropertyDescriptor propertyDescriptor = null;
				if (this.cachedFoundProperties == null || this.cachedIgnoreCase != ignoreCase)
				{
					this.cachedIgnoreCase = ignoreCase;
					this.cachedFoundProperties = new HybridDictionary(ignoreCase);
				}
				object obj = this.cachedFoundProperties[name];
				if (obj != null)
				{
					result = (PropertyDescriptor)obj;
				}
				else
				{
					for (int i = 0; i < this.propCount; i++)
					{
						if (ignoreCase)
						{
							if (string.Equals(this.properties[i].Name, name, StringComparison.OrdinalIgnoreCase))
							{
								this.cachedFoundProperties[name] = this.properties[i];
								propertyDescriptor = this.properties[i];
								break;
							}
						}
						else if (this.properties[i].Name.Equals(name))
						{
							this.cachedFoundProperties[name] = this.properties[i];
							propertyDescriptor = this.properties[i];
							break;
						}
					}
					result = propertyDescriptor;
				}
			}
			return result;
		}

		// Token: 0x06003550 RID: 13648 RVA: 0x000E7A64 File Offset: 0x000E5C64
		public int IndexOf(PropertyDescriptor value)
		{
			return Array.IndexOf<PropertyDescriptor>(this.properties, value, 0, this.propCount);
		}

		// Token: 0x06003551 RID: 13649 RVA: 0x000E7A7C File Offset: 0x000E5C7C
		public void Insert(int index, PropertyDescriptor value)
		{
			if (this.readOnly)
			{
				throw new NotSupportedException();
			}
			this.EnsureSize(this.propCount + 1);
			if (index < this.propCount)
			{
				Array.Copy(this.properties, index, this.properties, index + 1, this.propCount - index);
			}
			this.properties[index] = value;
			this.propCount++;
		}

		// Token: 0x06003552 RID: 13650 RVA: 0x000E7AE4 File Offset: 0x000E5CE4
		public void Remove(PropertyDescriptor value)
		{
			if (this.readOnly)
			{
				throw new NotSupportedException();
			}
			int num = this.IndexOf(value);
			if (num != -1)
			{
				this.RemoveAt(num);
			}
		}

		// Token: 0x06003553 RID: 13651 RVA: 0x000E7B14 File Offset: 0x000E5D14
		public void RemoveAt(int index)
		{
			if (this.readOnly)
			{
				throw new NotSupportedException();
			}
			if (index < this.propCount - 1)
			{
				Array.Copy(this.properties, index + 1, this.properties, index, this.propCount - index - 1);
			}
			this.properties[this.propCount - 1] = null;
			this.propCount--;
		}

		// Token: 0x06003554 RID: 13652 RVA: 0x000E7B77 File Offset: 0x000E5D77
		public virtual PropertyDescriptorCollection Sort()
		{
			return new PropertyDescriptorCollection(this.properties, this.propCount, this.namedSort, this.comparer);
		}

		// Token: 0x06003555 RID: 13653 RVA: 0x000E7B96 File Offset: 0x000E5D96
		public virtual PropertyDescriptorCollection Sort(string[] names)
		{
			return new PropertyDescriptorCollection(this.properties, this.propCount, names, this.comparer);
		}

		// Token: 0x06003556 RID: 13654 RVA: 0x000E7BB0 File Offset: 0x000E5DB0
		public virtual PropertyDescriptorCollection Sort(string[] names, IComparer comparer)
		{
			return new PropertyDescriptorCollection(this.properties, this.propCount, names, comparer);
		}

		// Token: 0x06003557 RID: 13655 RVA: 0x000E7BC5 File Offset: 0x000E5DC5
		public virtual PropertyDescriptorCollection Sort(IComparer comparer)
		{
			return new PropertyDescriptorCollection(this.properties, this.propCount, this.namedSort, comparer);
		}

		// Token: 0x06003558 RID: 13656 RVA: 0x000E7BE0 File Offset: 0x000E5DE0
		protected void InternalSort(string[] names)
		{
			if (this.properties == null || this.properties.Length == 0)
			{
				return;
			}
			this.InternalSort(this.comparer);
			if (names != null && names.Length != 0)
			{
				ArrayList arrayList = new ArrayList(this.properties);
				int num = 0;
				int num2 = this.properties.Length;
				for (int i = 0; i < names.Length; i++)
				{
					for (int j = 0; j < num2; j++)
					{
						PropertyDescriptor propertyDescriptor = (PropertyDescriptor)arrayList[j];
						if (propertyDescriptor != null && propertyDescriptor.Name.Equals(names[i]))
						{
							this.properties[num++] = propertyDescriptor;
							arrayList[j] = null;
							break;
						}
					}
				}
				for (int k = 0; k < num2; k++)
				{
					if (arrayList[k] != null)
					{
						this.properties[num++] = (PropertyDescriptor)arrayList[k];
					}
				}
			}
		}

		// Token: 0x06003559 RID: 13657 RVA: 0x000E7CBD File Offset: 0x000E5EBD
		protected void InternalSort(IComparer sorter)
		{
			if (sorter == null)
			{
				TypeDescriptor.SortDescriptorArray(this);
				return;
			}
			Array.Sort(this.properties, sorter);
		}

		// Token: 0x0600355A RID: 13658 RVA: 0x000E7CD8 File Offset: 0x000E5ED8
		public virtual IEnumerator GetEnumerator()
		{
			this.EnsurePropsOwned();
			if (this.properties.Length != this.propCount)
			{
				PropertyDescriptor[] array = new PropertyDescriptor[this.propCount];
				Array.Copy(this.properties, 0, array, 0, this.propCount);
				return array.GetEnumerator();
			}
			return this.properties.GetEnumerator();
		}

		// Token: 0x17000D01 RID: 3329
		// (get) Token: 0x0600355B RID: 13659 RVA: 0x000E7D2D File Offset: 0x000E5F2D
		int ICollection.Count
		{
			get
			{
				return this.Count;
			}
		}

		// Token: 0x17000D02 RID: 3330
		// (get) Token: 0x0600355C RID: 13660 RVA: 0x000E7D35 File Offset: 0x000E5F35
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000D03 RID: 3331
		// (get) Token: 0x0600355D RID: 13661 RVA: 0x000E7D38 File Offset: 0x000E5F38
		object ICollection.SyncRoot
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600355E RID: 13662 RVA: 0x000E7D3C File Offset: 0x000E5F3C
		void IDictionary.Add(object key, object value)
		{
			PropertyDescriptor propertyDescriptor = value as PropertyDescriptor;
			if (propertyDescriptor == null)
			{
				throw new ArgumentException("value");
			}
			this.Add(propertyDescriptor);
		}

		// Token: 0x0600355F RID: 13663 RVA: 0x000E7D66 File Offset: 0x000E5F66
		void IDictionary.Clear()
		{
			this.Clear();
		}

		// Token: 0x06003560 RID: 13664 RVA: 0x000E7D6E File Offset: 0x000E5F6E
		bool IDictionary.Contains(object key)
		{
			return key is string && this[(string)key] != null;
		}

		// Token: 0x06003561 RID: 13665 RVA: 0x000E7D89 File Offset: 0x000E5F89
		IDictionaryEnumerator IDictionary.GetEnumerator()
		{
			return new PropertyDescriptorCollection.PropertyDescriptorEnumerator(this);
		}

		// Token: 0x17000D04 RID: 3332
		// (get) Token: 0x06003562 RID: 13666 RVA: 0x000E7D91 File Offset: 0x000E5F91
		bool IDictionary.IsFixedSize
		{
			get
			{
				return this.readOnly;
			}
		}

		// Token: 0x17000D05 RID: 3333
		// (get) Token: 0x06003563 RID: 13667 RVA: 0x000E7D99 File Offset: 0x000E5F99
		bool IDictionary.IsReadOnly
		{
			get
			{
				return this.readOnly;
			}
		}

		// Token: 0x17000D06 RID: 3334
		object IDictionary.this[object key]
		{
			get
			{
				if (key is string)
				{
					return this[(string)key];
				}
				return null;
			}
			set
			{
				if (this.readOnly)
				{
					throw new NotSupportedException();
				}
				if (value != null && !(value is PropertyDescriptor))
				{
					throw new ArgumentException("value");
				}
				int num = -1;
				if (key is int)
				{
					num = (int)key;
					if (num < 0 || num >= this.propCount)
					{
						throw new IndexOutOfRangeException();
					}
				}
				else
				{
					if (!(key is string))
					{
						throw new ArgumentException("key");
					}
					for (int i = 0; i < this.propCount; i++)
					{
						if (this.properties[i].Name.Equals((string)key))
						{
							num = i;
							break;
						}
					}
				}
				if (num == -1)
				{
					this.Add((PropertyDescriptor)value);
					return;
				}
				this.EnsurePropsOwned();
				this.properties[num] = (PropertyDescriptor)value;
				if (this.cachedFoundProperties != null && key is string)
				{
					this.cachedFoundProperties[key] = value;
				}
			}
		}

		// Token: 0x17000D07 RID: 3335
		// (get) Token: 0x06003566 RID: 13670 RVA: 0x000E7E98 File Offset: 0x000E6098
		ICollection IDictionary.Keys
		{
			get
			{
				string[] array = new string[this.propCount];
				for (int i = 0; i < this.propCount; i++)
				{
					array[i] = this.properties[i].Name;
				}
				return array;
			}
		}

		// Token: 0x17000D08 RID: 3336
		// (get) Token: 0x06003567 RID: 13671 RVA: 0x000E7ED4 File Offset: 0x000E60D4
		ICollection IDictionary.Values
		{
			get
			{
				if (this.properties.Length != this.propCount)
				{
					PropertyDescriptor[] array = new PropertyDescriptor[this.propCount];
					Array.Copy(this.properties, 0, array, 0, this.propCount);
					return array;
				}
				return (ICollection)this.properties.Clone();
			}
		}

		// Token: 0x06003568 RID: 13672 RVA: 0x000E7F24 File Offset: 0x000E6124
		void IDictionary.Remove(object key)
		{
			if (key is string)
			{
				PropertyDescriptor propertyDescriptor = this[(string)key];
				if (propertyDescriptor != null)
				{
					((IList)this).Remove(propertyDescriptor);
				}
			}
		}

		// Token: 0x06003569 RID: 13673 RVA: 0x000E7F50 File Offset: 0x000E6150
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x0600356A RID: 13674 RVA: 0x000E7F58 File Offset: 0x000E6158
		int IList.Add(object value)
		{
			return this.Add((PropertyDescriptor)value);
		}

		// Token: 0x0600356B RID: 13675 RVA: 0x000E7F66 File Offset: 0x000E6166
		void IList.Clear()
		{
			this.Clear();
		}

		// Token: 0x0600356C RID: 13676 RVA: 0x000E7F6E File Offset: 0x000E616E
		bool IList.Contains(object value)
		{
			return this.Contains((PropertyDescriptor)value);
		}

		// Token: 0x0600356D RID: 13677 RVA: 0x000E7F7C File Offset: 0x000E617C
		int IList.IndexOf(object value)
		{
			return this.IndexOf((PropertyDescriptor)value);
		}

		// Token: 0x0600356E RID: 13678 RVA: 0x000E7F8A File Offset: 0x000E618A
		void IList.Insert(int index, object value)
		{
			this.Insert(index, (PropertyDescriptor)value);
		}

		// Token: 0x17000D09 RID: 3337
		// (get) Token: 0x0600356F RID: 13679 RVA: 0x000E7F99 File Offset: 0x000E6199
		bool IList.IsReadOnly
		{
			get
			{
				return this.readOnly;
			}
		}

		// Token: 0x17000D0A RID: 3338
		// (get) Token: 0x06003570 RID: 13680 RVA: 0x000E7FA1 File Offset: 0x000E61A1
		bool IList.IsFixedSize
		{
			get
			{
				return this.readOnly;
			}
		}

		// Token: 0x06003571 RID: 13681 RVA: 0x000E7FA9 File Offset: 0x000E61A9
		void IList.Remove(object value)
		{
			this.Remove((PropertyDescriptor)value);
		}

		// Token: 0x06003572 RID: 13682 RVA: 0x000E7FB7 File Offset: 0x000E61B7
		void IList.RemoveAt(int index)
		{
			this.RemoveAt(index);
		}

		// Token: 0x17000D0B RID: 3339
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				if (this.readOnly)
				{
					throw new NotSupportedException();
				}
				if (index >= this.propCount)
				{
					throw new IndexOutOfRangeException();
				}
				if (value != null && !(value is PropertyDescriptor))
				{
					throw new ArgumentException("value");
				}
				this.EnsurePropsOwned();
				this.properties[index] = (PropertyDescriptor)value;
			}
		}

		// Token: 0x04002A25 RID: 10789
		public static readonly PropertyDescriptorCollection Empty = new PropertyDescriptorCollection(null, true);

		// Token: 0x04002A26 RID: 10790
		private IDictionary cachedFoundProperties;

		// Token: 0x04002A27 RID: 10791
		private bool cachedIgnoreCase;

		// Token: 0x04002A28 RID: 10792
		private PropertyDescriptor[] properties;

		// Token: 0x04002A29 RID: 10793
		private int propCount;

		// Token: 0x04002A2A RID: 10794
		private string[] namedSort;

		// Token: 0x04002A2B RID: 10795
		private IComparer comparer;

		// Token: 0x04002A2C RID: 10796
		private bool propsOwned = true;

		// Token: 0x04002A2D RID: 10797
		private bool needSort;

		// Token: 0x04002A2E RID: 10798
		private bool readOnly;

		// Token: 0x02000897 RID: 2199
		private class PropertyDescriptorEnumerator : IDictionaryEnumerator, IEnumerator
		{
			// Token: 0x06004582 RID: 17794 RVA: 0x00122435 File Offset: 0x00120635
			public PropertyDescriptorEnumerator(PropertyDescriptorCollection owner)
			{
				this.owner = owner;
			}

			// Token: 0x17000FB9 RID: 4025
			// (get) Token: 0x06004583 RID: 17795 RVA: 0x0012244B File Offset: 0x0012064B
			public object Current
			{
				get
				{
					return this.Entry;
				}
			}

			// Token: 0x17000FBA RID: 4026
			// (get) Token: 0x06004584 RID: 17796 RVA: 0x00122458 File Offset: 0x00120658
			public DictionaryEntry Entry
			{
				get
				{
					PropertyDescriptor propertyDescriptor = this.owner[this.index];
					return new DictionaryEntry(propertyDescriptor.Name, propertyDescriptor);
				}
			}

			// Token: 0x17000FBB RID: 4027
			// (get) Token: 0x06004585 RID: 17797 RVA: 0x00122483 File Offset: 0x00120683
			public object Key
			{
				get
				{
					return this.owner[this.index].Name;
				}
			}

			// Token: 0x17000FBC RID: 4028
			// (get) Token: 0x06004586 RID: 17798 RVA: 0x0012249B File Offset: 0x0012069B
			public object Value
			{
				get
				{
					return this.owner[this.index].Name;
				}
			}

			// Token: 0x06004587 RID: 17799 RVA: 0x001224B3 File Offset: 0x001206B3
			public bool MoveNext()
			{
				if (this.index < this.owner.Count - 1)
				{
					this.index++;
					return true;
				}
				return false;
			}

			// Token: 0x06004588 RID: 17800 RVA: 0x001224DB File Offset: 0x001206DB
			public void Reset()
			{
				this.index = -1;
			}

			// Token: 0x040037C5 RID: 14277
			private PropertyDescriptorCollection owner;

			// Token: 0x040037C6 RID: 14278
			private int index = -1;
		}
	}
}
