using System;
using com.gexin.rp.sdk.dto;

namespace com.igetui.api.openservice.igetui.template.notify
{
	// Token: 0x0200004B RID: 75
	public class Notify
	{
		// Token: 0x17000265 RID: 613
		// (get) Token: 0x060005A2 RID: 1442 RVA: 0x0000D097 File Offset: 0x0000B297
		// (set) Token: 0x060005A3 RID: 1443 RVA: 0x0000D09F File Offset: 0x0000B29F
		public string Title
		{
			get
			{
				return this.title;
			}
			set
			{
				this.title = value;
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x060005A4 RID: 1444 RVA: 0x0000D0A8 File Offset: 0x0000B2A8
		// (set) Token: 0x060005A5 RID: 1445 RVA: 0x0000D0B0 File Offset: 0x0000B2B0
		public string Content
		{
			get
			{
				return this.content;
			}
			set
			{
				this.content = value;
			}
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x060005A6 RID: 1446 RVA: 0x0000D0B9 File Offset: 0x0000B2B9
		// (set) Token: 0x060005A7 RID: 1447 RVA: 0x0000D0C1 File Offset: 0x0000B2C1
		public string Payload
		{
			get
			{
				return this.payload;
			}
			set
			{
				this.payload = value;
			}
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x060005A8 RID: 1448 RVA: 0x0000D0CA File Offset: 0x0000B2CA
		// (set) Token: 0x060005A9 RID: 1449 RVA: 0x0000D0D2 File Offset: 0x0000B2D2
		public string Url
		{
			get
			{
				return this.url;
			}
			set
			{
				this.url = value;
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x060005AA RID: 1450 RVA: 0x0000D0DB File Offset: 0x0000B2DB
		// (set) Token: 0x060005AB RID: 1451 RVA: 0x0000D0E3 File Offset: 0x0000B2E3
		public string Intent
		{
			get
			{
				return this.intent;
			}
			set
			{
				this.intent = value;
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x060005AC RID: 1452 RVA: 0x0000D0EC File Offset: 0x0000B2EC
		// (set) Token: 0x060005AD RID: 1453 RVA: 0x0000D0F4 File Offset: 0x0000B2F4
		public NotifyInfo.Types.Type Type
		{
			get
			{
				return this.type;
			}
			set
			{
				this.type = value;
			}
		}

		// Token: 0x0400031C RID: 796
		private string title;

		// Token: 0x0400031D RID: 797
		private string content;

		// Token: 0x0400031E RID: 798
		private string payload;

		// Token: 0x0400031F RID: 799
		private string url;

		// Token: 0x04000320 RID: 800
		private string intent;

		// Token: 0x04000321 RID: 801
		private NotifyInfo.Types.Type type;
	}
}
