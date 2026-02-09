using System;
using System.Collections;
using System.Security.Permissions;

namespace System.Security.Cryptography.Pkcs
{
	// Token: 0x02000088 RID: 136
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class SignerInfoEnumerator : IEnumerator
	{
		// Token: 0x0600052D RID: 1325 RVA: 0x000044A9 File Offset: 0x000026A9
		private SignerInfoEnumerator()
		{
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x0001B452 File Offset: 0x00019652
		internal SignerInfoEnumerator(SignerInfoCollection signerInfos)
		{
			this.m_signerInfos = signerInfos;
			this.m_current = -1;
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x0600052F RID: 1327 RVA: 0x0001B468 File Offset: 0x00019668
		public SignerInfo Current
		{
			get
			{
				return this.m_signerInfos[this.m_current];
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000530 RID: 1328 RVA: 0x0001B468 File Offset: 0x00019668
		object IEnumerator.Current
		{
			get
			{
				return this.m_signerInfos[this.m_current];
			}
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x0001B47B File Offset: 0x0001967B
		public bool MoveNext()
		{
			if (this.m_current == this.m_signerInfos.Count - 1)
			{
				return false;
			}
			this.m_current++;
			return true;
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x0001B4A3 File Offset: 0x000196A3
		public void Reset()
		{
			this.m_current = -1;
		}

		// Token: 0x04000514 RID: 1300
		private SignerInfoCollection m_signerInfos;

		// Token: 0x04000515 RID: 1301
		private int m_current;
	}
}
