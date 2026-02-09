using System;
using System.IO;

namespace zlib
{
	// Token: 0x0200001D RID: 29
	internal class ZStreamException : IOException
	{
		// Token: 0x0600011C RID: 284 RVA: 0x00007D9A File Offset: 0x00006D9A
		public ZStreamException()
		{
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00007DA2 File Offset: 0x00006DA2
		public ZStreamException(string s) : base(s)
		{
		}
	}
}
