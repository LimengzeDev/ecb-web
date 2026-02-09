using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using Newtonsoft.Json;
using WeiXin.BLL;
using YunEdu.Common;

namespace WeiXin.Web.weixin.ajax
{
	// Token: 0x0200000F RID: 15
	public class WeiXinStat : IHttpHandler
	{
		// Token: 0x06000050 RID: 80 RVA: 0x000052A4 File Offset: 0x000034A4
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			string a;
			if (!string.IsNullOrEmpty(text) && (a = text) != null)
			{
				if (a == "GetUserStatusStat")
				{
					this.GetUserStatusStat(context);
					return;
				}
				if (a == "GetSchoolsStat")
				{
					this.GetSchoolsStat(context);
					return;
				}
				if (a == "GetUserStatusDetail")
				{
					this.GetUserStatusDetail(context);
					return;
				}
				if (!(a == "GetUserList"))
				{
					return;
				}
				this.GetUserList(context);
			}
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00005328 File Offset: 0x00003528
		private void GetUserStatusStat(HttpContext context)
		{
			string s = string.Empty;
			int columnId;
			if (int.TryParse(context.Request.QueryString["columnId"], out columnId))
			{
				DataSet userStatusStatByClass = this.bll_wx_users.GetUserStatusStatByClass(columnId);
				if (userStatusStatByClass != null && userStatusStatByClass.Tables.Count > 0 && userStatusStatByClass.Tables[0].Rows.Count > 0)
				{
					s = JsonConvert.SerializeObject(userStatusStatByClass);
				}
			}
			context.Response.Write(s);
		}

		// Token: 0x06000052 RID: 82 RVA: 0x000053A4 File Offset: 0x000035A4
		private void GetSchoolsStat(HttpContext context)
		{
			string s = string.Empty;
			int columnId;
			if (int.TryParse(context.Request.QueryString["columnId"], out columnId))
			{
				DataSet userStatusStatBySchool = this.bll_wx_users.GetUserStatusStatBySchool(columnId);
				if (userStatusStatBySchool != null && userStatusStatBySchool.Tables.Count > 0 && userStatusStatBySchool.Tables[0].Rows.Count > 0)
				{
					s = JsonConvert.SerializeObject(userStatusStatBySchool);
				}
			}
			context.Response.Write(s);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00005420 File Offset: 0x00003620
		private void GetUserStatusDetail(HttpContext context)
		{
			string s = string.Empty;
			int columnId;
			if (int.TryParse(context.Request.QueryString["columnId"], out columnId))
			{
				DataSet value = new DataSet();
				string text = context.Request.QueryString["category"];
				switch ((CodeTable.AdminRoleLevel)Enum.Parse(typeof(CodeTable.AdminRoleLevel), context.Request.QueryString["roleLevel"]))
				{
				case CodeTable.AdminRoleLevel.Teacher:
					if (text.ToLower().Equals("class"))
					{
						value = this.bll_wx_users.GetTeacherStatusStatByClass(columnId);
					}
					else if (text.ToLower().Equals("school"))
					{
						value = this.bll_wx_users.GetTeacherStatusStatBySchool(columnId);
					}
					break;
				case CodeTable.AdminRoleLevel.Students:
					if (text.ToLower().Equals("class"))
					{
						value = this.bll_wx_users.GetStudentStatusStatByClass(columnId);
					}
					else if (text.ToLower().Equals("school"))
					{
						value = this.bll_wx_users.GetStudentStatusStatBySchool(columnId);
					}
					break;
				case CodeTable.AdminRoleLevel.Parents:
					if (text.ToLower().Equals("class"))
					{
						value = this.bll_wx_users.GetFamilyStatusStatByClass(columnId);
					}
					else if (text.ToLower().Equals("school"))
					{
						value = this.bll_wx_users.GetFamilyStatusStatBySchool(columnId);
					}
					break;
				}
				s = JsonConvert.SerializeObject(value);
				context.Response.Write(s);
			}
		}

		// Token: 0x06000054 RID: 84 RVA: 0x0000559C File Offset: 0x0000379C
		private void GetUserList(HttpContext context)
		{
			string s = string.Empty;
			int columnId;
			if (int.TryParse(context.Request.QueryString["ColumnId"], out columnId))
			{
				int num = 10;
				int currentPageIndex = int.Parse(context.Request.QueryString["CurrentPageIndex"]);
				string status = context.Request.QueryString["Status"];
				Guid empty = Guid.Empty;
				Guid.TryParse(context.Request.QueryString["Class"], out empty);
				DataSet dataSet = new DataSet();
				int num2 = 0;
				switch ((CodeTable.AdminRoleLevel)Enum.Parse(typeof(CodeTable.AdminRoleLevel), context.Request.QueryString["RoleLevel"]))
				{
				case CodeTable.AdminRoleLevel.Teacher:
					num2 = this.bll_wx_users.GetTeachersCount(columnId, status, empty);
					dataSet = this.bll_wx_users.GetTeachers(columnId, status, empty, num, currentPageIndex);
					break;
				case CodeTable.AdminRoleLevel.Students:
					num2 = this.bll_wx_users.GetStudentsCount(columnId, status, empty);
					dataSet = this.bll_wx_users.GetStudents(columnId, status, empty, num, currentPageIndex);
					break;
				case CodeTable.AdminRoleLevel.Parents:
					num2 = this.bll_wx_users.GetFamilysCount(columnId, status, empty);
					dataSet = this.bll_wx_users.GetFamilys(columnId, status, empty, num, currentPageIndex);
					break;
				}
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				int num3 = (int)Math.Ceiling((double)num2 / (double)num);
				dictionary.Add("pages", num3);
				dictionary.Add("dt", dataSet.Tables[0]);
				s = JsonConvert.SerializeObject(dictionary);
			}
			context.Response.Write(s);
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000055 RID: 85 RVA: 0x00005744 File Offset: 0x00003944
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400008B RID: 139
		private WX_Users bll_wx_users = new WX_Users();
	}
}
