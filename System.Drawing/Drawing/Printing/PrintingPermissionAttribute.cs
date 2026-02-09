using System;
using System.Security;
using System.Security.Permissions;

namespace System.Drawing.Printing
{
	// Token: 0x0200006A RID: 106
	[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
	public sealed class PrintingPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x06000804 RID: 2052 RVA: 0x00020ADC File Offset: 0x0001ECDC
		public PrintingPermissionAttribute(SecurityAction action) : base(action)
		{
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000805 RID: 2053 RVA: 0x00020AE5 File Offset: 0x0001ECE5
		// (set) Token: 0x06000806 RID: 2054 RVA: 0x00020AED File Offset: 0x0001ECED
		public PrintingPermissionLevel Level
		{
			get
			{
				return this.level;
			}
			set
			{
				if (value < PrintingPermissionLevel.NoPrinting || value > PrintingPermissionLevel.AllPrinting)
				{
					throw new ArgumentException(SR.GetString("PrintingPermissionAttributeInvalidPermissionLevel"), "value");
				}
				this.level = value;
			}
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x00020B13 File Offset: 0x0001ED13
		public override IPermission CreatePermission()
		{
			if (base.Unrestricted)
			{
				return new PrintingPermission(PermissionState.Unrestricted);
			}
			return new PrintingPermission(this.level);
		}

		// Token: 0x040006EC RID: 1772
		private PrintingPermissionLevel level;
	}
}
