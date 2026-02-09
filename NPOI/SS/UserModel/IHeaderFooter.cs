using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x0200033E RID: 830
	public interface IHeaderFooter
	{
		// Token: 0x1700090F RID: 2319
		// (get) Token: 0x06001F58 RID: 8024
		// (set) Token: 0x06001F59 RID: 8025
		string Left { get; set; }

		// Token: 0x17000910 RID: 2320
		// (get) Token: 0x06001F5A RID: 8026
		// (set) Token: 0x06001F5B RID: 8027
		string Center { get; set; }

		// Token: 0x17000911 RID: 2321
		// (get) Token: 0x06001F5C RID: 8028
		// (set) Token: 0x06001F5D RID: 8029
		string Right { get; set; }
	}
}
