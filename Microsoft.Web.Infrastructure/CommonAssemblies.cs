using System;
using System.Reflection;
using System.Security;
using System.Web;

namespace Microsoft.Web.Infrastructure
{
	// Token: 0x02000003 RID: 3
	[SecurityCritical]
	internal static class CommonAssemblies
	{
		// Token: 0x04000002 RID: 2
		internal static readonly Assembly MicrosoftWebInfrastructure = typeof(CommonAssemblies).Assembly;

		// Token: 0x04000003 RID: 3
		internal static readonly Assembly mscorlib = typeof(object).Assembly;

		// Token: 0x04000004 RID: 4
		internal static readonly Assembly System = typeof(Uri).Assembly;

		// Token: 0x04000005 RID: 5
		internal static readonly Assembly SystemWeb = typeof(HttpContext).Assembly;
	}
}
