using System;
using Newtonsoft.Json;

namespace YunEdu.Weixin.Entities.Json
{
	// Token: 0x02000033 RID: 51
	[Serializable]
	public class QyUser
	{
		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600014C RID: 332 RVA: 0x00005A82 File Offset: 0x00003C82
		// (set) Token: 0x0600014D RID: 333 RVA: 0x00005A8A File Offset: 0x00003C8A
		public string userid { get; set; }

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600014E RID: 334 RVA: 0x00005A93 File Offset: 0x00003C93
		// (set) Token: 0x0600014F RID: 335 RVA: 0x00005A9B File Offset: 0x00003C9B
		public string name { get; set; }

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000150 RID: 336 RVA: 0x00005AA4 File Offset: 0x00003CA4
		// (set) Token: 0x06000151 RID: 337 RVA: 0x00005AAC File Offset: 0x00003CAC
		public int[] department { get; set; }

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000152 RID: 338 RVA: 0x00005AB5 File Offset: 0x00003CB5
		// (set) Token: 0x06000153 RID: 339 RVA: 0x00005ABD File Offset: 0x00003CBD
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public string position { get; set; }

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000154 RID: 340 RVA: 0x00005AC6 File Offset: 0x00003CC6
		// (set) Token: 0x06000155 RID: 341 RVA: 0x00005ACE File Offset: 0x00003CCE
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public string mobile { get; set; }

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000156 RID: 342 RVA: 0x00005AD7 File Offset: 0x00003CD7
		// (set) Token: 0x06000157 RID: 343 RVA: 0x00005ADF File Offset: 0x00003CDF
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public string gender { get; set; }

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000158 RID: 344 RVA: 0x00005AE8 File Offset: 0x00003CE8
		// (set) Token: 0x06000159 RID: 345 RVA: 0x00005AF0 File Offset: 0x00003CF0
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public string email { get; set; }

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600015A RID: 346 RVA: 0x00005AF9 File Offset: 0x00003CF9
		// (set) Token: 0x0600015B RID: 347 RVA: 0x00005B01 File Offset: 0x00003D01
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public string weixinid { get; set; }

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600015C RID: 348 RVA: 0x00005B0A File Offset: 0x00003D0A
		// (set) Token: 0x0600015D RID: 349 RVA: 0x00005B12 File Offset: 0x00003D12
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public string avatar { get; set; }

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x0600015E RID: 350 RVA: 0x00005B1B File Offset: 0x00003D1B
		// (set) Token: 0x0600015F RID: 351 RVA: 0x00005B23 File Offset: 0x00003D23
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public int enable { get; set; }

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000160 RID: 352 RVA: 0x00005B2C File Offset: 0x00003D2C
		// (set) Token: 0x06000161 RID: 353 RVA: 0x00005B34 File Offset: 0x00003D34
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public string status { get; set; }
	}
}
