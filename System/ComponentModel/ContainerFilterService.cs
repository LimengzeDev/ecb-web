using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x0200052E RID: 1326
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public abstract class ContainerFilterService
	{
		// Token: 0x06003225 RID: 12837 RVA: 0x000E0968 File Offset: 0x000DEB68
		public virtual ComponentCollection FilterComponents(ComponentCollection components)
		{
			return components;
		}
	}
}
