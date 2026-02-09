using System;
using System.Reflection;

namespace System.Web.UI
{
	// Token: 0x02000267 RID: 615
	internal interface IScriptResourceMapping
	{
		// Token: 0x06001D44 RID: 7492
		IScriptResourceDefinition GetDefinition(string resourceName);

		// Token: 0x06001D45 RID: 7493
		IScriptResourceDefinition GetDefinition(string resourceName, Assembly resourceAssembly);
	}
}
