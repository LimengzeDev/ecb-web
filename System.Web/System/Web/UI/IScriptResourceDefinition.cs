using System;
using System.Reflection;

namespace System.Web.UI
{
	// Token: 0x02000268 RID: 616
	internal interface IScriptResourceDefinition
	{
		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x06001D46 RID: 7494
		string Path { get; }

		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x06001D47 RID: 7495
		string DebugPath { get; }

		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x06001D48 RID: 7496
		string CdnPath { get; }

		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x06001D49 RID: 7497
		string CdnDebugPath { get; }

		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x06001D4A RID: 7498
		string CdnPathSecureConnection { get; }

		// Token: 0x17000846 RID: 2118
		// (get) Token: 0x06001D4B RID: 7499
		string CdnDebugPathSecureConnection { get; }

		// Token: 0x17000847 RID: 2119
		// (get) Token: 0x06001D4C RID: 7500
		string ResourceName { get; }

		// Token: 0x17000848 RID: 2120
		// (get) Token: 0x06001D4D RID: 7501
		Assembly ResourceAssembly { get; }
	}
}
