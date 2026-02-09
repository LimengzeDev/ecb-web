using System;
using System.Data.Common;

namespace System.Data.SqlClient
{
	// Token: 0x02000201 RID: 513
	internal sealed class InOutOfProcHelper
	{
		// Token: 0x06001FB5 RID: 8117 RVA: 0x000DBF80 File Offset: 0x000DB380
		private InOutOfProcHelper()
		{
			IntPtr moduleHandle = SafeNativeMethods.GetModuleHandle(null);
			if (IntPtr.Zero != moduleHandle)
			{
				if (IntPtr.Zero != SafeNativeMethods.GetProcAddress(moduleHandle, "_______SQL______Process______Available@0"))
				{
					this._inProc = true;
					return;
				}
				if (IntPtr.Zero != SafeNativeMethods.GetProcAddress(moduleHandle, "______SQL______Process______Available"))
				{
					this._inProc = true;
				}
			}
		}

		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x06001FB6 RID: 8118 RVA: 0x000DBFE4 File Offset: 0x000DB3E4
		internal static bool InProc
		{
			get
			{
				return InOutOfProcHelper.SingletonInstance._inProc;
			}
		}

		// Token: 0x040011EF RID: 4591
		private static readonly InOutOfProcHelper SingletonInstance = new InOutOfProcHelper();

		// Token: 0x040011F0 RID: 4592
		private bool _inProc;
	}
}
