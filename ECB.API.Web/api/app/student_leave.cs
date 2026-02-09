using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.app
{
	// Token: 0x02000051 RID: 81
	public class student_leave : IHttpHandler
	{
		// Token: 0x0600035C RID: 860 RVA: 0x000427A4 File Offset: 0x000409A4
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			switch (text2)
			{
			case "getList":
				this.GetStudentLeaveList(context);
				break;
			case "getListByTeacher":
				this.GetClassLeaveList(context);
				break;
			case "getModel":
				this.GetStudentLeaveModel(context);
				break;
			case "detail":
				this.GetStudentLeaveDetail(context);
				break;
			case "add":
				this.AddStudentLeave(context);
				break;
			case "edit":
				this.EditStudentLeave(context);
				break;
			case "delete":
				this.DeleteStudentLeave(context);
				break;
			case "check":
				this.CheckStudentLeave(context);
				break;
			case "getLeaveList":
				this.getLeaveList(context);
				break;
			}
		}

		// Token: 0x0600035D RID: 861 RVA: 0x000428F0 File Offset: 0x00040AF0
		private void GetStudentLeaveList(HttpContext context)
		{
			int num = 10;
			int pageIndex = 1;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["studentId"];
			string text2 = context.Request.QueryString["pageSize"];
			string text3 = context.Request.QueryString["page"];
			string text4 = context.Request.QueryString["isPass"];
			if (!string.IsNullOrEmpty(text2) && text2 != "0")
			{
				int.TryParse(text2, out num);
			}
			if (!string.IsNullOrEmpty(text3) && text3 != "0")
			{
				int.TryParse(text3, out pageIndex);
			}
			Guid guid;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out guid))
			{
				string showField = "a.*,s.StudentName,d.DictText,b.ClassName";
				string text5 = "dbo.JC_Leaves a LEFT JOIN dbo.JC_StudentInfos s ON a.UserID=s.ID LEFT JOIN dbo.Site_Dictionary d ON d.DictTypeId=64 AND a.LeaveTypeCode=d.DictValue";
				text5 += " left join JC_ClassInfos b on a.ClassID=b.ID";
				string text6 = " UserID='" + guid + "'";
				text6 += string.Format(" and Isnull(IsPassDate,''){0}''", text4.Equals("1") ? "<>" : "=");
				string orderField = "ISNULL(IsPassDate,'2099') desc,begintime desc ";
				int count = GetRecordByPageOrder.GetCount("JC_Leaves", text6, null);
				int pageCount = (int)Math.Ceiling((double)count / (double)num);
				DataTable dataTable = GetRecordByPageOrder.GetList(text5, num, pageIndex, showField, text6, orderField, null).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					actionResult.data = dataTable;
					actionResult.pageCount = pageCount;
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

		// Token: 0x0600035E RID: 862 RVA: 0x00042B00 File Offset: 0x00040D00
		private void GetClassLeaveList(HttpContext context)
		{
			int num = 10;
			int pageIndex = 1;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["teacherId"];
			string text2 = context.Request.QueryString["pageSize"];
			string text3 = context.Request.QueryString["page"];
			string text4 = context.Request.QueryString["isPass"];
			if (!string.IsNullOrEmpty(text2) && text2 != "0")
			{
				int.TryParse(text2, out num);
			}
			if (!string.IsNullOrEmpty(text3) && text3 != "0")
			{
				int.TryParse(text3, out pageIndex);
			}
			Guid userID;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out userID))
			{
				ECB.API.BLL.UserInfos userInfos = new ECB.API.BLL.UserInfos();
				ECB.API.BLL.JC_Subjects jc_Subjects = new ECB.API.BLL.JC_Subjects();
				ECB.API.Model.UserInfos modelByUserId = userInfos.GetModelByUserId(userID);
				string showField = "a.*,s.StudentName,d.DictText,b.ClassName";
				string text5 = "dbo.JC_Leaves a LEFT JOIN dbo.JC_StudentInfos s ON a.UserID=s.ID LEFT JOIN dbo.Site_Dictionary d ON d.DictTypeId=64 AND a.LeaveTypeCode=d.DictValue";
				text5 += " left join JC_ClassInfos b on a.ClassID=b.ID";
				string teachClassIds = jc_Subjects.GetTeachClassIds(modelByUserId.ColumnId, modelByUserId.UserNo, "");
				string text6 = string.Empty;
				if (!string.IsNullOrEmpty(teachClassIds))
				{
					text6 = " a.ClassID in (" + teachClassIds + ")";
				}
				else
				{
					text6 = " 1=2 ";
				}
				text6 += string.Format(" and Isnull(a.IsPassDate,''){0}''", text4.Equals("1") ? "<>" : "=");
				string orderField = "ISNULL(IsPassDate,'2099') desc,begintime desc ";
				int count = GetRecordByPageOrder.GetCount("JC_Leaves a", text6, null);
				int pageCount = (int)Math.Ceiling((double)count / (double)num);
				DataTable dataTable = GetRecordByPageOrder.GetList(text5, num, pageIndex, showField, text6, orderField, null).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					actionResult.data = dataTable;
					actionResult.pageCount = pageCount;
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

		// Token: 0x0600035F RID: 863 RVA: 0x00042D60 File Offset: 0x00040F60
		private void GetStudentLeaveModel(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string input = context.Request.QueryString["id"];
			Guid empty = Guid.Empty;
			if (Guid.TryParse(input, out empty))
			{
				ECB.API.BLL.JC_Leaves jc_Leaves = new ECB.API.BLL.JC_Leaves();
				ECB.API.Model.JC_Leaves model = jc_Leaves.GetModel(empty);
				if (model != null)
				{
					actionResult.code = true;
					actionResult.data = model;
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "未获取到请假信息";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "信息不正确";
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

		// Token: 0x06000360 RID: 864 RVA: 0x00042E3C File Offset: 0x0004103C
		private void GetStudentLeaveDetail(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string input = context.Request.QueryString["id"];
			Guid empty = Guid.Empty;
			if (Guid.TryParse(input, out empty))
			{
				ECB.API.BLL.JC_StudentInfos jc_StudentInfos = new ECB.API.BLL.JC_StudentInfos();
				ECB.API.BLL.JC_ClassInfos jc_ClassInfos = new ECB.API.BLL.JC_ClassInfos();
				ECB.API.BLL.JC_Leaves jc_Leaves = new ECB.API.BLL.JC_Leaves();
				ECB.API.Model.JC_Leaves model = jc_Leaves.GetModel(empty);
				if (model != null)
				{
					string value = string.Empty;
					string value2 = string.Empty;
					string value3 = string.Empty;
					string value4 = string.Empty;
					string value5 = string.Empty;
					string value6 = string.Empty;
					string value7 = string.Empty;
					string value8 = string.Empty;
					ECB.API.Model.JC_StudentInfos model2 = jc_StudentInfos.GetModel(model.UserID);
					ECB.API.Model.JC_ClassInfos model3 = jc_ClassInfos.GetModel(model.ClassID);
					if (model2 != null)
					{
						value = model2.StudentName;
					}
					if (model3 != null)
					{
						value2 = model3.ClassName;
					}
					string leaveTypeCode = model.LeaveTypeCode;
					if (leaveTypeCode != null)
					{
						if (!(leaveTypeCode == "1"))
						{
							if (!(leaveTypeCode == "2"))
							{
								if (leaveTypeCode == "4")
								{
									value3 = "其他";
								}
							}
							else
							{
								value3 = "病假";
							}
						}
						else
						{
							value3 = "事假";
						}
					}
					value4 = model.BeginTime.Value.ToString("yyyy-MM-dd HH:mm");
					value5 = model.EndTime.Value.ToString("yyyy-MM-dd HH:mm");
					value6 = model.LeaveReason;
					if (model.IsPassDate == null || model.IsPassDate.Value.ToString() == "")
					{
						value8 = "0";
						value7 = "审批中";
					}
					else if (model.IsPass)
					{
						value7 = "审批通过";
						value8 = "1";
					}
					else
					{
						value7 = "审批不通过";
						value8 = "2";
					}
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					dictionary["name"] = value;
					dictionary["className"] = value2;
					dictionary["typeName"] = value3;
					dictionary["beginTime"] = value4;
					dictionary["endTime"] = value5;
					dictionary["leaveReason"] = value6;
					dictionary["status"] = value7;
					dictionary["statusCode"] = value8;
					actionResult.code = true;
					actionResult.data = dictionary;
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "未获取到请假信息";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "信息不正确";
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

		// Token: 0x06000361 RID: 865 RVA: 0x00043158 File Offset: 0x00041358
		private void AddStudentLeave(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.Form["childsId"];
			string leaveTypeCode = context.Request.Form["LeaveTypeCode"];
			string text2 = context.Request.Form["BeginTime"];
			string text3 = context.Request.Form["EndTime"];
			string leaveReason = context.Request.Form["LeaveReason"];
			DateTime now = DateTime.Now;
			DateTime now2 = DateTime.Now;
			if (!string.IsNullOrEmpty(text))
			{
				ECB.API.Model.JC_StudentInfos model = this.bll_student.GetModel(new Guid(text));
				if (model != null)
				{
					if (!string.IsNullOrEmpty(text2))
					{
						DateTime.TryParse(text2, out now);
					}
					if (!string.IsNullOrEmpty(text3))
					{
						DateTime.TryParse(text3, out now2);
					}
					ECB.API.Model.JC_Leaves jc_Leaves = new ECB.API.Model.JC_Leaves();
					jc_Leaves.ID = Guid.NewGuid();
					jc_Leaves.SchoolColumnID = model.ColumnId;
					jc_Leaves.SchoolColumnPath = model.ColumnPath;
					jc_Leaves.GradeID = model.GradeID;
					jc_Leaves.ClassID = model.ClassID;
					ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(model.ColumnId.Value);
					if (curTerm != null)
					{
						jc_Leaves.TermID = curTerm.ID;
					}
					jc_Leaves.UserID = model.ID;
					jc_Leaves.UserTypeCode = "4";
					jc_Leaves.LeaveTypeCode = leaveTypeCode;
					jc_Leaves.LeaveReason = leaveReason;
					jc_Leaves.BeginTime = new DateTime?(now);
					jc_Leaves.EndTime = new DateTime?(now2);
					ECB.API.Model.JC_ClassInfos model2 = new ECB.API.BLL.JC_ClassInfos().GetModel(jc_Leaves.ClassID);
					if (model2 != null)
					{
						if (new ECB.API.BLL.JC_Leaves().Add(jc_Leaves))
						{
							actionResult.code = true;
							actionResult.msg = "提交成功";
							string msg_content = string.Concat(new string[]
							{
								"{\"content\":\"",
								model2.ClassName,
								"  ",
								model.StudentName,
								"的请假申请。\",\"url\":\"/htmls/app-list/student-leave-check.html?id=",
								jc_Leaves.ID.ToString(),
								"\",\"pcUrl\":\"\"}"
							});
							ECB.API.Model.xy_app_msg xy_app_msg = new ECB.API.Model.xy_app_msg();
							xy_app_msg.id = Guid.NewGuid();
							xy_app_msg.cateId = "01";
							xy_app_msg.catePath = "01";
							xy_app_msg.businessId = jc_Leaves.ID.ToString();
							xy_app_msg.send_time = new DateTime?(DateTime.Now);
							xy_app_msg.send_userId = jc_Leaves.UserID;
							xy_app_msg.msg_type = new int?(2);
							xy_app_msg.receive_type = new int?(2);
							xy_app_msg.receive_num = new int?(1);
							xy_app_msg.msg_title = "请假申请";
							xy_app_msg.msg_content = msg_content;
							new ECB.API.BLL.xy_app_msg().Add(xy_app_msg);
							ECB.API.Model.xy_app_msg_receive xy_app_msg_receive = new ECB.API.Model.xy_app_msg_receive();
							xy_app_msg_receive.msgId = xy_app_msg.id;
							xy_app_msg_receive.cateId = xy_app_msg.cateId;
							xy_app_msg_receive.catePath = xy_app_msg.catePath;
							xy_app_msg_receive.userId = new ECB.API.BLL.UserInfos().GetModelByUserNo(model2.TeacherNo).UserID;
							xy_app_msg_receive.msg_title = xy_app_msg.msg_title;
							xy_app_msg_receive.msg_content = msg_content;
							xy_app_msg_receive.send_time = xy_app_msg.send_time;
							new ECB.API.BLL.xy_app_msg_receive().Add(xy_app_msg_receive);
						}
						else
						{
							actionResult.code = false;
							actionResult.msg = "提交失败";
						}
					}
					else
					{
						actionResult.code = false;
						actionResult.msg = "班级有误";
					}
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "未获取到学生信息";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "未获取到学生信息";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000362 RID: 866 RVA: 0x0004358C File Offset: 0x0004178C
		private void EditStudentLeave(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.Form["ID"];
			string text2 = context.Request.Form["studentId"];
			string leaveTypeCode = context.Request.Form["LeaveTypeCode"];
			string text3 = context.Request.Form["BeginTime"];
			string text4 = context.Request.Form["EndTime"];
			string leaveReason = context.Request.Form["LeaveReason"];
			DateTime now = DateTime.Now;
			DateTime now2 = DateTime.Now;
			if (!string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text))
			{
				ECB.API.BLL.JC_Leaves jc_Leaves = new ECB.API.BLL.JC_Leaves();
				ECB.API.BLL.JC_StudentInfos jc_StudentInfos = new ECB.API.BLL.JC_StudentInfos();
				ECB.API.Model.JC_Leaves model = jc_Leaves.GetModel(new Guid(text));
				ECB.API.Model.JC_StudentInfos model2 = jc_StudentInfos.GetModel(new Guid(text2));
				if (model != null && model2 != null)
				{
					if (!string.IsNullOrEmpty(text3))
					{
						DateTime.TryParse(text3, out now);
					}
					if (!string.IsNullOrEmpty(text4))
					{
						DateTime.TryParse(text4, out now2);
					}
					model.SchoolColumnID = model2.ColumnId;
					model.SchoolColumnPath = model2.ColumnPath;
					model.GradeID = model2.GradeID;
					model.ClassID = model2.ClassID;
					ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(model2.ColumnId.Value);
					if (curTerm != null)
					{
						model.TermID = curTerm.ID;
					}
					model.UserID = model2.ID;
					model.UserTypeCode = "4";
					model.LeaveTypeCode = leaveTypeCode;
					model.LeaveReason = leaveReason;
					model.BeginTime = new DateTime?(now);
					model.EndTime = new DateTime?(now2);
					ECB.API.Model.JC_ClassInfos model3 = new ECB.API.BLL.JC_ClassInfos().GetModel(model.ClassID);
					if (jc_Leaves.Update(model))
					{
						actionResult.code = true;
						actionResult.msg = "修改成功";
						string msg_content = string.Concat(new string[]
						{
							"{\"content\":\"",
							model3.ClassName,
							"  ",
							model2.StudentName,
							"的请假申请,请及时审核。\",\"url\":\"/htmls/app-list/student-leave-check.html?id=",
							model.ID.ToString(),
							"\",\"pcUrl\":\"\"}"
						});
						ECB.API.Model.xy_app_msg xy_app_msg = new ECB.API.Model.xy_app_msg();
						xy_app_msg.id = Guid.NewGuid();
						xy_app_msg.cateId = "01";
						xy_app_msg.catePath = "01";
						xy_app_msg.businessId = model.ID.ToString();
						xy_app_msg.send_time = new DateTime?(DateTime.Now);
						xy_app_msg.send_userId = model.UserID;
						xy_app_msg.msg_type = new int?(2);
						xy_app_msg.receive_type = new int?(2);
						xy_app_msg.receive_num = new int?(1);
						xy_app_msg.msg_title = "请假申请";
						xy_app_msg.msg_content = msg_content;
						new ECB.API.BLL.xy_app_msg().Add(xy_app_msg);
						ECB.API.Model.xy_app_msg_receive xy_app_msg_receive = new ECB.API.Model.xy_app_msg_receive();
						xy_app_msg_receive.msgId = xy_app_msg.id;
						xy_app_msg_receive.cateId = xy_app_msg.cateId;
						xy_app_msg_receive.catePath = xy_app_msg.catePath;
						xy_app_msg_receive.userId = new ECB.API.BLL.UserInfos().GetModelByUserNo(model3.TeacherNo).UserID;
						xy_app_msg_receive.msg_title = xy_app_msg.msg_title;
						xy_app_msg_receive.msg_content = msg_content;
						xy_app_msg_receive.send_time = xy_app_msg.send_time;
						new ECB.API.BLL.xy_app_msg_receive().Add(xy_app_msg_receive);
					}
					else
					{
						actionResult.code = false;
						actionResult.msg = "修改失败";
					}
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "未找到请假记录";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "缺少必要信息";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000363 RID: 867 RVA: 0x000439C4 File Offset: 0x00041BC4
		private void DeleteStudentLeave(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string input = context.Request.QueryString["id"];
			Guid empty = Guid.Empty;
			if (Guid.TryParse(input, out empty))
			{
				ECB.API.BLL.JC_Leaves jc_Leaves = new ECB.API.BLL.JC_Leaves();
				if (jc_Leaves.Delete(empty))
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
				actionResult.msg = "未获取到请假信息";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000364 RID: 868 RVA: 0x00043A78 File Offset: 0x00041C78
		private void CheckStudentLeave(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.Form["ID"];
			string g = context.Request.Form["teacherId"];
			string text2 = context.Request.Form["isPassed"];
			if (!string.IsNullOrEmpty(text))
			{
				ECB.API.BLL.JC_Leaves jc_Leaves = new ECB.API.BLL.JC_Leaves();
				ECB.API.BLL.UserInfos userInfos = new ECB.API.BLL.UserInfos();
				ECB.API.Model.JC_Leaves model = jc_Leaves.GetModel(new Guid(text));
				ECB.API.Model.UserInfos modelByUserId = userInfos.GetModelByUserId(new Guid(g));
				ECB.API.Model.JC_StudentInfos model2 = this.bll_student.GetModel(model.UserID);
				ECB.API.Model.JC_ClassInfos model3 = new ECB.API.BLL.JC_ClassInfos().GetModel(model.ClassID);
				if (model != null && modelByUserId != null && model2 != null && model3 != null)
				{
					model.IsPass = text2.Equals("1");
					model.IsPassBy = modelByUserId.UserID;
					model.IsPassDate = new DateTime?(DateTime.Now);
					if (jc_Leaves.Update(model))
					{
						actionResult.code = true;
						actionResult.msg = "审核成功";
						DataTable dataTable = new ECB.API.BLL.JC_FamilyInfos().GetListByStudentId(" d.StudentId ='" + model2.ID + "'").Tables[0];
						string msg_content = string.Concat(new string[]
						{
							"{\"content\":\"",
							model3.ClassName,
							"  ",
							model2.StudentName,
							"的请假审核结果。\",\"url\":\"/htmls/app-list/student-leave-detail.html?id=",
							model.ID.ToString(),
							"\",\"pcUrl\":\"\"}"
						});
						ECB.API.Model.xy_app_msg xy_app_msg = new ECB.API.Model.xy_app_msg();
						xy_app_msg.id = Guid.NewGuid();
						xy_app_msg.cateId = "01";
						xy_app_msg.catePath = "01";
						xy_app_msg.businessId = model.ID.ToString();
						xy_app_msg.send_time = new DateTime?(DateTime.Now);
						xy_app_msg.send_userId = new Guid(g);
						xy_app_msg.msg_type = new int?(2);
						xy_app_msg.receive_type = new int?(3);
						xy_app_msg.receive_num = new int?(dataTable.Rows.Count + 1);
						xy_app_msg.msg_title = (model.IsPass ? "请假审核通过!" : "请假审核不通过");
						xy_app_msg.msg_content = msg_content;
						new ECB.API.BLL.xy_app_msg().Add(xy_app_msg);
						ECB.API.Model.xy_app_msg_receive xy_app_msg_receive = new ECB.API.Model.xy_app_msg_receive();
						xy_app_msg_receive.msgId = xy_app_msg.id;
						xy_app_msg_receive.cateId = xy_app_msg.cateId;
						xy_app_msg_receive.catePath = xy_app_msg.catePath;
						xy_app_msg_receive.userId = model2.ID;
						xy_app_msg_receive.msg_title = xy_app_msg.msg_title;
						xy_app_msg_receive.msg_content = string.Concat(new string[]
						{
							"{\"content\":\"你的请假申请已审核，审核结果为",
							model.IsPass ? "通过" : "不通过",
							"，请知晓！\",\"url\":\"/htmls/app-list/student-leave-detail.html?id=",
							model.ID.ToString(),
							"\",\"pcUrl\":\"\"}"
						});
						xy_app_msg_receive.send_time = xy_app_msg.send_time;
						new ECB.API.BLL.xy_app_msg_receive().Add(xy_app_msg_receive);
						if (dataTable != null && dataTable.Rows.Count > 0)
						{
							foreach (object obj in dataTable.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								xy_app_msg_receive.userId = new Guid(dataRow["UserId"].ToString());
								xy_app_msg_receive.msg_content = string.Concat(new string[]
								{
									"{\"content\":\"您的小孩",
									model2.StudentName,
									"的请假申请已审核，审核结果为",
									model.IsPass ? "通过" : "不通过",
									"，请知晓！\",\"url\":\"/htmls/app-list/student-leave-detail.html?id=",
									model.ID.ToString(),
									"\",\"pcUrl\":\"\"}"
								});
								new ECB.API.BLL.xy_app_msg_receive().Add(xy_app_msg_receive);
							}
						}
					}
					else
					{
						actionResult.code = false;
						actionResult.msg = "审核失败";
					}
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "未找到请假记录";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "缺少必要信息";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000365 RID: 869 RVA: 0x00043F7C File Offset: 0x0004217C
		private void getLeaveList(HttpContext context)
		{
			Guid empty = Guid.Empty;
			Guid empty2 = Guid.Empty;
			int num = 10;
			int pageIndex = 1;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["roleLevel"];
			string text2 = context.Request.QueryString["userId"];
			string text3 = context.Request.QueryString["studentId"];
			string text4 = context.Request.QueryString["pageSize"];
			string text5 = context.Request.QueryString["page"];
			string text6 = context.Request.QueryString["isPass"];
			string text7 = context.Request.QueryString["classId"];
			string text8 = context.Request.QueryString["isHeadTeacher"];
			string str = context.Request.QueryString["columnId"];
			if (!string.IsNullOrEmpty(text4) && text4 != "0")
			{
				int.TryParse(text4, out num);
			}
			if (!string.IsNullOrEmpty(text5) && text5 != "0")
			{
				int.TryParse(text5, out pageIndex);
			}
			if (!string.IsNullOrEmpty(text7))
			{
				Guid.TryParse(text7, out empty2);
			}
			if (!string.IsNullOrEmpty(text2) && Guid.TryParse(text2, out empty) && !string.IsNullOrEmpty(text2))
			{
				ECB.API.BLL.UserInfos userInfos = new ECB.API.BLL.UserInfos();
				ECB.API.BLL.JC_Subjects jc_Subjects = new ECB.API.BLL.JC_Subjects();
				ECB.API.Model.UserInfos modelByUserId = userInfos.GetModelByUserId(empty);
				string text9 = " SchoolColumnID=" + str;
				string showField = "a.*,s.StudentName,d.DictText,b.ClassName";
				string text10 = "dbo.JC_Leaves a LEFT JOIN dbo.JC_StudentInfos s ON a.UserID=s.ID LEFT JOIN dbo.Site_Dictionary d ON a.LeaveTypeCode=d.DictValue AND d.DictTypeId=64  and d.DictValue<>'3' and  CONVERT(INT,d.DictValue)<=4 ";
				text10 += " left join JC_ClassInfos b on a.ClassID=b.ID";
				if (empty2 != Guid.Empty)
				{
					object obj = text9;
					text9 = string.Concat(new object[]
					{
						obj,
						" and a.ClassID='",
						empty2,
						"'"
					});
					text9 += string.Format(" and Isnull(IsPassDate,''){0}''", text6.Equals("1") ? "<>" : "=");
				}
				else if (text6.Equals("0"))
				{
					if (text8.ToLower().Trim() == "true")
					{
						object obj = text9;
						text9 = string.Concat(new object[]
						{
							obj,
							" and ( a.ClassID in ( select ID from JC_ClassInfos  where TeacherNo= '",
							modelByUserId.UserNo,
							"' AND SchoolYear = (SELECT SchoolYear FROM JC_TermInfos WHERE SchoolColumnId=",
							modelByUserId.ColumnId,
							" and IsCurrentTerm =1)) and Isnull(IsPassDate,'')='')"
						});
					}
					if (text.Contains(8.ToString()) && !string.IsNullOrEmpty(text3))
					{
						if (text8.ToLower().Trim() == "true")
						{
							text9 += " or ";
						}
						else
						{
							text9 += " and ";
						}
						text9 = text9 + " ( UserID in (" + text3 + ")";
						text9 += " and Isnull(IsPassDate,'')='')";
					}
				}
				else
				{
					if (text.Contains(4.ToString()))
					{
						text9 += " and Isnull(a.IsPassDate,'')<>''";
					}
					if (text.Contains(6.ToString()) && !text.Contains(4.ToString()))
					{
						string teachClassIds = jc_Subjects.GetTeachClassIds(modelByUserId.ColumnId, modelByUserId.UserNo, "");
						if (!string.IsNullOrEmpty(teachClassIds))
						{
							text9 = text9 + " and ( a.ClassID in (" + teachClassIds + ") and Isnull(a.IsPassDate,'')<>'')";
						}
					}
					if (text.Contains(8.ToString()) && !string.IsNullOrEmpty(text3))
					{
						if (text.Contains(6.ToString()))
						{
							text9 += " or ";
						}
						else
						{
							text9 += " and ";
						}
						text9 = text9 + " ( UserID in (" + text3 + ")";
						text9 += " and Isnull(IsPassDate,'')<>'')";
					}
				}
				string orderField = "ISNULL(IsPassDate,'2099') desc,begintime desc ";
				int count = GetRecordByPageOrder.GetCount("JC_Leaves a", text9, null);
				int pageCount = (int)Math.Ceiling((double)count / (double)num);
				DataTable dataTable = GetRecordByPageOrder.GetList(text10, num, pageIndex, showField, text9, orderField, null).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					actionResult.data = dataTable;
					actionResult.pageCount = pageCount;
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

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000366 RID: 870 RVA: 0x000444E0 File Offset: 0x000426E0
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400017D RID: 381
		private ECB.API.BLL.JC_StudentInfos bll_student = new ECB.API.BLL.JC_StudentInfos();
	}
}
