using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using Newtonsoft.Json;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web.m.ajax
{
	// Token: 0x02000215 RID: 533
	public class m_test_score_stage : IHttpHandler
	{
		// Token: 0x06000F94 RID: 3988 RVA: 0x00145540 File Offset: 0x00143740
		public void ProcessRequest(HttpContext context)
		{
			string a;
			if (!string.IsNullOrEmpty(context.Request.QueryString["action"]) && (a = context.Request.QueryString["action"]) != null)
			{
				if (!(a == "GetStageStat"))
				{
					return;
				}
				this.GetStageStat(context);
			}
		}

		// Token: 0x06000F95 RID: 3989 RVA: 0x00145598 File Offset: 0x00143798
		public void GetStageStat(HttpContext context)
		{
			Guid guid;
			Guid guid2;
			int startScore;
			int endScore;
			int stage;
			if (Guid.TryParse(context.Request.QueryString["testId"], out guid) && Guid.TryParse(context.Request.QueryString["classId"], out guid2) && int.TryParse(context.Request.QueryString["startScore"], out startScore) && int.TryParse(context.Request.QueryString["endScore"], out endScore) && int.TryParse(context.Request.QueryString["stageScore"], out stage))
			{
				YunEdu.BLL.JC_Tests jc_Tests = new YunEdu.BLL.JC_Tests();
				YunEdu.BLL.JC_TestScores jc_TestScores = new YunEdu.BLL.JC_TestScores();
				YunEdu.Model.JC_Tests model = jc_Tests.GetModel(guid);
				if (model != null)
				{
					DataSet stageStat = jc_TestScores.GetStageStat(guid, guid2.ToString(), startScore, endScore, stage);
					if (stageStat != null && stageStat.Tables.Count > 0 && stageStat.Tables[0].Rows.Count > 0)
					{
						Dictionary<string, object> dictionary = new Dictionary<string, object>();
						dictionary.Add("TestName", model.TestName);
						dictionary.Add("ClassName", stageStat.Tables[0].Rows[0]["ClassName"].ToString());
						stageStat.Tables[0].Columns.Remove("ClassID");
						stageStat.Tables[0].Columns.Remove("ClassName");
						dictionary.Add("dt", stageStat.Tables[0]);
						string s = JsonConvert.SerializeObject(dictionary);
						context.Response.Write(s);
					}
				}
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000F96 RID: 3990 RVA: 0x0014576E File Offset: 0x0014396E
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
