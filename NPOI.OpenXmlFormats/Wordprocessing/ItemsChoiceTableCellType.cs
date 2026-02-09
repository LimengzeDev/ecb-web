using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200066C RID: 1644
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IncludeInSchema = false)]
	[Serializable]
	public enum ItemsChoiceTableCellType
	{
		// Token: 0x04002BA5 RID: 11173
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMath")]
		oMath,
		// Token: 0x04002BA6 RID: 11174
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMathPara")]
		oMathPara,
		// Token: 0x04002BA7 RID: 11175
		altChunk,
		// Token: 0x04002BA8 RID: 11176
		bookmarkEnd,
		// Token: 0x04002BA9 RID: 11177
		bookmarkStart,
		// Token: 0x04002BAA RID: 11178
		commentRangeEnd,
		// Token: 0x04002BAB RID: 11179
		commentRangeStart,
		// Token: 0x04002BAC RID: 11180
		customXml,
		// Token: 0x04002BAD RID: 11181
		customXmlDelRangeEnd,
		// Token: 0x04002BAE RID: 11182
		customXmlDelRangeStart,
		// Token: 0x04002BAF RID: 11183
		customXmlInsRangeEnd,
		// Token: 0x04002BB0 RID: 11184
		customXmlInsRangeStart,
		// Token: 0x04002BB1 RID: 11185
		customXmlMoveFromRangeEnd,
		// Token: 0x04002BB2 RID: 11186
		customXmlMoveFromRangeStart,
		// Token: 0x04002BB3 RID: 11187
		customXmlMoveToRangeEnd,
		// Token: 0x04002BB4 RID: 11188
		customXmlMoveToRangeStart,
		// Token: 0x04002BB5 RID: 11189
		del,
		// Token: 0x04002BB6 RID: 11190
		ins,
		// Token: 0x04002BB7 RID: 11191
		moveFrom,
		// Token: 0x04002BB8 RID: 11192
		moveFromRangeEnd,
		// Token: 0x04002BB9 RID: 11193
		moveFromRangeStart,
		// Token: 0x04002BBA RID: 11194
		moveTo,
		// Token: 0x04002BBB RID: 11195
		moveToRangeEnd,
		// Token: 0x04002BBC RID: 11196
		moveToRangeStart,
		// Token: 0x04002BBD RID: 11197
		p,
		// Token: 0x04002BBE RID: 11198
		permEnd,
		// Token: 0x04002BBF RID: 11199
		permStart,
		// Token: 0x04002BC0 RID: 11200
		proofErr,
		// Token: 0x04002BC1 RID: 11201
		sdt,
		// Token: 0x04002BC2 RID: 11202
		tbl
	}
}
