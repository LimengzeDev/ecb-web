using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000653 RID: 1619
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IncludeInSchema = false)]
	[Serializable]
	public enum ItemsChoiceType30
	{
		// Token: 0x04002B30 RID: 11056
		bookmarkEnd,
		// Token: 0x04002B31 RID: 11057
		bookmarkStart,
		// Token: 0x04002B32 RID: 11058
		commentRangeEnd,
		// Token: 0x04002B33 RID: 11059
		commentRangeStart,
		// Token: 0x04002B34 RID: 11060
		customXmlDelRangeEnd,
		// Token: 0x04002B35 RID: 11061
		customXmlDelRangeStart,
		// Token: 0x04002B36 RID: 11062
		customXmlInsRangeEnd,
		// Token: 0x04002B37 RID: 11063
		customXmlInsRangeStart,
		// Token: 0x04002B38 RID: 11064
		customXmlMoveFromRangeEnd,
		// Token: 0x04002B39 RID: 11065
		customXmlMoveFromRangeStart,
		// Token: 0x04002B3A RID: 11066
		customXmlMoveToRangeEnd,
		// Token: 0x04002B3B RID: 11067
		customXmlMoveToRangeStart,
		// Token: 0x04002B3C RID: 11068
		moveFromRangeEnd,
		// Token: 0x04002B3D RID: 11069
		moveFromRangeStart,
		// Token: 0x04002B3E RID: 11070
		moveToRangeEnd,
		// Token: 0x04002B3F RID: 11071
		moveToRangeStart
	}
}
