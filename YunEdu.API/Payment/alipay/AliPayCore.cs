using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace YunEdu.API.Payment.alipay
{
	// Token: 0x02000003 RID: 3
	public class AliPayCore
	{
		// Token: 0x0600001D RID: 29 RVA: 0x00002364 File Offset: 0x00000564
		public static Dictionary<string, string> FilterPara(SortedDictionary<string, string> dicArrayPre)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (KeyValuePair<string, string> keyValuePair in dicArrayPre)
			{
				if (keyValuePair.Key.ToLower() != "sign" && keyValuePair.Key.ToLower() != "sign_type" && keyValuePair.Value != "" && keyValuePair.Value != null)
				{
					dictionary.Add(keyValuePair.Key, keyValuePair.Value);
				}
			}
			return dictionary;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002434 File Offset: 0x00000634
		public static string CreateLinkString(Dictionary<string, string> dicArray)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (KeyValuePair<string, string> keyValuePair in dicArray)
			{
				stringBuilder.Append(keyValuePair.Key + "=" + keyValuePair.Value + "&");
			}
			int length = stringBuilder.Length;
			stringBuilder.Remove(length - 1, 1);
			return stringBuilder.ToString();
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000024CC File Offset: 0x000006CC
		public static string CreateLinkStringUrlencode(Dictionary<string, string> dicArray, Encoding code)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (KeyValuePair<string, string> keyValuePair in dicArray)
			{
				stringBuilder.Append(keyValuePair.Key + "=" + HttpUtility.UrlEncode(keyValuePair.Value, code) + "&");
			}
			int length = stringBuilder.Length;
			stringBuilder.Remove(length - 1, 1);
			return stringBuilder.ToString();
		}

		// Token: 0x06000020 RID: 32 RVA: 0x0000256C File Offset: 0x0000076C
		public static void LogResult(string sWord)
		{
			if (!Directory.Exists(AliPayConfig.Log_path))
			{
				Directory.CreateDirectory(AliPayConfig.Log_path);
			}
			string path = AliPayConfig.Log_path + "\\alipay_log_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".txt";
			StreamWriter streamWriter = new StreamWriter(path, false, Encoding.Default);
			streamWriter.Write(sWord);
			streamWriter.Close();
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000025D8 File Offset: 0x000007D8
		public static string GetAbstractToMD5(Stream sFile)
		{
			MD5 md = new MD5CryptoServiceProvider();
			byte[] array = md.ComputeHash(sFile);
			StringBuilder stringBuilder = new StringBuilder(32);
			for (int i = 0; i < array.Length; i++)
			{
				stringBuilder.Append(array[i].ToString("x").PadLeft(2, '0'));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002640 File Offset: 0x00000840
		public static string GetAbstractToMD5(byte[] dataFile)
		{
			MD5 md = new MD5CryptoServiceProvider();
			byte[] array = md.ComputeHash(dataFile);
			StringBuilder stringBuilder = new StringBuilder(32);
			for (int i = 0; i < array.Length; i++)
			{
				stringBuilder.Append(array[i].ToString("x").PadLeft(2, '0'));
			}
			return stringBuilder.ToString();
		}
	}
}
