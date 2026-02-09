using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000431 RID: 1073
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = false)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public enum ST_TextVerticalType
	{
		// Token: 0x04001B30 RID: 6960
		horz,
		// Token: 0x04001B31 RID: 6961
		vert,
		// Token: 0x04001B32 RID: 6962
		vert270,
		// Token: 0x04001B33 RID: 6963
		wordArtVert,
		// Token: 0x04001B34 RID: 6964
		eaVert,
		// Token: 0x04001B35 RID: 6965
		mongolianVert,
		// Token: 0x04001B36 RID: 6966
		wordArtVertRtl
	}
}
