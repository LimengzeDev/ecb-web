using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005F8 RID: 1528
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = false)]
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:office")]
	[Serializable]
	public enum ST_HrAlign
	{
		// Token: 0x04002736 RID: 10038
		left,
		// Token: 0x04002737 RID: 10039
		right,
		// Token: 0x04002738 RID: 10040
		center
	}
}
