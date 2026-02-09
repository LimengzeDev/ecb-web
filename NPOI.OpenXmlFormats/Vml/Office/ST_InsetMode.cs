using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005F5 RID: 1525
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = false)]
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:office")]
	[Serializable]
	public enum ST_InsetMode
	{
		// Token: 0x04002729 RID: 10025
		auto,
		// Token: 0x0400272A RID: 10026
		custom
	}
}
