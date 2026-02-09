using System;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	// Token: 0x02000288 RID: 648
	public interface IMessageFilter
	{
		// Token: 0x060026B3 RID: 9907
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		bool PreFilterMessage(ref Message m);
	}
}
