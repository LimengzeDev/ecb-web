using System;
using System.Collections;

namespace System.Web.UI
{
	// Token: 0x02000324 RID: 804
	public sealed class ValidatorCollection : ICollection, IEnumerable
	{
		// Token: 0x060025AD RID: 9645 RVA: 0x0007C663 File Offset: 0x0007A863
		public ValidatorCollection()
		{
			this.data = new ArrayList();
		}

		// Token: 0x17000A66 RID: 2662
		// (get) Token: 0x060025AE RID: 9646 RVA: 0x0007C676 File Offset: 0x0007A876
		public int Count
		{
			get
			{
				return this.data.Count;
			}
		}

		// Token: 0x17000A67 RID: 2663
		public IValidator this[int index]
		{
			get
			{
				return (IValidator)this.data[index];
			}
		}

		// Token: 0x060025B0 RID: 9648 RVA: 0x0007C696 File Offset: 0x0007A896
		public void Add(IValidator validator)
		{
			this.data.Add(validator);
		}

		// Token: 0x060025B1 RID: 9649 RVA: 0x0007C6A5 File Offset: 0x0007A8A5
		public bool Contains(IValidator validator)
		{
			return this.data.Contains(validator);
		}

		// Token: 0x060025B2 RID: 9650 RVA: 0x0007C6B3 File Offset: 0x0007A8B3
		public void Remove(IValidator validator)
		{
			this.data.Remove(validator);
		}

		// Token: 0x060025B3 RID: 9651 RVA: 0x0007C6C1 File Offset: 0x0007A8C1
		public IEnumerator GetEnumerator()
		{
			return this.data.GetEnumerator();
		}

		// Token: 0x060025B4 RID: 9652 RVA: 0x0007C6D0 File Offset: 0x0007A8D0
		public void CopyTo(Array array, int index)
		{
			foreach (object value in this)
			{
				array.SetValue(value, index++);
			}
		}

		// Token: 0x17000A68 RID: 2664
		// (get) Token: 0x060025B5 RID: 9653 RVA: 0x00004441 File Offset: 0x00002641
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000A69 RID: 2665
		// (get) Token: 0x060025B6 RID: 9654 RVA: 0x0000782E File Offset: 0x00005A2E
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000A6A RID: 2666
		// (get) Token: 0x060025B7 RID: 9655 RVA: 0x0000782E File Offset: 0x00005A2E
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04001D78 RID: 7544
		private ArrayList data;
	}
}
