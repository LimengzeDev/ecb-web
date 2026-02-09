using System;
using System.Runtime.InteropServices;

namespace System.Web.Configuration
{
	// Token: 0x020006BE RID: 1726
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4)]
	internal class COAUTHINFO : IDisposable
	{
		// Token: 0x0600534D RID: 21325 RVA: 0x00124A6F File Offset: 0x00122C6F
		internal COAUTHINFO(RpcAuthent authent, RpcAuthor author, string serverprinc, RpcLevel level, RpcImpers impers, IntPtr ciptr)
		{
			this.authnsvc = authent;
			this.authzsvc = author;
			this.serverprincname = serverprinc;
			this.authnlevel = level;
			this.impersonationlevel = impers;
			this.authidentitydata = ciptr;
		}

		// Token: 0x0600534E RID: 21326 RVA: 0x00124AA4 File Offset: 0x00122CA4
		void IDisposable.Dispose()
		{
			this.authidentitydata = IntPtr.Zero;
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600534F RID: 21327 RVA: 0x00124AB8 File Offset: 0x00122CB8
		~COAUTHINFO()
		{
		}

		// Token: 0x04002BCF RID: 11215
		internal RpcAuthent authnsvc;

		// Token: 0x04002BD0 RID: 11216
		internal RpcAuthor authzsvc;

		// Token: 0x04002BD1 RID: 11217
		[MarshalAs(UnmanagedType.LPWStr)]
		internal string serverprincname;

		// Token: 0x04002BD2 RID: 11218
		internal RpcLevel authnlevel;

		// Token: 0x04002BD3 RID: 11219
		internal RpcImpers impersonationlevel;

		// Token: 0x04002BD4 RID: 11220
		internal IntPtr authidentitydata;

		// Token: 0x04002BD5 RID: 11221
		internal int capabilities;
	}
}
