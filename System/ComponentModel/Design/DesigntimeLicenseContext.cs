using System;
using System.Collections;
using System.Reflection;
using System.Security.Permissions;

namespace System.ComponentModel.Design
{
	// Token: 0x020005D8 RID: 1496
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class DesigntimeLicenseContext : LicenseContext
	{
		// Token: 0x17000D5C RID: 3420
		// (get) Token: 0x060037A4 RID: 14244 RVA: 0x000EFE22 File Offset: 0x000EE022
		public override LicenseUsageMode UsageMode
		{
			get
			{
				return LicenseUsageMode.Designtime;
			}
		}

		// Token: 0x060037A5 RID: 14245 RVA: 0x000EFE25 File Offset: 0x000EE025
		public override string GetSavedLicenseKey(Type type, Assembly resourceAssembly)
		{
			return null;
		}

		// Token: 0x060037A6 RID: 14246 RVA: 0x000EFE28 File Offset: 0x000EE028
		public override void SetSavedLicenseKey(Type type, string key)
		{
			this.savedLicenseKeys[type.AssemblyQualifiedName] = key;
		}

		// Token: 0x04002ADC RID: 10972
		internal Hashtable savedLicenseKeys = new Hashtable();
	}
}
