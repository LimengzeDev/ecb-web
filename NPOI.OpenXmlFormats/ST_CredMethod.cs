using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x02000567 RID: 1383
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = false)]
	[Serializable]
	public enum ST_CredMethod
	{
		// Token: 0x040022DD RID: 8925
		integrated,
		// Token: 0x040022DE RID: 8926
		none,
		// Token: 0x040022DF RID: 8927
		stored,
		// Token: 0x040022E0 RID: 8928
		prompt
	}
}
