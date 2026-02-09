using System;
using System.Collections;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x02000468 RID: 1128
	public sealed class X509Certificate2Enumerator : IEnumerator
	{
		// Token: 0x06002A07 RID: 10759 RVA: 0x000BFDE4 File Offset: 0x000BDFE4
		private X509Certificate2Enumerator()
		{
		}

		// Token: 0x06002A08 RID: 10760 RVA: 0x000BFDEC File Offset: 0x000BDFEC
		internal X509Certificate2Enumerator(X509Certificate2Collection mappings)
		{
			this.baseEnumerator = ((IEnumerable)mappings).GetEnumerator();
		}

		// Token: 0x17000A2B RID: 2603
		// (get) Token: 0x06002A09 RID: 10761 RVA: 0x000BFE00 File Offset: 0x000BE000
		public X509Certificate2 Current
		{
			get
			{
				return (X509Certificate2)this.baseEnumerator.Current;
			}
		}

		// Token: 0x17000A2C RID: 2604
		// (get) Token: 0x06002A0A RID: 10762 RVA: 0x000BFE12 File Offset: 0x000BE012
		object IEnumerator.Current
		{
			get
			{
				return this.baseEnumerator.Current;
			}
		}

		// Token: 0x06002A0B RID: 10763 RVA: 0x000BFE1F File Offset: 0x000BE01F
		public bool MoveNext()
		{
			return this.baseEnumerator.MoveNext();
		}

		// Token: 0x06002A0C RID: 10764 RVA: 0x000BFE2C File Offset: 0x000BE02C
		bool IEnumerator.MoveNext()
		{
			return this.baseEnumerator.MoveNext();
		}

		// Token: 0x06002A0D RID: 10765 RVA: 0x000BFE39 File Offset: 0x000BE039
		public void Reset()
		{
			this.baseEnumerator.Reset();
		}

		// Token: 0x06002A0E RID: 10766 RVA: 0x000BFE46 File Offset: 0x000BE046
		void IEnumerator.Reset()
		{
			this.baseEnumerator.Reset();
		}

		// Token: 0x040025BE RID: 9662
		private IEnumerator baseEnumerator;
	}
}
