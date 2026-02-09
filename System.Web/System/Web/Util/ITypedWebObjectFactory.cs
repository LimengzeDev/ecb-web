using System;

namespace System.Web.Util
{
	// Token: 0x02000207 RID: 519
	internal interface ITypedWebObjectFactory : IWebObjectFactory
	{
		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x06001982 RID: 6530
		Type InstantiatedType { get; }
	}
}
