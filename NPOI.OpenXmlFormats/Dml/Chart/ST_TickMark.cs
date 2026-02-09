using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000B0 RID: 176
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public enum ST_TickMark
	{
		// Token: 0x040003B7 RID: 951
		cross,
		// Token: 0x040003B8 RID: 952
		@in,
		// Token: 0x040003B9 RID: 953
		none,
		// Token: 0x040003BA RID: 954
		@out
	}
}
