using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x02000356 RID: 854
	public interface ICreationHelper
	{
		// Token: 0x06002161 RID: 8545
		IRichTextString CreateRichTextString(string text);

		// Token: 0x06002162 RID: 8546
		IDataFormat CreateDataFormat();

		// Token: 0x06002163 RID: 8547
		IHyperlink CreateHyperlink(HyperlinkType type);

		// Token: 0x06002164 RID: 8548
		IFormulaEvaluator CreateFormulaEvaluator();

		// Token: 0x06002165 RID: 8549
		IClientAnchor CreateClientAnchor();
	}
}
