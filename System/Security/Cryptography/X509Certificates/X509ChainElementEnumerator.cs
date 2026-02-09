using System;
using System.Collections;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x0200046E RID: 1134
	public sealed class X509ChainElementEnumerator : IEnumerator
	{
		// Token: 0x06002A34 RID: 10804 RVA: 0x000C0A36 File Offset: 0x000BEC36
		private X509ChainElementEnumerator()
		{
		}

		// Token: 0x06002A35 RID: 10805 RVA: 0x000C0A3E File Offset: 0x000BEC3E
		internal X509ChainElementEnumerator(X509ChainElementCollection chainElements)
		{
			this.m_chainElements = chainElements;
			this.m_current = -1;
		}

		// Token: 0x17000A3B RID: 2619
		// (get) Token: 0x06002A36 RID: 10806 RVA: 0x000C0A54 File Offset: 0x000BEC54
		public X509ChainElement Current
		{
			get
			{
				return this.m_chainElements[this.m_current];
			}
		}

		// Token: 0x17000A3C RID: 2620
		// (get) Token: 0x06002A37 RID: 10807 RVA: 0x000C0A67 File Offset: 0x000BEC67
		object IEnumerator.Current
		{
			get
			{
				return this.m_chainElements[this.m_current];
			}
		}

		// Token: 0x06002A38 RID: 10808 RVA: 0x000C0A7A File Offset: 0x000BEC7A
		public bool MoveNext()
		{
			if (this.m_current == this.m_chainElements.Count - 1)
			{
				return false;
			}
			this.m_current++;
			return true;
		}

		// Token: 0x06002A39 RID: 10809 RVA: 0x000C0AA2 File Offset: 0x000BECA2
		public void Reset()
		{
			this.m_current = -1;
		}

		// Token: 0x040025E8 RID: 9704
		private X509ChainElementCollection m_chainElements;

		// Token: 0x040025E9 RID: 9705
		private int m_current;
	}
}
