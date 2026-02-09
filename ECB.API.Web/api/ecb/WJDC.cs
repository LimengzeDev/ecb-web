using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using ECB.API.BLL;
using ECB.API.Model;
using Newtonsoft.Json;

namespace ECB.API.Web.api.ecb
{
	// Token: 0x02000081 RID: 129
	public class WJDC
	{
		// Token: 0x060004F5 RID: 1269 RVA: 0x00077F68 File Offset: 0x00076168
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			if (text2 != null)
			{
				if (!(text2 == "getSurveyList"))
				{
					if (!(text2 == "getSurveyDetailList"))
					{
						if (!(text2 == "GetSurveyItems"))
						{
							if (!(text2 == "GetSurveyDetail"))
							{
								if (!(text2 == "submitSurveyItems"))
								{
									if (text2 == "getHighchartData")
									{
										this.getHighchartData(context);
									}
								}
								else
								{
									this.submitSurveyItems(context);
								}
							}
							else
							{
								this.GetSurveyDetail(context);
							}
						}
						else
						{
							this.GetSurveyItems(context);
						}
					}
					else
					{
						this.getSurveyDetailList(context);
					}
				}
				else
				{
					this.getSurveyList(context);
				}
			}
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x00078020 File Offset: 0x00076220
		public void getSurveyList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["userId"];
			string text2 = context.Request.QueryString["classId"];
			int num = 15;
			int value = 1;
			string text3 = context.Request.QueryString["pageSize"];
			string text4 = context.Request.QueryString["currentPageIndex"];
			if (!string.IsNullOrEmpty(text3) && text3 != "0")
			{
				int.TryParse(text3, out num);
			}
			if (!string.IsNullOrEmpty(text4) && text4 != "0")
			{
				int.TryParse(text4, out value);
			}
			Guid guid = Guid.Empty;
			string text5 = " 1=1 ";
			Guid guid2;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out guid2))
			{
				this.modelStudent = this.bllStudent.GetModel(guid2);
				this.model_User = this.bll_User.GetModelByUserId(guid2);
				if (this.modelStudent != null)
				{
					ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(this.modelStudent.ColumnId));
					if (curTerm != null)
					{
						guid = new ECB.API.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(this.modelStudent.ColumnId)).ID;
					}
					object obj = text5;
					text5 = string.Concat(new object[]
					{
						obj,
						"and SchoolColumnId=",
						this.modelStudent.ColumnId,
						" and StartDate<='",
						DateTime.Now,
						"'and TermId='",
						guid,
						"'"
					});
					ECB.API.Model.JC_GradeInfos model = new ECB.API.BLL.JC_GradeInfos().GetModel(this.modelStudent.GradeID);
					text5 = text5 + " and Id IN ( SELECT Id FROM dbo.jspj_survey_grade WHERE GradeCode='" + model.GradeCode + "')";
				}
				else if (this.model_User != null)
				{
					ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(this.model_User.ColumnId));
					if (curTerm != null)
					{
						guid = curTerm.ID;
					}
					object obj = text5;
					text5 = string.Concat(new object[]
					{
						obj,
						"and SchoolColumnId=",
						this.model_User.ColumnId,
						" and StartDate<='",
						DateTime.Now,
						"'and TermId='",
						guid,
						"'"
					});
					Guid guid3;
					if (!string.IsNullOrEmpty(text2) && Guid.TryParse(text2, out guid3))
					{
						DataTable dataTable = this.bllInterface.GetList("SubjectCode,DictText", "dbo.JC_Subjects s LEFT JOIN dbo.Site_Dictionary d ON s.SubjectCode=d.DictValue AND d.DictTypeId=28", string.Concat(new object[]
						{
							"TeacherNo='",
							this.model_User.UserNo,
							"' AND  ClassID='",
							guid3,
							"' AND StatusCode=1"
						})).Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							Dictionary<string, string> dictionary = new Dictionary<string, string>();
							foreach (object obj2 in dataTable.Rows)
							{
								DataRow dataRow = (DataRow)obj2;
								dictionary.Add(dataRow["SubjectCode"].ToString(), dataRow["DictText"].ToString());
							}
							actionResult.obj = dictionary;
						}
					}
				}
				int num2 = this.bllInterface.GetRecordCount("jspj_survey", text5);
				num2 = (int)Math.Ceiling((double)num2 / (double)num);
				DataTable dataTable2 = this.bllInterface.GetListByPage("*", "jspj_survey", text5, " CreateDate desc", Convert.ToInt32(Convert.ToInt32(value) - 1) * num + 1, Convert.ToInt32(Convert.ToInt32(value)) * num).Tables[0];
				actionResult.data = dataTable2;
				actionResult.pageCount = num2;
				if (dataTable2 != null && dataTable2.Rows.Count > 0)
				{
					actionResult.code = true;
				}
				else
				{
					actionResult.code = false;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x00078504 File Offset: 0x00076704
		public void getSurveyDetailList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["surveyId"];
			string text2 = context.Request.QueryString["userId"];
			Guid id;
			if (!string.IsNullOrEmpty(text2) && Guid.TryParse(text2, out id))
			{
				this.modelStudent = this.bllStudent.GetModel(id);
				if (this.modelStudent != null)
				{
					ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(this.modelStudent.ColumnId));
					if (curTerm != null)
					{
						string schoolYear = curTerm.SchoolYear;
						string text3 = "";
						Guid id2;
						if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id2))
						{
							this.model_Survey = this.bll_Surver.GetModel(id2);
							if (this.model_Survey != null)
							{
								object obj = text3;
								text3 = string.Concat(new object[]
								{
									obj,
									"GradeID IN(SELECT ID FROM JC_GradeInfos WHERE JC_GradeInfos.GradeCode IN(SELECT jspj_survey_grade.GradeCode FROM jspj_survey_grade WHERE jspj_survey_grade.Id='",
									this.model_Survey.Id,
									"') AND JC_GradeInfos.SchoolYear='",
									schoolYear,
									"') and StatusCode=1  and ClassId='",
									this.modelStudent.ClassID,
									"' "
								});
								DataTable dataTable = this.bllInterface.GetList(string.Concat(new object[]
								{
									"CAST( SubjectCode AS int ) _order,u.TName,DictText,SubjectCode,d.TeacherNo,ClassId, Photo,(SELECT  COUNT(DISTINCT UserId) from jspj_survey_detail WHERE TeacherUserId=u.UserID and SurveyId='",
									this.model_Survey.Id,
									"' and ClassId='",
									this.modelStudent.ClassID,
									"' and SubjectCode= a.SubjectCode and UserId='",
									this.modelStudent.ID,
									"') status"
								}), "JC_Subjects a   inner join Site_Dictionary on DictTypeId=28 and DictValue=SubjectCode inner join UserInfos u on UserNo=TeacherNo LEFT JOIN dbo.aspnet_Membership d ON u.UserID=d.UserId", text3, " _order").Tables[0];
								actionResult.data = dataTable;
								if (dataTable != null && dataTable.Rows.Count > 0)
								{
									actionResult.code = true;
								}
								else
								{
									actionResult.code = false;
								}
								if (this.model_Survey.StartDate <= DateTime.Now && this.model_Survey.EndDate.AddDays(1.0) >= DateTime.Now)
								{
									actionResult.obj = true;
								}
								else
								{
									actionResult.obj = false;
								}
							}
							else
							{
								actionResult.code = false;
							}
						}
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x000787E0 File Offset: 0x000769E0
		private void GetSurveyItems(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = context.Request.QueryString["id"];
			string userNO = context.Request.QueryString["teacherNo"];
			string text2 = context.Request.QueryString["studentId"];
			string text3 = context.Request.QueryString["subjectcode"];
			if (!string.IsNullOrEmpty(text))
			{
				this.model_Survey = this.bll_Surver.GetModel(new Guid(text));
				if (this.model_Survey != null)
				{
					if (!string.IsNullOrEmpty(text))
					{
						this.model_User = this.bll_User.GetModelByUserNo(userNO);
						if (this.model_User != null)
						{
							stringBuilder.Append("<div class='surveyTitle' style='text-align: center; font-size: 17px; font-weight: bold; margin: 20px 0px;'><span>" + this.model_Survey.Title + "</span> </div>");
							stringBuilder.Append("<div class='surveyMemo' style='margin: 20px 0px; font-size: 16px;'>" + this.model_Survey.Memo + " </div>");
							stringBuilder.Append("<table>");
							int num = 0;
							stringBuilder.Append("<tr><th style='width:50px;'>序号</th><th>调查内容</th>");
							DataTable dataTable = new ECB.API.BLL.jspj_model_level().GetList("ModelId='" + this.model_Survey.ModelId + "' Order By SortId").Tables[0];
							foreach (object obj in dataTable.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								stringBuilder.Append("<th style='width:70px;word-wrap:break-word; white-space: normal;'>" + dataRow["Name"] + "</th>");
								num++;
							}
							stringBuilder.Append("</tr>");
							if (this.bllSurvey_detail.GetList(string.Concat(new object[]
							{
								"SurveyId='",
								text,
								"' and TeacherUserId='",
								this.model_User.UserID,
								"' and UserId='",
								text2,
								"' and SubjectCode='",
								text3,
								"'"
							})).Tables[0].Rows.Count > 0)
							{
								DataTable dataTable2 = this.bllSuverItem.GetList(" Id IN (SELECT SelectItemId FROM dbo.jspj_survey_selectItems WHERE ID ='" + this.model_Survey.Id + "') AND IsEnable=1  Order By OrderId").Tables[0];
								DataTable dataTable3 = this.bllSurvey_detail.GetList(string.Concat(new object[]
								{
									"SurveyId='",
									this.model_Survey.Id,
									"' AND TeacherUserId='",
									this.model_User.UserID,
									"' AND UserId='",
									text2,
									"' AND SubjectCode='",
									text3,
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
													stringBuilder.Append("<td><div style='text-align: center;' > <img src='/JSSurvey/images/Status2.png' /></div></td>");
												}
												else
												{
													stringBuilder.Append("<td class='center'><div style='text-align: center;' > <img src='/JSSurvey/images/Status1.png'  /></div</td>");
												}
											}
											else
											{
												stringBuilder.Append("<td class='center'><div style='text-align: center;' > <img src='/JSSurvey/images/Status1.png'  /></div</td>");
											}
										}
										stringBuilder.Append("</tr>");
										num2++;
									}
								}
								else
								{
									stringBuilder.Append("<tr><td  style='text-align: center;'  colspan='" + Convert.ToInt32(dataTable.Rows.Count + 2) + "'>暂无数据</td></tr>");
								}
							}
							else
							{
								DataTable dataTable2 = this.bllSuverItem.GetList(" Id IN (SELECT SelectItemId FROM dbo.jspj_survey_selectItems WHERE ID ='" + this.model_Survey.Id + "')  AND IsEnable=1   Order By OrderId").Tables[0];
								if (dataTable2.Rows.Count > 0)
								{
									int num2 = 1;
									foreach (object obj3 in dataTable2.Rows)
									{
										DataRow dataRow = (DataRow)obj3;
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
											if (this.model_Survey.StartDate <= DateTime.Now && this.model_Survey.EndDate.AddDays(1.0) >= DateTime.Now)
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
											else
											{
												stringBuilder.Append(string.Concat(new object[]
												{
													"<td><div style='text-align: center; cursor: Pointer;' class='SelectImg'> <img src='/JSSurvey/images/Status1.png' class='1' value='",
													i,
													"' itemid='",
													dataRow["Id"],
													"' /></div></td>"
												}));
											}
										}
										stringBuilder.Append("</tr>");
										num2++;
									}
								}
								else
								{
									stringBuilder.Append("<tr><td style='text-align: center;' colspan='" + Convert.ToInt32(dataTable.Rows.Count + 2) + "'>暂无数据</td></tr>");
								}
							}
							stringBuilder.Append("</table>");
						}
					}
				}
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x00078FB4 File Offset: 0x000771B4
		private void GetSurveyDetail(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = context.Request.QueryString["id"];
			string userNO = context.Request.QueryString["teacherNo"];
			string text2 = context.Request.QueryString["studentId"];
			string text3 = context.Request.QueryString["subjectcode"];
			if (!string.IsNullOrEmpty(text))
			{
				this.model_Survey = this.bll_Surver.GetModel(new Guid(text));
				if (this.model_Survey != null)
				{
					if (!string.IsNullOrEmpty(text))
					{
						this.model_User = this.bll_User.GetModelByUserNo(userNO);
						if (this.model_User != null)
						{
							int count = this.bllSurvey_detail.GetList(string.Concat(new object[]
							{
								"SurveyId='",
								text,
								"' and TeacherUserId='",
								this.model_User.UserID,
								"' and UserId='",
								text2,
								"' and SubjectCode='",
								text3,
								"'"
							})).Tables[0].Rows.Count;
							if (count > 0)
							{
								stringBuilder.Append("<table class='done'>");
							}
							else
							{
								stringBuilder.Append("<table>");
							}
							int num = 0;
							stringBuilder.Append("<tr><th style='width:50px;'>序号</th><th>调查内容</th>");
							DataTable dataTable = new ECB.API.BLL.jspj_model_level().GetList("ModelId='" + this.model_Survey.ModelId + "' Order By SortId").Tables[0];
							foreach (object obj in dataTable.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								stringBuilder.Append("<th style='width:70px;word-wrap:break-word; white-space: normal;'>" + dataRow["Name"] + "</th>");
								num++;
							}
							stringBuilder.Append("</tr>");
							if (count > 0)
							{
								DataTable dataTable2 = this.bllSuverItem.GetList(" Id IN (SELECT SelectItemId FROM dbo.jspj_survey_selectItems WHERE ID ='" + this.model_Survey.Id + "')  Order By OrderId").Tables[0];
								DataTable dataTable3 = this.bllSurvey_detail.GetList(string.Concat(new object[]
								{
									"SurveyId='",
									this.model_Survey.Id,
									"' AND TeacherUserId='",
									this.model_User.UserID,
									"' AND UserId='",
									text2,
									"' AND SubjectCode='",
									text3,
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
													stringBuilder.Append("<td><div style='text-align: center;' > <img src='/JSSurvey/images/Status2.png' /></div></td>");
												}
												else
												{
													stringBuilder.Append("<td class='center'><div style='text-align: center;' > <img src='/JSSurvey/images/Status1.png'  /></div</td>");
												}
											}
											else
											{
												stringBuilder.Append("<td class='center'><div style='text-align: center;' > <img src='/JSSurvey/images/Status1.png'  /></div</td>");
											}
										}
										stringBuilder.Append("</tr>");
										num2++;
									}
								}
							}
							else
							{
								DataTable dataTable2 = this.bllSuverItem.GetList(" Id IN (SELECT SelectItemId FROM dbo.jspj_survey_selectItems WHERE ID ='" + this.model_Survey.Id + "')  Order By OrderId").Tables[0];
								if (dataTable2.Rows.Count > 0)
								{
									int num2 = 1;
									foreach (object obj3 in dataTable2.Rows)
									{
										DataRow dataRow = (DataRow)obj3;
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
											stringBuilder.Append("<td><div style='text-align: center;' class='SelectImg'></div></td>");
										}
										stringBuilder.Append("</tr>");
										num2++;
									}
								}
							}
							stringBuilder.Append("</table>");
						}
					}
				}
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x00079624 File Offset: 0x00077824
		private void submitSurveyItems(HttpContext context)
		{
			string text = "false";
			string g = context.Request.Form["userId"];
			string text2 = context.Request.Form["surveyId"];
			string text3 = context.Request.Form["subjectcode"];
			string text4 = context.Request.Form["teacherNo"];
			string text5 = context.Request.Form["_value"];
			string text6 = context.Request.Form["_itemId"];
			if (!string.IsNullOrEmpty(text2))
			{
				this.model_Survey = this.bll_Surver.GetModel(new Guid(text2));
				if (this.model_Survey != null)
				{
					if (this.bllSurvey_detail.GetList(string.Concat(new object[]
					{
						"SurveyId='",
						text2,
						"' and TeacherUserId='",
						new ECB.API.BLL.UserInfos().GetModelByUserNo(text4).UserID,
						"' and UserId='",
						new Guid(g),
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
						ECB.API.Model.JC_StudentInfos model = new ECB.API.BLL.JC_StudentInfos().GetModel(new Guid(g));
						if ((text3 == string.Empty && new ECB.API.BLL.JC_ClassInfos().GetRecordCount(string.Concat(new object[]
						{
							"TeacherNo='",
							text4,
							"'AND ID='",
							model.ClassID,
							"'"
						})) > 0) || (text3 != string.Empty && new ECB.API.BLL.JC_Subjects().GetRecordCount(string.Concat(new object[]
						{
							"SubjectCode='",
							text3,
							"'AND TeacherNo='",
							text4,
							"'AND ClassID='",
							model.ClassID,
							"'  AND  StatusCode=1"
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
							DataTable dataTable = this.bllSuverItem.GetList(" Id IN (SELECT SelectItemId FROM dbo.jspj_survey_selectItems WHERE ID ='" + this.model_Survey.Id + "')  Order By OrderId").Tables[0];
							num2 = dataTable.Rows.Count;
							DataTable dataTable2 = new ECB.API.BLL.jspj_model_level().GetList("ModelId='" + this.model_Survey.ModelId + "' Order By SortId").Tables[0];
							int num3 = 0;
							foreach (object obj in dataTable.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								this.model_Survey = this.bll_Surver.GetModel(new Guid(text2));
								if (this.model_Survey != null)
								{
									this.model_Survey_detail.SurveyId = this.model_Survey.Id;
									this.model_Survey_detail.ItemId = new Guid(array2[num3]);
									this.model_Survey_detail.LevelId = new Guid(dataTable2.Rows[Convert.ToInt32(array[num3])]["Id"].ToString());
									this.model_Survey_detail.Score = Convert.ToInt32(dataTable2.Rows[Convert.ToInt32(array[num3])]["Score"].ToString());
									this.model_Survey_detail.InfoText = null;
									this.model_Survey_detail.CreateDate = DateTime.Now;
									this.model_Survey_detail.SchoolColumnId = this.model_Survey.SchoolColumnId;
									this.model_Survey_detail.SchoolColumnPath = this.model_Survey.SchoolColumnPath;
									this.model_Survey_detail.UserId = model.ID;
									this.model_Survey_detail.GradeId = model.GradeID;
									this.model_Survey_detail.ClassId = model.ClassID;
									this.model_Survey_detail.SubjectCode = text3;
									this.model_Survey_detail.TeacherUserId = new ECB.API.BLL.UserInfos().GetModelByUserNo(text4).UserID;
									if (this.bllSurvey_detail.Add(this.model_Survey_detail))
									{
										num++;
									}
									num3++;
								}
							}
						}
						if (num > 0 && num2 == num)
						{
							text = "提交成功!";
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

		// Token: 0x060004FB RID: 1275 RVA: 0x00079B90 File Offset: 0x00077D90
		public void getHighchartData(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Surver surver = new Surver();
			List<string> list = new List<string>();
			List<int> list2 = new List<int>();
			StringBuilder stringBuilder = new StringBuilder("[");
			StringBuilder stringBuilder2 = new StringBuilder("[");
			string text = context.Request.QueryString["surveyId"];
			string text2 = context.Request.QueryString["classId"];
			string text3 = context.Request.QueryString["userId"];
			string text4 = context.Request.QueryString["subjectCode"];
			string text5 = context.Request.QueryString["color"];
			Guid guid;
			if (!string.IsNullOrEmpty(text2) && Guid.TryParse(text2, out guid))
			{
				this.model_ClassInfos = this.bll_ClassInfos.GetModel(guid);
				if (this.model_ClassInfos != null)
				{
					Guid id;
					if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id))
					{
						this.model_Survey = this.bll_Surver.GetModel(id);
						if (this.model_Survey != null)
						{
							if (this.model_Survey.IsOpen)
							{
								Guid guid2;
								if (!string.IsNullOrEmpty(text3) && Guid.TryParse(text3, out guid2))
								{
									if (this.bllSurvey_detail.GetRecordCount(string.Concat(new object[]
									{
										"TeacherUserId='",
										guid2,
										"'and jspj_survey_detail.ClassId='",
										guid,
										"'and SurveyId='",
										this.model_Survey.Id,
										"'"
									})) > 0)
									{
										DataTable dataTable = new ECB.API.BLL.jspj_model_level().GetList("ModelId='" + this.model_Survey.ModelId + "'  ORDER  BY Score DESC").Tables[0];
										if (dataTable.Rows.Count > 0)
										{
											int recordCount = new ECB.API.BLL.jspj_survey_items().GetRecordCount("Id IN ( SELECT  SelectItemId FROM dbo.jspj_survey_selectItems WHERE  ID='" + this.model_Survey.Id + "')");
											int num = recordCount * Convert.ToInt32(dataTable.Rows[0]["Score"].ToString());
											string[] array = text5.Split(new char[]
											{
												'|'
											});
											list.Clear();
											list2.Clear();
											list.Add("优秀");
											list.Add("良好");
											list.Add("合格");
											list.Add("不合格");
											list2.Add(Convert.ToInt32((double)num * 0.9));
											list2.Add(Convert.ToInt32((double)num * 0.8));
											list2.Add(Convert.ToInt32((double)num * 0.6));
											DataTable dataTable2 = this.bllSurvey_detail.GetList("SUM(Score) _count,SurveyId,UserId,TeacherUserId,SubjectCode,ClassId", " jspj_survey_detail ", string.Concat(new object[]
											{
												" TeacherUserId='",
												guid2,
												"'and ClassId='",
												guid,
												"' and SurveyId='",
												this.model_Survey.Id,
												"'AND SubjectCode='",
												text4,
												"' GROUP BY SurveyId,UserId,TeacherUserId,SubjectCode,ClassId"
											})).Tables[0];
											DataTable dataTable3 = this.bllSurvey_detail.GetList("SUM(Score) _count,SurveyId,UserId,TeacherUserId,SubjectCode", " jspj_survey_detail ", string.Concat(new object[]
											{
												" TeacherUserId='",
												guid2,
												"' and SurveyId='",
												this.model_Survey.Id,
												"'AND SubjectCode='",
												text4,
												"' GROUP BY SurveyId,UserId,TeacherUserId,SubjectCode"
											})).Tables[0];
											for (int i = 0; i < list.Count; i++)
											{
												int num2;
												int num3;
												if (i == 0)
												{
													num2 = dataTable2.Select("_count>=" + Convert.ToInt32((double)num * 0.9)).Length;
													num3 = dataTable3.Select("_count>=" + Convert.ToInt32((double)num * 0.9)).Length;
												}
												else if (i == list.Count - 1)
												{
													num2 = dataTable2.Select("_count<" + Convert.ToInt32((double)num * 0.6)).Length;
													num3 = dataTable3.Select("_count<" + Convert.ToInt32((double)num * 0.6)).Length;
												}
												else
												{
													num2 = dataTable2.Select(string.Concat(new object[]
													{
														" _count<",
														list2[i - 1],
														" and _count>=",
														list2[i]
													})).Length;
													num3 = dataTable3.Select(string.Concat(new object[]
													{
														" _count<",
														list2[i - 1],
														" and _count>=",
														list2[i]
													})).Length;
												}
												stringBuilder.Append(string.Concat(new object[]
												{
													"{\"name\":\"",
													list[i],
													"\",\"y\":",
													num2,
													",\"color\":\"",
													array[i],
													"\"},"
												}));
												stringBuilder2.Append(string.Concat(new object[]
												{
													"{\"name\":\"",
													list[i],
													"\",\"y\":",
													num3,
													",\"color\":\"",
													array[i],
													"\"},"
												}));
											}
											stringBuilder.Remove(stringBuilder.Length - 1, 1);
											stringBuilder2.Remove(stringBuilder2.Length - 1, 1);
											stringBuilder.Append("]");
											stringBuilder2.Append("]");
											surver.strTitle = this.model_ClassInfos.ClassName + "统计图";
											surver.strTotalTitle = "全年级总评统计图";
											surver.sbClassData = stringBuilder.ToString();
											surver.sbData = stringBuilder2.ToString();
											actionResult.data = surver;
											actionResult.code = true;
										}
									}
									else
									{
										actionResult.msg = "暂无满意度！";
										actionResult.code = false;
									}
								}
								else
								{
									actionResult.msg = "暂未开放，无法查看。";
									actionResult.code = false;
								}
							}
						}
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0400028C RID: 652
		private ECB.API.BLL.aspnet_Membership bll_Membership = new ECB.API.BLL.aspnet_Membership();

		// Token: 0x0400028D RID: 653
		private ECB.API.Model.aspnet_Membership model_Membership = new ECB.API.Model.aspnet_Membership();

		// Token: 0x0400028E RID: 654
		private Interface bllInterface = new Interface();

		// Token: 0x0400028F RID: 655
		private ECB.API.BLL.jspj_survey_items bllSuverItem = new ECB.API.BLL.jspj_survey_items();

		// Token: 0x04000290 RID: 656
		private ECB.API.BLL.jspj_survey_detail bllSurvey_detail = new ECB.API.BLL.jspj_survey_detail();

		// Token: 0x04000291 RID: 657
		private ECB.API.Model.jspj_survey_detail model_Survey_detail = new ECB.API.Model.jspj_survey_detail();

		// Token: 0x04000292 RID: 658
		private ECB.API.Model.jspj_survey model_Survey = new ECB.API.Model.jspj_survey();

		// Token: 0x04000293 RID: 659
		private ECB.API.BLL.jspj_survey bll_Surver = new ECB.API.BLL.jspj_survey();

		// Token: 0x04000294 RID: 660
		private ECB.API.BLL.JC_StudentInfos bllStudent = new ECB.API.BLL.JC_StudentInfos();

		// Token: 0x04000295 RID: 661
		private ECB.API.Model.JC_StudentInfos modelStudent = new ECB.API.Model.JC_StudentInfos();

		// Token: 0x04000296 RID: 662
		private ECB.API.BLL.UserInfos bll_User = new ECB.API.BLL.UserInfos();

		// Token: 0x04000297 RID: 663
		private ECB.API.Model.UserInfos model_User = new ECB.API.Model.UserInfos();

		// Token: 0x04000298 RID: 664
		private ECB.API.BLL.JC_ClassInfos bll_ClassInfos = new ECB.API.BLL.JC_ClassInfos();

		// Token: 0x04000299 RID: 665
		private ECB.API.Model.JC_ClassInfos model_ClassInfos = new ECB.API.Model.JC_ClassInfos();
	}
}
