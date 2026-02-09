using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.ComponentModel.Design
{
	// Token: 0x020005CC RID: 1484
	[ComVisible(true)]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public sealed class ComponentChangingEventArgs : EventArgs
	{
		// Token: 0x17000D4D RID: 3405
		// (get) Token: 0x0600375C RID: 14172 RVA: 0x000EF94B File Offset: 0x000EDB4B
		public object Component
		{
			get
			{
				return this.component;
			}
		}

		// Token: 0x17000D4E RID: 3406
		// (get) Token: 0x0600375D RID: 14173 RVA: 0x000EF953 File Offset: 0x000EDB53
		public MemberDescriptor Member
		{
			get
			{
				return this.member;
			}
		}

		// Token: 0x0600375E RID: 14174 RVA: 0x000EF95B File Offset: 0x000EDB5B
		public ComponentChangingEventArgs(object component, MemberDescriptor member)
		{
			this.component = component;
			this.member = member;
		}

		// Token: 0x04002ACF RID: 10959
		private object component;

		// Token: 0x04002AD0 RID: 10960
		private MemberDescriptor member;
	}
}
