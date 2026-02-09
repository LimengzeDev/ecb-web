using System;
using System.Runtime.Remoting.Messaging;
using System.Security.Permissions;

namespace System.Web.Hosting
{
	// Token: 0x020007A8 RID: 1960
	internal class ContextBase
	{
		// Token: 0x17001B1F RID: 6943
		// (get) Token: 0x06005D1B RID: 23835 RVA: 0x00142D44 File Offset: 0x00140F44
		// (set) Token: 0x06005D1C RID: 23836 RVA: 0x00142D4B File Offset: 0x00140F4B
		internal static object Current
		{
			get
			{
				return CallContext.HostContext;
			}
			[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
			set
			{
				CallContext.HostContext = value;
			}
		}

		// Token: 0x06005D1D RID: 23837 RVA: 0x00142D54 File Offset: 0x00140F54
		internal static object SwitchContext(object newContext)
		{
			object hostContext = CallContext.HostContext;
			if (hostContext != newContext)
			{
				CallContext.HostContext = newContext;
			}
			return hostContext;
		}
	}
}
