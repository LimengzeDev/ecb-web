using System;
using System.Collections;
using System.ComponentModel;

namespace System.Data.SqlClient
{
	// Token: 0x020001CE RID: 462
	[ListBindable(false)]
	[Serializable]
	public sealed class SqlErrorCollection : ICollection, IEnumerable
	{
		// Token: 0x06001D27 RID: 7463 RVA: 0x000CFCF4 File Offset: 0x000CF0F4
		internal SqlErrorCollection()
		{
		}

		// Token: 0x06001D28 RID: 7464 RVA: 0x000CFD14 File Offset: 0x000CF114
		public void CopyTo(Array array, int index)
		{
			this.errors.CopyTo(array, index);
		}

		// Token: 0x06001D29 RID: 7465 RVA: 0x000CFD30 File Offset: 0x000CF130
		public void CopyTo(SqlError[] array, int index)
		{
			this.errors.CopyTo(array, index);
		}

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06001D2A RID: 7466 RVA: 0x000CFD4C File Offset: 0x000CF14C
		public int Count
		{
			get
			{
				return this.errors.Count;
			}
		}

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06001D2B RID: 7467 RVA: 0x000CFD64 File Offset: 0x000CF164
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06001D2C RID: 7468 RVA: 0x000CFD74 File Offset: 0x000CF174
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700047A RID: 1146
		public SqlError this[int index]
		{
			get
			{
				return (SqlError)this.errors[index];
			}
		}

		// Token: 0x06001D2E RID: 7470 RVA: 0x000CFDA4 File Offset: 0x000CF1A4
		public IEnumerator GetEnumerator()
		{
			return this.errors.GetEnumerator();
		}

		// Token: 0x06001D2F RID: 7471 RVA: 0x000CFDBC File Offset: 0x000CF1BC
		internal void Add(SqlError error)
		{
			this.errors.Add(error);
		}

		// Token: 0x040010B5 RID: 4277
		private ArrayList errors = new ArrayList();
	}
}
