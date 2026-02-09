using System;

namespace System.Net
{
	// Token: 0x020001E2 RID: 482
	internal class StaticProxy : ProxyChain
	{
		// Token: 0x060012BF RID: 4799 RVA: 0x00063492 File Offset: 0x00061692
		internal StaticProxy(Uri destination, Uri proxy) : base(destination)
		{
			if (proxy == null)
			{
				throw new ArgumentNullException("proxy");
			}
			this.m_Proxy = proxy;
		}

		// Token: 0x060012C0 RID: 4800 RVA: 0x000634B6 File Offset: 0x000616B6
		protected override bool GetNextProxy(out Uri proxy)
		{
			proxy = this.m_Proxy;
			if (proxy == null)
			{
				return false;
			}
			this.m_Proxy = null;
			return true;
		}

		// Token: 0x04001507 RID: 5383
		private Uri m_Proxy;
	}
}
