using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml.Spreadsheet
{
	// Token: 0x020005FE RID: 1534
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:excel")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:excel", IsNullable = false)]
	[Serializable]
	public enum ST_CF
	{
		// Token: 0x04002752 RID: 10066
		PictOld,
		// Token: 0x04002753 RID: 10067
		Pict,
		// Token: 0x04002754 RID: 10068
		Bitmap,
		// Token: 0x04002755 RID: 10069
		PictPrint,
		// Token: 0x04002756 RID: 10070
		PictScreen
	}
}
