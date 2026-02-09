using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200030E RID: 782
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_RestartNumber
	{
		// Token: 0x04001253 RID: 4691
		continuous,
		// Token: 0x04001254 RID: 4692
		eachSect,
		// Token: 0x04001255 RID: 4693
		eachPage
	}
}
