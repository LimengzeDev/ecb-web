using System;
using System.Runtime.InteropServices;

namespace System.Web.Configuration
{
	// Token: 0x020006C9 RID: 1737
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4)]
	internal class COSERVERINFO : IDisposable
	{
		// Token: 0x060053D6 RID: 21462 RVA: 0x00126740 File Offset: 0x00124940
		internal COSERVERINFO(string srvname, IntPtr authinf)
		{
			this.servername = srvname;
			this.authinfo = authinf;
		}

		// Token: 0x060053D7 RID: 21463 RVA: 0x00126756 File Offset: 0x00124956
		void IDisposable.Dispose()
		{
			this.authinfo = IntPtr.Zero;
			GC.SuppressFinalize(this);
		}

		// Token: 0x060053D8 RID: 21464 RVA: 0x0012676C File Offset: 0x0012496C
		~COSERVERINFO()
		{
		}

		// Token: 0x04002C14 RID: 11284
		internal int reserved1;

		// Token: 0x04002C15 RID: 11285
		[MarshalAs(UnmanagedType.LPWStr)]
		internal string servername;

		// Token: 0x04002C16 RID: 11286
		internal IntPtr authinfo;

		// Token: 0x04002C17 RID: 11287
		internal int reserved2;
	}
}
