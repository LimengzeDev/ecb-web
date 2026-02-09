using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml
{
	// Token: 0x020005CB RID: 1483
	[XmlType(Namespace = "urn:schemas-microsoft-com:vml")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:vml", IsNullable = false)]
	[Serializable]
	public enum ST_EditAs
	{
		// Token: 0x040025CD RID: 9677
		canvas,
		// Token: 0x040025CE RID: 9678
		orgchart,
		// Token: 0x040025CF RID: 9679
		radial,
		// Token: 0x040025D0 RID: 9680
		cycle,
		// Token: 0x040025D1 RID: 9681
		stacked,
		// Token: 0x040025D2 RID: 9682
		venn,
		// Token: 0x040025D3 RID: 9683
		bullseye
	}
}
