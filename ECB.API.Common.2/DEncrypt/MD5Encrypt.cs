using System;
using System.Web.Security;

namespace ECB.API.Common.DEncrypt
{
	// Token: 0x0200001D RID: 29
	public class MD5Encrypt
	{
		// Token: 0x06000090 RID: 144 RVA: 0x000063D8 File Offset: 0x000045D8
		public static string MD5_32(string original)
		{
			return FormsAuthentication.HashPasswordForStoringInConfigFile(original, "MD5").ToLower();
		}

		// Token: 0x06000091 RID: 145 RVA: 0x000063FC File Offset: 0x000045FC
		public static string MD5_16(string original)
		{
			return MD5Encrypt.MD5_32(original).Substring(8, 16);
		}
	}
}
