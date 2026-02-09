using System;

namespace System.Net
{
	// Token: 0x020000F0 RID: 240
	internal class FtpWebRequestCreator : IWebRequestCreate
	{
		// Token: 0x06000862 RID: 2146 RVA: 0x0002F1F5 File Offset: 0x0002D3F5
		internal FtpWebRequestCreator()
		{
		}

		// Token: 0x06000863 RID: 2147 RVA: 0x0002F1FD File Offset: 0x0002D3FD
		public WebRequest Create(Uri uri)
		{
			return new FtpWebRequest(uri);
		}
	}
}
