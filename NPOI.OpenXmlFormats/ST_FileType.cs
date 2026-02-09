using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x02000562 RID: 1378
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = false)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public enum ST_FileType
	{
		// Token: 0x040022C1 RID: 8897
		mac,
		// Token: 0x040022C2 RID: 8898
		win,
		// Token: 0x040022C3 RID: 8899
		dos
	}
}
