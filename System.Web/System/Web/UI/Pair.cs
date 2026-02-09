using System;

namespace System.Web.UI
{
	// Token: 0x020002E2 RID: 738
	[Serializable]
	public sealed class Pair
	{
		// Token: 0x0600225A RID: 8794 RVA: 0x000031C1 File Offset: 0x000013C1
		public Pair()
		{
		}

		// Token: 0x0600225B RID: 8795 RVA: 0x000702FF File Offset: 0x0006E4FF
		public Pair(object x, object y)
		{
			this.First = x;
			this.Second = y;
		}

		// Token: 0x04001C36 RID: 7222
		public object First;

		// Token: 0x04001C37 RID: 7223
		public object Second;
	}
}
