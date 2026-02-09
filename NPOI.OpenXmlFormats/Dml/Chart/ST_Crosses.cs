using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000B4 RID: 180
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public enum ST_Crosses
	{
		// Token: 0x040003C3 RID: 963
		autoZero,
		// Token: 0x040003C4 RID: 964
		max,
		// Token: 0x040003C5 RID: 965
		min
	}
}
