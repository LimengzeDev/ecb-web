using System;
using System.Web.Util;

namespace System.Web
{
	// Token: 0x0200007D RID: 125
	internal class HttpApplicationStateLock : ReadWriteObjectLock
	{
		// Token: 0x060007E5 RID: 2021 RVA: 0x00010B63 File Offset: 0x0000ED63
		internal HttpApplicationStateLock()
		{
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x00010B6C File Offset: 0x0000ED6C
		internal override void AcquireRead()
		{
			int currentThreadId = SafeNativeMethods.GetCurrentThreadId();
			if (this._threadId != currentThreadId)
			{
				base.AcquireRead();
			}
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x00010B90 File Offset: 0x0000ED90
		internal override void ReleaseRead()
		{
			int currentThreadId = SafeNativeMethods.GetCurrentThreadId();
			if (this._threadId != currentThreadId)
			{
				base.ReleaseRead();
			}
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x00010BB4 File Offset: 0x0000EDB4
		internal override void AcquireWrite()
		{
			int currentThreadId = SafeNativeMethods.GetCurrentThreadId();
			if (this._threadId == currentThreadId)
			{
				this._recursionCount++;
				return;
			}
			base.AcquireWrite();
			this._threadId = currentThreadId;
			this._recursionCount = 1;
		}

		// Token: 0x060007E9 RID: 2025 RVA: 0x00010BF4 File Offset: 0x0000EDF4
		internal override void ReleaseWrite()
		{
			int currentThreadId = SafeNativeMethods.GetCurrentThreadId();
			if (this._threadId == currentThreadId)
			{
				int num = this._recursionCount - 1;
				this._recursionCount = num;
				if (num == 0)
				{
					this._threadId = 0;
					base.ReleaseWrite();
				}
			}
		}

		// Token: 0x060007EA RID: 2026 RVA: 0x00010C30 File Offset: 0x0000EE30
		internal void EnsureReleaseWrite()
		{
			int currentThreadId = SafeNativeMethods.GetCurrentThreadId();
			if (this._threadId == currentThreadId)
			{
				this._threadId = 0;
				this._recursionCount = 0;
				base.ReleaseWrite();
			}
		}

		// Token: 0x0400028E RID: 654
		private int _recursionCount;

		// Token: 0x0400028F RID: 655
		private int _threadId;
	}
}
