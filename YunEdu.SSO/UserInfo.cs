using System;

namespace YunEdu.SSO
{
	// Token: 0x02000023 RID: 35
	public class UserInfo : BisicMsg
	{
		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x00002F38 File Offset: 0x00001138
		// (set) Token: 0x060000C3 RID: 195 RVA: 0x00002F4F File Offset: 0x0000114F
		public string CName { get; set; }

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00002F58 File Offset: 0x00001158
		// (set) Token: 0x060000C5 RID: 197 RVA: 0x00002F6F File Offset: 0x0000116F
		public string ColumnId { get; set; }

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x00002F78 File Offset: 0x00001178
		// (set) Token: 0x060000C7 RID: 199 RVA: 0x00002F8F File Offset: 0x0000118F
		public string AreaName { get; set; }

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x00002F98 File Offset: 0x00001198
		// (set) Token: 0x060000C9 RID: 201 RVA: 0x00002FAF File Offset: 0x000011AF
		public string RoleNames { get; set; }

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000CA RID: 202 RVA: 0x00002FB8 File Offset: 0x000011B8
		// (set) Token: 0x060000CB RID: 203 RVA: 0x00002FCF File Offset: 0x000011CF
		public string UserName { get; set; }

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000CC RID: 204 RVA: 0x00002FD8 File Offset: 0x000011D8
		// (set) Token: 0x060000CD RID: 205 RVA: 0x00002FEF File Offset: 0x000011EF
		public string Photo { get; set; }

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000CE RID: 206 RVA: 0x00002FF8 File Offset: 0x000011F8
		// (set) Token: 0x060000CF RID: 207 RVA: 0x0000300F File Offset: 0x0000120F
		public string RoleLevels { get; set; }
	}
}
