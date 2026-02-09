using System;
using System.Net.Http.Headers;
using System.Web.Http;
using System.Web.Http.Routing;

namespace System.Net.Http.Formatting
{
	// Token: 0x02000083 RID: 131
	public class UriPathExtensionMapping : MediaTypeMapping
	{
		// Token: 0x060002B4 RID: 692 RVA: 0x0000B983 File Offset: 0x00009B83
		public UriPathExtensionMapping(string uriPathExtension, string mediaType) : base(mediaType)
		{
			this.Initialize(uriPathExtension);
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0000B993 File Offset: 0x00009B93
		public UriPathExtensionMapping(string uriPathExtension, MediaTypeHeaderValue mediaType) : base(mediaType)
		{
			this.Initialize(uriPathExtension);
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060002B6 RID: 694 RVA: 0x0000B9A3 File Offset: 0x00009BA3
		// (set) Token: 0x060002B7 RID: 695 RVA: 0x0000B9AB File Offset: 0x00009BAB
		public string UriPathExtension { get; private set; }

		// Token: 0x060002B8 RID: 696 RVA: 0x0000B9B4 File Offset: 0x00009BB4
		public override double TryMatchMediaType(HttpRequestMessage request)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			string uriPathExtensionOrNull = UriPathExtensionMapping.GetUriPathExtensionOrNull(request);
			if (!string.Equals(uriPathExtensionOrNull, this.UriPathExtension, StringComparison.OrdinalIgnoreCase))
			{
				return 0.0;
			}
			return 1.0;
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0000B9F8 File Offset: 0x00009BF8
		private static string GetUriPathExtensionOrNull(HttpRequestMessage request)
		{
			IHttpRouteData routeData = request.GetRouteData();
			string result;
			if (routeData != null && routeData.Values.TryGetValue(UriPathExtensionMapping.UriPathExtensionKey, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0000BA28 File Offset: 0x00009C28
		private void Initialize(string uriPathExtension)
		{
			if (string.IsNullOrWhiteSpace(uriPathExtension))
			{
				throw new ArgumentNullException("uriPathExtension");
			}
			this.UriPathExtension = uriPathExtension.Trim().TrimStart(new char[]
			{
				'.'
			});
		}

		// Token: 0x040000C1 RID: 193
		public static readonly string UriPathExtensionKey = "ext";
	}
}
