using System;
using System.Collections.Generic;
using System.Configuration;

namespace YunEdu.Common
{
	// Token: 0x0200002F RID: 47
	public static class LoginHelper
	{
		// Token: 0x06000198 RID: 408 RVA: 0x0001063C File Offset: 0x0000F63C
		public static string GetWebName()
		{
			return ConfigurationManager.AppSettings["webName"].ToString();
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00010664 File Offset: 0x0000F664
		public static string GetLogoutUrl()
		{
			return ConfigurationManager.AppSettings["logOutUrl"].ToString();
		}

		// Token: 0x0600019A RID: 410 RVA: 0x0001068C File Offset: 0x0000F68C
		public static Dictionary<string, string> GetSites()
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			bool flag = !dictionary.ContainsKey("fudao");
			if (flag)
			{
				dictionary.Add("fudao", "http://jj.taozhi63.com/");
			}
			bool flag2 = !dictionary.ContainsKey("rm");
			if (flag2)
			{
				dictionary.Add("rm", "http://wk.taozhi63.com/");
			}
			bool flag3 = !dictionary.ContainsKey("replys");
			if (flag3)
			{
				dictionary.Add("replys", "http://dy.taozhi63.com/");
			}
			bool flag4 = !dictionary.ContainsKey("course");
			if (flag4)
			{
				dictionary.Add("course", "http://kc.taozhi63.com/");
			}
			bool flag5 = !dictionary.ContainsKey("blog");
			if (flag5)
			{
				dictionary.Add("blog", "http://blog.taozhi63.com/");
			}
			bool flag6 = !dictionary.ContainsKey("sms");
			if (flag6)
			{
				dictionary.Add("sms", "http://sms.taozhi63.com/");
			}
			bool flag7 = !dictionary.ContainsKey("kaoshi");
			if (flag7)
			{
				dictionary.Add("kaoshi", "http://kaoshi.taozhi63.com/");
			}
			bool flag8 = !dictionary.ContainsKey("news");
			if (flag8)
			{
				dictionary.Add("news", "http://news.taozhi63.com/");
			}
			bool flag9 = !dictionary.ContainsKey("help");
			if (flag9)
			{
				dictionary.Add("help", "http://help.taozhi63.com/");
			}
			return dictionary;
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00010800 File Offset: 0x0000F800
		public static Dictionary<string, string> QueryStringToDic(string QueryString)
		{
			string[] array = QueryString.Split(new char[]
			{
				'&'
			});
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (string text in array)
			{
				string[] array3 = text.Split(new char[]
				{
					'='
				});
				bool flag = !dictionary.ContainsKey(array3[0]);
				if (flag)
				{
					dictionary.Add(array3[0], array3[1]);
				}
			}
			return dictionary;
		}
	}
}
