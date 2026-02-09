using System;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using System.Web;
using log4net;

namespace YunEdu.DBUtility
{
	// Token: 0x02000007 RID: 7
	public static class LogHelper
	{
		// Token: 0x06000052 RID: 82 RVA: 0x000046CF File Offset: 0x000036CF
		public static void AddDataBaseLog(string _message, string _comment)
		{
		}

		// Token: 0x06000053 RID: 83 RVA: 0x000046D1 File Offset: 0x000036D1
		public static void AddInfoLog(string _message)
		{
			LogHelper.log.Info(_message);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x000046DE File Offset: 0x000036DE
		public static void AddWarnLog(string _message)
		{
			LogHelper.log.Warn(_message);
		}

		// Token: 0x06000055 RID: 85 RVA: 0x000046EB File Offset: 0x000036EB
		public static void AddErrorLog(string _message)
		{
			LogHelper.log.Error(_message);
		}

		// Token: 0x06000056 RID: 86 RVA: 0x000046F8 File Offset: 0x000036F8
		public static void AddFatalLog(string _message)
		{
			LogHelper.log.Fatal(_message);
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00004705 File Offset: 0x00003705
		public static void AddDebugLog(string logType, string funcName, string connString, string strSql, string logMessage, string logFlag = "1")
		{
			LogHelper.log.Debug(logMessage);
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00004713 File Offset: 0x00003713
		public static void AddLog(string logType, string funcName, string connString, string strSql, IDataParameter[] dbParams, string logMessage, string logFlag = "1")
		{
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00004718 File Offset: 0x00003718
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

		// Token: 0x04000003 RID: 3
		private static ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

		// Token: 0x02000008 RID: 8
		public enum LogMessageType
		{
			// Token: 0x04000005 RID: 5
			Debug,
			// Token: 0x04000006 RID: 6
			Info,
			// Token: 0x04000007 RID: 7
			Warn,
			// Token: 0x04000008 RID: 8
			Error,
			// Token: 0x04000009 RID: 9
			Fatal
		}
	}
}
