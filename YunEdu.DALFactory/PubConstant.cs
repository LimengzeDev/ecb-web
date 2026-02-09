using System;
using System.Configuration;
using YunEdu.Common.DEncrypt;

namespace YunEdu.DALFactory
{
	// Token: 0x02000004 RID: 4
	public class PubConstant
	{
		// Token: 0x0600006D RID: 109 RVA: 0x000035D0 File Offset: 0x000017D0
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
