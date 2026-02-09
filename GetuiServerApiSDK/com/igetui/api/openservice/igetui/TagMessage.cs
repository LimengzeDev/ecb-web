using System;
using System.Collections.Generic;

namespace com.igetui.api.openservice.igetui
{
	// Token: 0x02000043 RID: 67
	public class TagMessage : Message
	{
		// Token: 0x17000236 RID: 566
		// (get) Token: 0x0600051F RID: 1311 RVA: 0x0000C263 File Offset: 0x0000A463
		// (set) Token: 0x06000520 RID: 1312 RVA: 0x0000C26B File Offset: 0x0000A46B
		public List<string> AppIdList
		{
			get
			{
				return this.appIdList;
			}
			set
			{
				this.appIdList = value;
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06000521 RID: 1313 RVA: 0x0000C274 File Offset: 0x0000A474
		// (set) Token: 0x06000522 RID: 1314 RVA: 0x0000C27C File Offset: 0x0000A47C
		public string Tag
		{
			get
			{
				return this.tag;
			}
			set
			{
				this.tag = value;
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000523 RID: 1315 RVA: 0x0000C285 File Offset: 0x0000A485
		// (set) Token: 0x06000524 RID: 1316 RVA: 0x0000C28D File Offset: 0x0000A48D
		public int Speed
		{
			get
			{
				return this.speed;
			}
			set
			{
				this.speed = value;
			}
		}

		// Token: 0x040002EA RID: 746
		private List<string> appIdList;

		// Token: 0x040002EB RID: 747
		private string tag;

		// Token: 0x040002EC RID: 748
		private int speed;
	}
}
