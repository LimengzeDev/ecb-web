using System;
using System.IO;
using System.Xml;
using NPOI.OpenXmlFormats.Dml;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000596 RID: 1430
	public class ThemeDocument
	{
		// Token: 0x06003865 RID: 14437 RVA: 0x00088A50 File Offset: 0x00086C50
		public ThemeDocument()
		{
		}

		// Token: 0x06003866 RID: 14438 RVA: 0x00088A58 File Offset: 0x00086C58
		public ThemeDocument(CT_OfficeStyleSheet stylesheet)
		{
			this.stylesheet = stylesheet;
		}

		// Token: 0x06003867 RID: 14439 RVA: 0x00088A67 File Offset: 0x00086C67
		public CT_OfficeStyleSheet GetTheme()
		{
			return this.stylesheet;
		}

		// Token: 0x06003868 RID: 14440 RVA: 0x00088A70 File Offset: 0x00086C70
		public void Save(Stream stream)
		{
			using (StreamWriter streamWriter = new StreamWriter(stream))
			{
				this.stylesheet.Write(streamWriter);
			}
		}

		// Token: 0x06003869 RID: 14441 RVA: 0x00088AAC File Offset: 0x00086CAC
		public static ThemeDocument Parse(XmlDocument xmldoc, XmlNamespaceManager namespaceManager)
		{
			CT_OfficeStyleSheet ct_OfficeStyleSheet = CT_OfficeStyleSheet.Parse(xmldoc.DocumentElement, namespaceManager);
			return new ThemeDocument(ct_OfficeStyleSheet);
		}

		// Token: 0x04002397 RID: 9111
		private CT_OfficeStyleSheet stylesheet;
	}
}
