using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001B3 RID: 435
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public enum ST_Style
	{
		// Token: 0x04000907 RID: 2311
		p,
		// Token: 0x04000908 RID: 2312
		b,
		// Token: 0x04000909 RID: 2313
		i,
		// Token: 0x0400090A RID: 2314
		bi
	}
}
