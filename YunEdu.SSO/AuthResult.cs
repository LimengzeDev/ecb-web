using System;
using System.Runtime.Serialization;

namespace YunEdu.SSO
{
	// Token: 0x0200002B RID: 43
	[DataContract]
	public class AuthResult
	{
		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060000FE RID: 254 RVA: 0x000032B8 File Offset: 0x000014B8
		// (set) Token: 0x060000FF RID: 255 RVA: 0x000032CF File Offset: 0x000014CF
		[DataMember]
		public string ErrorMsg { get; set; }

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000100 RID: 256 RVA: 0x000032D8 File Offset: 0x000014D8
		// (set) Token: 0x06000101 RID: 257 RVA: 0x000032EF File Offset: 0x000014EF
		[DataMember]
		public WebLoginUser User { get; set; }
	}
}
