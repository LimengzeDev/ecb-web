using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000085 RID: 133
	internal class ListWrapper<T> : IList<T>, ICollection<T>, IEnumerable<T>, IWrappedList, IList, ICollection, IEnumerable
	{
		// Token: 0x06000633 RID: 1587 RVA: 0x000197F0 File Offset: 0x000179F0
		public ListWrapper(IList list)
		{
			ValidationUtils.ArgumentNotNull(list, "list");
			if (list is IList<T>)
			{
				this._genericList = (IList<T>)list;
				return;
			}
			this._list = list;
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x00019824 File Offset: 0x00017A24
		public ListWrapper(IList<T> list)
		{
			ValidationUtils.ArgumentNotNull(list, "list");
			this._genericList = list;
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x00019840 File Offset: 0x00017A40
		public int IndexOf(T item)
		{
			if (this._genericList != null)
			{
				return this._genericList.IndexOf(item);
			}
			return this._list.IndexOf(item);
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x0001986C File Offset: 0x00017A6C
		public void Insert(int index, T item)
		{
			if (this._genericList != null)
			{
				this._genericList.Insert(index, item);
				return;
			}
			this._list.Insert(index, item);
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x0001989C File Offset: 0x00017A9C
		public void RemoveAt(int index)
		{
			if (this._genericList != null)
			{
				this._genericList.RemoveAt(index);
				return;
			}
			this._list.RemoveAt(index);
		}

		// Token: 0x1700011E RID: 286
		public T this[int index]
		{
			get
			{
				if (this._genericList != null)
				{
					return this._genericList[index];
				}
				return (T)((object)this._list[index]);
			}
			set
			{
				if (this._genericList != null)
				{
					this._genericList[index] = value;
					return;
				}
				this._list[index] = value;
			}
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x00019920 File Offset: 0x00017B20
		public void Add(T item)
		{
			if (this._genericList != null)
			{
				this._genericList.Add(item);
				return;
			}
			this._list.Add(item);
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x0001994C File Offset: 0x00017B4C
		public void Clear()
		{
			if (this._genericList != null)
			{
				this._genericList.Clear();
				return;
			}
			this._list.Clear();
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x00019970 File Offset: 0x00017B70
		public bool Contains(T item)
		{
			if (this._genericList != null)
			{
				return this._genericList.Contains(item);
			}
			return this._list.Contains(item);
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x0001999C File Offset: 0x00017B9C
		public void CopyTo(T[] array, int arrayIndex)
		{
			if (this._genericList != null)
			{
				this._genericList.CopyTo(array, arrayIndex);
				return;
			}
			this._list.CopyTo(array, arrayIndex);
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x0600063E RID: 1598 RVA: 0x000199C4 File Offset: 0x00017BC4
		public int Count
		{
			get
			{
				if (this._genericList != null)
				{
					return this._genericList.Count;
				}
				return this._list.Count;
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x0600063F RID: 1599 RVA: 0x000199E8 File Offset: 0x00017BE8
		public bool IsReadOnly
		{
			get
			{
				if (this._genericList != null)
				{
					return this._genericList.IsReadOnly;
				}
				return this._list.IsReadOnly;
			}
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x00019A0C File Offset: 0x00017C0C
		public bool Remove(T item)
		{
			if (this._genericList != null)
			{
				return this._genericList.Remove(item);
			}
			bool flag = this._list.Contains(item);
			if (flag)
			{
				this._list.Remove(item);
			}
			return flag;
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x00019A60 File Offset: 0x00017C60
		public IEnumerator<T> GetEnumerator()
		{
			if (this._genericList != null)
			{
				return this._genericList.GetEnumerator();
			}
			return this._list.Cast<T>().GetEnumerator();
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x00019A8C File Offset: 0x00017C8C
		IEnumerator IEnumerable.GetEnumerator()
		{
			if (this._genericList != null)
			{
				return this._genericList.GetEnumerator();
			}
			return this._list.GetEnumerator();
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x00019AB0 File Offset: 0x00017CB0
		int IList.Add(object value)
		{
			ListWrapper<T>.VerifyValueType(value);
			this.Add((T)((object)value));
			return this.Count - 1;
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x00019ACC File Offset: 0x00017CCC
		bool IList.Contains(object value)
		{
			return ListWrapper<T>.IsCompatibleObject(value) && this.Contains((T)((object)value));
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x00019AE8 File Offset: 0x00017CE8
		int IList.IndexOf(object value)
		{
			if (ListWrapper<T>.IsCompatibleObject(value))
			{
				return this.IndexOf((T)((object)value));
			}
			return -1;
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x00019B04 File Offset: 0x00017D04
		void IList.Insert(int index, object value)
		{
			ListWrapper<T>.VerifyValueType(value);
			this.Insert(index, (T)((object)value));
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000647 RID: 1607 RVA: 0x00019B1C File Offset: 0x00017D1C
		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x00019B20 File Offset: 0x00017D20
		void IList.Remove(object value)
		{
			if (ListWrapper<T>.IsCompatibleObject(value))
			{
				this.Remove((T)((object)value));
			}
		}

		// Token: 0x17000122 RID: 290
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				ListWrapper<T>.VerifyValueType(value);
				this[index] = (T)((object)value);
			}
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x00019B64 File Offset: 0x00017D64
		void ICollection.CopyTo(Array array, int arrayIndex)
		{
			this.CopyTo((T[])array, arrayIndex);
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x0600064C RID: 1612 RVA: 0x00019B74 File Offset: 0x00017D74
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x0600064D RID: 1613 RVA: 0x00019B78 File Offset: 0x00017D78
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

		// Token: 0x0600064E RID: 1614 RVA: 0x00019BA0 File Offset: 0x00017DA0
		private static void VerifyValueType(object value)
		{
			if (!ListWrapper<T>.IsCompatibleObject(value))
			{
				throw new ArgumentException("The value '{0}' is not of type '{1}' and cannot be used in this generic collection.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					value,
					typeof(T)
				}), "value");
			}
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x00019BF8 File Offset: 0x00017DF8
		private static bool IsCompatibleObject(object value)
		{
			return value is T || (value == null && (!typeof(T).IsValueType || ReflectionUtils.IsNullableType(typeof(T))));
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000650 RID: 1616 RVA: 0x00019C38 File Offset: 0x00017E38
		public object UnderlyingList
		{
			get
			{
				if (this._genericList != null)
				{
					return this._genericList;
				}
				return this._list;
			}
		}

		// Token: 0x040001FB RID: 507
		private readonly IList _list;

		// Token: 0x040001FC RID: 508
		private readonly IList<T> _genericList;

		// Token: 0x040001FD RID: 509
		private object _syncRoot;
	}
}
