using System;
using System.IO;
using System.Net.Http.Internal;

namespace System.Net.Http.Handlers
{
	// Token: 0x0200001D RID: 29
	internal class ProgressStream : DelegatingStream
	{
		// Token: 0x060000B8 RID: 184 RVA: 0x00004BBC File Offset: 0x00002DBC
		public ProgressStream(Stream innerStream, ProgressMessageHandler handler, HttpRequestMessage request, HttpResponseMessage response) : base(innerStream)
		{
			if (request.Content != null)
			{
				this._totalBytesToSend = request.Content.Headers.ContentLength;
			}
			if (response != null && response.Content != null)
			{
				this._totalBytesToReceive = response.Content.Headers.ContentLength;
			}
			this._handler = handler;
			this._request = request;
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00004C20 File Offset: 0x00002E20
		public override int Read(byte[] buffer, int offset, int count)
		{
			int num = base.InnerStream.Read(buffer, offset, count);
			this.ReportBytesReceived(num, null);
			return num;
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00004C48 File Offset: 0x00002E48
		public override int ReadByte()
		{
			int num = base.InnerStream.ReadByte();
			this.ReportBytesReceived((num == -1) ? 0 : 1, null);
			return num;
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00004C71 File Offset: 0x00002E71
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return base.InnerStream.BeginRead(buffer, offset, count, callback, state);
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00004C88 File Offset: 0x00002E88
		public override int EndRead(IAsyncResult asyncResult)
		{
			int num = base.InnerStream.EndRead(asyncResult);
			this.ReportBytesReceived(num, asyncResult.AsyncState);
			return num;
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00004CB0 File Offset: 0x00002EB0
		public override void Write(byte[] buffer, int offset, int count)
		{
			base.InnerStream.Write(buffer, offset, count);
			this.ReportBytesSent(count, null);
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00004CC8 File Offset: 0x00002EC8
		public override void WriteByte(byte value)
		{
			base.InnerStream.WriteByte(value);
			this.ReportBytesSent(1, null);
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00004CDE File Offset: 0x00002EDE
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return new ProgressWriteAsyncResult(base.InnerStream, this, buffer, offset, count, callback, state);
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00004CF3 File Offset: 0x00002EF3
		public override void EndWrite(IAsyncResult asyncResult)
		{
			ProgressWriteAsyncResult.End(asyncResult);
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00004CFC File Offset: 0x00002EFC
		internal void ReportBytesSent(int bytesSent, object userState)
		{
			if (bytesSent > 0)
			{
				this._bytesSent += bytesSent;
				int progressPercentage = 0;
				if (this._totalBytesToSend != null && this._totalBytesToSend != 0L)
				{
					progressPercentage = (int)(100L * (long)this._bytesSent / this._totalBytesToSend).Value;
				}
				this._handler.OnHttpRequestProgress(this._request, new HttpProgressEventArgs(progressPercentage, userState, this._bytesSent, this._totalBytesToSend));
			}
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00004DB4 File Offset: 0x00002FB4
		private void ReportBytesReceived(int bytesReceived, object userState)
		{
			if (bytesReceived > 0)
			{
				this._bytesReceived += bytesReceived;
				int progressPercentage = 0;
				if (this._totalBytesToReceive != null && this._totalBytesToReceive != 0L)
				{
					progressPercentage = (int)(100L * (long)this._bytesReceived / this._totalBytesToReceive).Value;
				}
				this._handler.OnHttpResponseProgress(this._request, new HttpProgressEventArgs(progressPercentage, userState, this._bytesReceived, this._totalBytesToReceive));
			}
		}

		// Token: 0x04000028 RID: 40
		private readonly ProgressMessageHandler _handler;

		// Token: 0x04000029 RID: 41
		private readonly HttpRequestMessage _request;

		// Token: 0x0400002A RID: 42
		private int _bytesReceived;

		// Token: 0x0400002B RID: 43
		private long? _totalBytesToReceive;

		// Token: 0x0400002C RID: 44
		private int _bytesSent;

		// Token: 0x0400002D RID: 45
		private long? _totalBytesToSend;
	}
}
