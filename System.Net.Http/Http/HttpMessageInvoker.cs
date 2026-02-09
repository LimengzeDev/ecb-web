using System;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net.Http
{
	// Token: 0x02000039 RID: 57
	public class HttpMessageInvoker : IDisposable
	{
		// Token: 0x0600031B RID: 795 RVA: 0x0000C76E File Offset: 0x0000A96E
		public HttpMessageInvoker(HttpMessageHandler handler) : this(handler, true)
		{
		}

		// Token: 0x0600031C RID: 796 RVA: 0x0000C778 File Offset: 0x0000A978
		public HttpMessageInvoker(HttpMessageHandler handler, bool disposeHandler)
		{
			if (Logging.On)
			{
				Logging.Enter(Logging.Http, this, ".ctor", handler);
			}
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			if (Logging.On)
			{
				Logging.Associate(Logging.Http, this, handler);
			}
			this.handler = handler;
			this.disposeHandler = disposeHandler;
			if (Logging.On)
			{
				Logging.Exit(Logging.Http, this, ".ctor", null);
			}
		}

		// Token: 0x0600031D RID: 797 RVA: 0x0000C7EC File Offset: 0x0000A9EC
		public virtual Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			this.CheckDisposed();
			if (Logging.On)
			{
				Logging.Enter(Logging.Http, this, "SendAsync", Logging.GetObjectLogHash(request) + ": " + request);
			}
			Task<HttpResponseMessage> task = this.handler.SendAsync(request, cancellationToken);
			if (Logging.On)
			{
				Logging.Exit(Logging.Http, this, "SendAsync", task);
			}
			return task;
		}

		// Token: 0x0600031E RID: 798 RVA: 0x0000C85C File Offset: 0x0000AA5C
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600031F RID: 799 RVA: 0x0000C86B File Offset: 0x0000AA6B
		protected virtual void Dispose(bool disposing)
		{
			if (disposing && !this.disposed)
			{
				this.disposed = true;
				if (this.disposeHandler)
				{
					this.handler.Dispose();
				}
			}
		}

		// Token: 0x06000320 RID: 800 RVA: 0x0000C896 File Offset: 0x0000AA96
		private void CheckDisposed()
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
		}

		// Token: 0x040000D8 RID: 216
		private volatile bool disposed;

		// Token: 0x040000D9 RID: 217
		private bool disposeHandler;

		// Token: 0x040000DA RID: 218
		private HttpMessageHandler handler;
	}
}
