using System;
using System.Security.Permissions;

namespace System.Web.Hosting
{
	// Token: 0x020007A0 RID: 1952
	public abstract class AppDomainProtocolHandler : MarshalByRefObject, IRegisteredObject
	{
		// Token: 0x06005CBA RID: 23738 RVA: 0x000475B8 File Offset: 0x000457B8
		protected AppDomainProtocolHandler()
		{
			HostingEnvironment.RegisterObject(this);
		}

		// Token: 0x06005CBB RID: 23739 RVA: 0x00002AA3 File Offset: 0x00000CA3
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.Infrastructure)]
		public override object InitializeLifetimeService()
		{
			return null;
		}

		// Token: 0x06005CBC RID: 23740
		public abstract void StartListenerChannel(IListenerChannelCallback listenerChannelCallback);

		// Token: 0x06005CBD RID: 23741
		public abstract void StopListenerChannel(int listenerChannelId, bool immediate);

		// Token: 0x06005CBE RID: 23742
		public abstract void StopProtocol(bool immediate);

		// Token: 0x06005CBF RID: 23743 RVA: 0x00140862 File Offset: 0x0013EA62
		public virtual void Stop(bool immediate)
		{
			this.StopProtocol(true);
			HostingEnvironment.UnregisterObject(this);
		}
	}
}
