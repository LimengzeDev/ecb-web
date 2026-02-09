using System;
using System.Security.Permissions;

namespace System.ComponentModel.Design.Serialization
{
	// Token: 0x02000610 RID: 1552
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class ResolveNameEventArgs : EventArgs
	{
		// Token: 0x060038D4 RID: 14548 RVA: 0x000F164E File Offset: 0x000EF84E
		public ResolveNameEventArgs(string name)
		{
			this.name = name;
			this.value = null;
		}

		// Token: 0x17000D93 RID: 3475
		// (get) Token: 0x060038D5 RID: 14549 RVA: 0x000F1664 File Offset: 0x000EF864
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x17000D94 RID: 3476
		// (get) Token: 0x060038D6 RID: 14550 RVA: 0x000F166C File Offset: 0x000EF86C
		// (set) Token: 0x060038D7 RID: 14551 RVA: 0x000F1674 File Offset: 0x000EF874
		public object Value
		{
			get
			{
				return this.value;
			}
			set
			{
				this.value = value;
			}
		}

		// Token: 0x04002B5C RID: 11100
		private string name;

		// Token: 0x04002B5D RID: 11101
		private object value;
	}
}
