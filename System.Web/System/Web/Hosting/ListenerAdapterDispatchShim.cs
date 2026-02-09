using System;
using System.Runtime.InteropServices;

namespace System.Web.Hosting
{
	// Token: 0x020007E2 RID: 2018
	internal sealed class ListenerAdapterDispatchShim : MarshalByRefObject, IRegisteredObject
	{
		// Token: 0x0600607C RID: 24700 RVA: 0x0004777F File Offset: 0x0004597F
		void IRegisteredObject.Stop(bool immediate)
		{
			HostingEnvironment.UnregisterObject(this);
		}

		// Token: 0x0600607D RID: 24701 RVA: 0x0014D748 File Offset: 0x0014B948
		internal void StartListenerChannel(AppDomainProtocolHandler handler, IListenerChannelCallback listenerCallback)
		{
			IListenerChannelCallback listenerChannelCallback = this.MarshalComProxy(listenerCallback);
			if (listenerChannelCallback != null && handler != null)
			{
				handler.StartListenerChannel(listenerChannelCallback);
			}
		}

		// Token: 0x0600607E RID: 24702 RVA: 0x0014D76C File Offset: 0x0014B96C
		internal IListenerChannelCallback MarshalComProxy(IListenerChannelCallback defaultDomainCallback)
		{
			IListenerChannelCallback result = null;
			IntPtr iunknownForObject = Marshal.GetIUnknownForObject(defaultDomainCallback);
			if (IntPtr.Zero == iunknownForObject)
			{
				return null;
			}
			IntPtr zero = IntPtr.Zero;
			try
			{
				Guid guid = typeof(IListenerChannelCallback).GUID;
				int num = Marshal.QueryInterface(iunknownForObject, ref guid, out zero);
				if (num < 0)
				{
					Marshal.ThrowExceptionForHR(num);
				}
				result = (IListenerChannelCallback)Marshal.GetObjectForIUnknown(zero);
			}
			finally
			{
				if (IntPtr.Zero != zero)
				{
					Marshal.Release(zero);
				}
				if (IntPtr.Zero != iunknownForObject)
				{
					Marshal.Release(iunknownForObject);
				}
			}
			return result;
		}
	}
}
