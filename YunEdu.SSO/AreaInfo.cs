using System;

namespace YunEdu.SSO
{
	// Token: 0x02000022 RID: 34
	public class AreaInfo : BisicMsg
	{
		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x00002E70 File Offset: 0x00001070
		// (set) Token: 0x060000B6 RID: 182 RVA: 0x00002E87 File Offset: 0x00001087
		public string ColumnId { get; set; }

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x00002E90 File Offset: 0x00001090
		// (set) Token: 0x060000B8 RID: 184 RVA: 0x00002EA7 File Offset: 0x000010A7
		public string AreaName { get; set; }

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x00002EB0 File Offset: 0x000010B0
		// (set) Token: 0x060000BA RID: 186 RVA: 0x00002EC7 File Offset: 0x000010C7
		public string AreaPathName { get; set; }

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000BB RID: 187 RVA: 0x00002ED0 File Offset: 0x000010D0
		// (set) Token: 0x060000BC RID: 188 RVA: 0x00002EE7 File Offset: 0x000010E7
		public string SchoolPeriod { get; set; }

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000BD RID: 189 RVA: 0x00002EF0 File Offset: 0x000010F0
		// (set) Token: 0x060000BE RID: 190 RVA: 0x00002F07 File Offset: 0x00001107
		public string PropeCode { get; set; }

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000BF RID: 191 RVA: 0x00002F10 File Offset: 0x00001110
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x00002F27 File Offset: 0x00001127
		public string AreaCode { get; set; }
	}
}
