using System;
using System.IO;
using System.Xml;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002B1 RID: 689
	public class StylesDocument
	{
		// Token: 0x06001ED3 RID: 7891 RVA: 0x00049104 File Offset: 0x00047304
		public StylesDocument()
		{
			this.styles = new CT_Styles();
		}

		// Token: 0x06001ED4 RID: 7892 RVA: 0x00049118 File Offset: 0x00047318
		public static StylesDocument Parse(XmlDocument doc, XmlNamespaceManager namespaceMgr)
		{
			CT_Styles ct_Styles = CT_Styles.Parse(doc.DocumentElement, namespaceMgr);
			return new StylesDocument(ct_Styles);
		}

		// Token: 0x06001ED5 RID: 7893 RVA: 0x00049138 File Offset: 0x00047338
		public StylesDocument(CT_Styles styles)
		{
			this.styles = styles;
		}

		// Token: 0x17000B59 RID: 2905
		// (get) Token: 0x06001ED6 RID: 7894 RVA: 0x00049147 File Offset: 0x00047347
		public CT_Styles Styles
		{
			get
			{
				return this.styles;
			}
		}

		// Token: 0x06001ED7 RID: 7895 RVA: 0x00049150 File Offset: 0x00047350
		public void Save(Stream stream)
		{
			using (StreamWriter streamWriter = new StreamWriter(stream))
			{
				this.styles.Write(streamWriter);
			}
		}

		// Token: 0x04000F9F RID: 3999
		private CT_Styles styles;
	}
}
