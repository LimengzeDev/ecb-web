using System;
using System.IO;
using System.Net.Http.Headers;
using System.Web.Http;

namespace System.Net.Http
{
	// Token: 0x02000067 RID: 103
	public class MultipartMemoryStreamProvider : MultipartStreamProvider
	{
		// Token: 0x06000309 RID: 777 RVA: 0x0000DE6E File Offset: 0x0000C06E
		public override Stream GetStream(HttpContent parent, HttpContentHeaders headers)
		{
			if (parent == null)
			{
				throw Error.ArgumentNull("parent");
			}
			if (headers == null)
			{
				throw Error.ArgumentNull("headers");
			}
			return new MemoryStream();
		}
	}
}
