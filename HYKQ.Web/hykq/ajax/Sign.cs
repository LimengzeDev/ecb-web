using System;
using System.Data;
using System.Text;
using System.Web;
using HYKQ.BLL;
using HYKQ.Model;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.Common;

namespace HYKQ.Web.hykq.ajax
{
	// Token: 0x02000002 RID: 2
	public class Sign : IHttpHandler
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "javascript/json";
			if (!string.IsNullOrEmpty(context.Request["type"]))
			{
				string text = context.Request["type"];
				switch (text)
				{
				case "getmeeting":
					context.Response.Write(this.GetMeeting(context));
					break;
				case "signin":
					context.Response.Write(this.SignIn(context));
					break;
				case "signout":
					context.Response.Write(this.SignOut(context));
					break;
				case "GetMeetByPage":
					context.Response.Write(this.GetMeetByPage(context));
					break;
				case "GetSignView":
					context.Response.Write(this.GetSignView(context));
					break;
				case "ShowSign":
					context.Response.Write(this.ShowSign(context));
					break;
				}
			}
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000021B8 File Offset: 0x000003B8
		private string GetMeeting(HttpContext context)
		{
			Guid id;
			string result;
			if (Guid.TryParse(context.Request.Form["id"], out id))
			{
				this.modelMeeting = this.bllMeeting.GetModel(id);
				if (this.modelMeeting != null)
				{
					if (this.bllAttend.GetRecordCount(string.Format("MeetingId='{0}' and UserId='{1}'", this.modelMeeting.Id, this.ac.UserId)) > 0)
					{
						result = JsonConvert.SerializeObject(this.modelMeeting);
					}
					else
					{
						result = "{\"msg\":\"您不在参会人员名单上,请确认后重试\"}";
					}
				}
				else
				{
					result = "{\"msg\":\"查无信息\"}";
				}
			}
			else
			{
				result = "{\"msg\":\"非法参数\"}";
			}
			return result;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002270 File Offset: 0x00000470
		private string SignIn(HttpContext context)
		{
			Guid guid;
			string result;
			if (Guid.TryParse(context.Request.Form["id"], out guid))
			{
				this.modelMeeting = this.bllMeeting.GetModel(guid);
				if (this.modelMeeting != null)
				{
					if (this.modelMeeting.SignInTime > DateTime.Now)
					{
						result = "{\"msg\":\"签到时间未到\"}";
					}
					else if (this.bllAttend.GetRecordCount(string.Format("MeetingId='{0}' and UserId='{1}'", this.modelMeeting.Id, this.ac.UserId)) > 0)
					{
						HYKQ.Model.HY_PeopleSign hy_PeopleSign = this.bllSign.GetModel(guid, new Guid(this.ac.UserId));
						if (hy_PeopleSign != null && hy_PeopleSign.SignIn == 1)
						{
							result = "{\"msg\":\"请不要重复签到\"}";
						}
						else if (hy_PeopleSign == null)
						{
							hy_PeopleSign = new HYKQ.Model.HY_PeopleSign();
							hy_PeopleSign.Id = Guid.NewGuid();
							hy_PeopleSign.MeetingId = this.modelMeeting.Id;
							hy_PeopleSign.UserId = new Guid(this.ac.UserId);
							hy_PeopleSign.SignIn = new int?(1);
							hy_PeopleSign.SignInTime = new DateTime?(DateTime.Now);
							if (this.modelMeeting.StartTime >= DateTime.Now)
							{
								hy_PeopleSign.SignInStatus = new int?(1);
							}
							else
							{
								hy_PeopleSign.SignInStatus = new int?(2);
							}
							hy_PeopleSign.SignOutTime = null;
							if (this.bllSign.Add(hy_PeopleSign))
							{
								result = "{\"msg\":\"0\"}";
							}
							else
							{
								result = "{\"msg\":\"签到失败\"}";
							}
						}
						else
						{
							hy_PeopleSign.SignIn = new int?(1);
							hy_PeopleSign.SignInTime = new DateTime?(DateTime.Now);
							if (this.modelMeeting.StartTime >= DateTime.Now)
							{
								hy_PeopleSign.SignInStatus = new int?(1);
							}
							else
							{
								hy_PeopleSign.SignInStatus = new int?(2);
							}
							if (this.bllSign.Update(hy_PeopleSign))
							{
								result = "{\"msg\":\"0\"}";
							}
							else
							{
								result = "{\"msg\":\"签到失败\"}";
							}
						}
					}
					else
					{
						result = "{\"msg\":\"您不在参会人员名单上,请确认后重试\"}";
					}
				}
				else
				{
					result = "{\"msg\":\"查无信息\"}";
				}
			}
			else
			{
				result = "{\"msg\":\"非法参数\"}";
			}
			return result;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002500 File Offset: 0x00000700
		private string SignOut(HttpContext context)
		{
			Guid guid;
			string result;
			if (Guid.TryParse(context.Request.Form["id"], out guid))
			{
				this.modelMeeting = this.bllMeeting.GetModel(guid);
				if (this.modelMeeting != null)
				{
					if (this.modelMeeting.SignOutTime > DateTime.Now)
					{
						result = "{\"msg\":\"签退时间未到\"}";
					}
					else if (this.modelMeeting.SignOutTime.Date.AddDays(1.0) < DateTime.Now)
					{
						result = "{\"msg\":\"签退无效\"}";
					}
					else if (this.bllAttend.GetRecordCount(string.Format("MeetingId='{0}' and UserId='{1}'", this.modelMeeting.Id, this.ac.UserId)) > 0)
					{
						HYKQ.Model.HY_PeopleSign hy_PeopleSign = this.bllSign.GetModel(guid, new Guid(this.ac.UserId));
						if (hy_PeopleSign == null)
						{
							hy_PeopleSign = new HYKQ.Model.HY_PeopleSign();
							hy_PeopleSign.Id = Guid.NewGuid();
							hy_PeopleSign.MeetingId = this.modelMeeting.Id;
							hy_PeopleSign.UserId = new Guid(this.ac.UserId);
							hy_PeopleSign.SignOut = new int?(1);
							hy_PeopleSign.SignOutTime = new DateTime?(DateTime.Now);
							if (this.modelMeeting.EndTime <= DateTime.Now)
							{
								hy_PeopleSign.SignOutStatus = new int?(1);
							}
							else if (this.modelMeeting.SignOutTime <= DateTime.Now)
							{
								hy_PeopleSign.SignOutStatus = new int?(3);
							}
							if (this.bllSign.Add(hy_PeopleSign))
							{
								result = "{\"msg\":\"0\"}";
							}
							else
							{
								result = "{\"msg\":\"签退失败\"}";
							}
						}
						else
						{
							hy_PeopleSign.SignOut = new int?(1);
							hy_PeopleSign.SignOutTime = new DateTime?(DateTime.Now);
							if (this.modelMeeting.EndTime <= DateTime.Now)
							{
								hy_PeopleSign.SignOutStatus = new int?(1);
							}
							else if (this.modelMeeting.SignOutTime <= DateTime.Now)
							{
								hy_PeopleSign.SignOutStatus = new int?(3);
							}
							if (this.bllSign.Update(hy_PeopleSign))
							{
								result = "{\"msg\":\"0\"}";
							}
							else
							{
								result = "{\"msg\":\"签到失败\"}";
							}
						}
					}
					else
					{
						result = "{\"msg\":\"您不在参会人员名单上,请确认后重试\"}";
					}
				}
				else
				{
					result = "{\"msg\":\"查无信息\"}";
				}
			}
			else
			{
				result = "{\"msg\":\"非法参数\"}";
			}
			return result;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000027C4 File Offset: 0x000009C4
		private string GetMeetByPage(HttpContext context)
		{
			int num = 2;
			Sign.ListInfos listInfos = new Sign.ListInfos();
			string strWhere = string.Format("Publish=1 and ([ID] in(select MeetingId from HY_PeopleAttend where UserId ='{0}') or Creator='{0}')", this.ac.UserId);
			int pageIndex = int.Parse(context.Request["page"]);
			int count = GetRecordByPageOrder.GetCount("HY_MeetingInfo", strWhere, null);
			DataTable dataTable = GetRecordByPageOrder.GetList("HY_MeetingInfo ", num, pageIndex, "ID,NO,Name,Depth", strWhere, "StartTime DESC", null).Tables[0];
			dataTable.Columns.Add("AllCount", typeof(string));
			dataTable.Columns.Add("SignIn", typeof(string));
			dataTable.Columns.Add("SignIn_Lack", typeof(string));
			dataTable.Columns.Add("SignIn_Later", typeof(string));
			dataTable.Columns.Add("SignOut", typeof(string));
			dataTable.Columns.Add("SignOut_Lack", typeof(string));
			dataTable.Columns.Add("SignOut_Leave", typeof(string));
			dataTable.Columns.Add("File", typeof(string));
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				DataTable signCount = this.bllSign.GetSignCount(new Guid(dataRow["ID"].ToString()));
				if (signCount.Rows.Count > 0)
				{
					dataRow["AllCount"] = signCount.Rows[0]["AllCount"];
					dataRow["SignIn"] = signCount.Rows[0]["SignIn"];
					dataRow["SignIn_Lack"] = signCount.Rows[0]["SignIn_Lack"];
					dataRow["SignIn_Later"] = signCount.Rows[0]["SignIn_Later"];
					dataRow["SignOut"] = signCount.Rows[0]["SignOut"];
					dataRow["SignOut_Lack"] = signCount.Rows[0]["SignOut_Lack"];
					dataRow["SignOut_Leave"] = signCount.Rows[0]["SignOut_Leave"];
				}
				DataTable value = new HYKQ.BLL.HY_Attachments().GetList("MeetingId='" + dataRow["ID"].ToString() + "'").Tables[0];
				dataRow["File"] = JsonConvert.SerializeObject(value);
			}
			listInfos.dt = dataTable;
			listInfos.totalCount = count;
			listInfos.totalPages = (int)Math.Ceiling((double)count / (double)num);
			return JsonConvert.SerializeObject(listInfos);
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002B40 File Offset: 0x00000D40
		private string GetSignView(HttpContext context)
		{
			Guid guid;
			string result;
			if (Guid.TryParse(context.Request.Form["id"], out guid))
			{
				this.modelMeeting = this.bllMeeting.GetModel(guid);
				if (this.modelMeeting != null)
				{
					string text = context.Request.Form["action"].ToLower().Trim();
					switch (text)
					{
					case "allcount":
						return JsonConvert.SerializeObject(this.bllAttend.GetList("MeetingId='" + guid + "'").Tables[0]);
					case "singin":
						return JsonConvert.SerializeObject(this.bllAttend.GetList("MeetingId='" + guid + "' and [SignIn]=1").Tables[0]);
					case "singin_lack":
						return JsonConvert.SerializeObject(this.bllAttend.GetList("MeetingId='" + guid + "' and [SignIn] is NULL").Tables[0]);
					case "singin_later":
						return JsonConvert.SerializeObject(this.bllAttend.GetList("MeetingId='" + guid + "' and [SignInStatus] =2").Tables[0]);
					case "singout":
						return JsonConvert.SerializeObject(this.bllAttend.GetList("MeetingId='" + guid + "' and [SignOut]=1").Tables[0]);
					case "singout_lack":
						return JsonConvert.SerializeObject(this.bllAttend.GetList("MeetingId='" + guid + "' and [SignOut] is NULL").Tables[0]);
					case "singout_leave":
						return JsonConvert.SerializeObject(this.bllAttend.GetList("MeetingId='" + guid + "' and [SignOutStatus] =2").Tables[0]);
					}
					result = "{\"msg\":\"非法参数\"}";
				}
				else
				{
					result = "{\"msg\":\"查无信息\"}";
				}
			}
			else
			{
				result = "{\"msg\":\"非法参数\"}";
			}
			return result;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002DF4 File Offset: 0x00000FF4
		private string ShowSign(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			Guid id;
			if (Guid.TryParse(context.Request.Form["id"], out id))
			{
				this.modelMeeting = this.bllMeeting.GetModel(id);
				if (this.modelMeeting != null)
				{
					stringBuilder.Append("<table id='divSign'>");
					stringBuilder.Append(string.Concat(new object[]
					{
						"<tr><td style='text-align: right;'>会议编号：</td><td style='word-wrap:break-word; white-space: normal;'>",
						this.modelMeeting.NO,
						"\u3000\u3000参与人数：<span>",
						new HYKQ.BLL.HY_PeopleAttend().GetRecordCount("MeetingId='" + this.modelMeeting.Id + "'"),
						"人</span>"
					}));
					if (this.modelMeeting.SignIn == 1)
					{
						stringBuilder.Append(string.Concat(new object[]
						{
							"\u3000\u3000签到情况：已签到 <span>",
							this.bllSign.GetRecordCount("MeetingId='" + this.modelMeeting.Id + "' AND SignIn=1 "),
							"</span> 未签到 <span>",
							new HYKQ.BLL.HY_PeopleAttend().GetRecordCount("MeetingId='" + this.modelMeeting.Id + "'") - this.bllSign.GetRecordCount("MeetingId='" + this.modelMeeting.Id + "' AND SignIn=1 "),
							"</span> 迟到 <span>",
							this.bllSign.GetRecordCount(string.Concat(new object[]
							{
								"MeetingId='",
								this.modelMeeting.Id,
								"' AND SignIn=1 AND SignInStatus='",
								2,
								"'"
							})),
							"</span>"
						}));
					}
					if (this.modelMeeting.SignOut == 1)
					{
						stringBuilder.Append(string.Concat(new object[]
						{
							"\u3000\u3000离开情况：已签退 <span>",
							this.bllSign.GetRecordCount("MeetingId='" + this.modelMeeting.Id + "' AND SignOut=1"),
							"</span> 未签退 <span>",
							new HYKQ.BLL.HY_PeopleAttend().GetRecordCount("MeetingId='" + this.modelMeeting.Id + "'") - this.bllSign.GetRecordCount("MeetingId='" + this.modelMeeting.Id + "' AND SignOut=1 "),
							"</span> 早退 <span>",
							this.bllSign.GetRecordCount(string.Concat(new object[]
							{
								"MeetingId='",
								this.modelMeeting.Id,
								"' AND SignOut=1 AND SignOutStatus='",
								2,
								"'"
							})),
							"</span>"
						}));
					}
					stringBuilder.Append("</tr>");
					stringBuilder.Append("<tr><td style='text-align: right;'>会议名称：</td><td style='word-wrap:break-word; white-space: normal;'>" + this.modelMeeting.Name + "</td></tr>");
					stringBuilder.Append("<tr><td style='text-align: right;'>会议议题：</td><td style='word-wrap:break-word; white-space: normal;'>" + this.modelMeeting.Depth + "</td></tr>");
					DataTable dataTable = this.bllAttachments.GetList("MeetingId='" + this.modelMeeting.Id + "'").Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						stringBuilder.Append("<tr><td style='text-align: right;'>会议资料：</td><td style='word-wrap:break-word; white-space: normal;'  class='Attachment'>");
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							if (dataRow["Attachment"].ToString().Contains("png") || dataRow["Attachment"].ToString().Contains("jpg") || dataRow["Attachment"].ToString().Contains("gjf") || dataRow["Attachment"].ToString().Contains("jpeg"))
							{
								stringBuilder.Append(string.Concat(new string[]
								{
									"<a href='javascript:void()' class='_image'>",
									dataRow["AttachName"].ToString(),
									"</a> <img src='",
									dataRow["Attachment"].ToString(),
									"'  style='display:none;width:600px; height:400px;'>"
								}));
							}
							else
							{
								stringBuilder.Append(string.Concat(new string[]
								{
									"<a href='",
									dataRow["Attachment"].ToString(),
									"'>",
									dataRow["AttachName"].ToString(),
									"</a>"
								}));
							}
						}
						stringBuilder.Append("</td></tr>");
					}
					stringBuilder.Append("</table>");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000008 RID: 8 RVA: 0x000033CC File Offset: 0x000015CC
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000001 RID: 1
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x04000002 RID: 2
		private HYKQ.BLL.HY_MeetingInfo bllMeeting = new HYKQ.BLL.HY_MeetingInfo();

		// Token: 0x04000003 RID: 3
		private HYKQ.Model.HY_MeetingInfo modelMeeting = new HYKQ.Model.HY_MeetingInfo();

		// Token: 0x04000004 RID: 4
		private HYKQ.BLL.HY_PeopleAttend bllAttend = new HYKQ.BLL.HY_PeopleAttend();

		// Token: 0x04000005 RID: 5
		private HYKQ.BLL.HY_PeopleSign bllSign = new HYKQ.BLL.HY_PeopleSign();

		// Token: 0x04000006 RID: 6
		private HYKQ.BLL.HY_Attachments bllAttachments = new HYKQ.BLL.HY_Attachments();

		// Token: 0x02000003 RID: 3
		private class ListInfos
		{
			// Token: 0x04000007 RID: 7
			public DataTable dt;

			// Token: 0x04000008 RID: 8
			public int totalPages;

			// Token: 0x04000009 RID: 9
			public int totalCount;
		}
	}
}
