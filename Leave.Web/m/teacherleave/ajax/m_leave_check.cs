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
	// Token: 0x02000002 RID: 2
	public class m_leave_check : IHttpHandler
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (context.User.Identity.IsAuthenticated)
			{
				string text = context.Request.QueryString["type"];
				string text2 = text;
				if (text2 != null)
				{
					if (!(text2 == "LeaveList"))
					{
						if (!(text2 == "getleaveInfo"))
						{
							if (!(text2 == "getUserInfos"))
							{
								if (!(text2 == "submitLeave"))
								{
									if (text2 == "GetIsCheck")
									{
										this.GetIsCheck(context);
									}
								}
								else
								{
									this.SubmitLeave(context);
								}
							}
							else
							{
								this.GetUserInfo(context);
							}
						}
						else
						{
							this.GetLeaveInfo(context);
						}
					}
					else
					{
						this.GetLeaveList(context);
					}
				}
			}
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002120 File Offset: 0x00000320
		private void GetLeaveList(HttpContext context)
		{
			Leave.BLL.Leave_check_user leave_check_user = new Leave.BLL.Leave_check_user();
			Leave.Model.Leave_check_user leave_check_user2 = new Leave.Model.Leave_check_user();
			int num = 7;
			int pageIndex = int.Parse(context.Request.Form["page"]);
			string text = DataSecurity.FilteSQLStrAll(context.Request.Form["keyword"]);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Concat(new object[]
			{
				" (((a.StatusCode='",
				2,
				"' OR a.StatusCode='",
				5,
				"')"
			}));
			stringBuilder.AppendFormat(" AND a.DeptId IN (SELECT DeptId FROM dbo.Leave_check_range L LEFT JOIN Leave_check_user b ON L.FlowGroupId=b.FlowGroupId WHERE CheckUserId='{0}'  AND FlowCode = a.CheckFlowCode)) OR a.Id IN (SELECT LeaveId FROM dbo.Leave_check_record WHERE LastEditor='" + this.ac.UserId + "'))", this.ac.UserId);
			if (!string.IsNullOrEmpty(text))
			{
				stringBuilder.Append(" and Reason like '%" + text + "%'");
			}
			string text2 = " Leave_list a LEFT JOIN aspnet_Membership b ON a.Proposer=b.UserId LEFT JOIN aspnet_Membership c ON a.SubstituteTeacher=c.UserId LEFT JOIN dbo.Leave_Flow_list d ON a.FlowGroupId=d.FlowGroupId AND a.CheckFlowCode=d.FlowCode ";
			string showField = "a.Id,b.CName Proposer,a.Reason,a.LeaveBegin,a.LeaveEnd,c.CName SubstituteTeacher,a.StatusCode,ISNULL(d.FlowName,'') FlowName,d.FlowGroupId,a.CheckFlowCode";
			string orderField = "a.CreateTime desc";
			int count = GetRecordByPageOrder.GetCount(text2, stringBuilder.ToString(), null);
			DataTable dataTable = GetRecordByPageOrder.GetList(text2, num, pageIndex, showField, stringBuilder.ToString(), orderField, null).Tables[0];
			dataTable.Columns.Add("StatusName", typeof(string));
			dataTable.Columns.Add("CheckUser", typeof(string));
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow["StatusName"] = CommonEnum.GetStatusCode(dataRow["StatusCode"].ToString());
				if (new Guid(dataRow["FlowGroupId"].ToString()) != Guid.Empty && !string.IsNullOrEmpty(dataRow["CheckFlowCode"].ToString()))
				{
					leave_check_user2 = leave_check_user.GetModelBYFlowGroupId(new Guid(dataRow["FlowGroupId"].ToString()), dataRow["CheckFlowCode"].ToString());
					if (leave_check_user2.CheckUserId == new Guid(this.ac.UserId))
					{
						dataRow["CheckUser"] = "true";
					}
					else
					{
						dataRow["CheckUser"] = "false";
					}
				}
			}
			m_leave_check.ListInfos value = new m_leave_check.ListInfos
			{
				dt = dataTable,
				totalCount = count,
				totalPages = (int)Math.Ceiling((double)count / (double)num)
			};
			context.Response.Write(JsonConvert.SerializeObject(value));
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002894 File Offset: 0x00000A94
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

		// Token: 0x06000004 RID: 4 RVA: 0x00002A6C File Offset: 0x00000C6C
		private void GetUserInfo(HttpContext context)
		{
			Leave.BLL.Leave_list leave_list = new Leave.BLL.Leave_list();
			Leave.Model.Leave_list leave_list2 = new Leave.Model.Leave_list();
			Guid empty = Guid.Empty;
			Guid.TryParse(context.Request.QueryString["id"], out empty);
			leave_list2 = leave_list.GetModel(empty);
			var value = new
			{
				CName = new YunEdu.BLL.aspnet_Users().GetCName(leave_list2.Proposer)
			};
			context.Response.Write(JsonConvert.SerializeObject(value));
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002ADC File Offset: 0x00000CDC
		private void SubmitLeave(HttpContext context)
		{
			Guid empty = Guid.Empty;
			Guid empty2 = Guid.Empty;
			Guid.TryParse(context.Request.QueryString["id"], out empty);
			Guid.TryParse(context.Request.QueryString["subjectTeacher"], out empty2);
			bool flag = false;
			string reason = context.Request.QueryString["Desc"].ToString();
			bool flag2 = bool.Parse(context.Request.QueryString["Status"]);
			if (empty != Guid.Empty)
			{
				Leave.BLL.Leave_check_user leave_check_user = new Leave.BLL.Leave_check_user();
				Leave.BLL.Leave_list leave_list = new Leave.BLL.Leave_list();
				Leave.Model.Leave_list leave_list2 = new Leave.Model.Leave_list();
				Leave.BLL.Leave_check_record leave_check_record = new Leave.BLL.Leave_check_record();
				Leave.Model.Leave_check_record leave_check_record2 = new Leave.Model.Leave_check_record();
				YunEdu.BLL.UserInfos userInfos = new YunEdu.BLL.UserInfos();
				YunEdu.Model.UserInfos userInfos2 = new YunEdu.Model.UserInfos();
				Leave.BLL.Leave_Flow_list leave_Flow_list = new Leave.BLL.Leave_Flow_list();
				leave_list2 = leave_list.GetModel(empty);
				if (leave_list2 != null)
				{
					leave_check_record2 = new Leave.Model.Leave_check_record();
					leave_check_record2.ColumnId = new int?(this.ac.modelAreaUser.ColumnID);
					leave_check_record2.ColumnPath = this.ac.modelAreaUser.ColumnPath;
					leave_check_record2.LeaveId = leave_list2.Id;
					leave_check_record2.LastEditor = new Guid(this.ac.UserId);
					leave_check_record2.LastEditTime = new DateTime?(DateTime.Now);
					leave_check_record2.FlowCode = leave_list2.CheckFlowCode;
					if (flag2)
					{
						if (!leave_Flow_list.Exists(leave_list2.FlowGroupId, leave_list2.CheckFlowCode))
						{
							if (leave_list2.StatusCode == Convert.ToString(5))
							{
								leave_list2.StatusCode = Convert.ToString(6);
							}
							else
							{
								leave_list2.StatusCode = Convert.ToString(3);
							}
						}
						else
						{
							leave_list2.CheckFlowCode = Convert.ToString(Convert.ToInt32(leave_list2.CheckFlowCode) + 1);
						}
						leave_check_record2.CheckResult = true;
					}
					else if (!flag2)
					{
						leave_list2.StatusCode = Convert.ToString(4);
						leave_check_record2.CheckResult = false;
					}
					leave_list2.SubstituteTeacher = empty2;
					leave_check_record2.Reason = reason;
					flag = leave_check_record.Add(leave_check_record2);
					flag = leave_list.Update(leave_list2);
					string cname = new YunEdu.BLL.aspnet_Users().GetCName(leave_list2.Proposer);
					List<string> list = new List<string>();
					DataSet list2 = leave_check_user.GetList(leave_list2.FlowGroupId, leave_list2.CheckFlowCode);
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
							leave_list2.LeaveBegin.Value.ToString("yyyy-MM-dd "),
							"至",
							leave_list2.LeaveEnd.Value.ToString("yyyy-MM-dd ")
						});
						qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/leave.png";
						qyArticlesNews.url = string.Concat(new object[]
						{
							"http://",
							context.Request.Url.Authority,
							"/m/teacherleave/m_leave_check_edit.html?id=",
							leave_list2.Id
						});
						qyNewsMessage.news.articles.Add(qyArticlesNews);
						qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.我的请假, "");
						qyNewsMessage.touser = string.Join(",", list);
						QySendMessageResult qySendMessageResult = qySendMessageApi.SendMessage(qyNewsMessage);
					}
					string userName = new YunEdu.BLL.aspnet_Users().GetUserName(leave_list2.Proposer);
					QySendMessageApi qySendMessageApi2 = new QySendMessageApi();
					QyNewsMessage qyNewsMessage2 = new QyNewsMessage();
					QyArticlesNews qyArticlesNews2 = new QyArticlesNews();
					qyArticlesNews2.title = cname + "申请请假";
					qyArticlesNews2.description = string.Concat(new string[]
					{
						cname,
						"申请请假，请假时间为：",
						leave_list2.LeaveBegin.Value.ToString("yyyy-MM-dd "),
						"至",
						leave_list2.LeaveEnd.Value.ToString("yyyy-MM-dd ")
					});
					qyArticlesNews2.picurl = "http://" + context.Request.Url.Authority + "/m/images/leave.png";
					qyArticlesNews2.url = string.Concat(new object[]
					{
						"http://",
						context.Request.Url.Authority,
						"/m/teacherleave/Present_Flow.html?id=",
						leave_list2.Id
					});
					qyNewsMessage2.news.articles.Add(qyArticlesNews2);
					qyNewsMessage2.agentid = CommonApi.GetAgentId(AgentList.我的请假, "");
					qyNewsMessage2.touser = userName;
					QySendMessageResult qySendMessageResult2 = qySendMessageApi2.SendMessage(qyNewsMessage2);
				}
			}
			string s = "{\"code\":\"" + flag.ToString().ToLower() + "\"}";
			context.Response.Write(s);
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000031D4 File Offset: 0x000013D4
		private void GetIsCheck(HttpContext context)
		{
			Leave.BLL.Leave_list leave_list = new Leave.BLL.Leave_list();
			Leave.Model.Leave_list leave_list2 = new Leave.Model.Leave_list();
			Leave.BLL.Leave_check_user leave_check_user = new Leave.BLL.Leave_check_user();
			Leave.BLL.Leave_Flow_list leave_Flow_list = new Leave.BLL.Leave_Flow_list();
			Guid empty = Guid.Empty;
			Guid.TryParse(context.Request.QueryString["id"], out empty);
			leave_list2 = leave_list.GetModel(empty);
			string status;
			if (leave_list2.CheckFlowCode == "601")
			{
				if (leave_check_user.Exists(leave_list2.FlowGroupId, leave_list2.CheckFlowCode, new Guid(this.ac.UserId)))
				{
					status = "true";
				}
				else
				{
					status = "false";
				}
			}
			else if (leave_Flow_list.Exists(leave_list2.FlowGroupId, leave_list2.CheckFlowCode))
			{
				if (leave_check_user.Exists(leave_list2.FlowGroupId, leave_list2.CheckFlowCode, new Guid(this.ac.UserId)))
				{
					status = "true";
				}
				else
				{
					status = "false";
				}
			}
			else if (leave_list2.StatusCode == Convert.ToString(2))
			{
				if (leave_check_user.Exists(leave_list2.FlowGroupId, leave_list2.CheckFlowCode, new Guid(this.ac.UserId)))
				{
					status = "true";
				}
				else
				{
					status = "false";
				}
			}
			else
			{
				status = "false";
			}
			var value = new
			{
				Status = status
			};
			context.Response.Write(JsonConvert.SerializeObject(value));
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000007 RID: 7 RVA: 0x00003374 File Offset: 0x00001574
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000001 RID: 1
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x02000003 RID: 3
		private class ListInfos
		{
			// Token: 0x04000002 RID: 2
			public DataTable dt;

			// Token: 0x04000003 RID: 3
			public int totalPages;

			// Token: 0x04000004 RID: 4
			public int totalCount;
		}
	}
}
