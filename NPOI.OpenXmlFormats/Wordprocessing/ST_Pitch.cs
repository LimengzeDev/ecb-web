using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002E6 RID: 742
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_Pitch
	{
		// Token: 0x04001154 RID: 4436
		@fixed,
		// Token: 0x04001155 RID: 4437
		variable,
		// Token: 0x04001156 RID: 4438
		@default
	}
}
