using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http.Properties;
using System.Web.Http;
using System.Xml;
using System.Xml.Linq;

namespace System.Net.Http.Formatting
{
	// Token: 0x0200003B RID: 59
	public class MediaTypeFormatterCollection : Collection<MediaTypeFormatter>
	{
		// Token: 0x060001F5 RID: 501 RVA: 0x00008E03 File Offset: 0x00007003
		public MediaTypeFormatterCollection() : this(MediaTypeFormatterCollection.CreateDefaultFormatters())
		{
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x00008E10 File Offset: 0x00007010
		public MediaTypeFormatterCollection(IEnumerable<MediaTypeFormatter> formatters)
		{
			this.VerifyAndSetFormatters(formatters);
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060001F7 RID: 503 RVA: 0x00008E1F File Offset: 0x0000701F
		public XmlMediaTypeFormatter XmlFormatter
		{
			get
			{
				return base.Items.OfType<XmlMediaTypeFormatter>().FirstOrDefault<XmlMediaTypeFormatter>();
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x00008E31 File Offset: 0x00007031
		public JsonMediaTypeFormatter JsonFormatter
		{
			get
			{
				return base.Items.OfType<JsonMediaTypeFormatter>().FirstOrDefault<JsonMediaTypeFormatter>();
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060001F9 RID: 505 RVA: 0x00008E43 File Offset: 0x00007043
		public FormUrlEncodedMediaTypeFormatter FormUrlEncodedFormatter
		{
			get
			{
				return base.Items.OfType<FormUrlEncodedMediaTypeFormatter>().FirstOrDefault<FormUrlEncodedMediaTypeFormatter>();
			}
		}

		// Token: 0x060001FA RID: 506 RVA: 0x00008E58 File Offset: 0x00007058
		public MediaTypeFormatter FindReader(Type type, MediaTypeHeaderValue mediaType)
		{
			if (type == null)
			{
				throw Error.ArgumentNull("type");
			}
			if (mediaType == null)
			{
				throw Error.ArgumentNull("mediaType");
			}
			foreach (MediaTypeFormatter mediaTypeFormatter in base.Items)
			{
				if (mediaTypeFormatter != null && mediaTypeFormatter.CanReadType(type))
				{
					foreach (MediaTypeHeaderValue mediaTypeHeaderValue in mediaTypeFormatter.SupportedMediaTypes)
					{
						if (mediaTypeHeaderValue != null && mediaTypeHeaderValue.IsSubsetOf(mediaType))
						{
							return mediaTypeFormatter;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x060001FB RID: 507 RVA: 0x00008F1C File Offset: 0x0000711C
		public MediaTypeFormatter FindWriter(Type type, MediaTypeHeaderValue mediaType)
		{
			if (type == null)
			{
				throw Error.ArgumentNull("type");
			}
			if (mediaType == null)
			{
				throw Error.ArgumentNull("mediaType");
			}
			foreach (MediaTypeFormatter mediaTypeFormatter in base.Items)
			{
				if (mediaTypeFormatter != null && mediaTypeFormatter.CanWriteType(type))
				{
					foreach (MediaTypeHeaderValue mediaTypeHeaderValue in mediaTypeFormatter.SupportedMediaTypes)
					{
						if (mediaTypeHeaderValue != null && mediaTypeHeaderValue.IsSubsetOf(mediaType))
						{
							return mediaTypeFormatter;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x060001FC RID: 508 RVA: 0x00008FE0 File Offset: 0x000071E0
		public static bool IsTypeExcludedFromValidation(Type type)
		{
			return FormattingUtilities.IsJTokenType(type) || typeof(XObject).IsAssignableFrom(type) || typeof(XmlNode).IsAssignableFrom(type) || typeof(FormDataCollection).IsAssignableFrom(type);
		}

		// Token: 0x060001FD RID: 509 RVA: 0x00009020 File Offset: 0x00007220
		private static IEnumerable<MediaTypeFormatter> CreateDefaultFormatters()
		{
			return new MediaTypeFormatter[]
			{
				new JsonMediaTypeFormatter(),
				new XmlMediaTypeFormatter(),
				new FormUrlEncodedMediaTypeFormatter()
			};
		}

		// Token: 0x060001FE RID: 510 RVA: 0x00009050 File Offset: 0x00007250
		private void VerifyAndSetFormatters(IEnumerable<MediaTypeFormatter> formatters)
		{
			if (formatters == null)
			{
				throw Error.ArgumentNull("formatters");
			}
			foreach (MediaTypeFormatter mediaTypeFormatter in formatters)
			{
				if (mediaTypeFormatter == null)
				{
					throw Error.Argument("formatters", Resources.CannotHaveNullInList, new object[]
					{
						MediaTypeFormatterCollection._mediaTypeFormatterType.Name
					});
				}
				base.Add(mediaTypeFormatter);
			}
		}

		// Token: 0x04000096 RID: 150
		private static readonly Type _mediaTypeFormatterType = typeof(MediaTypeFormatter);
	}
}
