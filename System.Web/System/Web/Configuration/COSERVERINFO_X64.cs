using System;
using System.Runtime.InteropServices;

namespace System.Web.Configuration
{
	// Token: 0x020006CA RID: 1738
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4)]
	internal class COSERVERINFO_X64 : IDisposable
	{
		// Token: 0x060053D9 RID: 21465 RVA: 0x00126794 File Offset: 0x00124994
		internal COSERVERINFO_X64(string srvname, IntPtr authinf)
		{
			this.servername = srvname;
			this.authinfo = authinf;
		}

		// Token: 0x060053DA RID: 21466 RVA: 0x001267AA File Offset: 0x001249AA
		void IDisposable.Dispose()
		{
			this.authinfo = IntPtr.Zero;
			GC.SuppressFinalize(this);
		}

		// Token: 0x060053DB RID: 21467 RVA: 0x001267C0 File Offset: 0x001249C0
		~COSERVERINFO_X64()
		{
		}

		// Token: 0x04002C18 RID: 11288
		internal int reserved1;

		// Token: 0x04002C19 RID: 11289
		internal int padding1;

		// Token: 0x04002C1A RID: 11290
		[MarshalAs(UnmanagedType.LPWStr)]
		internal string servername;

		// Token: 0x04002C1B RID: 11291
		internal IntPtr authinfo;

		// Token: 0x04002C1C RID: 11292
		internal int reserved2;

		// Token: 0x04002C1D RID: 11293
		internal int padding2;
	}
}
