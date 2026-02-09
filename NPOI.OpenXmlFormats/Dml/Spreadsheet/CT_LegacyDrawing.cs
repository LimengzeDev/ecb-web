using System;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Spreadsheet
{
	// Token: 0x02000428 RID: 1064
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing")]
	[Serializable]
	public class CT_LegacyDrawing
	{
		// Token: 0x17000F06 RID: 3846
		// (get) Token: 0x060029C6 RID: 10694 RVA: 0x0007044B File Offset: 0x0006E64B
		// (set) Token: 0x060029C7 RID: 10695 RVA: 0x00070453 File Offset: 0x0006E653
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/relationships")]
		public string id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x04001B02 RID: 6914
		private string idField;
	}
}
