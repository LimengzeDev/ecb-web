using System;
using System.Collections;
using System.Collections.Generic;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x020000D5 RID: 213
	internal class ListWrapper<T> : CollectionWrapper<T>, IList<T>, ICollection<T>, IEnumerable<T>, IWrappedList, IList, ICollection, IEnumerable
	{
		// Token: 0x060009CE RID: 2510 RVA: 0x00024459 File Offset: 0x00022659
		public ListWrapper(IList list) : base(list)
		{
			ValidationUtils.ArgumentNotNull(list, "list");
			if (list is IList<T>)
			{
				this._genericList = (IList<T>)list;
			}
		}

		// Token: 0x060009CF RID: 2511 RVA: 0x00024481 File Offset: 0x00022681
		public ListWrapper(IList<T> list) : base(list)
		{
			ValidationUtils.ArgumentNotNull(list, "list");
			this._genericList = list;
		}

		// Token: 0x060009D0 RID: 2512 RVA: 0x0002449C File Offset: 0x0002269C
		public int IndexOf(T item)
		{
			if (this._genericList != null)
			{
				return this._genericList.IndexOf(item);
			}
			return ((IList)this).IndexOf(item);
		}

		// Token: 0x060009D1 RID: 2513 RVA: 0x000244BF File Offset: 0x000226BF
		public void Insert(int index, T item)
		{
			if (this._genericList != null)
			{
				this._genericList.Insert(index, item);
				return;
			}
			((IList)this).Insert(index, item);
		}

		// Token: 0x060009D2 RID: 2514 RVA: 0x000244E4 File Offset: 0x000226E4
		public void RemoveAt(int index)
		{
			if (this._genericList != null)
			{
				this._genericList.RemoveAt(index);
				return;
			}
			((IList)this).RemoveAt(index);
		}

		// Token: 0x170001F8 RID: 504
		public T this[int index]
		{
			get
			{
				if (this._genericList != null)
				{
					return this._genericList[index];
				}
				return (T)((object)((IList)this)[index]);
			}
			set
			{
				if (this._genericList != null)
				{
					this._genericList[index] = value;
					return;
				}
				((IList)this)[index] = value;
			}
		}

		// Token: 0x060009D5 RID: 2517 RVA: 0x0002454A File Offset: 0x0002274A
		public override void Add(T item)
		{
			if (this._genericList != null)
			{
				this._genericList.Add(item);
				return;
			}
			base.Add(item);
		}

		// Token: 0x060009D6 RID: 2518 RVA: 0x00024568 File Offset: 0x00022768
		public override void Clear()
		{
			if (this._genericList != null)
			{
				this._genericList.Clear();
				return;
			}
			base.Clear();
		}

		// Token: 0x060009D7 RID: 2519 RVA: 0x00024584 File Offset: 0x00022784
		public override bool Contains(T item)
		{
			if (this._genericList != null)
			{
				return this._genericList.Contains(item);
			}
			return base.Contains(item);
		}

		// Token: 0x060009D8 RID: 2520 RVA: 0x000245A2 File Offset: 0x000227A2
		public override void CopyTo(T[] array, int arrayIndex)
		{
			if (this._genericList != null)
			{
				this._genericList.CopyTo(array, arrayIndex);
				return;
			}
			base.CopyTo(array, arrayIndex);
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x060009D9 RID: 2521 RVA: 0x000245C2 File Offset: 0x000227C2
		public override int Count
		{
			get
			{
				if (this._genericList != null)
				{
					return this._genericList.Count;
				}
				return base.Count;
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x060009DA RID: 2522 RVA: 0x000245DE File Offset: 0x000227DE
		public override bool IsReadOnly
		{
			get
			{
				if (this._genericList != null)
				{
					return this._genericList.IsReadOnly;
				}
				return base.IsReadOnly;
			}
		}

		// Token: 0x060009DB RID: 2523 RVA: 0x000245FC File Offset: 0x000227FC
		public override bool Remove(T item)
		{
			if (this._genericList != null)
			{
				return this._genericList.Remove(item);
			}
			bool flag = base.Contains(item);
			if (flag)
			{
				base.Remove(item);
			}
			return flag;
		}

		// Token: 0x060009DC RID: 2524 RVA: 0x00024632 File Offset: 0x00022832
		public override IEnumerator<T> GetEnumerator()
		{
			if (this._genericList != null)
			{
				return this._genericList.GetEnumerator();
			}
			return base.GetEnumerator();
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x060009DD RID: 2525 RVA: 0x0002464E File Offset: 0x0002284E
		public object UnderlyingList
		{
			get
			{
				if (this._genericList != null)
				{
					return this._genericList;
				}
				return base.UnderlyingCollection;
			}
		}

		// Token: 0x0400032B RID: 811
		private readonly IList<T> _genericList;
	}
}
