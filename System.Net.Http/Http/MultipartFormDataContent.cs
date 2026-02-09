using System;
using System.Net.Http.Headers;

namespace System.Net.Http
{
	// Token: 0x02000049 RID: 73
	public class MultipartFormDataContent : MultipartContent
	{
		// Token: 0x0600040B RID: 1035 RVA: 0x00010355 File Offset: 0x0000E555
		public MultipartFormDataContent() : base("form-data")
		{
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x00010362 File Offset: 0x0000E562
		public MultipartFormDataContent(string boundary) : base("form-data", boundary)
		{
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x00010370 File Offset: 0x0000E570
		public override void Add(HttpContent content)
		{
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			if (content.Headers.ContentDisposition == null)
			{
				content.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data");
			}
			base.Add(content);
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x000103A9 File Offset: 0x0000E5A9
		public void Add(HttpContent content, string name)
		{
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			if (string.IsNullOrWhiteSpace(name))
			{
				throw new ArgumentException(SR.net_http_argument_empty_string, "name");
			}
			this.AddInternal(content, name, null);
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x000103DC File Offset: 0x0000E5DC
		public void Add(HttpContent content, string name, string fileName)
		{
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			if (string.IsNullOrWhiteSpace(name))
			{
				throw new ArgumentException(SR.net_http_argument_empty_string, "name");
			}
			if (string.IsNullOrWhiteSpace(fileName))
			{
				throw new ArgumentException(SR.net_http_argument_empty_string, "fileName");
			}
			this.AddInternal(content, name, fileName);
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x00010430 File Offset: 0x0000E630
		private void AddInternal(HttpContent content, string name, string fileName)
		{
			if (content.Headers.ContentDisposition == null)
			{
				ContentDispositionHeaderValue contentDispositionHeaderValue = new ContentDispositionHeaderValue("form-data");
				contentDispositionHeaderValue.Name = name;
				contentDispositionHeaderValue.FileName = fileName;
				contentDispositionHeaderValue.FileNameStar = fileName;
				content.Headers.ContentDisposition = contentDispositionHeaderValue;
			}
			base.Add(content);
		}

		// Token: 0x04000138 RID: 312
		private const string formData = "form-data";
	}
}
