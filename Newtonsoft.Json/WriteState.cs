using System;

namespace Newtonsoft.Json
{
	// Token: 0x020000DD RID: 221
	public enum WriteState
	{
		// Token: 0x0400033B RID: 827
		Error,
		// Token: 0x0400033C RID: 828
		Closed,
		// Token: 0x0400033D RID: 829
		Object,
		// Token: 0x0400033E RID: 830
		Array,
		// Token: 0x0400033F RID: 831
		Constructor,
		// Token: 0x04000340 RID: 832
		Property,
		// Token: 0x04000341 RID: 833
		Start
	}
}
