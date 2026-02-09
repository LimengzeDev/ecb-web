using System;

namespace System.Web.UI
{
	// Token: 0x0200031A RID: 794
	[Serializable]
	public sealed class Triplet
	{
		// Token: 0x0600250D RID: 9485 RVA: 0x000031C1 File Offset: 0x000013C1
		public Triplet()
		{
		}

		// Token: 0x0600250E RID: 9486 RVA: 0x0007A56F File Offset: 0x0007876F
		public Triplet(object x, object y)
		{
			this.First = x;
			this.Second = y;
		}

		// Token: 0x0600250F RID: 9487 RVA: 0x0007A585 File Offset: 0x00078785
		public Triplet(object x, object y, object z)
		{
			this.First = x;
			this.Second = y;
			this.Third = z;
		}

		// Token: 0x04001D64 RID: 7524
		public object First;

		// Token: 0x04001D65 RID: 7525
		public object Second;

		// Token: 0x04001D66 RID: 7526
		public object Third;
	}
}
