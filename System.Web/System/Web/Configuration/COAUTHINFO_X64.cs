using System;
using System.Runtime.InteropServices;

namespace System.Web.Configuration
{
	// Token: 0x020006BF RID: 1727
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4)]
	internal class COAUTHINFO_X64 : IDisposable
	{
		// Token: 0x06005350 RID: 21328 RVA: 0x00124AE0 File Offset: 0x00122CE0
		internal COAUTHINFO_X64(RpcAuthent authent, RpcAuthor author, string serverprinc, RpcLevel level, RpcImpers impers, IntPtr ciptr)
		{
			this.authnsvc = authent;
			this.authzsvc = author;
			this.serverprincname = serverprinc;
			this.authnlevel = level;
			this.impersonationlevel = impers;
			this.authidentitydata = ciptr;
		}

		// Token: 0x06005351 RID: 21329 RVA: 0x00124B15 File Offset: 0x00122D15
		void IDisposable.Dispose()
		{
			this.authidentitydata = IntPtr.Zero;
			GC.SuppressFinalize(this);
		}

		// Token: 0x06005352 RID: 21330 RVA: 0x00124B28 File Offset: 0x00122D28
		~COAUTHINFO_X64()
		{
		}

		// Token: 0x04002BD6 RID: 11222
		internal RpcAuthent authnsvc;

		// Token: 0x04002BD7 RID: 11223
		internal RpcAuthor authzsvc;

		// Token: 0x04002BD8 RID: 11224
		[MarshalAs(UnmanagedType.LPWStr)]
		internal string serverprincname;

		// Token: 0x04002BD9 RID: 11225
		internal RpcLevel authnlevel;

		// Token: 0x04002BDA RID: 11226
		internal RpcImpers impersonationlevel;

		// Token: 0x04002BDB RID: 11227
		internal IntPtr authidentitydata;

		// Token: 0x04002BDC RID: 11228
		internal int capabilities;

		// Token: 0x04002BDD RID: 11229
		internal int padding;
	}
}
