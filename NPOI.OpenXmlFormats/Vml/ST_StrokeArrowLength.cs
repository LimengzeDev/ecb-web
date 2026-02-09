using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml
{
	// Token: 0x020005B8 RID: 1464
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:vml", IsNullable = false)]
	[XmlType(Namespace = "urn:schemas-microsoft-com:vml")]
	[Serializable]
	public enum ST_StrokeArrowLength
	{
		// Token: 0x040024BF RID: 9407
		@short,
		// Token: 0x040024C0 RID: 9408
		medium,
		// Token: 0x040024C1 RID: 9409
		@long
	}
}
