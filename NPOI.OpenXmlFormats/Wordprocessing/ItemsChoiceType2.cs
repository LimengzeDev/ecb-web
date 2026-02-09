using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000660 RID: 1632
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IncludeInSchema = false)]
	[Serializable]
	public enum ItemsChoiceType2
	{
		// Token: 0x04002B76 RID: 11126
		cantSplit,
		// Token: 0x04002B77 RID: 11127
		cnfStyle,
		// Token: 0x04002B78 RID: 11128
		divId,
		// Token: 0x04002B79 RID: 11129
		gridAfter,
		// Token: 0x04002B7A RID: 11130
		gridBefore,
		// Token: 0x04002B7B RID: 11131
		hidden,
		// Token: 0x04002B7C RID: 11132
		jc,
		// Token: 0x04002B7D RID: 11133
		tblCellSpacing,
		// Token: 0x04002B7E RID: 11134
		tblHeader,
		// Token: 0x04002B7F RID: 11135
		trHeight,
		// Token: 0x04002B80 RID: 11136
		wAfter,
		// Token: 0x04002B81 RID: 11137
		wBefore
	}
}
