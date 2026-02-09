using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using Trip.BLL;
using Trip.Common;
using Trip.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Call;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace Trip.Web.m.teachertrip.ajax
{
	// Token: 0x02000002 RID: 2
	public class m_trip_check : IHttpHandler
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
					if (!(text2 == "TripList"))
					{
						if (!(text2 == "getTripInfo"))
						{
							if (!(text2 == "getUserInfos"))
							{
								if (!(text2 == "submitTrip"))
								{
									if (text2 == "GetIsCheck")
									{
										this.GetIsCheck(context);
									}
								}
								else
								{
									this.SubmitTrip(context);
								}
							}
							else
							{
								this.GetUserInfo(context);
							}
						}
						else
						{
							this.GetTripInfo(context);
						}
					}
					else
					{
						this.GetTripList(context);
					}
				}
			}
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002120 File Offset: 0x00000320
		private void GetTripList(HttpContext context)
		{
			Trip.BLL.Trip_check_user trip_check_user = new Trip.BLL.Trip_check_user();
			Trip.Model.Trip_check_user trip_check_user2 = new Trip.Model.Trip_check_user();
			int num = 7;
			int pageIndex = int.Parse(context.Request.Form["page"]);
			string text = DataSecurity.FilteSQLStrAll(context.Request.Form["keyword"]);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" ((a.StatusCode='" + 2 + "'");
			stringBuilder.AppendFormat(" AND a.DeptId IN (SELECT DeptId FROM dbo.Trip_check_range L LEFT JOIN Trip_check_user b ON L.FlowGroupId=b.FlowGroupId WHERE CheckUserId='{0}'  AND FlowCode = a.CheckFlowCode)) OR a.Id IN (SELECT LeaveId FROM dbo.Leave_check_record WHERE LastEditor='" + this.ac.UserId + "'))", this.ac.UserId);
			if (!string.IsNullOrEmpty(text))
			{
				stringBuilder.Append(" and Reason like '%" + text + "%'");
			}
			string text2 = " Trip_list a LEFT JOIN aspnet_Membership b ON a.Proposer=b.UserId LEFT JOIN aspnet_Membership c ON a.SubstituteTeacher=c.UserId LEFT JOIN dbo.Trip_Flow_list d ON a.FlowGroupId=d.FlowGroupId AND a.CheckFlowCode=d.FlowCode ";
			string showField = "a.Id,b.CName Proposer,a.Reason,a.TripBegin,a.TripEnd,c.CName SubstituteTeacher,a.StatusCode,ISNULL(d.FlowName,'') FlowName,d.FlowGroupId,a.CheckFlowCode";
			string orderField = "a.CreateTime desc";
			int count = GetRecordByPageOrder.GetCount(text2, stringBuilder.ToString(), null);
			DataTable dataTable = GetRecordByPageOrder.GetList(text2, num, pageIndex, showField, stringBuilder.ToString(), orderField, null).Tables[0];
			dataTable.Columns.Add("StatusName", typeof(string));
			dataTable.Columns.Add("CheckUser", typeof(string));
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow["StatusName"] = CommonEnum.GetStatusCode(dataRow["StatusCode"].ToString());
				if (!string.IsNullOrEmpty(dataRow["FlowGroupId"].ToString()) && new Guid(dataRow["FlowGroupId"].ToString()) != Guid.Empty && !string.IsNullOrEmpty(dataRow["CheckFlowCode"].ToString()))
				{
					trip_check_user2 = trip_check_user.GetModelBYFlowGroupId(new Guid(dataRow["FlowGroupId"].ToString()), dataRow["CheckFlowCode"].ToString());
					if (trip_check_user2.CheckUserId == new Guid(this.ac.UserId))
					{
						dataRow["CheckUser"] = "true";
					}
					else
					{
						dataRow["CheckUser"] = "false";
					}
				}
			}
			m_trip_check.ListInfos value = new m_trip_check.ListInfos
			{
				dt = dataTable,
				totalCount = count,
				totalPages = (int)Math.Ceiling((double)count / (double)num)
			};
			context.Response.Write(JsonConvert.SerializeObject(value));
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002964 File Offset: 0x00000B64
		private void GetTripInfo(HttpContext context)
		{
			Guid id;
			if (Guid.TryParse(context.Request.QueryString["id"], out id))
			{
				Trip.BLL.Trip_list trip_list = new Trip.BLL.Trip_list();
				Trip.Model.Trip_list model = trip_list.GetModel(id);
				var value = new
				{
					Id = model.Id,
					Reason = model.Reason,
					TripBegin = model.TripBegin.Value.ToString("yyyy-MM-dd "),
					TripEnd = model.TripEnd.Value.ToString("yyyy-MM-dd "),
					SubstituteTeacher = model.SubstituteTeacher,
					SubstituteTeacherName = new YunEdu.BLL.aspnet_Users().GetCName(model.SubstituteTeacher),
					SubjectNum = model.SubjectNum,
					StatusCode = model.StatusCode,
					Address = model.Address,
					Photo = model.Photo,
					days = Convert.ToDateTime(model.TripEnd).Subtract(Convert.ToDateTime(model.TripBegin)).Days + 1
				};
				context.Response.Write(JsonConvert.SerializeObject(value));
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002B48 File Offset: 0x00000D48
		private void GetUserInfo(HttpContext context)
		{
			Trip.BLL.Trip_list trip_list = new Trip.BLL.Trip_list();
			Trip.Model.Trip_list trip_list2 = new Trip.Model.Trip_list();
			Guid empty = Guid.Empty;
			Guid.TryParse(context.Request.QueryString["id"], out empty);
			trip_list2 = trip_list.GetModel(empty);
			var value = new
			{
				CName = new YunEdu.BLL.aspnet_Users().GetCName(trip_list2.Proposer)
			};
			context.Response.Write(JsonConvert.SerializeObject(value));
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002BB8 File Offset: 0x00000DB8
		private void SubmitTrip(HttpContext context)
		{
			Guid empty = Guid.Empty;
			Guid empty2 = Guid.Empty;
			Guid.TryParse(context.Request.QueryString["id"], out empty);
			Guid.TryParse(context.Request.QueryString["subjectTeacher"], out empty2);
			bool flag = false;
			string text = context.Request.QueryString["Desc"].ToString();
			bool flag2 = bool.Parse(context.Request.QueryString["Status"]);
			if (empty != Guid.Empty)
			{
				Trip.BLL.Trip_check_user trip_check_user = new Trip.BLL.Trip_check_user();
				Trip.BLL.Trip_list trip_list = new Trip.BLL.Trip_list();
				Trip.Model.Trip_list trip_list2 = new Trip.Model.Trip_list();
				Trip.BLL.Trip_check_record trip_check_record = new Trip.BLL.Trip_check_record();
				Trip.Model.Trip_check_record trip_check_record2 = new Trip.Model.Trip_check_record();
				YunEdu.BLL.UserInfos userInfos = new YunEdu.BLL.UserInfos();
				YunEdu.Model.UserInfos userInfos2 = new YunEdu.Model.UserInfos();
				Trip.BLL.Trip_Flow_list trip_Flow_list = new Trip.BLL.Trip_Flow_list();
				trip_list2 = trip_list.GetModel(empty);
				if (trip_list2 != null)
				{
					trip_check_record2 = new Trip.Model.Trip_check_record();
					trip_check_record2.ColumnId = new int?(this.ac.modelAreaUser.ColumnID);
					trip_check_record2.ColumnPath = this.ac.modelAreaUser.ColumnPath;
					trip_check_record2.TripId = trip_list2.Id;
					trip_check_record2.LastEditor = new Guid(this.ac.UserId);
					trip_check_record2.LastEditTime = new DateTime?(DateTime.Now);
					trip_check_record2.FlowCode = trip_list2.CheckFlowCode;
					if (flag2)
					{
						if (!trip_Flow_list.Exists(trip_list2.FlowGroupId, trip_list2.CheckFlowCode))
						{
							trip_list2.StatusCode = Convert.ToString(3);
						}
						else
						{
							trip_list2.CheckFlowCode = Convert.ToString(Convert.ToInt32(trip_list2.CheckFlowCode) + 1);
						}
						trip_check_record2.CheckResult = true;
						if (string.IsNullOrEmpty(text))
						{
							text = "通过";
						}
					}
					else if (!flag2)
					{
						trip_list2.StatusCode = Convert.ToString(4);
						trip_check_record2.CheckResult = false;
					}
					trip_list2.SubstituteTeacher = empty2;
					trip_check_record2.Reason = text;
					flag = trip_check_record.Add(trip_check_record2);
					flag = trip_list.Update(trip_list2);
					string cname = new YunEdu.BLL.aspnet_Users().GetCName(trip_list2.Proposer);
					List<string> list = new List<string>();
					DataSet list2 = trip_check_user.GetList(trip_list2.FlowGroupId, trip_list2.CheckFlowCode);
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
						qyArticlesNews.title = cname + "申请出差";
						qyArticlesNews.description = string.Concat(new string[]
						{
							cname,
							"申请出差，出差时间为：",
							trip_list2.TripBegin.Value.ToString("yyyy-MM-dd "),
							"至",
							trip_list2.TripEnd.Value.ToString("yyyy-MM-dd ")
						});
						qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/Trip.png";
						qyArticlesNews.url = string.Concat(new object[]
						{
							"http://",
							context.Request.Url.Authority,
							"/m/teachertrip/m_trip_check_edit.html?id=",
							trip_list2.Id
						});
						qyNewsMessage.news.articles.Add(qyArticlesNews);
						qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.孩子的教师, "");
						qyNewsMessage.touser = string.Join("|", list);
						QySendMessageResult qySendMessageResult = qySendMessageApi.SendMessage(qyNewsMessage);
					}
					string userName = new YunEdu.BLL.aspnet_Users().GetUserName(trip_list2.Proposer);
					QySendMessageApi qySendMessageApi2 = new QySendMessageApi();
					QyNewsMessage qyNewsMessage2 = new QyNewsMessage();
					QyArticlesNews qyArticlesNews2 = new QyArticlesNews();
					qyArticlesNews2.title = cname + "申请出差";
					qyArticlesNews2.description = string.Concat(new string[]
					{
						cname,
						"申请出差，出差时间为：",
						trip_list2.TripBegin.Value.ToString("yyyy-MM-dd "),
						"至",
						trip_list2.TripEnd.Value.ToString("yyyy-MM-dd ")
					});
					qyArticlesNews2.picurl = "http://" + context.Request.Url.Authority + "/m/images/trip.png";
					qyArticlesNews2.url = string.Concat(new object[]
					{
						"http://",
						context.Request.Url.Authority,
						"/m/teachertrip/Present_Flow.html?id=",
						trip_list2.Id
					});
					qyNewsMessage2.news.articles.Add(qyArticlesNews2);
					qyNewsMessage2.agentid = CommonApi.GetAgentId(AgentList.孩子的教师, "");
					qyNewsMessage2.touser = userName;
					QySendMessageResult qySendMessageResult2 = qySendMessageApi2.SendMessage(qyNewsMessage2);
				}
			}
			string s = "{\"code\":\"" + flag.ToString().ToLower() + "\"}";
			context.Response.Write(s);
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00003298 File Offset: 0x00001498
		private void GetIsCheck(HttpContext context)
		{
			Trip.BLL.Trip_list trip_list = new Trip.BLL.Trip_list();
			Trip.Model.Trip_list trip_list2 = new Trip.Model.Trip_list();
			Trip.BLL.Trip_check_user trip_check_user = new Trip.BLL.Trip_check_user();
			Trip.BLL.Trip_Flow_list trip_Flow_list = new Trip.BLL.Trip_Flow_list();
			Guid empty = Guid.Empty;
			Guid.TryParse(context.Request.QueryString["id"], out empty);
			trip_list2 = trip_list.GetModel(empty);
			string status;
			if (trip_Flow_list.Exists(trip_list2.FlowGroupId, trip_list2.CheckFlowCode))
			{
				if (trip_check_user.Exists(trip_list2.FlowGroupId, trip_list2.CheckFlowCode, new Guid(this.ac.UserId)))
				{
					status = "true";
				}
				else
				{
					status = "false";
				}
			}
			else if (trip_list2.StatusCode == Convert.ToString(2))
			{
				if (trip_check_user.Exists(trip_list2.FlowGroupId, trip_list2.CheckFlowCode, new Guid(this.ac.UserId)))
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
		// (get) Token: 0x06000007 RID: 7 RVA: 0x000033D4 File Offset: 0x000015D4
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
