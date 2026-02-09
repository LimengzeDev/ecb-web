using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000173 RID: 371
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public enum ST_BevelPresetType
	{
		// Token: 0x0400078B RID: 1931
		relaxedInset,
		// Token: 0x0400078C RID: 1932
		circle,
		// Token: 0x0400078D RID: 1933
		slope,
		// Token: 0x0400078E RID: 1934
		cross,
		// Token: 0x0400078F RID: 1935
		angle,
		// Token: 0x04000790 RID: 1936
		softRound,
		// Token: 0x04000791 RID: 1937
		convex,
		// Token: 0x04000792 RID: 1938
		coolSlant,
		// Token: 0x04000793 RID: 1939
		divot,
		// Token: 0x04000794 RID: 1940
		riblet,
		// Token: 0x04000795 RID: 1941
		hardEdge,
		// Token: 0x04000796 RID: 1942
		artDeco
	}
}
