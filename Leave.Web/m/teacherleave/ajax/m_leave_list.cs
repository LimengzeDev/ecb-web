using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using Leave.BLL;
using Leave.Common;
using Leave.Model;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Call;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace Leave.Web.m.teacherleave.ajax
{
	// Token: 0x02000004 RID: 4
	public class m_leave_list : IHttpHandler
	{
		// Token: 0x0600000A RID: 10 RVA: 0x000033A4 File Offset: 0x000015A4
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (context.User.Identity.IsAuthenticated)
			{
				string text = context.Request.QueryString["type"];
				string text2 = text;
				switch (text2)
				{
				case "LeaveList":
					this.GetLeaveList(context);
					break;
				case "getleaveInfo":
					this.GetLeaveInfo(context);
					break;
				case "saveLeaveInfo":
					this.SaveLeaveInfo(context);
					break;
				case "unsubmit":
					this.UnSubmit(context);
					break;
				case "deleteLeave":
					this.DeleteLeave(context);
					break;
				case "getUserInfos":
					this.GetUserInfo(context);
					break;
				case "submitLeave":
					this.SubmitLeave(context);
					break;
				case "resume":
					this.Resume(context);
					break;
				}
			}
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00003804 File Offset: 0x00001A04
		private void GetUserInfo(HttpContext context)
		{
			Leave.BLL.Leave_list leave_list = new Leave.BLL.Leave_list();
			DataSet deptList = leave_list.GetDeptList("a.TeacherNo ='" + this.ac.UserName + "'");
			var value = new
			{
				ColumnId = this.ac.modelAreaUser.ColumnID,
				ColumnPath = this.ac.modelAreaUser.ColumnPath,
				UserId = this.ac.UserId,
				UserName = this.ac.UserName,
				CName = new YunEdu.BLL.aspnet_Users().GetCName(new Guid(this.ac.UserId)),
				Depts = deptList
			};
			context.Response.Write(JsonConvert.SerializeObject(value));
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000038A4 File Offset: 0x00001AA4
		private void GetLeaveList(HttpContext context)
		{
			int num = 7;
			int pageIndex = int.Parse(context.Request.Form["page"]);
			string text = DataSecurity.FilteSQLStrAll(context.Request.Form["keyword"]);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Proposer='" + this.ac.UserId + "'");
			if (!string.IsNullOrEmpty(text))
			{
				stringBuilder.Append(" and Reason like '%" + text + "%'");
			}
			string text2 = "Leave_list a LEFT JOIN aspnet_Membership b ON a.Proposer=b.UserId LEFT JOIN aspnet_Membership c ON a.SubstituteTeacher=c.UserId LEFT JOIN dbo.Leave_Flow_list d ON a.FlowGroupId=d.FlowGroupId AND a.CheckFlowCode=d.FlowCode";
			string showField = "a.Id,b.CName Proposer,a.Reason,a.LeaveBegin,a.LeaveEnd,c.CName SubstituteTeacher,a.StatusCode,ISNULL(d.FlowName,'') FlowName";
			string orderField = "a.CreateTime desc";
			int count = GetRecordByPageOrder.GetCount(text2, stringBuilder.ToString(), null);
			DataTable dataTable = GetRecordByPageOrder.GetList(text2, num, pageIndex, showField, stringBuilder.ToString(), orderField, null).Tables[0];
			dataTable.Columns.Add("StatusName", typeof(string));
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow["StatusName"] = CommonEnum.GetStatusCode(dataRow["StatusCode"].ToString());
			}
			m_leave_list.ListInfos value = new m_leave_list.ListInfos
			{
				dt = dataTable,
				totalCount = count,
				totalPages = (int)Math.Ceiling((double)count / (double)num)
			};
			context.Response.Write(JsonConvert.SerializeObject(value));
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00003A5C File Offset: 0x00001C5C
		private void GetLeaveInfo(HttpContext context)
		{
			Guid id;
			if (Guid.TryParse(context.Request.QueryString["id"], out id))
			{
				Leave.BLL.Leave_list leave_list = new Leave.BLL.Leave_list();
				Leave.Model.Leave_list model = leave_list.GetModel(id);
				var value = new
				{
					Id = model.Id,
					Reason = model.Reason,
					LeaveBegin = model.LeaveBegin.Value.ToString("yyyy-MM-dd "),
					LeaveEnd = model.LeaveEnd.Value.ToString("yyyy-MM-dd "),
					SubstituteTeacher = model.SubstituteTeacher,
					SubstituteTeacherName = new YunEdu.BLL.aspnet_Users().GetCName(model.SubstituteTeacher),
					SubjectNum = model.SubjectNum,
					StatusCode = model.StatusCode,
					days = Convert.ToDateTime(model.LeaveEnd).Subtract(Convert.ToDateTime(model.LeaveBegin)).Days + 1
				};
				context.Response.Write(JsonConvert.SerializeObject(value));
			}
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00003B58 File Offset: 0x00001D58
		private void SaveLeaveInfo(HttpContext context)
		{
			string text = context.Request.Form["id"];
			string s = context.Request.Form["leaveBegin"];
			string s2 = context.Request.Form["leaveEnd"];
			string text2 = context.Request.Form["subjectNum"];
			string g = context.Request.Form["subjectTeacher"];
			string text3 = context.Request.Form["reason"];
			Leave.Model.Leave_list leave_list = new Leave.Model.Leave_list();
			Leave.BLL.Leave_list leave_list2 = new Leave.BLL.Leave_list();
			if (!string.IsNullOrEmpty(text))
			{
				leave_list = leave_list2.GetModel(new Guid(text));
			}
			leave_list.Proposer = new Guid(this.ac.UserId);
			leave_list.ColumnId = new int?(this.ac.modelAreaUser.ColumnID);
			leave_list.ColumnPath = this.ac.modelAreaUser.ColumnPath;
			leave_list.Reason = text3.Trim();
			leave_list.LeaveBegin = new DateTime?(DateTime.Parse(s));
			leave_list.LeaveEnd = new DateTime?(DateTime.Parse(s2));
			if (text2 == "")
			{
				leave_list.SubjectNum = new int?(0);
			}
			else
			{
				leave_list.SubjectNum = new int?(Convert.ToInt32(text2));
			}
			leave_list.SubstituteTeacher = new Guid(g);
			leave_list.StatusCode = 1.ToString();
			leave_list.CheckFlowCode = "";
			leave_list.FlowGroupId = Guid.Empty;
			leave_list.CreateTime = new DateTime?(DateTime.Now);
			bool flag;
			if (!string.IsNullOrEmpty(text))
			{
				flag = leave_list2.Update(leave_list);
			}
			else
			{
				flag = leave_list2.Add(leave_list);
			}
			string s3 = "{\"code\":\"" + flag.ToString().ToLower() + "\"}";
			context.Response.Write(s3);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00003D78 File Offset: 0x00001F78
		private void DeleteLeave(HttpContext context)
		{
			Guid id;
			if (Guid.TryParse(context.Request.QueryString["id"], out id))
			{
				Leave.BLL.Leave_list leave_list = new Leave.BLL.Leave_list();
				string s = "{\"code\":\"" + leave_list.Delete(id).ToString().ToLower() + "\"}";
				context.Response.Write(s);
			}
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00003DE4 File Offset: 0x00001FE4
		private void SubmitLeave(HttpContext context)
		{
			bool flag = false;
			int num = int.Parse(context.Request.QueryString["deptId"]);
			Guid id;
			if (Guid.TryParse(context.Request.QueryString["id"], out id))
			{
				Leave.BLL.Leave_list leave_list = new Leave.BLL.Leave_list();
				Leave.BLL.Leave_check_range leave_check_range = new Leave.BLL.Leave_check_range();
				Leave.BLL.Leave_Flow leave_Flow = new Leave.BLL.Leave_Flow();
				Leave.BLL.Leave_Flow_list leave_Flow_list = new Leave.BLL.Leave_Flow_list();
				Leave.BLL.Leave_check_user leave_check_user = new Leave.BLL.Leave_check_user();
				YunEdu.BLL.JC_TeacherDept jc_TeacherDept = new YunEdu.BLL.JC_TeacherDept();
				Leave.Model.Leave_list model = leave_list.GetModel(id);
				List<YunEdu.Model.JC_TeacherDept> modelList = jc_TeacherDept.GetModelList("DeptId=" + num);
				Leave.Model.Leave_check_range modelBDeptIdy = leave_check_range.GetModelBDeptIdy(num.ToString());
				if (model != null && modelList.Count > 0 && modelBDeptIdy != null)
				{
					Leave.Model.Leave_Flow model2 = leave_Flow.GetModel(modelBDeptIdy.FlowGroupId);
					if (model2 != null && model2.IsEnable && leave_Flow_list.ExistsFlowCode(modelBDeptIdy.FlowGroupId, "201"))
					{
						string text = modelList[0].DeptPath.Split(new char[]
						{
							'|'
						})[0];
						model.FlowGroupId = modelBDeptIdy.FlowGroupId;
						model.DeptId = text;
						model.DeptPath = text;
						model.StatusCode = 2.ToString();
						model.CheckFlowCode = "201";
						flag = leave_list.Update(model);
						string cname = new YunEdu.BLL.aspnet_Users().GetCName(model.Proposer);
						List<string> list = new List<string>();
						DataSet list2 = leave_check_user.GetList(model.FlowGroupId, model.CheckFlowCode);
						if (list2 != null && list2.Tables[0].Rows.Count > 0)
						{
							foreach (object obj in list2.Tables[0].Rows)
							{
								DataRow dataRow = (DataRow)obj;
								list.Add(dataRow["UserName"].ToString());
							}
							QySendMessageApi qySendMessageApi = new QySendMessageApi();
							QyNewsMessage qyNewsMessage = new QyNewsMessage();
							QyArticlesNews qyArticlesNews = new QyArticlesNews();
							qyArticlesNews.title = cname + "申请请假";
							qyArticlesNews.description = string.Concat(new string[]
							{
								cname,
								"申请请假，请假时间为：",
								model.LeaveBegin.Value.ToString("yyyy-MM-dd "),
								"至",
								model.LeaveEnd.Value.ToString("yyyy-MM-dd ")
							});
							qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/leave.png";
							qyArticlesNews.url = string.Concat(new object[]
							{
								"http://",
								context.Request.Url.Authority,
								"/m/teacherleave/m_leave_check_edit.html?id=",
								model.Id
							});
							qyNewsMessage.news.articles.Add(qyArticlesNews);
							qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.我的请假, "");
							qyNewsMessage.touser = string.Join("|", list);
							qyNewsMessage.toparty = null;
							qyNewsMessage.totag = null;
							QySendMessageResult qySendMessageResult = qySendMessageApi.SendMessage(qyNewsMessage);
						}
					}
				}
			}
			string s = "{\"code\":\"" + flag.ToString().ToLower() + "\"}";
			context.Response.Write(s);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000041E0 File Offset: 0x000023E0
		private void UnSubmit(HttpContext context)
		{
			Guid id;
			if (Guid.TryParse(context.Request.QueryString["id"], out id))
			{
				Leave.BLL.Leave_list leave_list = new Leave.BLL.Leave_list();
				Leave.BLL.Leave_check_user leave_check_user = new Leave.BLL.Leave_check_user();
				Leave.Model.Leave_list model = leave_list.GetModel(id);
				model.CheckFlowCode = "";
				model.StatusCode = 1.ToString();
				model.FlowGroupId = Guid.Empty;
				bool flag = leave_list.Update(model);
				try
				{
					string cname = new YunEdu.BLL.aspnet_Users().GetCName(model.Proposer);
					List<string> list = new List<string>();
					DataSet list2 = leave_check_user.GetList(model.FlowGroupId, model.CheckFlowCode);
					if (list2 != null && list2.Tables[0].Rows.Count > 0)
					{
						foreach (object obj in list2.Tables[0].Rows)
						{
							DataRow dataRow = (DataRow)obj;
							list.Add(dataRow["UserName"].ToString());
						}
						QySendMessageApi qySendMessageApi = new QySendMessageApi();
						QySendMessageResult qySendMessageResult = qySendMessageApi.SendMessage(new QyTextMessage
						{
							text = new QyText
							{
								content = cname + "于" + DateTime.Now.ToString("yyyy-MM-dd ") + "取消请假申请。"
							},
							agentid = CommonApi.GetAgentId(AgentList.我的请假, ""),
							touser = string.Join(",", list)
						});
					}
				}
				catch (Exception)
				{
				}
				string s = "{\"code\":\"" + flag.ToString().ToLower() + "\"}";
				context.Response.Write(s);
			}
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00004414 File Offset: 0x00002614
		private void Resume(HttpContext context)
		{
			Guid id;
			if (Guid.TryParse(context.Request.QueryString["id"], out id))
			{
				Leave.BLL.Leave_list leave_list = new Leave.BLL.Leave_list();
				Leave.BLL.Leave_Flow leave_Flow = new Leave.BLL.Leave_Flow();
				Leave.BLL.Leave_Flow_list leave_Flow_list = new Leave.BLL.Leave_Flow_list();
				Leave.BLL.Leave_check_user leave_check_user = new Leave.BLL.Leave_check_user();
				Leave.Model.Leave_list model = leave_list.GetModel(id);
				bool flag = false;
				if (leave_Flow_list.ExistsFlowCode(model.FlowGroupId, "601"))
				{
					model.CheckFlowCode = "601";
					model.StatusCode = 5.ToString();
					flag = leave_list.Update(model);
					try
					{
						string cname = new YunEdu.BLL.aspnet_Users().GetCName(model.Proposer);
						List<string> list = new List<string>();
						DataSet list2 = leave_check_user.GetList(model.FlowGroupId, model.CheckFlowCode);
						if (list2 != null && list2.Tables[0].Rows.Count > 0)
						{
							foreach (object obj in list2.Tables[0].Rows)
							{
								DataRow dataRow = (DataRow)obj;
								list.Add(dataRow["UserName"].ToString());
							}
							QySendMessageApi qySendMessageApi = new QySendMessageApi();
							QyNewsMessage qyNewsMessage = new QyNewsMessage();
							QyArticlesNews qyArticlesNews = new QyArticlesNews();
							qyArticlesNews.title = cname + "销假申请";
							qyArticlesNews.description = cname + "于" + DateTime.Now.ToString("yyyy-MM-dd ") + "申请销假。";
							qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/leave.png";
							qyArticlesNews.url = string.Concat(new object[]
							{
								"http://",
								context.Request.Url.Authority,
								"/m/teacherleave/m_leave_check_edit.html?id=",
								model.Id
							});
							qyNewsMessage.news.articles.Add(qyArticlesNews);
							qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.我的请假, "");
							qyNewsMessage.touser = string.Join(",", list);
							QySendMessageResult qySendMessageResult = qySendMessageApi.SendMessage(qyNewsMessage);
						}
					}
					catch (Exception)
					{
					}
				}
				string s = "{\"code\":\"" + flag.ToString().ToLower() + "\"}";
				context.Response.Write(s);
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000013 RID: 19 RVA: 0x00004708 File Offset: 0x00002908
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000005 RID: 5
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x02000005 RID: 5
		private class ListInfos
		{
			// Token: 0x04000006 RID: 6
			public DataTable dt;

			// Token: 0x04000007 RID: 7
			public int totalPages;

			// Token: 0x04000008 RID: 8
			public int totalCount;
		}
	}
}
