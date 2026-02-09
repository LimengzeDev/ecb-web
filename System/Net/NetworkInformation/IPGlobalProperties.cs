using System;
using System.Security.Permissions;
using System.Threading.Tasks;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002A1 RID: 673
	[__DynamicallyInvokable]
	public abstract class IPGlobalProperties
	{
		// Token: 0x06001904 RID: 6404 RVA: 0x0007D981 File Offset: 0x0007BB81
		[__DynamicallyInvokable]
		public static IPGlobalProperties GetIPGlobalProperties()
		{
			new NetworkInformationPermission(NetworkInformationAccess.Read).Demand();
			return new SystemIPGlobalProperties();
		}

		// Token: 0x06001905 RID: 6405 RVA: 0x0007D993 File Offset: 0x0007BB93
		internal static IPGlobalProperties InternalGetIPGlobalProperties()
		{
			return new SystemIPGlobalProperties();
		}

		// Token: 0x06001906 RID: 6406
		[__DynamicallyInvokable]
		public abstract IPEndPoint[] GetActiveUdpListeners();

		// Token: 0x06001907 RID: 6407
		[__DynamicallyInvokable]
		public abstract IPEndPoint[] GetActiveTcpListeners();

		// Token: 0x06001908 RID: 6408
		[__DynamicallyInvokable]
		public abstract TcpConnectionInformation[] GetActiveTcpConnections();

		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x06001909 RID: 6409
		[__DynamicallyInvokable]
		public abstract string DhcpScopeName { [__DynamicallyInvokable] get; }

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x0600190A RID: 6410
		[__DynamicallyInvokable]
		public abstract string DomainName { [__DynamicallyInvokable] get; }

		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x0600190B RID: 6411
		[__DynamicallyInvokable]
		public abstract string HostName { [__DynamicallyInvokable] get; }

		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x0600190C RID: 6412
		[__DynamicallyInvokable]
		public abstract bool IsWinsProxy { [__DynamicallyInvokable] get; }

		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x0600190D RID: 6413
		[__DynamicallyInvokable]
		public abstract NetBiosNodeType NodeType { [__DynamicallyInvokable] get; }

		// Token: 0x0600190E RID: 6414
		[__DynamicallyInvokable]
		public abstract TcpStatistics GetTcpIPv4Statistics();

		// Token: 0x0600190F RID: 6415
		[__DynamicallyInvokable]
		public abstract TcpStatistics GetTcpIPv6Statistics();

		// Token: 0x06001910 RID: 6416
		[__DynamicallyInvokable]
		public abstract UdpStatistics GetUdpIPv4Statistics();

		// Token: 0x06001911 RID: 6417
		[__DynamicallyInvokable]
		public abstract UdpStatistics GetUdpIPv6Statistics();

		// Token: 0x06001912 RID: 6418
		[__DynamicallyInvokable]
		public abstract IcmpV4Statistics GetIcmpV4Statistics();

		// Token: 0x06001913 RID: 6419
		[__DynamicallyInvokable]
		public abstract IcmpV6Statistics GetIcmpV6Statistics();

		// Token: 0x06001914 RID: 6420
		[__DynamicallyInvokable]
		public abstract IPGlobalStatistics GetIPv4GlobalStatistics();

		// Token: 0x06001915 RID: 6421
		[__DynamicallyInvokable]
		public abstract IPGlobalStatistics GetIPv6GlobalStatistics();

		// Token: 0x06001916 RID: 6422 RVA: 0x0007D99A File Offset: 0x0007BB9A
		[__DynamicallyInvokable]
		public virtual UnicastIPAddressInformationCollection GetUnicastAddresses()
		{
			throw ExceptionHelper.MethodNotImplementedException;
		}

		// Token: 0x06001917 RID: 6423 RVA: 0x0007D9A1 File Offset: 0x0007BBA1
		[__DynamicallyInvokable]
		public virtual IAsyncResult BeginGetUnicastAddresses(AsyncCallback callback, object state)
		{
			throw ExceptionHelper.MethodNotImplementedException;
		}

		// Token: 0x06001918 RID: 6424 RVA: 0x0007D9A8 File Offset: 0x0007BBA8
		[__DynamicallyInvokable]
		public virtual UnicastIPAddressInformationCollection EndGetUnicastAddresses(IAsyncResult asyncResult)
		{
			throw ExceptionHelper.MethodNotImplementedException;
		}

		// Token: 0x06001919 RID: 6425 RVA: 0x0007D9AF File Offset: 0x0007BBAF
		[__DynamicallyInvokable]
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public virtual Task<UnicastIPAddressInformationCollection> GetUnicastAddressesAsync()
		{
			return Task<UnicastIPAddressInformationCollection>.Factory.FromAsync(new Func<AsyncCallback, object, IAsyncResult>(this.BeginGetUnicastAddresses), new Func<IAsyncResult, UnicastIPAddressInformationCollection>(this.EndGetUnicastAddresses), null);
		}

		// Token: 0x0600191A RID: 6426 RVA: 0x0007D9D6 File Offset: 0x0007BBD6
		[__DynamicallyInvokable]
		protected IPGlobalProperties()
		{
		}
	}
}
