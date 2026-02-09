using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000170 RID: 368
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public enum ST_CompoundLine
	{
		// Token: 0x0400077D RID: 1917
		NONE,
		// Token: 0x0400077E RID: 1918
		sng,
		// Token: 0x0400077F RID: 1919
		dbl,
		// Token: 0x04000780 RID: 1920
		thickThin,
		// Token: 0x04000781 RID: 1921
		thinThick,
		// Token: 0x04000782 RID: 1922
		tri
	}
}
