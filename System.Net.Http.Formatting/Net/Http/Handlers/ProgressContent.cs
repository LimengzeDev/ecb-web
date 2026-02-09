using System;
using System.IO;
using System.Threading.Tasks;

namespace System.Net.Http.Handlers
{
	// Token: 0x0200001B RID: 27
	internal class ProgressContent : HttpContent
	{
		// Token: 0x060000A9 RID: 169 RVA: 0x00004853 File Offset: 0x00002A53
		public ProgressContent(HttpContent innerContent, ProgressMessageHandler handler, HttpRequestMessage request)
		{
			this._innerContent = innerContent;
			this._handler = handler;
			this._request = request;
			innerContent.Headers.CopyTo(base.Headers);
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00004884 File Offset: 0x00002A84
		protected override Task SerializeToStreamAsync(Stream stream, TransportContext context)
		{
			HttpResponseMessage response = null;
			ProgressStream stream2 = new ProgressStream(stream, this._handler, this._request, response);
			return this._innerContent.CopyToAsync(stream2);
		}

		// Token: 0x060000AB RID: 171 RVA: 0x000048B4 File Offset: 0x00002AB4
		protected override bool TryComputeLength(out long length)
		{
			long? contentLength = this._innerContent.Headers.ContentLength;
			if (contentLength != null)
			{
				length = contentLength.Value;
				return true;
			}
			length = -1L;
			return false;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x000048EB File Offset: 0x00002AEB
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
			if (disposing)
			{
				this._innerContent.Dispose();
			}
		}

		// Token: 0x04000023 RID: 35
		private readonly HttpContent _innerContent;

		// Token: 0x04000024 RID: 36
		private readonly ProgressMessageHandler _handler;

		// Token: 0x04000025 RID: 37
		private readonly HttpRequestMessage _request;
	}
}
