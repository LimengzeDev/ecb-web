using System;

namespace System.Net
{
	// Token: 0x020001E1 RID: 481
	internal class DirectProxy : ProxyChain
	{
		// Token: 0x060012BD RID: 4797 RVA: 0x00063472 File Offset: 0x00061672
		internal DirectProxy(Uri destination) : base(destination)
		{
		}

		// Token: 0x060012BE RID: 4798 RVA: 0x0006347B File Offset: 0x0006167B
		protected override bool GetNextProxy(out Uri proxy)
		{
			proxy = null;
			if (this.m_ProxyRetrieved)
			{
				return false;
			}
			this.m_ProxyRetrieved = true;
			return true;
		}

		// Token: 0x04001506 RID: 5382
		private bool m_ProxyRetrieved;
	}
}
