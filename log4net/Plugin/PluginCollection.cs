using System;
using System.Collections;
using log4net.Util;

namespace log4net.Plugin
{
	// Token: 0x020000BE RID: 190
	public class PluginCollection : IList, ICollection, IEnumerable, ICloneable
	{
		// Token: 0x06000561 RID: 1377 RVA: 0x00015864 File Offset: 0x00014864
		public static PluginCollection ReadOnly(PluginCollection list)
		{
			if (list == null)
			{
				throw new ArgumentNullException("list");
			}
			return new PluginCollection.ReadOnlyPluginCollection(list);
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x00015892 File Offset: 0x00014892
		public PluginCollection()
		{
			this.m_array = new IPlugin[16];
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x000158B8 File Offset: 0x000148B8
		public PluginCollection(int capacity)
		{
			this.m_array = new IPlugin[capacity];
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x000158DD File Offset: 0x000148DD
		public PluginCollection(PluginCollection c)
		{
			this.m_array = new IPlugin[c.Count];
			this.AddRange(c);
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x0001590F File Offset: 0x0001490F
		public PluginCollection(IPlugin[] a)
		{
			this.m_array = new IPlugin[a.Length];
			this.AddRange(a);
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x0001593E File Offset: 0x0001493E
		public PluginCollection(ICollection col)
		{
			this.m_array = new IPlugin[col.Count];
			this.AddRange(col);
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x00015970 File Offset: 0x00014970
		protected internal PluginCollection(PluginCollection.Tag tag)
		{
			this.m_array = null;
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000568 RID: 1384 RVA: 0x00015990 File Offset: 0x00014990
		public virtual int Count
		{
			get
			{
				return this.m_count;
			}
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x000159A8 File Offset: 0x000149A8
		public virtual void CopyTo(IPlugin[] array)
		{
			this.CopyTo(array, 0);
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x000159B4 File Offset: 0x000149B4
		public virtual void CopyTo(IPlugin[] array, int start)
		{
			if (this.m_count > array.GetUpperBound(0) + 1 - start)
			{
				throw new ArgumentException("Destination array was not long enough.");
			}
			Array.Copy(this.m_array, 0, array, start, this.m_count);
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x0600056B RID: 1387 RVA: 0x00015A00 File Offset: 0x00014A00
		public virtual bool IsSynchronized
		{
			get
			{
				return this.m_array.IsSynchronized;
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x0600056C RID: 1388 RVA: 0x00015A20 File Offset: 0x00014A20
		public virtual object SyncRoot
		{
			get
			{
				return this.m_array.SyncRoot;
			}
		}

		// Token: 0x17000123 RID: 291
		public virtual IPlugin this[int index]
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

		// Token: 0x0600056F RID: 1391 RVA: 0x00015A84 File Offset: 0x00014A84
		public virtual int Add(IPlugin item)
		{
			if (this.m_count == this.m_array.Length)
			{
				this.EnsureCapacity(this.m_count + 1);
			}
			this.m_array[this.m_count] = item;
			this.m_version++;
			return this.m_count++;
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x00015AEB File Offset: 0x00014AEB
		public virtual void Clear()
		{
			this.m_version++;
			this.m_array = new IPlugin[16];
			this.m_count = 0;
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x00015B10 File Offset: 0x00014B10
		public virtual object Clone()
		{
			PluginCollection pluginCollection = new PluginCollection(this.m_count);
			Array.Copy(this.m_array, 0, pluginCollection.m_array, 0, this.m_count);
			pluginCollection.m_count = this.m_count;
			pluginCollection.m_version = this.m_version;
			return pluginCollection;
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x00015B64 File Offset: 0x00014B64
		public virtual bool Contains(IPlugin item)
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

		// Token: 0x06000573 RID: 1395 RVA: 0x00015BAC File Offset: 0x00014BAC
		public virtual int IndexOf(IPlugin item)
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

		// Token: 0x06000574 RID: 1396 RVA: 0x00015BF4 File Offset: 0x00014BF4
		public virtual void Insert(int index, IPlugin item)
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

		// Token: 0x06000575 RID: 1397 RVA: 0x00015C88 File Offset: 0x00014C88
		public virtual void Remove(IPlugin item)
		{
			int num = this.IndexOf(item);
			if (num < 0)
			{
				throw new ArgumentException("Cannot remove the specified item because it was not found in the specified Collection.");
			}
			this.m_version++;
			this.RemoveAt(num);
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x00015CCC File Offset: 0x00014CCC
		public virtual void RemoveAt(int index)
		{
			this.ValidateIndex(index);
			this.m_count--;
			if (index < this.m_count)
			{
				Array.Copy(this.m_array, index + 1, this.m_array, index, this.m_count - index);
			}
			IPlugin[] sourceArray = new IPlugin[1];
			Array.Copy(sourceArray, 0, this.m_array, this.m_count, 1);
			this.m_version++;
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000577 RID: 1399 RVA: 0x00015D4C File Offset: 0x00014D4C
		public virtual bool IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000578 RID: 1400 RVA: 0x00015D60 File Offset: 0x00014D60
		public virtual bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x00015D74 File Offset: 0x00014D74
		public virtual PluginCollection.IPluginCollectionEnumerator GetEnumerator()
		{
			return new PluginCollection.Enumerator(this);
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x0600057A RID: 1402 RVA: 0x00015D8C File Offset: 0x00014D8C
		// (set) Token: 0x0600057B RID: 1403 RVA: 0x00015DA8 File Offset: 0x00014DA8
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
						IPlugin[] array = new IPlugin[value];
						Array.Copy(this.m_array, 0, array, 0, this.m_count);
						this.m_array = array;
					}
					else
					{
						this.m_array = new IPlugin[16];
					}
				}
			}
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x00015E24 File Offset: 0x00014E24
		public virtual int AddRange(PluginCollection x)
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

		// Token: 0x0600057D RID: 1405 RVA: 0x00015EB0 File Offset: 0x00014EB0
		public virtual int AddRange(IPlugin[] x)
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

		// Token: 0x0600057E RID: 1406 RVA: 0x00015F28 File Offset: 0x00014F28
		public virtual int AddRange(ICollection col)
		{
			if (this.m_count + col.Count >= this.m_array.Length)
			{
				this.EnsureCapacity(this.m_count + col.Count);
			}
			foreach (object obj in col)
			{
				this.Add((IPlugin)obj);
			}
			return this.m_count;
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x00015FC8 File Offset: 0x00014FC8
		public virtual void TrimToSize()
		{
			this.Capacity = this.m_count;
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x00015FD8 File Offset: 0x00014FD8
		private void ValidateIndex(int i)
		{
			this.ValidateIndex(i, false);
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x00015FE4 File Offset: 0x00014FE4
		private void ValidateIndex(int i, bool allowEqualEnd)
		{
			int num = allowEqualEnd ? this.m_count : (this.m_count - 1);
			if (i < 0 || i > num)
			{
				throw SystemInfo.CreateArgumentOutOfRangeException("i", i, "Index was out of range. Must be non-negative and less than the size of the collection. [" + i + "] Specified argument was out of the range of valid values.");
			}
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x00016044 File Offset: 0x00015044
		private void EnsureCapacity(int min)
		{
			int num = (this.m_array.Length == 0) ? 16 : (this.m_array.Length * 2);
			if (num < min)
			{
				num = min;
			}
			this.Capacity = num;
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x00016083 File Offset: 0x00015083
		void ICollection.CopyTo(Array array, int start)
		{
			Array.Copy(this.m_array, 0, array, start, this.m_count);
		}

		// Token: 0x17000127 RID: 295
		object IList.this[int i]
		{
			get
			{
				return this[i];
			}
			set
			{
				this[i] = (IPlugin)value;
			}
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x000160C8 File Offset: 0x000150C8
		int IList.Add(object x)
		{
			return this.Add((IPlugin)x);
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x000160E8 File Offset: 0x000150E8
		bool IList.Contains(object x)
		{
			return this.Contains((IPlugin)x);
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x00016108 File Offset: 0x00015108
		int IList.IndexOf(object x)
		{
			return this.IndexOf((IPlugin)x);
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x00016126 File Offset: 0x00015126
		void IList.Insert(int pos, object x)
		{
			this.Insert(pos, (IPlugin)x);
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x00016137 File Offset: 0x00015137
		void IList.Remove(object x)
		{
			this.Remove((IPlugin)x);
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x00016147 File Offset: 0x00015147
		void IList.RemoveAt(int pos)
		{
			this.RemoveAt(pos);
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x00016154 File Offset: 0x00015154
		IEnumerator IEnumerable.GetEnumerator()
		{
			return (IEnumerator)this.GetEnumerator();
		}

		// Token: 0x0400023A RID: 570
		private const int DEFAULT_CAPACITY = 16;

		// Token: 0x0400023B RID: 571
		private IPlugin[] m_array;

		// Token: 0x0400023C RID: 572
		private int m_count = 0;

		// Token: 0x0400023D RID: 573
		private int m_version = 0;

		// Token: 0x020000BF RID: 191
		public interface IPluginCollectionEnumerator
		{
			// Token: 0x17000128 RID: 296
			// (get) Token: 0x0600058D RID: 1421
			IPlugin Current { get; }

			// Token: 0x0600058E RID: 1422
			bool MoveNext();

			// Token: 0x0600058F RID: 1423
			void Reset();
		}

		// Token: 0x020000C0 RID: 192
		protected internal enum Tag
		{
			// Token: 0x0400023F RID: 575
			Default
		}

		// Token: 0x020000C1 RID: 193
		private sealed class Enumerator : IEnumerator, PluginCollection.IPluginCollectionEnumerator
		{
			// Token: 0x06000590 RID: 1424 RVA: 0x00016171 File Offset: 0x00015171
			internal Enumerator(PluginCollection tc)
			{
				this.m_collection = tc;
				this.m_index = -1;
				this.m_version = tc.m_version;
			}

			// Token: 0x17000129 RID: 297
			// (get) Token: 0x06000591 RID: 1425 RVA: 0x00016198 File Offset: 0x00015198
			public IPlugin Current
			{
				get
				{
					return this.m_collection[this.m_index];
				}
			}

			// Token: 0x06000592 RID: 1426 RVA: 0x000161BC File Offset: 0x000151BC
			public bool MoveNext()
			{
				if (this.m_version != this.m_collection.m_version)
				{
					throw new InvalidOperationException("Collection was modified; enumeration operation may not execute.");
				}
				this.m_index++;
				return this.m_index < this.m_collection.Count;
			}

			// Token: 0x06000593 RID: 1427 RVA: 0x00016212 File Offset: 0x00015212
			public void Reset()
			{
				this.m_index = -1;
			}

			// Token: 0x1700012A RID: 298
			// (get) Token: 0x06000594 RID: 1428 RVA: 0x0001621C File Offset: 0x0001521C
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x04000240 RID: 576
			private readonly PluginCollection m_collection;

			// Token: 0x04000241 RID: 577
			private int m_index;

			// Token: 0x04000242 RID: 578
			private int m_version;
		}

		// Token: 0x020000C2 RID: 194
		private sealed class ReadOnlyPluginCollection : PluginCollection
		{
			// Token: 0x06000595 RID: 1429 RVA: 0x00016234 File Offset: 0x00015234
			internal ReadOnlyPluginCollection(PluginCollection list) : base(PluginCollection.Tag.Default)
			{
				this.m_collection = list;
			}

			// Token: 0x06000596 RID: 1430 RVA: 0x00016247 File Offset: 0x00015247
			public override void CopyTo(IPlugin[] array)
			{
				this.m_collection.CopyTo(array);
			}

			// Token: 0x06000597 RID: 1431 RVA: 0x00016257 File Offset: 0x00015257
			public override void CopyTo(IPlugin[] array, int start)
			{
				this.m_collection.CopyTo(array, start);
			}

			// Token: 0x1700012B RID: 299
			// (get) Token: 0x06000598 RID: 1432 RVA: 0x00016268 File Offset: 0x00015268
			public override int Count
			{
				get
				{
					return this.m_collection.Count;
				}
			}

			// Token: 0x1700012C RID: 300
			// (get) Token: 0x06000599 RID: 1433 RVA: 0x00016288 File Offset: 0x00015288
			public override bool IsSynchronized
			{
				get
				{
					return this.m_collection.IsSynchronized;
				}
			}

			// Token: 0x1700012D RID: 301
			// (get) Token: 0x0600059A RID: 1434 RVA: 0x000162A8 File Offset: 0x000152A8
			public override object SyncRoot
			{
				get
				{
					return this.m_collection.SyncRoot;
				}
			}

			// Token: 0x1700012E RID: 302
			public override IPlugin this[int i]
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

			// Token: 0x0600059D RID: 1437 RVA: 0x000162F3 File Offset: 0x000152F3
			public override int Add(IPlugin x)
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x0600059E RID: 1438 RVA: 0x00016300 File Offset: 0x00015300
			public override void Clear()
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x0600059F RID: 1439 RVA: 0x00016310 File Offset: 0x00015310
			public override bool Contains(IPlugin x)
			{
				return this.m_collection.Contains(x);
			}

			// Token: 0x060005A0 RID: 1440 RVA: 0x00016330 File Offset: 0x00015330
			public override int IndexOf(IPlugin x)
			{
				return this.m_collection.IndexOf(x);
			}

			// Token: 0x060005A1 RID: 1441 RVA: 0x0001634E File Offset: 0x0001534E
			public override void Insert(int pos, IPlugin x)
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x060005A2 RID: 1442 RVA: 0x0001635B File Offset: 0x0001535B
			public override void Remove(IPlugin x)
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x060005A3 RID: 1443 RVA: 0x00016368 File Offset: 0x00015368
			public override void RemoveAt(int pos)
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x1700012F RID: 303
			// (get) Token: 0x060005A4 RID: 1444 RVA: 0x00016378 File Offset: 0x00015378
			public override bool IsFixedSize
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17000130 RID: 304
			// (get) Token: 0x060005A5 RID: 1445 RVA: 0x0001638C File Offset: 0x0001538C
			public override bool IsReadOnly
			{
				get
				{
					return true;
				}
			}

			// Token: 0x060005A6 RID: 1446 RVA: 0x000163A0 File Offset: 0x000153A0
			public override PluginCollection.IPluginCollectionEnumerator GetEnumerator()
			{
				return this.m_collection.GetEnumerator();
			}

			// Token: 0x17000131 RID: 305
			// (get) Token: 0x060005A7 RID: 1447 RVA: 0x000163C0 File Offset: 0x000153C0
			// (set) Token: 0x060005A8 RID: 1448 RVA: 0x000163DD File Offset: 0x000153DD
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

			// Token: 0x060005A9 RID: 1449 RVA: 0x000163EA File Offset: 0x000153EA
			public override int AddRange(PluginCollection x)
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x060005AA RID: 1450 RVA: 0x000163F7 File Offset: 0x000153F7
			public override int AddRange(IPlugin[] x)
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x04000243 RID: 579
			private readonly PluginCollection m_collection;
		}
	}
}
