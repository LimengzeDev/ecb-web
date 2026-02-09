using System;
using System.Net.Http;

namespace System.Web.Http.Hosting
{
	// Token: 0x02000023 RID: 35
	public interface IHostBufferPolicySelector
	{
		// Token: 0x060000B3 RID: 179
		bool UseBufferedInputStream(object hostContext);

		// Token: 0x060000B4 RID: 180
		bool UseBufferedOutputStream(HttpResponseMessage response);
	}
}
