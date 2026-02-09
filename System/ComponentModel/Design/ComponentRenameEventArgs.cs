using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.ComponentModel.Design
{
	// Token: 0x020005D0 RID: 1488
	[ComVisible(true)]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class ComponentRenameEventArgs : EventArgs
	{
		// Token: 0x17000D50 RID: 3408
		// (get) Token: 0x06003769 RID: 14185 RVA: 0x000EF988 File Offset: 0x000EDB88
		public object Component
		{
			get
			{
				return this.component;
			}
		}

		// Token: 0x17000D51 RID: 3409
		// (get) Token: 0x0600376A RID: 14186 RVA: 0x000EF990 File Offset: 0x000EDB90
		public virtual string OldName
		{
			get
			{
				return this.oldName;
			}
		}

		// Token: 0x17000D52 RID: 3410
		// (get) Token: 0x0600376B RID: 14187 RVA: 0x000EF998 File Offset: 0x000EDB98
		public virtual string NewName
		{
			get
			{
				return this.newName;
			}
		}

		// Token: 0x0600376C RID: 14188 RVA: 0x000EF9A0 File Offset: 0x000EDBA0
		public ComponentRenameEventArgs(object component, string oldName, string newName)
		{
			this.oldName = oldName;
			this.newName = newName;
			this.component = component;
		}

		// Token: 0x04002AD2 RID: 10962
		private object component;

		// Token: 0x04002AD3 RID: 10963
		private string oldName;

		// Token: 0x04002AD4 RID: 10964
		private string newName;
	}
}
