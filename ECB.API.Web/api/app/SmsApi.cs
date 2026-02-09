using System;
using System.Reflection;
using System.Text;
using System.Web;
using ECB.API.Web.cn.entinfo.sdk;
using log4net;

namespace ECB.API.Web.api.app
{
	// Token: 0x0200004D RID: 77
	internal class SmsApi
	{
		// Token: 0x06000337 RID: 823 RVA: 0x0003F088 File Offset: 0x0003D288
		public static bool SendMessage(string sn, string pwd, string mobiles, string content, string ext, string stime, string rrid)
		{
			string result = SmsApi.sms.mt(sn, pwd, mobiles, content, ext, stime, rrid);
			return SmsApi.CheckResult(sn, result);
		}

		// Token: 0x06000338 RID: 824 RVA: 0x0003F0B8 File Offset: 0x0003D2B8
		public static bool SendMessageCustom(string sn, string pwd, string mobiles, string content, string ext, string stime, string rrid)
		{
			string result = SmsApi.sms.gxmt(sn, pwd, mobiles, content, ext, stime, rrid);
			return SmsApi.CheckResult(sn, result);
		}

		// Token: 0x06000339 RID: 825 RVA: 0x0003F0E8 File Offset: 0x0003D2E8
		public static bool MdSmsSend_u(string sn, string pwd, string mobiles, string content, string ext, string stime, string rrid)
		{
			string result = SmsApi.sms.mdSmsSend_u(sn, pwd, mobiles, content, ext, stime, rrid);
			return SmsApi.CheckResult(sn, result);
		}

		// Token: 0x0600033A RID: 826 RVA: 0x0003F118 File Offset: 0x0003D318
		public static string Balance(string sn, string pwd)
		{
			string text = SmsApi.sms.balance(sn, pwd);
			string result;
			if (text.StartsWith("-"))
			{
				result = "发送失败！" + SmsApi.GetWhy(text) + "。返回值是：" + text;
			}
			else
			{
				result = "余额是：" + text;
			}
			return result;
		}

		// Token: 0x0600033B RID: 827 RVA: 0x0003F170 File Offset: 0x0003D370
		public static string Mo(string sn, string pwd)
		{
			string text = SmsApi.sms.mo(sn, pwd);
			string result;
			if (text.StartsWith("-"))
			{
				result = "查询失败！返回值是：" + text;
			}
			else if (text.Equals("1"))
			{
				result = "当前没有用户上行短信";
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder();
				string[] array = text.Split(new char[]
				{
					'\n'
				});
				for (int i = 0; i < array.Length; i++)
				{
					string[] array2 = array[i].Split(new char[]
					{
						','
					});
					stringBuilder.AppendLine("第" + (i + 1).ToString() + "条");
					stringBuilder.AppendLine("手机号:" + array2[2]);
					stringBuilder.AppendLine("回复内容:" + HttpUtility.UrlDecode(array2[3], Encoding.GetEncoding("gb2312")));
					stringBuilder.AppendLine("回复时间:" + array2[4]);
				}
				result = stringBuilder.ToString();
			}
			return result;
		}

		// Token: 0x0600033C RID: 828 RVA: 0x0003F2A4 File Offset: 0x0003D4A4
		public static string ChargeUp(string sn, string pwd, string CardNo, string CardPwd)
		{
			return SmsApi.sms.ChargUp(sn, pwd, CardNo, CardPwd);
		}

		// Token: 0x0600033D RID: 829 RVA: 0x0003F2C8 File Offset: 0x0003D4C8
		private static bool CheckResult(string sn, string result)
		{
			bool result2;
			if (result.StartsWith("-"))
			{
				result2 = false;
				string why = SmsApi.GetWhy(result);
				SmsApi.log.Info(string.Format("推送短信信息失败,序列号：" + sn + "，失败原因：" + why, new object[0]));
			}
			else
			{
				result2 = true;
			}
			return result2;
		}

		// Token: 0x0600033E RID: 830 RVA: 0x0003F328 File Offset: 0x0003D528
		private static string GetWhy(string code)
		{
			switch (code)
			{
			case "-2":
				return "序列号未注册或加密不对";
			case "-4":
				return "余额不足";
			case "-6":
				return "参数错误，请检测所有参数";
			case "-7":
				return "权限受限";
			case "-9":
				return "扩展码权限错误";
			case "-10":
				return "内容过长，短信不得超过500个字符";
			case "-20":
				return "相同手机号，相同内容重复提交";
			case "-22":
				return "Ip鉴权失败";
			}
			return "错误，请调试程序";
		}

		// Token: 0x04000173 RID: 371
		private static WebService sms = new WebService();

		// Token: 0x04000174 RID: 372
		private static ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
	}
}
