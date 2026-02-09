using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000030 RID: 48
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public enum ST_ScatterStyle
	{
		// Token: 0x040000E5 RID: 229
		none,
		// Token: 0x040000E6 RID: 230
		line,
		// Token: 0x040000E7 RID: 231
		lineMarker,
		// Token: 0x040000E8 RID: 232
		marker,
		// Token: 0x040000E9 RID: 233
		smooth,
		// Token: 0x040000EA RID: 234
		smoothMarker
	}
}
