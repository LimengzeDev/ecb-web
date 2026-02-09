using System;
using System.Data;
using System.Web;
using JsonHelper;
using YunEdu.DBUtility;

namespace YunEdu.Web.api
{
	// Token: 0x020000E1 RID: 225
	public class GetUserInfos : IHttpHandler
	{
		// Token: 0x0600062C RID: 1580 RVA: 0x00087F50 File Offset: 0x00086150
		public void ProcessRequest(HttpContext context)
		{
			string text = "";
			try
			{
				string a = context.Request.Form["Account"];
				string a2 = context.Request.Form["Password"];
				string a3 = context.Request.Form["APIKey"];
				string text2 = context.Request.Form["TimeSpan"];
				if (a == "jx_ncsz" && a2 == "de4b02baec87add17b609f2632f48e9f" && a3 == "844d3f08e1ba44f8ace604ce70febad3")
				{
					string sqlstring = "SELECT distinct a.UserId,\r\n                                               a.UserName,\r\n                                               b.Password,\r\n                                               b.PasswordSalt\r\n                                        FROM   aspnet_Users a\r\n                                               INNER JOIN aspnet_Membership b\r\n                                                    ON  a.UserId = b.UserId\r\n                                                    AND b.ColumnID = 144\r\n                                               LEFT JOIN aspnet_UsersInRoles c\r\n                                                    ON  a.UserId = c.UserId\r\n                                        WHERE  c.ColumnDepth = 6";
					DataSet dataSet = DbHelperSQL.Query(sqlstring, DbHelperSQL.CommonConnection);
					if (dataSet != null && dataSet.Tables.Count > 0)
					{
						text = Json.DataTableToJSON(dataSet.Tables[0], "dt");
						text = text.Replace("{\"dt\"", "{\"ResultCode\":\"000\",\"ResultMsg\"");
					}
				}
				else
				{
					text = string.Format("{{\"ResultCode\":\"001\",\"ResultMsg\":\"{0}\"}}", "身份验证失败！");
				}
			}
			catch (Exception ex)
			{
				text = string.Format("{{\"ResultCode\":\"002\",\"ResultMsg\":\"错误：{0}\"}}", ex.Message);
			}
			finally
			{
				context.Response.Write(text);
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600062D RID: 1581 RVA: 0x00088088 File Offset: 0x00086288
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
