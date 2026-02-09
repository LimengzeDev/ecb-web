using System;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Threading;
using Microsoft.Win32.SafeHandles;

namespace System.Security.AccessControl
{
	// Token: 0x0200048D RID: 1165
	[ComVisible(false)]
	public sealed class SemaphoreSecurity : NativeObjectSecurity
	{
		// Token: 0x06002B26 RID: 11046 RVA: 0x000C444D File Offset: 0x000C264D
		public SemaphoreSecurity() : base(true, ResourceType.KernelObject)
		{
		}

		// Token: 0x06002B27 RID: 11047 RVA: 0x000C4457 File Offset: 0x000C2657
		public SemaphoreSecurity(string name, AccessControlSections includeSections) : base(true, ResourceType.KernelObject, name, includeSections, new NativeObjectSecurity.ExceptionFromErrorCode(SemaphoreSecurity._HandleErrorCode), null)
		{
		}

		// Token: 0x06002B28 RID: 11048 RVA: 0x000C4470 File Offset: 0x000C2670
		internal SemaphoreSecurity(SafeWaitHandle handle, AccessControlSections includeSections) : base(true, ResourceType.KernelObject, handle, includeSections, new NativeObjectSecurity.ExceptionFromErrorCode(SemaphoreSecurity._HandleErrorCode), null)
		{
		}

		// Token: 0x06002B29 RID: 11049 RVA: 0x000C448C File Offset: 0x000C268C
		private static Exception _HandleErrorCode(int errorCode, string name, SafeHandle handle, object context)
		{
			Exception result = null;
			if (errorCode == 2 || errorCode == 6 || errorCode == 123)
			{
				if (name != null && name.Length != 0)
				{
					result = new WaitHandleCannotBeOpenedException(SR.GetString("WaitHandleCannotBeOpenedException_InvalidHandle", new object[]
					{
						name
					}));
				}
				else
				{
					result = new WaitHandleCannotBeOpenedException();
				}
			}
			return result;
		}

		// Token: 0x06002B2A RID: 11050 RVA: 0x000C44D6 File Offset: 0x000C26D6
		public override AccessRule AccessRuleFactory(IdentityReference identityReference, int accessMask, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AccessControlType type)
		{
			return new SemaphoreAccessRule(identityReference, accessMask, isInherited, inheritanceFlags, propagationFlags, type);
		}

		// Token: 0x06002B2B RID: 11051 RVA: 0x000C44E6 File Offset: 0x000C26E6
		public override AuditRule AuditRuleFactory(IdentityReference identityReference, int accessMask, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AuditFlags flags)
		{
			return new SemaphoreAuditRule(identityReference, accessMask, isInherited, inheritanceFlags, propagationFlags, flags);
		}

		// Token: 0x06002B2C RID: 11052 RVA: 0x000C44F8 File Offset: 0x000C26F8
		internal AccessControlSections GetAccessControlSectionsFromChanges()
		{
			AccessControlSections accessControlSections = AccessControlSections.None;
			if (base.AccessRulesModified)
			{
				accessControlSections = AccessControlSections.Access;
			}
			if (base.AuditRulesModified)
			{
				accessControlSections |= AccessControlSections.Audit;
			}
			if (base.OwnerModified)
			{
				accessControlSections |= AccessControlSections.Owner;
			}
			if (base.GroupModified)
			{
				accessControlSections |= AccessControlSections.Group;
			}
			return accessControlSections;
		}

		// Token: 0x06002B2D RID: 11053 RVA: 0x000C4538 File Offset: 0x000C2738
		internal void Persist(SafeWaitHandle handle)
		{
			base.WriteLock();
			try
			{
				AccessControlSections accessControlSectionsFromChanges = this.GetAccessControlSectionsFromChanges();
				if (accessControlSectionsFromChanges != AccessControlSections.None)
				{
					base.Persist(handle, accessControlSectionsFromChanges);
					base.OwnerModified = (base.GroupModified = (base.AuditRulesModified = (base.AccessRulesModified = false)));
				}
			}
			finally
			{
				base.WriteUnlock();
			}
		}

		// Token: 0x06002B2E RID: 11054 RVA: 0x000C459C File Offset: 0x000C279C
		public void AddAccessRule(SemaphoreAccessRule rule)
		{
			base.AddAccessRule(rule);
		}

		// Token: 0x06002B2F RID: 11055 RVA: 0x000C45A5 File Offset: 0x000C27A5
		public void SetAccessRule(SemaphoreAccessRule rule)
		{
			base.SetAccessRule(rule);
		}

		// Token: 0x06002B30 RID: 11056 RVA: 0x000C45AE File Offset: 0x000C27AE
		public void ResetAccessRule(SemaphoreAccessRule rule)
		{
			base.ResetAccessRule(rule);
		}

		// Token: 0x06002B31 RID: 11057 RVA: 0x000C45B7 File Offset: 0x000C27B7
		public bool RemoveAccessRule(SemaphoreAccessRule rule)
		{
			return base.RemoveAccessRule(rule);
		}

		// Token: 0x06002B32 RID: 11058 RVA: 0x000C45C0 File Offset: 0x000C27C0
		public void RemoveAccessRuleAll(SemaphoreAccessRule rule)
		{
			base.RemoveAccessRuleAll(rule);
		}

		// Token: 0x06002B33 RID: 11059 RVA: 0x000C45C9 File Offset: 0x000C27C9
		public void RemoveAccessRuleSpecific(SemaphoreAccessRule rule)
		{
			base.RemoveAccessRuleSpecific(rule);
		}

		// Token: 0x06002B34 RID: 11060 RVA: 0x000C45D2 File Offset: 0x000C27D2
		public void AddAuditRule(SemaphoreAuditRule rule)
		{
			base.AddAuditRule(rule);
		}

		// Token: 0x06002B35 RID: 11061 RVA: 0x000C45DB File Offset: 0x000C27DB
		public void SetAuditRule(SemaphoreAuditRule rule)
		{
			base.SetAuditRule(rule);
		}

		// Token: 0x06002B36 RID: 11062 RVA: 0x000C45E4 File Offset: 0x000C27E4
		public bool RemoveAuditRule(SemaphoreAuditRule rule)
		{
			return base.RemoveAuditRule(rule);
		}

		// Token: 0x06002B37 RID: 11063 RVA: 0x000C45ED File Offset: 0x000C27ED
		public void RemoveAuditRuleAll(SemaphoreAuditRule rule)
		{
			base.RemoveAuditRuleAll(rule);
		}

		// Token: 0x06002B38 RID: 11064 RVA: 0x000C45F6 File Offset: 0x000C27F6
		public void RemoveAuditRuleSpecific(SemaphoreAuditRule rule)
		{
			base.RemoveAuditRuleSpecific(rule);
		}

		// Token: 0x17000A6C RID: 2668
		// (get) Token: 0x06002B39 RID: 11065 RVA: 0x000C45FF File Offset: 0x000C27FF
		public override Type AccessRightType
		{
			get
			{
				return typeof(SemaphoreRights);
			}
		}

		// Token: 0x17000A6D RID: 2669
		// (get) Token: 0x06002B3A RID: 11066 RVA: 0x000C460B File Offset: 0x000C280B
		public override Type AccessRuleType
		{
			get
			{
				return typeof(SemaphoreAccessRule);
			}
		}

		// Token: 0x17000A6E RID: 2670
		// (get) Token: 0x06002B3B RID: 11067 RVA: 0x000C4617 File Offset: 0x000C2817
		public override Type AuditRuleType
		{
			get
			{
				return typeof(SemaphoreAuditRule);
			}
		}
	}
}
