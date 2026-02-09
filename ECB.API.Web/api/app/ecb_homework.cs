using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.app
{
	// Token: 0x02000018 RID: 24
	public class ecb_homework : IHttpHandler
	{
		// Token: 0x0600011A RID: 282 RVA: 0x00017464 File Offset: 0x00015664
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = text;
				switch (text2)
				{
				case "GradeInfo":
					this.GradeInfo(context);
					break;
				case "ClassInfo":
					this.ClassInfo(context);
					break;
				case "Submit":
					this.Submit(context);
					break;
				case "HomeWorkInfo":
					this.HomeWorkInfo(context);
					break;
				case "DelHomeWork":
					this.DelHomeWork(context);
					break;
				case "SchoolShow":
					this.SchoolShow(context);
					break;
				case "SubjectsInfo":
					this.SubjectsInfo(context);
					break;
				case "HomeWorkShow":
					this.HomeWorkShow(context);
					break;
				case "HomeWorkNoPost":
					this.HomeWorkNoPost(context);
					break;
				case "HomeWorkStatistics":
					this.HomeWorkStatistics(context);
					break;
				case "HomeWorkStatistics_month":
					this.HomeWorkStatistics_month(context);
					break;
				case "HomeWorksearch":
					this.HomeWorksearch(context);
					break;
				case "GetClassByStudent":
					this.GetClassByStudent(context);
					break;
				case "HomeWorkpeople":
					this.HomeWorkpeople(context);
					break;
				case "AssignHomeWorkpeople":
					this.AssignHomeWorkpeople(context);
					break;
				case "GetHomeWorkList":
					this.GetHomeWorkList(context);
					break;
				case "GetClassStu":
					this.GetClassStu(context);
					break;
				case "Save":
					this.Save(context);
					break;
				}
			}
		}

		// Token: 0x0600011B RID: 283 RVA: 0x000176C8 File Offset: 0x000158C8
		private void Save(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.Form["SubmitData"];
			string text2 = context.Request.Form["ClassId"];
			string text3 = context.Request.Form["UserId"];
			string text4 = context.Request.Form["Pictures"];
			string contents = context.Request.Form["Content"];
			string text5 = context.Request.Form["SubjectCode"];
			string text6 = context.Request.Form["Id"];
			string text7 = context.Request.Form["StudentIds[]"];
			if (!string.IsNullOrEmpty(text3))
			{
				ECB.API.BLL.BM_Areas bm_Areas = new ECB.API.BLL.BM_Areas();
				ECB.API.BLL.aspnet_Membership aspnet_Membership = new ECB.API.BLL.aspnet_Membership();
				ECB.API.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(text3));
				if (model != null)
				{
					ECB.API.Model.BM_Areas model2 = bm_Areas.GetModel(model.ColumnID);
					if (text == "请选择")
					{
						text = DateTime.Now.AddDays(1.0).ToString("yyyy-MM-dd") + " 09:00:00.000";
					}
					ECB.API.Model.UserInfos userModel = this.bll_UserInfos.GetUserModel(new Guid(text3));
					ECB.API.Model.JC_Homeworks jc_Homeworks = new ECB.API.Model.JC_Homeworks();
					jc_Homeworks.SchoolColumnID = new int?(userModel.ColumnId);
					jc_Homeworks.SchoolColumnPath = userModel.ColumnPath;
					jc_Homeworks.Contents = contents;
					jc_Homeworks.NoteDate = new DateTime?(DateTime.Now);
					jc_Homeworks.UserID = new Guid(text3);
					jc_Homeworks.FinishDate = new DateTime?(DateTime.Parse(text));
					if (text4 != "" && text4 != null)
					{
						jc_Homeworks.Pictures = text4;
					}
					else
					{
						jc_Homeworks.Pictures = null;
					}
					if (text6 == "" || text6 == null)
					{
						jc_Homeworks.GradeID = new Guid(this.bll_ClassInfos.GetClassList(" 1=1 and b.ID='" + text2 + "' ").Tables[0].Rows[0]["GradeId"].ToString());
						jc_Homeworks.ClassID = new Guid(text2);
						jc_Homeworks.TermID = this.bll_GradeInfos.GetModel(jc_Homeworks.GradeID).TermID;
						jc_Homeworks.SubjectCode = text5;
						jc_Homeworks.SchoolYear = this.bll_GradeInfos.GetModel(jc_Homeworks.GradeID).SchoolYear;
						jc_Homeworks.ID = Guid.NewGuid();
						actionResult.code = true;
						if (!this.bll_Homeworks.Add(jc_Homeworks))
						{
							actionResult.code = false;
							actionResult.msg = "保存失败！";
						}
						else
						{
							if (!string.IsNullOrEmpty(text7))
							{
								ECB.API.Model.JC_Homework_NoPost jc_Homework_NoPost = new ECB.API.Model.JC_Homework_NoPost();
								jc_Homework_NoPost.ClassId = jc_Homeworks.ClassID;
								jc_Homework_NoPost.ColumnId = int.Parse(jc_Homeworks.SchoolColumnID.ToString());
								jc_Homework_NoPost.ColumnPath = jc_Homeworks.SchoolColumnPath;
								jc_Homework_NoPost.CreateTime = DateTime.Now;
								jc_Homework_NoPost.GradeId = jc_Homeworks.GradeID;
								jc_Homework_NoPost.HomeworkID = jc_Homeworks.ID;
								foreach (string text8 in text7.Split(new char[]
								{
									','
								}))
								{
									if (text8 != "")
									{
										jc_Homework_NoPost.UserID = new Guid(text8);
										jc_Homework_NoPost.ID = Guid.NewGuid();
										new ECB.API.BLL.JC_Homework_NoPost().Add(jc_Homework_NoPost);
									}
								}
							}
							actionResult.code = true;
							actionResult.msg = "保存成功！";
						}
					}
					else
					{
						ECB.API.Model.JC_Homeworks model3 = this.bll_Homeworks.GetModel(new Guid(text6));
						jc_Homeworks.ID = model3.ID;
						jc_Homeworks.ClassID = ((text2 == "") ? model3.ClassID : new Guid(text2));
						jc_Homeworks.SubjectCode = ((text5 == "") ? model3.SubjectCode : text5);
						jc_Homeworks.GradeID = new Guid(this.bll_ClassInfos.GetClassList(" 1=1 and b.ID='" + jc_Homeworks.ClassID.ToString() + "' ").Tables[0].Rows[0]["GradeId"].ToString());
						jc_Homeworks.TermID = this.bll_GradeInfos.GetModel(jc_Homeworks.GradeID).TermID;
						jc_Homeworks.SchoolYear = this.bll_GradeInfos.GetModel(jc_Homeworks.GradeID).SchoolYear;
						actionResult.code = true;
						if (!this.bll_Homeworks.Update(jc_Homeworks))
						{
							actionResult.code = false;
							actionResult.msg = "保存失败！";
						}
						else
						{
							if (!string.IsNullOrEmpty(text7))
							{
								new ECB.API.BLL.JC_Homework_NoPost().Delete(jc_Homeworks.ID);
								ECB.API.Model.JC_Homework_NoPost jc_Homework_NoPost = new ECB.API.Model.JC_Homework_NoPost();
								jc_Homework_NoPost.ClassId = jc_Homeworks.ClassID;
								jc_Homework_NoPost.ColumnId = int.Parse(jc_Homeworks.SchoolColumnID.ToString());
								jc_Homework_NoPost.ColumnPath = jc_Homeworks.SchoolColumnPath;
								jc_Homework_NoPost.CreateTime = DateTime.Now;
								jc_Homework_NoPost.GradeId = jc_Homeworks.GradeID;
								jc_Homework_NoPost.HomeworkID = jc_Homeworks.ID;
								foreach (string text8 in text7.Split(new char[]
								{
									','
								}))
								{
									if (text8 != "")
									{
										jc_Homework_NoPost.UserID = new Guid(text8);
										jc_Homework_NoPost.ID = Guid.NewGuid();
										new ECB.API.BLL.JC_Homework_NoPost().Add(jc_Homework_NoPost);
									}
								}
							}
							actionResult.code = true;
							actionResult.msg = "保存成功！";
						}
					}
					if (actionResult.code)
					{
						DataTable dataTable = new ECB.API.BLL.JC_FamilyInfos().GetfamilyListByStudentId(string.Concat(new object[]
						{
							" d.StudentId in (select UserID from JC_Homework_NoPost where ClassId='",
							jc_Homeworks.ClassID,
							"' and HomeworkID='",
							jc_Homeworks.ID,
							" and ')"
						})).Tables[0];
						DataTable dataTable2 = new ECB.API.BLL.JC_Subjects().GetList(string.Concat(new object[]
						{
							"ClassID='",
							jc_Homeworks.ClassID,
							"' and SubjectCode=",
							text5,
							" and StatusCode =1 "
						})).Tables[0];
						DataTable dataTable3 = new ECB.API.BLL.Site_Dictionary().GetList("DictTypeId=28 and DictValue=" + text5).Tables[0];
						DataTable dataTable4 = new ECB.API.BLL.JC_Homework_NoPost().GetList(string.Concat(new object[]
						{
							"ClassId='",
							jc_Homeworks.ClassID,
							"' and HomeworkID='",
							jc_Homeworks.ID,
							"'"
						})).Tables[0];
						if (dataTable.Rows.Count > 0 && dataTable2.Rows.Count > 0 && dataTable4.Rows.Count > 0)
						{
							string text9 = string.Concat(new object[]
							{
								"{\"content\":\"",
								userModel.TName,
								"发布了",
								dataTable3.Rows[0]["DictText"].ToString(),
								"作业。\",\"url\":\"/htmls/app-list/homework_family_view.html?id=",
								jc_Homeworks.ID,
								"\",\"pcUrl\":\"\"}"
							});
							ECB.API.Model.xy_app_msg xy_app_msg = new ECB.API.Model.xy_app_msg();
							xy_app_msg.id = Guid.NewGuid();
							xy_app_msg.cateId = "03";
							xy_app_msg.catePath = "03";
							xy_app_msg.businessId = jc_Homeworks.ID.ToString();
							xy_app_msg.send_time = new DateTime?(DateTime.Now);
							xy_app_msg.send_userId = jc_Homeworks.UserID;
							xy_app_msg.msg_type = new int?(2);
							xy_app_msg.receive_type = new int?(3);
							xy_app_msg.receive_num = new int?(dataTable.Rows.Count + dataTable2.Rows.Count);
							xy_app_msg.msg_title = dataTable3.Rows[0]["DictText"].ToString() + "作业";
							xy_app_msg.msg_content = "作业未交";
							new ECB.API.BLL.xy_app_msg().Add(xy_app_msg);
							ECB.API.Model.xy_app_msg_receive xy_app_msg_receive = new ECB.API.Model.xy_app_msg_receive();
							xy_app_msg_receive.msgId = xy_app_msg.id;
							xy_app_msg_receive.cateId = xy_app_msg.cateId;
							xy_app_msg_receive.catePath = xy_app_msg.catePath;
							xy_app_msg_receive.msg_title = dataTable3.Rows[0]["DictText"].ToString() + "作业";
							xy_app_msg_receive.send_time = xy_app_msg.send_time;
							if (dataTable != null && dataTable.Rows.Count > 0)
							{
								foreach (object obj in dataTable.Rows)
								{
									DataRow dataRow = (DataRow)obj;
									if (dataRow["FamilyId"].ToString() != "")
									{
										xy_app_msg_receive.msg_content = string.Concat(new object[]
										{
											"{\"content\":\"",
											dataRow["StudentName"],
											"的",
											dataTable3.Rows[0]["DictText"].ToString(),
											"作业没有交，请知晓！\",\"url\":\"/htmls/app-list/homework_family_view.html?id=",
											jc_Homeworks.ID,
											"\",\"pcUrl\":\"\"}"
										});
										xy_app_msg_receive.userId = new Guid(dataRow["UserId"].ToString());
										new ECB.API.BLL.xy_app_msg_receive().Add(xy_app_msg_receive);
									}
								}
							}
							foreach (object obj2 in dataTable2.Rows)
							{
								DataRow dataRow2 = (DataRow)obj2;
								xy_app_msg_receive.msg_content = string.Concat(new object[]
								{
									"{\"content\":\"",
									jc_Homeworks.FinishDate,
									"发布的作业有",
									dataTable4.Rows.Count,
									"人没有交，请知晓！\",\"url\":\"/htmls/app-list/homework_detail.html?id=",
									jc_Homeworks.ID,
									"&classId=",
									jc_Homeworks.ClassID,
									"\",\"pcUrl\":\"\"}"
								});
								DataTable dataTable5 = new ECB.API.BLL.aspnet_Membership().GetList("TeacherNo ='" + dataRow2["TeacherNo"].ToString() + "'").Tables[0];
								xy_app_msg_receive.userId = new Guid(dataTable5.Rows[0]["UserId"].ToString());
								if (xy_app_msg_receive.userId.ToString().ToLower() != text3.ToLower())
								{
									new ECB.API.BLL.xy_app_msg_receive().Add(xy_app_msg_receive);
								}
							}
						}
					}
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "权限不足";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "用户身份失效，请重新登录";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00018408 File Offset: 0x00016608
		private void GetClassStu(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.Form["classid"];
			string text2 = context.Request.Form["HomeworkID"];
			string text3 = "";
			if (!string.IsNullOrEmpty(text))
			{
				DataSet listByClass = new ECB.API.BLL.JC_StudentInfos().GetListByClass(new Guid(text));
				if (listByClass != null && listByClass.Tables.Count > 0 && listByClass.Tables[0].Rows.Count > 0)
				{
					listByClass.Tables[0].Columns.Add("postStautus");
					if (!string.IsNullOrEmpty(text2))
					{
						foreach (object obj in listByClass.Tables[0].Rows)
						{
							DataRow dataRow = (DataRow)obj;
							dataRow["postStautus"] = new ECB.API.BLL.JC_Homework_NoPost().GetPostStatus(new Guid(dataRow["ID"].ToString()), new Guid(text2));
							if (dataRow["postStautus"].ToString() == "1")
							{
								text3 = text3 + dataRow["ID"].ToString().ToLower() + ",";
							}
						}
					}
					text3 = text3.TrimEnd(new char[]
					{
						','
					});
					DataView dataView = new DataView();
					dataView.Table = listByClass.Tables[0];
					dataView.Sort = "postStautus desc";
					actionResult.code = true;
					actionResult.data = dataView.ToTable();
					actionResult.obj = text3;
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "未获取到班级信息";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "用户身份失效，请重新登录";
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00018698 File Offset: 0x00016898
		private void GetHomeWorkList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["RoleLevel"];
			string teacherNo = context.Request.QueryString["UserName"];
			string text2 = context.Request.QueryString["SchoolColumnId"];
			string strWhere = string.Empty;
			string teachClassIds = new ECB.API.BLL.JC_Subjects().GetTeachClassIds(int.Parse(text2), teacherNo, "");
			ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(int.Parse(text2));
			if (!string.IsNullOrEmpty(context.Request.QueryString["where"]))
			{
				DataTable data_where = JsonHelper.JsonToDataTable(context.Request.QueryString["where"]);
				if (text.Contains(4.ToString()))
				{
					strWhere = this.strWhere(data_where, "", curTerm.ID);
				}
				else
				{
					strWhere = this.strWhere(data_where, teachClassIds, Guid.Empty);
				}
			}
			else if (text.Contains(4.ToString()))
			{
				strWhere = string.Concat(new object[]
				{
					" d.DictTypeId = 28 and SchoolColumnID = ",
					text2,
					" and a.TermID='",
					curTerm.ID,
					"'"
				});
			}
			else
			{
				strWhere = " d.DictTypeId = 28 AND a.ClassID IN (" + teachClassIds + ") ";
			}
			string orderField = "a.FinishDate DESC ";
			int pageSize = int.Parse(context.Request.QueryString["PageSize"]);
			int pageIndex = int.Parse(context.Request.QueryString["PageIndex"]);
			DataTable dataTable = GetRecordByPageOrder.GetList("JC_Homeworks a LEFT JOIN JC_ClassInfos c ON a.ClassID = c.ID LEFT JOIN Site_Dictionary d on d.DictValue = a.SubjectCode", pageSize, pageIndex, "a.*,c.ClassName,d.DictText", strWhere, orderField, null).Tables[0];
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				ECB.API.BLL.JC_StudentInfos jc_StudentInfos = new ECB.API.BLL.JC_StudentInfos();
				ECB.API.BLL.JC_Homework_NoPost jc_Homework_NoPost = new ECB.API.BLL.JC_Homework_NoPost();
				dataTable.Columns.Add("StudentCount");
				dataTable.Columns.Add("NoPostCount");
				dataTable.Columns.Add("Photo");
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					dataRow["StudentCount"] = jc_StudentInfos.GetRecordCount("ClassID='" + new Guid(dataRow["ClassID"].ToString()) + "'").ToString();
					dataRow["NoPostCount"] = jc_Homework_NoPost.GetRecordCount("HomeworkID = '" + new Guid(dataRow["ID"].ToString()) + "'").ToString();
					dataRow["Photo"] = jc_Homework_NoPost.GetSubjectphoto(new Guid(dataRow["ClassID"].ToString()), dataRow["SubjectCode"].ToString()).ToString();
				}
				actionResult.code = true;
				actionResult.data = dataTable;
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "未获取到数据";
			}
			actionResult.maxLenght = GetRecordByPageOrder.GetCount("JC_Homeworks a LEFT JOIN JC_ClassInfos c ON a.ClassID = c.ID LEFT JOIN Site_Dictionary d on d.DictValue = a.SubjectCode", strWhere, null);
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00018A94 File Offset: 0x00016C94
		private string strWhere(DataTable data_where, string classids, Guid termId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (classids != "")
			{
				stringBuilder.Append(" d.DictTypeId = 28 AND a.ClassID IN (" + classids + ")");
			}
			else
			{
				stringBuilder.Append(" d.DictTypeId = 28 and a.TermID='" + termId + "'");
			}
			foreach (object obj in data_where.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (dataRow["ClassId"].ToString() != "")
				{
					stringBuilder.Append(" and a.ClassID='" + dataRow["ClassID"].ToString() + "'");
				}
				if (dataRow["SubjectsId"].ToString() != "")
				{
					stringBuilder.Append(" and a.SubjectCode=" + dataRow["SubjectsId"].ToString());
				}
				if (dataRow["StartDate"].ToString() != "请选择")
				{
					stringBuilder.Append(" and a.FinishDate >= '" + DateTime.Parse(dataRow["StartDate"].ToString()) + "'");
				}
				if (dataRow["EndDate"].ToString() != "请选择")
				{
					stringBuilder.Append(" and a.FinishDate < '" + DateTime.Parse(dataRow["EndDate"].ToString()).AddDays(1.0) + "'");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00018CAC File Offset: 0x00016EAC
		private void GradeInfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.Form["TermId"];
			string text2 = context.Request.Form["UserName"];
			string a = context.Request.Form["IsSchoolAdmin"];
			string schoolId = context.Request.Form["columnId"];
			if (!string.IsNullOrEmpty(text) || !string.IsNullOrEmpty(text2))
			{
				DataTable dataTable = new DataTable();
				if (a == "true")
				{
					dataTable = this.bll_GradeInfos.GetGradeBySchoolId(schoolId).Tables[0];
				}
				else
				{
					dataTable = this.bll_ClassInfos.GetGradeList(text, text2).Tables[0];
				}
				if (dataTable.Rows.Count > 0)
				{
					actionResult.data = dataTable;
					actionResult.code = true;
				}
				else
				{
					actionResult.code = false;
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "参数有误！";
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00018E18 File Offset: 0x00017018
		private void ClassInfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.Form["columnId"];
			string teacherNo = context.Request.Form["UserName"];
			string a = context.Request.Form["IsSchoolAdmin"];
			int schoolColumnId;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out schoolColumnId))
			{
				DataTable dataTable = new DataTable();
				if (a == "true")
				{
					dataTable = this.bll_FunctionSubject.getClassInfo("", schoolColumnId, "").Tables[0];
				}
				else
				{
					dataTable = this.bll_FunctionSubject.getClassInfo(teacherNo, schoolColumnId, "").Tables[0];
				}
				if (dataTable.Rows.Count > 0)
				{
					actionResult.data = dataTable;
					actionResult.code = true;
				}
				else
				{
					actionResult.code = false;
				}
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00018F68 File Offset: 0x00017168
		private void Submit(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.Form["SubmitData"];
			string text2 = context.Request.Form["ClassId"];
			string text3 = context.Request.Form["UserId"];
			string text4 = context.Request.Form["Pictures"];
			string contents = context.Request.Form["Content"];
			string text5 = context.Request.Form["SubjectCode"];
			string text6 = context.Request.Form["Id"];
			string text7 = "";
			string[] array = new string[context.Request.Files.Count];
			if (!string.IsNullOrEmpty(text3))
			{
				ECB.API.BLL.BM_Areas bm_Areas = new ECB.API.BLL.BM_Areas();
				ECB.API.BLL.aspnet_Membership aspnet_Membership = new ECB.API.BLL.aspnet_Membership();
				ECB.API.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(text3));
				if (model != null)
				{
					ECB.API.Model.BM_Areas model2 = bm_Areas.GetModel(model.ColumnID);
					if (text == "请选择")
					{
						text = DateTime.Now.AddDays(1.0).ToString("yyyy-MM-dd") + " 09:00:00.000";
					}
					ECB.API.Model.UserInfos userModel = this.bll_UserInfos.GetUserModel(new Guid(text3));
					ECB.API.Model.JC_Homeworks jc_Homeworks = new ECB.API.Model.JC_Homeworks();
					jc_Homeworks.SchoolColumnID = new int?(userModel.ColumnId);
					jc_Homeworks.SchoolColumnPath = userModel.ColumnPath;
					jc_Homeworks.Contents = contents;
					jc_Homeworks.NoteDate = new DateTime?(DateTime.Now);
					jc_Homeworks.UserID = new Guid(text3);
					jc_Homeworks.FinishDate = new DateTime?(DateTime.Parse(text));
					if (context.Request.Files.Count > 0)
					{
						string arg = string.Format("/userfiles/{0}/{1}/{2}/{3}/{4}/", new object[]
						{
							CodeTable.FileType.images,
							userModel.ColumnId,
							userModel.UserID,
							DateTime.Now.ToString("yyyy"),
							DateTime.Now.ToString("MM")
						});
						string text8 = string.Format("{0}{1}", ConfigHelper.GetConfigString("UPLOADROOT"), arg);
						for (int i = 0; i < context.Request.Files.Count; i++)
						{
							HttpPostedFile httpPostedFile = context.Request.Files[i];
							if (httpPostedFile != null)
							{
								if (!Directory.Exists(text8))
								{
									Directory.CreateDirectory(text8);
								}
								array[i] = text7;
								httpPostedFile.SaveAs(text8 + httpPostedFile.FileName);
								text7 = text7 + (text8 + httpPostedFile.FileName).Replace(ConfigHelper.GetConfigString("UPLOADROOT"), "") + "|";
							}
						}
						text7 = text7.Substring(0, text7.Length - 1);
						if (text4 != "" && text4 != null)
						{
							jc_Homeworks.Pictures = text4 + "|" + text7;
						}
						else
						{
							jc_Homeworks.Pictures = text7;
						}
					}
					else if (text4 != "" && text4 != null)
					{
						jc_Homeworks.Pictures = text4;
					}
					else
					{
						jc_Homeworks.Pictures = null;
					}
					if (text6 == "" || text6 == null)
					{
						jc_Homeworks.GradeID = new Guid(this.bll_ClassInfos.GetClassList(" 1=1 and b.ID='" + text2 + "' ").Tables[0].Rows[0]["GradeId"].ToString());
						jc_Homeworks.ClassID = new Guid(text2);
						jc_Homeworks.TermID = this.bll_GradeInfos.GetModel(jc_Homeworks.GradeID).TermID;
						jc_Homeworks.SubjectCode = text5;
						jc_Homeworks.SchoolYear = this.bll_GradeInfos.GetModel(jc_Homeworks.GradeID).SchoolYear;
						jc_Homeworks.ID = Guid.NewGuid();
						actionResult.code = true;
						if (!this.bll_Homeworks.Add(jc_Homeworks))
						{
							actionResult.code = false;
							actionResult.msg = "作业发布失败！";
						}
						else
						{
							actionResult.code = true;
							actionResult.msg = "作业发布成功！";
						}
					}
					else
					{
						ECB.API.Model.JC_Homeworks model3 = this.bll_Homeworks.GetModel(new Guid(text6));
						jc_Homeworks.ID = model3.ID;
						jc_Homeworks.ClassID = ((text2 == "") ? model3.ClassID : new Guid(text2));
						jc_Homeworks.SubjectCode = ((text5 == "") ? model3.SubjectCode : text5);
						jc_Homeworks.GradeID = new Guid(this.bll_ClassInfos.GetClassList(" 1=1 and b.ID='" + jc_Homeworks.ClassID.ToString() + "' ").Tables[0].Rows[0]["GradeId"].ToString());
						jc_Homeworks.TermID = this.bll_GradeInfos.GetModel(jc_Homeworks.GradeID).TermID;
						jc_Homeworks.SchoolYear = this.bll_GradeInfos.GetModel(jc_Homeworks.GradeID).SchoolYear;
						actionResult.code = true;
						if (!this.bll_Homeworks.Update(jc_Homeworks))
						{
							actionResult.code = false;
							actionResult.msg = "作业修改失败！";
						}
						else
						{
							actionResult.code = true;
							actionResult.msg = "作业修改成功！";
						}
					}
					if (actionResult.code)
					{
						DataTable dataTable = new ECB.API.BLL.JC_StudentInfos().GetList("ClassID='" + jc_Homeworks.ClassID + "'").Tables[0];
						DataTable dataTable2 = new ECB.API.BLL.JC_FamilyInfos().GetListByStudentId(" d.StudentId in (select ID from JC_StudentInfos where ClassID='" + jc_Homeworks.ClassID + "')").Tables[0];
						DataTable dataTable3 = new ECB.API.BLL.Site_Dictionary().GetList("DictTypeId=28 and DictValue=" + text5).Tables[0];
						if (dataTable.Rows.Count > 0 && dataTable2.Rows.Count > 0 && dataTable3.Rows.Count > 0)
						{
							string msg_content = string.Concat(new object[]
							{
								"{\"content\":\"",
								userModel.TName,
								"发布了",
								dataTable3.Rows[0]["DictText"].ToString(),
								"作业。\",\"url\":\"/htmls/app-list/homework_family_view.html?id=",
								jc_Homeworks.ID,
								"\",\"pcUrl\":\"\"}"
							});
							ECB.API.Model.xy_app_msg xy_app_msg = new ECB.API.Model.xy_app_msg();
							xy_app_msg.id = Guid.NewGuid();
							xy_app_msg.cateId = "03";
							xy_app_msg.catePath = "03";
							xy_app_msg.businessId = jc_Homeworks.ID.ToString();
							xy_app_msg.send_time = new DateTime?(DateTime.Now);
							xy_app_msg.send_userId = jc_Homeworks.UserID;
							xy_app_msg.msg_type = new int?(2);
							xy_app_msg.receive_type = new int?(3);
							xy_app_msg.receive_num = new int?(dataTable2.Rows.Count);
							xy_app_msg.msg_title = dataTable3.Rows[0]["DictText"].ToString() + "作业";
							xy_app_msg.msg_content = msg_content;
							new ECB.API.BLL.xy_app_msg().Add(xy_app_msg);
							ECB.API.Model.xy_app_msg_receive xy_app_msg_receive = new ECB.API.Model.xy_app_msg_receive();
							xy_app_msg_receive.msgId = xy_app_msg.id;
							xy_app_msg_receive.cateId = xy_app_msg.cateId;
							xy_app_msg_receive.catePath = xy_app_msg.catePath;
							xy_app_msg_receive.msg_title = dataTable3.Rows[0]["DictText"].ToString() + "作业";
							xy_app_msg_receive.msg_content = msg_content;
							xy_app_msg_receive.send_time = xy_app_msg.send_time;
							if (dataTable2 != null && dataTable2.Rows.Count > 0)
							{
								foreach (object obj in dataTable2.Rows)
								{
									DataRow dataRow = (DataRow)obj;
									xy_app_msg_receive.userId = new Guid(dataRow["UserId"].ToString());
									new ECB.API.BLL.xy_app_msg_receive().Add(xy_app_msg_receive);
								}
							}
						}
					}
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "权限不足";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "用户身份失效，请重新登录";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00019940 File Offset: 0x00017B40
		private void HomeWorkInfo(HttpContext context)
		{
			int num = 10;
			int pageIndex = 1;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["pageSize"];
			string text2 = context.Request.QueryString["page"];
			string text3 = context.Request.QueryString["ClassId"];
			string arg = context.Request.QueryString["userId"];
			string text4 = context.Request.QueryString["studentid"];
			if (!string.IsNullOrEmpty(text) && text != "0")
			{
				int.TryParse(text, out num);
			}
			if (!string.IsNullOrEmpty(text2) && text2 != "0")
			{
				int.TryParse(text2, out pageIndex);
			}
			string showField = "a.*,b.*,c.Photo,d.ClassName";
			string text5 = "JC_Homeworks a left join Site_Dictionary b on b.DictTypeId='28' and a.SubjectCode=b.DictValue ";
			text5 += "left join aspnet_Membership c on a.UserID=c.UserID left join JC_ClassInfos d on a.ClassID=d.ID ";
			string strWhere;
			if (string.IsNullOrEmpty(text3))
			{
				strWhere = string.Format(" 1=1 and a.UserID='{0}' ", arg);
			}
			else
			{
				strWhere = string.Format(" 1=1 and a.ClassID='{0}' ", text3);
			}
			string orderField = "a.NoteDate desc";
			int count = GetRecordByPageOrder.GetCount(text5, strWhere, null);
			int pageCount = (int)Math.Ceiling((double)count / (double)num);
			DataTable dataTable = GetRecordByPageOrder.GetList(text5, num, pageIndex, showField, strWhere, orderField, null).Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				if (!string.IsNullOrEmpty(text4))
				{
					dataTable.Columns.Add("postStautus");
					ECB.API.BLL.JC_Homework_NoPost jc_Homework_NoPost = new ECB.API.BLL.JC_Homework_NoPost();
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						dataRow["postStautus"] = new ECB.API.BLL.JC_Homework_NoPost().GetPostStatus(new Guid(text4), new Guid(dataRow["ID"].ToString()));
						dataRow["Photo"] = jc_Homework_NoPost.GetSubjectphoto(new Guid(dataRow["ClassID"].ToString()), dataRow["SubjectCode"].ToString()).ToString();
					}
				}
				actionResult.data = dataTable;
				actionResult.pageCount = pageCount;
				actionResult.code = true;
			}
			else
			{
				actionResult.code = false;
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00019C3C File Offset: 0x00017E3C
		private void DelHomeWork(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.Form["id"];
			if (!string.IsNullOrEmpty(text))
			{
				if (this.bll_Homeworks.Delete(new Guid(text)))
				{
					actionResult.code = true;
					actionResult.msg = "删除成功";
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "删除失败";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "获取作业id有误";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00019CE4 File Offset: 0x00017EE4
		private void SchoolShow(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.Form["userId"];
			string a = context.Request.Form["IsSchoolAdmin"];
			string columnId = context.Request.Form["columnId"];
			if (!string.IsNullOrEmpty(text))
			{
				string strWhere = string.Format(" 1=1 and a.UserID='{0}' ", text);
				DataTable dataTable = this.bll_Homeworks.GetSchoolList(strWhere).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					actionResult.data = dataTable;
					actionResult.code = true;
					DataTable dataTable2 = new DataTable();
					if (a == "true")
					{
						dataTable2 = new ECB.API.BLL.JC_ClassInfos().GetGradeClassBySchoolId(new Guid(text), columnId, 1).Tables[0];
					}
					else
					{
						dataTable2 = this.bll_ClassInfos.GetClassList(dataTable.Rows[0]["ID"].ToString(), text, "1").Tables[0];
					}
					if (dataTable2.Rows.Count > 0)
					{
						actionResult.obj = dataTable2;
					}
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "用户身份失效，请重新登录";
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00019E98 File Offset: 0x00018098
		private void SubjectsInfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.Form["UserName"];
			string text2 = context.Request.Form["classid"];
			string a = context.Request.Form["isHeadClass"];
			string a2 = context.Request.Form["IsSchoolAdmin"];
			if (!string.IsNullOrEmpty(text))
			{
				string strWhere = string.Format(" 1=1 and TeacherNo='{0}' and a.ClassID='{1}' ", text, text2);
				if (a == "1" || a2 == "true")
				{
					strWhere = string.Format(" 1=1 and a.ClassID='{0}' ", text2);
				}
				DataTable dataTable = this.bll_ClassInfos.GetSubjectsList(strWhere).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					actionResult.data = dataTable;
					actionResult.code = true;
				}
				else
				{
					actionResult.code = false;
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "用户身份失效，请重新登录";
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x06000126 RID: 294 RVA: 0x0001A004 File Offset: 0x00018204
		private void HomeWorkShow(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			if (!string.IsNullOrEmpty(text))
			{
				DataTable dataTable = this.bll_Homeworks.GetWorkList("a.ID='" + text + "'").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					dataTable.Columns.Add("StudentCount");
					dataTable.Columns.Add("NoPostCount");
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						dataRow["StudentCount"] = new ECB.API.BLL.JC_StudentInfos().GetRecordCount("ClassID='" + new Guid(dataRow["ClassID"].ToString()) + "'").ToString();
						dataRow["NoPostCount"] = new ECB.API.BLL.JC_Homework_NoPost().GetRecordCount("HomeworkID = '" + new Guid(dataRow["ID"].ToString()) + "'").ToString();
					}
					actionResult.code = true;
					actionResult.data = dataTable;
				}
				else
				{
					actionResult.code = false;
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "获取作业id有误";
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x06000127 RID: 295 RVA: 0x0001A208 File Offset: 0x00018408
		private void HomeWorkNoPost(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			string text2 = context.Request.QueryString["classid"];
			string text3 = context.Request.QueryString["StudentId"];
			if (!string.IsNullOrEmpty(text))
			{
				string strWhere;
				if (!string.IsNullOrEmpty(text3))
				{
					strWhere = string.Concat(new string[]
					{
						"a.HomeworkID='",
						text,
						"' and a.ClassId='",
						text2,
						"' and a.UserID='",
						text3,
						"'"
					});
				}
				else
				{
					strWhere = string.Concat(new string[]
					{
						"a.HomeworkID='",
						text,
						"' and a.ClassId='",
						text2,
						"'"
					});
				}
				DataTable dataTable = this.bll_Homeworks.GetWorkNoPostList(strWhere).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					actionResult.data = dataTable;
					actionResult.code = true;
				}
				else
				{
					actionResult.code = false;
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "获取作业id有误";
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x06000128 RID: 296 RVA: 0x0001A3A8 File Offset: 0x000185A8
		private void HomeWorkStatistics(HttpContext context)
		{
			string arg = "1";
			string arg2 = "获取数据成功";
			string arg3 = "1";
			string text = context.Request.QueryString["id"];
			string startDate = context.Request.QueryString["startDate"];
			string endDate = context.Request.QueryString["endDate"];
			string classId = context.Request.QueryString["ClassId"];
			string subjectCode = context.Request.QueryString["SubjectCode"];
			string columnId = context.Request.QueryString["columnId"];
			if (!string.IsNullOrEmpty(text))
			{
				DataTable dataTable = this.bll_Homeworks.GetWorkStatisticsList(text, startDate, endDate, classId, subjectCode, columnId).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					int count = dataTable.Rows.Count;
					string text2 = "[";
					string text3 = "[";
					string text4 = "[";
					string text5 = "[";
					int num = 0;
					for (int i = 0; i < dataTable.Rows.Count; i++)
					{
						text2 = text2 + "\"" + dataTable.Rows[i]["NoteDate"].ToString().Substring(dataTable.Rows[i]["NoteDate"].ToString().IndexOf('-') + 1).Replace("-", "月") + "日\",";
						text3 = text3 + ((int)dataTable.Rows[i]["stuCount"] - (int)dataTable.Rows[i]["NoPostCount"]) + ",";
						text4 = text4 + (int)dataTable.Rows[i]["NoPostCount"] + ",";
						text5 = text5 + "\"" + Math.Round((double)((int)dataTable.Rows[i]["NoPostCount"]) * 1.0 / (double)((int)dataTable.Rows[i]["stuCount"]), 2).ToString() + "\",";
						num += (int)dataTable.Rows[i]["homeworkCount"];
					}
					text2 = text2.Substring(0, text2.Length - 1) + "]";
					text3 = text3.Substring(0, text3.Length - 1) + "]";
					text4 = text4.Substring(0, text4.Length - 1) + "]";
					text5 = text5.Substring(0, text5.Length - 1) + "]";
					arg3 = string.Concat(new object[]
					{
						"[{\"NoteDate\":",
						text2,
						",\"Post\":",
						text3,
						",\"NoPost\":",
						text4,
						",\"Rate\":",
						text5,
						",\"homeworkCount\":",
						num,
						"}]"
					});
				}
			}
			else
			{
				arg = "2";
				arg2 = "获取教师id有误！";
			}
			string s = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\",\"data\":{2}}}", arg, arg2, arg3);
			context.Response.Write(s);
		}

		// Token: 0x06000129 RID: 297 RVA: 0x0001A780 File Offset: 0x00018980
		private void HomeWorkStatistics_month(HttpContext context)
		{
			string arg = "1";
			string arg2 = "获取数据成功";
			string arg3 = "1";
			string text = context.Request.QueryString["id"];
			string text2 = context.Request.QueryString["startDate"];
			string text3 = context.Request.QueryString["endDate"];
			string classId = context.Request.QueryString["ClassId"];
			string subjectCode = context.Request.QueryString["SubjectCode"];
			string columnId = context.Request.QueryString["columnId"];
			if (!string.IsNullOrEmpty(text))
			{
				int day = DateTime.Parse(text2).Day;
				int day2 = DateTime.Parse(text3).Day;
				int num = ((day2 - day) % 7 != 0) ? ((day2 - day) / 7 + 1) : ((day2 - day) / 7);
				string text4 = "";
				string text5 = "";
				string text6 = "[";
				string text7 = "[";
				string text8 = "[";
				string text9 = "[";
				int num2 = 0;
				for (int i = 0; i < num; i++)
				{
					text4 = ((text4 == "") ? text2 : DateTime.Parse(text5).AddDays(1.0).ToString("yyyy-MM-dd"));
					text5 = DateTime.Parse(text4).AddDays(6.0).ToString("yyyy-MM-dd");
					if (DateTime.Parse(text5) > DateTime.Parse(text3))
					{
						text5 = text3;
					}
					DataTable dataTable = this.bll_Homeworks.GetWorkStatisticsList_month(text, text4, text5, classId, subjectCode, columnId).Tables[0];
					if (dataTable.Rows[0]["stuCount"].ToString() != "0")
					{
						string text10 = text6;
						text6 = string.Concat(new string[]
						{
							text10,
							"\"",
							text4.Substring(text4.IndexOf('-') + 1),
							"-",
							text5.Substring(text5.IndexOf('-') + 1),
							"\","
						});
						text7 = text7 + ((int)dataTable.Rows[0]["stuCount"] - (int)dataTable.Rows[0]["NoPostCount"]) + ",";
						text8 = text8 + (int)dataTable.Rows[0]["NoPostCount"] + ",";
						text9 = text9 + "\"" + Math.Round((double)((int)dataTable.Rows[0]["NoPostCount"]) * 1.0 / (double)((int)dataTable.Rows[0]["stuCount"]), 2).ToString() + "\",";
						num2 += (int)dataTable.Rows[0]["homeworkCount"];
					}
				}
				text6 = ((text6 == "[") ? (text6 + "]") : (text6.Substring(0, text6.Length - 1) + "]"));
				text7 = ((text7 == "[") ? (text7 + "]") : (text7.Substring(0, text7.Length - 1) + "]"));
				text8 = ((text8 == "[") ? (text8 + "]") : (text8.Substring(0, text8.Length - 1) + "]"));
				text9 = ((text9 == "[") ? (text9 + "]") : (text9.Substring(0, text9.Length - 1) + "]"));
				arg3 = string.Concat(new object[]
				{
					"[{\"weekDate\":",
					text6,
					",\"weekPost\":",
					text7,
					",\"weekNoPost\":",
					text8,
					",\"weekRate\":",
					text9,
					",\"homeworkCount\":",
					num2,
					"}]"
				});
			}
			else
			{
				arg = "2";
				arg2 = "获取教师id有误！";
			}
			string s = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\",\"data\":{2}}}", arg, arg2, arg3);
			context.Response.Write(s);
		}

		// Token: 0x0600012A RID: 298 RVA: 0x0001AC94 File Offset: 0x00018E94
		private void HomeWorksearch(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["userId"];
			string startDate = context.Request.QueryString["startDate"];
			string endDate = context.Request.QueryString["endDate"];
			string classId = context.Request.QueryString["ClassId"];
			string subjectCode = context.Request.QueryString["SubjectCode"];
			if (!string.IsNullOrEmpty(text))
			{
				string strWhere = string.Format(" 1=1 and UserID='{0}' ", text);
				DataTable dataTable = this.bll_Homeworks.GetWorkListBySearch(strWhere, "NoteDate desc", startDate, endDate, classId, subjectCode).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					actionResult.code = true;
					actionResult.data = dataTable;
				}
				else
				{
					actionResult.code = false;
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "用户身份失效，请重新登录";
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x0600012B RID: 299 RVA: 0x0001ADE4 File Offset: 0x00018FE4
		private void GetClassByStudent(HttpContext context)
		{
			string arg = "1";
			string arg2 = "获取数据成功";
			string arg3 = "1";
			string text = context.Request.Form["StudentId"];
			if (!string.IsNullOrEmpty(text))
			{
				DataTable dataTable = this.bll_Homeworks.GetClassByStudent(text).Tables[0];
				string text2 = "[";
				string text3 = "[";
				string text4 = "[";
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					text2 = text2 + "\"" + dataTable.Rows[i]["StudentName"].ToString() + "\",";
					text3 = text3 + "\"" + dataTable.Rows[i]["ClassName"].ToString() + "\",";
					text4 = text4 + "\"" + dataTable.Rows[i]["ClassId"].ToString() + "\",";
				}
				text2 = text2.Substring(0, text2.Length - 1) + "]";
				text3 = text3.Substring(0, text3.Length - 1) + "]";
				text4 = text4.Substring(0, text4.Length - 1) + "]";
				arg3 = string.Concat(new string[]
				{
					"[{\"StudentName\":",
					text2,
					",\"ClassName\":",
					text3,
					",\"ClassId\":",
					text4,
					"}]"
				});
			}
			else
			{
				arg = "2";
				arg2 = "获取学生id有误！";
			}
			string s = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\",\"data\":{2}}}", arg, arg2, arg3);
			context.Response.Write(s);
		}

		// Token: 0x0600012C RID: 300 RVA: 0x0001AFE4 File Offset: 0x000191E4
		private void HomeWorkpeople(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.Form["UserName"];
			string text2 = context.Request.Form["classid"];
			string a = context.Request.Form["isHeadClass"];
			if (!string.IsNullOrEmpty(text))
			{
				string strWhere = string.Format(" 1=1 and TeacherNo='{0}' and a.ClassID='{1}' ", text, text2);
				if (a == "1")
				{
					strWhere = string.Format(" 1=1 and a.ClassID='{0}' ", text2);
				}
				DataSet subjectsList = this.bll_ClassInfos.GetSubjectsList(strWhere);
				if (subjectsList != null && subjectsList.Tables.Count > 0 && subjectsList.Tables[0].Rows.Count > 0)
				{
					List<ecb_homework.CollapseEntity> list = new List<ecb_homework.CollapseEntity>();
					foreach (object obj in subjectsList.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						ecb_homework.CollapseEntity collapseEntity = new ecb_homework.CollapseEntity
						{
							SubjectsName = dataRow["DictText"].ToString(),
							name = dataRow["TName"].ToString(),
							SubjectCode = dataRow["SubjectCode"].ToString()
						};
						DataSet homeWorkpeople = this.bll_Homeworks.GetHomeWorkpeople(text2, collapseEntity.SubjectCode);
						if (homeWorkpeople != null && homeWorkpeople.Tables.Count > 0 && homeWorkpeople.Tables[0].Rows.Count > 0)
						{
							foreach (object obj2 in homeWorkpeople.Tables[0].Rows)
							{
								DataRow dataRow2 = (DataRow)obj2;
								ecb_homework.CollapseEntity item = new ecb_homework.CollapseEntity
								{
									id = dataRow2["UserId"].ToString(),
									name = dataRow2["StudentName"].ToString()
								};
								collapseEntity.childs.Add(item);
							}
						}
						list.Add(collapseEntity);
					}
					actionResult.code = true;
					actionResult.obj = list;
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "您不是该班的任课教师！";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "用户身份失效，请重新登录";
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x0600012D RID: 301 RVA: 0x0001B340 File Offset: 0x00019540
		private void AssignHomeWorkpeople(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string g = context.Request.QueryString["GradeId"];
			string g2 = context.Request.QueryString["ClassId"];
			string text = context.Request.QueryString["UserId"];
			string subjectCode = context.Request.QueryString["SubjectCode"];
			string text2 = context.Request.QueryString["uid"];
			if (!string.IsNullOrEmpty(text))
			{
				ECB.API.BLL.BM_Areas bm_Areas = new ECB.API.BLL.BM_Areas();
				ECB.API.BLL.aspnet_Membership aspnet_Membership = new ECB.API.BLL.aspnet_Membership();
				ECB.API.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(text));
				if (model != null)
				{
					ECB.API.Model.BM_Areas model2 = bm_Areas.GetModel(model.ColumnID);
					this.bll_Homework_Config.Empty(new Guid(g2), subjectCode);
					ECB.API.Model.JC_Homework_Config jc_Homework_Config = new ECB.API.Model.JC_Homework_Config();
					jc_Homework_Config.ColumnId = model2.ColumnID;
					jc_Homework_Config.ColumnPath = model2.ColumnPath;
					jc_Homework_Config.GradeId = new Guid(g);
					jc_Homework_Config.ClassId = new Guid(g2);
					jc_Homework_Config.SubjectCode = subjectCode;
					jc_Homework_Config.Type = 1;
					jc_Homework_Config.LastEditor = new Guid(text);
					jc_Homework_Config.LastEditTime = DateTime.Now;
					string[] array = text2.Split(new char[]
					{
						','
					});
					for (int i = 0; i < array.Length; i++)
					{
						jc_Homework_Config.UserId = new Guid(array[i]);
						this.bll_Homework_Config.Add(jc_Homework_Config);
					}
					actionResult.code = true;
					actionResult.msg = "指定成功";
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "权限不足";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "用户身份失效，请重新登录";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600012E RID: 302 RVA: 0x0001B540 File Offset: 0x00019740
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000074 RID: 116
		private ECB.API.BLL.JC_ClassInfos bll_ClassInfos = new ECB.API.BLL.JC_ClassInfos();

		// Token: 0x04000075 RID: 117
		private ECB.API.BLL.JC_GradeInfos bll_GradeInfos = new ECB.API.BLL.JC_GradeInfos();

		// Token: 0x04000076 RID: 118
		private ECB.API.BLL.UserInfos bll_UserInfos = new ECB.API.BLL.UserInfos();

		// Token: 0x04000077 RID: 119
		private ECB.API.BLL.JC_Homeworks bll_Homeworks = new ECB.API.BLL.JC_Homeworks();

		// Token: 0x04000078 RID: 120
		private ECB.API.BLL.ecb_FunctionSubject bll_FunctionSubject = new ECB.API.BLL.ecb_FunctionSubject();

		// Token: 0x04000079 RID: 121
		private ECB.API.BLL.JC_Homework_Config bll_Homework_Config = new ECB.API.BLL.JC_Homework_Config();

		// Token: 0x02000019 RID: 25
		private class CollapseEntity
		{
			// Token: 0x1700003F RID: 63
			// (get) Token: 0x06000130 RID: 304 RVA: 0x0001B5AC File Offset: 0x000197AC
			// (set) Token: 0x06000131 RID: 305 RVA: 0x0001B5C3 File Offset: 0x000197C3
			public string name { get; set; }

			// Token: 0x17000040 RID: 64
			// (get) Token: 0x06000132 RID: 306 RVA: 0x0001B5CC File Offset: 0x000197CC
			// (set) Token: 0x06000133 RID: 307 RVA: 0x0001B5E3 File Offset: 0x000197E3
			public string SubjectsName { get; set; }

			// Token: 0x17000041 RID: 65
			// (get) Token: 0x06000134 RID: 308 RVA: 0x0001B5EC File Offset: 0x000197EC
			// (set) Token: 0x06000135 RID: 309 RVA: 0x0001B603 File Offset: 0x00019803
			public string SubjectCode { get; set; }

			// Token: 0x17000042 RID: 66
			// (get) Token: 0x06000136 RID: 310 RVA: 0x0001B60C File Offset: 0x0001980C
			// (set) Token: 0x06000137 RID: 311 RVA: 0x0001B623 File Offset: 0x00019823
			public string id { get; set; }

			// Token: 0x17000043 RID: 67
			// (get) Token: 0x06000138 RID: 312 RVA: 0x0001B62C File Offset: 0x0001982C
			// (set) Token: 0x06000139 RID: 313 RVA: 0x0001B643 File Offset: 0x00019843
			public string path { get; set; }

			// Token: 0x0400007A RID: 122
			public List<ecb_homework.CollapseEntity> childs = new List<ecb_homework.CollapseEntity>();
		}
	}
}
