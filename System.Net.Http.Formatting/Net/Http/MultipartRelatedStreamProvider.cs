using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Web.Http;

namespace System.Net.Http
{
	// Token: 0x02000013 RID: 19
	public class MultipartRelatedStreamProvider : MultipartStreamProvider
	{
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00004207 File Offset: 0x00002407
		public HttpContent RootContent
		{
			get
			{
				if (this._rootContent == null)
				{
					this._rootContent = MultipartRelatedStreamProvider.FindRootContent(this._parent, base.Contents);
				}
				return this._rootContent;
			}
		}

		// Token: 0x06000076 RID: 118 RVA: 0x0000422E File Offset: 0x0000242E
		public override Stream GetStream(HttpContent parent, HttpContentHeaders headers)
		{
			if (parent == null)
			{
				throw Error.ArgumentNull("parent");
			}
			if (headers == null)
			{
				throw Error.ArgumentNull("headers");
			}
			if (this._parent == null)
			{
				this._parent = parent;
			}
			return new MemoryStream();
		}

		// Token: 0x06000077 RID: 119 RVA: 0x000042A4 File Offset: 0x000024A4
		private static HttpContent FindRootContent(HttpContent parent, IEnumerable<HttpContent> children)
		{
			NameValueHeaderValue nameValueHeaderValue = MultipartRelatedStreamProvider.FindMultipartRelatedParameter(parent, "Start");
			if (nameValueHeaderValue == null)
			{
				return children.FirstOrDefault<HttpContent>();
			}
			string startValue = FormattingUtilities.UnquoteToken(nameValueHeaderValue.Value);
			return children.FirstOrDefault(delegate(HttpContent content)
			{
				IEnumerable<string> source;
				return content.Headers.TryGetValues("Content-ID", out source) && string.Equals(FormattingUtilities.UnquoteToken(source.ElementAt(0)), startValue, StringComparison.OrdinalIgnoreCase);
			});
		}

		// Token: 0x06000078 RID: 120 RVA: 0x0000430C File Offset: 0x0000250C
		private static NameValueHeaderValue FindMultipartRelatedParameter(HttpContent content, string parameterName)
		{
			if (content == null)
			{
				return null;
			}
			MediaTypeHeaderValue contentType = content.Headers.ContentType;
			if (contentType == null || !content.IsMimeMultipartContent("related"))
			{
				return null;
			}
			return contentType.Parameters.FirstOrDefault((NameValueHeaderValue nvp) => string.Equals(nvp.Name, parameterName, StringComparison.OrdinalIgnoreCase));
		}

		// Token: 0x04000017 RID: 23
		private const string RelatedSubType = "related";

		// Token: 0x04000018 RID: 24
		private const string ContentID = "Content-ID";

		// Token: 0x04000019 RID: 25
		private const string StartParameter = "Start";

		// Token: 0x0400001A RID: 26
		private HttpContent _rootContent;

		// Token: 0x0400001B RID: 27
		private HttpContent _parent;
	}
}
