using System;
using System.Collections.Generic;

namespace NPOI.XWPF.UserModel
{
	// Token: 0x020000CD RID: 205
	public class XWPFRelation : POIXMLRelation
	{
		// Token: 0x06000AFD RID: 2813 RVA: 0x0002AE29 File Offset: 0x00029029
		private XWPFRelation(string type, string rel, string defaultName, Type cls) : base(type, rel, defaultName, cls)
		{
			if (cls != null && !XWPFRelation._table.ContainsKey(rel))
			{
				XWPFRelation._table.Add(rel, this);
			}
		}

		// Token: 0x06000AFE RID: 2814 RVA: 0x0002AE59 File Offset: 0x00029059
		public static XWPFRelation GetInstance(string rel)
		{
			if (XWPFRelation._table.ContainsKey(rel))
			{
				return XWPFRelation._table[rel];
			}
			return null;
		}

		// Token: 0x040003B5 RID: 949
		protected static Dictionary<string, XWPFRelation> _table = new Dictionary<string, XWPFRelation>();

		// Token: 0x040003B6 RID: 950
		public static XWPFRelation DOCUMENT = new XWPFRelation("application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument", "/word/document.xml", null);

		// Token: 0x040003B7 RID: 951
		public static XWPFRelation TEMPLATE = new XWPFRelation("application/vnd.openxmlformats-officedocument.wordprocessingml.template.main+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument", "/word/document.xml", null);

		// Token: 0x040003B8 RID: 952
		public static XWPFRelation MACRO_DOCUMENT = new XWPFRelation("application/vnd.ms-word.document.macroEnabled.main+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument", "/word/document.xml", null);

		// Token: 0x040003B9 RID: 953
		public static XWPFRelation MACRO_TEMPLATE_DOCUMENT = new XWPFRelation("application/vnd.ms-word.template.macroEnabledTemplate.main+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument", "/word/document.xml", null);

		// Token: 0x040003BA RID: 954
		public static XWPFRelation GLOSSARY_DOCUMENT = new XWPFRelation("application/vnd.openxmlformats-officedocument.wordprocessingml.document.glossary+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/glossaryDocument", "/word/glossary/document.xml", null);

		// Token: 0x040003BB RID: 955
		public static XWPFRelation NUMBERING = new XWPFRelation("application/vnd.openxmlformats-officedocument.wordprocessingml.numbering+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/numbering", "/word/numbering.xml", typeof(XWPFNumbering));

		// Token: 0x040003BC RID: 956
		public static XWPFRelation FONT_TABLE = new XWPFRelation("application/vnd.openxmlformats-officedocument.wordprocessingml.fontTable+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/fontTable", "/word/fontTable.xml", null);

		// Token: 0x040003BD RID: 957
		public static XWPFRelation SETTINGS = new XWPFRelation("application/vnd.openxmlformats-officedocument.wordprocessingml.settings+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/settings", "/word/settings.xml", typeof(XWPFSettings));

		// Token: 0x040003BE RID: 958
		public static XWPFRelation STYLES = new XWPFRelation("application/vnd.openxmlformats-officedocument.wordprocessingml.styles+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles", "/word/styles.xml", typeof(XWPFStyles));

		// Token: 0x040003BF RID: 959
		public static XWPFRelation WEB_SETTINGS = new XWPFRelation("application/vnd.openxmlformats-officedocument.wordprocessingml.webSettings+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/webSettings", "/word/webSettings.xml", null);

		// Token: 0x040003C0 RID: 960
		public static XWPFRelation HEADER = new XWPFRelation("application/vnd.openxmlformats-officedocument.wordprocessingml.header+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/header", "/word/header#.xml", typeof(XWPFHeader));

		// Token: 0x040003C1 RID: 961
		public static XWPFRelation FOOTER = new XWPFRelation("application/vnd.openxmlformats-officedocument.wordprocessingml.footer+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/footer", "/word/footer#.xml", typeof(XWPFFooter));

		// Token: 0x040003C2 RID: 962
		public static XWPFRelation THEME = new XWPFRelation("application/vnd.openxmlformats-officedocument.theme+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/theme", "/word/theme/theme#.xml", null);

		// Token: 0x040003C3 RID: 963
		public static XWPFRelation HYPERLINK = new XWPFRelation(null, "http://schemas.openxmlformats.org/officeDocument/2006/relationships/hyperlink", null, null);

		// Token: 0x040003C4 RID: 964
		public static XWPFRelation COMMENT = new XWPFRelation(null, "http://schemas.openxmlformats.org/officeDocument/2006/relationships/comments", null, null);

		// Token: 0x040003C5 RID: 965
		public static XWPFRelation FOOTNOTE = new XWPFRelation("application/vnd.openxmlformats-officedocument.wordprocessingml.footnotes+xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/footnotes", "/word/footnotes.xml", typeof(XWPFFootnotes));

		// Token: 0x040003C6 RID: 966
		public static XWPFRelation ENDNOTE = new XWPFRelation(null, "http://schemas.openxmlformats.org/officeDocument/2006/relationships/endnotes", null, null);

		// Token: 0x040003C7 RID: 967
		public static XWPFRelation IMAGE_EMF = new XWPFRelation("image/x-emf", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/image", "/word/media/image#.emf", typeof(XWPFPictureData));

		// Token: 0x040003C8 RID: 968
		public static XWPFRelation IMAGE_WMF = new XWPFRelation("image/x-wmf", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/image", "/word/media/image#.wmf", typeof(XWPFPictureData));

		// Token: 0x040003C9 RID: 969
		public static XWPFRelation IMAGE_PICT = new XWPFRelation("image/pict", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/image", "/word/media/image#.pict", typeof(XWPFPictureData));

		// Token: 0x040003CA RID: 970
		public static XWPFRelation IMAGE_JPEG = new XWPFRelation("image/jpeg", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/image", "/word/media/image#.jpeg", typeof(XWPFPictureData));

		// Token: 0x040003CB RID: 971
		public static XWPFRelation IMAGE_PNG = new XWPFRelation("image/png", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/image", "/word/media/image#.png", typeof(XWPFPictureData));

		// Token: 0x040003CC RID: 972
		public static XWPFRelation IMAGE_DIB = new XWPFRelation("image/dib", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/image", "/word/media/image#.dib", typeof(XWPFPictureData));

		// Token: 0x040003CD RID: 973
		public static XWPFRelation IMAGE_GIF = new XWPFRelation("image/gif", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/image", "/word/media/image#.gif", typeof(XWPFPictureData));

		// Token: 0x040003CE RID: 974
		public static XWPFRelation IMAGE_TIFF = new XWPFRelation("image/tiff", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/image", "/word/media/image#.tiff", typeof(XWPFPictureData));

		// Token: 0x040003CF RID: 975
		public static XWPFRelation IMAGE_EPS = new XWPFRelation("image/x-eps", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/image", "/word/media/image#.eps", typeof(XWPFPictureData));

		// Token: 0x040003D0 RID: 976
		public static XWPFRelation IMAGE_BMP = new XWPFRelation("image/x-ms-bmp", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/image", "/word/media/image#.bmp", typeof(XWPFPictureData));

		// Token: 0x040003D1 RID: 977
		public static XWPFRelation IMAGE_WPG = new XWPFRelation("image/x-wpg", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/image", "/word/media/image#.wpg", typeof(XWPFPictureData));

		// Token: 0x040003D2 RID: 978
		public static XWPFRelation IMAGES = new XWPFRelation(null, "http://schemas.openxmlformats.org/officeDocument/2006/relationships/image", null, null);
	}
}
