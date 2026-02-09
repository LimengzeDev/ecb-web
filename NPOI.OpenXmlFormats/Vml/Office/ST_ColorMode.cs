using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005D5 RID: 1493
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = false)]
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:office")]
	[Serializable]
	public enum ST_ColorMode
	{
		// Token: 0x04002637 RID: 9783
		auto,
		// Token: 0x04002638 RID: 9784
		custom
	}
}
