using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003DE RID: 990
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public enum ST_RectAlignment
	{
		// Token: 0x040018B5 RID: 6325
		tl,
		// Token: 0x040018B6 RID: 6326
		t,
		// Token: 0x040018B7 RID: 6327
		tr,
		// Token: 0x040018B8 RID: 6328
		l,
		// Token: 0x040018B9 RID: 6329
		ctr,
		// Token: 0x040018BA RID: 6330
		r,
		// Token: 0x040018BB RID: 6331
		bl,
		// Token: 0x040018BC RID: 6332
		b,
		// Token: 0x040018BD RID: 6333
		br
	}
}
