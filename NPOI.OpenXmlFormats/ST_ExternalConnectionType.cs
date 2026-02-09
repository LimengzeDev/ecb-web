using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x02000561 RID: 1377
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = false)]
	[Serializable]
	public enum ST_ExternalConnectionType
	{
		// Token: 0x040022B6 RID: 8886
		general,
		// Token: 0x040022B7 RID: 8887
		text,
		// Token: 0x040022B8 RID: 8888
		MDY,
		// Token: 0x040022B9 RID: 8889
		DMY,
		// Token: 0x040022BA RID: 8890
		YMD,
		// Token: 0x040022BB RID: 8891
		MYD,
		// Token: 0x040022BC RID: 8892
		DYM,
		// Token: 0x040022BD RID: 8893
		YDM,
		// Token: 0x040022BE RID: 8894
		skip,
		// Token: 0x040022BF RID: 8895
		EMD
	}
}
