using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200042E RID: 1070
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = false)]
	[Serializable]
	public enum ST_TextAnchoringType
	{
		// Token: 0x04001B23 RID: 6947
		t,
		// Token: 0x04001B24 RID: 6948
		ctr,
		// Token: 0x04001B25 RID: 6949
		b,
		// Token: 0x04001B26 RID: 6950
		just,
		// Token: 0x04001B27 RID: 6951
		dist
	}
}
