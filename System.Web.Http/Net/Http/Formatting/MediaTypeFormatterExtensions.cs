using System;
using System.ComponentModel;
using System.Net.Http.Headers;

namespace System.Net.Http.Formatting
{
	// Token: 0x0200007B RID: 123
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class MediaTypeFormatterExtensions
	{
		// Token: 0x060002A0 RID: 672 RVA: 0x0000B82C File Offset: 0x00009A2C
		public static void AddUriPathExtensionMapping(this MediaTypeFormatter formatter, string uriPathExtension, MediaTypeHeaderValue mediaType)
		{
			if (formatter == null)
			{
				throw new ArgumentNullException("formatter");
			}
			UriPathExtensionMapping item = new UriPathExtensionMapping(uriPathExtension, mediaType);
			formatter.MediaTypeMappings.Add(item);
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x0000B85C File Offset: 0x00009A5C
		public static void AddUriPathExtensionMapping(this MediaTypeFormatter formatter, string uriPathExtension, string mediaType)
		{
			if (formatter == null)
			{
				throw new ArgumentNullException("formatter");
			}
			UriPathExtensionMapping item = new UriPathExtensionMapping(uriPathExtension, mediaType);
			formatter.MediaTypeMappings.Add(item);
		}
	}
}
