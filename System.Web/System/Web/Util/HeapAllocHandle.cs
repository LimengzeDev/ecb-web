using System;
using Microsoft.Win32.SafeHandles;

namespace System.Web.Util
{
	// Token: 0x020001C7 RID: 455
	internal class HeapAllocHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x06001751 RID: 5969 RVA: 0x00049348 File Offset: 0x00047548
		protected HeapAllocHandle() : base(true)
		{
		}

		// Token: 0x06001752 RID: 5970 RVA: 0x00049351 File Offset: 0x00047551
		protected override bool ReleaseHandle()
		{
			return UnsafeNativeMethods.HeapFree(HeapAllocHandle.ProcessHeap, 0U, this.handle);
		}

		// Token: 0x04001700 RID: 5888
		private static readonly IntPtr ProcessHeap = UnsafeNativeMethods.GetProcessHeap();
	}
}
