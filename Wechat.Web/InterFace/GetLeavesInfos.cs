using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Call;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace Wechat.Web.InterFace
{
	// Token: 0x02000013 RID: 19
	public class GetLeavesInfos : IHttpHandler
	{
		// Token: 0x0600004C RID: 76 RVA: 0x000091FC File Offset: 0x000073FC
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "javascript/json";
			this.UserId = new Guid(this.ac.UserId);
			if (!string.IsNullOrEmpty(context.Request["type"]))
			{
				string text = context.Request["type"];
				switch (text)
				{
				case "getinfos":
					context.Response.Write(this.GetLeaves(context));
					break;
				case "detailinfo":
					context.Response.Write(this.GetDetailInfo(context));
					break;
				case "saveinfo":
					context.Response.Write(this.SaveInfos(context));
					break;
				case "editdata":
					context.Response.Write(this.GetEditInfo(context));
					break;
				case "firstdata":
					context.Response.Write(this.InitData(context));
					break;
				case "pass":
					context.Response.Write(this.PassLeaves(context));
					break;
				}
			}
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00009378 File Offset: 0x00007578
		private string PassLeaves(HttpContext context)
		{
			string result;
			if (string.IsNullOrEmpty(context.Request["id"]))
			{
				result = "{\"resault\":\"参数错误！\"}";
			}
			else
			{
				string text = context.Request.Form["result"];
				if (this.ac.RoleLevel.Contains(6.ToString()))
				{
					this.modelLeaves = this.bllLeaves.GetModel(new Guid(context.Request["id"]));
					this.modelLeaves.IsPass = text.Equals("1");
					this.modelLeaves.IsPassBy = new Guid(DESEncrypt.Decrypt(context.Request["UserId"]));
					this.modelLeaves.IsPassDate = new DateTime?(DateTime.Now);
					if (this.bllLeaves.Update(this.modelLeaves))
					{
						if (this.modelLeaves.IsInnerNote)
						{
						}
						QyNewsMessage qyNewsMessage = new QyNewsMessage();
						QyArticlesNews qyArticlesNews = new QyArticlesNews();
						YunEdu.BLL.JC_FamilyInfos jc_FamilyInfos = new YunEdu.BLL.JC_FamilyInfos();
						DataTable dataTable = this.bllmodule_m.GetModule(CodeTable.AdminRoleLevel.Students.ToString(), this.ac.modelAreaUser.ColumnID, "ModuleUrl like '/m/yun/m_Leaves_detail.html%'").Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							string text2 = dataTable.Rows[0]["ParentModuleId"].ToString();
							string text3 = DESEncrypt.Encrypt(text2);
							string userName = this.bllUser.GetModel(this.modelLeaves.UserID).UserName;
							qyArticlesNews.title = (this.modelLeaves.IsPass ? "请假审核通过!" : "请假审核不通过");
							qyArticlesNews.description = "你的请假申请已审核，审核结果为" + (this.modelLeaves.IsPass ? "通过" : "不通过") + "。";
							qyArticlesNews.picurl = "http://" + HttpContext.Current.Request.Url.Authority + "/m/images/leave.jpg";
							qyArticlesNews.url = string.Concat(new object[]
							{
								HttpContext.Current.Request.Url.Authority,
								"/m/yun/m_Leaves_detail.html?t=",
								text3,
								"&MenuId=",
								text3,
								"&category=yun&ctlId=btnDetail&id=",
								this.modelLeaves.ID
							});
							qyNewsMessage.news.articles.Add(qyArticlesNews);
							qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.我的请假, "");
							qyNewsMessage.touser = userName;
							qyNewsMessage.toparty = null;
							qyNewsMessage.totag = null;
							QySendMessageResult qySendMessageResult = this._messageApi.SendMessage(qyNewsMessage);
						}
						DataTable dataTable2 = this.bllmodule_m.GetModule(CodeTable.AdminRoleLevel.Parents.ToString(), this.ac.modelAreaUser.ColumnID, "ModuleUrl like '/m/yun/m_Leaves_detail.html%'").Tables[0];
						if (dataTable2.Rows.Count > 0)
						{
							List<string> list = new List<string>();
							DataTable dataTable3 = jc_FamilyInfos.GetListByStudentId(this.modelLeaves.UserID).Tables[0];
							if (dataTable3 != null && dataTable3.Rows.Count > 0)
							{
								foreach (object obj in dataTable3.Rows)
								{
									DataRow dataRow = (DataRow)obj;
									list.Add(dataRow["UserName"].ToString());
								}
							}
							qyArticlesNews.title = (this.modelLeaves.IsPass ? "请假审核通过!" : "请假审核不通过");
							qyArticlesNews.description = string.Concat(new string[]
							{
								"您的小孩",
								this.bllUser.GetCName(this.modelLeaves.UserID),
								"的请假申请已审核，审核结果为",
								this.modelLeaves.IsPass ? "通过" : "不通过",
								"。"
							});
							qyArticlesNews.picurl = "http://" + HttpContext.Current.Request.Url.Authority + "/m/images/leave.jpg";
							string text2 = dataTable2.Rows[0]["ParentModuleId"].ToString();
							string text3 = DESEncrypt.Encrypt(text2);
							qyArticlesNews.url = string.Concat(new object[]
							{
								HttpContext.Current.Request.Url.Authority,
								"/m/yun/m_Leaves_detail.html?t=",
								text3,
								"&MenuId=",
								text3,
								"&category=yun&ctlId=btnDetail&id=",
								this.modelLeaves.ID
							});
							qyNewsMessage.news.articles.Add(qyArticlesNews);
							qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.我的请假, "");
							qyNewsMessage.touser = string.Join("|", list);
							QySendMessageResult qySendMessageResult = this._messageApi.SendMessage(qyNewsMessage);
						}
						result = "{\"resault\":\"success\"}";
					}
					else
					{
						result = "{\"resault\":\"提交失败！\"}";
					}
				}
				else
				{
					result = "{\"resault\":\"只有教师有权审核！\"}";
				}
			}
			return result;
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00009934 File Offset: 0x00007B34
		private string SaveInfos(HttpContext context)
		{
			if (context.Request["ID"] != "null" && context.Request["ID"] != "")
			{
				this.modelLeaves = this.bllLeaves.GetModel(new Guid(context.Request["ID"]));
				this.modelLeaves.LeaveTypeCode = context.Request["LeaveTypeCode"];
				this.modelLeaves.LeaveReason = context.Request["LeaveReason"];
				this.modelLeaves.BeginTime = new DateTime?(Convert.ToDateTime(context.Request["BeginTime"]));
				this.modelLeaves.EndTime = new DateTime?(Convert.ToDateTime(context.Request["EndTime"]));
				if (this.bllLeaves.Update(this.modelLeaves))
				{
					return "{\"resault\":\"success\"}";
				}
			}
			else
			{
				if (context.Request.Cookies["RoleLevel"] == null)
				{
					return "{\"resault\":\"您没有权限！\"}";
				}
				string[] source = DESEncrypt.Decrypt(context.Request.Cookies["RoleLevel"].Value).Split(new char[]
				{
					','
				});
				if (!source.Contains(7.ToString()))
				{
					return "{\"resault\":\"只有学生才能添加请假！\"}";
				}
				string userName = this.bllUser.GetModel(this.UserId).UserName;
				this.modeStudent = this.bllStudent.GetModelByUserName(userName);
				DataTable dataTable = this.bllTerm.GetList("IsCurrentTerm=1 and SchoolColumnId=" + this.modeStudent.ColumnId).Tables[0];
				if (dataTable.Rows.Count == 0)
				{
					return "{\"resault\":\"所在学校没有当前学期！\"}";
				}
				this.modelLeaves.ID = Guid.NewGuid();
				this.modelLeaves.SchoolColumnID = this.modeStudent.ColumnId;
				this.modelLeaves.SchoolColumnPath = this.modeStudent.ColumnPath;
				this.modelLeaves.GradeID = this.modeStudent.GradeID;
				this.modelLeaves.ClassID = this.modeStudent.ClassID;
				this.modelLeaves.TermID = new Guid(dataTable.Rows[0]["ID"].ToString());
				this.modelLeaves.UserID = this.UserId;
				this.modelLeaves.UserTypeCode = "4";
				this.modelLeaves.LeaveTypeCode = context.Request["LeaveTypeCode"];
				this.modelLeaves.LeaveReason = context.Request["LeaveReason"];
				this.modelLeaves.BeginTime = new DateTime?(Convert.ToDateTime(context.Request["BeginTime"]));
				this.modelLeaves.EndTime = new DateTime?(Convert.ToDateTime(context.Request["EndTime"]));
				this.modelLeaves.IsPass = false;
				this.modelLeaves.IsSmsNote = false;
				this.modelLeaves.IsInnerNote = false;
				this.modelLeaves.SchoolYear = this.ac.ModelTermInfos(this.modeStudent.ColumnId.ToString()).SchoolYear;
				if (this.bllLeaves.Add(this.modelLeaves))
				{
					YunEdu.Model.JC_ClassInfos model = this.bllClass.GetModel(this.modelLeaves.ClassID);
					if (model != null && !string.IsNullOrEmpty(model.TeacherNo))
					{
						if (this.modelLeaves.IsInnerNote)
						{
							YunEdu.Model.UserInfos modelByUserNo = this.bllUserInfos.GetModelByUserNo(model.TeacherNo);
							if (modelByUserNo != null)
							{
							}
						}
						QyNewsMessage qyNewsMessage = new QyNewsMessage();
						QyArticlesNews qyArticlesNews = new QyArticlesNews();
						string teacherNo = model.TeacherNo;
						qyArticlesNews.title = "请假申请";
						qyArticlesNews.description = this.bllClass.GetModel(this.modeStudent.ClassID).ClassName + " " + this.modeStudent.StudentName + "的请假申请。";
						qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/leave.jpg";
						qyArticlesNews.url = context.Request.Url.Authority + "/m/yun/m_TeacherLeaves.html?MenuId=" + DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/yun/m_TeacherLeaves.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
						qyNewsMessage.news.articles.Add(qyArticlesNews);
						qyNewsMessage.agentid = "10";
						qyNewsMessage.touser = teacherNo;
						qyNewsMessage.toparty = null;
						qyNewsMessage.totag = null;
						QySendMessageResult qySendMessageResult = this._messageApi.SendMessage(qyNewsMessage);
						return "{\"resault\":\"success\"}";
					}
				}
			}
			return "{\"resault\":\"fail\"}";
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00009EDC File Offset: 0x000080DC
		private string InitData(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (this.ac.RoleLevel.Contains(7.ToString()))
			{
				stringBuilder.Append(" and DictText != '产假'");
			}
			YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
			DataTable value = site_Dictionary.GetList("DictTypeId=64" + stringBuilder.ToString()).Tables[0];
			return JsonConvert.SerializeObject(value);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00009F54 File Offset: 0x00008154
		private string GetEditInfo(HttpContext context)
		{
			string text = context.Request["id"];
			string result;
			if (!string.IsNullOrEmpty(text))
			{
				this.modelLeaves = this.bllLeaves.GetModel(new Guid(text));
				result = JsonConvert.SerializeObject(this.modelLeaves);
			}
			else
			{
				result = "{}";
			}
			return result;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00009FAC File Offset: 0x000081AC
		private string GetDetailInfo(HttpContext context)
		{
			string arg = context.Request["id"];
			DataTable dataTable = GetRecordByPageOrder.GetListByVW("JC_Leaves a left join JC_ClassInfos b on a.ClassId=b.ID left join Site_Dictionary c on a.LeaveTypeCode=c.DictValue and c.DictTypeId=64", 1, "a.ID,IsPass,b.ClassName,c.DictText LeaveType, UserId,IsPassBy,IsPassDate,IsSmsNote,IsInnerNote,LeaveReason,\r\n                                                        case WHEN BeginTime is null then '' else Convert(varchar(30),BeginTime,20) END BeginTime,\r\n                                                        case WHEN EndTime is null then '' else Convert(varchar(30),EndTime,20) END EndTime,\r\n                                                        case WHEN IsPassDate is null then '' else Convert(varchar(30),IsPassDate,20) END IsPassDate", string.Format("a.ID='{0}'", arg), "BeginTime DESC", null).Tables[0];
			dataTable.Columns.Add("Name", Type.GetType("System.String"));
			dataTable.Columns.Add("PassBy", Type.GetType("System.String"));
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (dataRow["UserId"] != DBNull.Value)
				{
					dataRow["Name"] = this.bllUser.GetCName(new Guid(dataRow["UserId"].ToString()));
				}
				if (dataRow["IsPassBy"] != DBNull.Value)
				{
					dataRow["PassBy"] = this.bllUser.GetCName(new Guid(dataRow["IsPassBy"].ToString()));
				}
			}
			return JsonConvert.SerializeObject(dataTable);
		}

		// Token: 0x06000052 RID: 82 RVA: 0x0000A128 File Offset: 0x00008328
		private string GetLeaves(HttpContext context)
		{
			int num = 5;
			string where = this.GetWhere(context);
			GetLeavesInfos.ListInfos listInfos = new GetLeavesInfos.ListInfos();
			listInfos.totalCount = GetRecordByPageOrder.GetCount("JC_Leaves a", where, null);
			listInfos.totalPages = (int)Math.Ceiling((double)listInfos.totalCount / (double)num);
			int pageIndex = 1;
			if (!string.IsNullOrEmpty(context.Request["page"]))
			{
				pageIndex = int.Parse(context.Request["page"]);
			}
			DataTable dataTable = GetRecordByPageOrder.GetList("JC_Leaves a left join JC_ClassInfos b on a.ClassId=b.ID left join Site_Dictionary c on a.LeaveTypeCode=c.DictValue and c.DictTypeId=64", num, pageIndex, "a.ID,IsPass,b.ClassName,c.DictText LeaveType, UserId,LeaveReason,a.IsPassBy,\r\n                                                        case WHEN BeginTime is null then '' else Convert(varchar(30),BeginTime,20) END BeginTime,\r\n                                                        case WHEN EndTime is null then '' else Convert(varchar(30),EndTime,20) END EndTime", where, "BeginTime DESC", null).Tables[0];
			dataTable.Columns.Add("Name", Type.GetType("System.String"));
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (dataRow["UserId"] != DBNull.Value)
				{
					dataRow["Name"] = this.bllUser.GetCName(new Guid(dataRow["UserId"].ToString()));
				}
			}
			listInfos.dt = dataTable;
			return JsonConvert.SerializeObject(listInfos);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x0000A2A0 File Offset: 0x000084A0
		private string GetWhere(HttpContext context)
		{
			YunEdu.BLL.JC_Subjects jc_Subjects = new YunEdu.BLL.JC_Subjects();
			StringBuilder stringBuilder = new StringBuilder("a.UserTypeCode=4");
			if (this.ac.RoleLevel.Contains(7.ToString()))
			{
				stringBuilder.AppendFormat(" and a.UserID='{0}'", this.UserId);
			}
			else if (this.ac.RoleLevel.Contains(8.ToString()))
			{
				YunEdu.BLL.JC_StudentFamily jc_StudentFamily = new YunEdu.BLL.JC_StudentFamily();
				DataSet childs = jc_StudentFamily.GetChilds(new Guid(this.ac.UserId));
				List<string> list = new List<string>();
				if (childs != null && childs.Tables[0].Rows.Count > 0)
				{
					foreach (object obj in childs.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						list.Add("'" + dataRow["StudentId"].ToString() + "'");
					}
					stringBuilder.AppendFormat("and UserId in ({0})", string.Join(",", list));
				}
				else
				{
					stringBuilder.Clear().Append("1=2");
				}
			}
			else if (this.ac.RoleLevel.Contains(6.ToString()))
			{
				stringBuilder.AppendFormat(" and a.ClassID in ({0})", jc_Subjects.GetTeachClassIds(this.ac.modelAreaUser.ColumnID, this.ac.UserName, ""));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000054 RID: 84 RVA: 0x0000A49C File Offset: 0x0000869C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000051 RID: 81
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x04000052 RID: 82
		private YunEdu.BLL.aspnet_Users bllUser = new YunEdu.BLL.aspnet_Users();

		// Token: 0x04000053 RID: 83
		private YunEdu.BLL.JC_Leaves bllLeaves = new YunEdu.BLL.JC_Leaves();

		// Token: 0x04000054 RID: 84
		private YunEdu.Model.JC_Leaves modelLeaves = new YunEdu.Model.JC_Leaves();

		// Token: 0x04000055 RID: 85
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000056 RID: 86
		private YunEdu.Model.JC_StudentInfos modeStudent = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x04000057 RID: 87
		private YunEdu.BLL.aspnet_Membership bllmember = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04000058 RID: 88
		private YunEdu.Model.aspnet_Membership modelmember = new YunEdu.Model.aspnet_Membership();

		// Token: 0x04000059 RID: 89
		private YunEdu.BLL.JC_TermInfos bllTerm = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x0400005A RID: 90
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x0400005B RID: 91
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x0400005C RID: 92
		private YunEdu.BLL.JC_Subjects bllSubject = new YunEdu.BLL.JC_Subjects();

		// Token: 0x0400005D RID: 93
		private QySendMessageApi _messageApi = new QySendMessageApi();

		// Token: 0x0400005E RID: 94
		private YunEdu.BLL.aspnet_Modules_m bllmodule_m = new YunEdu.BLL.aspnet_Modules_m();

		// Token: 0x0400005F RID: 95
		private YunEdu.BLL.JC_MessageRead bllRead = new YunEdu.BLL.JC_MessageRead();

		// Token: 0x04000060 RID: 96
		private YunEdu.BLL.JC_Message bllMsg = new YunEdu.BLL.JC_Message();

		// Token: 0x04000061 RID: 97
		private Guid UserId = Guid.NewGuid();

		// Token: 0x02000014 RID: 20
		private class ListInfos
		{
			// Token: 0x04000062 RID: 98
			public DataTable dt;

			// Token: 0x04000063 RID: 99
			public int totalPages;

			// Token: 0x04000064 RID: 100
			public int totalCount;
		}
	}
}
