using System;
using System.Collections;
using log4net.Util;

namespace log4net.Core
{
	// Token: 0x02000063 RID: 99
	public class LevelCollection : IList, ICollection, IEnumerable, ICloneable
	{
		// Token: 0x06000316 RID: 790 RVA: 0x0000E110 File Offset: 0x0000D110
		public static LevelCollection ReadOnly(LevelCollection list)
		{
			if (list == null)
			{
				throw new ArgumentNullException("list");
			}
			return new LevelCollection.ReadOnlyLevelCollection(list);
		}

		// Token: 0x06000317 RID: 791 RVA: 0x0000E13E File Offset: 0x0000D13E
		public LevelCollection()
		{
			this.m_array = new Level[16];
		}

		// Token: 0x06000318 RID: 792 RVA: 0x0000E164 File Offset: 0x0000D164
		public LevelCollection(int capacity)
		{
			this.m_array = new Level[capacity];
		}

		// Token: 0x06000319 RID: 793 RVA: 0x0000E189 File Offset: 0x0000D189
		public LevelCollection(LevelCollection c)
		{
			this.m_array = new Level[c.Count];
			this.AddRange(c);
		}

		// Token: 0x0600031A RID: 794 RVA: 0x0000E1BB File Offset: 0x0000D1BB
		public LevelCollection(Level[] a)
		{
			this.m_array = new Level[a.Length];
			this.AddRange(a);
		}

		// Token: 0x0600031B RID: 795 RVA: 0x0000E1EA File Offset: 0x0000D1EA
		public LevelCollection(ICollection col)
		{
			this.m_array = new Level[col.Count];
			this.AddRange(col);
		}

