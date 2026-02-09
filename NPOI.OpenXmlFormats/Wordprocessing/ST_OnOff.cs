using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200029D RID: 669
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_OnOff
	{
		// Token: 0x04000F88 RID: 3976
		off,
		// Token: 0x04000F89 RID: 3977
		on,
		// Token: 0x04000F8A RID: 3978
		[XmlEnum("true")]
		True,
		// Token: 0x04000F8B RID: 3979
		[XmlEnum("false")]
		False
	}
}
