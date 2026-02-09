using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.WordProcessing
{
	// Token: 0x02000188 RID: 392
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing")]
	[Serializable]
	public enum ST_RelFromH
	{
		// Token: 0x0400086E RID: 2158
		margin,
		// Token: 0x0400086F RID: 2159
		page,
		// Token: 0x04000870 RID: 2160
		column,
		// Token: 0x04000871 RID: 2161
		character,
		// Token: 0x04000872 RID: 2162
		leftMargin,
		// Token: 0x04000873 RID: 2163
		rightMargin,
		// Token: 0x04000874 RID: 2164
		insideMargin,
		// Token: 0x04000875 RID: 2165
		outsideMargin
	}
}
