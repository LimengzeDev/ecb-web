using System;
using System.Reflection;
using System.Text;
using System.Web;
using log4net;
using YunEdu.Web.cn.entinfo.sdk;

namespace YunEdu.Web.Admin.sms
{
	// Token: 0x0200008C RID: 140
	public class sms_common
	{
		// Token: 0x06000352 RID: 850 RVA: 0x0003B1BC File Offset: 0x000393BC
		public static bool SendMessage(string sn, string pwd, string mobiles, string content, string ext, string stime, string rrid)
		{
			string result = sms_common.sms.mt(sn, pwd, mobiles, content, ext, stime, rrid);
			return sms_common.CheckResult(sn, result);
		}

		// Token: 0x06000353 RID: 851 RVA: 0x0003B1E8 File Offset: 0x000393E8
		public static bool SendMessageCustom(string sn, string pwd, string mobiles, string content, string ext, string stime, string rrid)
		{
			string result = sms_common.sms.gxmt(sn, pwd, mobiles, content, ext, stime, rrid);
			return sms_common.CheckResult(sn, result);
		}

		// Token: 0x06000354 RID: 852 RVA: 0x0003B214 File Offset: 0x00039414
		public static bool MdSmsSend_u(string sn, string pwd, string mobiles, string content, string ext, string stime, string rrid)
		{
			string result = sms_common.sms.mdSmsSend_u(sn, pwd, mobiles, content, ext, stime, rrid);
			return sms_common.CheckResult(sn, result);
		}

		// Token: 0x06000355 RID: 853 RVA: 0x0003B240 File Offset: 0x00039440
		public static string Balance(string sn, string pwd)
		{
			string text = sms_common.sms.balance(sn, pwd);
			if (text.StartsWith("-"))
			{
				return "发送失败！" + sms_common.GetWhy(text) + "。返回值是：" + text;
			}
			return "余额是：" + text;
		}

		// Token: 0x06000356 RID: 854 RVA: 0x0003B28C File Offset: 0x0003948C
		public static string Mo(string sn, string pwd)
		{
			string text = sms_common.sms.mo(sn, pwd);
			if (text.StartsWith("-"))
			{
				return "查询失败！返回值是：" + text;
			}
			if (text.Equals("1"))
			{
				return "当前没有用户上行短信";
			}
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
			return stringBuilder.ToString();
		}

		// Token: 0x06000357 RID: 855 RVA: 0x0003B394 File Offset: 0x00039594
		public static string ChargeUp(string sn, string pwd, string CardNo, string CardPwd)
		{
			return sms_common.sms.ChargUp(sn, pwd, CardNo, CardPwd);
		}

		// Token: 0x06000358 RID: 856 RVA: 0x0003B3B4 File Offset: 0x000395B4
		private static bool CheckResult(string sn, string result)
		{
			bool result2;
			if (result.StartsWith("-"))
			{
				result2 = false;
				string why = sms_common.GetWhy(result);
				sms_common.log.Info(string.Format("推送短信信息失败,序列号：" + sn + "，失败原因：" + why, new object[0]));
			}
			else
			{
				result2 = true;
			}
			return result2;
		}

		// Token: 0x06000359 RID: 857 RVA: 0x0003B404 File Offset: 0x00039604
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

		// Token: 0x040006D0 RID: 1744
		private static WebService sms = new WebService();

		// Token: 0x040006D1 RID: 1745
		private static ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
	}
}
