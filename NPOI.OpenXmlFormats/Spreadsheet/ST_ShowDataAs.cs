using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000239 RID: 569
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = false)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public enum ST_ShowDataAs
	{
		// Token: 0x04000C96 RID: 3222
		normal,
		// Token: 0x04000C97 RID: 3223
		difference,
		// Token: 0x04000C98 RID: 3224
		percent,
		// Token: 0x04000C99 RID: 3225
		percentDiff,
		// Token: 0x04000C9A RID: 3226
		runTotal,
		// Token: 0x04000C9B RID: 3227
		percentOfRow,
		// Token: 0x04000C9C RID: 3228
		percentOfCol,
		// Token: 0x04000C9D RID: 3229
		percentOfTotal,
		// Token: 0x04000C9E RID: 3230
		index
	}
}
