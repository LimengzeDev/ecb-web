using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.WordProcessing
{
	// Token: 0x0200018A RID: 394
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing")]
	[Serializable]
	public enum ST_AlignV
	{
		// Token: 0x0400087A RID: 2170
		top,
		// Token: 0x0400087B RID: 2171
		bottom,
		// Token: 0x0400087C RID: 2172
		center,
		// Token: 0x0400087D RID: 2173
		inside,
		// Token: 0x0400087E RID: 2174
		outside
	}
}
