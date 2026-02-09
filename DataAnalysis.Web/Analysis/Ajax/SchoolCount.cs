using System;
using System.Data;
using System.Text;
using System.Web;
using DataAnalysis.BLL;
using Newtonsoft.Json;
using YunEdu.Authority;

namespace DataAnalysis.Web.Analysis.Ajax
{
	// Token: 0x02000003 RID: 3
	public class SchoolCount : IHttpHandler
	{
		// Token: 0x0600000E RID: 14 RVA: 0x00003F40 File Offset: 0x00002140
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = text;
				switch (text2)
				{
				case "Applications":
					this.Applications(context);
					break;
				case "bindModuleName1":
					this.bindModuleName1(context);
					break;
				case "bindModuleName2":
					this.bindModuleName2(context);
					break;
				case "bindPlatformPie":
					this.bindPlatformPie(context);
					break;
				case "bindSchoolChart":
					this.bindSchoolChart(context);
					break;
				case "bindModuleChart":
					this.bindModuleChart(context);
					break;
				}
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00004048 File Offset: 0x00002248
		private void Applications(HttpContext context)
		{
			string arg = "1";
			string arg2 = "获取数据成功";
			DataSet applications = this.bll_school.getApplications();
			string arg3 = JsonConvert.SerializeObject(applications).ToString();
			string s = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\",\"data\":{2}}}", arg, arg2, arg3);
			context.Response.Write(s);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000040A4 File Offset: 0x000022A4
		private void bindModuleName1(HttpContext context)
		{
			string arg = "1";
			string arg2 = "获取数据成功";
			string g = context.Request.QueryString["AppId"];
			DataSet moduleName = this.bll_school.getModuleName1(new Guid(g));
			string arg3 = JsonConvert.SerializeObject(moduleName).ToString();
			string s = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\",\"data\":{2}}}", arg, arg2, arg3);
			context.Response.Write(s);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00004120 File Offset: 0x00002320
		private void bindModuleName2(HttpContext context)
		{
			string arg = "1";
			string arg2 = "获取数据成功";
			string modulePath = context.Request.QueryString["ModulePath"];
			string g = context.Request.QueryString["AppId"];
			DataSet moduleName = this.bll_school.getModuleName2(new Guid(g), modulePath);
			string arg3 = JsonConvert.SerializeObject(moduleName).ToString();
			string s = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\",\"data\":{2}}}", arg, arg2, arg3);
			context.Response.Write(s);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000041B4 File Offset: 0x000023B4
		public void bindPlatformPie(HttpContext context)
		{
			string arg = "1";
			string arg2 = "获取数据成功";
			string txtBeginTime = context.Request.QueryString["start"];
			string txtEndTime = context.Request.QueryString["end"];
			string columnPath = context.Request.QueryString["columnPath"];
			DataTable dataTable = this.bll_school.getPlatformUseCondition(txtBeginTime, txtEndTime, columnPath).Tables[0];
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[");
			stringBuilder.Append(string.Concat(new object[]
			{
				"{\"name\":\"学校总数：",
				dataTable.Rows[0]["PlatformCount"].ToString(),
				"\",\"y\":",
				20,
				"},"
			}));
			stringBuilder.Append(string.Concat(new object[]
			{
				"{\"name\":\"用户总数：",
				dataTable.Rows[0]["TeacherCount"].ToString(),
				"\",\"y\":",
				20,
				"},"
			}));
			stringBuilder.Append(string.Concat(new object[]
			{
				"{\"name\":\"平台访问总量：",
				dataTable.Rows[0]["P_ModuleCount"].ToString(),
				"\",\"y\":",
				20,
				"},"
			}));
			stringBuilder.Append(string.Concat(new object[]
			{
				"{\"name\":\"日均访问量：",
				dataTable.Rows[0]["P_TotalDaySUM"].ToString(),
				"\",\"y\":",
				20,
				"},"
			}));
			stringBuilder.Append(string.Concat(new object[]
			{
				"{\"name\":\"当前在线人数：",
				dataTable.Rows[0]["P_getPCU"].ToString(),
				"\",\"y\":",
				20,
				"}]"
			}));
			string arg3 = stringBuilder.ToString();
			string s = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\",\"data\":{2}}}", arg, arg2, arg3);
			context.Response.Write(s);
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00004448 File Offset: 0x00002648
		public void bindSchoolChart(HttpContext context)
		{
			string text = "1";
			string text2 = "获取数据成功";
			string text3 = "1";
			string text4 = "1";
			string text5 = "1";
			string text6 = "1";
			string text7 = "1";
			string txtBeginTime = context.Request.QueryString["start"];
			string txtEndTime = context.Request.QueryString["end"];
			string columnPath = context.Request.QueryString["columnPath"];
			string columnPaths = context.Request.QueryString["columnPaths"];
			string s = context.Request.QueryString["top"];
			string text8 = context.Request.QueryString["areaName"];
			string text9 = text8;
			string stageTypeCodes;
			if (text9 != null)
			{
				if (text9 == "幼儿园")
				{
					stageTypeCodes = "1";
					text8 = string.Empty;
					goto IL_151;
				}
				if (text9 == "小学")
				{
					stageTypeCodes = "2";
					text8 = string.Empty;
					goto IL_151;
				}
				if (text9 == "初中")
				{
					stageTypeCodes = "3";
					text8 = string.Empty;
					goto IL_151;
				}
				if (text9 == "高中")
				{
					stageTypeCodes = "4";
					text8 = string.Empty;
					goto IL_151;
				}
			}
			stageTypeCodes = string.Empty;
			IL_151:
			DataTable dataTable = this.bll_school.getSchoolUseCondition(txtBeginTime, txtEndTime, columnPath, columnPaths, 1, int.Parse(s), text8, stageTypeCodes).Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				StringBuilder[] array = new StringBuilder[5];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = new StringBuilder("[");
				}
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					array[0].AppendFormat("\"{0}\",", dataTable.Rows[i]["AreaName"].ToString());
					array[1].AppendFormat("{0},", dataTable.Rows[i]["Teacher"].ToString());
					array[2].AppendFormat("{0},", dataTable.Rows[i]["ModuleCount"].ToString());
					array[3].AppendFormat("{0},", dataTable.Rows[i]["TotalDaySUM"].ToString());
					array[4].AppendFormat("{0},", dataTable.Rows[i]["getPCU"].ToString());
				}
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Remove(array[i].Length - 1, 1);
					array[i].Append("]");
				}
				text3 = array[0].ToString();
				text4 = array[1].ToString();
				text5 = array[2].ToString();
				text6 = array[3].ToString();
				text7 = array[4].ToString();
			}
			string s2 = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\",\"AreaName\":{2},\"Teacher\":{3},\"ModuleCount\":{4},\"TotalDaySUM\":{5},\"getPCU\":{6}}}", new object[]
			{
				text,
				text2,
				text3,
				text4,
				text5,
				text6,
				text7
			});
			context.Response.Write(s2);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000047E8 File Offset: 0x000029E8
		public void bindModuleChart(HttpContext context)
		{
			string text = "1";
			string text2 = "获取数据成功";
			string text3 = "1";
			string text4 = "1";
			string text5 = "1";
			string txtBeginTime = context.Request.QueryString["start"];
			string txtEndTime = context.Request.QueryString["end"];
			string columnPath = context.Request.QueryString["columnPath"];
			string module = context.Request.QueryString["ModuleName"];
			string s = context.Request.QueryString["top"];
			string appId = context.Request.QueryString["AppId"];
			DataTable dataTable = this.bll_school.getModuleUseConditions(txtBeginTime, txtEndTime, module, appId, 1, int.Parse(s), columnPath).Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				StringBuilder[] array = new StringBuilder[3];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = new StringBuilder("[");
				}
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					array[0].AppendFormat("\"{0}\",", dataTable.Rows[i]["ModuleName"].ToString());
					array[1].AppendFormat("{0},", dataTable.Rows[i]["ModuleCount"].ToString());
					array[2].AppendFormat("{0},", dataTable.Rows[i]["TotalDaySUM"].ToString());
				}
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Remove(array[i].Length - 1, 1);
					array[i].Append("]");
				}
				text3 = array[0].ToString();
				text4 = array[1].ToString();
				text5 = array[2].ToString();
			}
			string s2 = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\",\"ModuleName\":{2},\"ModuleCount\":{3},\"TotalDaySUM\":{4}}}", new object[]
			{
				text,
				text2,
				text3,
				text4,
				text5
			});
			context.Response.Write(s2);
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000015 RID: 21 RVA: 0x00004A6C File Offset: 0x00002C6C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000003 RID: 3
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x04000004 RID: 4
		private School bll_school = new School();
	}
}
