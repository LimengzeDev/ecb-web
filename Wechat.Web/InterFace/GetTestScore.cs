using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace Wechat.Web.InterFace
{
	// Token: 0x02000034 RID: 52
	public class GetTestScore : IHttpHandler
	{
		// Token: 0x06000119 RID: 281 RVA: 0x00018990 File Offset: 0x00016B90
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (!string.IsNullOrEmpty(context.Request["type"]))
			{
				string text = context.Request["type"];
				switch (text)
				{
				case "GetList":
					context.Response.Write(this.GetTestList(context));
					break;
				case "GetTestScoreRanklist":
					context.Response.Write(this.GetTestScoreRanklist(context));
					break;
				case "GetMyScores":
					context.Response.Write(this.GetMyScores(context));
					break;
				case "GetTeacherClass":
					context.Response.Write(this.GetTeacherClass());
					break;
				case "getTest":
					context.Response.Write(this.GetTest(context));
					break;
				case "getTestScore":
					context.Response.Write(this.GetTestScoreClass(context));
					break;
				case "getTestYxl":
					context.Response.Write(this.getTestYxl(context));
					break;
				case "getPropertyCode":
					context.Response.Write(this.getPropertyCode());
					break;
				case "IsGradePropertyCode":
					context.Response.Write(this.IsGradePropertyCode(context.Request.Form["gradeId"]));
					break;
				case "GetClassPropertyCode":
					context.Response.Write(this.GetClassPropertyCode(context.Request.Form["classId"]));
					break;
				}
			}
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00018BC8 File Offset: 0x00016DC8
		private string GetClassPropertyCode(string classId)
		{
			string result = "";
			YunEdu.Model.JC_ClassInfos model = new YunEdu.BLL.JC_ClassInfos().GetModel(new Guid(classId));
			if (model != null)
			{
				result = model.ClassPropertyCode;
			}
			return result;
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00018C04 File Offset: 0x00016E04
		public string IsGradePropertyCode(string gradeId)
		{
			YunEdu.Model.JC_GradeInfos model = new YunEdu.BLL.JC_GradeInfos().GetModel(new Guid(gradeId));
			string result;
			if (model != null && (model.GradeCode == "32" || model.GradeCode == "33"))
			{
				if (new YunEdu.BLL.JC_ClassInfos().GetRecordCount("GradeId='" + gradeId + "'AND ClassPropertyCode='2'") > 0)
				{
					result = "2";
				}
				else if (new YunEdu.BLL.JC_ClassInfos().GetRecordCount("GradeId='" + gradeId + "'AND ClassPropertyCode='1'") > 0)
				{
					result = "1";
				}
				else
				{
					result = "3";
				}
			}
			else
			{
				result = "3";
			}
			return result;
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00018CD0 File Offset: 0x00016ED0
		public string getPropertyCode()
		{
			string text = "";
			DataTable dataTable = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId='48'order by DictValue desc").Tables[0];
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				object obj2 = text;
				text = string.Concat(new object[]
				{
					obj2,
					"{\"name\":\"",
					dataRow["DictText"],
					"\",\"value\":\"",
					dataRow["DictValue"],
					"\"},"
				});
			}
			if (text != "")
			{
				text = text.Remove(text.Length - 1, 1);
			}
			return "[" + text + "]";
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00018DE8 File Offset: 0x00016FE8
		public string getTestYxl(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			Guid empty = Guid.Empty;
			Guid empty2 = Guid.Empty;
			Guid.TryParse(context.Request.Form["testid"], out empty);
			Guid.TryParse(context.Request.Form["classid"], out empty2);
			int recordCount = new YunEdu.BLL.JC_StudentInfos().GetRecordCount("ClassID='" + empty2 + "'");
			stringBuilder.AppendLine("<tr><th colspan=\"2\">人数</th><th style=\"text-align:center;\">" + recordCount + "</th></tr>");
			if (new YunEdu.BLL.JC_Subjects().GetRecordCount(string.Concat(new object[]
			{
				"ClassID='",
				empty2,
				"'AND TeacherNo='",
				this.aj.UserName,
				"'AND StatusCode='1'"
			})) > 0 && new YunEdu.BLL.JC_ClassInfos().GetRecordCount(string.Concat(new object[]
			{
				"ID='",
				empty2,
				"'AND TeacherNo='",
				this.aj.UserName,
				"'"
			})) == 0)
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.AppendLine("SELECT DictText,ROUND(AVG(ScoreTotal),1)平均分,");
				stringBuilder2.AppendLine("CAST(CAST(SUM(CASE WHEN ScoreTotal>=MaxScore*(ExcellentRate*0.01)THEN 1 ELSE 0 END)AS DECIMAL)/" + recordCount + "*100 AS DECIMAL(12,1))优秀率,");
				stringBuilder2.AppendLine("CAST(CAST(SUM(CASE WHEN ScoreTotal>=MaxScore*(QualifiedRate*0.01)THEN 1 ELSE 0 END)AS DECIMAL)/" + recordCount + "*100 AS DECIMAL(12,1))及格率 ");
				stringBuilder2.AppendLine("FROM JC_TestScores ");
				stringBuilder2.AppendLine("INNER JOIN Site_Dictionary ON DictTypeId=28 AND DictValue=JC_TestScores.SubjectCode ");
				stringBuilder2.AppendLine("INNER JOIN JC_TestSubject ON JC_TestScores.TestID=JC_TestSubject.TestID ");
				stringBuilder2.AppendLine("AND JC_TestScores.ClassID=JC_TestSubject.ClassID ");
				stringBuilder2.AppendLine("AND JC_TestScores.SubjectCode=JC_TestSubject.SubjectCode ");
				stringBuilder2.AppendLine("INNER JOIN JC_Tests ON JC_TestScores.TestID=JC_Tests.ID AND JC_TestScores.ClassID=JC_Tests.ClassID ");
				stringBuilder2.AppendLine("INNER JOIN JC_Subjects ON JC_Subjects.ClassID=JC_TestScores.ClassID AND JC_TestScores.SubjectCode=JC_Subjects.SubjectCode AND JC_Tests.TermID=JC_Subjects.TermID AND StatusCode=1");
				stringBuilder2.AppendLine(string.Concat(new object[]
				{
					"WHERE JC_TestScores.TestID='",
					empty,
					"'AND JC_TestScores.ClassID='",
					empty2,
					"'AND TeacherNo='",
					this.aj.UserName,
					"'AND JC_Subjects.SubjectCode=JC_TestScores.SubjectCode"
				}));
				stringBuilder2.AppendLine("GROUP BY JC_TestScores.SubjectCode,DictText ");
				stringBuilder2.AppendLine("ORDER BY JC_TestScores.SubjectCode");
				DataTable dataTable = DbHelperSQL.Query(stringBuilder2.ToString(), null).Tables[0];
				StringBuilder stringBuilder3 = new StringBuilder();
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.AppendLine(string.Concat(new object[]
					{
						"<tr><th rowspan=\"3\" style=\"vertical-align:middle;\">",
						dataRow["DictText"],
						"</th><th style=\"text-align:center;\">平均分</th><th style=\"text-align:center;\">",
						dataRow["平均分"],
						"</th></tr>"
					}));
					stringBuilder.AppendLine("<tr><th style=\"text-align:center;\">优秀率</th><th style=\"text-align:center;\">" + dataRow["优秀率"] + "%</th></tr>");
					stringBuilder.AppendLine("<tr><th style=\"text-align:center;\">及格率</th><th style=\"text-align:center;\">" + dataRow["及格率"] + "%</th></tr>");
				}
			}
			else
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.AppendLine("SELECT TName,DictText,ROUND(AVG(ScoreTotal),1)平均分,");
				stringBuilder2.AppendLine("CAST(CAST(SUM(CASE WHEN ScoreTotal>=MaxScore*(ExcellentRate*0.01)THEN 1 ELSE 0 END)AS DECIMAL)/" + recordCount + "*100 AS DECIMAL(12,1))优秀率,");
				stringBuilder2.AppendLine("CAST(CAST(SUM(CASE WHEN ScoreTotal>=MaxScore*(QualifiedRate*0.01)THEN 1 ELSE 0 END)AS DECIMAL)/" + recordCount + "*100 AS DECIMAL(12,1))及格率 ");
				stringBuilder2.AppendLine("FROM JC_TestScores ");
				stringBuilder2.AppendLine("INNER JOIN Site_Dictionary ON DictTypeId=28 AND DictValue=JC_TestScores.SubjectCode ");
				stringBuilder2.AppendLine("INNER JOIN JC_TestSubject ON JC_TestScores.TestID=JC_TestSubject.TestID AND JC_TestScores.ClassID=JC_TestSubject.ClassID ");
				stringBuilder2.AppendLine("AND JC_TestScores.SubjectCode=JC_TestSubject.SubjectCode ");
				stringBuilder2.AppendLine("INNER JOIN JC_Tests ON JC_TestScores.TestID=JC_Tests.ID AND JC_TestScores.ClassID=JC_Tests.ClassID ");
				stringBuilder2.AppendLine("LEFT JOIN JC_Subjects ON JC_Subjects.ClassID=JC_TestScores.ClassID AND JC_TestScores.SubjectCode=JC_Subjects.SubjectCode AND JC_Tests.TermID=JC_Subjects.TermID AND StatusCode=1");
				stringBuilder2.AppendLine(string.Concat(new object[]
				{
					"WHERE JC_TestScores.TestID='",
					empty,
					"'AND JC_TestScores.ClassID='",
					empty2,
					"'"
				}));
				stringBuilder2.AppendLine("GROUP BY JC_TestScores.SubjectCode,DictText,TName ");
				stringBuilder2.AppendLine("ORDER BY JC_TestScores.SubjectCode");
				DataTable dataTable = DbHelperSQL.Query(stringBuilder2.ToString(), null).Tables[0];
				decimal num = 0m;
				StringBuilder stringBuilder3 = new StringBuilder();
				foreach (object obj2 in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj2;
					stringBuilder3.AppendLine(string.Concat(new object[]
					{
						"<tr><th rowspan=\"4\" style=\"vertical-align:middle;\">",
						dataRow["DictText"],
						"</th><th>平均分</th><th style=\"text-align:center;\">",
						dataRow["平均分"],
						"</th></tr>"
					}));
					stringBuilder3.AppendLine("<tr><th>优秀率</th><th style=\"text-align:center;\">" + dataRow["优秀率"] + "%</th></tr>");
					stringBuilder3.AppendLine("<tr><th>及格率</th><th style=\"text-align:center;\">" + dataRow["及格率"] + "%</th></tr>");
					stringBuilder3.AppendLine("<tr><th>任课教师</th><th style=\"text-align:center;\">" + dataRow["TName"] + "</th></tr>");
					num += decimal.Parse(dataRow["平均分"].ToString());
				}
				stringBuilder.AppendLine("<tr><th colspan=\"2\">总平均分</th><th style=\"text-align:center;\">" + num + "</th></tr>");
				stringBuilder.AppendLine(stringBuilder3.ToString());
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00019420 File Offset: 0x00017620
		public string GetTest(HttpContext context)
		{
			Guid empty = Guid.Empty;
			Guid empty2 = Guid.Empty;
			Guid.TryParse(context.Request.Form["testid"], out empty);
			Guid.TryParse(context.Request.Form["classid"], out empty2);
			this.modelTests = this.bllTests.GetModel(empty);
			string result;
			if (this.modelTests != null)
			{
				DataTable value = GetRecordByPageOrder.GetModel("JC_ClassInfos", "ClassName name,ID id", string.Concat(new object[]
				{
					"ID IN(SELECT ClassID FROM JC_Tests WHERE ID='",
					empty,
					"'",
					(empty2 != Guid.Empty) ? ("AND ClassID='" + empty2 + "'") : "",
					")"
				}), null).Tables[0];
				result = string.Concat(new string[]
				{
					"{\"list\":",
					JsonConvert.SerializeObject(value),
					",\"title\":\"",
					this.modelTests.TestName,
					"\"}"
				});
			}
			else
			{
				result = "{\"list\":[],\"title\":\"\",\"error\":\"考试不存在!\"}";
			}
			return result;
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00019568 File Offset: 0x00017768
		public string GetTestScoreClass(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (this.aj.RoleLevel.Contains(4.ToString()) || this.aj.RoleLevel.Contains(6.ToString()))
			{
				Guid empty = Guid.Empty;
				Guid empty2 = Guid.Empty;
				Guid.TryParse(context.Request.Form["testid"], out empty);
				Guid.TryParse(context.Request.Form["classid"], out empty2);
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.AppendLine("DECLARE @sql NVARCHAR(1000)SET @sql=''");
				stringBuilder2.AppendLine("SELECT @sql += ',['+DictText+']' FROM Site_Dictionary ");
				stringBuilder2.AppendLine(string.Concat(new object[]
				{
					"WHERE DictTypeId=28 AND DictValue IN(SELECT SubjectCode FROM JC_TestSubject WHERE TestID='",
					empty,
					"'AND ClassID='",
					empty2,
					"'"
				}));
				bool flag = false;
				if (this.aj.RoleLevel.Contains(6.ToString()) && new YunEdu.BLL.JC_ClassInfos().GetRecordCount(string.Concat(new object[]
				{
					"ID='",
					empty2,
					"'AND TeacherNo='",
					this.aj.UserName,
					"'"
				})) == 0)
				{
					flag = true;
					stringBuilder2.AppendLine("AND SubjectCode IN(SELECT SubjectCode FROM JC_Subjects WHERE TeacherNo='" + this.aj.UserName + "'AND JC_Subjects.ClassID=ClassID AND StatusCode=1)");
				}
				stringBuilder2.AppendLine(")SET @sql=stuff(@sql,1,1,'')SELECT @sql");
				DataTable dataTable = DbHelperSQL.Query(stringBuilder2.ToString(), null).Tables[0];
				if (dataTable.Rows.Count > 0 && !string.IsNullOrEmpty(dataTable.Rows[0][0].ToString()))
				{
					StringBuilder stringBuilder3 = new StringBuilder();
					string str = "#TempTotalscore" + DateTime.Now.ToString("mmssfff");
					if (flag)
					{
						stringBuilder3.AppendLine("SELECT * FROM (");
						stringBuilder3.AppendLine("SELECT StudentName 姓名,(CASE WHEN ScoreType=2 THEN Score3 WHEN ScoreType=1 THEN Convert(NVARCHAR,ScoreTotal)END)Score,DictText FROM JC_TestScores ");
						stringBuilder3.AppendLine("INNER JOIN Site_Dictionary ON DictTypeId=28 AND DictValue=SubjectCode ");
						stringBuilder3.AppendLine("INNER JOIN JC_StudentInfos ON JC_StudentInfos.ID=UserID ");
						stringBuilder3.AppendLine(string.Concat(new object[]
						{
							"WHERE TestID='",
							empty,
							"'AND JC_TestScores.ClassID='",
							empty2,
							"')a"
						}));
						stringBuilder3.AppendLine("PIVOT(MAX(a.Score)FOR a.DictText IN(" + dataTable.Rows[0][0] + "))b ");
					}
					else
					{
						stringBuilder3.AppendLine("SELECT UserID userid1,SUM(CASE WHEN ScoreType='1' THEN Convert(NUMERIC,ScoreTotal)END)总分 INTO " + str + " FROM JC_TestScores ");
						stringBuilder3.AppendLine(string.Concat(new object[]
						{
							"WHERE TestID='",
							empty,
							"'AND ClassID='",
							empty2,
							"'GROUP BY UserID "
						}));
						stringBuilder3.AppendLine("SELECT * FROM (");
						stringBuilder3.AppendLine("SELECT StudentName 姓名,总分,(CASE WHEN ScoreType='2' THEN Score3 WHEN ScoreType='1' THEN Convert(NVARCHAR,ScoreTotal)END)Score,DictText FROM JC_TestScores ");
						stringBuilder3.AppendLine("INNER JOIN Site_Dictionary ON DictTypeId=28 AND DictValue=SubjectCode AND DictText NOT IN('文综','理综')");
						stringBuilder3.AppendLine("INNER JOIN JC_StudentInfos ON JC_StudentInfos.ID=UserID ");
						stringBuilder3.AppendLine("INNER JOIN " + str + " ON UserID=userid1 ");
						stringBuilder3.AppendLine(string.Concat(new object[]
						{
							"WHERE TestID='",
							empty,
							"'AND JC_TestScores.ClassID='",
							empty2,
							"')a"
						}));
						stringBuilder3.AppendLine("PIVOT(MAX(a.Score)FOR a.DictText IN(" + dataTable.Rows[0][0] + "))b ");
						stringBuilder3.AppendLine("DROP TABLE " + str);
					}
					DataTable dataTable2 = DbHelperSQL.Query(stringBuilder3.ToString(), null).Tables[0];
					if (dataTable2.Columns.Contains("总分"))
					{
						dataTable2.Columns["总分"].SetOrdinal(dataTable2.Columns.Count - 1);
					}
					stringBuilder.AppendLine("<thead><tr>");
					foreach (object obj in dataTable2.Columns)
					{
						DataColumn dataColumn = (DataColumn)obj;
						stringBuilder.Append("<th>" + dataColumn.ColumnName + "</th>");
					}
					stringBuilder.AppendLine("</tr></thead>");
					foreach (object obj2 in dataTable2.Rows)
					{
						DataRow dataRow = (DataRow)obj2;
						stringBuilder.Append("<tr>");
						foreach (object obj3 in dataTable2.Columns)
						{
							DataColumn dataColumn = (DataColumn)obj3;
							stringBuilder.Append("<td>" + dataRow[dataColumn.ColumnName] + "</td>");
						}
						stringBuilder.AppendLine("</tr>");
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00019B70 File Offset: 0x00017D70
		public string GetTeacherClass()
		{
			DataSet dataSet = new DataSet();
			if (this.aj.RoleLevel.Contains(6.ToString()))
			{
				dataSet = new YunEdu.BLL.JC_Subjects().GetTeachClass(this.aj.modelAreaUser.ColumnID, this.aj.UserName, "");
				dataSet.Tables[0].Columns["ClassName"].ColumnName = "Name";
			}
			return JsonConvert.SerializeObject((dataSet.Tables.Count > 0) ? dataSet.Tables[0] : null);
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00019C20 File Offset: 0x00017E20
		public string GetMyScores(HttpContext context)
		{
			string testId = context.Request.Form["testid"];
			string userId = context.Request.Form["userid"];
			if (this.aj.RoleLevel.Contains(7.ToString()))
			{
				userId = this.aj.UserId;
			}
			DataSet myScores = this.bllTestScore.GetMyScores(testId, userId);
			return "{\"list\":" + JsonConvert.SerializeObject(myScores.Tables[0]) + "}";
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00019CC0 File Offset: 0x00017EC0
		public string GetTestScoreRanklist(HttpContext context)
		{
			string text = context.Request.Form["testid"];
			string text2 = context.Request.Form["classid"];
			string classProCode = context.Request.Form["classProCode"];
			string text3 = string.Empty;
			text3 += GetRecordByPageOrder.GetModelField("JC_TESTS", "TestName", string.Concat(new string[]
			{
				"id='",
				text,
				"' AND ClassID='",
				text2,
				"'"
			}));
			DataSet scoresRanklist = this.bllTestScore.GetScoresRanklist(text, text2, classProCode);
			return string.Concat(new string[]
			{
				"{\"list\":",
				JsonConvert.SerializeObject(scoresRanklist.Tables[0]),
				",\"title\":\"",
				text3,
				"成绩榜\"}"
			});
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00019DBC File Offset: 0x00017FBC
		public string GetTestList(HttpContext context)
		{
			string text = string.Empty;
			string text2 = context.Request.Form["gradeid"];
			string text3 = context.Request.Form["classid"];
			string strchar = context.Request.Form["keyword"];
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("TestName like '%" + DataSecurity.FilteSQLStrAll(strchar) + "%'");
			if (this.aj.RoleLevel.Contains(8.ToString()))
			{
				Guid empty = Guid.Empty;
				Guid.TryParse(context.Request.Form["childid"], out empty);
				stringBuilder.Append(" and UserID='" + empty + "'");
				text += "小孩的成绩";
			}
			else if (this.aj.RoleLevel.Contains(7.ToString()))
			{
				stringBuilder.Append(" and UserID='" + this.aj.UserId + "'");
				text += "我的成绩";
			}
			if (!string.IsNullOrEmpty(text3))
			{
				stringBuilder.Append(" and JC_Tests.ClassID='" + text3 + "'");
			}
			if (!string.IsNullOrEmpty(text2))
			{
				stringBuilder.Append(" and JC_Tests.GradeID='" + text2 + "'");
			}
			stringBuilder.Append("order by JC_Tests.CreateDate desc");
			DataTable dataTable = this.bllTests.GetExistTestScore(stringBuilder.ToString()).Tables[0].DefaultView.ToTable(false, new string[]
			{
				"ID",
				"TestName"
			});
			dataTable.Columns["TestName"].ColumnName = "Name";
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			return string.Concat(new string[]
			{
				"{\"list\":",
				JsonConvert.SerializeObject(dataTable),
				",\"title\":\"",
				text,
				"\"}"
			});
		}

		// Token: 0x06000124 RID: 292 RVA: 0x0001A000 File Offset: 0x00018200
		private string GetWhere(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			return stringBuilder.ToString();
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000125 RID: 293 RVA: 0x0001A020 File Offset: 0x00018220
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040000E7 RID: 231
		private YunEdu.Model.JC_Tests modelTests = new YunEdu.Model.JC_Tests();

		// Token: 0x040000E8 RID: 232
		private YunEdu.Model.JC_TestScores modelTestScore = new YunEdu.Model.JC_TestScores();

		// Token: 0x040000E9 RID: 233
		private YunEdu.BLL.JC_Tests bllTests = new YunEdu.BLL.JC_Tests();

		// Token: 0x040000EA RID: 234
		private YunEdu.BLL.JC_TestScores bllTestScore = new YunEdu.BLL.JC_TestScores();

		// Token: 0x040000EB RID: 235
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x040000EC RID: 236
		private AdminCommonJC aj = new AdminCommonJC();
	}
}
