using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;
using System.Security.Principal;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004BC RID: 1212
	[Editor("System.Web.UI.Design.WebControls.RoleGroupCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
	public sealed class RoleGroupCollection : CollectionBase
	{
		// Token: 0x170011AE RID: 4526
		public RoleGroup this[int index]
		{
			get
			{
				return (RoleGroup)base.List[index];
			}
		}

		// Token: 0x06003C80 RID: 15488 RVA: 0x000C4246 File Offset: 0x000C2446
		public void Add(RoleGroup group)
		{
			base.List.Add(group);
		}

		// Token: 0x06003C81 RID: 15489 RVA: 0x000172E2 File Offset: 0x000154E2
		public void CopyTo(RoleGroup[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x06003C82 RID: 15490 RVA: 0x000172D4 File Offset: 0x000154D4
		public bool Contains(RoleGroup group)
		{
			return base.List.Contains(group);
		}

		// Token: 0x06003C83 RID: 15491 RVA: 0x000C4258 File Offset: 0x000C2458
		public RoleGroup GetMatchingRoleGroup(IPrincipal user)
		{
			int matchingRoleGroupInternal = this.GetMatchingRoleGroupInternal(user);
			if (matchingRoleGroupInternal != -1)
			{
				return this[matchingRoleGroupInternal];
			}
			return null;
		}

		// Token: 0x06003C84 RID: 15492 RVA: 0x000C427C File Offset: 0x000C247C
		internal int GetMatchingRoleGroupInternal(IPrincipal user)
		{
			if (user == null)
			{
				throw new ArgumentNullException("user");
			}
			int num = 0;
			foreach (object obj in this)
			{
				RoleGroup roleGroup = (RoleGroup)obj;
				if (roleGroup.ContainsUser(user))
				{
					return num;
				}
				num++;
			}
			return -1;
		}

		// Token: 0x06003C85 RID: 15493 RVA: 0x000172F1 File Offset: 0x000154F1
		public int IndexOf(RoleGroup group)
		{
			return base.List.IndexOf(group);
		}

		// Token: 0x06003C86 RID: 15494 RVA: 0x000172FF File Offset: 0x000154FF
		public void Insert(int index, RoleGroup group)
		{
			base.List.Insert(index, group);
		}

		// Token: 0x06003C87 RID: 15495 RVA: 0x000C42F0 File Offset: 0x000C24F0
		protected override void OnValidate(object value)
		{
			base.OnValidate(value);
			if (!(value is RoleGroup))
			{
				throw new ArgumentException(SR.GetString("RoleGroupCollection_InvalidType"), "value");
			}
		}

		// Token: 0x06003C88 RID: 15496 RVA: 0x000C4318 File Offset: 0x000C2518
		public void Remove(RoleGroup group)
		{
			int num = this.IndexOf(group);
			if (num >= 0)
			{
				base.List.RemoveAt(num);
			}
		}
	}
}
