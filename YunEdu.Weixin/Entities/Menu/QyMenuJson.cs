using System;
using System.Collections.Generic;

namespace YunEdu.Weixin.Entities.Menu
{
	// Token: 0x02000027 RID: 39
	[Serializable]
	public class QyMenuJson
	{
		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600010C RID: 268 RVA: 0x0000583C File Offset: 0x00003A3C
		// (set) Token: 0x0600010D RID: 269 RVA: 0x00005844 File Offset: 0x00003A44
		public List<QyMenuInfo> button { get; set; }

		// Token: 0x0600010E RID: 270 RVA: 0x0000584D File Offset: 0x00003A4D
		public QyMenuJson()
		{
			this.button = new List<QyMenuInfo>();
		}
	}
}
