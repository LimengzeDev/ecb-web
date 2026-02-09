using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000348 RID: 840
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_TabTlc
	{
		// Token: 0x040013A3 RID: 5027
		none,
		// Token: 0x040013A4 RID: 5028
		dot,
		// Token: 0x040013A5 RID: 5029
		hyphen,
		// Token: 0x040013A6 RID: 5030
		underscore,
		// Token: 0x040013A7 RID: 5031
		heavy,
		// Token: 0x040013A8 RID: 5032
		middleDot
	}
}
