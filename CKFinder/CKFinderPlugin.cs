using System;
using CKFinder.Connector;

namespace CKFinder
{
	// Token: 0x0200002B RID: 43
	public interface CKFinderPlugin
	{
		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000C9 RID: 201
		string JavascriptPlugins { get; }

		// Token: 0x060000CA RID: 202
		void Init(CKFinderEvent CKFinderEvent);
	}
}
