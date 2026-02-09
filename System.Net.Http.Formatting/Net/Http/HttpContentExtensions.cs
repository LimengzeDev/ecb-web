using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;
using System.Net.Http.Properties;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;

namespace System.Net.Http
{
	// Token: 0x0200004A RID: 74
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class HttpContentExtensions
	{
		// Token: 0x0600025B RID: 603 RVA: 0x0000A345 File Offset: 0x00008545
		public static Task<object> ReadAsAsync(this HttpContent content, Type type)
		{
			return content.ReadAsAsync(type, new MediaTypeFormatterCollection());
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000A353 File Offset: 0x00008553
		public static Task<object> ReadAsAsync(this HttpContent content, Type type, IEnumerable<MediaTypeFormatter> formatters)
		{
			return HttpContentExtensions.ReadAsAsync<object>(content, type, formatters, null);
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0000A35E File Offset: 0x0000855E
		public static Task<object> ReadAsAsync(this HttpContent content, Type type, IEnumerable<MediaTypeFormatter> formatters, IFormatterLogger formatterLogger)
		{
			return HttpContentExtensions.ReadAsAsync<object>(content, type, formatters, formatterLogger);
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0000A369 File Offset: 0x00008569
		public static Task<T> ReadAsAsync<T>(this HttpContent content)
		{
			return content.ReadAsAsync(new MediaTypeFormatterCollection());
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0000A376 File Offset: 0x00008576
		public static Task<T> ReadAsAsync<T>(this HttpContent content, IEnumerable<MediaTypeFormatter> formatters)
		{
			return HttpContentExtensions.ReadAsAsync<T>(content, typeof(T), formatters, null);
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0000A38A File Offset: 0x0000858A
		public static Task<T> ReadAsAsync<T>(this HttpContent content, IEnumerable<MediaTypeFormatter> formatters, IFormatterLogger formatterLogger)
		{
			return HttpContentExtensions.ReadAsAsync<T>(content, typeof(T), formatters, formatterLogger);
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0000A3CC File Offset: 0x000085CC
		private static Task<T> ReadAsAsync<T>(HttpContent content, Type type, IEnumerable<MediaTypeFormatter> formatters, IFormatterLogger formatterLogger)
		{
			if (content == null)
			{
				throw Error.ArgumentNull("content");
			}
			if (type == null)
			{
				throw Error.ArgumentNull("type");
			}
			if (formatters == null)
			{
				throw Error.ArgumentNull("formatters");
			}
			ObjectContent objectContent = content as ObjectContent;
			if (objectContent != null && objectContent.Value != null && type.IsAssignableFrom(objectContent.Value.GetType()))
			{
				return TaskHelpers.FromResult<T>((T)((object)objectContent.Value));
			}
			MediaTypeFormatter formatter = null;
			MediaTypeHeaderValue contentType = content.Headers.ContentType;
			if (contentType == null)
			{
				T result = (T)((object)MediaTypeFormatter.GetDefaultValueForType(type));
				return TaskHelpers.FromResult<T>(result);
			}
			formatter = new MediaTypeFormatterCollection(formatters).FindReader(type, contentType);
			if (formatter == null)
			{
				string text = (contentType != null) ? contentType.MediaType : Resources.UndefinedMediaType;
				throw Error.InvalidOperation(Resources.NoReadSerializerAvailable, new object[]
				{
					type.Name,
					text
				});
			}
			return content.ReadAsStreamAsync().Then((Stream stream) => formatter.ReadFromStreamAsync(type, stream, content, formatterLogger).CastFromObject<T>(), default(CancellationToken), false);
		}
	}
}
