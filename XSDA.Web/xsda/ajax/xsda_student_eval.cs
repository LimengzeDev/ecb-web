using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using Newtonsoft.Json;
using XSDA.BLL;
using XSDA.Model;
using YunEdu.BLL;
using YunEdu.Model;

namespace XSDA.Web.xsda.ajax
{
	// Token: 0x0200000E RID: 14
	public class xsda_student_eval : IHttpHandler
	{
		// Token: 0x06000041 RID: 65 RVA: 0x00006C18 File Offset: 0x00004E18
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			string text = context.Request.QueryString["type"];
			string a;
			if ((a = text) != null)
			{
				if (!(a == "GetEvals"))
				{
					return;
				}
				this.GetEvals(context);
			}
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00006C68 File Offset: 0x00004E68
		private void GetEvals(HttpContext context)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			Guid id;
			Guid termId;
			if (!string.IsNullOrEmpty(context.Request.QueryString["studentId"]) && !string.IsNullOrEmpty(context.Request.QueryString["termId"]) && Guid.TryParse(context.Request.QueryString["studentId"], out id) && Guid.TryParse(context.Request.QueryString["termId"], out termId))
			{
				YunEdu.Model.JC_StudentInfos model = this.bll_student.GetModel(id);
				dictionary.Add("classTeacher", this.GetClassTeacherEvals(model, termId));
				dictionary.Add("teachers", this.GetTeacherEvals(model, termId));
				context.Response.Write(JsonConvert.SerializeObject(dictionary));
			}
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00006D3C File Offset: 0x00004F3C
		private Dictionary<string, string> GetClassTeacherEvals(YunEdu.Model.JC_StudentInfos student, Guid termId)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			DataSet list = this.bll_zd_eval.GetList(0, "SchoolColumnId=" + student.ColumnId.ToString(), "OrderId");
			if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					XSDA.Model.DA_XS_EvalClassTeacher model = this.bll_evalClassTeacher.GetModel(student.ID, termId, new Guid(dataRow["Id"].ToString()));
					if (model != null)
					{
						dictionary.Add(model.ItemName, (model.ItemValue == null) ? "" : model.ItemValue.ToString());
					}
					else
					{
						dictionary.Add(dataRow["Name"].ToString(), "");
					}
				}
			}
			return dictionary;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00006E94 File Offset: 0x00005094
		private List<xsda_student_eval.TeacherEval> GetTeacherEvals(YunEdu.Model.JC_StudentInfos student, Guid termId)
		{
			List<xsda_student_eval.TeacherEval> list = new List<xsda_student_eval.TeacherEval>();
			DataTable dataTable = new DataTable();
			DataSet list2 = this.bll_config_scoreGrade.GetList("SchoolColumnId=" + student.ColumnId.ToString());
			if (list2 != null && list2.Tables.Count > 0)
			{
				dataTable = list2.Tables[0];
			}
			DataSet list3 = this.bll_evalTeacher.GetList(string.Concat(new object[]
			{
				"StudentId='",
				student.ID,
				"' and TermId='",
				termId,
				"'"
			}));
			if (list3 != null && list3.Tables.Count > 0 && list3.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in list3.Tables[0].Rows)
				{
					DataRow row = (DataRow)obj;
					XSDA.Model.DA_XS_EvalTeacher da_XS_EvalTeacher = this.bll_evalTeacher.DataRowToModel(row);
					xsda_student_eval.TeacherEval teacherEval = new xsda_student_eval.TeacherEval();
					teacherEval.SubjectName = da_XS_EvalTeacher.SubjectName;
					if (dataTable != null && dataTable.Rows.Count > 0)
					{
						DataRow[] array = dataTable.Select(string.Concat(new string[]
						{
							"StartScore<=",
							da_XS_EvalTeacher.UsualScore.ToString(),
							" and ",
							da_XS_EvalTeacher.UsualScore.ToString(),
							"<=EndScore"
						}));
						if (array.Length > 0)
						{
							teacherEval.UsualScore = array[0]["DisplayName"].ToString();
						}
						array = dataTable.Select(string.Concat(new string[]
						{
							"StartScore<=",
							da_XS_EvalTeacher.MidtermScore.ToString(),
							" and ",
							da_XS_EvalTeacher.MidtermScore.ToString(),
							"<=EndScore"
						}));
						if (array.Length > 0)
						{
							teacherEval.MidtermScore = array[0]["DisplayName"].ToString();
						}
						array = dataTable.Select(string.Concat(new string[]
						{
							"StartScore<=",
							da_XS_EvalTeacher.FinalScore.ToString(),
							" and ",
							da_XS_EvalTeacher.FinalScore.ToString(),
							"<=EndScore"
						}));
						if (array.Length > 0)
						{
							teacherEval.FinalScore = array[0]["DisplayName"].ToString();
						}
						array = dataTable.Select(string.Concat(new string[]
						{
							"StartScore<=",
							da_XS_EvalTeacher.TotalScore.ToString(),
							" and ",
							da_XS_EvalTeacher.TotalScore.ToString(),
							"<=EndScore"
						}));
						if (array.Length > 0)
						{
							teacherEval.TotalScore = array[0]["DisplayName"].ToString();
						}
					}
					list.Add(teacherEval);
				}
			}
			return list;
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000045 RID: 69 RVA: 0x00007244 File Offset: 0x00005444
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400005C RID: 92
		private XSDA.BLL.DA_XS_Eval bll_xs_eval = new XSDA.BLL.DA_XS_Eval();

		// Token: 0x0400005D RID: 93
		private XSDA.BLL.DA_XS_EvalClassTeacher bll_evalClassTeacher = new XSDA.BLL.DA_XS_EvalClassTeacher();

		// Token: 0x0400005E RID: 94
		private XSDA.BLL.DA_XS_EvalTeacher bll_evalTeacher = new XSDA.BLL.DA_XS_EvalTeacher();

		// Token: 0x0400005F RID: 95
		private XSDA.BLL.DA_ZD_Eval bll_zd_eval = new XSDA.BLL.DA_ZD_Eval();

		// Token: 0x04000060 RID: 96
		private XSDA.BLL.DA_Config_ScoreGrade bll_config_scoreGrade = new XSDA.BLL.DA_Config_ScoreGrade();

		// Token: 0x04000061 RID: 97
		private YunEdu.BLL.JC_StudentInfos bll_student = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x0200000F RID: 15
		private class TeacherEval
		{
			// Token: 0x1700000D RID: 13
			// (get) Token: 0x06000047 RID: 71 RVA: 0x0000729D File Offset: 0x0000549D
			// (set) Token: 0x06000048 RID: 72 RVA: 0x000072A5 File Offset: 0x000054A5
			public string SubjectName { get; set; }

			// Token: 0x1700000E RID: 14
			// (get) Token: 0x06000049 RID: 73 RVA: 0x000072AE File Offset: 0x000054AE
			// (set) Token: 0x0600004A RID: 74 RVA: 0x000072B6 File Offset: 0x000054B6
			public string UsualScore { get; set; }

			// Token: 0x1700000F RID: 15
			// (get) Token: 0x0600004B RID: 75 RVA: 0x000072BF File Offset: 0x000054BF
			// (set) Token: 0x0600004C RID: 76 RVA: 0x000072C7 File Offset: 0x000054C7
			public string MidtermScore { get; set; }

			// Token: 0x17000010 RID: 16
			// (get) Token: 0x0600004D RID: 77 RVA: 0x000072D0 File Offset: 0x000054D0
			// (set) Token: 0x0600004E RID: 78 RVA: 0x000072D8 File Offset: 0x000054D8
			public string FinalScore { get; set; }

			// Token: 0x17000011 RID: 17
			// (get) Token: 0x0600004F RID: 79 RVA: 0x000072E1 File Offset: 0x000054E1
			// (set) Token: 0x06000050 RID: 80 RVA: 0x000072E9 File Offset: 0x000054E9
			public string TotalScore { get; set; }
		}
	}
}
