using System;
using System.Web.UI;

namespace System.Web.Compilation
{
	// Token: 0x020007F2 RID: 2034
	internal class ApplicationFileCodeDomTreeGenerator : BaseCodeDomTreeGenerator
	{
		// Token: 0x060060F9 RID: 24825 RVA: 0x0014E536 File Offset: 0x0014C736
		internal ApplicationFileCodeDomTreeGenerator(ApplicationFileParser appParser) : base(appParser)
		{
			this._appParser = appParser;
		}

		// Token: 0x17001B91 RID: 7057
		// (get) Token: 0x060060FA RID: 24826 RVA: 0x000098C3 File Offset: 0x00007AC3
		protected override bool IsGlobalAsaxGenerator
		{
			get
			{
				return true;
			}
		}

		// Token: 0x04003269 RID: 12905
		protected ApplicationFileParser _appParser;
	}
}
