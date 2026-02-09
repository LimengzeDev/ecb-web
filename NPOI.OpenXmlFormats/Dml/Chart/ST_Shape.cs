using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000EE RID: 238
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public enum ST_Shape
	{
		// Token: 0x040004DB RID: 1243
		cone,
		// Token: 0x040004DC RID: 1244
		coneToMax,
		// Token: 0x040004DD RID: 1245
		box,
		// Token: 0x040004DE RID: 1246
		cylinder,
		// Token: 0x040004DF RID: 1247
		pyramid,
		// Token: 0x040004E0 RID: 1248
		pyramidToMax
	}
}
