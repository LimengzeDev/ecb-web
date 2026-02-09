using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x020001C9 RID: 457
	public interface CreationHelper
	{
		// Token: 0x06001148 RID: 4424
		RichTextString CreateRichTextString(string text);

		// Token: 0x06001149 RID: 4425
		DataFormat CreateDataFormat();

		// Token: 0x0600114A RID: 4426
		Hyperlink CreateHyperlink(HyperlinkType type);

		// Token: 0x0600114B RID: 4427
		FormulaEvaluator CreateFormulaEvaluator();

		// Token: 0x0600114C RID: 4428
		ClientAnchor CreateClientAnchor();
	}
}
