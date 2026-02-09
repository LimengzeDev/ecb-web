using System;
using System.Web.UI.WebControls;

namespace System.Web.UI
{
	// Token: 0x020002B6 RID: 694
	public interface IStyleSheet
	{
		// Token: 0x06001FC9 RID: 8137
		void CreateStyleRule(Style style, IUrlResolutionService urlResolver, string selector);

		// Token: 0x06001FCA RID: 8138
		void RegisterStyle(Style style, IUrlResolutionService urlResolver);
	}
}
