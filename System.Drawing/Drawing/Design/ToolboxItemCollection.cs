using System;
using System.Collections;
using System.Security.Permissions;

namespace System.Drawing.Design
{
	// Token: 0x02000080 RID: 128
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public sealed class ToolboxItemCollection : ReadOnlyCollectionBase
	{
		// Token: 0x060008AD RID: 2221 RVA: 0x00020D12 File Offset: 0x0001EF12
		public ToolboxItemCollection(ToolboxItemCollection value)
		{
			base.InnerList.AddRange(value);
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x00020D12 File Offset: 0x0001EF12
		public ToolboxItemCollection(ToolboxItem[] value)
		{
			base.InnerList.AddRange(value);
		}

		// Token: 0x17000334 RID: 820
		public ToolboxItem this[int index]
		{
			get
			{
				return (ToolboxItem)base.InnerList[index];
			}
		}

		// Token: 0x060008B0 RID: 2224 RVA: 0x00020D39 File Offset: 0x0001EF39
		public bool Contains(ToolboxItem value)
		{
			return base.InnerList.Contains(value);
		}

		// Token: 0x060008B1 RID: 2225 RVA: 0x00020D47 File Offset: 0x0001EF47
		public void CopyTo(ToolboxItem[] array, int index)
		{
			base.InnerList.CopyTo(array, index);
		}

		// Token: 0x060008B2 RID: 2226 RVA: 0x00020D56 File Offset: 0x0001EF56
		public int IndexOf(ToolboxItem value)
		{
			return base.InnerList.IndexOf(value);
		}
	}
}
