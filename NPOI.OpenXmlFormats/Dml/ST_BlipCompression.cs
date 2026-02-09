using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000469 RID: 1129
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public enum ST_BlipCompression
	{
		// Token: 0x04001C81 RID: 7297
		email,
		// Token: 0x04001C82 RID: 7298
		screen,
		// Token: 0x04001C83 RID: 7299
		print,
		// Token: 0x04001C84 RID: 7300
		hqprint,
		// Token: 0x04001C85 RID: 7301
		none
	}
}
