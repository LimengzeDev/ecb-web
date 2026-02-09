using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net.Http.Handlers
{
	// Token: 0x0200001C RID: 28
	public class ProgressMessageHandler : DelegatingHandler
	{
		// Token: 0x060000AD RID: 173 RVA: 0x00004902 File Offset: 0x00002B02
		public ProgressMessageHandler()
		{
		}

		// Token: 0x060000AE RID: 174 RVA: 0x0000490A File Offset: 0x00002B0A
		public ProgressMessageHandler(HttpMessageHandler innerHandler) : base(innerHandler)
		{
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x060000AF RID: 175 RVA: 0x00004914 File Offset: 0x00002B14
		// (remove) Token: 0x060000B0 RID: 176 RVA: 0x0000494C File Offset: 0x00002B4C
		public event EventHandler<HttpProgressEventArgs> HttpSendProgress;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x060000B1 RID: 177 RVA: 0x00004984 File Offset: 0x00002B84
		// (remove) Token: 0x060000B2 RID: 178 RVA: 0x000049BC File Offset: 0x00002BBC
		public event EventHandler<HttpProgressEventArgs> HttpReceiveProgress;

		// Token: 0x060000B3 RID: 179 RVA: 0x00004A10 File Offset: 0x00002C10
		protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			this.AddRequestProgress(request);
			return base.SendAsync(request, cancellationToken).Then((HttpResponseMessage response) => this.AddResponseProgress(request, response), default(CancellationToken), false);
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00004A65 File Offset: 0x00002C65
		protected internal virtual void OnHttpRequestProgress(HttpRequestMessage request, HttpProgressEventArgs e)
		{
			if (this.HttpSendProgress != null)
			{
				this.HttpSendProgress(request, e);
			}
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00004A7C File Offset: 0x00002C7C
		protected internal virtual void OnHttpResponseProgress(HttpRequestMessage request, HttpProgressEventArgs e)
		{
			if (this.HttpReceiveProgress != null)
			{
				this.HttpReceiveProgress(request, e);
			}
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00004A94 File Offset: 0x00002C94
		private void AddRequestProgress(HttpRequestMessage request)
		{
			if (this.HttpSendProgress != null && request != null && request.Content != null)
			{
				HttpContent content = new ProgressContent(request.Content, this, request);
				request.Content = content;
			}
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00004B30 File Offset: 0x00002D30
		private Task<HttpResponseMessage> AddResponseProgress(HttpRequestMessage request, HttpResponseMessage response)
		{
			Task<HttpResponseMessage> result;
			if (this.HttpReceiveProgress != null && response != null && response.Content != null)
			{
				bool runSynchronously = true;
				result = response.Content.ReadAsStreamAsync().Then(delegate(Stream stream)
				{
					ProgressStream content = new ProgressStream(stream, this, request, response);
					HttpContent httpContent = new StreamContent(content);
					response.Content.Headers.CopyTo(httpContent.Headers);
					response.Content = httpContent;
					return response;
				}, default(CancellationToken), runSynchronously);
			}
			else
			{
				result = TaskHelpers.FromResult<HttpResponseMessage>(response);
			}
			return result;
		}
	}
}
