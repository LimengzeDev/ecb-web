using System;

namespace OA.WebApi
{
	// Token: 0x02000010 RID: 16
	public class LoginModel
	{
		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000094 RID: 148 RVA: 0x000040D9 File Offset: 0x000022D9
		// (set) Token: 0x06000095 RID: 149 RVA: 0x000040E1 File Offset: 0x000022E1
		public int ErrCode { get; set; }

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000096 RID: 150 RVA: 0x000040EA File Offset: 0x000022EA
		// (set) Token: 0x06000097 RID: 151 RVA: 0x000040F2 File Offset: 0x000022F2
		public string Message { get; set; }

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000098 RID: 152 RVA: 0x000040FB File Offset: 0x000022FB
		// (set) Token: 0x06000099 RID: 153 RVA: 0x00004103 File Offset: 0x00002303
		public string ReturnUri { get; set; }

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600009A RID: 154 RVA: 0x0000410C File Offset: 0x0000230C
		// (set) Token: 0x0600009B RID: 155 RVA: 0x00004114 File Offset: 0x00002314
		public int Status { get; set; }
	}
}
