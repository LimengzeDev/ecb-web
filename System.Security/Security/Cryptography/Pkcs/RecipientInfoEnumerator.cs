using System;
using System.Collections;
using System.Security.Permissions;

namespace System.Security.Cryptography.Pkcs
{
	// Token: 0x0200007B RID: 123
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class RecipientInfoEnumerator : IEnumerator
	{
		// Token: 0x0600049B RID: 1179 RVA: 0x000044A9 File Offset: 0x000026A9
		private RecipientInfoEnumerator()
		{
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x0001735E File Offset: 0x0001555E
		internal RecipientInfoEnumerator(RecipientInfoCollection RecipientInfos)
		{
			this.m_recipientInfos = RecipientInfos;
			this.m_current = -1;
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x0600049D RID: 1181 RVA: 0x00017374 File Offset: 0x00015574
		public RecipientInfo Current
		{
			get
			{
				return this.m_recipientInfos[this.m_current];
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x0600049E RID: 1182 RVA: 0x00017374 File Offset: 0x00015574
		object IEnumerator.Current
		{
			get
			{
				return this.m_recipientInfos[this.m_current];
			}
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x00017387 File Offset: 0x00015587
		public bool MoveNext()
		{
			if (this.m_current == this.m_recipientInfos.Count - 1)
			{
				return false;
			}
			this.m_current++;
			return true;
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x000173AF File Offset: 0x000155AF
		public void Reset()
		{
			this.m_current = -1;
		}

		// Token: 0x040004E7 RID: 1255
		private RecipientInfoCollection m_recipientInfos;

		// Token: 0x040004E8 RID: 1256
		private int m_current;
	}
}
