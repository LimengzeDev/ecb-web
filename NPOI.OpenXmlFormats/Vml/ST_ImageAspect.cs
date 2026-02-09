using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml
{
	// Token: 0x020005A7 RID: 1447
	[XmlType(Namespace = "urn:schemas-microsoft-com:vml")]
	[Serializable]
	public enum ST_ImageAspect
	{
		// Token: 0x04002408 RID: 9224
		ignore,
		// Token: 0x04002409 RID: 9225
		atMost,
		// Token: 0x0400240A RID: 9226
		atLeast
	}
}
