using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000152 RID: 338
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public enum ST_TextStrikeType
	{
		// Token: 0x040006EA RID: 1770
		noStrike,
		// Token: 0x040006EB RID: 1771
		sngStrike,
		// Token: 0x040006EC RID: 1772
		dblStrike
	}
}
