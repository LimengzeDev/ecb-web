using System;
using System.Collections;
using log4net.Util;

namespace log4net.Appender
{
	// Token: 0x0200000E RID: 14
	public class AppenderCollection : IList, ICollection, IEnumerable, ICloneable
	{
		// Token: 0x0600007D RID: 125 RVA: 0x00003D88 File Offset: 0x00002D88
		public static AppenderCollection ReadOnly(AppenderCollection list)
		{
			if (list == null)
			{
				throw new ArgumentNullException("list");
			}
			return new AppenderCollection.ReadOnlyAppenderCollection(list);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00003DB6 File Offset: 0x00002DB6
		public AppenderCollection()
		{
			this.m_array = new IAppender[16];
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00003DDC File Offset: 0x00002DDC
		public AppenderCollection(int capacity)
		{
			this.m_array = new IAppender[capacity];
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00003E01 File Offset: 0x00002E01
		public AppenderCollection(AppenderCollection c)
		{
			this.m_array = new IAppender[c.Count];
			this.AddRange(c);
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00003E33 File Offset: 0x00002E33
		public AppenderCollection(IAppender[] a)
		{
			this.m_array = new IAppender[a.Length];
			this.AddRange(a);
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00003E62 File Offset: 0x00002E62
		public AppenderCollection(ICollection col)
		{
			this.m_array = new IAppender[col.Count];
			this.AddRange(col);
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00003E94 File Offset: 0x00002E94
		protected internal AppenderCollection(AppenderCollection.Tag tag)
		{
			this.m_array = null;
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000084 RID: 132 RVA: 0x00003EB4 File Offset: 0x00002EB4
		public virtual int Count
		{
			get
			{
				return this.m_count;
			}
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00003ECC File Offset: 0x00002ECC
		public virtual void CopyTo(IAppender[] array)
		{
			this.CopyTo(array, 0);
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00003ED8 File Offset: 0x00002ED8
		public virtual void CopyTo(IAppender[] array, int start)
		{
			if (this.m_count > array.GetUpperBound(0) + 1 - start)
			{
				throw new ArgumentException("Destination array was not long enough.");
			}
			Array.Copy(this.m_array, 0, array, start, this.m_count);
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000087 RID: 135 RVA: 0x00003F24 File Offset: 0x00002F24
		public virtual bool IsSynchronized
		{
			get
			{
				return this.m_array.IsSynchronized;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000088 RID: 136 RVA: 0x00003F44 File Offset: 0x00002F44
		public virtual object SyncRoot
		{
			get
			{
				return this.m_array.SyncRoot;
			}
		}

		// Token: 0x17000028 RID: 40
		public virtual IAppender this[int index]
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

		// Token: 0x0600008B RID: 139 RVA: 0x00003FA8 File Offset: 0x00002FA8
		public virtual int Add(IAppender item)
		{
			if (this.m_count == this.m_array.Length)
			{
				this.EnsureCapacity(this.m_count + 1);
			}
			this.m_array[this.m_count] = item;
			this.m_version++;
			return this.m_count++;
		}

		// Token: 0x0600008C RID: 140 RVA: 0x0000400F File Offset: 0x0000300F
		public virtual void Clear()
		{
			this.m_version++;
			this.m_array = new IAppender[16];
			this.m_count = 0;
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00004034 File Offset: 0x00003034
		public virtual object Clone()
		{
			AppenderCollection appenderCollection = new AppenderCollection(this.m_count);
			Array.Copy(this.m_array, 0, appenderCollection.m_array, 0, this.m_count);
			appenderCollection.m_count = this.m_count;
			appenderCollection.m_version = this.m_version;
			return appenderCollection;
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00004088 File Offset: 0x00003088
		public virtual bool Contains(IAppender item)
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

		// Token: 0x0600008F RID: 143 RVA: 0x000040D0 File Offset: 0x000030D0
		public virtual int IndexOf(IAppender item)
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

		// Token: 0x06000090 RID: 144 RVA: 0x00004118 File Offset: 0x00003118
		public virtual void Insert(int index, IAppender item)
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

		// Token: 0x06000091 RID: 145 RVA: 0x000041AC File Offset: 0x000031AC
		public virtual void Remove(IAppender item)
		{
			int num = this.IndexOf(item);
			if (num < 0)
			{
				throw new ArgumentException("Cannot remove the specified item because it was not found in the specified Collection.");
			}
			this.m_version++;
			this.RemoveAt(num);
		}

		// Token: 0x06000092 RID: 146 RVA: 0x000041F0 File Offset: 0x000031F0
		public virtual void RemoveAt(int index)
		{
			this.ValidateIndex(index);
			this.m_count--;
			if (index < this.m_count)
			{
				Array.Copy(this.m_array, index + 1, this.m_array, index, this.m_count - index);
			}
			IAppender[] sourceArray = new IAppender[1];
			Array.Copy(sourceArray, 0, this.m_array, this.m_count, 1);
			this.m_version++;
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000093 RID: 147 RVA: 0x00004270 File Offset: 0x00003270
		public virtual bool IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00004284 File Offset: 0x00003284
		public virtual bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00004298 File Offset: 0x00003298
		public virtual AppenderCollection.IAppenderCollectionEnumerator GetEnumerator()
		{
			return new AppenderCollection.Enumerator(this);
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000096 RID: 150 RVA: 0x000042B0 File Offset: 0x000032B0
		// (set) Token: 0x06000097 RID: 151 RVA: 0x000042CC File Offset: 0x000032CC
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
						IAppender[] array = new IAppender[value];
						Array.Copy(this.m_array, 0, array, 0, this.m_count);
						this.m_array = array;
					}
					else
					{
						this.m_array = new IAppender[16];
					}
				}
			}
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00004348 File Offset: 0x00003348
		public virtual int AddRange(AppenderCollection x)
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

		// Token: 0x06000099 RID: 153 RVA: 0x000043D4 File Offset: 0x000033D4
		public virtual int AddRange(IAppender[] x)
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

		// Token: 0x0600009A RID: 154 RVA: 0x0000444C File Offset: 0x0000344C
		public virtual int AddRange(ICollection col)
		{
			if (this.m_count + col.Count >= this.m_array.Length)
			{
				this.EnsureCapacity(this.m_count + col.Count);
			}
			foreach (object obj in col)
			{
				this.Add((IAppender)obj);
			}
			return this.m_count;
		}

		// Token: 0x0600009B RID: 155 RVA: 0x000044EC File Offset: 0x000034EC
		public virtual void TrimToSize()
		{
			this.Capacity = this.m_count;
		}

		// Token: 0x0600009C RID: 156 RVA: 0x000044FC File Offset: 0x000034FC
		public virtual IAppender[] ToArray()
		{
			IAppender[] array = new IAppender[this.m_count];
			if (this.m_count > 0)
			{
				Array.Copy(this.m_array, 0, array, 0, this.m_count);
			}
			return array;
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00004542 File Offset: 0x00003542
		private void ValidateIndex(int i)
		{
			this.ValidateIndex(i, false);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00004550 File Offset: 0x00003550
		private void ValidateIndex(int i, bool allowEqualEnd)
		{
			int num = allowEqualEnd ? this.m_count : (this.m_count - 1);
			if (i < 0 || i > num)
			{
				throw SystemInfo.CreateArgumentOutOfRangeException("i", i, "Index was out of range. Must be non-negative and less than the size of the collection. [" + i + "] Specified argument was out of the range of valid values.");
			}
		}

		// Token: 0x0600009F RID: 159 RVA: 0x000045B0 File Offset: 0x000035B0
		private void EnsureCapacity(int min)
		{
			int num = (this.m_array.Length == 0) ? 16 : (this.m_array.Length * 2);
			if (num < min)
			{
				num = min;
			}
			this.Capacity = num;
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x000045F0 File Offset: 0x000035F0
		void ICollection.CopyTo(Array array, int start)
		{
			if (this.m_count > 0)
			{
				Array.Copy(this.m_array, 0, array, start, this.m_count);
			}
		}

		// Token: 0x1700002C RID: 44
		object IList.this[int i]
		{
			get
			{
				return this[i];
			}
			set
			{
				this[i] = (IAppender)value;
			}
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00004654 File Offset: 0x00003654
		int IList.Add(object x)
		{
			return this.Add((IAppender)x);
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00004674 File Offset: 0x00003674
		bool IList.Contains(object x)
		{
			return this.Contains((IAppender)x);
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00004694 File Offset: 0x00003694
		int IList.IndexOf(object x)
		{
			return this.IndexOf((IAppender)x);
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x000046B2 File Offset: 0x000036B2
		void IList.Insert(int pos, object x)
		{
			this.Insert(pos, (IAppender)x);
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x000046C3 File Offset: 0x000036C3
		void IList.Remove(object x)
		{
			this.Remove((IAppender)x);
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x000046D3 File Offset: 0x000036D3
		void IList.RemoveAt(int pos)
		{
			this.RemoveAt(pos);
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x000046E0 File Offset: 0x000036E0
		IEnumerator IEnumerable.GetEnumerator()
		{
			return (IEnumerator)this.GetEnumerator();
		}

		// Token: 0x04000046 RID: 70
		private const int DEFAULT_CAPACITY = 16;

		// Token: 0x04000047 RID: 71
		private IAppender[] m_array;

		// Token: 0x04000048 RID: 72
		private int m_count = 0;

		// Token: 0x04000049 RID: 73
		private int m_version = 0;

		// Token: 0x0400004A RID: 74
		public static readonly AppenderCollection EmptyCollection = AppenderCollection.ReadOnly(new AppenderCollection(0));

		// Token: 0x0200000F RID: 15
		public interface IAppenderCollectionEnumerator
		{
			// Token: 0x1700002D RID: 45
			// (get) Token: 0x060000AB RID: 171
			IAppender Current { get; }

			// Token: 0x060000AC RID: 172
			bool MoveNext();

			// Token: 0x060000AD RID: 173
			void Reset();
		}

		// Token: 0x02000010 RID: 16
		protected internal enum Tag
		{
			// Token: 0x0400004C RID: 76
			Default
		}

		// Token: 0x02000011 RID: 17
		private sealed class Enumerator : IEnumerator, AppenderCollection.IAppenderCollectionEnumerator
		{
			// Token: 0x060000AE RID: 174 RVA: 0x0000470F File Offset: 0x0000370F
			internal Enumerator(AppenderCollection tc)
			{
				this.m_collection = tc;
				this.m_index = -1;
				this.m_version = tc.m_version;
			}

			// Token: 0x1700002E RID: 46
			// (get) Token: 0x060000AF RID: 175 RVA: 0x00004734 File Offset: 0x00003734
			public IAppender Current
			{
				get
				{
					return this.m_collection[this.m_index];
				}
			}

			// Token: 0x060000B0 RID: 176 RVA: 0x00004758 File Offset: 0x00003758
			public bool MoveNext()
			{
				if (this.m_version != this.m_collection.m_version)
				{
					throw new InvalidOperationException("Collection was modified; enumeration operation may not execute.");
				}
				this.m_index++;
				return this.m_index < this.m_collection.Count;
			}

			// Token: 0x060000B1 RID: 177 RVA: 0x000047AE File Offset: 0x000037AE
			public void Reset()
			{
				this.m_index = -1;
			}

			// Token: 0x1700002F RID: 47
			// (get) Token: 0x060000B2 RID: 178 RVA: 0x000047B8 File Offset: 0x000037B8
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x0400004D RID: 77
			private readonly AppenderCollection m_collection;

			// Token: 0x0400004E RID: 78
			private int m_index;

			// Token: 0x0400004F RID: 79
			private int m_version;
		}

		// Token: 0x02000012 RID: 18
		private sealed class ReadOnlyAppenderCollection : AppenderCollection, ICollection, IEnumerable
		{
			// Token: 0x060000B3 RID: 179 RVA: 0x000047D0 File Offset: 0x000037D0
			internal ReadOnlyAppenderCollection(AppenderCollection list) : base(AppenderCollection.Tag.Default)
			{
				this.m_collection = list;
			}

			// Token: 0x060000B4 RID: 180 RVA: 0x000047E3 File Offset: 0x000037E3
			public override void CopyTo(IAppender[] array)
			{
				this.m_collection.CopyTo(array);
			}

			// Token: 0x060000B5 RID: 181 RVA: 0x000047F3 File Offset: 0x000037F3
			public override void CopyTo(IAppender[] array, int start)
			{
				this.m_collection.CopyTo(array, start);
			}

			// Token: 0x060000B6 RID: 182 RVA: 0x00004804 File Offset: 0x00003804
			void ICollection.CopyTo(Array array, int start)
			{
				((ICollection)this.m_collection).CopyTo(array, start);
			}

			// Token: 0x17000030 RID: 48
			// (get) Token: 0x060000B7 RID: 183 RVA: 0x00004818 File Offset: 0x00003818
			public override int Count
			{
				get
				{
					return this.m_collection.Count;
				}
			}

			// Token: 0x17000031 RID: 49
			// (get) Token: 0x060000B8 RID: 184 RVA: 0x00004838 File Offset: 0x00003838
			public override bool IsSynchronized
			{
				get
				{
					return this.m_collection.IsSynchronized;
				}
			}

			// Token: 0x17000032 RID: 50
			// (get) Token: 0x060000B9 RID: 185 RVA: 0x00004858 File Offset: 0x00003858
			public override object SyncRoot
			{
				get
				{
					return this.m_collection.SyncRoot;
				}
			}

			// Token: 0x17000033 RID: 51
			public override IAppender this[int i]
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

			// Token: 0x060000BC RID: 188 RVA: 0x000048A3 File Offset: 0x000038A3
			public override int Add(IAppender x)
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x060000BD RID: 189 RVA: 0x000048B0 File Offset: 0x000038B0
			public override void Clear()
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x060000BE RID: 190 RVA: 0x000048C0 File Offset: 0x000038C0
			public override bool Contains(IAppender x)
			{
				return this.m_collection.Contains(x);
			}

			// Token: 0x060000BF RID: 191 RVA: 0x000048E0 File Offset: 0x000038E0
			public override int IndexOf(IAppender x)
			{
				return this.m_collection.IndexOf(x);
			}

			// Token: 0x060000C0 RID: 192 RVA: 0x000048FE File Offset: 0x000038FE
			public override void Insert(int pos, IAppender x)
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x060000C1 RID: 193 RVA: 0x0000490B File Offset: 0x0000390B
			public override void Remove(IAppender x)
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x060000C2 RID: 194 RVA: 0x00004918 File Offset: 0x00003918
			public override void RemoveAt(int pos)
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x17000034 RID: 52
			// (get) Token: 0x060000C3 RID: 195 RVA: 0x00004928 File Offset: 0x00003928
			public override bool IsFixedSize
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17000035 RID: 53
			// (get) Token: 0x060000C4 RID: 196 RVA: 0x0000493C File Offset: 0x0000393C
			public override bool IsReadOnly
			{
				get
				{
					return true;
				}
			}

			// Token: 0x060000C5 RID: 197 RVA: 0x00004950 File Offset: 0x00003950
			public override AppenderCollection.IAppenderCollectionEnumerator GetEnumerator()
			{
				return this.m_collection.GetEnumerator();
			}

			// Token: 0x17000036 RID: 54
			// (get) Token: 0x060000C6 RID: 198 RVA: 0x00004970 File Offset: 0x00003970
			// (set) Token: 0x060000C7 RID: 199 RVA: 0x0000498D File Offset: 0x0000398D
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

			// Token: 0x060000C8 RID: 200 RVA: 0x0000499A File Offset: 0x0000399A
			public override int AddRange(AppenderCollection x)
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x060000C9 RID: 201 RVA: 0x000049A7 File Offset: 0x000039A7
			public override int AddRange(IAppender[] x)
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x060000CA RID: 202 RVA: 0x000049B4 File Offset: 0x000039B4
			public override IAppender[] ToArray()
			{
				return this.m_collection.ToArray();
			}

			// Token: 0x060000CB RID: 203 RVA: 0x000049D1 File Offset: 0x000039D1
			public override void TrimToSize()
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x04000050 RID: 80
			private readonly AppenderCollection m_collection;
		}
	}
}
