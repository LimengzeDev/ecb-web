using System;
using System.Security.Permissions;

namespace System.Web.Hosting
{
	// Token: 0x020007E5 RID: 2021
	public abstract class ProcessProtocolHandler : MarshalByRefObject
	{
		// Token: 0x06006085 RID: 24709 RVA: 0x00002AA3 File Offset: 0x00000CA3
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.Infrastructure)]
		public override object InitializeLifetimeService()
		{
			return null;
		}

		// Token: 0x06006086 RID: 24710
		public abstract void StartListenerChannel(IListenerChannelCallback listenerChannelCallback, IAdphManager AdphManager);

		// Token: 0x06006087 RID: 24711
		public abstract void StopListenerChannel(int listenerChannelId, bool immediate);

		// Token: 0x06006088 RID: 24712
		public abstract void StopProtocol(bool immediate);
	}
}
