using System;
using System.Collections.Specialized;
using System.IO;
using System.Text;

namespace System.Net.Mime
{
	// Token: 0x0200024D RID: 589
	internal class MimeWriter : BaseWriter
	{
		// Token: 0x0600164D RID: 5709 RVA: 0x0007398A File Offset: 0x00071B8A
		internal MimeWriter(Stream stream, string boundary) : base(stream, false)
		{
			if (boundary == null)
			{
				throw new ArgumentNullException("boundary");
			}
			this.boundaryBytes = Encoding.ASCII.GetBytes(boundary);
		}

		// Token: 0x0600164E RID: 5710 RVA: 0x000739BC File Offset: 0x00071BBC
		internal override void WriteHeaders(NameValueCollection headers, bool allowUnicode)
		{
			if (headers == null)
			{
				throw new ArgumentNullException("headers");
			}
			foreach (object obj in headers)
			{
				string name = (string)obj;
				base.WriteHeader(name, headers[name], allowUnicode);
			}
		}

		// Token: 0x0600164F RID: 5711 RVA: 0x00073A28 File Offset: 0x00071C28
		internal IAsyncResult BeginClose(AsyncCallback callback, object state)
		{
			MultiAsyncResult multiAsyncResult = new MultiAsyncResult(this, callback, state);
			this.Close(multiAsyncResult);
			multiAsyncResult.CompleteSequence();
			return multiAsyncResult;
		}

		// Token: 0x06001650 RID: 5712 RVA: 0x00073A4C File Offset: 0x00071C4C
		internal void EndClose(IAsyncResult result)
		{
			MultiAsyncResult.End(result);
			this.stream.Close();
		}

		// Token: 0x06001651 RID: 5713 RVA: 0x00073A60 File Offset: 0x00071C60
		internal override void Close()
		{
			this.Close(null);
			this.stream.Close();
		}

		// Token: 0x06001652 RID: 5714 RVA: 0x00073A74 File Offset: 0x00071C74
		private void Close(MultiAsyncResult multiResult)
		{
			this.bufferBuilder.Append(BaseWriter.CRLF);
			this.bufferBuilder.Append(MimeWriter.DASHDASH);
			this.bufferBuilder.Append(this.boundaryBytes);
			this.bufferBuilder.Append(MimeWriter.DASHDASH);
			this.bufferBuilder.Append(BaseWriter.CRLF);
			base.Flush(multiResult);
		}

		// Token: 0x06001653 RID: 5715 RVA: 0x00073AD9 File Offset: 0x00071CD9
		protected override void OnClose(object sender, EventArgs args)
		{
			if (this.contentStream != sender)
			{
				return;
			}
			this.contentStream.Flush();
			this.contentStream = null;
			this.writeBoundary = true;
			this.isInContent = false;
		}

		// Token: 0x06001654 RID: 5716 RVA: 0x00073B08 File Offset: 0x00071D08
		protected override void CheckBoundary()
		{
			if (this.writeBoundary)
			{
				this.bufferBuilder.Append(BaseWriter.CRLF);
				this.bufferBuilder.Append(MimeWriter.DASHDASH);
				this.bufferBuilder.Append(this.boundaryBytes);
				this.bufferBuilder.Append(BaseWriter.CRLF);
				this.writeBoundary = false;
			}
		}

		// Token: 0x0400171F RID: 5919
		private static byte[] DASHDASH = new byte[]
		{
			45,
			45
		};

		// Token: 0x04001720 RID: 5920
		private byte[] boundaryBytes;

		// Token: 0x04001721 RID: 5921
		private bool writeBoundary = true;
	}
}
