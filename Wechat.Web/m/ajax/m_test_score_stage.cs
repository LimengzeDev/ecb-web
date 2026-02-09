using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using Newtonsoft.Json;
using YunEdu.BLL;
using YunEdu.Model;

namespace Wechat.Web.m.ajax
{
	// Token: 0x02000040 RID: 64
	public class m_test_score_stage : IHttpHandler
	{
		// Token: 0x06000188 RID: 392 RVA: 0x0001F964 File Offset: 0x0001DB64
		public void ProcessRequest(HttpContext context)
		{
			if (!string.IsNullOrEmpty(context.Request.QueryString["action"]))
			{
				string text = context.Request.QueryString["action"];
				if (text != null)
				{
					if (text == "GetStageStat")
					{
						this.GetStageStat(context);
					}
				}
			}
		}

		// Token: 0x06000189 RID: 393 RVA: 0x0001F9C8 File Offset: 0x0001DBC8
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

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600018A RID: 394 RVA: 0x0001FBB8 File Offset: 0x0001DDB8
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
