using System;
using System.Collections;

namespace System.Diagnostics
{
	// Token: 0x020004FF RID: 1279
	public class ProcessThreadCollection : ReadOnlyCollectionBase
	{
		// Token: 0x0600309D RID: 12445 RVA: 0x000DB704 File Offset: 0x000D9904
		protected ProcessThreadCollection()
		{
		}

		// Token: 0x0600309E RID: 12446 RVA: 0x000DB70C File Offset: 0x000D990C
		public ProcessThreadCollection(ProcessThread[] processThreads)
		{
			base.InnerList.AddRange(processThreads);
		}

		// Token: 0x17000BEE RID: 3054
		public ProcessThread this[int index]
		{
			get
			{
				return (ProcessThread)base.InnerList[index];
			}
		}

		// Token: 0x060030A0 RID: 12448 RVA: 0x000DB733 File Offset: 0x000D9933
		public int Add(ProcessThread thread)
		{
			return base.InnerList.Add(thread);
		}

		// Token: 0x060030A1 RID: 12449 RVA: 0x000DB741 File Offset: 0x000D9941
		public void Insert(int index, ProcessThread thread)
		{
			base.InnerList.Insert(index, thread);
		}

		// Token: 0x060030A2 RID: 12450 RVA: 0x000DB750 File Offset: 0x000D9950
		public int IndexOf(ProcessThread thread)
		{
			return base.InnerList.IndexOf(thread);
		}

		// Token: 0x060030A3 RID: 12451 RVA: 0x000DB75E File Offset: 0x000D995E
		public bool Contains(ProcessThread thread)
		{
			return base.InnerList.Contains(thread);
		}

		// Token: 0x060030A4 RID: 12452 RVA: 0x000DB76C File Offset: 0x000D996C
		public void Remove(ProcessThread thread)
		{
			base.InnerList.Remove(thread);
		}

		// Token: 0x060030A5 RID: 12453 RVA: 0x000DB77A File Offset: 0x000D997A
		public void CopyTo(ProcessThread[] array, int index)
		{
			base.InnerList.CopyTo(array, index);
		}
	}
}
