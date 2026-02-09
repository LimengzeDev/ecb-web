using System;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net.Http
{
	// Token: 0x0200000A RID: 10
	public abstract class DelegatingHandler : HttpMessageHandler
	{
		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000067 RID: 103 RVA: 0x0000345A File Offset: 0x0000165A
		// (set) Token: 0x06000068 RID: 104 RVA: 0x00003462 File Offset: 0x00001662
		public HttpMessageHandler InnerHandler
		{
			get
			{
				return this.innerHandler;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.CheckDisposedOrStarted();
				if (Logging.On)
				{
					Logging.Associate(Logging.Http, this, value);
				}
				this.innerHandler = value;
			}
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00003492 File Offset: 0x00001692
		protected DelegatingHandler()
		{
		}

		// Token: 0x0600006A RID: 106 RVA: 0x0000349A File Offset: 0x0000169A
		protected DelegatingHandler(HttpMessageHandler innerHandler)
		{
			this.InnerHandler = innerHandler;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x000034A9 File Offset: 0x000016A9
		protected internal override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request", SR.net_http_handler_norequest);
			}
			this.SetOperationStarted();
			return this.innerHandler.SendAsync(request, cancellationToken);
		}

		// Token: 0x0600006C RID: 108 RVA: 0x000034D1 File Offset: 0x000016D1
		protected override void Dispose(bool disposing)
		{
			if (disposing && !this.disposed)
			{
				this.disposed = true;
				if (this.innerHandler != null)
				{
					this.innerHandler.Dispose();
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00003503 File Offset: 0x00001703
		private void CheckDisposed()
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00003520 File Offset: 0x00001720
		private void CheckDisposedOrStarted()
		{
			this.CheckDisposed();
			if (this.operationStarted)
			{
				throw new InvalidOperationException(SR.net_http_operation_started);
			}
		}

		// Token: 0x0600006F RID: 111 RVA: 0x0000353D File Offset: 0x0000173D
		private void SetOperationStarted()
		{
			this.CheckDisposed();
			if (this.innerHandler == null)
			{
				throw new InvalidOperationException(SR.net_http_handler_not_assigned);
			}
			if (!this.operationStarted)
			{
				this.operationStarted = true;
			}
		}

		// Token: 0x04000015 RID: 21
		private HttpMessageHandler innerHandler;

		// Token: 0x04000016 RID: 22
		private volatile bool operationStarted;

		// Token: 0x04000017 RID: 23
		private volatile bool disposed;
	}
}
