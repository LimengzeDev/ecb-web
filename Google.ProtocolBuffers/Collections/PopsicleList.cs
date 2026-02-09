using System;
using System.Collections;
using System.Collections.Generic;

namespace Google.ProtocolBuffers.Collections
{
	// Token: 0x02000019 RID: 25
	public sealed class PopsicleList<T> : IPopsicleList<T>, IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, ICastArray
	{
		// Token: 0x0600010B RID: 267 RVA: 0x000031CC File Offset: 0x000013CC
		public void MakeReadOnly()
		{
			this.readOnly = true;
		}

		// Token: 0x0600010C RID: 268 RVA: 0x000031D5 File Offset: 0x000013D5
		public int IndexOf(T item)
		{
			if (this.items != null)
			{
				return this.items.IndexOf(item);
			}
			return -1;
		}

		// Token: 0x0600010D RID: 269 RVA: 0x000031ED File Offset: 0x000013ED
		public void Insert(int index, T item)
		{
			this.ValidateModification();
			if (PopsicleList<T>.CheckForNull)
			{
				ThrowHelper.ThrowIfNull(item);
			}
			this.items.Insert(index, item);
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00003214 File Offset: 0x00001414
		public void RemoveAt(int index)
		{
			this.ValidateModification();
			this.items.RemoveAt(index);
		}

		// Token: 0x17000039 RID: 57
		public T this[int index]
		{
			get
			{
				if (this.items == null)
				{
					throw new ArgumentOutOfRangeException();
				}
				return this.items[index];
			}
			set
			{
				this.ValidateModification();
				if (PopsicleList<T>.CheckForNull)
				{
					ThrowHelper.ThrowIfNull(value);
				}
				this.items[index] = value;
			}
		}

		// Token: 0x06000111 RID: 273 RVA: 0x0000326B File Offset: 0x0000146B
		public void Add(T item)
		{
			this.ValidateModification();
			if (PopsicleList<T>.CheckForNull)
			{
				ThrowHelper.ThrowIfNull(item);
			}
			this.items.Add(item);
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00003291 File Offset: 0x00001491
		public void Clear()
		{
			this.ValidateModification();
			this.items.Clear();
		}

		// Token: 0x06000113 RID: 275 RVA: 0x000032A4 File Offset: 0x000014A4
		public bool Contains(T item)
		{
			return this.items != null && this.items.Contains(item);
		}

		// Token: 0x06000114 RID: 276 RVA: 0x000032BC File Offset: 0x000014BC
		public void CopyTo(T[] array, int arrayIndex)
		{
			if (this.items != null)
			{
				this.items.CopyTo(array, arrayIndex);
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000115 RID: 277 RVA: 0x000032D3 File Offset: 0x000014D3
		public int Count
		{
			get
			{
				if (this.items != null)
				{
					return this.items.Count;
				}
				return 0;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000116 RID: 278 RVA: 0x000032EA File Offset: 0x000014EA
		public bool IsReadOnly
		{
			get
			{
				return this.readOnly;
			}
		}

		// Token: 0x06000117 RID: 279 RVA: 0x000032F2 File Offset: 0x000014F2
		public bool Remove(T item)
		{
			this.ValidateModification();
			return this.items.Remove(item);
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00003308 File Offset: 0x00001508
		public IEnumerator<T> GetEnumerator()
		{
			IEnumerable<T> enumerable = this.items ?? ((IEnumerable<T>)PopsicleList<T>.EmptySet);
			return enumerable.GetEnumerator();
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00003330 File Offset: 0x00001530
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00003338 File Offset: 0x00001538
		public void Add(IEnumerable<T> collection)
		{
			this.ValidateModification();
			ThrowHelper.ThrowIfNull(collection);
			if (!PopsicleList<T>.CheckForNull || collection is PopsicleList<T>)
			{
				this.items.AddRange(collection);
				return;
			}
			if (collection is ICollection<T>)
			{
				ThrowHelper.ThrowIfAnyNull<T>(collection);
				this.items.AddRange(collection);
				return;
			}
			foreach (T t in collection)
			{
				ThrowHelper.ThrowIfNull(t);
				this.items.Add(t);
			}
		}

		// Token: 0x0600011B RID: 283 RVA: 0x000033D4 File Offset: 0x000015D4
		private void ValidateModification()
		{
			if (this.readOnly)
			{
				throw new NotSupportedException("List is read-only");
			}
			if (this.items == null)
			{
				this.items = new List<T>();
			}
		}

		// Token: 0x0600011C RID: 284 RVA: 0x000033FC File Offset: 0x000015FC
		IEnumerable<TItemType> ICastArray.CastArray<TItemType>()
		{
			if (this.items == null)
			{
				return PopsicleList<TItemType>.EmptySet;
			}
			return (TItemType[])this.items.ToArray();
		}

		// Token: 0x0400000E RID: 14
		private static readonly bool CheckForNull = default(T) == null;

		// Token: 0x0400000F RID: 15
		private static readonly T[] EmptySet = new T[0];

		// Token: 0x04000010 RID: 16
		private List<T> items;

		// Token: 0x04000011 RID: 17
		private bool readOnly;
	}
}
