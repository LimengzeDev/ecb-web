using System;
using System.Runtime.InteropServices;
using System.Security.Principal;

namespace System.Security.AccessControl
{
	// Token: 0x0200048C RID: 1164
	[ComVisible(false)]
	public sealed class SemaphoreAuditRule : AuditRule
	{
		// Token: 0x06002B23 RID: 11043 RVA: 0x000C4426 File Offset: 0x000C2626
		public SemaphoreAuditRule(IdentityReference identity, SemaphoreRights eventRights, AuditFlags flags) : this(identity, (int)eventRights, false, InheritanceFlags.None, PropagationFlags.None, flags)
		{
		}

		// Token: 0x06002B24 RID: 11044 RVA: 0x000C4434 File Offset: 0x000C2634
		internal SemaphoreAuditRule(IdentityReference identity, int accessMask, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AuditFlags flags) : base(identity, accessMask, isInherited, inheritanceFlags, propagationFlags, flags)
		{
		}

		// Token: 0x17000A6B RID: 2667
		// (get) Token: 0x06002B25 RID: 11045 RVA: 0x000C4445 File Offset: 0x000C2645
		public SemaphoreRights SemaphoreRights
		{
			get
			{
				return (SemaphoreRights)base.AccessMask;
			}
		}
	}
}
