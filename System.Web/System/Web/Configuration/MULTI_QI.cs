using System;
using System.Runtime.InteropServices;

namespace System.Web.Configuration
{
	// Token: 0x02000718 RID: 1816
	[StructLayout(LayoutKind.Sequential, Pack = 4)]
	internal struct MULTI_QI : IDisposable
	{
		// Token: 0x0600578C RID: 22412 RVA: 0x00132C15 File Offset: 0x00130E15
		internal MULTI_QI(IntPtr pid)
		{
			this.piid = pid;
			this.pItf = IntPtr.Zero;
			this.hr = 0;
		}

		// Token: 0x0600578D RID: 22413 RVA: 0x00132C30 File Offset: 0x00130E30
		void IDisposable.Dispose()
		{
			if (this.pItf != IntPtr.Zero)
			{
				Marshal.Release(this.pItf);
				this.pItf = IntPtr.Zero;
			}
			if (this.piid != IntPtr.Zero)
			{
				Marshal.FreeCoTaskMem(this.piid);
				this.piid = IntPtr.Zero;
			}
			GC.SuppressFinalize(this);
		}

		// Token: 0x04002E88 RID: 11912
		internal IntPtr piid;

		// Token: 0x04002E89 RID: 11913
		internal IntPtr pItf;

		// Token: 0x04002E8A RID: 11914
		internal int hr;
	}
}
