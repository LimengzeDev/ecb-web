using System;

namespace YunEdu.Model
{
	// Token: 0x0200000E RID: 14
	public class AuthResult
	{
		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x0600015D RID: 349 RVA: 0x00002BD8 File Offset: 0x00001BD8
		// (set) Token: 0x0600015E RID: 350 RVA: 0x00002BE0 File Offset: 0x00001BE0
		public string status { get; set; }

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x0600015F RID: 351 RVA: 0x00002BE9 File Offset: 0x00001BE9
		// (set) Token: 0x06000160 RID: 352 RVA: 0x00002BF1 File Offset: 0x00001BF1
		public string msg { get; set; }

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000161 RID: 353 RVA: 0x00002BFA File Offset: 0x00001BFA
		// (set) Token: 0x06000162 RID: 354 RVA: 0x00002C02 File Offset: 0x00001C02
		public DateTime NextAuthTime { get; set; }

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000163 RID: 355 RVA: 0x00002C0B File Offset: 0x00001C0B
		// (set) Token: 0x06000164 RID: 356 RVA: 0x00002C13 File Offset: 0x00001C13
		public int IsExpire { get; set; }

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000165 RID: 357 RVA: 0x00002C1C File Offset: 0x00001C1C
		// (set) Token: 0x06000166 RID: 358 RVA: 0x00002C24 File Offset: 0x00001C24
		public int IsPrompt { get; set; }

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000167 RID: 359 RVA: 0x00002C2D File Offset: 0x00001C2D
		// (set) Token: 0x06000168 RID: 360 RVA: 0x00002C35 File Offset: 0x00001C35
		public int ExpireDo { get; set; }

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000169 RID: 361 RVA: 0x00002C3E File Offset: 0x00001C3E
		// (set) Token: 0x0600016A RID: 362 RVA: 0x00002C46 File Offset: 0x00001C46
		public string ExpireContent { get; set; }

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x0600016B RID: 363 RVA: 0x00002C4F File Offset: 0x00001C4F
		// (set) Token: 0x0600016C RID: 364 RVA: 0x00002C57 File Offset: 0x00001C57
		public string PromptContent { get; set; }

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x0600016D RID: 365 RVA: 0x00002C60 File Offset: 0x00001C60
		// (set) Token: 0x0600016E RID: 366 RVA: 0x00002C68 File Offset: 0x00001C68
		public string Remarks { get; set; }
	}
}
