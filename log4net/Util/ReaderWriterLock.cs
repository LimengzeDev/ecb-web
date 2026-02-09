using System;
using System.Threading;

namespace log4net.Util
{
	// Token: 0x02000109 RID: 265
	public sealed class ReaderWriterLock
	{
		// Token: 0x060007EC RID: 2028 RVA: 0x0001F10E File Offset: 0x0001E10E
		public ReaderWriterLock()
		{
			this.m_lock = new ReaderWriterLockSlim();
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x0001F124 File Offset: 0x0001E124
		public void AcquireReaderLock()
		{
			this.m_lock.EnterReadLock();
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x0001F133 File Offset: 0x0001E133
		public void ReleaseReaderLock()
		{
			this.m_lock.ExitReadLock();
		}

		// Token: 0x060007EF RID: 2031 RVA: 0x0001F142 File Offset: 0x0001E142
		public void AcquireWriterLock()
		{
			this.m_lock.EnterWriteLock();
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x0001F151 File Offset: 0x0001E151
		public void ReleaseWriterLock()
		{
			this.m_lock.ExitWriteLock();
		}

		// Token: 0x040002E4 RID: 740
		private ReaderWriterLockSlim m_lock;
	}
}
