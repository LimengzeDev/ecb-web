using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000306 RID: 774
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_HeightRule
	{
		// Token: 0x04001204 RID: 4612
		auto,
		// Token: 0x04001205 RID: 4613
		exact,
		// Token: 0x04001206 RID: 4614
		atLeast
	}
}
