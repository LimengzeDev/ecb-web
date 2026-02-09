using System;
using System.Text.RegularExpressions;

namespace System.Net
{
	// Token: 0x02000050 RID: 80
	internal static class ExceptionHelper
	{
		// Token: 0x0400014C RID: 332
		internal static readonly WebPermission WebPermissionUnrestricted = new WebPermission(NetworkAccess.Connect, new Regex(".*"));
	}
}
