using System;

namespace NPOI.XWPF.UserModel
{
	// Token: 0x020000C4 RID: 196
	public class XWPFHyperlink
	{
		// Token: 0x06000A28 RID: 2600 RVA: 0x0002737F File Offset: 0x0002557F
		public XWPFHyperlink(string id, string url)
		{
			this.id = id;
			this.url = url;
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x06000A29 RID: 2601 RVA: 0x00027395 File Offset: 0x00025595
		public string Id
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x06000A2A RID: 2602 RVA: 0x0002739D File Offset: 0x0002559D
		public string URL
		{
			get
			{
				return this.url;
			}
		}

		// Token: 0x0400039B RID: 923
		private string id;

		// Token: 0x0400039C RID: 924
		private string url;
	}
}
