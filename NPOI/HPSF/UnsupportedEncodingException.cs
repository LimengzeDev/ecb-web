using System;
using System.IO;

namespace NPOI.HPSF
{
	// Token: 0x0200001A RID: 26
	public class UnsupportedEncodingException : IOException
	{
		// Token: 0x06000091 RID: 145 RVA: 0x00003F4D File Offset: 0x0000214D
		public UnsupportedEncodingException()
		{
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00003F55 File Offset: 0x00002155
		public UnsupportedEncodingException(string s) : base(s)
		{
		}
	}
}
