using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000457 RID: 1111
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public enum ST_BlendMode
	{
		// Token: 0x04001C55 RID: 7253
		over,
		// Token: 0x04001C56 RID: 7254
		mult,
		// Token: 0x04001C57 RID: 7255
		screen,
		// Token: 0x04001C58 RID: 7256
		darken,
		// Token: 0x04001C59 RID: 7257
		lighten
	}
}
