using System;

namespace System.Net
{
	// Token: 0x020001AE RID: 430
	[Serializable]
	internal sealed class EmptyWebProxy : IAutoWebProxy, IWebProxy
	{
		// Token: 0x060010E2 RID: 4322 RVA: 0x0005B7BA File Offset: 0x000599BA
		public Uri GetProxy(Uri uri)
		{
			return uri;
		}

		// Token: 0x060010E3 RID: 4323 RVA: 0x0005B7BD File Offset: 0x000599BD
		public bool IsBypassed(Uri uri)
		{
			return true;
		}

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x060010E4 RID: 4324 RVA: 0x0005B7C0 File Offset: 0x000599C0
		// (set) Token: 0x060010E5 RID: 4325 RVA: 0x0005B7C8 File Offset: 0x000599C8
		public ICredentials Credentials
		{
			get
			{
				return this.m_credentials;
			}
			set
			{
				this.m_credentials = value;
			}
		}

		// Token: 0x060010E6 RID: 4326 RVA: 0x0005B7D1 File Offset: 0x000599D1
		ProxyChain IAutoWebProxy.GetProxies(Uri destination)
		{
			return new DirectProxy(destination);
		}

		// Token: 0x040013D3 RID: 5075
		[NonSerialized]
		private ICredentials m_credentials;
	}
}
