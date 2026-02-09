using System;
using System.Threading;

namespace System.Web.Util
{
	// Token: 0x02000216 RID: 534
	internal class ReadWriteObjectLock
	{
		// Token: 0x060019D7 RID: 6615 RVA: 0x000031C1 File Offset: 0x000013C1
		internal ReadWriteObjectLock()
		{
		}

		// Token: 0x060019D8 RID: 6616 RVA: 0x00050B40 File Offset: 0x0004ED40
		internal virtual void AcquireRead()
		{
			lock (this)
			{
				while (this._lock == -1)
				{
					try
					{
						Monitor.Wait(this);
					}
					catch (ThreadInterruptedException)
					{
					}
				}
				this._lock++;
			}
		}

		// Token: 0x060019D9 RID: 6617 RVA: 0x00050BA8 File Offset: 0x0004EDA8
		internal virtual void ReleaseRead()
		{
			lock (this)
			{
				this._lock--;
				if (this._lock == 0)
				{
					Monitor.PulseAll(this);
				}
			}
		}

		// Token: 0x060019DA RID: 6618 RVA: 0x00050BFC File Offset: 0x0004EDFC
		internal virtual void AcquireWrite()
		{
			lock (this)
			{
				while (this._lock != 0)
				{
					try
					{
						Monitor.Wait(this);
					}
					catch (ThreadInterruptedException)
					{
					}
				}
				this._lock = -1;
			}
		}

		// Token: 0x060019DB RID: 6619 RVA: 0x00050C5C File Offset: 0x0004EE5C
		internal virtual void ReleaseWrite()
		{
			lock (this)
			{
				this._lock = 0;
				Monitor.PulseAll(this);
			}
		}

		// Token: 0x040017EC RID: 6124
		private int _lock;
	}
}
