using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using ECB.API.BLL;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.ecb
{
	// Token: 0x0200006D RID: 109
	public class HomeWorks
	{
		// Token: 0x0600047C RID: 1148 RVA: 0x00067EB8 File Offset: 0x000660B8
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			if (text2 != null)
			{
				if (!(text2 == "getHomeworksByClassId"))
				{
					if (!(text2 == "getClassHomeworks"))
					{
						if (!(text2 == "getHomeworkStatus"))
						{
							if (!(text2 == "saveHomeworkStatus"))
							{
								if (!(text2 == "getHomeworkDetail"))
								{
									if (text2 == "delHomework")
									{
										this.delHomework(context);
									}
								}
								else
								{
									this.getHomeworkDetail(context);
								}
							}
							else
							{
								this.saveHomeworkStatus(context);
							}
						}
						else
						{
							this.getHomeworkStatus(context);
						}
					}
					else
					{
						this.getClassHomeworks(context);
					}
				}
				else
				{
					this.getHomeworksByClassId(context);
				}
			}
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x00067F70 File Offset: 0x00066170
		private void getHomeworksByClassId(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			Guid guid;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out guid))
			{
				this.model_ClassInfos = this.bll_ClassInfos.GetModel(guid);
				if (this.model_ClassInfos != null)
				{
					ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(this.model_ClassInfos.SchoolId));
					if (curTerm != null)
					{
						Guid id = curTerm.ID;
						DataTable dataTable = this.bllInterface.GetList(20, "h.*,DictText", "dbo.JC_Homeworks h LEFT JOIN dbo.Site_Dictionary d ON d.DictValue=h.SubjectCode AND d.DictTypeId=28", string.Concat(new object[]
						{
							"ClassID='",
							text,
							"' and TermID='",
							id,
							"'"
						}), " NoteDate DESC").Tables[0];
						Guid userId;
						if (Guid.TryParse(context.Request.QueryString["userid"], out userId))
						{
							dataTable.Columns.Add("IsEdit", typeof(bool));
							foreach (object obj in dataTable.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								dataRow["IsEdit"] = this.bllHomework.CanPostHomework(guid, dataRow["SubjectCode"].ToString(), userId);
							}
						}
						actionResult.data = dataTable;
						actionResult.obj = this.bllHomework.CanPostHomework(guid, userId);
						if (dataTable != null && dataTable.Rows.Count > 0)
						{
							actionResult.code = true;
						}
						else
						{
							actionResult.code = false;
						}
					}
				}
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-M-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x000681E0 File Offset: 0x000663E0
		private void getClassHomeworks(HttpContext context)
		{
			DateTime now = DateTime.Now;
			ActionResult actionResult = new ActionResult();
			List<ECB.API.Model.JC_Homeworks> list = new List<ECB.API.Model.JC_Homeworks>();
			string text = context.Request.QueryString["id"];
			string text2 = context.Request.QueryString["datetime"];
			string text3 = context.Request.QueryString["subjectno"];
			if (!string.IsNullOrEmpty(text2))
			{
				DateTime.TryParse(text2, out now);
			}
			Guid guid;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out guid))
			{
				string text4 = string.Concat(new object[]
				{
					" ClassID='",
					guid,
					"' AND NoteDate>='",
					now.ToString("yyyy-MM-dd"),
					"' AND NoteDate<='",
					now.ToString("yyyy-MM-dd 23:59:59"),
					"'"
				});
				if (!string.IsNullOrEmpty(text3))
				{
					text4 = text4 + "AND  SubjectCode='" + text3 + "'";
				}
				DataTable dataTable = this.bllInterface.GetList("a.*,b.DictText", "JC_Homeworks a LEFT JOIN Site_Dictionary b ON a.SubjectCode=b.DictValue AND b.DictTypeId=28", text4, "NoteDate DESC").Tables[0];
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
				DateTimeFormat = "M-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x000683A0 File Offset: 0x000665A0
		public void getHomeworkStatus(HttpContext context)
		{
			DateTime now = DateTime.Now;
			ActionResult actionResult = new ActionResult();
			Guid userId;
			if (Guid.TryParse(context.Request.QueryString["userid"], out userId))
			{
				Guid id;
				Guid guid;
				if (Guid.TryParse(context.Request.QueryString["homeworkid"], out id))
				{
					ECB.API.Model.JC_Homeworks model = this.bllHomework.GetModel(id);
					if (model != null)
					{
						DataTable data = this.bllHomework.getPassInfo(model.ID, model.ClassID);
						actionResult.data = data;
						actionResult.code = true;
						actionResult.obj = model;
						actionResult.obj1 = this.bllHomework.GetPostSubject(model.ClassID, userId);
					}
				}
				else if (Guid.TryParse(context.Request.QueryString["id"], out guid))
				{
					ECB.API.Model.JC_ClassInfos model2 = this.bll_ClassInfos.GetModel(guid);
					if (model2 != null)
					{
						DataTable data = this.bllStudent.GetList(0, "ClassID='" + guid + "'", "StudentName").Tables[0];
						actionResult.data = data;
						actionResult.code = true;
						actionResult.obj1 = this.bllHomework.GetPostSubject(guid, userId);
					}
				}
			}
			else
			{
				actionResult.code = false;
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy/M/dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x00068564 File Offset: 0x00066764
		public void saveHomeworkStatus(HttpContext context)
		{
			ECB.API.BLL.JC_Homework_NoPost jc_Homework_NoPost = new ECB.API.BLL.JC_Homework_NoPost();
			string text = context.Request.QueryString["subject"];
			ActionResult actionResult = new ActionResult();
			actionResult.code = false;
			DateTime value;
			if (!string.IsNullOrEmpty(text) && DateTime.TryParse(context.Request.QueryString["postTime"], out value))
			{
				Guid id;
				Guid id2;
				if (Guid.TryParse(context.Request.QueryString["homeworkid"], out id))
				{
					ECB.API.Model.JC_Homeworks jc_Homeworks = this.bllHomework.GetModel(id);
					if (jc_Homeworks != null)
					{
						string[] array = new string[]
						{
							""
						};
						if (!string.IsNullOrEmpty(context.Request.QueryString["students"]))
						{
							array = context.Request.QueryString["students"].Split(new char[]
							{
								'|'
							}, StringSplitOptions.RemoveEmptyEntries);
						}
						jc_Homework_NoPost.Delete(jc_Homeworks.ID);
						foreach (string input in array)
						{
							Guid guid;
							if (Guid.TryParse(input, out guid))
							{
								jc_Homework_NoPost.Add(new ECB.API.Model.JC_Homework_NoPost
								{
									ID = Guid.NewGuid(),
									ColumnId = jc_Homeworks.SchoolColumnID.Value,
									ColumnPath = jc_Homeworks.SchoolColumnPath,
									GradeId = jc_Homeworks.GradeID,
									ClassId = jc_Homeworks.ClassID,
									HomeworkID = jc_Homeworks.ID,
									UserID = guid,
									CreateTime = DateTime.Now
								});
							}
						}
						jc_Homeworks.FinishDate = new DateTime?(value);
						jc_Homeworks.SubjectCode = text;
						if (this.bllHomework.Update(jc_Homeworks))
						{
							actionResult.code = true;
						}
					}
				}
				else if (Guid.TryParse(context.Request.QueryString["id"], out id2))
				{
					ECB.API.Model.JC_ClassInfos model = this.bll_ClassInfos.GetModel(id2);
					ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(int.Parse(model.SchoolId));
					if (model != null)
					{
						if (curTerm != null)
						{
							Guid guid2;
							if (Guid.TryParse(context.Request.QueryString["userid"], out guid2))
							{
								ECB.API.Model.JC_Homeworks jc_Homeworks = new ECB.API.Model.JC_Homeworks();
								jc_Homeworks.ID = Guid.NewGuid();
								jc_Homeworks.SchoolColumnID = new int?(int.Parse(model.SchoolId));
								jc_Homeworks.SchoolColumnPath = model.SchoolColumnPath;
								jc_Homeworks.SchoolYear = curTerm.SchoolYear;
								jc_Homeworks.GradeID = model.GradeId;
								jc_Homeworks.ClassID = model.ID;
								jc_Homeworks.TermID = curTerm.ID;
								jc_Homeworks.SubjectCode = text;
								jc_Homeworks.IsFinished = 1;
								jc_Homeworks.NoteDate = new DateTime?(DateTime.Now);
								jc_Homeworks.UserID = guid2;
								jc_Homeworks.FinishDate = new DateTime?(value);
								if (this.bllHomework.Add(jc_Homeworks))
								{
									string[] array = new string[]
									{
										""
									};
									if (!string.IsNullOrEmpty(context.Request.QueryString["students"]))
									{
										array = context.Request.QueryString["students"].Split(new char[]
										{
											'|'
										}, StringSplitOptions.RemoveEmptyEntries);
									}
									int num = 0;
									foreach (string input in array)
									{
										Guid guid;
										if (Guid.TryParse(input, out guid))
										{
											if (jc_Homework_NoPost.Add(new ECB.API.Model.JC_Homework_NoPost
											{
												ID = Guid.NewGuid(),
												ColumnId = jc_Homeworks.SchoolColumnID.Value,
												ColumnPath = jc_Homeworks.SchoolColumnPath,
												GradeId = jc_Homeworks.GradeID,
												ClassId = jc_Homeworks.ClassID,
												HomeworkID = jc_Homeworks.ID,
												UserID = guid,
												CreateTime = DateTime.Now
											}))
											{
												num++;
												this.SendParent(guid, jc_Homeworks);
											}
										}
									}
									if (this.bllStudent.GetModel(guid2) != null)
									{
										this.SendTeacher(num, jc_Homeworks);
									}
									actionResult.code = true;
								}
							}
							else
							{
								actionResult.msg = "没有登陆用户信息";
							}
						}
						else
						{
							actionResult.msg = "没有当前学期信息";
						}
					}
					else
					{
						actionResult.msg = "没有班级信息";
					}
				}
				else
				{
					actionResult.msg = "参数错误";
				}
			}
			else
			{
				actionResult.msg = "请输入必填信息";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x00068AE8 File Offset: 0x00066CE8
		public void SendParent(Guid StuId, ECB.API.Model.JC_Homeworks modelHomework)
		{
			DataTable dataTable = new ECB.API.BLL.JC_FamilyInfos().GetListByStudentId(StuId).Tables[0];
			List<string> list = new List<string>();
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				list.Add(dataRow["UserId"].ToString());
			}
			if (list.Count > 0)
			{
				DataTable dataTable2 = new ECB.API.BLL.Site_Dictionary().GetList("DictTypeId='28' and DictValue='" + modelHomework.SubjectCode + "'").Tables[0];
				string str = "";
				if (dataTable2.Rows.Count > 0)
				{
					str = dataTable2.Rows[0]["DictText"].ToString();
				}
				string text = str + "作业没有交,请知晓！";
				ECB.API.Model.JC_StudentInfos model = this.bllStudent.GetModel(StuId);
				if (model != null)
				{
					text = model.StudentName + "的" + text;
				}
				ECB.API.Model.xy_app_msg xy_app_msg = new ECB.API.Model.xy_app_msg();
				xy_app_msg.businessId = modelHomework.ID.ToString();
				xy_app_msg.cateId = "03";
				xy_app_msg.catePath = "03";
				xy_app_msg.msg_content = text;
				xy_app_msg.msg_title = "作业";
				xy_app_msg.msg_type = new int?(1);
				xy_app_msg.receive_type = new int?(3);
				xy_app_msg.send_time = new DateTime?(DateTime.Now);
				xy_app_msg.send_userId = modelHomework.UserID;
				xy_app_msg.id = Guid.NewGuid();
				xy_app_msg.receive_num = new int?(list.Count);
				new ECB.API.BLL.xy_app_msg().SendMsgToPrents(xy_app_msg, list, "/htmls/app-list/homework_family_view.html?id=" + modelHomework.ID, "");
			}
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x00068D1C File Offset: 0x00066F1C
		public void SendTeacher(int Count, ECB.API.Model.JC_Homeworks modelHomework)
		{
			List<string> list = new List<string>();
			DataTable dataTable = new ECB.API.BLL.JC_Subjects().GetList(string.Format("ClassID='{0}' and SubjectCode='{1}' and StatusCode='1'", modelHomework.ClassID, modelHomework.SubjectCode)).Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				ECB.API.Model.UserInfos modelByUserNo = new ECB.API.BLL.UserInfos().GetModelByUserNo(dataTable.Rows[0]["TeacherNo"].ToString());
				if (modelByUserNo != null && modelByUserNo.UserID != modelHomework.UserID)
				{
					list.Add(modelByUserNo.UserID.ToString());
				}
			}
			if (list.Count > 0)
			{
				DataTable dataTable2 = new ECB.API.BLL.Site_Dictionary().GetList("DictTypeId='28' and DictValue='" + modelHomework.SubjectCode + "'").Tables[0];
				string text = "";
				if (dataTable2.Rows.Count > 0)
				{
					text = dataTable2.Rows[0]["DictText"].ToString();
				}
				string msg_content = string.Concat(new object[]
				{
					modelHomework.FinishDate.Value.ToString("M月d日"),
					"发布的",
					this.model_ClassInfos.ClassName,
					text,
					"作业有",
					Count,
					"人没有交,请知晓！"
				});
				if (Count == 0)
				{
					msg_content = string.Concat(new string[]
					{
						modelHomework.FinishDate.Value.ToString("M月d日"),
						"发布的",
						this.model_ClassInfos.ClassName,
						text,
						"作业都交齐了呢,不错哦！"
					});
				}
				ECB.API.Model.xy_app_msg xy_app_msg = new ECB.API.Model.xy_app_msg();
				xy_app_msg.businessId = modelHomework.ID.ToString();
				xy_app_msg.cateId = "03";
				xy_app_msg.catePath = "03";
				xy_app_msg.msg_content = msg_content;
				xy_app_msg.msg_title = "作业";
				xy_app_msg.msg_type = new int?(1);
				xy_app_msg.receive_type = new int?(3);
				xy_app_msg.send_time = new DateTime?(DateTime.Now);
				xy_app_msg.send_userId = modelHomework.UserID;
				xy_app_msg.id = Guid.NewGuid();
				xy_app_msg.receive_num = new int?(list.Count);
				new ECB.API.BLL.xy_app_msg().SendMsgToPrents(xy_app_msg, list, string.Concat(new object[]
				{
					"/htmls/app-list/homework_detail.html?id=",
					modelHomework.ID,
					"&classId=",
					modelHomework.ClassID
				}), "");
			}
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x00069038 File Offset: 0x00067238
		private void delHomework(HttpContext context)
		{
			ECB.API.BLL.JC_Homework_NoPost jc_Homework_NoPost = new ECB.API.BLL.JC_Homework_NoPost();
			ActionResult actionResult = new ActionResult();
			actionResult.code = false;
			Guid id;
			if (Guid.TryParse(context.Request.QueryString["homeworkid"], out id))
			{
				ECB.API.Model.JC_Homeworks model = this.bllHomework.GetModel(id);
				if (model != null)
				{
					jc_Homework_NoPost.Delete(model.ID);
					if (this.bllHomework.Delete(model.ID))
					{
						actionResult.code = true;
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x000690E0 File Offset: 0x000672E0
		public void getHomeworkDetail(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			actionResult.code = false;
			Guid id;
			if (Guid.TryParse(context.Request.QueryString["id"], out id))
			{
				ECB.API.Model.JC_Homeworks model = this.bllHomework.GetModel(id);
				if (model != null)
				{
					actionResult.obj = model;
					actionResult.code = true;
				}
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "M-dd H:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x040001FD RID: 509
		private Interface bllInterface = new Interface();

		// Token: 0x040001FE RID: 510
		private ECB.API.BLL.JC_ClassInfos bll_ClassInfos = new ECB.API.BLL.JC_ClassInfos();

		// Token: 0x040001FF RID: 511
		private ECB.API.Model.JC_ClassInfos model_ClassInfos = new ECB.API.Model.JC_ClassInfos();

		// Token: 0x04000200 RID: 512
		private ECB.API.BLL.JC_GradeInfos bll_GradeInfos = new ECB.API.BLL.JC_GradeInfos();

		// Token: 0x04000201 RID: 513
		private ECB.API.Model.JC_GradeInfos model_GradeInfos = new ECB.API.Model.JC_GradeInfos();

		// Token: 0x04000202 RID: 514
		private ECB.API.BLL.JC_StudentInfos bllStudent = new ECB.API.BLL.JC_StudentInfos();

		// Token: 0x04000203 RID: 515
		private ECB.API.Model.JC_StudentInfos modelStudent = new ECB.API.Model.JC_StudentInfos();

		// Token: 0x04000204 RID: 516
		private ECB.API.BLL.UserInfos bll_User = new ECB.API.BLL.UserInfos();

		// Token: 0x04000205 RID: 517
		private ECB.API.Model.UserInfos model_User = new ECB.API.Model.UserInfos();

		// Token: 0x04000206 RID: 518
		private ECB.API.BLL.aspnet_Membership bll_Membership = new ECB.API.BLL.aspnet_Membership();

		// Token: 0x04000207 RID: 519
		private ECB.API.Model.aspnet_Membership model_Membership = new ECB.API.Model.aspnet_Membership();

		// Token: 0x04000208 RID: 520
		private ECB.API.BLL.JC_Homeworks bllHomework = new ECB.API.BLL.JC_Homeworks();
	}
}
