using System;
using System.Runtime.InteropServices;

namespace System.Web.Configuration
{
	// Token: 0x02000719 RID: 1817
	[StructLayout(LayoutKind.Sequential, Pack = 4)]
	internal struct MULTI_QI_X64 : IDisposable
	{
		// Token: 0x0600578E RID: 22414 RVA: 0x00132C9E File Offset: 0x00130E9E
		internal MULTI_QI_X64(IntPtr pid)
		{
			this.piid = pid;
			this.pItf = IntPtr.Zero;
			this.hr = 0;
			this.padding = 0;
		}

		// Token: 0x0600578F RID: 22415 RVA: 0x00132CC0 File Offset: 0x00130EC0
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

		// Token: 0x04002E8B RID: 11915
		internal IntPtr piid;

		// Token: 0x04002E8C RID: 11916
		internal IntPtr pItf;

		// Token: 0x04002E8D RID: 11917
		internal int hr;

		// Token: 0x04002E8E RID: 11918
		internal int padding;
	}
}
