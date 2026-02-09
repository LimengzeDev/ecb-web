using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.ComponentModel.Design
{
	// Token: 0x020005CA RID: 1482
	[ComVisible(true)]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public sealed class ComponentChangedEventArgs : EventArgs
	{
		// Token: 0x17000D49 RID: 3401
		// (get) Token: 0x06003753 RID: 14163 RVA: 0x000EF906 File Offset: 0x000EDB06
		public object Component
		{
			get
			{
				return this.component;
			}
		}

		// Token: 0x17000D4A RID: 3402
		// (get) Token: 0x06003754 RID: 14164 RVA: 0x000EF90E File Offset: 0x000EDB0E
		public MemberDescriptor Member
		{
			get
			{
				return this.member;
			}
		}

		// Token: 0x17000D4B RID: 3403
		// (get) Token: 0x06003755 RID: 14165 RVA: 0x000EF916 File Offset: 0x000EDB16
		public object NewValue
		{
			get
			{
				return this.newValue;
			}
		}

		// Token: 0x17000D4C RID: 3404
		// (get) Token: 0x06003756 RID: 14166 RVA: 0x000EF91E File Offset: 0x000EDB1E
		public object OldValue
		{
			get
			{
				return this.oldValue;
			}
		}

		// Token: 0x06003757 RID: 14167 RVA: 0x000EF926 File Offset: 0x000EDB26
		public ComponentChangedEventArgs(object component, MemberDescriptor member, object oldValue, object newValue)
		{
			this.component = component;
			this.member = member;
			this.oldValue = oldValue;
			this.newValue = newValue;
		}

		// Token: 0x04002ACB RID: 10955
		private object component;

		// Token: 0x04002ACC RID: 10956
		private MemberDescriptor member;

		// Token: 0x04002ACD RID: 10957
		private object oldValue;

		// Token: 0x04002ACE RID: 10958
		private object newValue;
	}
}
