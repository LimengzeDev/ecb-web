using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002D5 RID: 725
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_DocPartBehavior
	{
		// Token: 0x040010EF RID: 4335
		content,
		// Token: 0x040010F0 RID: 4336
		p,
		// Token: 0x040010F1 RID: 4337
		pg
	}
}
