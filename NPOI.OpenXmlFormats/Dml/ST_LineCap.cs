using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200016F RID: 367
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public enum ST_LineCap
	{
		// Token: 0x04000778 RID: 1912
		NONE,
		// Token: 0x04000779 RID: 1913
		rnd,
		// Token: 0x0400077A RID: 1914
		sq,
		// Token: 0x0400077B RID: 1915
		flat
	}
}
