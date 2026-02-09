using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.ComponentModel.Design
{
	// Token: 0x020005D4 RID: 1492
	[ComVisible(true)]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class DesignerTransactionCloseEventArgs : EventArgs
	{
		// Token: 0x06003785 RID: 14213 RVA: 0x000EFBFF File Offset: 0x000EDDFF
		[Obsolete("This constructor is obsolete. Use DesignerTransactionCloseEventArgs(bool, bool) instead.  http://go.microsoft.com/fwlink/?linkid=14202")]
		public DesignerTransactionCloseEventArgs(bool commit) : this(commit, true)
		{
		}

		// Token: 0x06003786 RID: 14214 RVA: 0x000EFC09 File Offset: 0x000EDE09
		public DesignerTransactionCloseEventArgs(bool commit, bool lastTransaction)
		{
			this.commit = commit;
			this.lastTransaction = lastTransaction;
		}

		// Token: 0x17000D57 RID: 3415
		// (get) Token: 0x06003787 RID: 14215 RVA: 0x000EFC1F File Offset: 0x000EDE1F
		public bool TransactionCommitted
		{
			get
			{
				return this.commit;
			}
		}

		// Token: 0x17000D58 RID: 3416
		// (get) Token: 0x06003788 RID: 14216 RVA: 0x000EFC27 File Offset: 0x000EDE27
		public bool LastTransaction
		{
			get
			{
				return this.lastTransaction;
			}
		}

		// Token: 0x04002ADA RID: 10970
		private bool commit;

		// Token: 0x04002ADB RID: 10971
		private bool lastTransaction;
	}
}
