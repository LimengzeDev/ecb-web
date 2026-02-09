using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200044F RID: 1103
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public enum ST_PathShadeType
	{
		// Token: 0x04001BFC RID: 7164
		shape,
		// Token: 0x04001BFD RID: 7165
		circle,
		// Token: 0x04001BFE RID: 7166
		rect
	}
}
