using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005F4 RID: 1524
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:office")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = false)]
	[Serializable]
	public enum ST_ScreenSize
	{
		// Token: 0x04002722 RID: 10018
		[XmlEnum("544,376")]
		Item544376,
		// Token: 0x04002723 RID: 10019
		[XmlEnum("640,480")]
		Item640480,
		// Token: 0x04002724 RID: 10020
		[XmlEnum("720,512")]
		Item720512,
		// Token: 0x04002725 RID: 10021
		[XmlEnum("800,600")]
		Item800600,
		// Token: 0x04002726 RID: 10022
		[XmlEnum("1024,768")]
		Item1024768,
		// Token: 0x04002727 RID: 10023
		[XmlEnum("1152,862")]
		Item1152862
	}
}
