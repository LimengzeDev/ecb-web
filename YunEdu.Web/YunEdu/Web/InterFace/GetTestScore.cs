using System;
using System.Collections;
using System.Collections.Generic;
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

namespace YunEdu.Web.InterFace
{
	// Token: 0x0200020B RID: 523
	public class GetTestScore : IHttpHandler
	{
		// Token: 0x06000F46 RID: 3910 RVA: 0x00140C84 File Offset: 0x0013EE84
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			string key;
			if (!string.IsNullOrEmpty(context.Request["type"]) && (key = context.Request["type"]) != null)
			{
				if (<PrivateImplementationDetails>{124AE444-1146-4B00-AC3A-E07DABCFDF45}.$$method0x6000f3a-1 == null)
				{
					<PrivateImplementationDetails>{124AE444-1146-4B00-AC3A-E07DABCFDF45}.$$method0x6000f3a-1 = new Dictionary<string, int>(10)
					{
						{
							"GetList",
							0
						},
						{
							"GetTestScoreRanklist",
							1
						},
						{
							"GetMyScores",
							2
						},
						{
							"GetTeacherClass",
							3
						},
						{
							"getTest",
							4
						},
						{
							"getTestScore",
							5
						},
						{
							"getTestYxl",
							6
						},
						{
							"getPropertyCode",
							7
						},
						{
							"IsGradePropertyCode",
							8
						},
						{
							"GetClassPropertyCode",
							9
						}
					};
				}
				int num;
				if (<PrivateImplementationDetails>{124AE444-1146-4B00-AC3A-E07DABCFDF45}.$$method0x6000f3a-1.TryGetValue(key, out num))
				{
					switch (num)
					{
					case 0:
						context.Response.Write(this.GetTestList(context));
						return;
					case 1:
						context.Response.Write(this.GetTestScoreRanklist(context));
						return;
					case 2:
						context.Response.Write(this.GetMyScores(context));
						return;
					case 3:
						context.Response.Write(this.GetTeacherClass());
						return;
					case 4:
						context.Response.Write(this.GetTest(context));
						return;
					case 5:
						context.Response.Write(this.GetTestScoreClass(context));
						return;
					case 6:
						context.Response.Write(this.getTestYxl(context));
						return;
					case 7:
						context.Response.Write(this.getPropertyCode());
						return;
					case 8:
						context.Response.Write(this.IsGradePropertyCode(context.Request.Form["gradeId"]));
						return;
					case 9:
						context.Response.Write(this.GetClassPropertyCode(context.Request.Form["classId"]));
						break;
					default:
						return;
					}
				}
			}
		}

		// Token: 0x06000F47 RID: 3911 RVA: 0x00140E8C File Offset: 0x0013F08C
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

		// Token: 0x06000F48 RID: 3912 RVA: 0x00140EBC File Offset: 0x0013F0BC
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

		// Token: 0x06000F49 RID: 3913 RVA: 0x00140F60 File Offset: 0x0013F160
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

