using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using JSSurvey.BLL;
using JSSurvey.Model;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace JSSurvey.Web.JSSurvey.ajax
{
	// Token: 0x02000002 RID: 2
	public class SurverItems : IHttpHandler
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = text;
				switch (text2)
				{
				case "GetItems":
					this.GetItems(context);
					break;
				case "SubmitItems":
					this.SubmitItems(context);
					break;
				case "bindSurvey":
					this.bindSurvey(context);
					break;
				case "bindGrade":
					this.bindGrade(context);
					break;
				case "bindClass":
					this.bindClass(context);
					break;
				case "bindSubject":
					this.bindSubject(context);
					break;
				case "GetTabInfo":
					this.GetTabInfo(context);
					break;
				case "GetShowStudent":
					this.GetShowStudent(context);
					break;
				case "GetNotStudent":
					this.GetNotStudent(context);
					break;
				case "GetShowSelect":
					this.GetShowSelect(context);
					break;
				}
			}
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000021C8 File Offset: 0x000003C8
		private void GetItems(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = context.Request.Form["SurveyId"];
			if (!string.IsNullOrEmpty(text))
			{
				this.modelSurver = this.bllSurver.GetModel(new Guid(text));
				if (this.modelSurver != null)
				{
					int num = 0;
					stringBuilder.Append("<tr><th style='width:50px;'>序号</th><th>调查内容</th>");
					DataTable dataTable = new JSSurvey.BLL.jspj_model_level().GetList("ModelId='" + this.modelSurver.ModelId + "' Order By SortId").Tables[0];
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						stringBuilder.Append("<th style='width:70px;word-wrap:break-word; white-space: normal;'>" + dataRow["Name"] + "</th>");
						num++;
					}
					stringBuilder.Append("</tr>");
					DataTable dataTable2 = this.bllSuverItem.GetList(" Id IN (SELECT SelectItemId FROM dbo.jspj_survey_selectItems WHERE ID ='" + this.modelSurver.Id + "')  Order By OrderId").Tables[0];
					if (dataTable2.Rows.Count > 0)
					{
						int num2 = 1;
						foreach (object obj2 in dataTable2.Rows)
						{
							DataRow dataRow = (DataRow)obj2;
							stringBuilder.Append(string.Concat(new object[]
							{
								"<tr><td class='center'>",
								num2,
								"</td><td style='word-wrap:break-word; white-space: normal;'>",
								dataRow["content"],
								"</td>"
							}));
							for (int i = 0; i < num; i++)
							{
								stringBuilder.Append(string.Concat(new object[]
								{
									"<td><div style='text-align: center; cursor: Pointer;' class='SelectImg' onclick='selectimg(this)'> <img src='/JSSurvey/images/Status1.png' class='1' value='",
									i,
									"' itemid='",
									dataRow["Id"],
									"' /></div></td>"
								}));
							}
							stringBuilder.Append("</tr>");
							num2++;
						}
					}
				}
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000003 RID: 3 RVA: 0x0000248C File Offset: 0x0000068C
		private void SubmitItems(HttpContext context)
		{
			string text = "false";
			string text2 = context.Request.Form["SurveyId"];
			string text3 = context.Request.Form["subjectcode"];
			string text4 = context.Request.Form["teacherNo"];
			string text5 = context.Request.Form["_value"];
			string text6 = context.Request.Form["_itemId"];
			if (!string.IsNullOrEmpty(text2))
			{
				this.modelSurver = this.bllSurver.GetModel(new Guid(text2));
				if (this.modelSurver != null)
				{
					if (this.bllSurveyDetail.GetList(string.Concat(new object[]
					{
						"SurveyId='",
						text2,
						"' and TeacherUserId='",
						new YunEdu.BLL.UserInfos().GetModelByUserNo(text4).UserID,
						"' and UserId='",
						new Guid(this._ac.UserId),
						"' and SubjectCode='",
						text3,
						"'"
					})).Tables[0].Rows.Count > 0)
					{
						text = "已填写,请勿重复提交!";
					}
					else
					{
						int num = 0;
						int num2 = 0;
						YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel(new Guid(this._ac.UserId));
						if ((text3 == string.Empty && new YunEdu.BLL.JC_ClassInfos().GetRecordCount(string.Concat(new object[]
						{
							"TeacherNo='",
							text4,
							"'AND ID='",
							model.ClassID,
							"'"
						})) > 0) || (text3 != string.Empty && new YunEdu.BLL.JC_Subjects().GetRecordCount(string.Concat(new object[]
						{
							"SubjectCode='",
							text3,
							"'AND TeacherNo='",
							text4,
							"'AND ClassID='",
							model.ClassID,
							"'"
						})) > 0))
						{
							string[] array = text5.Split(new char[]
							{
								','
							});
							string[] array2 = text6.Split(new char[]
							{
								','
							});
							DataTable dataTable = this.bllSuverItem.GetList(" Id IN (SELECT SelectItemId FROM dbo.jspj_survey_selectItems WHERE ID ='" + this.modelSurver.Id + "')  Order By OrderId").Tables[0];
							num2 = dataTable.Rows.Count;
							DataTable dataTable2 = new JSSurvey.BLL.jspj_model_level().GetList("ModelId='" + this.modelSurver.ModelId + "' Order By SortId").Tables[0];
							int num3 = 0;
							foreach (object obj in dataTable.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								JSSurvey.Model.jspj_survey model2 = this.bllSurver.GetModel(new Guid(text2));
								if (model2 != null)
								{
									this.modelSurveyDetail.SurveyId = model2.Id;
									this.modelSurveyDetail.ItemId = new Guid(array2[num3]);
									this.modelSurveyDetail.LevelId = new Guid(dataTable2.Rows[Convert.ToInt32(array[num3])]["Id"].ToString());
									this.modelSurveyDetail.Score = Convert.ToInt32(dataTable2.Rows[Convert.ToInt32(array[num3])]["Score"].ToString());
									this.modelSurveyDetail.InfoText = null;
									this.modelSurveyDetail.CreateDate = DateTime.Now;
									this.modelSurveyDetail.SchoolColumnId = model2.SchoolColumnId;
									this.modelSurveyDetail.SchoolColumnPath = model2.SchoolColumnPath;
									this.modelSurveyDetail.UserId = model.ID;
									this.modelSurveyDetail.GradeId = model.GradeID;
									this.modelSurveyDetail.ClassId = model.ClassID;
									this.modelSurveyDetail.SubjectCode = text3;
									this.modelSurveyDetail.TeacherUserId = new YunEdu.BLL.UserInfos().GetModelByUserNo(text4).UserID;
									if (this.bllSurveyDetail.Add(this.modelSurveyDetail))
									{
										num++;
									}
									num3++;
								}
							}
						}
						if (num > 0 && num2 == num)
						{
							text = "提交成功,三秒后关闭当前页面...";
						}
						else
						{
							text = "提交失败,请稍后重试";
						}
					}
				}
			}
			context.Response.Write(text.ToString());
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000029DC File Offset: 0x00000BDC
		private void bindSurvey(HttpContext context)
		{
			string text = context.Request.Form["ModelId"];
			SurverItems.ActionResult actionResult = new SurverItems.ActionResult();
			JSSurvey.Model.jspj_model model = new JSSurvey.BLL.jspj_model().GetModel(new Guid(text));
			if (model != null)
			{
				DataTable data = this.bllSurver.GetList(string.Concat(new object[]
				{
					"TermId='",
					this._ac.ModelTermInfos(this._ac.modelAreaUser.ColumnID.ToString()).ID,
					"'  and ModelId='",
					text,
					"'"
				})).Tables[0];
				actionResult.data = data;
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002AB8 File Offset: 0x00000CB8
		private void bindGrade(HttpContext context)
		{
			string g = context.Request.Form["SurveyId"];
			SurverItems.ActionResult actionResult = new SurverItems.ActionResult();
			this.modelSurver = this.bllSurver.GetModel(new Guid(g));
			if (this.modelSurver != null)
			{
				YunEdu.Model.JC_TermInfos model = new YunEdu.BLL.JC_TermInfos().GetModel(this.modelSurver.TermId);
				if (model != null)
				{
					DataTable data = GetRecordByPageOrder.GetModel("JC_GradeInfos INNER JOIN jspj_survey_grade ON jspj_survey_grade.GradeCode = JC_GradeInfos.GradeCode", "gradename,JC_GradeInfos.ID", string.Concat(new object[]
					{
						"JC_GradeInfos.SchoolColumnId=",
						this.modelSurver.SchoolColumnId,
						" AND JC_GradeInfos.SchoolYear='",
						model.SchoolYear,
						"'AND jspj_survey_grade.Id='",
						this.modelSurver.Id,
						"'order by orderid"
					}), null).Tables[0];
					actionResult.data = data;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002BD0 File Offset: 0x00000DD0
		private void bindClass(HttpContext context)
		{
			SurverItems.ActionResult actionResult = new SurverItems.ActionResult();
			string str = context.Request.Form["GradeId"];
			DataTable data = new YunEdu.BLL.JC_ClassInfos().GetList("GradeId='" + str + "'", "*", "OrderId").Tables[0];
			actionResult.data = data;
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002C44 File Offset: 0x00000E44
		private void bindSubject(HttpContext context)
		{
			SurverItems.ActionResult actionResult = new SurverItems.ActionResult();
			string text = context.Request.Form["GradeId"];
			DataTable data = this.bllSurver.GetList("SubjectCode,DictText", "dbo.JC_GradeSubjectConfig a LEFT JOIN dbo.JC_GradeInfos b ON a.GradeCode=b.GradeCode LEFT JOIN dbo.Site_Dictionary c ON c.DictTypeId=28 AND a.SubjectCode=c.DictValue", string.Concat(new object[]
			{
				"ColumnId=",
				this._ac.modelAreaUser.ColumnID,
				" AND b.ID='",
				text,
				"'"
			}), "DictTextOrder").Tables[0];
			actionResult.data = data;
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002CF0 File Offset: 0x00000EF0
		private void GetTabInfo(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string g = context.Request.Form["modelId"];
			string g2 = context.Request.Form["SurveyId"];
			string text = context.Request.Form["GradeId"];
			string text2 = context.Request.Form["ClassId"];
			string text3 = context.Request.Form["SubjectCode"];
			this.modelSurver = this.bllSurver.GetModel(new Guid(g2));
			JSSurvey.Model.jspj_model model = new JSSurvey.BLL.jspj_model().GetModel(new Guid(g));
			List<Guid> list = new List<Guid>();
			if (this.modelSurver != null && model != null)
			{
				stringBuilder.Append("<tr><th>年级</th><th>班级</th><th>科目</th><th>教师名称</th><th>程度</th></tr>");
				string text4 = "";
				string str = "StatusCode=1";
				if (!string.IsNullOrEmpty(text) && text != "-1")
				{
					str = str + " and G.ID='" + text + "'";
				}
				if (!string.IsNullOrEmpty(text2) && text2 != "-1")
				{
					str = str + " and c.ID='" + text2 + "'";
				}
				if (!string.IsNullOrEmpty(text3) && text3 != "-1")
				{
					str = str + " and SubjectCode='" + text3 + "'";
				}
				int recordCount = new JSSurvey.BLL.jspj_survey_selectItems().GetRecordCount("Id='" + this.modelSurver.Id + "'");
				DataTable dataTable = new JSSurvey.BLL.jspj_model_level().GetList("ModelId='" + this.modelSurver.ModelId + "' Order By Score DESC").Tables[0];
				int num = Convert.ToInt32(dataTable.Rows[0]["Score"].ToString());
				int num2 = recordCount * num;
				DataTable dataTable2 = this.bllSurveyDetail.GetList("UserInfos.TName,UserID,GradeName,ClassName,DictText,ClassID,SubjectCode", "JC_Subjects inner join Site_Dictionary on DictTypeId=28 and DictValue=SubjectCode inner join UserInfos on UserNo=TeacherNo LEFT JOIN dbo.JC_GradeInfos G ON G.ID=GradeID LEFT JOIN dbo.JC_ClassInfos c ON c.ID=ClassID", str + "  ORDER BY g.OrderId,c.OrderId,UserInfos.TName").Tables[0];
				foreach (object obj in dataTable2.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (!list.Contains(new Guid(dataRow["UserID"].ToString())))
					{
						list.Add(new Guid(dataRow["UserID"].ToString()));
						stringBuilder.Append("<tr>");
						stringBuilder.Append("<td>" + dataRow["GradeName"] + "</td>");
						stringBuilder.Append("<td>" + dataRow["ClassName"] + "</td>");
						stringBuilder.Append("<td>" + dataRow["DictText"] + "</td>");
						stringBuilder.Append("<td>" + dataRow["TName"] + "</td>");
						DataTable dataTable3 = this.bllSurveyDetail.GetList("floor(SUM(Score)/CEILING(CONVERT(decimal,COUNT(UserId))/CONVERT(decimal,(SELECT COUNT(Id) FROM dbo.jspj_survey_selectItems WHERE Id=a.SurveyId))))  agvCount", "dbo.jspj_survey_detail a LEFT JOIN dbo.jspj_survey s ON s.Id=a.SurveyId ", string.Concat(new object[]
						{
							"SurveyId='",
							this.modelSurver.Id,
							"' AND TeacherUserId='",
							dataRow["UserID"],
							"' GROUP BY a.SurveyId,s.ModelId",
							text4
						})).Tables[0];
						if (dataTable3.Rows.Count > 0)
						{
							int num3 = Convert.ToInt32(dataTable3.Rows[0]["agvCount"].ToString());
							if (num3 >= Convert.ToInt32((double)num2 * 0.9))
							{
								stringBuilder.Append(string.Concat(new object[]
								{
									"<td class='green'><span style='cursor: pointer;' onclick=\"ShowStudent('",
									this.modelSurver.Id,
									"','",
									dataRow["UserID"],
									"','",
									dataRow["SubjectCode"],
									"')\">优秀(",
									num3,
									")</span></td>"
								}));
							}
							else if (num3 >= Convert.ToInt32((double)num2 * 0.8) && num3 < Convert.ToInt32((double)num2 * 0.9))
							{
								stringBuilder.Append(string.Concat(new object[]
								{
									"<td class='green'><span style='cursor: pointer;' onclick=\"ShowStudent('",
									this.modelSurver.Id,
									"','",
									dataRow["UserID"],
									"','",
									dataRow["SubjectCode"],
									"')\">良好(",
									num3,
									")</span></td>"
								}));
							}
							else if (num3 >= Convert.ToInt32((double)num2 * 0.6) && num3 < Convert.ToInt32((double)num2 * 0.8))
							{
								stringBuilder.Append(string.Concat(new object[]
								{
									"<td class='green'><span style='cursor: pointer;' onclick=\"ShowStudent('",
									this.modelSurver.Id,
									"','",
									dataRow["UserID"],
									"','",
									dataRow["SubjectCode"],
									"')\">及格(",
									num3,
									")</span></td>"
								}));
							}
							else if (num3 < Convert.ToInt32((double)num2 * 0.6))
							{
								stringBuilder.Append(string.Concat(new object[]
								{
									"<td class='red'><span style='cursor: pointer;' onclick=\"ShowStudent('",
									this.modelSurver.Id,
									"','",
									dataRow["UserID"],
									"','",
									dataRow["SubjectCode"],
									"')\">不及格(",
									num3,
									")</span></td>"
								}));
							}
							else
							{
								stringBuilder.Append("<td></td>");
							}
						}
						else
						{
							stringBuilder.Append("<td class='gray'>暂无评价</td>");
						}
					}
				}
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000009 RID: 9 RVA: 0x0000344C File Offset: 0x0000164C
		private void GetShowStudent(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = context.Request.Form["SurveyId"];
			string text2 = context.Request.Form["userId"];
			string text3 = context.Request.Form["classId"];
			this.modelSurver = this.bllSurver.GetModel(new Guid(text));
			if (this.modelSurver != null)
			{
				string text4 = "";
				if (!string.IsNullOrEmpty(text3) && new Guid(text3) != Guid.Empty)
				{
					text4 = " AND s.ClassID='" + text3 + "'";
				}
				stringBuilder.Append("<tr><th>年级</th><th>班级</th><th>学生</th><th>课程</th><th>总分</th></tr>");
				DataTable dataTable = this.bllSurveyDetail.GetList("SUM(Score) sumCount,TeacherUserId,UserId,StudentName,GradeName,ClassName,SubjectCode", "dbo.jspj_survey_detail D LEFT JOIN dbo.JC_StudentInfos s ON S.ID=D.UserId LEFT JOIN dbo.JC_GradeInfos g ON s.GradeID=g.ID LEFT JOIN dbo.JC_ClassInfos c ON s.ClassID=c.ID", string.Concat(new string[]
				{
					"TeacherUserId='",
					text2,
					"' and SurveyId='",
					text,
					"' ",
					text4,
					" GROUP BY SurveyId,TeacherUserId,UserId,StudentName,g.OrderId,c.OrderId,GradeName,ClassName,SubjectCode,s.ClassID ORDER BY g.OrderId,c.OrderId, StudentName"
				})).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						stringBuilder.Append("<tr>");
						stringBuilder.Append("<td>" + dataRow["GradeName"] + "</td>");
						stringBuilder.Append("<td>" + dataRow["ClassName"] + "</td>");
						stringBuilder.Append("<td>" + dataRow["StudentName"] + "</td>");
						if (dataRow["SubjectCode"].ToString() == "")
						{
							stringBuilder.Append("<td>班主任</td>");
						}
						else
						{
							DataTable dataTable2 = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId=28 and DictValue='" + dataRow["SubjectCode"] + "'").Tables[0];
							if (dataTable2.Rows.Count > 0)
							{
								stringBuilder.Append("<td>" + dataTable2.Rows[0]["DictText"] + "</td>");
							}
							else
							{
								stringBuilder.Append("<td></td>");
							}
						}
						stringBuilder.Append(string.Concat(new object[]
						{
							"<td><a style='cursor: pointer;' href='javascript:void(0)' onclick=\"ShowSelect('",
							this.modelSurver.Id,
							"','",
							dataRow["TeacherUserId"],
							"','",
							dataRow["UserId"],
							"','",
							dataRow["SubjectCode"],
							"')\"> ",
							dataRow["sumCount"],
							"</a></td>"
						}));
					}
				}
				else
				{
					stringBuilder.Append("<tr><td  colspan='5'>暂无数据</td></tr>");
				}
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00003804 File Offset: 0x00001A04
		private void GetNotStudent(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = context.Request.Form["surveyId"];
			string text2 = context.Request.Form["userId"];
			string text3 = context.Request.Form["classId"];
			string text4 = context.Request.Form["gradeId"];
			string text5 = context.Request.Form["SubjectCode"];
			this.modelSurver = this.bllSurver.GetModel(new Guid(text));
			if (this.modelSurver != null)
			{
				YunEdu.Model.UserInfos modelByUserId = new YunEdu.BLL.UserInfos().GetModelByUserId(new Guid(text2));
				if (modelByUserId != null)
				{
					stringBuilder.Append("<tr><th>年级</th><th>班级</th><th>学生</th><th>课程</th><th>总分</th></tr>");
					string text6;
					if (!string.IsNullOrEmpty(text3) && new Guid(text3) != Guid.Empty)
					{
						text6 = " AND ClassId='" + text3 + "' ";
					}
					else
					{
						text6 = string.Concat(new string[]
						{
							" AND ClassID IN (SELECT  ClassID FROM dbo.JC_Subjects where TeacherNo='",
							modelByUserId.UserNo,
							"' AND  GradeID='",
							text4,
							"')  "
						});
					}
					DataTable dataTable = this.bllSurveyDetail.GetList("StudentName,GradeName,ClassName", "dbo.JC_StudentInfos s LEFT JOIN dbo.JC_GradeInfos g ON s.GradeID=g.ID LEFT JOIN dbo.JC_ClassInfos c ON s.ClassID=c.ID ", string.Concat(new string[]
					{
						"s.ID NOT IN (SELECT UserId FROM jspj_survey_detail where TeacherUserId='",
						text2,
						"' and SurveyId='",
						text,
						"'  ) ",
						text6,
						"  ORDER BY g.OrderId,c.OrderId, StudentName"
					})).Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							stringBuilder.Append("<tr>");
							stringBuilder.Append("<td>" + dataRow["GradeName"] + "</td>");
							stringBuilder.Append("<td>" + dataRow["ClassName"] + "</td>");
							stringBuilder.Append("<td>" + dataRow["StudentName"] + "</td>");
							if (text5 == "-1")
							{
								stringBuilder.Append("<td>班主任</td>");
							}
							else
							{
								DataTable dataTable2 = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId=28 and DictValue='" + text5 + "'").Tables[0];
								if (dataTable2.Rows.Count > 0)
								{
									stringBuilder.Append("<td>" + dataTable2.Rows[0]["DictText"] + "</td>");
								}
								else
								{
									stringBuilder.Append("<td></td>");
								}
							}
							stringBuilder.Append("<td></td>");
						}
					}
					else
					{
						stringBuilder.Append("<tr><td colspan='5'>暂无数据</td></tr>");
					}
				}
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00003BA0 File Offset: 0x00001DA0
		private void GetShowSelect(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string str = "";
			string text = context.Request.Form["surveyId"];
			string text2 = context.Request.Form["teacherUserId"];
			string text3 = context.Request.Form["userId"];
			string text4 = context.Request.Form["subjectCode"];
			if (!string.IsNullOrEmpty(text))
			{
				this.modelSurver = this.bllSurver.GetModel(new Guid(text));
				if (this.modelSurver != null)
				{
					str = this.modelSurver.Memo;
					int num = 0;
					stringBuilder.Append("<tr><th style='width:40px;'>序号</th><th  style='width:455px;'>调查内容</th>");
					DataTable dataTable = new JSSurvey.BLL.jspj_model_level().GetList("ModelId='" + this.modelSurver.ModelId + "' Order By SortId").Tables[0];
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						stringBuilder.Append("<th style='width:60px;word-wrap:break-word; white-space: normal;'>" + dataRow["Name"] + "</th>");
						num++;
					}
					stringBuilder.Append("</tr>");
					DataTable dataTable2 = this.bllSuverItem.GetList(" Id IN (SELECT SelectItemId FROM dbo.jspj_survey_selectItems WHERE ID ='" + this.modelSurver.Id + "')  Order By OrderId").Tables[0];
					DataTable dataTable3 = this.bllSurveyDetail.GetList(string.Concat(new object[]
					{
						"SurveyId='",
						this.modelSurver.Id,
						"' AND TeacherUserId='",
						text2,
						"' AND UserId='",
						text3,
						"' AND SubjectCode='",
						text4,
						"'"
					})).Tables[0];
					if (dataTable2.Rows.Count > 0 && dataTable3.Rows.Count > 0)
					{
						int num2 = 1;
						foreach (object obj2 in dataTable2.Rows)
						{
							DataRow dataRow = (DataRow)obj2;
							stringBuilder.Append(string.Concat(new object[]
							{
								"<tr><td class='center'>",
								num2,
								"</td><td style='text-align: left;word-wrap:break-word; white-space: normal;'>",
								dataRow["content"],
								"</td>"
							}));
							DataRow[] array = dataTable3.Select("ItemId='" + dataRow["Id"] + "'");
							for (int i = 0; i < num; i++)
							{
								if (array.Length > 0)
								{
									if (dataTable.Rows[i]["Id"].ToString() == array[0]["LevelId"].ToString())
									{
										stringBuilder.Append("<td><div style='text-align: center;' > <img src='/JSSurvey/images/Status2.png'  /></div></td>");
									}
									else
									{
										stringBuilder.Append("<td class='center'></td>");
									}
								}
								else
								{
									stringBuilder.Append("<td class='center'></td>");
								}
							}
							stringBuilder.Append("</tr>");
							num2++;
						}
					}
				}
			}
			context.Response.Write(str + "|" + stringBuilder.ToString());
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000C RID: 12 RVA: 0x00003FCC File Offset: 0x000021CC
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000001 RID: 1
		private JSSurvey.BLL.jspj_survey_items bllSuverItem = new JSSurvey.BLL.jspj_survey_items();

		// Token: 0x04000002 RID: 2
		private JSSurvey.Model.jspj_survey modelSurver = new JSSurvey.Model.jspj_survey();

		// Token: 0x04000003 RID: 3
		private JSSurvey.BLL.jspj_survey bllSurver = new JSSurvey.BLL.jspj_survey();

		// Token: 0x04000004 RID: 4
		private JSSurvey.Model.jspj_survey_detail modelSurveyDetail = new JSSurvey.Model.jspj_survey_detail();

		// Token: 0x04000005 RID: 5
		private JSSurvey.BLL.jspj_survey_detail bllSurveyDetail = new JSSurvey.BLL.jspj_survey_detail();

		// Token: 0x04000006 RID: 6
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x02000003 RID: 3
		public class ActionResult
		{
			// Token: 0x17000002 RID: 2
			// (get) Token: 0x0600000E RID: 14 RVA: 0x00004038 File Offset: 0x00002238
			// (set) Token: 0x0600000F RID: 15 RVA: 0x0000404F File Offset: 0x0000224F
			public string code { get; set; }

			// Token: 0x17000003 RID: 3
			// (get) Token: 0x06000010 RID: 16 RVA: 0x00004058 File Offset: 0x00002258
			// (set) Token: 0x06000011 RID: 17 RVA: 0x0000406F File Offset: 0x0000226F
			public string msg { get; set; }

			// Token: 0x17000004 RID: 4
			// (get) Token: 0x06000012 RID: 18 RVA: 0x00004078 File Offset: 0x00002278
			// (set) Token: 0x06000013 RID: 19 RVA: 0x0000408F File Offset: 0x0000228F
			public string detail_code { get; set; }

			// Token: 0x17000005 RID: 5
			// (get) Token: 0x06000014 RID: 20 RVA: 0x00004098 File Offset: 0x00002298
			// (set) Token: 0x06000015 RID: 21 RVA: 0x000040AF File Offset: 0x000022AF
			public object data { get; set; }
		}
	}
}
