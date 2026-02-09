using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.WordProcessing
{
	// Token: 0x0200018E RID: 398
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing")]
	[Serializable]
	public enum ST_WrapText
	{
		// Token: 0x04000893 RID: 2195
		bothSides,
		// Token: 0x04000894 RID: 2196
		left,
		// Token: 0x04000895 RID: 2197
		right,
		// Token: 0x04000896 RID: 2198
		largest
	}
}
