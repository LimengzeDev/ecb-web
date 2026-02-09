using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.ComponentModel.Design.Serialization
{
	// Token: 0x02000604 RID: 1540
	[ComVisible(true)]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public abstract class DesignerLoader
	{
		// Token: 0x17000D83 RID: 3459
		// (get) Token: 0x06003894 RID: 14484 RVA: 0x000F1046 File Offset: 0x000EF246
		public virtual bool Loading
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06003895 RID: 14485
		public abstract void BeginLoad(IDesignerLoaderHost host);

		// Token: 0x06003896 RID: 14486
		public abstract void Dispose();

		// Token: 0x06003897 RID: 14487 RVA: 0x000F1049 File Offset: 0x000EF249
		public virtual void Flush()
		{
		}
	}
}
