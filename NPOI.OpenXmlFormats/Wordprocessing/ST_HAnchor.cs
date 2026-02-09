using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000302 RID: 770
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public enum ST_HAnchor
	{
		// Token: 0x040011EF RID: 4591
		text,
		// Token: 0x040011F0 RID: 4592
		margin,
		// Token: 0x040011F1 RID: 4593
		page
	}
}