		// Token: 0x06000F4A RID: 3914 RVA: 0x00141058 File Offset: 0x0013F258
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
				new StringBuilder();
				using (IEnumerator enumerator = dataTable.Rows.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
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
					goto IL_5B8;
				}
			}
			StringBuilder stringBuilder3 = new StringBuilder();
			stringBuilder3.AppendLine("SELECT TName,DictText,ROUND(AVG(ScoreTotal),1)平均分,");
			stringBuilder3.AppendLine("CAST(CAST(SUM(CASE WHEN ScoreTotal>=MaxScore*(ExcellentRate*0.01)THEN 1 ELSE 0 END)AS DECIMAL)/" + recordCount + "*100 AS DECIMAL(12,1))优秀率,");
			stringBuilder3.AppendLine("CAST(CAST(SUM(CASE WHEN ScoreTotal>=MaxScore*(QualifiedRate*0.01)THEN 1 ELSE 0 END)AS DECIMAL)/" + recordCount + "*100 AS DECIMAL(12,1))及格率 ");
			stringBuilder3.AppendLine("FROM JC_TestScores ");
			stringBuilder3.AppendLine("INNER JOIN Site_Dictionary ON DictTypeId=28 AND DictValue=JC_TestScores.SubjectCode ");
			stringBuilder3.AppendLine("INNER JOIN JC_TestSubject ON JC_TestScores.TestID=JC_TestSubject.TestID AND JC_TestScores.ClassID=JC_TestSubject.ClassID ");
			stringBuilder3.AppendLine("AND JC_TestScores.SubjectCode=JC_TestSubject.SubjectCode ");
			stringBuilder3.AppendLine("INNER JOIN JC_Tests ON JC_TestScores.TestID=JC_Tests.ID AND JC_TestScores.ClassID=JC_Tests.ClassID ");
			stringBuilder3.AppendLine("LEFT JOIN JC_Subjects ON JC_Subjects.ClassID=JC_TestScores.ClassID AND JC_TestScores.SubjectCode=JC_Subjects.SubjectCode AND JC_Tests.TermID=JC_Subjects.TermID AND StatusCode=1");
			stringBuilder3.AppendLine(string.Concat(new object[]
			{
				"WHERE JC_TestScores.TestID='",
				empty,
				"'AND JC_TestScores.ClassID='",
				empty2,
				"'"
			}));
			stringBuilder3.AppendLine("GROUP BY JC_TestScores.SubjectCode,DictText,TName ");
			stringBuilder3.AppendLine("ORDER BY JC_TestScores.SubjectCode");
			DataTable dataTable2 = DbHelperSQL.Query(stringBuilder3.ToString(), null).Tables[0];
			decimal num = 0m;
			StringBuilder stringBuilder4 = new StringBuilder();
			foreach (object obj2 in dataTable2.Rows)
			{
				DataRow dataRow2 = (DataRow)obj2;
				stringBuilder4.AppendLine(string.Concat(new object[]
				{
					"<tr><th rowspan=\"4\" style=\"vertical-align:middle;\">",
					dataRow2["DictText"],
					"</th><th>平均分</th><th style=\"text-align:center;\">",
					dataRow2["平均分"],
					"</th></tr>"
				}));
				stringBuilder4.AppendLine("<tr><th>优秀率</th><th style=\"text-align:center;\">" + dataRow2["优秀率"] + "%</th></tr>");
				stringBuilder4.AppendLine("<tr><th>及格率</th><th style=\"text-align:center;\">" + dataRow2["及格率"] + "%</th></tr>");
				stringBuilder4.AppendLine("<tr><th>任课教师</th><th style=\"text-align:center;\">" + dataRow2["TName"] + "</th></tr>");
				num += decimal.Parse(dataRow2["平均分"].ToString());
			}
			stringBuilder.AppendLine("<tr><th colspan=\"2\">总平均分</th><th style=\"text-align:center;\">" + num + "</th></tr>");
			stringBuilder.AppendLine(stringBuilder4.ToString());
			IL_5B8:
			return stringBuilder.ToString();
		}

		// Token: 0x06000F4B RID: 3915 RVA: 0x00141640 File Offset: 0x0013F840
		public string GetTest(HttpContext context)
		{
			Guid empty = Guid.Empty;
			Guid empty2 = Guid.Empty;
			Guid.TryParse(context.Request.Form["testid"], out empty);
			Guid.TryParse(context.Request.Form["classid"], out empty2);
			this.modelTests = this.bllTests.GetModel(empty);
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
				return string.Concat(new string[]
				{
					"{\"list\":",
					JsonConvert.SerializeObject(value),
					",\"title\":\"",
					this.modelTests.TestName,
					"\"}"
				});
			}
			return "{\"list\":[],\"title\":\"\",\"error\":\"考试不存在!\"}";
		}

		// Token: 0x06000F4C RID: 3916 RVA: 0x00141770 File Offset: 0x0013F970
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
							DataColumn dataColumn2 = (DataColumn)obj3;
							stringBuilder.Append("<td>" + dataRow[dataColumn2.ColumnName] + "</td>");
						}
						stringBuilder.AppendLine("</tr>");
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000F4D RID: 3917 RVA: 0x00141D08 File Offset: 0x0013FF08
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

		// Token: 0x06000F4E RID: 3918 RVA: 0x00141DA8 File Offset: 0x0013FFA8
		public string GetMyScores(HttpContext context)
		{
			string text = context.Request.Form["testid"];
			string userId = context.Request.Form["userid"];
			string text2 = string.Empty;
			text2 += GetRecordByPageOrder.GetModelField("JC_TESTS", "TestName", "id='" + text + "'");
			if (this.aj.RoleLevel.Contains(8.ToString()))
			{
				DataSet listByParentsUserID = new YunEdu.BLL.JC_StudentInfos().GetListByParentsUserID(this.aj.UserId);
				if (listByParentsUserID.Tables[0].Rows.Count > 0)
				{
					userId = listByParentsUserID.Tables[0].Rows[0]["ID"].ToString();
				}
				text2 += "小孩的成绩";
			}
			else if (this.aj.RoleLevel.Contains(7.ToString()))
			{
				userId = this.aj.UserId;
				text2 += "我的成绩";
			}
			DataSet myScores = this.bllTestScore.GetMyScores(text, userId);
			return string.Concat(new string[]
			{
				"{\"list\":",
				JsonConvert.SerializeObject(myScores.Tables[0]),
				",\"title\":\"",
				text2,
				"\"}"
			});
		}

		// Token: 0x06000F4F RID: 3919 RVA: 0x00141F18 File Offset: 0x00140118
		public string GetTestScoreRanklist(HttpContext context)
		{
			string text = context.Request.Form["testid"];
			string classId = context.Request.Form["classid"];
			string classProCode = context.Request.Form["classProCode"];
			string text2 = string.Empty;
			text2 += GetRecordByPageOrder.GetModelField("JC_TESTS", "TestName", "id='" + text + "'");
			DataSet scoresRanklist = this.bllTestScore.GetScoresRanklist(text, classId, classProCode);
			return string.Concat(new string[]
			{
				"{\"list\":",
				JsonConvert.SerializeObject(scoresRanklist.Tables[0]),
				",\"title\":\"",
				text2,
				"成绩榜\"}"
			});
		}

		// Token: 0x06000F50 RID: 3920 RVA: 0x00141FE8 File Offset: 0x001401E8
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
				DataSet listByParentsUserID = new YunEdu.BLL.JC_StudentInfos().GetListByParentsUserID(this.aj.UserId);
				if (listByParentsUserID.Tables[0].Rows.Count > 0)
				{
					YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel(new Guid(listByParentsUserID.Tables[0].Rows[0]["ID"].ToString()));
					if (model != null)
					{
						stringBuilder.Append(" and UserID='" + model.ID + "'");
					}
				}
				text += "小孩的成绩";
			}
			else if (this.aj.RoleLevel.Contains(7.ToString()))
			{
				YunEdu.Model.JC_StudentInfos model2 = new YunEdu.BLL.JC_StudentInfos().GetModel(new Guid(this.aj.UserId));
				if (model2 != null)
				{
					stringBuilder.Append(" and UserID='" + this.aj.UserId + "'");
				}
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
			new JavaScriptSerializer();
			return string.Concat(new string[]
			{
				"{\"list\":",
				JsonConvert.SerializeObject(dataTable),
				",\"title\":\"",
				text,
				"\"}"
			});
		}

		// Token: 0x06000F51 RID: 3921 RVA: 0x00142278 File Offset: 0x00140478
		private string GetWhere(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			return stringBuilder.ToString();
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000F52 RID: 3922 RVA: 0x00142291 File Offset: 0x00140491
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04001F6A RID: 8042
		private YunEdu.Model.JC_Tests modelTests = new YunEdu.Model.JC_Tests();

		// Token: 0x04001F6B RID: 8043
		private YunEdu.Model.JC_TestScores modelTestScore = new YunEdu.Model.JC_TestScores();

		// Token: 0x04001F6C RID: 8044
		private YunEdu.BLL.JC_Tests bllTests = new YunEdu.BLL.JC_Tests();

		// Token: 0x04001F6D RID: 8045
		private YunEdu.BLL.JC_TestScores bllTestScore = new YunEdu.BLL.JC_TestScores();

		// Token: 0x04001F6E RID: 8046
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04001F6F RID: 8047
		private AdminCommonJC aj = new AdminCommonJC();
	}
}
