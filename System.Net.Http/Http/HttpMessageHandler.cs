using System;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net.Http
{
	// Token: 0x02000009 RID: 9
	public abstract class HttpMessageHandler : IDisposable
	{
		// Token: 0x06000063 RID: 99 RVA: 0x00003411 File Offset: 0x00001611
		protected HttpMessageHandler()
		{
			if (Logging.On)
			{
				Logging.Enter(Logging.Http, this, ".ctor", null);
			}
			if (Logging.On)
			{
				Logging.Exit(Logging.Http, this, ".ctor", null);
			}
		}

		// Token: 0x06000064 RID: 100
		protected internal abstract Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken);

		// Token: 0x06000065 RID: 101 RVA: 0x00003449 File Offset: 0x00001649
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x06000066 RID: 102 RVA: 0x0000344B File Offset: 0x0000164B
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}
	}
}
