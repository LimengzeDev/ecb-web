using System;
using System.Web.Security;

namespace YunEdu.Common.DEncrypt
{
	// Token: 0x0200004D RID: 77
	public class MD5Encrypt
	{
		// Token: 0x060002B8 RID: 696 RVA: 0x0001AE88 File Offset: 0x00019E88
		public static string MD5_32(string original)
		{
			return FormsAuthentication.HashPasswordForStoringInConfigFile(original, "MD5").ToLower();
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0001AEAC File Offset: 0x00019EAC
		public static string MD5_16(string original)
		{
			return MD5Encrypt.MD5_32(original).Substring(8, 16);
		}
	}
}
