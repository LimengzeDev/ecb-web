using System;
using System.Runtime.InteropServices;

namespace Ionic.Zlib
{
	// Token: 0x0200004F RID: 79
	[Guid("ebc25cf6-9120-4283-b972-0e5520d0000E")]
	public class ZlibException : Exception
	{
		// Token: 0x060003E2 RID: 994 RVA: 0x0001C000 File Offset: 0x0001A200
		public ZlibException()
		{
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x0001C00C File Offset: 0x0001A20C
		public ZlibException(string s) : base(s)
		{
		}
	}
}
