using System;

namespace System.ComponentModel.Design
{
	// Token: 0x020005EE RID: 1518
	public interface IHelpService
	{
		// Token: 0x0600381D RID: 14365
		void AddContextAttribute(string name, string value, HelpKeywordType keywordType);

		// Token: 0x0600381E RID: 14366
		void ClearContextAttributes();

		// Token: 0x0600381F RID: 14367
		IHelpService CreateLocalContext(HelpContextType contextType);

		// Token: 0x06003820 RID: 14368
		void RemoveContextAttribute(string name, string value);

		// Token: 0x06003821 RID: 14369
		void RemoveLocalContext(IHelpService localContext);

		// Token: 0x06003822 RID: 14370
		void ShowHelpFromKeyword(string helpKeyword);

		// Token: 0x06003823 RID: 14371
		void ShowHelpFromUrl(string helpUrl);
	}
}
