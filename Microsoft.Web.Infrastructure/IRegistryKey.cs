using System;
using System.Security;

namespace Microsoft.Web.Infrastructure
{
	// Token: 0x0200000B RID: 11
	[SecurityCritical]
	internal interface IRegistryKey : IDisposable
	{
		// Token: 0x06000029 RID: 41
		string[] GetSubKeyNames();

		// Token: 0x0600002A RID: 42
		object GetValue(string name);

		// Token: 0x0600002B RID: 43
		IRegistryKey OpenSubKey(string name);
	}
}
