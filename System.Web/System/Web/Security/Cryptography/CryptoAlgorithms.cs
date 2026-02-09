using System;
using System.Security.Cryptography;

namespace System.Web.Security.Cryptography
{
	// Token: 0x020005FE RID: 1534
	internal static class CryptoAlgorithms
	{
		// Token: 0x06004D8E RID: 19854 RVA: 0x0010D4CF File Offset: 0x0010B6CF
		internal static Aes CreateAes()
		{
			return new AesCryptoServiceProvider();
		}

		// Token: 0x06004D8F RID: 19855 RVA: 0x0010D4D6 File Offset: 0x0010B6D6
		[Obsolete("DES is deprecated and MUST NOT be used by new features. Consider using AES instead.")]
		internal static DES CreateDES()
		{
			return new DESCryptoServiceProvider();
		}

		// Token: 0x06004D90 RID: 19856 RVA: 0x0010D4DD File Offset: 0x0010B6DD
		internal static HMACSHA1 CreateHMACSHA1()
		{
			return new HMACSHA1();
		}

		// Token: 0x06004D91 RID: 19857 RVA: 0x0010D4E4 File Offset: 0x0010B6E4
		internal static HMACSHA256 CreateHMACSHA256()
		{
			return new HMACSHA256();
		}

		// Token: 0x06004D92 RID: 19858 RVA: 0x0010D4EB File Offset: 0x0010B6EB
		internal static HMACSHA384 CreateHMACSHA384()
		{
			return new HMACSHA384();
		}

		// Token: 0x06004D93 RID: 19859 RVA: 0x0010D4F2 File Offset: 0x0010B6F2
		internal static HMACSHA512 CreateHMACSHA512()
		{
			return new HMACSHA512();
		}

		// Token: 0x06004D94 RID: 19860 RVA: 0x0010D4F9 File Offset: 0x0010B6F9
		internal static HMACSHA512 CreateHMACSHA512(byte[] key)
		{
			return new HMACSHA512(key);
		}

		// Token: 0x06004D95 RID: 19861 RVA: 0x0010D501 File Offset: 0x0010B701
		[Obsolete("MD5 is deprecated and MUST NOT be used by new features. Consider using a SHA-2 algorithm instead.")]
		internal static MD5 CreateMD5()
		{
			return new MD5Cng();
		}

		// Token: 0x06004D96 RID: 19862 RVA: 0x0010D508 File Offset: 0x0010B708
		[Obsolete("SHA1 is deprecated and MUST NOT be used by new features. Consider using a SHA-2 algorithm instead.")]
		internal static SHA1 CreateSHA1()
		{
			return new SHA1Cng();
		}

		// Token: 0x06004D97 RID: 19863 RVA: 0x0010D50F File Offset: 0x0010B70F
		internal static SHA256 CreateSHA256()
		{
			return new SHA256Cng();
		}

		// Token: 0x06004D98 RID: 19864 RVA: 0x0010D516 File Offset: 0x0010B716
		internal static SHA384 CreateSHA384()
		{
			return new SHA384Cng();
		}

		// Token: 0x06004D99 RID: 19865 RVA: 0x0010D51D File Offset: 0x0010B71D
		internal static SHA512 CreateSHA512()
		{
			return new SHA512Cng();
		}

		// Token: 0x06004D9A RID: 19866 RVA: 0x0010D524 File Offset: 0x0010B724
		[Obsolete("3DES is deprecated and MUST NOT be used by new features. Consider using AES instead.")]
		internal static TripleDES CreateTripleDES()
		{
			return new TripleDESCryptoServiceProvider();
		}
	}
}
