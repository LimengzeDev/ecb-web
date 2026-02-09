using System;
using System.Security;
using System.Security.Permissions;

namespace System.Transactions
{
	// Token: 0x0200007B RID: 123
	[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
	public sealed class DistributedTransactionPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060003A9 RID: 937 RVA: 0x000134F0 File Offset: 0x000128F0
		// (set) Token: 0x060003AA RID: 938 RVA: 0x00013504 File Offset: 0x00012904
		public new bool Unrestricted
		{
			get
			{
				return this.unrestricted;
			}
			set
			{
				this.unrestricted = value;
			}
		}

		// Token: 0x060003AB RID: 939 RVA: 0x00013518 File Offset: 0x00012918
		public DistributedTransactionPermissionAttribute(SecurityAction action) : base(action)
		{
		}

		// Token: 0x060003AC RID: 940 RVA: 0x0001352C File Offset: 0x0001292C
		public override IPermission CreatePermission()
		{
			if (this.Unrestricted)
			{
				return new DistributedTransactionPermission(PermissionState.Unrestricted);
			}
			return new DistributedTransactionPermission(PermissionState.None);
		}

		// Token: 0x040000F8 RID: 248
		private bool unrestricted;
	}
}
