using System;
using Newtonsoft.Json;

namespace YunEdu.Weixin.Entities.Call
{
	// Token: 0x0200003B RID: 59
	[Serializable]
	public class QyGetUserResult : QyJsonResult
	{
		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000184 RID: 388 RVA: 0x00005C70 File Offset: 0x00003E70
		// (set) Token: 0x06000185 RID: 389 RVA: 0x00005C78 File Offset: 0x00003E78
		public string userid { get; set; }

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000186 RID: 390 RVA: 0x00005C81 File Offset: 0x00003E81
		// (set) Token: 0x06000187 RID: 391 RVA: 0x00005C89 File Offset: 0x00003E89
		public string name { get; set; }

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000188 RID: 392 RVA: 0x00005C92 File Offset: 0x00003E92
		// (set) Token: 0x06000189 RID: 393 RVA: 0x00005C9A File Offset: 0x00003E9A
		public int[] department { get; set; }

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x0600018A RID: 394 RVA: 0x00005CA3 File Offset: 0x00003EA3
		// (set) Token: 0x0600018B RID: 395 RVA: 0x00005CAB File Offset: 0x00003EAB
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public string position { get; set; }

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x0600018C RID: 396 RVA: 0x00005CB4 File Offset: 0x00003EB4
		// (set) Token: 0x0600018D RID: 397 RVA: 0x00005CBC File Offset: 0x00003EBC
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public string mobile { get; set; }

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x0600018E RID: 398 RVA: 0x00005CC5 File Offset: 0x00003EC5
		// (set) Token: 0x0600018F RID: 399 RVA: 0x00005CCD File Offset: 0x00003ECD
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public string gender { get; set; }

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000190 RID: 400 RVA: 0x00005CD6 File Offset: 0x00003ED6
		// (set) Token: 0x06000191 RID: 401 RVA: 0x00005CDE File Offset: 0x00003EDE
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public string email { get; set; }

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000192 RID: 402 RVA: 0x00005CE7 File Offset: 0x00003EE7
		// (set) Token: 0x06000193 RID: 403 RVA: 0x00005CEF File Offset: 0x00003EEF
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public string weixinid { get; set; }

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000194 RID: 404 RVA: 0x00005CF8 File Offset: 0x00003EF8
		// (set) Token: 0x06000195 RID: 405 RVA: 0x00005D00 File Offset: 0x00003F00
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public string avatar { get; set; }

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000196 RID: 406 RVA: 0x00005D09 File Offset: 0x00003F09
		// (set) Token: 0x06000197 RID: 407 RVA: 0x00005D11 File Offset: 0x00003F11
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public int enable { get; set; }

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000198 RID: 408 RVA: 0x00005D1A File Offset: 0x00003F1A
		// (set) Token: 0x06000199 RID: 409 RVA: 0x00005D22 File Offset: 0x00003F22
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public string status { get; set; }
	}
}
