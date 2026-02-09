using System;
using System.Collections;

namespace System.Security.Cryptography
{
	// Token: 0x0200045F RID: 1119
	public sealed class OidEnumerator : IEnumerator
	{
		// Token: 0x0600298E RID: 10638 RVA: 0x000BC5CA File Offset: 0x000BA7CA
		private OidEnumerator()
		{
		}

		// Token: 0x0600298F RID: 10639 RVA: 0x000BC5D2 File Offset: 0x000BA7D2
		internal OidEnumerator(OidCollection oids)
		{
			this.m_oids = oids;
			this.m_current = -1;
		}

		// Token: 0x17000A11 RID: 2577
		// (get) Token: 0x06002990 RID: 10640 RVA: 0x000BC5E8 File Offset: 0x000BA7E8
		public Oid Current
		{
			get
			{
				return this.m_oids[this.m_current];
			}
		}

		// Token: 0x17000A12 RID: 2578
		// (get) Token: 0x06002991 RID: 10641 RVA: 0x000BC5FB File Offset: 0x000BA7FB
		object IEnumerator.Current
		{
			get
			{
				return this.m_oids[this.m_current];
			}
		}

		// Token: 0x06002992 RID: 10642 RVA: 0x000BC60E File Offset: 0x000BA80E
		public bool MoveNext()
		{
			if (this.m_current == this.m_oids.Count - 1)
			{
				return false;
			}
			this.m_current++;
			return true;
		}

		// Token: 0x06002993 RID: 10643 RVA: 0x000BC636 File Offset: 0x000BA836
		public void Reset()
		{
			this.m_current = -1;
		}

		// Token: 0x04002580 RID: 9600
		private OidCollection m_oids;

		// Token: 0x04002581 RID: 9601
		private int m_current;
	}
}
