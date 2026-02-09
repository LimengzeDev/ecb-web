using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x02000199 RID: 409
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public enum ST_Jc
	{
		// Token: 0x040008C7 RID: 2247
		left,
		// Token: 0x040008C8 RID: 2248
		right,
		// Token: 0x040008C9 RID: 2249
		center,
		// Token: 0x040008CA RID: 2250
		centerGroup
	}
}
