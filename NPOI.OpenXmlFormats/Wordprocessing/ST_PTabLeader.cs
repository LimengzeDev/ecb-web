using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200034D RID: 845
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_PTabLeader
	{
		// Token: 0x040013B8 RID: 5048
		none,
		// Token: 0x040013B9 RID: 5049
		dot,
		// Token: 0x040013BA RID: 5050
		hyphen,
		// Token: 0x040013BB RID: 5051
		underscore,
		// Token: 0x040013BC RID: 5052
		middleDot
	}
}
