using System;

namespace System.Net
{
	// Token: 0x02000138 RID: 312
	internal class HttpRequestCreator : IWebRequestCreate
	{
		// Token: 0x06000B48 RID: 2888 RVA: 0x0003DE44 File Offset: 0x0003C044
		public WebRequest Create(Uri Uri)
		{
			return new HttpWebRequest(Uri, null);
		}
	}
}
