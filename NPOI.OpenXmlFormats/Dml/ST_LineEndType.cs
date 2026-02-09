using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000164 RID: 356
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public enum ST_LineEndType
	{
		// Token: 0x04000742 RID: 1858
		none,
		// Token: 0x04000743 RID: 1859
		triangle,
		// Token: 0x04000744 RID: 1860
		stealth,
		// Token: 0x04000745 RID: 1861
		diamond,
		// Token: 0x04000746 RID: 1862
		oval,
		// Token: 0x04000747 RID: 1863
		arrow
	}
}
