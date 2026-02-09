using System;
using System.Threading;

namespace System.Net
{
	// Token: 0x0200020A RID: 522
	internal sealed class Semaphore : WaitHandle
	{
		// Token: 0x06001375 RID: 4981 RVA: 0x000664E4 File Offset: 0x000646E4
		internal Semaphore(int initialCount, int maxCount)
		{
			lock (this)
			{
				this.Handle = UnsafeNclNativeMethods.CreateSemaphore(IntPtr.Zero, initialCount, maxCount, IntPtr.Zero);
			}
		}

		// Token: 0x06001376 RID: 4982 RVA: 0x00066538 File Offset: 0x00064738
		internal bool ReleaseSemaphore()
		{
			return UnsafeNclNativeMethods.ReleaseSemaphore(this.Handle, 1, IntPtr.Zero);
		}
	}
}
