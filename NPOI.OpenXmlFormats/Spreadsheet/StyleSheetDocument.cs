using System;
using System.IO;
using System.Xml;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000575 RID: 1397
	public class StyleSheetDocument
	{
		// Token: 0x0600378B RID: 14219 RVA: 0x00086FD8 File Offset: 0x000851D8
		public StyleSheetDocument()
		{
			this.stylesheet = new CT_Stylesheet();
		}

		// Token: 0x0600378C RID: 14220 RVA: 0x00086FEB File Offset: 0x000851EB
		public StyleSheetDocument(CT_Stylesheet stylesheet)
		{
			this.stylesheet = stylesheet;
		}

		// Token: 0x0600378D RID: 14221 RVA: 0x00086FFC File Offset: 0x000851FC
		public static StyleSheetDocument Parse(XmlDocument xmldoc, XmlNamespaceManager namespaceManager)
		{
			CT_Stylesheet ct_Stylesheet = CT_Stylesheet.Parse(xmldoc.DocumentElement, namespaceManager);
			return new StyleSheetDocument(ct_Stylesheet);
		}

		// Token: 0x0600378E RID: 14222 RVA: 0x0008701C File Offset: 0x0008521C
		public void AddNewStyleSheet()
		{
			this.stylesheet = new CT_Stylesheet();
		}

		// Token: 0x0600378F RID: 14223 RVA: 0x00087029 File Offset: 0x00085229
		public CT_Stylesheet GetStyleSheet()
		{
			return this.stylesheet;
		}

		// Token: 0x06003790 RID: 14224 RVA: 0x00087034 File Offset: 0x00085234
		public void Save(Stream stream)
		{
			using (StreamWriter streamWriter = new StreamWriter(stream))
			{
				this.stylesheet.Write(streamWriter);
			}
		}

		// Token: 0x04002338 RID: 9016
		private CT_Stylesheet stylesheet;
	}
}
