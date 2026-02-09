using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Spreadsheet
{
	// Token: 0x020005FD RID: 1533
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:excel", IsNullable = false)]
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:excel")]
	[Serializable]
	public enum ST_TrueFalseBlank
	{
		// Token: 0x0400274C RID: 10060
		NONE,
		// Token: 0x0400274D RID: 10061
		[XmlEnum("True")]
		@true,
		// Token: 0x0400274E RID: 10062
		t,
		// Token: 0x0400274F RID: 10063
		[XmlEnum("False")]
		@false,
		// Token: 0x04002750 RID: 10064
		f
	}
}
