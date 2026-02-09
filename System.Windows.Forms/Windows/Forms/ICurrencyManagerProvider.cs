using System;

namespace System.Windows.Forms
{
	// Token: 0x0200027B RID: 635
	[SRDescription("ICurrencyManagerProviderDescr")]
	public interface ICurrencyManagerProvider
	{
		// Token: 0x1700094D RID: 2381
		// (get) Token: 0x06002648 RID: 9800
		CurrencyManager CurrencyManager { get; }

		// Token: 0x06002649 RID: 9801
		CurrencyManager GetRelatedCurrencyManager(string dataMember);
	}
}
