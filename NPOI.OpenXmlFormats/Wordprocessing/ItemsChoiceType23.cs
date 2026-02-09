using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200032D RID: 813
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IncludeInSchema = false)]
	[Serializable]
	public enum ItemsChoiceType23
	{
		// Token: 0x040012E8 RID: 4840
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMath")]
		oMath,
		// Token: 0x040012E9 RID: 4841
		[XmlEnum("http://schemas.openxmlformats.org/officeDocument/2006/math:oMathPara")]
		oMathPara,
		// Token: 0x040012EA RID: 4842
		bookmarkEnd,
		// Token: 0x040012EB RID: 4843
		bookmarkStart,
		// Token: 0x040012EC RID: 4844
		commentRangeEnd,
		// Token: 0x040012ED RID: 4845
		commentRangeStart,
		// Token: 0x040012EE RID: 4846
		customXml,
		// Token: 0x040012EF RID: 4847
		customXmlDelRangeEnd,
		// Token: 0x040012F0 RID: 4848
		customXmlDelRangeStart,
		// Token: 0x040012F1 RID: 4849
		customXmlInsRangeEnd,
		// Token: 0x040012F2 RID: 4850
		customXmlInsRangeStart,
		// Token: 0x040012F3 RID: 4851
		customXmlMoveFromRangeEnd,
		// Token: 0x040012F4 RID: 4852
		customXmlMoveFromRangeStart,
		// Token: 0x040012F5 RID: 4853
		customXmlMoveToRangeEnd,
		// Token: 0x040012F6 RID: 4854
		customXmlMoveToRangeStart,
		// Token: 0x040012F7 RID: 4855
		del,
		// Token: 0x040012F8 RID: 4856
		ins,
		// Token: 0x040012F9 RID: 4857
		moveFrom,
		// Token: 0x040012FA RID: 4858
		moveFromRangeEnd,
		// Token: 0x040012FB RID: 4859
		moveFromRangeStart,
		// Token: 0x040012FC RID: 4860
		moveTo,
		// Token: 0x040012FD RID: 4861
		moveToRangeEnd,
		// Token: 0x040012FE RID: 4862
		moveToRangeStart,
		// Token: 0x040012FF RID: 4863
		permEnd,
		// Token: 0x04001300 RID: 4864
		permStart,
		// Token: 0x04001301 RID: 4865
		proofErr,
		// Token: 0x04001302 RID: 4866
		sdt,
		// Token: 0x04001303 RID: 4867
		tc
	}
}
