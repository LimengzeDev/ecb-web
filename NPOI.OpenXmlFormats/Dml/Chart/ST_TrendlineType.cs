using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000D5 RID: 213
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public enum ST_TrendlineType
	{
		// Token: 0x0400048B RID: 1163
		exp,
		// Token: 0x0400048C RID: 1164
		linear,
		// Token: 0x0400048D RID: 1165
		log,
		// Token: 0x0400048E RID: 1166
		movingAvg,
		// Token: 0x0400048F RID: 1167
		poly,
		// Token: 0x04000490 RID: 1168
		power
	}
}
