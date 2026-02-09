using System;

namespace System.Collections.Specialized
{
	// Token: 0x020003B5 RID: 949
	public class StringEnumerator
	{
		// Token: 0x060023BE RID: 9150 RVA: 0x000A84FC File Offset: 0x000A66FC
		internal StringEnumerator(StringCollection mappings)
		{
			this.temp = mappings;
			this.baseEnumerator = this.temp.GetEnumerator();
		}

		// Token: 0x1700090A RID: 2314
		// (get) Token: 0x060023BF RID: 9151 RVA: 0x000A851C File Offset: 0x000A671C
		public string Current
		{
			get
			{
				return (string)this.baseEnumerator.Current;
			}
		}

		// Token: 0x060023C0 RID: 9152 RVA: 0x000A852E File Offset: 0x000A672E
		public bool MoveNext()
		{
			return this.baseEnumerator.MoveNext();
		}

		// Token: 0x060023C1 RID: 9153 RVA: 0x000A853B File Offset: 0x000A673B
		public void Reset()
		{
			this.baseEnumerator.Reset();
		}

		// Token: 0x04001FD4 RID: 8148
		private IEnumerator baseEnumerator;

		// Token: 0x04001FD5 RID: 8149
		private IEnumerable temp;
	}
}
