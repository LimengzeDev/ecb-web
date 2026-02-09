using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005D4 RID: 1492
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = false)]
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:office")]
	[Serializable]
	public enum ST_ExtrusionPlane
	{
		// Token: 0x04002633 RID: 9779
		XY,
		// Token: 0x04002634 RID: 9780
		ZX,
		// Token: 0x04002635 RID: 9781
		YZ
	}
}
