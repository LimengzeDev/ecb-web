using System;
using System.Collections;

namespace System.Web.Util
{
	// Token: 0x020001F6 RID: 502
	internal class EmptyCollection : ICollection, IEnumerable, IEnumerator
	{
		// Token: 0x060018E5 RID: 6373 RVA: 0x000031C1 File Offset: 0x000013C1
		private EmptyCollection()
		{
		}

		// Token: 0x17000748 RID: 1864
		// (get) Token: 0x060018E6 RID: 6374 RVA: 0x0004CC62 File Offset: 0x0004AE62
		internal static EmptyCollection Instance
		{
			get
			{
				return EmptyCollection.s_theEmptyCollection;
			}
		}

		// Token: 0x060018E7 RID: 6375 RVA: 0x00004441 File Offset: 0x00002641
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this;
		}

		// Token: 0x17000749 RID: 1865
		// (get) Token: 0x060018E8 RID: 6376 RVA: 0x0000782E File Offset: 0x00005A2E
		public int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x1700074A RID: 1866
		// (get) Token: 0x060018E9 RID: 6377 RVA: 0x000098C3 File Offset: 0x00007AC3
		bool ICollection.IsSynchronized
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700074B RID: 1867
		// (get) Token: 0x060018EA RID: 6378 RVA: 0x00004441 File Offset: 0x00002641
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x060018EB RID: 6379 RVA: 0x00003A85 File Offset: 0x00001C85
		public void CopyTo(Array array, int index)
		{
		}

		// Token: 0x1700074C RID: 1868
		// (get) Token: 0x060018EC RID: 6380 RVA: 0x00002AA3 File Offset: 0x00000CA3
		object IEnumerator.Current
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060018ED RID: 6381 RVA: 0x0000782E File Offset: 0x00005A2E
		bool IEnumerator.MoveNext()
		{
			return false;
		}

		// Token: 0x060018EE RID: 6382 RVA: 0x00003A85 File Offset: 0x00001C85
		void IEnumerator.Reset()
		{
		}

		// Token: 0x04001793 RID: 6035
		private static EmptyCollection s_theEmptyCollection = new EmptyCollection();
	}
}
