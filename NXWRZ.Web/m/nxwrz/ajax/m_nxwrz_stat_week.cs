using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using Newtonsoft.Json;
using NXWRZ.BLL;
using NXWRZ.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace NXWRZ.Web.m.nxwrz.ajax
{
	// Token: 0x02000003 RID: 3
	public class m_nxwrz_stat_week : IHttpHandler
	{
		// Token: 0x06000006 RID: 6 RVA: 0x000026B8 File Offset: 0x000008B8
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (context.User.Identity.IsAuthenticated)
			{
				this.ac.CheckIsHistory(false);
				string text = context.Request.QueryString["action"];
				string a;
				if ((a = text) != null)
				{
					if (!(a == "GetWeekStat"))
					{
						return;
					}
					this.GetWeekStat(context);
				}
			}
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002724 File Offset: 0x00000924
		private void GetWeekStat(HttpContext context)
		{
			string text = context.Request.QueryString["gradecode"];
			Guid guid;
			Guid.TryParse(context.Request.QueryString["dutyId"], out guid);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			DataSet dataSet = new DataSet();
			if (guid != Guid.Empty && !string.IsNullOrEmpty(text))
			{
				NXWRZ.BLL.nxwrz_records nxwrz_records = new NXWRZ.BLL.nxwrz_records();
				NXWRZ.BLL.nxwrz_dutys nxwrz_dutys = new NXWRZ.BLL.nxwrz_dutys();
				YunEdu.BLL.JC_GradeInfos jc_GradeInfos = new YunEdu.BLL.JC_GradeInfos();
				YunEdu.BLL.JC_Subjects jc_Subjects = new YunEdu.BLL.JC_Subjects();
				YunEdu.Model.JC_GradeInfos grade = jc_GradeInfos.GetGrade(this.ac.modelAreaUser.ColumnID, text);
				NXWRZ.Model.nxwrz_dutys model = nxwrz_dutys.GetModel(guid);
				bool flag = false;
				string teachClassIds = jc_Subjects.GetTeachClassIds(this.ac.modelAreaUser.ColumnID, this.ac.UserName, grade.ID.ToString());
				if (this.ac.RoleLevel.Contains(4.ToString()))
				{
					dataSet = nxwrz_records.GetStatWeek(this.ac.modelAreaUser.ColumnID, text, guid, "");
					flag = true;
				}
				else if (this.ac.RoleLevel.Contains(6.ToString()))
				{
					dataSet = nxwrz_records.GetStatWeek(this.ac.modelAreaUser.ColumnID, text, guid, teachClassIds);
				}
				dictionary.Add("title", string.Concat(new string[]
				{
					"第",
					model.WeekNum.ToString(),
					"周[",
					model.StartTime.Value.ToString("yyyy-MM-dd"),
					"至",
					model.EndTime.Value.ToString("yyyy-MM-dd"),
					"]"
				}));
				dictionary.Add("subtitle", grade.GradeName + "校务日志周报");
				dictionary.Add("ds", dataSet.Tables[0]);
				dictionary.Add("classIds", teachClassIds);
				dictionary.Add("IsAll", flag);
			}
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000008 RID: 8 RVA: 0x0000297F File Offset: 0x00000B7F
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000006 RID: 6
		private AdminCommonJC ac = new AdminCommonJC();
	}
}
