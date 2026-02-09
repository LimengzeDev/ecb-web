using System;
using System.ComponentModel;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;

namespace System.Net.Http
{
	// Token: 0x0200002B RID: 43
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class HttpClientExtensions
	{
		// Token: 0x06000129 RID: 297 RVA: 0x0000667E File Offset: 0x0000487E
		public static Task<HttpResponseMessage> PostAsJsonAsync<T>(this HttpClient client, string requestUri, T value)
		{
			return client.PostAsJsonAsync(requestUri, value, CancellationToken.None);
		}

		// Token: 0x0600012A RID: 298 RVA: 0x0000668D File Offset: 0x0000488D
		public static Task<HttpResponseMessage> PostAsJsonAsync<T>(this HttpClient client, string requestUri, T value, CancellationToken cancellationToken)
		{
			return client.PostAsync(requestUri, value, new JsonMediaTypeFormatter(), cancellationToken);
		}

		// Token: 0x0600012B RID: 299 RVA: 0x0000669D File Offset: 0x0000489D
		public static Task<HttpResponseMessage> PostAsXmlAsync<T>(this HttpClient client, string requestUri, T value)
		{
			return client.PostAsXmlAsync(requestUri, value, CancellationToken.None);
		}

		// Token: 0x0600012C RID: 300 RVA: 0x000066AC File Offset: 0x000048AC
		public static Task<HttpResponseMessage> PostAsXmlAsync<T>(this HttpClient client, string requestUri, T value, CancellationToken cancellationToken)
		{
			return client.PostAsync(requestUri, value, new XmlMediaTypeFormatter(), cancellationToken);
		}

		// Token: 0x0600012D RID: 301 RVA: 0x000066BC File Offset: 0x000048BC
		public static Task<HttpResponseMessage> PostAsync<T>(this HttpClient client, string requestUri, T value, MediaTypeFormatter formatter)
		{
			return client.PostAsync(requestUri, value, formatter, CancellationToken.None);
		}

		// Token: 0x0600012E RID: 302 RVA: 0x000066CC File Offset: 0x000048CC
		public static Task<HttpResponseMessage> PostAsync<T>(this HttpClient client, string requestUri, T value, MediaTypeFormatter formatter, CancellationToken cancellationToken)
		{
			MediaTypeHeaderValue mediaType = null;
			return client.PostAsync(requestUri, value, formatter, mediaType, cancellationToken);
		}

		// Token: 0x0600012F RID: 303 RVA: 0x000066E9 File Offset: 0x000048E9
		public static Task<HttpResponseMessage> PostAsync<T>(this HttpClient client, string requestUri, T value, MediaTypeFormatter formatter, string mediaType)
		{
			return client.PostAsync(requestUri, value, formatter, mediaType, CancellationToken.None);
		}

		// Token: 0x06000130 RID: 304 RVA: 0x000066FB File Offset: 0x000048FB
		public static Task<HttpResponseMessage> PostAsync<T>(this HttpClient client, string requestUri, T value, MediaTypeFormatter formatter, string mediaType, CancellationToken cancellationToken)
		{
			return client.PostAsync(requestUri, value, formatter, ObjectContent.BuildHeaderValue(mediaType), cancellationToken);
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00006710 File Offset: 0x00004910
		public static Task<HttpResponseMessage> PostAsync<T>(this HttpClient client, string requestUri, T value, MediaTypeFormatter formatter, MediaTypeHeaderValue mediaType, CancellationToken cancellationToken)
		{
			if (client == null)
			{
				throw Error.ArgumentNull("client");
			}
			ObjectContent<T> content = new ObjectContent<T>(value, formatter, mediaType);
			return client.PostAsync(requestUri, content, cancellationToken);
		}

		// Token: 0x06000132 RID: 306 RVA: 0x0000673F File Offset: 0x0000493F
		public static Task<HttpResponseMessage> PutAsJsonAsync<T>(this HttpClient client, string requestUri, T value)
		{
			return client.PutAsJsonAsync(requestUri, value, CancellationToken.None);
		}

		// Token: 0x06000133 RID: 307 RVA: 0x0000674E File Offset: 0x0000494E
		public static Task<HttpResponseMessage> PutAsJsonAsync<T>(this HttpClient client, string requestUri, T value, CancellationToken cancellationToken)
		{
			return client.PutAsync(requestUri, value, new JsonMediaTypeFormatter(), cancellationToken);
		}

		// Token: 0x06000134 RID: 308 RVA: 0x0000675E File Offset: 0x0000495E
		public static Task<HttpResponseMessage> PutAsXmlAsync<T>(this HttpClient client, string requestUri, T value)
		{
			return client.PutAsXmlAsync(requestUri, value, CancellationToken.None);
		}

		// Token: 0x06000135 RID: 309 RVA: 0x0000676D File Offset: 0x0000496D
		public static Task<HttpResponseMessage> PutAsXmlAsync<T>(this HttpClient client, string requestUri, T value, CancellationToken cancellationToken)
		{
			return client.PutAsync(requestUri, value, new XmlMediaTypeFormatter(), cancellationToken);
		}

		// Token: 0x06000136 RID: 310 RVA: 0x0000677D File Offset: 0x0000497D
		public static Task<HttpResponseMessage> PutAsync<T>(this HttpClient client, string requestUri, T value, MediaTypeFormatter formatter)
		{
			return client.PutAsync(requestUri, value, formatter, CancellationToken.None);
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00006790 File Offset: 0x00004990
		public static Task<HttpResponseMessage> PutAsync<T>(this HttpClient client, string requestUri, T value, MediaTypeFormatter formatter, CancellationToken cancellationToken)
		{
			MediaTypeHeaderValue mediaType = null;
			return client.PutAsync(requestUri, value, formatter, mediaType, cancellationToken);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x000067AD File Offset: 0x000049AD
		public static Task<HttpResponseMessage> PutAsync<T>(this HttpClient client, string requestUri, T value, MediaTypeFormatter formatter, string mediaType)
		{
			return client.PutAsync(requestUri, value, formatter, mediaType, CancellationToken.None);
		}

		// Token: 0x06000139 RID: 313 RVA: 0x000067BF File Offset: 0x000049BF
		public static Task<HttpResponseMessage> PutAsync<T>(this HttpClient client, string requestUri, T value, MediaTypeFormatter formatter, string mediaType, CancellationToken cancellationToken)
		{
			return client.PutAsync(requestUri, value, formatter, ObjectContent.BuildHeaderValue(mediaType), cancellationToken);
		}

		// Token: 0x0600013A RID: 314 RVA: 0x000067D4 File Offset: 0x000049D4
		public static Task<HttpResponseMessage> PutAsync<T>(this HttpClient client, string requestUri, T value, MediaTypeFormatter formatter, MediaTypeHeaderValue mediaType, CancellationToken cancellationToken)
		{
			if (client == null)
			{
				throw Error.ArgumentNull("client");
			}
			ObjectContent<T> content = new ObjectContent<T>(value, formatter, mediaType);
			return client.PutAsync(requestUri, content, cancellationToken);
		}
	}
}
