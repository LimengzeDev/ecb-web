using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000313 RID: 787
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_MultiLevelType
	{
		// Token: 0x04001266 RID: 4710
		singleLevel,
		// Token: 0x04001267 RID: 4711
		multilevel,
		// Token: 0x04001268 RID: 4712
		hybridMultilevel
	}
}
