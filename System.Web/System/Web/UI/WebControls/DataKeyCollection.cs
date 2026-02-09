using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003CA RID: 970
	public sealed class DataKeyCollection : ICollection, IEnumerable
	{
		// Token: 0x06002EB0 RID: 11952 RVA: 0x00098B76 File Offset: 0x00096D76
		public DataKeyCollection(ArrayList keys)
		{
			this.keys = keys;
		}

		// Token: 0x17000D59 RID: 3417
		// (get) Token: 0x06002EB1 RID: 11953 RVA: 0x00098B85 File Offset: 0x00096D85
		public int Count
		{
			get
			{
				return this.keys.Count;
			}
		}

		// Token: 0x17000D5A RID: 3418
		// (get) Token: 0x06002EB2 RID: 11954 RVA: 0x0000782E File Offset: 0x00005A2E
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000D5B RID: 3419
		// (get) Token: 0x06002EB3 RID: 11955 RVA: 0x0000782E File Offset: 0x00005A2E
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000D5C RID: 3420
		// (get) Token: 0x06002EB4 RID: 11956 RVA: 0x00004441 File Offset: 0x00002641
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000D5D RID: 3421
		public object this[int index]
		{
			get
			{
				return this.keys[index];
			}
		}

		// Token: 0x06002EB6 RID: 11958 RVA: 0x00098BA0 File Offset: 0x00096DA0
		public void CopyTo(Array array, int index)
		{
			foreach (object value in this)
			{
				array.SetValue(value, index++);
			}
		}

		// Token: 0x06002EB7 RID: 11959 RVA: 0x00098BD0 File Offset: 0x00096DD0
		public IEnumerator GetEnumerator()
		{
			return this.keys.GetEnumerator();
		}

		// Token: 0x04001FFF RID: 8191
		private ArrayList keys;
	}
}
