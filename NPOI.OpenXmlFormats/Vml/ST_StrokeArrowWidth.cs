using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml
{
	// Token: 0x020005B7 RID: 1463
	[XmlType(Namespace = "urn:schemas-microsoft-com:vml")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:vml", IsNullable = false)]
	[Serializable]
	public enum ST_StrokeArrowWidth
	{
		// Token: 0x040024BB RID: 9403
		narrow,
		// Token: 0x040024BC RID: 9404
		medium,
		// Token: 0x040024BD RID: 9405
		wide
	}
}
