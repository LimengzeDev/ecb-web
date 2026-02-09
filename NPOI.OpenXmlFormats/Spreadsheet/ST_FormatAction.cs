using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200023C RID: 572
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = false)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public enum ST_FormatAction
	{
		// Token: 0x04000CA7 RID: 3239
		blank,
		// Token: 0x04000CA8 RID: 3240
		formatting,
		// Token: 0x04000CA9 RID: 3241
		drill,
		// Token: 0x04000CAA RID: 3242
		formula
	}
}
