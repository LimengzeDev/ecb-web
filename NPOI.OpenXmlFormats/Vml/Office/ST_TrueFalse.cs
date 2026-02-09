using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005D0 RID: 1488
	[XmlType(TypeName = "ST_TrueFalse", Namespace = "urn:schemas-microsoft-com:office:office")]
	[XmlRoot("ST_TrueFalse", Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = false)]
	[Serializable]
	public enum ST_TrueFalse
	{
		// Token: 0x040025FB RID: 9723
		f,
		// Token: 0x040025FC RID: 9724
		t,
		// Token: 0x040025FD RID: 9725
		@true,
		// Token: 0x040025FE RID: 9726
		@false
	}
}
