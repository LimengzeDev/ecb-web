using System;
using System.Collections;
using System.Security.Permissions;

namespace System.Security.Cryptography.Pkcs
{
	// Token: 0x0200006D RID: 109
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class CmsRecipientEnumerator : IEnumerator
	{
		// Token: 0x06000435 RID: 1077 RVA: 0x000044A9 File Offset: 0x000026A9
		private CmsRecipientEnumerator()
		{
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x000162E6 File Offset: 0x000144E6
		internal CmsRecipientEnumerator(CmsRecipientCollection recipients)
		{
			this.m_recipients = recipients;
			this.m_current = -1;
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000437 RID: 1079 RVA: 0x000162FC File Offset: 0x000144FC
		public CmsRecipient Current
		{
			get
			{
				return this.m_recipients[this.m_current];
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000438 RID: 1080 RVA: 0x000162FC File Offset: 0x000144FC
		object IEnumerator.Current
		{
			get
			{
				return this.m_recipients[this.m_current];
			}
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x0001630F File Offset: 0x0001450F
		public bool MoveNext()
		{
			if (this.m_current == this.m_recipients.Count - 1)
			{
				return false;
			}
			this.m_current++;
			return true;
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x00016337 File Offset: 0x00014537
		public void Reset()
		{
			this.m_current = -1;
		}

		// Token: 0x040004B2 RID: 1202
		private CmsRecipientCollection m_recipients;

		// Token: 0x040004B3 RID: 1203
		private int m_current;
	}
}
