using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200022E RID: 558
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = false)]
	public enum ST_FieldSortType
	{
		// Token: 0x04000C6C RID: 3180
		manual,
		// Token: 0x04000C6D RID: 3181
		ascending,
		// Token: 0x04000C6E RID: 3182
		descending
	}
}
