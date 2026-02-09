using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003ED RID: 1005
	internal sealed class DummyDataSource : ICollection, IEnumerable
	{
		// Token: 0x06003093 RID: 12435 RVA: 0x0009E795 File Offset: 0x0009C995
		internal DummyDataSource(int dataItemCount)
		{
			this.dataItemCount = dataItemCount;
		}

		// Token: 0x17000E03 RID: 3587
		// (get) Token: 0x06003094 RID: 12436 RVA: 0x0009E7A4 File Offset: 0x0009C9A4
		public int Count
		{
			get
			{
				return this.dataItemCount;
			}
		}

		// Token: 0x17000E04 RID: 3588
		// (get) Token: 0x06003095 RID: 12437 RVA: 0x0000782E File Offset: 0x00005A2E
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E05 RID: 3589
		// (get) Token: 0x06003096 RID: 12438 RVA: 0x00004441 File Offset: 0x00002641
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06003097 RID: 12439 RVA: 0x0009E7AC File Offset: 0x0009C9AC
		public void CopyTo(Array array, int index)
		{
			foreach (object value in this)
			{
				array.SetValue(value, index++);
			}
		}

		// Token: 0x06003098 RID: 12440 RVA: 0x0009E7DC File Offset: 0x0009C9DC
		public IEnumerator GetEnumerator()
		{
			return new DummyDataSource.DummyDataSourceEnumerator(this.dataItemCount);
		}

		// Token: 0x04002091 RID: 8337
		private int dataItemCount;

		// Token: 0x020009A3 RID: 2467
		private class DummyDataSourceEnumerator : IEnumerator
		{
			// Token: 0x06006B59 RID: 27481 RVA: 0x0017E493 File Offset: 0x0017C693
			public DummyDataSourceEnumerator(int count)
			{
				this.count = count;
				this.index = -1;
			}

			// Token: 0x17001D97 RID: 7575
			// (get) Token: 0x06006B5A RID: 27482 RVA: 0x00002AA3 File Offset: 0x00000CA3
			public object Current
			{
				get
				{
					return null;
				}
			}

			// Token: 0x06006B5B RID: 27483 RVA: 0x0017E4A9 File Offset: 0x0017C6A9
			public bool MoveNext()
			{
				this.index++;
				return this.index < this.count;
			}

			// Token: 0x06006B5C RID: 27484 RVA: 0x0017E4C7 File Offset: 0x0017C6C7
			public void Reset()
			{
				this.index = -1;
			}

			// Token: 0x04003934 RID: 14644
			private int count;

			// Token: 0x04003935 RID: 14645
			private int index;
		}
	}
}
