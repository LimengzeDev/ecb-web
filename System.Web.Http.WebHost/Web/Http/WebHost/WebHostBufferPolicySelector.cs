using System;
using System.Net.Http;
using System.Web.Http.Hosting;

namespace System.Web.Http.WebHost
{
	// Token: 0x02000010 RID: 16
	public class WebHostBufferPolicySelector : IHostBufferPolicySelector
	{
		// Token: 0x0600006F RID: 111 RVA: 0x00003F5B File Offset: 0x0000215B
		public virtual bool UseBufferedInputStream(object hostContext)
		{
			if (hostContext == null)
			{
				throw Error.ArgumentNull("hostContext");
			}
			return true;
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00003F6C File Offset: 0x0000216C
		public virtual bool UseBufferedOutputStream(HttpResponseMessage response)
		{
			if (response == null)
			{
				throw Error.ArgumentNull("response");
			}
			HttpContent content = response.Content;
			if (content != null)
			{
				long? contentLength = content.Headers.ContentLength;
				return (contentLength == null || contentLength.Value < 0L) && !(content is StreamContent) && !(content is PushStreamContent);
			}
			return false;
		}
	}
}
