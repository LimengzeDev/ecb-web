using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;

namespace System.Net.Http
{
	// Token: 0x02000011 RID: 17
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class HttpContentFormDataExtensions
	{
		// Token: 0x0600006E RID: 110 RVA: 0x00004138 File Offset: 0x00002338
		public static bool IsFormData(this HttpContent content)
		{
			if (content == null)
			{
				throw Error.ArgumentNull("content");
			}
			MediaTypeHeaderValue contentType = content.Headers.ContentType;
			return contentType != null && string.Equals("application/x-www-form-urlencoded", contentType.MediaType, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00004184 File Offset: 0x00002384
		public static Task<NameValueCollection> ReadAsFormDataAsync(this HttpContent content)
		{
			if (content == null)
			{
				throw Error.ArgumentNull("content");
			}
			MediaTypeFormatter[] formatters = new MediaTypeFormatter[]
			{
				new FormUrlEncodedMediaTypeFormatter()
			};
			bool runSynchronously = true;
			return content.ReadAsAsync(formatters).Then(delegate(FormDataCollection formdata)
			{
				if (formdata == null)
				{
					return null;
				}
				return formdata.ReadAsNameValueCollection();
			}, default(CancellationToken), runSynchronously);
		}

		// Token: 0x04000014 RID: 20
		private const string ApplicationFormUrlEncoded = "application/x-www-form-urlencoded";
	}
}
