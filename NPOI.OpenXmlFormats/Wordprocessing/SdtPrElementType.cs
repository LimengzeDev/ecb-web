using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000338 RID: 824
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IncludeInSchema = false)]
	[Serializable]
	public enum SdtPrElementType
	{
		// Token: 0x04001339 RID: 4921
		alias,
		// Token: 0x0400133A RID: 4922
		bibliography,
		// Token: 0x0400133B RID: 4923
		citation,
		// Token: 0x0400133C RID: 4924
		comboBox,
		// Token: 0x0400133D RID: 4925
		dataBinding,
		// Token: 0x0400133E RID: 4926
		date,
		// Token: 0x0400133F RID: 4927
		docPartList,
		// Token: 0x04001340 RID: 4928
		docPartObj,
		// Token: 0x04001341 RID: 4929
		dropDownList,
		// Token: 0x04001342 RID: 4930
		equation,
		// Token: 0x04001343 RID: 4931
		group,
		// Token: 0x04001344 RID: 4932
		id,
		// Token: 0x04001345 RID: 4933
		@lock,
		// Token: 0x04001346 RID: 4934
		picture,
		// Token: 0x04001347 RID: 4935
		placeholder,
		// Token: 0x04001348 RID: 4936
		rPr,
		// Token: 0x04001349 RID: 4937
		richText,
		// Token: 0x0400134A RID: 4938
		showingPlcHdr,
		// Token: 0x0400134B RID: 4939
		tag,
		// Token: 0x0400134C RID: 4940
		temporary,
		// Token: 0x0400134D RID: 4941
		text
	}
}
