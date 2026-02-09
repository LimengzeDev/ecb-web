using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200060B RID: 1547
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IncludeInSchema = false)]
	[Serializable]
	public enum ParagraphItemsChoiceType
	{
		// Token: 0x040027FB RID: 10235
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMath")]
		oMath,
		// Token: 0x040027FC RID: 10236
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMathPara")]
		oMathPara,
		// Token: 0x040027FD RID: 10237
		bookmarkEnd,
		// Token: 0x040027FE RID: 10238
		bookmarkStart,
		// Token: 0x040027FF RID: 10239
		commentRangeEnd,
		// Token: 0x04002800 RID: 10240
		commentRangeStart,
		// Token: 0x04002801 RID: 10241
		customXml,
		// Token: 0x04002802 RID: 10242
		customXmlDelRangeEnd,
		// Token: 0x04002803 RID: 10243
		customXmlDelRangeStart,
		// Token: 0x04002804 RID: 10244
		customXmlInsRangeEnd,
		// Token: 0x04002805 RID: 10245
		customXmlInsRangeStart,
		// Token: 0x04002806 RID: 10246
		customXmlMoveFromRangeEnd,
		// Token: 0x04002807 RID: 10247
		customXmlMoveFromRangeStart,
		// Token: 0x04002808 RID: 10248
		customXmlMoveToRangeEnd,
		// Token: 0x04002809 RID: 10249
		customXmlMoveToRangeStart,
		// Token: 0x0400280A RID: 10250
		del,
		// Token: 0x0400280B RID: 10251
		fldSimple,
		// Token: 0x0400280C RID: 10252
		hyperlink,
		// Token: 0x0400280D RID: 10253
		ins,
		// Token: 0x0400280E RID: 10254
		moveFrom,
		// Token: 0x0400280F RID: 10255
		moveFromRangeEnd,
		// Token: 0x04002810 RID: 10256
		moveFromRangeStart,
		// Token: 0x04002811 RID: 10257
		moveTo,
		// Token: 0x04002812 RID: 10258
		moveToRangeEnd,
		// Token: 0x04002813 RID: 10259
		moveToRangeStart,
		// Token: 0x04002814 RID: 10260
		permEnd,
		// Token: 0x04002815 RID: 10261
		permStart,
		// Token: 0x04002816 RID: 10262
		proofErr,
		// Token: 0x04002817 RID: 10263
		r,
		// Token: 0x04002818 RID: 10264
		sdt,
		// Token: 0x04002819 RID: 10265
		smartTag,
		// Token: 0x0400281A RID: 10266
		subDoc
	}
}
