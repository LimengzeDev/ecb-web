using System;
using System.Security.Permissions;

namespace Microsoft.Win32
{
	// Token: 0x02000026 RID: 38
	// (Invoke) Token: 0x06000271 RID: 625
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public delegate void UserPreferenceChangingEventHandler(object sender, UserPreferenceChangingEventArgs e);
}
