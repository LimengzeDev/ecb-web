using System;
using System.Configuration;
using YunEdu.Common.DEncrypt;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000057 RID: 87
	public class PubConstant
	{
		// Token: 0x060004C8 RID: 1224 RVA: 0x0005525C File Offset: 0x0005345C
		public static string GetConnectionString(string configName)
		{
			string text = ConfigurationManager.AppSettings[configName];
			string a = ConfigurationManager.AppSettings["ConStringEncrypt"];
			if (a == "true")
			{
				text = DESEncrypt.Decrypt(text);
			}
			return text;
		}
	}
}
