using System;
using System.Web;
using log4net;

namespace YunEdu.Common
{
	// Token: 0x02000018 RID: 24
	internal class LogHelper
	{
		// Token: 0x060000A2 RID: 162 RVA: 0x000087CC File Offset: 0x000077CC
		public static void Operate_Log(string operateType, string describe)
		{
			ILog logger = LogManager.GetLogger("iNotes");
			MDC.Set("OperateType", operateType);
			MDC.Set("Describe", describe);
			MDC.Set("Userid", HttpContext.Current.Session["userid"].ToString());
			MDC.Set("OperateTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
			logger.Info("");
		}
	}
}
