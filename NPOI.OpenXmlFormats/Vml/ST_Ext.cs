using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Vml
{
	// Token: 0x020005CD RID: 1485
	[XmlType(Namespace = "urn:schemas-microsoft-com:vml")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:vml", IsNullable = false)]
	[Serializable]
	public enum ST_Ext
	{
		// Token: 0x040025DA RID: 9690
		NONE,
		// Token: 0x040025DB RID: 9691
		view,
		// Token: 0x040025DC RID: 9692
		edit,
		// Token: 0x040025DD RID: 9693
		backwardCompatible
	}
}
