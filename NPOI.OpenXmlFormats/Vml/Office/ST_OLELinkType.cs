using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Office
{
	// Token: 0x020005EA RID: 1514
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:office", IsNullable = false)]
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:office")]
	[Serializable]
	public enum ST_OLELinkType
	{
		// Token: 0x040026CE RID: 9934
		Picture,
		// Token: 0x040026CF RID: 9935
		Bitmap,
		// Token: 0x040026D0 RID: 9936
		EnhancedMetaFile
	}
}
