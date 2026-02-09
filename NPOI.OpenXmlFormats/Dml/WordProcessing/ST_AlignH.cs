using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.WordProcessing
{
	// Token: 0x02000187 RID: 391
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing")]
	[Serializable]
	public enum ST_AlignH
	{
		// Token: 0x04000868 RID: 2152
		left,
		// Token: 0x04000869 RID: 2153
		right,
		// Token: 0x0400086A RID: 2154
		center,
		// Token: 0x0400086B RID: 2155
		inside,
		// Token: 0x0400086C RID: 2156
		outside
	}
}
