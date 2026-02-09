using System;

namespace System.ComponentModel
{
	// Token: 0x02000565 RID: 1381
	public interface INestedSite : ISite, IServiceProvider
	{
		// Token: 0x17000C9C RID: 3228
		// (get) Token: 0x0600339F RID: 13215
		string FullName { get; }
	}
}
