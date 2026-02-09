using System;
using System.Collections;
using System.ComponentModel;
using System.Data.Common;

namespace System.Data.OleDb
{
	// Token: 0x0200024F RID: 591
	[ListBindable(false)]
	[Serializable]
	public sealed class OleDbErrorCollection : ICollection, IEnumerable
	{
		// Token: 0x060025A2 RID: 9634 RVA: 0x00101BB4 File Offset: 0x00100FB4
		internal OleDbErrorCollection(UnsafeNativeMethods.IErrorInfo errorInfo)
		{
			ArrayList arrayList = new ArrayList();
			Bid.Trace("<oledb.IUnknown.QueryInterface|API|OS> IErrorRecords\n");
			UnsafeNativeMethods.IErrorRecords errorRecords = errorInfo as UnsafeNativeMethods.IErrorRecords;
			if (errorRecords != null)
			{
				int recordCount = errorRecords.GetRecordCount();
				Bid.Trace("<oledb.IErrorRecords.GetRecordCount|API|OS|RET> RecordCount=%d\n", recordCount);
				for (int i = 0; i < recordCount; i++)
				{
					OleDbError value = new OleDbError(errorRecords, i);
					arrayList.Add(value);
				}
			}
			this.items = arrayList;
		}

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x060025A3 RID: 9635 RVA: 0x00101C18 File Offset: 0x00101018
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x060025A4 RID: 9636 RVA: 0x00101C28 File Offset: 0x00101028
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x060025A5 RID: 9637 RVA: 0x00101C38 File Offset: 0x00101038
		public int Count
		{
			get
			{
				ArrayList arrayList = this.items;
				if (arrayList == null)
				{
					return 0;
				}
				return arrayList.Count;
			}
		}

		// Token: 0x17000616 RID: 1558
		public OleDbError this[int index]
		{
			get
			{
				return this.items[index] as OleDbError;
			}
		}

		// Token: 0x060025A7 RID: 9639 RVA: 0x00101C78 File Offset: 0x00101078
		internal void AddRange(ICollection c)
		{
			this.items.AddRange(c);
		}

		// Token: 0x060025A8 RID: 9640 RVA: 0x00101C94 File Offset: 0x00101094
		public void CopyTo(Array array, int index)
		{
			this.items.CopyTo(array, index);
		}

		// Token: 0x060025A9 RID: 9641 RVA: 0x00101CB0 File Offset: 0x001010B0
		public void CopyTo(OleDbError[] array, int index)
		{
			this.items.CopyTo(array, index);
		}

		// Token: 0x060025AA RID: 9642 RVA: 0x00101CCC File Offset: 0x001010CC
		public IEnumerator GetEnumerator()
		{
			return this.items.GetEnumerator();
		}

		// Token: 0x04001601 RID: 5633
		private readonly ArrayList items;
	}
}
