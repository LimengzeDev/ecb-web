using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml
{
	// Token: 0x020005B3 RID: 1459
	[XmlType(Namespace = "urn:schemas-microsoft-com:vml")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:vml", IsNullable = false)]
	[Serializable]
	public enum ST_StrokeLineStyle
	{
		// Token: 0x040024A6 RID: 9382
		single,
		// Token: 0x040024A7 RID: 9383
		thinThin,
		// Token: 0x040024A8 RID: 9384
		thinThick,
		// Token: 0x040024A9 RID: 9385
		thickThin,
		// Token: 0x040024AA RID: 9386
		thickBetweenThin
	}
}
