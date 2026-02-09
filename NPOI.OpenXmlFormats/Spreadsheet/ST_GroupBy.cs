using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000204 RID: 516
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = false)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public enum ST_GroupBy
	{
		// Token: 0x04000B0D RID: 2829
		range,
		// Token: 0x04000B0E RID: 2830
		seconds,
		// Token: 0x04000B0F RID: 2831
		minutes,
		// Token: 0x04000B10 RID: 2832
		hours,
		// Token: 0x04000B11 RID: 2833
		days,
		// Token: 0x04000B12 RID: 2834
		months,
		// Token: 0x04000B13 RID: 2835
		quarters,
		// Token: 0x04000B14 RID: 2836
		years
	}
}
