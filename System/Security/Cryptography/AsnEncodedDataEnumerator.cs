using System;
using System.Collections;

namespace System.Security.Cryptography
{
	// Token: 0x0200044E RID: 1102
	public sealed class AsnEncodedDataEnumerator : IEnumerator
	{
		// Token: 0x060028CA RID: 10442 RVA: 0x000BA8E2 File Offset: 0x000B8AE2
		private AsnEncodedDataEnumerator()
		{
		}

		// Token: 0x060028CB RID: 10443 RVA: 0x000BA8EA File Offset: 0x000B8AEA
		internal AsnEncodedDataEnumerator(AsnEncodedDataCollection asnEncodedDatas)
		{
			this.m_asnEncodedDatas = asnEncodedDatas;
			this.m_current = -1;
		}

		// Token: 0x17000A02 RID: 2562
		// (get) Token: 0x060028CC RID: 10444 RVA: 0x000BA900 File Offset: 0x000B8B00
		public AsnEncodedData Current
		{
			get
			{
				return this.m_asnEncodedDatas[this.m_current];
			}
		}

		// Token: 0x17000A03 RID: 2563
		// (get) Token: 0x060028CD RID: 10445 RVA: 0x000BA913 File Offset: 0x000B8B13
		object IEnumerator.Current
		{
			get
			{
				return this.m_asnEncodedDatas[this.m_current];
			}
		}

		// Token: 0x060028CE RID: 10446 RVA: 0x000BA926 File Offset: 0x000B8B26
		public bool MoveNext()
		{
			if (this.m_current == this.m_asnEncodedDatas.Count - 1)
			{
				return false;
			}
			this.m_current++;
			return true;
		}

		// Token: 0x060028CF RID: 10447 RVA: 0x000BA94E File Offset: 0x000B8B4E
		public void Reset()
		{
			this.m_current = -1;
		}

		// Token: 0x04002264 RID: 8804
		private AsnEncodedDataCollection m_asnEncodedDatas;

		// Token: 0x04002265 RID: 8805
		private int m_current;
	}
}
