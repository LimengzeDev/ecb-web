using System;
using System.Collections.Generic;
using System.Text;

namespace Xkw.OpenAuth
{
	// Token: 0x0200023C RID: 572
	internal class SignatureHelper
	{
		// Token: 0x060010BF RID: 4287 RVA: 0x00152C34 File Offset: 0x00150E34
		public static string GenerateSignature(string url, string secret)
		{
			int num = url.IndexOf("?");
			if (num > -1)
			{
				string text = url.Substring(num + 1);
				string[] array = text.Split(new char[]
				{
					'&'
				});
				Array.Sort<string>(array);
				StringBuilder stringBuilder = new StringBuilder();
				foreach (string text2 in array)
				{
					string[] array3 = text2.Split(new char[]
					{
						'='
					}, 2);
					stringBuilder.Append(array3[1]);
				}
				stringBuilder.Append(secret);
				return CryptoUtils.EncryptMD5(stringBuilder.ToString());
			}
			return "";
		}

		// Token: 0x060010C0 RID: 4288 RVA: 0x00152CDC File Offset: 0x00150EDC
		public static string GenerateSignature(SortedDictionary<string, string> paramDic, string secret)
		{
			if (paramDic.Count > 0)
			{
				string encryptString = string.Join("", paramDic.Values) + secret;
				return CryptoUtils.EncryptMD5(encryptString);
			}
			return "";
		}

		// Token: 0x060010C1 RID: 4289 RVA: 0x00152D18 File Offset: 0x00150F18
		public static string GenerateSignature(SortedList<string, string> paramList, string secret)
		{
			if (paramList.Count > 0)
			{
				string encryptString = string.Join("", paramList.Values) + secret;
				return CryptoUtils.EncryptMD5(encryptString);
			}
			return "";
		}
	}
}
