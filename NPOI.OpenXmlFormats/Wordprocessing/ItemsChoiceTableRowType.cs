using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200067C RID: 1660
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IncludeInSchema = false)]
	[Serializable]
	public enum ItemsChoiceTableRowType
	{
		// Token: 0x04002C09 RID: 11273
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMath")]
		oMath,
		// Token: 0x04002C0A RID: 11274
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMathPara")]
		oMathPara,
		// Token: 0x04002C0B RID: 11275
		bookmarkEnd,
		// Token: 0x04002C0C RID: 11276
		bookmarkStart,
		// Token: 0x04002C0D RID: 11277
		commentRangeEnd,
		// Token: 0x04002C0E RID: 11278
		commentRangeStart,
		// Token: 0x04002C0F RID: 11279
		customXml,
		// Token: 0x04002C10 RID: 11280
		customXmlDelRangeEnd,
		// Token: 0x04002C11 RID: 11281
		customXmlDelRangeStart,
		// Token: 0x04002C12 RID: 11282
		customXmlInsRangeEnd,
		// Token: 0x04002C13 RID: 11283
		customXmlInsRangeStart,
		// Token: 0x04002C14 RID: 11284
		customXmlMoveFromRangeEnd,
		// Token: 0x04002C15 RID: 11285
		customXmlMoveFromRangeStart,
		// Token: 0x04002C16 RID: 11286
		customXmlMoveToRangeEnd,
		// Token: 0x04002C17 RID: 11287
		customXmlMoveToRangeStart,
		// Token: 0x04002C18 RID: 11288
		del,
		// Token: 0x04002C19 RID: 11289
		ins,
		// Token: 0x04002C1A RID: 11290
		moveFrom,
		// Token: 0x04002C1B RID: 11291
		moveFromRangeEnd,
		// Token: 0x04002C1C RID: 11292
		moveFromRangeStart,
		// Token: 0x04002C1D RID: 11293
		moveTo,
		// Token: 0x04002C1E RID: 11294
		moveToRangeEnd,
		// Token: 0x04002C1F RID: 11295
		moveToRangeStart,
		// Token: 0x04002C20 RID: 11296
		permEnd,
		// Token: 0x04002C21 RID: 11297
		permStart,
		// Token: 0x04002C22 RID: 11298
		proofErr,
		// Token: 0x04002C23 RID: 11299
		sdt,
		// Token: 0x04002C24 RID: 11300
		tc
	}
}
