using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000450 RID: 1104
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public enum ST_TileFlipMode
	{
		// Token: 0x04001C00 RID: 7168
		none,
		// Token: 0x04001C01 RID: 7169
		x,
		// Token: 0x04001C02 RID: 7170
		y,
		// Token: 0x04001C03 RID: 7171
		xy
	}
}
