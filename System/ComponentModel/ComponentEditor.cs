using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x02000516 RID: 1302
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public abstract class ComponentEditor
	{
		// Token: 0x0600315E RID: 12638 RVA: 0x000DEDA4 File Offset: 0x000DCFA4
		public bool EditComponent(object component)
		{
			return this.EditComponent(null, component);
		}

		// Token: 0x0600315F RID: 12639
		public abstract bool EditComponent(ITypeDescriptorContext context, object component);
	}
}
