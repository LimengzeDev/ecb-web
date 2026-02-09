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
	// Token: 0x02000004 RID: 4
	public class m_trip_list : IHttpHandler
	{
		// Token: 0x0600000A RID: 10 RVA: 0x00003404 File Offset: 0x00001604
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (context.User.Identity.IsAuthenticated)
			{
				string text = context.Request.QueryString["type"];
				string text2 = text;
				switch (text2)
				{
				case "TripList":
					this.GetTripList(context);
					break;
				case "getTripInfo":
					this.GetTripInfo(context);
					break;
				case "saveTripInfo":
					this.SaveTripInfo(context);
					break;
				case "unsubmit":
					this.UnSubmit(context);
					break;
				case "deleteTrip":
					this.DeleteTrip(context);
					break;
				case "getUserInfos":
					this.GetUserInfo(context);
					break;
				case "submitTrip":
					this.SubmitTrip(context);
					break;
				}
			}
		}

		// Token: 0x0600000B RID: 11 RVA: 0x0000384C File Offset: 0x00001A4C
		private void GetUserInfo(HttpContext context)
		{
			Trip.BLL.Trip_list trip_list = new Trip.BLL.Trip_list();
			DataSet deptList = trip_list.GetDeptList("a.TeacherNo ='" + this.ac.UserName + "'");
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

		// Token: 0x0600000C RID: 12 RVA: 0x000038EC File Offset: 0x00001AEC
		private void GetTripList(HttpContext context)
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
			string text2 = "Trip_list a LEFT JOIN aspnet_Membership b ON a.Proposer=b.UserId LEFT JOIN aspnet_Membership c ON a.SubstituteTeacher=c.UserId LEFT JOIN dbo.Trip_Flow_list d ON a.FlowGroupId=d.FlowGroupId AND a.CheckFlowCode=d.FlowCode";
			string showField = "a.Id,b.CName Proposer,a.Reason,a.TripBegin,a.TripEnd,c.CName SubstituteTeacher,a.StatusCode,ISNULL(d.FlowName,'') FlowName";
			string orderField = "a.CreateTime desc";
			int count = GetRecordByPageOrder.GetCount(text2, stringBuilder.ToString(), null);
			DataTable dataTable = GetRecordByPageOrder.GetList(text2, num, pageIndex, showField, stringBuilder.ToString(), orderField, null).Tables[0];
			dataTable.Columns.Add("StatusName", typeof(string));
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow["StatusName"] = CommonEnum.GetStatusCode(dataRow["StatusCode"].ToString());
			}
			m_trip_list.ListInfos value = new m_trip_list.ListInfos
			{
				dt = dataTable,
				totalCount = count,
				totalPages = (int)Math.Ceiling((double)count / (double)num)
			};
			context.Response.Write(JsonConvert.SerializeObject(value));
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00003AA4 File Offset: 0x00001CA4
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
					TripBegin = model.TripBegin.Value.ToString("yyyy-MM-dd"),
					TripEnd = model.TripEnd.Value.ToString("yyyy-MM-dd"),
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

		// Token: 0x0600000E RID: 14 RVA: 0x00003BAC File Offset: 0x00001DAC
		private void SaveTripInfo(HttpContext context)
		{
			QyUploadFileApi qyUploadFileApi = new QyUploadFileApi();
			string text = context.Request.Form["id"];
			string value = context.Request.Form["TripBegin"];
			string value2 = context.Request.Form["TripEnd"];
			string text2 = context.Request.Form["subjectNum"];
			string g = context.Request.Form["subjectTeacher"];
			string text3 = context.Request.Form["reason"];
			string text4 = context.Request.Form["Address"];
			string text5 = context.Request.Form["hidImgList"];
			string text6 = context.Request.Form["hidImgMediaId"];
			try
			{
				List<string> list = new List<string>();
				string directory = CodeTable.GetDirectory(this.ac.modelAreaUser.ColumnPath, this.ac.UserName, CodeTable.FileType.images);
				if (!string.IsNullOrEmpty(text6))
				{
					foreach (string media_id in text6.Split(new char[]
					{
						'|'
					}, StringSplitOptions.RemoveEmptyEntries))
					{
						string text7 = qyUploadFileApi.DownLoadFile(directory, media_id);
						if (!string.IsNullOrEmpty(text7))
						{
							list.Add(text7);
						}
					}
				}
				text5 += string.Join("|", list);
			}
			catch (Exception ex)
			{
				text5 = "";
			}
			Trip.Model.Trip_list trip_list = new Trip.Model.Trip_list();
			Trip.BLL.Trip_list trip_list2 = new Trip.BLL.Trip_list();
			if (!string.IsNullOrEmpty(text))
			{
				trip_list = trip_list2.GetModel(new Guid(text));
			}
			trip_list.Proposer = new Guid(this.ac.UserId);
			trip_list.Reason = text3.Trim();
			trip_list.Address = text4.Trim();
			trip_list.TripBegin = new DateTime?(Convert.ToDateTime(value));
			trip_list.TripEnd = new DateTime?(Convert.ToDateTime(value2));
			if (text2 == "")
			{
				trip_list.SubjectNum = new int?(0);
			}
			else
			{
				trip_list.SubjectNum = new int?(Convert.ToInt32(text2));
			}
			trip_list.SubstituteTeacher = new Guid(g);
			trip_list.StatusCode = 1.ToString();
			trip_list.CheckFlowCode = "";
			trip_list.Photo = text5;
			trip_list.FlowGroupId = Guid.Empty;
			trip_list.CreateTime = new DateTime?(DateTime.Now);
			bool flag;
			if (!string.IsNullOrEmpty(text))
			{
				flag = trip_list2.Update(trip_list);
			}
			else
			{
				flag = trip_list2.Add(trip_list);
			}
			string s = "{\"code\":\"" + flag.ToString().ToLower() + "\"}";
			context.Response.Write(s);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00003ED0 File Offset: 0x000020D0
		private void DeleteTrip(HttpContext context)
		{
			Guid id;
			if (Guid.TryParse(context.Request.QueryString["id"], out id))
			{
				Trip.BLL.Trip_list trip_list = new Trip.BLL.Trip_list();
				string s = "{\"code\":\"" + trip_list.Delete(id).ToString().ToLower() + "\"}";
				context.Response.Write(s);
			}
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00003F3C File Offset: 0x0000213C
		private void SubmitTrip(HttpContext context)
		{
			bool flag = false;
			int num = int.Parse(context.Request.QueryString["deptId"]);
			Guid id;
			if (Guid.TryParse(context.Request.QueryString["id"], out id))
			{
				Trip.BLL.Trip_list trip_list = new Trip.BLL.Trip_list();
				Trip.BLL.Trip_check_range trip_check_range = new Trip.BLL.Trip_check_range();
				Trip.BLL.Trip_Flow trip_Flow = new Trip.BLL.Trip_Flow();
				Trip.BLL.Trip_Flow_list trip_Flow_list = new Trip.BLL.Trip_Flow_list();
				Trip.BLL.Trip_check_user trip_check_user = new Trip.BLL.Trip_check_user();
				YunEdu.BLL.JC_TeacherDept jc_TeacherDept = new YunEdu.BLL.JC_TeacherDept();
				Trip.Model.Trip_list model = trip_list.GetModel(id);
				List<YunEdu.Model.JC_TeacherDept> modelList = jc_TeacherDept.GetModelList("DeptId=" + num);
				Trip.Model.Trip_check_range modelBDeptIdy = trip_check_range.GetModelBDeptIdy(num.ToString());
				if (model != null && modelList.Count > 0 && modelBDeptIdy != null)
				{
					Trip.Model.Trip_Flow model2 = trip_Flow.GetModel(modelBDeptIdy.FlowGroupId);
					if (model2 != null && model2.IsEnable && trip_Flow_list.ExistsFlowCode(modelBDeptIdy.FlowGroupId, "201"))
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
						flag = trip_list.Update(model);
						string cname = new YunEdu.BLL.aspnet_Users().GetCName(model.Proposer);
						List<string> list = new List<string>();
						DataSet list2 = trip_check_user.GetList(model.FlowGroupId, model.CheckFlowCode);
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
								model.TripBegin.Value.ToString("yyyy-MM-dd"),
								"至",
								model.TripEnd.Value.ToString("yyyy-MM-dd")
							});
							qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/trip.png";
							qyArticlesNews.url = string.Concat(new object[]
							{
								"http://",
								context.Request.Url.Authority,
								"/m/teachertrip/m_trip_check_edit.html?id=",
								model.Id
							});
							qyNewsMessage.news.articles.Add(qyArticlesNews);
							qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.孩子的教师, "");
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

		// Token: 0x06000011 RID: 17 RVA: 0x00004338 File Offset: 0x00002538
		private void UnSubmit(HttpContext context)
		{
			Guid id;
			if (Guid.TryParse(context.Request.QueryString["id"], out id))
			{
				Trip.BLL.Trip_list trip_list = new Trip.BLL.Trip_list();
				Trip.Model.Trip_list model = trip_list.GetModel(id);
				model.CheckFlowCode = "";
				model.StatusCode = 1.ToString();
				model.FlowGroupId = Guid.Empty;
				string s = "{\"code\":\"" + trip_list.Update(model).ToString().ToLower() + "\"}";
				context.Response.Write(s);
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000012 RID: 18 RVA: 0x000043D8 File Offset: 0x000025D8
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
