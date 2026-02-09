using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000345 RID: 837
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_Lock
	{
		// Token: 0x04001395 RID: 5013
		sdtLocked,
		// Token: 0x04001396 RID: 5014
		contentLocked,
		// Token: 0x04001397 RID: 5015
		unlocked,
		// Token: 0x04001398 RID: 5016
		sdtContentLocked
	}
}
