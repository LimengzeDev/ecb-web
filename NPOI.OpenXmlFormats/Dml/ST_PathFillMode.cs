using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000405 RID: 1029
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public enum ST_PathFillMode
	{
		// Token: 0x04001A36 RID: 6710
		none,
		// Token: 0x04001A37 RID: 6711
		norm,
		// Token: 0x04001A38 RID: 6712
		lighten,
		// Token: 0x04001A39 RID: 6713
		lightenLess,
		// Token: 0x04001A3A RID: 6714
		darken,
		// Token: 0x04001A3B RID: 6715
		darkenLess
	}
}
