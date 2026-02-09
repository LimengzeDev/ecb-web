using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004B5 RID: 1205
	public sealed class RepeaterItemCollection : ICollection, IEnumerable
	{
		// Token: 0x06003C50 RID: 15440 RVA: 0x000C3736 File Offset: 0x000C1936
		public RepeaterItemCollection(ArrayList items)
		{
			this.items = items;
		}

		// Token: 0x1700119C RID: 4508
		// (get) Token: 0x06003C51 RID: 15441 RVA: 0x000C3745 File Offset: 0x000C1945
		public int Count
		{
			get
			{
				return this.items.Count;
			}
		}

		// Token: 0x1700119D RID: 4509
		// (get) Token: 0x06003C52 RID: 15442 RVA: 0x0000782E File Offset: 0x00005A2E
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700119E RID: 4510
		// (get) Token: 0x06003C53 RID: 15443 RVA: 0x0000782E File Offset: 0x00005A2E
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700119F RID: 4511
		// (get) Token: 0x06003C54 RID: 15444 RVA: 0x00004441 File Offset: 0x00002641
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170011A0 RID: 4512
		public RepeaterItem this[int index]
		{
			get
			{
				return (RepeaterItem)this.items[index];
			}
		}

		// Token: 0x06003C56 RID: 15446 RVA: 0x000C3768 File Offset: 0x000C1968
		public void CopyTo(Array array, int index)
		{
			foreach (object value in this)
			{
				array.SetValue(value, index++);
			}
		}

		// Token: 0x06003C57 RID: 15447 RVA: 0x000C3798 File Offset: 0x000C1998
		public IEnumerator GetEnumerator()
		{
			return this.items.GetEnumerator();
		}

		// Token: 0x04002374 RID: 9076
		private ArrayList items;
	}
}
