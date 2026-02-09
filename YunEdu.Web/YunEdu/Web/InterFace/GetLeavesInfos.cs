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
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace YunEdu.Web.InterFace
{
	// Token: 0x020000F6 RID: 246
	public class GetLeavesInfos : IHttpHandler
	{
		// Token: 0x06000687 RID: 1671 RVA: 0x0008F578 File Offset: 0x0008D778
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "javascript/json";
			this.UserId = new Guid(DESEncrypt.Decrypt(context.Request["UserId"]));
			string key;
			if (!string.IsNullOrEmpty(context.Request["type"]) && (key = context.Request["type"]) != null)
			{
				if (<PrivateImplementationDetails>{124AE444-1146-4B00-AC3A-E07DABCFDF45}.$$method0x6000680-1 == null)
				{
					<PrivateImplementationDetails>{124AE444-1146-4B00-AC3A-E07DABCFDF45}.$$method0x6000680-1 = new Dictionary<string, int>(6)
					{
						{
							"getinfos",
							0
						},
						{
							"detailinfo",
							1
						},
						{
							"saveinfo",
							2
						},
						{
							"editdata",
							3
						},
						{
							"firstdata",
							4
						},
						{
							"pass",
							5
						}
					};
				}
				int num;
				if (<PrivateImplementationDetails>{124AE444-1146-4B00-AC3A-E07DABCFDF45}.$$method0x6000680-1.TryGetValue(key, out num))
				{
					switch (num)
					{
					case 0:
						context.Response.Write(this.GetLeaves(context));
						return;
					case 1:
						context.Response.Write(this.GetDetailInfo(context));
						return;
					case 2:
						context.Response.Write(this.SaveInfos(context));
						return;
					case 3:
						context.Response.Write(this.GetEditInfo(context));
						return;
					case 4:
						context.Response.Write(this.InitData(context));
						return;
					case 5:
						context.Response.Write(this.PassLeaves(context));
						break;
					default:
						return;
					}
				}
			}
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x0008F6E8 File Offset: 0x0008D8E8
		private string PassLeaves(HttpContext context)
		{
			if (string.IsNullOrEmpty(context.Request["id"]))
			{
				return "{\"resault\":\"参数错误！\"}";
			}
			if (context.Request.Cookies["RoleLevel"] == null)
			{
				return "{\"resault\":\"您没有权限！\"}";
			}
			string[] source = DESEncrypt.Decrypt(context.Request.Cookies["RoleLevel"].Value).Split(new char[]
			{
				','
			});
			if (!source.Contains(6.ToString()))
			{
				return "{\"resault\":\"只有教师有权审核！\"}";
			}
			this.modelLeaves = this.bllLeaves.GetModel(new Guid(context.Request["id"]));
			if (this.modelLeaves.IsPass)
			{
				this.modelLeaves.IsPass = false;
				this.modelLeaves.IsPassBy = Guid.Empty;
				this.modelLeaves.IsPassDate = new DateTime?(DateTime.MinValue);
			}
			else
			{
				this.modelLeaves.IsPass = true;
				this.modelLeaves.IsPassBy = new Guid(DESEncrypt.Decrypt(context.Request["UserId"]));
				this.modelLeaves.IsPassDate = new DateTime?(DateTime.Now);
			}
			if (this.bllLeaves.Update(this.modelLeaves))
			{
				if (this.modelLeaves.IsInnerNote)
				{
					this.bllMsg.AddMessage(this.modelLeaves.UserID, CodeTable.MessageType.qing_jia, this.modelLeaves.ID.ToString());
				}
				QyNewsMessage qyNewsMessage = new QyNewsMessage();
				QyArticlesNews qyArticlesNews = new QyArticlesNews();
				string userName = this.bllUser.GetModel(this.modelLeaves.UserID).UserName;
				qyArticlesNews.title = (this.modelLeaves.IsPass ? "请假通过审核啦!" : "请假取消审核");
				qyArticlesNews.description = this.bllUserInfos.GetModelByUserId(this.modelLeaves.IsPassBy).TName + (this.modelLeaves.IsPass ? "审核通过" : "取消审核") + "了你的请假申请。";
				qyArticlesNews.picurl = "http://" + HttpContext.Current.Request.Url.Authority + "/m/images/leave.jpg";
				qyArticlesNews.url = context.Request.Url.Host + "/m/yun/m_StudentLeaves.html?MenuId=" + DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/yun/m_StudentLeaves.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
				qyNewsMessage.news.articles.Add(qyArticlesNews);
				qyNewsMessage.agentid = "11";
				qyNewsMessage.touser = userName;
				qyNewsMessage.toparty = null;
				qyNewsMessage.totag = null;
				this._messageApi.SendMessage(qyNewsMessage);
				return "{\"resault\":\"success\"}";
			}
			return "{\"resault\":\"提交失败！\"}";
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x0008F9DC File Offset: 0x0008DBDC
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
								this.bllMsg.AddMessage(modelByUserNo.UserID, CodeTable.MessageType.qing_jia, this.modelLeaves.ID.ToString());
							}
						}
						QyNewsMessage qyNewsMessage = new QyNewsMessage();
						QyArticlesNews qyArticlesNews = new QyArticlesNews();
						string teacherNo = model.TeacherNo;
						qyArticlesNews.title = "请假申请";
						qyArticlesNews.description = this.bllClass.GetModel(this.modeStudent.ClassID).ClassName + " " + this.modeStudent.StudentName + "的请假申请。";
						qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/leave.jpg";
						qyArticlesNews.url = context.Request.Url.Host + "/m/yun/m_TeacherLeaves.html?MenuId=" + DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/yun/m_TeacherLeaves.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
						qyNewsMessage.news.articles.Add(qyArticlesNews);
						qyNewsMessage.agentid = "10";
						qyNewsMessage.touser = teacherNo;
						qyNewsMessage.toparty = null;
						qyNewsMessage.totag = null;
						this._messageApi.SendMessage(qyNewsMessage);
						return "{\"resault\":\"success\"}";
					}
				}
			}
			return "{\"resault\":\"fail\"}";
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x0008FF20 File Offset: 0x0008E120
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

		// Token: 0x0600068B RID: 1675 RVA: 0x0008FF88 File Offset: 0x0008E188
		private string GetEditInfo(HttpContext context)
		{
			string text = context.Request["id"];
			if (!string.IsNullOrEmpty(text))
			{
				this.modelLeaves = this.bllLeaves.GetModel(new Guid(text));
				return JsonConvert.SerializeObject(this.modelLeaves);
			}
			return "{}";
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x0008FFD8 File Offset: 0x0008E1D8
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
			this.bllRead.ReadMessage(CodeTable.MessageType.qing_jia, dataTable.Rows[0]["ID"].ToString(), new Guid(DESEncrypt.Decrypt(context.Request["UserId"])));
			return JsonConvert.SerializeObject(dataTable);
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x0009016C File Offset: 0x0008E36C
		private string GetLeaves(HttpContext context)
		{
			int num = 5;
			string where = this.GetWhere(context);
			GetLeavesInfos.ListInfos listInfos = new GetLeavesInfos.ListInfos();
			listInfos.totalCount = GetRecordByPageOrder.GetCount("JC_Leaves", where, null);
			listInfos.totalPages = (int)Math.Ceiling((double)listInfos.totalCount / (double)num);
			int pageIndex = 1;
			if (!string.IsNullOrEmpty(context.Request["page"]))
			{
				pageIndex = int.Parse(context.Request["page"]);
			}
			DataTable dataTable = GetRecordByPageOrder.GetList("JC_Leaves a left join JC_ClassInfos b on a.ClassId=b.ID left join Site_Dictionary c on a.LeaveTypeCode=c.DictValue and c.DictTypeId=64", num, pageIndex, "a.ID,IsPass,b.ClassName,c.DictText LeaveType, UserId,LeaveReason,\r\n                                                        case WHEN BeginTime is null then '' else Convert(varchar(30),BeginTime,20) END BeginTime,\r\n                                                        case WHEN EndTime is null then '' else Convert(varchar(30),EndTime,20) END EndTime", where, "BeginTime DESC", null).Tables[0];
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

		// Token: 0x0600068E RID: 1678 RVA: 0x000902C0 File Offset: 0x0008E4C0
		private string GetWhere(HttpContext context)
		{
			YunEdu.BLL.JC_Subjects jc_Subjects = new YunEdu.BLL.JC_Subjects();
			string text = "UserTypeCode=4 ";
			string[] source = null;
			if (context.Request.Cookies["RoleLevel"] != null)
			{
				source = DESEncrypt.Decrypt(context.Request.Cookies["RoleLevel"].Value).Split(new char[]
				{
					','
				});
			}
			if (source.Contains(7.ToString()))
			{
				text += string.Format("and UserId='{0}'", this.UserId.ToString());
			}
			else if (source.Contains(6.ToString()))
			{
				DataTable dataTable = jc_Subjects.GetList(string.Format(" TeacherNo='{0}' ", this.bllUserInfos.GetModelByUserId(this.UserId).UserNo)).Tables[0];
				if (dataTable.Rows.Count == 0)
				{
					return "  1=2";
				}
				StringBuilder stringBuilder = new StringBuilder();
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append("'");
					stringBuilder.Append(dataRow["ClassID"]);
					stringBuilder.Append("' ,");
				}
				string arg = stringBuilder.ToString().Substring(0, stringBuilder.Length - 1);
				text += string.Format(" and ClassID in ({0})", arg);
			}
			return text;
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600068F RID: 1679 RVA: 0x00090468 File Offset: 0x0008E668
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000CED RID: 3309
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x04000CEE RID: 3310
		private YunEdu.BLL.aspnet_Users bllUser = new YunEdu.BLL.aspnet_Users();

		// Token: 0x04000CEF RID: 3311
		private YunEdu.BLL.JC_Leaves bllLeaves = new YunEdu.BLL.JC_Leaves();

		// Token: 0x04000CF0 RID: 3312
		private YunEdu.Model.JC_Leaves modelLeaves = new YunEdu.Model.JC_Leaves();

		// Token: 0x04000CF1 RID: 3313
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000CF2 RID: 3314
		private YunEdu.Model.JC_StudentInfos modeStudent = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x04000CF3 RID: 3315
		private YunEdu.BLL.aspnet_Membership bllmember = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04000CF4 RID: 3316
		private YunEdu.Model.aspnet_Membership modelmember = new YunEdu.Model.aspnet_Membership();

		// Token: 0x04000CF5 RID: 3317
		private YunEdu.BLL.JC_TermInfos bllTerm = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x04000CF6 RID: 3318
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x04000CF7 RID: 3319
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04000CF8 RID: 3320
		private YunEdu.BLL.JC_Subjects bllSubject = new YunEdu.BLL.JC_Subjects();

		// Token: 0x04000CF9 RID: 3321
		private QySendMessageApi _messageApi = new QySendMessageApi();

		// Token: 0x04000CFA RID: 3322
		private YunEdu.BLL.aspnet_Modules_m bllmodule_m = new YunEdu.BLL.aspnet_Modules_m();

		// Token: 0x04000CFB RID: 3323
		private YunEdu.BLL.JC_MessageRead bllRead = new YunEdu.BLL.JC_MessageRead();

		// Token: 0x04000CFC RID: 3324
		private YunEdu.BLL.JC_Message bllMsg = new YunEdu.BLL.JC_Message();

		// Token: 0x04000CFD RID: 3325
		private Guid UserId = Guid.NewGuid();

		// Token: 0x020000F7 RID: 247
		private class ListInfos
		{
			// Token: 0x04000CFE RID: 3326
			public DataTable dt;

			// Token: 0x04000CFF RID: 3327
			public int totalPages;

			// Token: 0x04000D00 RID: 3328
			public int totalCount;
		}
	}
}
