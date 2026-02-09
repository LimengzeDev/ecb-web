using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000590 RID: 1424
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public enum ST_UnderlineValues
	{
		// Token: 0x0400238A RID: 9098
		none,
		// Token: 0x0400238B RID: 9099
		single,
		// Token: 0x0400238C RID: 9100
		[XmlEnum("double")]
		@double,
		// Token: 0x0400238D RID: 9101
		singleAccounting,
		// Token: 0x0400238E RID: 9102
		doubleAccounting
	}
}
