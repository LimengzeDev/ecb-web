using System;
using System.Security;
using Microsoft.Win32;

namespace Microsoft.Web.Infrastructure
{
	// Token: 0x0200000C RID: 12
	[SecurityCritical]
	internal sealed class RegistryKeyWrapper : IRegistryKey, IDisposable
	{
		// Token: 0x0600002C RID: 44 RVA: 0x000028F0 File Offset: 0x00000AF0
		public RegistryKeyWrapper(RegistryKey registryKey)
		{
			this._registryKey = registryKey;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x000028FF File Offset: 0x00000AFF
		[SecuritySafeCritical]
		public void Dispose()
		{
			this._registryKey.Dispose();
		}

		// Token: 0x0600002E RID: 46 RVA: 0x0000290C File Offset: 0x00000B0C
		[SecurityCritical]
		public string[] GetSubKeyNames()
		{
			return this._registryKey.GetSubKeyNames();
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002919 File Offset: 0x00000B19
		[SecurityCritical]
		public object GetValue(string name)
		{
			return this._registryKey.GetValue(name);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002928 File Offset: 0x00000B28
		[SecurityCritical]
		public IRegistryKey OpenSubKey(string name)
		{
			RegistryKey registryKey = this._registryKey.OpenSubKey(name);
			if (registryKey == null)
			{
				return null;
			}
			return new RegistryKeyWrapper(registryKey);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x0000294D File Offset: 0x00000B4D
		[SecuritySafeCritical]
		public override string ToString()
		{
			return this._registryKey.ToString();
		}

		// Token: 0x04000014 RID: 20
		private readonly RegistryKey _registryKey;
	}
}
