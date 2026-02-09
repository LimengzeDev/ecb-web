using System;

// Token: 0x02000249 RID: 585
public class UploadResult
{
	// Token: 0x17000127 RID: 295
	// (get) Token: 0x06001120 RID: 4384 RVA: 0x0015495A File Offset: 0x00152B5A
	// (set) Token: 0x06001121 RID: 4385 RVA: 0x00154962 File Offset: 0x00152B62
	public UploadState State { get; set; }

	// Token: 0x17000128 RID: 296
	// (get) Token: 0x06001122 RID: 4386 RVA: 0x0015496B File Offset: 0x00152B6B
	// (set) Token: 0x06001123 RID: 4387 RVA: 0x00154973 File Offset: 0x00152B73
	public string Url { get; set; }

	// Token: 0x17000129 RID: 297
	// (get) Token: 0x06001124 RID: 4388 RVA: 0x0015497C File Offset: 0x00152B7C
	// (set) Token: 0x06001125 RID: 4389 RVA: 0x00154984 File Offset: 0x00152B84
	public string OriginFileName { get; set; }

	// Token: 0x1700012A RID: 298
	// (get) Token: 0x06001126 RID: 4390 RVA: 0x0015498D File Offset: 0x00152B8D
	// (set) Token: 0x06001127 RID: 4391 RVA: 0x00154995 File Offset: 0x00152B95
	public string ErrorMessage { get; set; }
}
