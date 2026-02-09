using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000C0 RID: 192
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public enum ST_BuiltInUnit
	{
		// Token: 0x04000407 RID: 1031
		hundreds,
		// Token: 0x04000408 RID: 1032
		thousands,
		// Token: 0x04000409 RID: 1033
		tenThousands,
		// Token: 0x0400040A RID: 1034
		hundredThousands,
		// Token: 0x0400040B RID: 1035
		millions,
		// Token: 0x0400040C RID: 1036
		tenMillions,
		// Token: 0x0400040D RID: 1037
		hundredMillions,
		// Token: 0x0400040E RID: 1038
		billions,
		// Token: 0x0400040F RID: 1039
		trillions
	}
}
