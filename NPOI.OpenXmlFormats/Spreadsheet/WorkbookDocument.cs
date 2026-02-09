using System;
using System.IO;
using System.Xml;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020005A3 RID: 1443
	public class WorkbookDocument
	{
		// Token: 0x060038F1 RID: 14577 RVA: 0x00089BED File Offset: 0x00087DED
		public WorkbookDocument()
		{
			this.workbook = new CT_Workbook();
		}

		// Token: 0x060038F2 RID: 14578 RVA: 0x00089C00 File Offset: 0x00087E00
		public static WorkbookDocument Parse(XmlDocument xmlDoc, XmlNamespaceManager NameSpaceManager)
		{
			CT_Workbook ct_Workbook = CT_Workbook.Parse(xmlDoc.DocumentElement, NameSpaceManager);
			return new WorkbookDocument(ct_Workbook);
		}

		// Token: 0x060038F3 RID: 14579 RVA: 0x00089C20 File Offset: 0x00087E20
		public WorkbookDocument(CT_Workbook workbook)
		{
			this.workbook = workbook;
		}

		// Token: 0x17001517 RID: 5399
		// (get) Token: 0x060038F4 RID: 14580 RVA: 0x00089C2F File Offset: 0x00087E2F
		public CT_Workbook Workbook
		{
			get
			{
				return this.workbook;
			}
		}

		// Token: 0x060038F5 RID: 14581 RVA: 0x00089C38 File Offset: 0x00087E38
		public void Save(Stream stream)
		{
			using (StreamWriter streamWriter = new StreamWriter(stream))
			{
				this.workbook.Write(streamWriter);
			}
		}

		// Token: 0x040023DE RID: 9182
		private CT_Workbook workbook;
	}
}
