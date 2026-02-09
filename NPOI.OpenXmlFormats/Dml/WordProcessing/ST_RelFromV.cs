using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.WordProcessing
{
	// Token: 0x0200018B RID: 395
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing")]
	[Serializable]
	public enum ST_RelFromV
	{
		// Token: 0x04000880 RID: 2176
		margin,
		// Token: 0x04000881 RID: 2177
		page,
		// Token: 0x04000882 RID: 2178
		paragraph,
		// Token: 0x04000883 RID: 2179
		line,
		// Token: 0x04000884 RID: 2180
		topMargin,
		// Token: 0x04000885 RID: 2181
		bottomMargin,
		// Token: 0x04000886 RID: 2182
		insideMargin,
		// Token: 0x04000887 RID: 2183
		outsideMargin
	}
}
