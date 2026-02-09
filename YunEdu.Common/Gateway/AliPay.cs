using System;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace Gateway
{
	// Token: 0x02000007 RID: 7
	public class AliPay
	{
		// Token: 0x0600004E RID: 78 RVA: 0x0000435C File Offset: 0x0000335C
		public static string GetMD5(string s, string _input_charset)
		{
			MD5 md = new MD5CryptoServiceProvider();
			byte[] array = md.ComputeHash(Encoding.GetEncoding(_input_charset).GetBytes(s));
			StringBuilder stringBuilder = new StringBuilder(32);
			for (int i = 0; i < array.Length; i++)
			{
				stringBuilder.Append(array[i].ToString("x").PadLeft(2, '0'));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000043D0 File Offset: 0x000033D0
		public static string[] BubbleSort(string[] r)
		{
			for (int i = 0; i < r.Length; i++)
			{
				bool flag = false;
				for (int j = r.Length - 2; j >= i; j--)
				{
					bool flag2 = string.CompareOrdinal(r[j + 1], r[j]) < 0;
					if (flag2)
					{
						string text = r[j + 1];
						r[j + 1] = r[j];
						r[j] = text;
						flag = true;
					}
				}
				bool flag3 = !flag;
				if (flag3)
				{
					break;
				}
			}
			return r;
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00004454 File Offset: 0x00003454
		public string CreatUrl(string gateway, string service, string partner, string sign_type, string out_trade_no, string subject, string body, string payment_type, string total_fee, string show_url, string seller_email, string key, string return_url, string _input_charset, string notify_url)
		{
			string[] r = new string[]
			{
				"service=" + service,
				"partner=" + partner,
				"subject=" + subject,
				"body=" + body,
				"out_trade_no=" + out_trade_no,
				"total_fee=" + total_fee,
				"show_url=" + show_url,
				"payment_type=" + payment_type,
				"seller_email=" + seller_email,
				"notify_url=" + notify_url,
				"_input_charset=" + _input_charset,
				"return_url=" + return_url
			};
			string[] array = AliPay.BubbleSort(r);
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < array.Length; i++)
			{
				bool flag = i == array.Length - 1;
				if (flag)
				{
					stringBuilder.Append(array[i]);
				}
				else
				{
					stringBuilder.Append(array[i] + "&");
				}
			}
			stringBuilder.Append(key);
			string md = AliPay.GetMD5(stringBuilder.ToString(), _input_charset);
			char[] separator = new char[]
			{
				'='
			};
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append(gateway);
			for (int i = 0; i < array.Length; i++)
			{
				stringBuilder2.Append(array[i].Split(separator)[0] + "=" + HttpUtility.UrlEncode(array[i].Split(separator)[1]) + "&");
			}
			stringBuilder2.Append("sign=" + md + "&sign_type=" + sign_type);
			return stringBuilder2.ToString();
		}
	}
}
