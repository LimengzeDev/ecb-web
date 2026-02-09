using System;
using System.Web.Security;

namespace ECB.API.Common.DEncrypt
{
	// Token: 0x02000029 RID: 41
	public class MD5Encrypt
	{
		// Token: 0x060001BA RID: 442 RVA: 0x0000E3C0 File Offset: 0x0000C5C0
		public static string MD5_32(string original)
		{
			return FormsAuthentication.HashPasswordForStoringInConfigFile(original, "MD5").ToLower();
		}

		// Token: 0x060001BB RID: 443 RVA: 0x0000E3E4 File Offset: 0x0000C5E4
		public static string MD5_16(string original)
		{
			return MD5Encrypt.MD5_32(original).Substring(8, 16);
		}
	}
}
