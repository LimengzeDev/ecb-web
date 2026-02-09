using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000CD RID: 205
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public enum ST_PictureFormat
	{
		// Token: 0x04000450 RID: 1104
		stretch,
		// Token: 0x04000451 RID: 1105
		stack,
		// Token: 0x04000452 RID: 1106
		stackScale
	}
}
