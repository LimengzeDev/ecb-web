using System;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;

namespace System.Net.Http
{
	// Token: 0x02000069 RID: 105
	public class ObjectContent<T> : ObjectContent
	{
		// Token: 0x06000318 RID: 792 RVA: 0x0000E06B File Offset: 0x0000C26B
		public ObjectContent(T value, MediaTypeFormatter formatter) : this(value, formatter, null)
		{
		}

		// Token: 0x06000319 RID: 793 RVA: 0x0000E076 File Offset: 0x0000C276
		public ObjectContent(T value, MediaTypeFormatter formatter, string mediaType) : this(value, formatter, ObjectContent.BuildHeaderValue(mediaType))
		{
		}

		// Token: 0x0600031A RID: 794 RVA: 0x0000E086 File Offset: 0x0000C286
		public ObjectContent(T value, MediaTypeFormatter formatter, MediaTypeHeaderValue mediaType) : base(typeof(T), value, formatter, mediaType)
		{
		}
	}
}
