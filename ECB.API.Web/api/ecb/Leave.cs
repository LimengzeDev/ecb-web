using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.ecb
{
	// Token: 0x0200006F RID: 111
	public class Leave
	{
		// Token: 0x06000489 RID: 1161 RVA: 0x00069598 File Offset: 0x00067798
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			if (text2 != null)
			{
				if (!(text2 == "getClassLeaveList"))
				{
					if (!(text2 == "getClassLeave"))
					{
						if (!(text2 == "submitLeave"))
						{
							if (!(text2 == "getJanitorLeaveList"))
							{
								if (!(text2 == "getJanitorLeaveDetails"))
								{
									if (text2 == "addJanitorLeave")
									{
										this.addJanitorLeave(context);
									}
								}
								else
								{
									this.getJanitorLeaveDetails(context);
								}
							}
							else
							{
								this.getJanitorLeaveList(context);
							}
						}
						else
						{
							this.submitLeave(context);
						}
					}
					else
					{
						this.getClassLeave(context);
					}
				}
				else
				{
					this.getClassLeaveList(context);
				}
			}
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00069650 File Offset: 0x00067850
		private void getClassLeaveList(HttpContext context)
		{
			int num = 10;
			int value = 1;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["userId"];
			string text2 = context.Request.QueryString["pageSize"];
			string text3 = context.Request.QueryString["currentPageIndex"];
			if (!string.IsNullOrEmpty(text2) && text2 != "0")
			{
				int.TryParse(text2, out num);
			}
			if (!string.IsNullOrEmpty(text3) && text3 != "0")
			{
				int.TryParse(text3, out value);
			}
			Guid guid;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out guid))
			{
				int num2 = this.bllInterface.GetRecordCount("JC_Leaves", " UserID='" + guid + "'");
				num2 = (int)Math.Ceiling((double)num2 / (double)num);
				DataTable dataTable = this.bllInterface.GetListByPage("a.*,s.StudentName,d.DictText", "dbo.JC_Leaves a LEFT JOIN dbo.JC_StudentInfos s ON a.UserID=s.ID LEFT JOIN dbo.Site_Dictionary d ON d.DictTypeId=64 AND a.LeaveTypeCode=d.DictValue", " UserID='" + guid + "'", "ISNULL(IsPassDate,'2099') desc,begintime desc ", Convert.ToInt32(Convert.ToInt32(value) - 1) * num + 1, Convert.ToInt32(Convert.ToInt32(value)) * num).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					actionResult.data = dataTable;
					actionResult.pageCount = num2;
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
			context.Response.Write(JsonConvert.SerializeObject(actionResult, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x00069834 File Offset: 0x00067A34
		private void getClassLeave(HttpContext context)
		{
			DateTime now = DateTime.Now;
			ActionResult actionResult = new ActionResult();
			List<Leave.LeaveInfo> list = new List<Leave.LeaveInfo>();
			string text = context.Request.QueryString["id"];
			string text2 = context.Request.QueryString["datetime"];
			if (!string.IsNullOrEmpty(text2))
			{
				DateTime.TryParse(text2, out now);
			}
			Guid guid;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out guid))
			{
				DataTable dataTable = this.bllInterface.GetList("*", "dbo.JC_Leaves a LEFT JOIN dbo.JC_StudentInfos s ON a.UserID=s.ID LEFT JOIN dbo.Site_Dictionary d ON d.DictTypeId=64 AND a.LeaveTypeCode=d.DictValue", string.Concat(new object[]
				{
					" a.ClassID='",
					guid,
					"' AND BeginTime>='",
					now.ToString("yyyy-MM-dd"),
					"' AND '",
					now.ToString("yyyy-MM-dd 23:59:59"),
					"'>=EndTime"
				}), "StudentName DESC").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						list.Add(new Leave.LeaveInfo
						{
							UserName = dataRow["StudentName"].ToString(),
							LeaveReason = dataRow["LeaveReason"].ToString(),
							BeginTime = Convert.ToDateTime(dataRow["BeginTime"].ToString()).ToString("yyyy-MM-dd HH:mm:ss"),
							EndTime = Convert.ToDateTime(dataRow["EndTime"].ToString()).ToString("yyyy-MM-dd HH:mm:ss"),
							LeaveType = dataRow["DictText"].ToString()
						});
						if (list.Count > 0)
						{
							actionResult.data = list;
							actionResult.code = true;
						}
						else
						{
							actionResult.code = false;
						}
					}
				}
				else
				{
					actionResult.code = false;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x00069ACC File Offset: 0x00067CCC
		private void submitLeave(HttpContext context)
		{
			string text = "0";
			string text2 = context.Request.Form["userId"];
			string leaveTypeCode = context.Request.Form["typeId"];
			string text3 = context.Request.Form["beginTime"];
			string text4 = context.Request.Form["endTime"];
			string leaveReason = context.Request.Form["leaveReason"];
			DateTime now = DateTime.Now;
			DateTime now2 = DateTime.Now;
			if (!string.IsNullOrEmpty(text2))
			{
				this.modelStudent = this.bllStudent.GetModel(new Guid(text2));
				if (this.modelStudent != null)
				{
					if (!string.IsNullOrEmpty(text3))
					{
						DateTime.TryParse(text3, out now);
					}
					if (!string.IsNullOrEmpty(text4))
					{
						DateTime.TryParse(text4, out now2);
					}
					ECB.API.Model.JC_Leaves jc_Leaves = new ECB.API.Model.JC_Leaves();
					jc_Leaves.ID = Guid.NewGuid();
					jc_Leaves.SchoolColumnID = this.modelStudent.ColumnId;
					jc_Leaves.SchoolColumnPath = this.modelStudent.ColumnPath;
					jc_Leaves.GradeID = this.modelStudent.GradeID;
					jc_Leaves.ClassID = this.modelStudent.ClassID;
					ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(this.modelStudent.ColumnId));
					if (curTerm != null)
					{
						jc_Leaves.TermID = curTerm.ID;
					}
					jc_Leaves.UserID = this.modelStudent.ID;
					jc_Leaves.UserTypeCode = "4";
					jc_Leaves.LeaveTypeCode = leaveTypeCode;
					jc_Leaves.LeaveReason = leaveReason;
					jc_Leaves.BeginTime = new DateTime?(now);
					jc_Leaves.EndTime = new DateTime?(now2);
					if (new ECB.API.BLL.JC_Leaves().Add(jc_Leaves))
					{
						text = "1";
						ECB.API.Model.JC_ClassInfos model = this.bll_ClassInfos.GetModel(jc_Leaves.ClassID);
						if (model != null && !string.IsNullOrEmpty(model.TeacherNo))
						{
							string msg_content = string.Concat(new object[]
							{
								"{\"content\":\"",
								model.ClassName,
								"  ",
								this.modelStudent.StudentName,
								"的请假申请。\",\"url\":\"/htmls/app-list/student-leave-check.html?id=",
								jc_Leaves.ID,
								"\",\"pcUrl\":\"\"}"
							});
							this.modelxy_app_msg = new ECB.API.Model.xy_app_msg();
							this.modelxy_app_msg.id = Guid.NewGuid();
							this.modelxy_app_msg.cateId = "01";
							this.modelxy_app_msg.catePath = "01";
							this.modelxy_app_msg.businessId = jc_Leaves.ID.ToString();
							this.modelxy_app_msg.send_time = new DateTime?(DateTime.Now);
							this.modelxy_app_msg.send_userId = this.modelStudent.ID;
							this.modelxy_app_msg.msg_type = new int?(2);
							this.modelxy_app_msg.receive_type = new int?(2);
							this.modelxy_app_msg.receive_num = new int?(1);
							this.modelxy_app_msg.msg_title = "请假申请";
							this.modelxy_app_msg.msg_content = model.ClassName + "  " + this.modelStudent.StudentName + "的请假申请。";
							this.bllxy_app_msg.Add(this.modelxy_app_msg);
							this.modelxy_app_msg_receive = new ECB.API.Model.xy_app_msg_receive();
							this.modelxy_app_msg_receive.id = Guid.NewGuid();
							this.modelxy_app_msg_receive.msgId = this.modelxy_app_msg.id;
							this.modelxy_app_msg_receive.cateId = this.modelxy_app_msg.cateId;
							this.modelxy_app_msg_receive.catePath = this.modelxy_app_msg.catePath;
							this.modelxy_app_msg_receive.userId = new ECB.API.BLL.UserInfos().GetModelByUserNo(model.TeacherNo).UserID;
							this.modelxy_app_msg_receive.msg_title = this.modelxy_app_msg.msg_title;
							this.modelxy_app_msg_receive.msg_content = msg_content;
							this.modelxy_app_msg_receive.send_time = this.modelxy_app_msg.send_time;
							this.bllxy_app_msg_receive.Add(this.modelxy_app_msg_receive);
						}
					}
					else
					{
						text = "0";
					}
				}
			}
			context.Response.Write(text.ToString());
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x00069F68 File Offset: 0x00068168
		private void getJanitorLeaveList(HttpContext context)
		{
			int num = 15;
			int pageIndex = 1;
			ActionResult actionResult = new ActionResult();
			string s = context.Request.QueryString["columnId"];
			string text = context.Request.QueryString["date"];
			string text2 = context.Request.QueryString["pageSize"];
			string text3 = context.Request.QueryString["page"];
			if (!string.IsNullOrEmpty(text2) && text2 != "0")
			{
				int.TryParse(text2, out num);
			}
			if (!string.IsNullOrEmpty(text3) && text3 != "0")
			{
				int.TryParse(text3, out pageIndex);
			}
			int num2;
			if (int.TryParse(s, out num2))
			{
				string showField = "a.*,b.Id as passId,b.Photo,b.SignTime,c.Photo as StudentPhoto,c.StudentName,d.ClassName,case when a.EndTime<GETDATE() then 0 else 1 end as expired ";
				string text4 = "JC_Leaves a";
				text4 = text4 + " left join ecb_kq_class_student b on a.UserID=b.UserId and a.BeginTime<=b.SignTime and a.EndTime>=b.SignTime and Status=" + Convert.ToInt32(CommonEnums.kq_Status.leave);
				text4 += " left join JC_StudentInfos c on a.UserID=c.ID";
				text4 += " left join JC_ClassInfos d on a.ClassID=d.ID";
				string text5 = "a.IsPass=1";
				if (text != "")
				{
					string text6 = text5;
					text5 = string.Concat(new string[]
					{
						text6,
						" and CONVERT(varchar(10),a.BeginTime,23)<='",
						text,
						"' and CONVERT(varchar(10),a.EndTime,23)>='",
						text,
						"' "
					});
				}
				string orderField = "case when a.EndTime<GETDATE() then 0 else 1 end desc,case when b.Id is null then 0 else 1 end,SignTime desc,BeginTime desc";
				int count = GetRecordByPageOrder.GetCount(text4, text5, null);
				int pageCount = (int)Math.Ceiling((double)count / (double)num);
				DataTable dataTable = GetRecordByPageOrder.GetList(text4, num, pageIndex, showField, text5, orderField, null).Tables[0];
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
			context.Response.Write(JsonConvert.SerializeObject(actionResult, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x0006A1AC File Offset: 0x000683AC
		private void getJanitorLeaveDetails(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["Id"];
			string text2 = context.Request.QueryString["passId"];
			Guid guid;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out guid))
			{
				string fldName = " a.*,b.DictText,c.ClassName,d.StudentName ";
				string text3 = " JC_Leaves a left join Site_Dictionary b on a.LeaveTypeCode=b.DictValue and b.DictTypeId=64 ";
				text3 += " left join JC_ClassInfos c on a.ClassID=c.ID left join JC_StudentInfos d on a.UserID=d.ID";
				string strWhere = "a.ID='" + text + "'";
				DataTable dataTable = GetRecordByPageOrder.GetModel(text3, fldName, strWhere, null).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					actionResult.data = dataTable;
					actionResult.code = true;
					if (text2 != "null")
					{
						actionResult.obj = new ECB.API.BLL.ecb_kq_class_student().GetModel(new Guid(text2));
					}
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
			context.Response.Write(JsonConvert.SerializeObject(actionResult, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x0006A2F4 File Offset: 0x000684F4
		private void addJanitorLeave(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			actionResult.msg = "";
			string text = context.Request.Form["no"];
			string text2 = context.Request.Form["submitType"];
			actionResult.obj = text2;
			if (!string.IsNullOrEmpty(text))
			{
				string text3 = text2;
				if (text3 != null)
				{
					if (!(text3 == "4"))
					{
						if (!(text3 == "1") && !(text3 == "3"))
						{
							if (text3 == "2")
							{
								Guid guid;
								if (Guid.TryParse(text, out guid))
								{
									this.modelStudent = this.bllStudent.GetModel(guid);
									this.model_Membership = this.bll_Membership.GetModel(guid);
								}
								else if (text.Split(new char[]
								{
									'|'
								}).Length == 2)
								{
									string username = text.Split(new char[]
									{
										'|'
									})[0];
									string password = text.Split(new char[]
									{
										'|'
									})[1];
									if (Membership.ValidateUser(username, password))
									{
										MembershipUser user = Membership.GetUser(username);
										this.modelStudent = this.bllStudent.GetModel(new Guid(user.ProviderUserKey.ToString()));
										this.model_Membership = this.bll_Membership.GetModel(new Guid(user.ProviderUserKey.ToString()));
									}
									else
									{
										actionResult.msg = "用户名密码错误！";
									}
								}
							}
						}
						else
						{
							DataTable dataTable = new ECB.API.BLL.ecb_iccard_bind().GetList("CardNo='" + text + "'").Tables[0];
							if (dataTable.Rows.Count > 0)
							{
								this.modelStudent = this.bllStudent.GetModel(new Guid(dataTable.Rows[0]["UserId"].ToString()));
								this.model_Membership = this.bll_Membership.GetModel(new Guid(dataTable.Rows[0]["UserId"].ToString()));
							}
						}
					}
					else
					{
						this.modelStudent = this.bllStudent.GetModel(new Guid(text.Replace("_", "-")));
						this.model_Membership = this.bll_Membership.GetModel(new Guid(text.Replace("_", "-")));
					}
				}
			}
			if (this.modelStudent != null && this.model_Membership != null)
			{
				DataTable dataTable2 = new ECB.API.BLL.JC_Leaves().GetList("UserID='" + this.modelStudent.ID + "' and BeginTime<GETDATE() and EndTime>GETDATE() ").Tables[0];
				if (dataTable2.Rows.Count > 0)
				{
					string str = dataTable2.Rows[0][0].ToString();
					if (dataTable2.Select("IsPass=1").Count<DataRow>() > 0)
					{
						str = dataTable2.Select("IsPass=1")[0][0].ToString();
					}
					string fldName = " a.*,b.DictText,c.ClassName,d.StudentName,e.Id as passId,e.SignTime ";
					string text4 = " JC_Leaves a left join Site_Dictionary b on a.LeaveTypeCode=b.DictValue and b.DictTypeId=64 ";
					text4 += " left join JC_ClassInfos c on a.ClassID=c.ID left join JC_StudentInfos d on a.UserID=d.ID";
					text4 = text4 + " left join ecb_kq_class_student e on a.UserID=e.UserId and a.BeginTime<=e.SignTime and a.EndTime>=e.SignTime and Status=" + Convert.ToInt32(CommonEnums.kq_Status.leave);
					string strWhere = "a.ID='" + str + "'";
					DataTable dataTable3 = GetRecordByPageOrder.GetModel(text4, fldName, strWhere, null).Tables[0];
					if (dataTable3.Rows.Count > 0)
					{
						actionResult.data = dataTable3;
						actionResult.code = true;
						string a = dataTable3.Rows[0]["IsPass"].ToString();
						if (string.IsNullOrEmpty(dataTable3.Rows[0]["passId"].ToString()))
						{
							if (a == "True")
							{
								ECB.API.Model.ecb_kq_class_student ecb_kq_class_student = new ECB.API.Model.ecb_kq_class_student();
								ecb_kq_class_student.Id = Guid.NewGuid();
								ecb_kq_class_student.ColumnId = this.modelStudent.ColumnId.Value;
								ecb_kq_class_student.ColumnPath = this.modelStudent.ColumnPath;
								ecb_kq_class_student.UserId = this.modelStudent.ID;
								ecb_kq_class_student.SignTime = new DateTime?(DateTime.Now);
								ecb_kq_class_student.ClassId = this.modelStudent.ClassID;
								ecb_kq_class_student.SubjectCode = "0";
								ecb_kq_class_student.Status = Convert.ToInt32(CommonEnums.kq_Status.leave);
								ecb_kq_class_student.ClassNum = 0;
								ecb_kq_class_student.Photo = new Attendance().SaveImg(ecb_kq_class_student.ColumnId, context.Request.Form["img"], ecb_kq_class_student.UserId);
								ecb_kq_class_student.PlaceId = default(Guid);
								if (new ECB.API.BLL.ecb_kq_class_student().Add(ecb_kq_class_student))
								{
									actionResult.msg = "请假离校";
								}
								else
								{
									actionResult.code = false;
									actionResult.msg = "请假离校失败";
								}
							}
							else
							{
								actionResult.msg = "请假未经班主任审核，不得离校！！！";
							}
						}
						else
						{
							actionResult.msg = dataTable3.Rows[0]["StudentName"].ToString() + "同学" + dataTable3.Rows[0]["SignTime"].ToString() + "已进行离校操作";
						}
					}
					else
					{
						actionResult.code = false;
						actionResult.msg = "获取请假信息失败";
					}
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "没有请假信息";
				}
			}
			else
			{
				actionResult.code = false;
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x04000209 RID: 521
		private ECB.API.BLL.UserInfos bll_User = new ECB.API.BLL.UserInfos();

		// Token: 0x0400020A RID: 522
		private ECB.API.Model.UserInfos model_User = new ECB.API.Model.UserInfos();

		// Token: 0x0400020B RID: 523
		private ECB.API.BLL.aspnet_Membership bll_Membership = new ECB.API.BLL.aspnet_Membership();

		// Token: 0x0400020C RID: 524
		private ECB.API.Model.aspnet_Membership model_Membership;

		// Token: 0x0400020D RID: 525
		private ECB.API.BLL.JC_ClassInfos bll_ClassInfos = new ECB.API.BLL.JC_ClassInfos();

		// Token: 0x0400020E RID: 526
		private ECB.API.Model.JC_ClassInfos model_ClassInfos = new ECB.API.Model.JC_ClassInfos();

		// Token: 0x0400020F RID: 527
		private ECB.API.BLL.JC_StudentInfos bllStudent = new ECB.API.BLL.JC_StudentInfos();

		// Token: 0x04000210 RID: 528
		private ECB.API.Model.JC_StudentInfos modelStudent;

		// Token: 0x04000211 RID: 529
		private ECB.API.Model.xy_app_msg modelxy_app_msg = new ECB.API.Model.xy_app_msg();

		// Token: 0x04000212 RID: 530
		private ECB.API.BLL.xy_app_msg bllxy_app_msg = new ECB.API.BLL.xy_app_msg();

		// Token: 0x04000213 RID: 531
		private ECB.API.Model.xy_app_msg_receive modelxy_app_msg_receive = new ECB.API.Model.xy_app_msg_receive();

		// Token: 0x04000214 RID: 532
		private ECB.API.BLL.xy_app_msg_receive bllxy_app_msg_receive = new ECB.API.BLL.xy_app_msg_receive();

		// Token: 0x04000215 RID: 533
		private ECB.API.Model.xy_app_msg_cate modelxy_app_msg_cate = new ECB.API.Model.xy_app_msg_cate();

		// Token: 0x04000216 RID: 534
		private ECB.API.BLL.xy_app_msg_cate bllxy_app_msg_cate = new ECB.API.BLL.xy_app_msg_cate();

		// Token: 0x04000217 RID: 535
		private Interface bllInterface = new Interface();

		// Token: 0x02000070 RID: 112
		public class LeaveInfo
		{
			// Token: 0x04000218 RID: 536
			public string UserName;

			// Token: 0x04000219 RID: 537
			public string LeaveReason;

			// Token: 0x0400021A RID: 538
			public string BeginTime;

			// Token: 0x0400021B RID: 539
			public string EndTime;

			// Token: 0x0400021C RID: 540
			public string LeaveType;
		}
	}
}
