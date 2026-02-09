using System;
using System.Collections;

namespace log4net.Util
{
	// Token: 0x020000F2 RID: 242
	public sealed class NullEnumerator : IEnumerator
	{
		// Token: 0x0600075A RID: 1882 RVA: 0x0001CE9E File Offset: 0x0001BE9E
		private NullEnumerator()
		{
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x0600075B RID: 1883 RVA: 0x0001CEAC File Offset: 0x0001BEAC
		public static NullEnumerator Instance
		{
			get
			{
				return NullEnumerator.s_instance;
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x0600075C RID: 1884 RVA: 0x0001CEC3 File Offset: 0x0001BEC3
		public object Current
		{
			get
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x0001CECC File Offset: 0x0001BECC
		public bool MoveNext()
		{
			return false;
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x0001CEDF File Offset: 0x0001BEDF
		public void Reset()
		{
		}

		// Token: 0x040002BD RID: 701
		private static readonly NullEnumerator s_instance = new NullEnumerator();
	}
}
