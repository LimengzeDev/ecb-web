using System;
using System.Web.Security;

namespace XueYun.Common.DEncrypt
{
	// Token: 0x02000020 RID: 32
	public class MD5Encrypt
	{
		// Token: 0x060000A9 RID: 169 RVA: 0x00006E64 File Offset: 0x00005064
		public static string MD5_32(string original)
		{
			return FormsAuthentication.HashPasswordForStoringInConfigFile(original, "MD5").ToLower();
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00006E88 File Offset: 0x00005088
		public static string MD5_16(string original)
		{
			return MD5Encrypt.MD5_32(original).Substring(8, 16);
		}
	}
}
