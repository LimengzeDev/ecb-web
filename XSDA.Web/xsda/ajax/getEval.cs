using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using XSDA.BLL;
using XSDA.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace XSDA.Web.xsda.ajax
{
	// Token: 0x02000005 RID: 5
	public class getEval : IHttpHandler
	{
		// Token: 0x06000014 RID: 20 RVA: 0x00003880 File Offset: 0x00001A80
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			context.Response.ContentEncoding = Encoding.UTF8;
			string a;
			if ((a = context.Request["type"]) != null)
			{
				if (a == "getEval")
				{
					context.Response.Write(this.GetEvalData(context));
					return;
				}
				if (a == "Save")
				{
					context.Response.Write(this.SaveJsonData(context));
					return;
				}
				if (a == "InitEval")
				{
					context.Response.Write(this.InitEvalData(context));
					return;
				}
				if (!(a == "SaveEval"))
				{
					return;
				}
				context.Response.Write(this.SaveEvalJsonData(context));
			}
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00003944 File Offset: 0x00001B44
		private string GetEvalData(HttpContext context)
		{
			getEval.EvalData evalData = new getEval.EvalData();
			if (string.IsNullOrEmpty(context.Request.QueryString["classid"]))
			{
				evalData.code = "0";
				evalData.html = "<span class=msg >请选择班级</span>";
				return JsonConvert.SerializeObject(evalData);
			}
			this.modelClass = this.bllClass.GetModel(new Guid(context.Request.QueryString["classid"]));
			if (this.modelClass == null)
			{
				evalData.code = "1";
				evalData.html = "班级信息错误!";
				return JsonConvert.SerializeObject(evalData);
			}
			DataTable dataTable = new YunEdu.BLL.JC_TermInfos().GetCurrentTerm(this.modelClass.SchoolId).Tables[0];
			DataTable dataTable2 = this.bllEval.GetList(string.Format("TermId='{0}' and ClassId='{1}'", dataTable.Rows[0]["ID"].ToString(), this.modelClass.ID)).Tables[0];
			if (dataTable2.Rows.Count == 0)
			{
				if (this.modelClass.TeacherNo == this.ac.UserName)
				{
					evalData.code = "3";
					evalData.html = "请添加综合素质评价!";
				}
				else
				{
					evalData.code = "2";
					evalData.html = "该学期没有添加综合评价!";
				}
				return JsonConvert.SerializeObject(evalData);
			}
			DataTable dataTable3 = GetRecordByPageOrder.GetModel("JC_Subjects a left join Site_Dictionary b on b.DictTypeId=28 and a.SubjectCode=b.DictValue ", "a.SubjectCode,a.TeacherNo,b.DictText SubjectName", string.Format("a.ClassID='{0}' and a.StatusCode=1", this.modelClass.ID), null).Tables[0];
			DataTable dataTable4 = this.bllStudent.GetList(string.Format("ClassID='{0}' and SchoolYear='{1}'", this.modelClass.ID, this.modelClass.SchoolYear)).Tables[0];
			StringBuilder stringBuilder = new StringBuilder();
			if (this.modelClass.TeacherNo == this.ac.UserName)
			{
				stringBuilder.Append("<table>");
				stringBuilder.Append("<tr><th>学生名</th>");
				foreach (object obj in dataTable3.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append("<th>");
					stringBuilder.Append((dataRow["SubjectName"].ToString() == "") ? "未知" : dataRow["SubjectName"].ToString());
					stringBuilder.Append("</th>");
				}
				stringBuilder.Append("<th>品德行为</th>");
				stringBuilder.Append("</tr>");
				DataTable dataTable5 = this.bllEvalTeacher.GetList(string.Format("TermId='{0}'", dataTable.Rows[0]["ID"].ToString())).Tables[0];
				foreach (object obj2 in dataTable4.Rows)
				{
					DataRow dataRow2 = (DataRow)obj2;
					stringBuilder.Append("<tr>");
					stringBuilder.Append("<td>");
					stringBuilder.Append(dataRow2["StudentName"].ToString());
					stringBuilder.Append("</td>");
					foreach (object obj3 in dataTable3.Rows)
					{
						DataRow dataRow3 = (DataRow)obj3;
						string text = "";
						DataRow[] array = dataTable5.Select(string.Format("StudentId='{0}'  and SubjectCode='{1}'", dataRow2["ID"], dataRow3["SubjectCode"].ToString()));
						if (array.Length > 0)
						{
							text = array[0]["UsualScore"].ToString();
						}
						stringBuilder.Append("<td>");
						if (dataRow3["TeacherNo"].ToString() == this.ac.UserName)
						{
							stringBuilder.Append(string.Format("<input stuId='{0}' subCode='{1}' type='text' value='{2}' class='edit' maxlength='5' />", dataRow2["ID"], dataRow3["SubjectCode"], text));
						}
						else
						{
							stringBuilder.Append("<span>" + text + "</span>");
						}
						stringBuilder.Append("</td>");
					}
					DataTable dataTable6 = this.bllEvalClass.GetList(string.Format("TermId='{0}' and StudentId='{1}' and EvalId='{2}'", dataTable.Rows[0]["ID"].ToString(), dataRow2["ID"], dataTable2.Rows[0]["Id"])).Tables[0];
					if (dataTable6.Rows.Count > 0)
					{
						stringBuilder.Append("<td><input type='button' value='已评' class='btnGray' onclick='Score(\"" + dataRow2["ID"] + "\");'/></td>");
					}
					else
					{
						stringBuilder.Append("<td><input type='button' value='评分' class='btnGreen' onclick='Score(\"" + dataRow2["ID"] + "\");'/></td>");
					}
					stringBuilder.Append("</tr>");
				}
				stringBuilder.Append("</table>");
				evalData.code = "0";
				evalData.html = stringBuilder.ToString();
				return JsonConvert.SerializeObject(evalData);
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (object obj4 in dataTable3.Rows)
			{
				DataRow dataRow4 = (DataRow)obj4;
				if (dataRow4["TeacherNo"].ToString() == this.ac.UserName && !dictionary.ContainsKey(dataRow4["SubjectCode"].ToString()))
				{
					dictionary.Add(dataRow4["SubjectCode"].ToString(), dataRow4["SubjectName"].ToString());
				}
			}
			if (dictionary.Count == 0)
			{
				evalData.code = "0";
				evalData.html = "<span class=msg >您没有该班任课信息!</span>";
				return JsonConvert.SerializeObject(evalData);
			}
			int num = 0;
			int num2 = 10;
			foreach (object obj5 in dataTable4.Rows)
			{
				DataRow dataRow5 = (DataRow)obj5;
				if (num % num2 == 0)
				{
					if (num != 0)
					{
						stringBuilder.Append("</table>");
					}
					stringBuilder.Append("<table class='classTeacher'>");
					stringBuilder.Append("<tr><th>学生名</th>");
					foreach (KeyValuePair<string, string> keyValuePair in dictionary)
					{
						stringBuilder.Append("<th>");
						stringBuilder.Append(keyValuePair.Value);
						stringBuilder.Append("</th>");
					}
					stringBuilder.Append("</tr>");
				}
				num++;
				stringBuilder.Append("<tr>");
				stringBuilder.Append("<td>");
				stringBuilder.Append(dataRow5["StudentName"].ToString());
				stringBuilder.Append("</td>");
				foreach (string text2 in dictionary.Keys)
				{
					string arg = "";
					DataTable dataTable7 = this.bllEvalTeacher.GetList(string.Format("StudentId='{0}' and TermId='{1}' and SubjectCode='{2}'", dataRow5["ID"], dataTable.Rows[0]["ID"].ToString(), text2)).Tables[0];
					if (dataTable7.Rows.Count > 0)
					{
						arg = dataTable7.Rows[0]["UsualScore"].ToString();
					}
					stringBuilder.Append("<td>");
					stringBuilder.Append(string.Format("<input stuId='{0}' subCode='{1}' type='text' value='{2}' class='edit' maxlength='5' />", dataRow5["ID"], text2, arg));
					stringBuilder.Append("</td>");
				}
				stringBuilder.Append("</tr>");
			}
			evalData.code = "0";
			evalData.html = stringBuilder.ToString();
			return JsonConvert.SerializeObject(evalData);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000042A0 File Offset: 0x000024A0
		private string SaveJsonData(HttpContext context)
		{
			string text = context.Request.QueryString["classid"];
			if (string.IsNullOrEmpty(text))
			{
				return "{\"msg\":\"没有班级信息!\"}";
			}
			List<getEval.SaveUsualData> list = new List<getEval.SaveUsualData>();
			list = JsonConvert.DeserializeObject<List<getEval.SaveUsualData>>(context.Request.QueryString["objString"]);
			YunEdu.Model.JC_TermInfos jc_TermInfos = this.ac.ModelTermInfos(this.ac.modelAreaUser.ColumnID.ToString());
			if (jc_TermInfos == null)
			{
				return "{\"msg\":\"没有当前学年!\"}";
			}
			DataTable dtSubject = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId=28").Tables[0];
			string testId = "";
			DataTable dataTable = new YunEdu.BLL.JC_Tests().GetList(string.Format("ClassID='{0}' and TermID='{1}' and TypeCode=3 ", text, jc_TermInfos.ID)).Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				testId = dataTable.Rows[0]["ID"].ToString();
			}
			string testId2 = "";
			DataTable dataTable2 = new YunEdu.BLL.JC_Tests().GetList(string.Format("ClassID='{0}' and TermID='{1}' and TypeCode=2 ", text, jc_TermInfos.ID)).Tables[0];
			if (dataTable2.Rows.Count > 0)
			{
				testId2 = dataTable2.Rows[0]["ID"].ToString();
			}
			DataTable dataTable3 = this.bllEval.GetList(string.Format("TermId='{0}' and ClassId='{1}'", jc_TermInfos.ID, text)).Tables[0];
			if (dataTable3.Rows.Count == 0)
			{
				return "{\"msg\":\"当前学期没有添加综合评价!\"}";
			}
			int num = 0;
			foreach (getEval.SaveUsualData saveUsualData in list)
			{
				DataTable dataTable4 = this.bllEvalTeacher.GetList(string.Format("StudentId='{0}' and SubjectCode='{1}' and TermId='{2}'", saveUsualData.StudentId, saveUsualData.SubjectCode, jc_TermInfos.ID)).Tables[0];
				if (dataTable4.Rows.Count > 0)
				{
					this.modelEvalTeacher = this.bllEvalTeacher.GetModel(new Guid(dataTable4.Rows[0]["ID"].ToString()));
					this.modelEvalTeacher.EvalId = new Guid(dataTable3.Rows[0]["ID"].ToString());
					this.modelEvalTeacher.CreatorUserId = new Guid(this.ac.UserId);
					this.modelEvalTeacher.SubjectName = this.GetSubjectName(saveUsualData.SubjectCode, dtSubject);
					this.modelEvalTeacher.UsualScore = new decimal?(saveUsualData.Score);
					this.modelEvalTeacher.MidtermScore = new decimal?(this.GetScore(saveUsualData.StudentId, testId, saveUsualData.SubjectCode));
					this.modelEvalTeacher.FinalScore = new decimal?(this.GetScore(saveUsualData.StudentId, testId2, saveUsualData.SubjectCode));
					this.modelEvalTeacher.TotalScore = new decimal?(this.GetTotalScore(this.modelEvalTeacher.SchoolColumnId.ToString(), this.modelEvalTeacher.UsualScore.Value, this.modelEvalTeacher.MidtermScore.Value, this.modelEvalTeacher.FinalScore.Value));
					if (this.bllEvalTeacher.Update(this.modelEvalTeacher))
					{
						num++;
					}
				}
				else
				{
					this.modelEvalTeacher.ID = Guid.NewGuid();
					this.modelEvalTeacher.SchoolColumnId = new int?(this.ac.modelAreaUser.ColumnID);
					this.modelEvalTeacher.SchoolColumnPath = this.ac.modelAreaUser.ColumnPath;
					this.modelEvalTeacher.SchoolYear = jc_TermInfos.SchoolYear;
					this.modelEvalTeacher.TermId = jc_TermInfos.ID;
					this.modelEvalTeacher.EvalId = new Guid(dataTable3.Rows[0]["ID"].ToString());
					this.modelEvalTeacher.CreatorUserId = new Guid(this.ac.UserId);
					this.modelEvalTeacher.StudentId = new Guid(saveUsualData.StudentId);
					this.modelEvalTeacher.CreateTime = new DateTime?(DateTime.Now);
					this.modelEvalTeacher.SubjectCode = saveUsualData.SubjectCode;
					this.modelEvalTeacher.SubjectName = this.GetSubjectName(saveUsualData.SubjectCode, dtSubject);
					this.modelEvalTeacher.EvalId = new Guid(dataTable3.Rows[0]["ID"].ToString());
					this.modelEvalTeacher.UsualScore = new decimal?(saveUsualData.Score);
					this.modelEvalTeacher.MidtermScore = new decimal?(this.GetScore(saveUsualData.StudentId, testId, saveUsualData.SubjectCode));
					this.modelEvalTeacher.FinalScore = new decimal?(this.GetScore(saveUsualData.StudentId, testId2, saveUsualData.SubjectCode));
					this.modelEvalTeacher.TotalScore = new decimal?(this.GetTotalScore(this.modelEvalTeacher.SchoolColumnId.ToString(), this.modelEvalTeacher.UsualScore.Value, this.modelEvalTeacher.MidtermScore.Value, this.modelEvalTeacher.FinalScore.Value));
					if (this.bllEvalTeacher.Add(this.modelEvalTeacher))
					{
						num++;
					}
				}
			}
			if (num > 0)
			{
				return "{\"msg\":\"保存成功!\"}";
			}
			return "{\"msg\":\"保存失败!\"}";
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00004890 File Offset: 0x00002A90
		private string InitEvalData(HttpContext context)
		{
			if (!string.IsNullOrEmpty(context.Request.QueryString["stuId"]))
			{
				YunEdu.Model.JC_TermInfos jc_TermInfos = this.ac.ModelTermInfos(this.ac.modelAreaUser.ColumnID.ToString());
				if (jc_TermInfos == null)
				{
					return "{\"msg\":\"没有当前学年!\"}";
				}
				this.modelStudent = this.bllStudent.GetModel(new Guid(context.Request.QueryString["stuId"]));
				if (this.modelStudent != null)
				{
					DataTable dataTable = this.bllEval.GetList(string.Format("TermId='{0}' and ClassId='{1}'", jc_TermInfos.ID, this.modelStudent.ClassID)).Tables[0];
					if (dataTable.Rows.Count == 0)
					{
						return "{\"msg\":\"当前学期没有添加综合评价!\"}";
					}
					DataTable dataTable2 = this.bllEvalClass.GetList(string.Format("StudentId='{0}' and TermId='{1}' and EvalId='{2}'", this.modelStudent.ID, jc_TermInfos.ID, dataTable.Rows[0]["ID"])).Tables[0];
					DataTable dataTable3 = this.bllZD_Eval.GetList(0, "SchoolColumnId=" + this.modelStudent.ColumnId.Value, "OrderId").Tables[0];
					if (dataTable3.Rows.Count > 0)
					{
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.Append("[");
						foreach (object obj in dataTable3.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							decimal num = 0m;
							DataRow[] array = dataTable2.Select(string.Format("ItemCode='{0}'", dataRow["ID"]));
							if (array.Length > 0)
							{
								num = (decimal)array[0]["ItemValue"];
							}
							stringBuilder.Append("{\"ID\":\"" + dataRow["ID"] + "\",");
							stringBuilder.Append("\"Name\":\"" + dataRow["Name"] + "\",");
							stringBuilder.Append("\"Score\":\"" + num + "\"},");
						}
						if (stringBuilder.Length > 1)
						{
							stringBuilder.Remove(stringBuilder.Length - 1, 1);
						}
						stringBuilder.Append("]");
						return stringBuilder.ToString();
					}
					return "{\"msg\":\"该学校没有配置综合评价字典!\"}";
				}
			}
			return "{\"msg\":\"学生信息错误!\"}";
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00004B5C File Offset: 0x00002D5C
		private string SaveEvalJsonData(HttpContext context)
		{
			List<getEval.SvaeEvalData> list = JsonConvert.DeserializeObject<List<getEval.SvaeEvalData>>(context.Request.QueryString["json"]);
			YunEdu.Model.JC_TermInfos jc_TermInfos = this.ac.ModelTermInfos(this.ac.modelAreaUser.ColumnID.ToString());
			if (jc_TermInfos == null)
			{
				return "{\"msg\":\"没有当前学年!\"}";
			}
			Guid id;
			if (Guid.TryParse(context.Request.QueryString["StuId"], out id))
			{
				this.modelStudent = this.bllStudent.GetModel(id);
				if (this.modelStudent != null)
				{
					DataTable dataTable = this.bllEval.GetList(string.Format("TermId='{0}' and ClassId='{1}'", jc_TermInfos.ID, this.modelStudent.ClassID)).Tables[0];
					if (dataTable.Rows.Count == 0)
					{
						return "{\"msg\":\"当前学期没有添加综合评价!\"}";
					}
					int num = 0;
					foreach (getEval.SvaeEvalData svaeEvalData in list)
					{
						string name = this.bllZD_Eval.GetModel(svaeEvalData.ItemCode).Name;
						DataTable dataTable2 = this.bllEvalClass.GetList(string.Format("TermId='{0}' and StudentId='{1}' and EvalId='{2}' and ItemCode='{3}'", new object[]
						{
							jc_TermInfos.ID,
							this.modelStudent.ID,
							dataTable.Rows[0]["ID"],
							svaeEvalData.ItemCode
						})).Tables[0];
						if (dataTable2.Rows.Count > 0)
						{
							this.modelEvalClass = this.bllEvalClass.GetModel(new Guid(dataTable2.Rows[0]["ID"].ToString()));
							this.modelEvalClass.CreatorUserId = new Guid(this.ac.UserId);
							this.modelEvalClass.SchoolYear = jc_TermInfos.SchoolYear;
							this.modelEvalClass.CreateTime = new DateTime?(DateTime.Now);
							this.modelEvalClass.ItemName = name;
							this.modelEvalClass.ItemValue = new decimal?(svaeEvalData.ItemValue);
							if (this.bllEvalClass.Update(this.modelEvalClass))
							{
								num++;
							}
						}
						else
						{
							this.modelEvalClass.ID = Guid.NewGuid();
							this.modelEvalClass.SchoolColumnId = this.modelStudent.ColumnId;
							this.modelEvalClass.SchoolColumnPath = this.modelStudent.ColumnPath;
							this.modelEvalClass.SchoolYear = jc_TermInfos.SchoolYear;
							this.modelEvalClass.TermId = jc_TermInfos.ID;
							this.modelEvalClass.EvalId = new Guid(dataTable.Rows[0]["ID"].ToString());
							this.modelEvalClass.CreatorUserId = new Guid(this.ac.UserId);
							this.modelEvalClass.StudentId = this.modelStudent.ID;
							this.modelEvalClass.CreateTime = new DateTime?(DateTime.Now);
							this.modelEvalClass.ItemCode = svaeEvalData.ItemCode;
							this.modelEvalClass.ItemName = name;
							this.modelEvalClass.ItemValue = new decimal?(svaeEvalData.ItemValue);
							if (this.bllEvalClass.Add(this.modelEvalClass))
							{
								num++;
							}
						}
					}
					if (num > 0)
					{
						return "{\"msg\":\"保存成功!\"}";
					}
					return "{\"msg\":\"保存失败!\"}";
				}
			}
			return "{\"msg\":\"学生信息错误!\"}";
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00004F20 File Offset: 0x00003120
		private string GetSubjectName(string Code, DataTable dtSubject)
		{
			DataRow[] array = dtSubject.Select(string.Format("DictValue='{0}'", Code));
			if (array.Length > 0)
			{
				return array[0]["DictText"].ToString();
			}
			return "未知科目";
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00004F60 File Offset: 0x00003160
		private decimal GetScore(string StduentId, string TestId, string SubjectCode)
		{
			decimal result = 0m;
			if (string.IsNullOrEmpty(TestId) || string.IsNullOrEmpty(StduentId) || string.IsNullOrEmpty(SubjectCode))
			{
				return result;
			}
			DataTable dataTable = new YunEdu.BLL.JC_TestScores().GetList(string.Format("UserID='{0}' and SubjectCode='{1}' and TestID='{2}'", StduentId, SubjectCode, TestId)).Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				decimal.TryParse(dataTable.Rows[0]["ScoreTotal"].ToString(), out result);
			}
			return result;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00004FE4 File Offset: 0x000031E4
		private decimal GetTotalScore(string schoolId, decimal Usual, decimal Mid, decimal Final)
		{
			DataTable dataTable = new XSDA.BLL.DA_Config_Score().GetList(string.Format("SchoolColumnId={0}", schoolId)).Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				int value = 0;
				int num = 0;
				int value2 = 0;
				int.TryParse(dataTable.Rows[0]["UsualScorePercent"].ToString(), out value);
				int.TryParse(dataTable.Rows[0]["MidtermScorePercent"].ToString(), out num);
				int.TryParse(dataTable.Rows[0]["FinalScorePercent"].ToString(), out value2);
				return (Usual * value + num * num + Final * value2) / 100m;
			}
			return 0m;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600001C RID: 28 RVA: 0x000050D0 File Offset: 0x000032D0
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000031 RID: 49
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x04000032 RID: 50
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04000033 RID: 51
		private YunEdu.Model.JC_ClassInfos modelClass = new YunEdu.Model.JC_ClassInfos();

		// Token: 0x04000034 RID: 52
		private YunEdu.BLL.JC_Subjects bllSubject = new YunEdu.BLL.JC_Subjects();

		// Token: 0x04000035 RID: 53
		private XSDA.BLL.DA_XS_Eval bllEval = new XSDA.BLL.DA_XS_Eval();

		// Token: 0x04000036 RID: 54
		private XSDA.BLL.DA_XS_EvalTeacher bllEvalTeacher = new XSDA.BLL.DA_XS_EvalTeacher();

		// Token: 0x04000037 RID: 55
		private XSDA.Model.DA_XS_EvalTeacher modelEvalTeacher = new XSDA.Model.DA_XS_EvalTeacher();

		// Token: 0x04000038 RID: 56
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000039 RID: 57
		private YunEdu.Model.JC_StudentInfos modelStudent = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x0400003A RID: 58
		private XSDA.BLL.DA_ZD_Eval bllZD_Eval = new XSDA.BLL.DA_ZD_Eval();

		// Token: 0x0400003B RID: 59
		private XSDA.BLL.DA_XS_EvalClassTeacher bllEvalClass = new XSDA.BLL.DA_XS_EvalClassTeacher();

		// Token: 0x0400003C RID: 60
		private XSDA.Model.DA_XS_EvalClassTeacher modelEvalClass = new XSDA.Model.DA_XS_EvalClassTeacher();

		// Token: 0x02000006 RID: 6
		private class SaveUsualData
		{
			// Token: 0x0400003D RID: 61
			public string StudentId;

			// Token: 0x0400003E RID: 62
			public string SubjectCode;

			// Token: 0x0400003F RID: 63
			public decimal Score;
		}

		// Token: 0x02000007 RID: 7
		private class EvalData
		{
			// Token: 0x04000040 RID: 64
			public string code;

			// Token: 0x04000041 RID: 65
			public string html;
		}

		// Token: 0x02000008 RID: 8
		private class SvaeEvalData
		{
			// Token: 0x04000042 RID: 66
			public Guid ItemCode;

			// Token: 0x04000043 RID: 67
			public decimal ItemValue;
		}
	}
}
