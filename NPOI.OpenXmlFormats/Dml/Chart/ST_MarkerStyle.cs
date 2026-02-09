using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000C9 RID: 201
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public enum ST_MarkerStyle
	{
		// Token: 0x0400043D RID: 1085
		circle,
		// Token: 0x0400043E RID: 1086
		dash,
		// Token: 0x0400043F RID: 1087
		diamond,
		// Token: 0x04000440 RID: 1088
		dot,
		// Token: 0x04000441 RID: 1089
		none,
		// Token: 0x04000442 RID: 1090
		picture,
		// Token: 0x04000443 RID: 1091
		plus,
		// Token: 0x04000444 RID: 1092
		square,
		// Token: 0x04000445 RID: 1093
		star,
		// Token: 0x04000446 RID: 1094
		triangle,
		// Token: 0x04000447 RID: 1095
		x
	}
}
