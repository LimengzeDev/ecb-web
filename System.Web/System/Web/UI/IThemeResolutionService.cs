using System;

namespace System.Web.UI
{
	// Token: 0x020002B8 RID: 696
	public interface IThemeResolutionService
	{
		// Token: 0x06001FCC RID: 8140
		ThemeProvider[] GetAllThemeProviders();

		// Token: 0x06001FCD RID: 8141
		ThemeProvider GetThemeProvider();

		// Token: 0x06001FCE RID: 8142
		ThemeProvider GetStylesheetThemeProvider();
	}
}
