using System;
using System.Collections;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x0200047B RID: 1147
	public sealed class X509ExtensionEnumerator : IEnumerator
	{
		// Token: 0x06002A82 RID: 10882 RVA: 0x000C1AAE File Offset: 0x000BFCAE
		private X509ExtensionEnumerator()
		{
		}

		// Token: 0x06002A83 RID: 10883 RVA: 0x000C1AB6 File Offset: 0x000BFCB6
		internal X509ExtensionEnumerator(X509ExtensionCollection extensions)
		{
			this.m_extensions = extensions;
			this.m_current = -1;
		}

		// Token: 0x17000A51 RID: 2641
		// (get) Token: 0x06002A84 RID: 10884 RVA: 0x000C1ACC File Offset: 0x000BFCCC
		public X509Extension Current
		{
			get
			{
				return this.m_extensions[this.m_current];
			}
		}

		// Token: 0x17000A52 RID: 2642
		// (get) Token: 0x06002A85 RID: 10885 RVA: 0x000C1ADF File Offset: 0x000BFCDF
		object IEnumerator.Current
		{
			get
			{
				return this.m_extensions[this.m_current];
			}
		}

		// Token: 0x06002A86 RID: 10886 RVA: 0x000C1AF2 File Offset: 0x000BFCF2
		public bool MoveNext()
		{
			if (this.m_current == this.m_extensions.Count - 1)
			{
				return false;
			}
			this.m_current++;
			return true;
		}

		// Token: 0x06002A87 RID: 10887 RVA: 0x000C1B1A File Offset: 0x000BFD1A
		public void Reset()
		{
			this.m_current = -1;
		}

		// Token: 0x04002624 RID: 9764
		private X509ExtensionCollection m_extensions;

		// Token: 0x04002625 RID: 9765
		private int m_current;
	}
}
