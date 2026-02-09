using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005ED RID: 1517
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = false)]
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:office")]
	[Serializable]
	public enum ST_OLEUpdateMode
	{
		// Token: 0x040026D8 RID: 9944
		Always,
		// Token: 0x040026D9 RID: 9945
		OnCall
	}
}
