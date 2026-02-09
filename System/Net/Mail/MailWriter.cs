using System;
using System.Collections.Specialized;
using System.IO;
using System.Net.Mime;

namespace System.Net.Mail
{
	// Token: 0x02000271 RID: 625
	internal class MailWriter : BaseWriter
	{
		// Token: 0x0600177A RID: 6010 RVA: 0x00077B70 File Offset: 0x00075D70
		internal MailWriter(Stream stream) : base(stream, true)
		{
		}

		// Token: 0x0600177B RID: 6011 RVA: 0x00077B7C File Offset: 0x00075D7C
		internal override void WriteHeaders(NameValueCollection headers, bool allowUnicode)
		{
			if (headers == null)
			{
				throw new ArgumentNullException("headers");
			}
			foreach (object obj in headers)
			{
				string name = (string)obj;
				string[] values = headers.GetValues(name);
				foreach (string value in values)
				{
					base.WriteHeader(name, value, allowUnicode);
				}
			}
		}

		// Token: 0x0600177C RID: 6012 RVA: 0x00077C08 File Offset: 0x00075E08
		internal override void Close()
		{
			this.bufferBuilder.Append(BaseWriter.CRLF);
			base.Flush(null);
			this.stream.Close();
		}

		// Token: 0x0600177D RID: 6013 RVA: 0x00077C2C File Offset: 0x00075E2C
		protected override void OnClose(object sender, EventArgs args)
		{
			this.contentStream.Flush();
			this.contentStream = null;
		}
	}
}
