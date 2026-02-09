using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020001F3 RID: 499
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = false)]
	public enum ST_SourceType
	{
		// Token: 0x04000A60 RID: 2656
		worksheet,
		// Token: 0x04000A61 RID: 2657
		external,
		// Token: 0x04000A62 RID: 2658
		consolidation,
		// Token: 0x04000A63 RID: 2659
		scenario
	}
}
