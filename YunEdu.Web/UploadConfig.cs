using System;

// Token: 0x02000248 RID: 584
public class UploadConfig
{
	// Token: 0x17000121 RID: 289
	// (get) Token: 0x06001113 RID: 4371 RVA: 0x001548EC File Offset: 0x00152AEC
	// (set) Token: 0x06001114 RID: 4372 RVA: 0x001548F4 File Offset: 0x00152AF4
	public string PathFormat { get; set; }

	// Token: 0x17000122 RID: 290
	// (get) Token: 0x06001115 RID: 4373 RVA: 0x001548FD File Offset: 0x00152AFD
	// (set) Token: 0x06001116 RID: 4374 RVA: 0x00154905 File Offset: 0x00152B05
	public string UploadFieldName { get; set; }

	// Token: 0x17000123 RID: 291
	// (get) Token: 0x06001117 RID: 4375 RVA: 0x0015490E File Offset: 0x00152B0E
	// (set) Token: 0x06001118 RID: 4376 RVA: 0x00154916 File Offset: 0x00152B16
	public int SizeLimit { get; set; }

	// Token: 0x17000124 RID: 292
	// (get) Token: 0x06001119 RID: 4377 RVA: 0x0015491F File Offset: 0x00152B1F
	// (set) Token: 0x0600111A RID: 4378 RVA: 0x00154927 File Offset: 0x00152B27
	public string[] AllowExtensions { get; set; }

	// Token: 0x17000125 RID: 293
	// (get) Token: 0x0600111B RID: 4379 RVA: 0x00154930 File Offset: 0x00152B30
	// (set) Token: 0x0600111C RID: 4380 RVA: 0x00154938 File Offset: 0x00152B38
	public bool Base64 { get; set; }

	// Token: 0x17000126 RID: 294
	// (get) Token: 0x0600111D RID: 4381 RVA: 0x00154941 File Offset: 0x00152B41
	// (set) Token: 0x0600111E RID: 4382 RVA: 0x00154949 File Offset: 0x00152B49
	public string Base64Filename { get; set; }
}
