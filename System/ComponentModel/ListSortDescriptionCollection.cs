using System;
using System.Collections;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x02000587 RID: 1415
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class ListSortDescriptionCollection : IList, ICollection, IEnumerable
	{
		// Token: 0x06003430 RID: 13360 RVA: 0x000E417C File Offset: 0x000E237C
		public ListSortDescriptionCollection()
		{
		}

		// Token: 0x06003431 RID: 13361 RVA: 0x000E4190 File Offset: 0x000E2390
		public ListSortDescriptionCollection(ListSortDescription[] sorts)
		{
			if (sorts != null)
			{
				for (int i = 0; i < sorts.Length; i++)
				{
					this.sorts.Add(sorts[i]);
				}
			}
		}

		// Token: 0x17000CBC RID: 3260
		public ListSortDescription this[int index]
		{
			get
			{
				return (ListSortDescription)this.sorts[index];
			}
			set
			{
				throw new InvalidOperationException(SR.GetString("CantModifyListSortDescriptionCollection"));
			}
		}

		// Token: 0x17000CBD RID: 3261
		// (get) Token: 0x06003434 RID: 13364 RVA: 0x000E41F2 File Offset: 0x000E23F2
		bool IList.IsFixedSize
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000CBE RID: 3262
		// (get) Token: 0x06003435 RID: 13365 RVA: 0x000E41F5 File Offset: 0x000E23F5
		bool IList.IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000CBF RID: 3263
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				throw new InvalidOperationException(SR.GetString("CantModifyListSortDescriptionCollection"));
			}
		}

		// Token: 0x06003438 RID: 13368 RVA: 0x000E4212 File Offset: 0x000E2412
		int IList.Add(object value)
		{
			throw new InvalidOperationException(SR.GetString("CantModifyListSortDescriptionCollection"));
		}

		// Token: 0x06003439 RID: 13369 RVA: 0x000E4223 File Offset: 0x000E2423
		void IList.Clear()
		{
			throw new InvalidOperationException(SR.GetString("CantModifyListSortDescriptionCollection"));
		}

		// Token: 0x0600343A RID: 13370 RVA: 0x000E4234 File Offset: 0x000E2434
		public bool Contains(object value)
		{
			return ((IList)this.sorts).Contains(value);
		}

		// Token: 0x0600343B RID: 13371 RVA: 0x000E4242 File Offset: 0x000E2442
		public int IndexOf(object value)
		{
			return ((IList)this.sorts).IndexOf(value);
		}

		// Token: 0x0600343C RID: 13372 RVA: 0x000E4250 File Offset: 0x000E2450
		void IList.Insert(int index, object value)
		{
			throw new InvalidOperationException(SR.GetString("CantModifyListSortDescriptionCollection"));
		}

		// Token: 0x0600343D RID: 13373 RVA: 0x000E4261 File Offset: 0x000E2461
		void IList.Remove(object value)
		{
			throw new InvalidOperationException(SR.GetString("CantModifyListSortDescriptionCollection"));
		}

		// Token: 0x0600343E RID: 13374 RVA: 0x000E4272 File Offset: 0x000E2472
		void IList.RemoveAt(int index)
		{
			throw new InvalidOperationException(SR.GetString("CantModifyListSortDescriptionCollection"));
		}

		// Token: 0x17000CC0 RID: 3264
		// (get) Token: 0x0600343F RID: 13375 RVA: 0x000E4283 File Offset: 0x000E2483
		public int Count
		{
			get
			{
				return this.sorts.Count;
			}
		}

		// Token: 0x17000CC1 RID: 3265
		// (get) Token: 0x06003440 RID: 13376 RVA: 0x000E4290 File Offset: 0x000E2490
		bool ICollection.IsSynchronized
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000CC2 RID: 3266
		// (get) Token: 0x06003441 RID: 13377 RVA: 0x000E4293 File Offset: 0x000E2493
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06003442 RID: 13378 RVA: 0x000E4296 File Offset: 0x000E2496
		public void CopyTo(Array array, int index)
		{
			this.sorts.CopyTo(array, index);
		}

		// Token: 0x06003443 RID: 13379 RVA: 0x000E42A5 File Offset: 0x000E24A5
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.sorts.GetEnumerator();
		}

		// Token: 0x040029C7 RID: 10695
		private ArrayList sorts = new ArrayList();
	}
}
