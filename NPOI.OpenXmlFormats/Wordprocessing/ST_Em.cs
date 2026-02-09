using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020003AA RID: 938
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_Em
	{
		// Token: 0x04001642 RID: 5698
		none,
		// Token: 0x04001643 RID: 5699
		dot,
		// Token: 0x04001644 RID: 5700
		comma,
		// Token: 0x04001645 RID: 5701
		circle,
		// Token: 0x04001646 RID: 5702
		underDot
	}
}
