using System;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using System.Web;
using log4net;

namespace YunEdu.Weixin.Helpers
{
	// Token: 0x0200004D RID: 77
	internal static class LogHelper
	{
		// Token: 0x060001C2 RID: 450 RVA: 0x00006376 File Offset: 0x00004576
		public static void AddDataBaseLog(string _message, string _comment)
		{
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00006378 File Offset: 0x00004578
		public static void AddInfoLog(string _message)
		{
			LogHelper.log.Info(_message);
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x00006385 File Offset: 0x00004585
		public static void AddWarnLog(string _message)
		{
			LogHelper.log.Warn(_message);
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x00006392 File Offset: 0x00004592
		public static void AddErrorLog(string _message)
		{
			LogHelper.log.Error(_message);
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x0000639F File Offset: 0x0000459F
		public static void AddFatalLog(string _message)
		{
			LogHelper.log.Fatal(_message);
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x000063AC File Offset: 0x000045AC
		public static void AddDebugLog(string logType, string funcName, string connString, string strSql, string logMessage, string logFlag = "1")
		{
			LogHelper.log.Debug(logMessage);
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x000063BA File Offset: 0x000045BA
		public static void AddLog(string logType, string funcName, string connString, string strSql, IDataParameter[] dbParams, string logMessage, string logFlag = "1")
		{
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x000063BC File Offset: 0x000045BC
		public static void AddLogMessage(string _log_user, string _log_org, string _navigator, string _screen, string _message, string _comment)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@log_user", SqlDbType.VarChar, 20),
				new SqlParameter("@log_org", SqlDbType.VarChar, 20),
				new SqlParameter("@log_ip", SqlDbType.VarChar, 50),
				new SqlParameter("@navigator", SqlDbType.VarChar, 50),
				new SqlParameter("@screen", SqlDbType.VarChar, 50),
				new SqlParameter("@log_page", SqlDbType.NVarChar, 50),
				new SqlParameter("@message", SqlDbType.NVarChar, 300),
				new SqlParameter("@comment", SqlDbType.Text)
			};
			array[0].Value = _log_user;
			array[1].Value = _log_org;
			if (_navigator == "")
			{
				array[3].Value = DBNull.Value;
			}
			else
			{
				array[3].Value = _navigator;
			}
			if (_screen == "")
			{
				array[4].Value = DBNull.Value;
			}
			else
			{
				array[4].Value = _screen;
			}
			array[5].Value = HttpContext.Current.Request.Url.PathAndQuery;
			array[6].Value = _message;
			array[7].Value = _comment;
		}

		// Token: 0x040001AA RID: 426
		private static ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

		// Token: 0x0200004E RID: 78
		public enum LogMessageType
		{
			// Token: 0x040001AC RID: 428
			Debug,
			// Token: 0x040001AD RID: 429
			Info,
			// Token: 0x040001AE RID: 430
			Warn,
			// Token: 0x040001AF RID: 431
			Error,
			// Token: 0x040001B0 RID: 432
			Fatal
		}
	}
}
