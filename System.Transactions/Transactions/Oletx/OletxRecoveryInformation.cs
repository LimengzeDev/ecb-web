using System;

namespace System.Transactions.Oletx
{
	// Token: 0x020000CB RID: 203
	[Serializable]
	internal class OletxRecoveryInformation
	{
		// Token: 0x0600055C RID: 1372 RVA: 0x000198C8 File Offset: 0x00018CC8
		internal OletxRecoveryInformation(byte[] proxyRecoveryInformation)
		{
			this.proxyRecoveryInformation = proxyRecoveryInformation;
		}

		// Token: 0x040002BF RID: 703
		internal byte[] proxyRecoveryInformation;
	}
}
