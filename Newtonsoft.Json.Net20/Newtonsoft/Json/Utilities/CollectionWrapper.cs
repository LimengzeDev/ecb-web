using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000077 RID: 119
	internal class CollectionWrapper<T> : ICollection<T>, IEnumerable<T>, IWrappedCollection, IList, ICollection, IEnumerable
	{
		// Token: 0x060005AE RID: 1454 RVA: 0x0001746C File Offset: 0x0001566C
		public CollectionWrapper(IList list)
		{
			ValidationUtils.ArgumentNotNull(list, "list");
			if (list is ICollection<T>)
			{
				this._genericCollection = (ICollection<T>)list;
				return;
			}
			this._list = list;
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x000174A0 File Offset: 0x000156A0
		public CollectionWrapper(ICollection<T> list)
		{
			ValidationUtils.ArgumentNotNull(list, "list");
			this._genericCollection = list;
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x000174BC File Offset: 0x000156BC
		public void Add(T item)
		{
			if (this._genericCollection != null)
			{
				this._genericCollection.Add(item);
				return;
			}
			this._list.Add(item);
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x000174E8 File Offset: 0x000156E8
		public void Clear()
		{
			if (this._genericCollection != null)
			{
				this._genericCollection.Clear();
				return;
			}
			this._list.Clear();
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x0001750C File Offset: 0x0001570C
		public bool Contains(T item)
		{
			if (this._genericCollection != null)
			{
				return this._genericCollection.Contains(item);
			}
			return this._list.Contains(item);
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x00017538 File Offset: 0x00015738
		public void CopyTo(T[] array, int arrayIndex)
		{
			if (this._genericCollection != null)
			{
				this._genericCollection.CopyTo(array, arrayIndex);
				return;
			}
			this._list.CopyTo(array, arrayIndex);
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060005B4 RID: 1460 RVA: 0x00017560 File Offset: 0x00015760
		public int Count
		{
			get
			{
				if (this._genericCollection != null)
				{
					return this._genericCollection.Count;
				}
				return this._list.Count;
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060005B5 RID: 1461 RVA: 0x00017584 File Offset: 0x00015784
		public bool IsReadOnly
		{
			get
			{
				if (this._genericCollection != null)
				{
					return this._genericCollection.IsReadOnly;
				}
				return this._list.IsReadOnly;
			}
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x000175A8 File Offset: 0x000157A8
		public bool Remove(T item)
		{
			if (this._genericCollection != null)
			{
				return this._genericCollection.Remove(item);
			}
			bool flag = this._list.Contains(item);
			if (flag)
			{
				this._list.Remove(item);
			}
			return flag;
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x000175FC File Offset: 0x000157FC
		public IEnumerator<T> GetEnumerator()
		{
			if (this._genericCollection != null)
			{
				return this._genericCollection.GetEnumerator();
			}
			return this._list.Cast<T>().GetEnumerator();
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x00017628 File Offset: 0x00015828
		IEnumerator IEnumerable.GetEnumerator()
		{
			if (this._genericCollection != null)
			{
				return this._genericCollection.GetEnumerator();
			}
			return this._list.GetEnumerator();
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x0001764C File Offset: 0x0001584C
		int IList.Add(object value)
		{
			CollectionWrapper<T>.VerifyValueType(value);
			this.Add((T)((object)value));
			return this.Count - 1;
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x00017668 File Offset: 0x00015868
		bool IList.Contains(object value)
		{
			return CollectionWrapper<T>.IsCompatibleObject(value) && this.Contains((T)((object)value));
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x00017684 File Offset: 0x00015884
		int IList.IndexOf(object value)
		{
			if (this._genericCollection != null)
			{
				throw new Exception("Wrapped ICollection<T> does not support IndexOf.");
			}
			if (CollectionWrapper<T>.IsCompatibleObject(value))
			{
				return this._list.IndexOf((T)((object)value));
			}
			return -1;
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x000176C0 File Offset: 0x000158C0
		void IList.RemoveAt(int index)
		{
			if (this._genericCollection != null)
			{
				throw new Exception("Wrapped ICollection<T> does not support RemoveAt.");
			}
			this._list.RemoveAt(index);
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x000176E4 File Offset: 0x000158E4
		void IList.Insert(int index, object value)
		{
			if (this._genericCollection != null)
			{
				throw new Exception("Wrapped ICollection<T> does not support Insert.");
			}
			CollectionWrapper<T>.VerifyValueType(value);
			this._list.Insert(index, (T)((object)value));
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060005BE RID: 1470 RVA: 0x0001771C File Offset: 0x0001591C
		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x00017720 File Offset: 0x00015920
		void IList.Remove(object value)
		{
			if (CollectionWrapper<T>.IsCompatibleObject(value))
			{
				this.Remove((T)((object)value));
			}
		}

		// Token: 0x17000109 RID: 265
		object IList.this[int index]
		{
			get
			{
				if (this._genericCollection != null)
				{
					throw new Exception("Wrapped ICollection<T> does not support indexer.");
				}
				return this._list[index];
			}
			set
			{
				if (this._genericCollection != null)
				{
					throw new Exception("Wrapped ICollection<T> does not support indexer.");
				}
				CollectionWrapper<T>.VerifyValueType(value);
				this._list[index] = (T)((object)value);
			}
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x00017798 File Offset: 0x00015998
		void ICollection.CopyTo(Array array, int arrayIndex)
		{
			this.CopyTo((T[])array, arrayIndex);
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060005C3 RID: 1475 RVA: 0x000177A8 File Offset: 0x000159A8
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060005C4 RID: 1476 RVA: 0x000177AC File Offset: 0x000159AC
		object ICollection.SyncRoot
		{
			get
			{
				if (this._syncRoot == null)
				{
					Interlocked.CompareExchange(ref this._syncRoot, new object(), null);
				}
				return this._syncRoot;
			}
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x000177D4 File Offset: 0x000159D4
		private static void VerifyValueType(object value)
		{
			if (!CollectionWrapper<T>.IsCompatibleObject(value))
			{
				throw new ArgumentException("The value '{0}' is not of type '{1}' and cannot be used in this generic collection.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					value,
					typeof(T)
				}), "value");
			}
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x0001782C File Offset: 0x00015A2C
		private static bool IsCompatibleObject(object value)
		{
			return value is T || (value == null && (!typeof(T).IsValueType || ReflectionUtils.IsNullableType(typeof(T))));
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060005C7 RID: 1479 RVA: 0x0001786C File Offset: 0x00015A6C
		public object UnderlyingCollection
		{
			get
			{
				if (this._genericCollection != null)
				{
					return this._genericCollection;
				}
				return this._list;
			}
		}

		// Token: 0x040001CF RID: 463
		private readonly IList _list;

		// Token: 0x040001D0 RID: 464
		private readonly ICollection<T> _genericCollection;

		// Token: 0x040001D1 RID: 465
		private object _syncRoot;
	}
}
