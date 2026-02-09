using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000216 RID: 534
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = false)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public enum ST_SortType
	{
		// Token: 0x04000B76 RID: 2934
		none,
		// Token: 0x04000B77 RID: 2935
		ascending,
		// Token: 0x04000B78 RID: 2936
		descending,
		// Token: 0x04000B79 RID: 2937
		ascendingAlpha,
		// Token: 0x04000B7A RID: 2938
		descendingAlpha,
		// Token: 0x04000B7B RID: 2939
		ascendingNatural,
		// Token: 0x04000B7C RID: 2940
		descendingNatural
	}
}
