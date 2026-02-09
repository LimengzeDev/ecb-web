using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000368 RID: 872
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_StyleType
	{
		// Token: 0x04001450 RID: 5200
		paragraph,
		// Token: 0x04001451 RID: 5201
		character,
		// Token: 0x04001452 RID: 5202
		table,
		// Token: 0x04001453 RID: 5203
		numbering
	}
}
