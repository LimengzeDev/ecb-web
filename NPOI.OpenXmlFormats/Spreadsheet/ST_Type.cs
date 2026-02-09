using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000241 RID: 577
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = false)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public enum ST_Type
	{
		// Token: 0x04000CBA RID: 3258
		none,
		// Token: 0x04000CBB RID: 3259
		all,
		// Token: 0x04000CBC RID: 3260
		row,
		// Token: 0x04000CBD RID: 3261
		column
	}
}