		// Token: 0x0600031C RID: 796 RVA: 0x0000E21C File Offset: 0x0000D21C
		protected internal LevelCollection(LevelCollection.Tag tag)
		{
			this.m_array = null;
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x0600031D RID: 797 RVA: 0x0000E23C File Offset: 0x0000D23C
		public virtual int Count
		{
			get
			{
				return this.m_count;
			}
		}

		// Token: 0x0600031E RID: 798 RVA: 0x0000E254 File Offset: 0x0000D254
		public virtual void CopyTo(Level[] array)
		{
			this.CopyTo(array, 0);
		}

		// Token: 0x0600031F RID: 799 RVA: 0x0000E260 File Offset: 0x0000D260
		public virtual void CopyTo(Level[] array, int start)
		{
			if (this.m_count > array.GetUpperBound(0) + 1 - start)
			{
				throw new ArgumentException("Destination array was not long enough.");
			}
			Array.Copy(this.m_array, 0, array, start, this.m_count);
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000320 RID: 800 RVA: 0x0000E2AC File Offset: 0x0000D2AC
		public virtual bool IsSynchronized
		{
			get
			{
				return this.m_array.IsSynchronized;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000321 RID: 801 RVA: 0x0000E2CC File Offset: 0x0000D2CC
		public virtual object SyncRoot
		{
			get
			{
				return this.m_array.SyncRoot;
			}
		}

		// Token: 0x170000B8 RID: 184
		public virtual Level this[int index]
		{
			get
			{
				this.ValidateIndex(index);
				return this.m_array[index];
			}
			set
			{
				this.ValidateIndex(index);
				this.m_version++;
				this.m_array[index] = value;
			}
		}

		// Token: 0x06000324 RID: 804 RVA: 0x0000E330 File Offset: 0x0000D330
		public virtual int Add(Level item)
		{
			if (this.m_count == this.m_array.Length)
			{
				this.EnsureCapacity(this.m_count + 1);
			}
			this.m_array[this.m_count] = item;
			this.m_version++;
			return this.m_count++;
		}

		// Token: 0x06000325 RID: 805 RVA: 0x0000E397 File Offset: 0x0000D397
		public virtual void Clear()
		{
			this.m_version++;
			this.m_array = new Level[16];
			this.m_count = 0;
		}

		// Token: 0x06000326 RID: 806 RVA: 0x0000E3BC File Offset: 0x0000D3BC
		public virtual object Clone()
		{
			LevelCollection levelCollection = new LevelCollection(this.m_count);
			Array.Copy(this.m_array, 0, levelCollection.m_array, 0, this.m_count);
			levelCollection.m_count = this.m_count;
			levelCollection.m_version = this.m_version;
			return levelCollection;
		}

		// Token: 0x06000327 RID: 807 RVA: 0x0000E410 File Offset: 0x0000D410
		public virtual bool Contains(Level item)
		{
			for (int num = 0; num != this.m_count; num++)
			{
				if (this.m_array[num].Equals(item))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000328 RID: 808 RVA: 0x0000E458 File Offset: 0x0000D458
		public virtual int IndexOf(Level item)
		{
			for (int num = 0; num != this.m_count; num++)
			{
				if (this.m_array[num].Equals(item))
				{
					return num;
				}
			}
			return -1;
		}

		// Token: 0x06000329 RID: 809 RVA: 0x0000E4A0 File Offset: 0x0000D4A0
		public virtual void Insert(int index, Level item)
		{
			this.ValidateIndex(index, true);
			if (this.m_count == this.m_array.Length)
			{
				this.EnsureCapacity(this.m_count + 1);
			}
			if (index < this.m_count)
			{
				Array.Copy(this.m_array, index, this.m_array, index + 1, this.m_count - index);
			}
			this.m_array[index] = item;
			this.m_count++;
			this.m_version++;
		}

		// Token: 0x0600032A RID: 810 RVA: 0x0000E534 File Offset: 0x0000D534
		public virtual void Remove(Level item)
		{
			int num = this.IndexOf(item);
			if (num < 0)
			{
				throw new ArgumentException("Cannot remove the specified item because it was not found in the specified Collection.");
			}
			this.m_version++;
			this.RemoveAt(num);
		}

		// Token: 0x0600032B RID: 811 RVA: 0x0000E578 File Offset: 0x0000D578
		public virtual void RemoveAt(int index)
		{
			this.ValidateIndex(index);
			this.m_count--;
			if (index < this.m_count)
			{
				Array.Copy(this.m_array, index + 1, this.m_array, index, this.m_count - index);
			}
			Level[] sourceArray = new Level[1];
			Array.Copy(sourceArray, 0, this.m_array, this.m_count, 1);
			this.m_version++;
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x0600032C RID: 812 RVA: 0x0000E5F8 File Offset: 0x0000D5F8
		public virtual bool IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x0600032D RID: 813 RVA: 0x0000E60C File Offset: 0x0000D60C
		public virtual bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600032E RID: 814 RVA: 0x0000E620 File Offset: 0x0000D620
		public virtual LevelCollection.ILevelCollectionEnumerator GetEnumerator()
		{
			return new LevelCollection.Enumerator(this);
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x0600032F RID: 815 RVA: 0x0000E638 File Offset: 0x0000D638
		// (set) Token: 0x06000330 RID: 816 RVA: 0x0000E654 File Offset: 0x0000D654
		public virtual int Capacity
		{
			get
			{
				return this.m_array.Length;
			}
			set
			{
				if (value < this.m_count)
				{
					value = this.m_count;
				}
				if (value != this.m_array.Length)
				{
					if (value > 0)
					{
						Level[] array = new Level[value];
						Array.Copy(this.m_array, 0, array, 0, this.m_count);
						this.m_array = array;
					}
					else
					{
						this.m_array = new Level[16];
					}
				}
			}
		}

		// Token: 0x06000331 RID: 817 RVA: 0x0000E6D0 File Offset: 0x0000D6D0
		public virtual int AddRange(LevelCollection x)
		{
			if (this.m_count + x.Count >= this.m_array.Length)
			{
				this.EnsureCapacity(this.m_count + x.Count);
			}
			Array.Copy(x.m_array, 0, this.m_array, this.m_count, x.Count);
			this.m_count += x.Count;
			this.m_version++;
			return this.m_count;
		}

		// Token: 0x06000332 RID: 818 RVA: 0x0000E75C File Offset: 0x0000D75C
		public virtual int AddRange(Level[] x)
		{
			if (this.m_count + x.Length >= this.m_array.Length)
			{
				this.EnsureCapacity(this.m_count + x.Length);
			}
			Array.Copy(x, 0, this.m_array, this.m_count, x.Length);
			this.m_count += x.Length;
			this.m_version++;
			return this.m_count;
		}

		// Token: 0x06000333 RID: 819 RVA: 0x0000E7D4 File Offset: 0x0000D7D4
		public virtual int AddRange(ICollection col)
		{
			if (this.m_count + col.Count >= this.m_array.Length)
			{
				this.EnsureCapacity(this.m_count + col.Count);
			}
			foreach (object obj in col)
			{
				this.Add((Level)obj);
			}
			return this.m_count;
		}

		// Token: 0x06000334 RID: 820 RVA: 0x0000E874 File Offset: 0x0000D874
		public virtual void TrimToSize()
		{
			this.Capacity = this.m_count;
		}

		// Token: 0x06000335 RID: 821 RVA: 0x0000E884 File Offset: 0x0000D884
		private void ValidateIndex(int i)
		{
			this.ValidateIndex(i, false);
		}

		// Token: 0x06000336 RID: 822 RVA: 0x0000E890 File Offset: 0x0000D890
		private void ValidateIndex(int i, bool allowEqualEnd)
		{
			int num = allowEqualEnd ? this.m_count : (this.m_count - 1);
			if (i < 0 || i > num)
			{
				throw SystemInfo.CreateArgumentOutOfRangeException("i", i, "Index was out of range. Must be non-negative and less than the size of the collection. [" + i + "] Specified argument was out of the range of valid values.");
			}
		}

		// Token: 0x06000337 RID: 823 RVA: 0x0000E8F0 File Offset: 0x0000D8F0
		private void EnsureCapacity(int min)
		{
			int num = (this.m_array.Length == 0) ? 16 : (this.m_array.Length * 2);
			if (num < min)
			{
				num = min;
			}
			this.Capacity = num;
		}

		// Token: 0x06000338 RID: 824 RVA: 0x0000E92F File Offset: 0x0000D92F
		void ICollection.CopyTo(Array array, int start)
		{
			Array.Copy(this.m_array, 0, array, start, this.m_count);
		}

		// Token: 0x170000BC RID: 188
		object IList.this[int i]
		{
			get
			{
				return this[i];
			}
			set
			{
				this[i] = (Level)value;
			}
		}

		// Token: 0x0600033B RID: 827 RVA: 0x0000E974 File Offset: 0x0000D974
		int IList.Add(object x)
		{
			return this.Add((Level)x);
		}

		// Token: 0x0600033C RID: 828 RVA: 0x0000E994 File Offset: 0x0000D994
		bool IList.Contains(object x)
		{
			return this.Contains((Level)x);
		}

		// Token: 0x0600033D RID: 829 RVA: 0x0000E9B4 File Offset: 0x0000D9B4
		int IList.IndexOf(object x)
		{
			return this.IndexOf((Level)x);
		}

		// Token: 0x0600033E RID: 830 RVA: 0x0000E9D2 File Offset: 0x0000D9D2
		void IList.Insert(int pos, object x)
		{
			this.Insert(pos, (Level)x);
		}

		// Token: 0x0600033F RID: 831 RVA: 0x0000E9E3 File Offset: 0x0000D9E3
		void IList.Remove(object x)
		{
			this.Remove((Level)x);
		}

		// Token: 0x06000340 RID: 832 RVA: 0x0000E9F3 File Offset: 0x0000D9F3
		void IList.RemoveAt(int pos)
		{
			this.RemoveAt(pos);
		}

		// Token: 0x06000341 RID: 833 RVA: 0x0000EA00 File Offset: 0x0000DA00
		IEnumerator IEnumerable.GetEnumerator()
		{
			return (IEnumerator)this.GetEnumerator();
		}

		// Token: 0x04000182 RID: 386
		private const int DEFAULT_CAPACITY = 16;

		// Token: 0x04000183 RID: 387
		private Level[] m_array;

		// Token: 0x04000184 RID: 388
		private int m_count = 0;

		// Token: 0x04000185 RID: 389
		private int m_version = 0;

		// Token: 0x02000064 RID: 100
		public interface ILevelCollectionEnumerator
		{
			// Token: 0x170000BD RID: 189
			// (get) Token: 0x06000342 RID: 834
			Level Current { get; }

			// Token: 0x06000343 RID: 835
			bool MoveNext();

			// Token: 0x06000344 RID: 836
			void Reset();
		}

		// Token: 0x02000065 RID: 101
		protected internal enum Tag
		{
			// Token: 0x04000187 RID: 391
			Default
		}

		// Token: 0x02000066 RID: 102
		private sealed class Enumerator : IEnumerator, LevelCollection.ILevelCollectionEnumerator
		{
			// Token: 0x06000345 RID: 837 RVA: 0x0000EA1D File Offset: 0x0000DA1D
			internal Enumerator(LevelCollection tc)
			{
				this.m_collection = tc;
				this.m_index = -1;
				this.m_version = tc.m_version;
			}

			// Token: 0x170000BE RID: 190
			// (get) Token: 0x06000346 RID: 838 RVA: 0x0000EA44 File Offset: 0x0000DA44
			public Level Current
			{
				get
				{
					return this.m_collection[this.m_index];
				}
			}

			// Token: 0x06000347 RID: 839 RVA: 0x0000EA68 File Offset: 0x0000DA68
			public bool MoveNext()
			{
				if (this.m_version != this.m_collection.m_version)
				{
					throw new InvalidOperationException("Collection was modified; enumeration operation may not execute.");
				}
				this.m_index++;
				return this.m_index < this.m_collection.Count;
			}

			// Token: 0x06000348 RID: 840 RVA: 0x0000EABE File Offset: 0x0000DABE
			public void Reset()
			{
				this.m_index = -1;
			}

			// Token: 0x170000BF RID: 191
			// (get) Token: 0x06000349 RID: 841 RVA: 0x0000EAC8 File Offset: 0x0000DAC8
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x04000188 RID: 392
			private readonly LevelCollection m_collection;

			// Token: 0x04000189 RID: 393
			private int m_index;

			// Token: 0x0400018A RID: 394
			private int m_version;
		}

		// Token: 0x02000067 RID: 103
		private sealed class ReadOnlyLevelCollection : LevelCollection
		{
			// Token: 0x0600034A RID: 842 RVA: 0x0000EAE0 File Offset: 0x0000DAE0
			internal ReadOnlyLevelCollection(LevelCollection list) : base(LevelCollection.Tag.Default)
			{
				this.m_collection = list;
			}

			// Token: 0x0600034B RID: 843 RVA: 0x0000EAF3 File Offset: 0x0000DAF3
			public override void CopyTo(Level[] array)
			{
				this.m_collection.CopyTo(array);
			}

			// Token: 0x0600034C RID: 844 RVA: 0x0000EB03 File Offset: 0x0000DB03
			public override void CopyTo(Level[] array, int start)
			{
				this.m_collection.CopyTo(array, start);
			}

			// Token: 0x170000C0 RID: 192
			// (get) Token: 0x0600034D RID: 845 RVA: 0x0000EB14 File Offset: 0x0000DB14
			public override int Count
			{
				get
				{
					return this.m_collection.Count;
				}
			}

			// Token: 0x170000C1 RID: 193
			// (get) Token: 0x0600034E RID: 846 RVA: 0x0000EB34 File Offset: 0x0000DB34
			public override bool IsSynchronized
			{
				get
				{
					return this.m_collection.IsSynchronized;
				}
			}

			// Token: 0x170000C2 RID: 194
			// (get) Token: 0x0600034F RID: 847 RVA: 0x0000EB54 File Offset: 0x0000DB54
			public override object SyncRoot
			{
				get
				{
					return this.m_collection.SyncRoot;
				}
			}

			// Token: 0x170000C3 RID: 195
			public override Level this[int i]
			{
				get
				{
					return this.m_collection[i];
				}
				set
				{
					throw new NotSupportedException("This is a Read Only Collection and can not be modified");
				}
			}

			// Token: 0x06000352 RID: 850 RVA: 0x0000EB9F File Offset: 0x0000DB9F
			public override int Add(Level x)
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x06000353 RID: 851 RVA: 0x0000EBAC File Offset: 0x0000DBAC
			public override void Clear()
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x06000354 RID: 852 RVA: 0x0000EBBC File Offset: 0x0000DBBC
			public override bool Contains(Level x)
			{
				return this.m_collection.Contains(x);
			}

			// Token: 0x06000355 RID: 853 RVA: 0x0000EBDC File Offset: 0x0000DBDC
			public override int IndexOf(Level x)
			{
				return this.m_collection.IndexOf(x);
			}

			// Token: 0x06000356 RID: 854 RVA: 0x0000EBFA File Offset: 0x0000DBFA
			public override void Insert(int pos, Level x)
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x06000357 RID: 855 RVA: 0x0000EC07 File Offset: 0x0000DC07
			public override void Remove(Level x)
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x06000358 RID: 856 RVA: 0x0000EC14 File Offset: 0x0000DC14
			public override void RemoveAt(int pos)
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x170000C4 RID: 196
			// (get) Token: 0x06000359 RID: 857 RVA: 0x0000EC24 File Offset: 0x0000DC24
			public override bool IsFixedSize
			{
				get
				{
					return true;
				}
			}

			// Token: 0x170000C5 RID: 197
			// (get) Token: 0x0600035A RID: 858 RVA: 0x0000EC38 File Offset: 0x0000DC38
			public override bool IsReadOnly
			{
				get
				{
					return true;
				}
			}

			// Token: 0x0600035B RID: 859 RVA: 0x0000EC4C File Offset: 0x0000DC4C
			public override LevelCollection.ILevelCollectionEnumerator GetEnumerator()
			{
				return this.m_collection.GetEnumerator();
			}

			// Token: 0x170000C6 RID: 198
			// (get) Token: 0x0600035C RID: 860 RVA: 0x0000EC6C File Offset: 0x0000DC6C
			// (set) Token: 0x0600035D RID: 861 RVA: 0x0000EC89 File Offset: 0x0000DC89
			public override int Capacity
			{
				get
				{
					return this.m_collection.Capacity;
				}
				set
				{
					throw new NotSupportedException("This is a Read Only Collection and can not be modified");
				}
			}

			// Token: 0x0600035E RID: 862 RVA: 0x0000EC96 File Offset: 0x0000DC96
			public override int AddRange(LevelCollection x)
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x0600035F RID: 863 RVA: 0x0000ECA3 File Offset: 0x0000DCA3
			public override int AddRange(Level[] x)
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x0400018B RID: 395
			private readonly LevelCollection m_collection;
		}
	}
}
