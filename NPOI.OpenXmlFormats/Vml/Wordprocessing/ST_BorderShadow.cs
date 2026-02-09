using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Wordprocessing
{
	// Token: 0x02000603 RID: 1539
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:word")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:word", IsNullable = false)]
	[Serializable]
	public enum ST_BorderShadow
	{
		// Token: 0x040027D1 RID: 10193
		t,
		// Token: 0x040027D2 RID: 10194
		@true,
		// Token: 0x040027D3 RID: 10195
		f,
		// Token: 0x040027D4 RID: 10196
		@false
	}
}
