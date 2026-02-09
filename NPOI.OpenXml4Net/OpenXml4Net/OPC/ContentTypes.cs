using System;

namespace NPOI.OpenXml4Net.OPC
{
	// Token: 0x02000008 RID: 8
	public class ContentTypes
	{
		// Token: 0x0600000A RID: 10 RVA: 0x0000212C File Offset: 0x0000032C
		public static string GetContentTypeFromFileExtension(string filename)
		{
			string text = filename.Substring(filename.LastIndexOf(".") + 1).ToLower();
			if (text.Equals(ContentTypes.EXTENSION_JPG_1) || text.Equals(ContentTypes.EXTENSION_JPG_2))
			{
				return ContentTypes.IMAGE_JPEG;
			}
			if (text.Equals(ContentTypes.EXTENSION_GIF))
			{
				return ContentTypes.IMAGE_GIF;
			}
			if (text.Equals(ContentTypes.EXTENSION_PICT))
			{
				return ContentTypes.IMAGE_PICT;
			}
			if (text.Equals(ContentTypes.EXTENSION_PNG))
			{
				return ContentTypes.IMAGE_PNG;
			}
			if (text.Equals(ContentTypes.EXTENSION_TIFF))
			{
				return ContentTypes.IMAGE_TIFF;
			}
			if (text.Equals(ContentTypes.EXTENSION_XML))
			{
				return ContentTypes.XML;
			}
			return null;
		}

		// Token: 0x0400000E RID: 14
		public static string CORE_PROPERTIES_PART = "application/vnd.openxmlformats-package.core-properties+xml";

		// Token: 0x0400000F RID: 15
		public static string DIGITAL_SIGNATURE_CERTIFICATE_PART = "application/vnd.openxmlformats-package.digital-signature-certificate";

		// Token: 0x04000010 RID: 16
		public static string DIGITAL_SIGNATURE_ORIGIN_PART = "application/vnd.openxmlformats-package.digital-signature-origin";

		// Token: 0x04000011 RID: 17
		public static string DIGITAL_SIGNATURE_XML_SIGNATURE_PART = "application/vnd.openxmlformats-package.digital-signature-xmlsignature+xml";

		// Token: 0x04000012 RID: 18
		public static string RELATIONSHIPS_PART = "application/vnd.openxmlformats-package.relationships+xml";

		// Token: 0x04000013 RID: 19
		public static string CUSTOM_XML_PART = "application/vnd.openxmlformats-officedocument.customXmlProperties+xml";

		// Token: 0x04000014 RID: 20
		public static string PLAIN_OLD_XML = "application/xml";

		// Token: 0x04000015 RID: 21
		public static string IMAGE_JPEG = "image/jpeg";

		// Token: 0x04000016 RID: 22
		public static string EXTENSION_JPG_1 = "jpg";

		// Token: 0x04000017 RID: 23
		public static string EXTENSION_JPG_2 = "jpeg";

		// Token: 0x04000018 RID: 24
		public static string IMAGE_PNG = "image/png";

		// Token: 0x04000019 RID: 25
		public static string EXTENSION_PNG = "png";

		// Token: 0x0400001A RID: 26
		public static string IMAGE_GIF = "image/gif";

		// Token: 0x0400001B RID: 27
		public static string EXTENSION_GIF = "gif";

		// Token: 0x0400001C RID: 28
		public static string IMAGE_TIFF = "image/tiff";

		// Token: 0x0400001D RID: 29
		public static string EXTENSION_TIFF = "tiff";

		// Token: 0x0400001E RID: 30
		public static string IMAGE_PICT = "image/pict";

		// Token: 0x0400001F RID: 31
		public static string EXTENSION_PICT = "tiff";

		// Token: 0x04000020 RID: 32
		public static string XML = "text/xml";

		// Token: 0x04000021 RID: 33
		public static string EXTENSION_XML = "xml";
	}
}
