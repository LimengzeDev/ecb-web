using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005D7 RID: 1495
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:office")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = false)]
	[Serializable]
	public enum ST_Angle
	{
		// Token: 0x0400264F RID: 9807
		any,
		// Token: 0x04002650 RID: 9808
		[XmlEnum("30")]
		Item30,
		// Token: 0x04002651 RID: 9809
		[XmlEnum("45")]
		Item45,
		// Token: 0x04002652 RID: 9810
		[XmlEnum("60")]
		Item60,
		// Token: 0x04002653 RID: 9811
		[XmlEnum("90")]
		Item90,
		// Token: 0x04002654 RID: 9812
		auto
	}
}
