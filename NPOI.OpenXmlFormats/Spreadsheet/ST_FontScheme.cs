using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200058E RID: 1422
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public enum ST_FontScheme
	{
		// Token: 0x04002385 RID: 9093
		none = 1,
		// Token: 0x04002386 RID: 9094
		major,
		// Token: 0x04002387 RID: 9095
		minor
	}
}
