using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.ecb
{
	// Token: 0x0200006C RID: 108
	public class GuestBook
	{
		// Token: 0x06000476 RID: 1142 RVA: 0x000671F4 File Offset: 0x000653F4
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			if (text2 != null)
			{
				if (!(text2 == "getMsgList"))
				{
					if (!(text2 == "sendTextMsg"))
					{
						if (!(text2 == "sendVoiceMsg"))
						{
							if (text2 == "getMsgNoRead")
							{
								this.getMsgNoRead(context);
							}
						}
						else
						{
							this.sendVoiceMsg(context);
						}
					}
					else
					{
						this.sendTextMsg(context);
					}
				}
				else
				{
					this.getMsgList(context);
				}
			}
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x0006727C File Offset: 0x0006547C
		private void getMsgList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			ECB.API.BLL.JC_FamilyInfos jc_FamilyInfos = new ECB.API.BLL.JC_FamilyInfos();
			string input = context.Request.QueryString["bookId"];
			string input2 = context.Request.QueryString["uid"];
			Guid guid;
			if (Guid.TryParse(input2, out guid))
			{
				string text = string.Format("(SendUserId='{0}' or ReceiveUserId='{0}')", guid);
				Guid guid2;
				if (Guid.TryParse(input, out guid2))
				{
					text += string.Format(" and SendTime <(select SendTime from ecb_GuestBook where ID='{0}')", guid2);
				}
				DataTable dataTable = this.bllBook.GetList(5, text, "SendTime desc").Tables[0];
				dataTable.Columns.Add("Title");
				DataTable dataTable2 = jc_FamilyInfos.GetListByStudentId(guid).Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string str = "  ";
					if (dataRow["SendUserId"].ToString() == guid.ToString())
					{
						DataRow[] array = dataTable2.Select("UserId='" + dataRow["ReceiveUserId"].ToString() + "'");
						if (array.Length > 0)
						{
							if (array[0]["DictText"].ToString() != "")
							{
								str = array[0]["DictText"].ToString();
							}
							else
							{
								str = array[0]["Name"].ToString();
							}
						}
						else
						{
							this.modelMembership = this.bllMembership.GetModel(new Guid(dataRow["ReceiveUserId"].ToString()));
							if (this.modelMembership != null)
							{
								str = this.modelMembership.CName + "老师";
							}
						}
						dataRow["Title"] = "我给" + str + "的留言";
					}
					else if (dataRow["ReceiveUserId"].ToString() == guid.ToString())
					{
						DataRow[] array = dataTable2.Select("UserId='" + dataRow["SendUserId"].ToString() + "'");
						if (array.Length > 0)
						{
							if (array[0]["DictText"].ToString() != "")
							{
								str = array[0]["DictText"].ToString();
							}
							else
							{
								str = array[0]["Name"].ToString();
							}
						}
						else
						{
							this.modelMembership = this.bllMembership.GetModel(new Guid(dataRow["SendUserId"].ToString()));
							if (this.modelMembership != null)
							{
								str = this.modelMembership.CName + "老师";
							}
						}
						if (this.bllMsgReceive.readlmsglist(new Guid(dataRow["id"].ToString()), guid))
						{
							ECB.API.Model.xy_app_msg xy_app_msg = new ECB.API.Model.xy_app_msg();
							string msg_content = "您发送的留言已被查看！";
							xy_app_msg.businessId = dataRow["id"].ToString();
							xy_app_msg.cateId = "06";
							xy_app_msg.catePath = "06";
							xy_app_msg.msg_content = msg_content;
							xy_app_msg.msg_title = "留言";
							xy_app_msg.msg_type = new int?(2);
							xy_app_msg.receive_type = new int?(2);
							xy_app_msg.send_time = new DateTime?(DateTime.Now);
							xy_app_msg.send_userId = guid;
							xy_app_msg.id = Guid.NewGuid();
							List<string> list = new List<string>();
							list.Add(dataRow["SendUserId"].ToString());
							if (list.Count > 0)
							{
								xy_app_msg.receive_num = new int?(list.Count);
								new ECB.API.BLL.xy_app_msg().SendMsgToPrents(xy_app_msg, list, "/htmls/app-list/guest-book.html", "");
							}
						}
						dataRow["Title"] = "<span class='yellow'>" + str + "</span>";
					}
				}
				actionResult.data = dataTable;
				actionResult.code = (dataTable.Rows.Count > 0);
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

		// Token: 0x06000478 RID: 1144 RVA: 0x000677CC File Offset: 0x000659CC
		private void sendTextMsg(HttpContext context)
		{
			string text = context.Request.QueryString["msg"];
			ActionResult actionResult = new ActionResult();
			Guid guid;
			Guid receiveUserId;
			if (Guid.TryParse(context.Request.QueryString["uid"], out guid) && Guid.TryParse(context.Request.QueryString["touid"], out receiveUserId) && !string.IsNullOrEmpty(text))
			{
				this.modelMembership = this.bllMembership.GetModel(guid);
				if (this.modelMembership != null)
				{
					this.modelBook.ID = Guid.NewGuid();
					this.modelBook.Content = text;
					this.modelBook.ColumnId = this.modelMembership.ColumnID;
					this.modelBook.ColumnPath = this.modelMembership.ColumnPath;
					this.modelBook.ReceiveUserId = receiveUserId;
					this.modelBook.SendTime = DateTime.Now;
					this.modelBook.SendUserId = guid;
					this.modelBook.MsgType = 1;
					if (this.bllBook.Add(this.modelBook))
					{
						ECB.API.Model.xy_app_msg xy_app_msg = new ECB.API.Model.xy_app_msg();
						string msg_content = "您有一条新的留言";
						xy_app_msg.businessId = this.modelBook.ID.ToString();
						xy_app_msg.cateId = "06";
						xy_app_msg.catePath = "06";
						xy_app_msg.msg_content = msg_content;
						xy_app_msg.msg_title = "留言";
						xy_app_msg.msg_type = new int?(2);
						xy_app_msg.receive_type = new int?(2);
						xy_app_msg.send_time = new DateTime?(DateTime.Now);
						xy_app_msg.send_userId = guid;
						xy_app_msg.id = Guid.NewGuid();
						List<string> list = new List<string>();
						list.Add(receiveUserId.ToString());
						if (list.Count > 0)
						{
							xy_app_msg.receive_num = new int?(list.Count);
							new ECB.API.BLL.xy_app_msg().SendMsgToPrents(xy_app_msg, list, "/htmls/app-list/guest-book.html", "");
						}
						actionResult.code = true;
						context.Response.Write(JsonConvert.SerializeObject(actionResult));
					}
				}
			}
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x00067A34 File Offset: 0x00065C34
		private void sendVoiceMsg(HttpContext context)
		{
			HttpPostedFile httpPostedFile = context.Request.Files["msg"];
			ActionResult actionResult = new ActionResult();
			Guid guid;
			Guid receiveUserId;
			int timeSpan;
			if (Guid.TryParse(context.Request.Form["uid"], out guid) && Guid.TryParse(context.Request.Form["touid"], out receiveUserId) && int.TryParse(context.Request.Form["timespan"], out timeSpan) && httpPostedFile != null)
			{
				this.modelMembership = this.bllMembership.GetModel(guid);
				if (this.modelMembership != null)
				{
					string configString = ConfigHelper.GetConfigString("UPLOADROOT");
					string text = string.Format("/userfiles/{0}/{1}/{2}/{3}/{4}/", new object[]
					{
						CodeTable.FileType.audios,
						this.modelMembership.ColumnID,
						this.modelMembership.UserId,
						DateTime.Now.ToString("yyyy"),
						DateTime.Now.ToString("MM")
					});
					if (!Directory.Exists(configString + text))
					{
						Directory.CreateDirectory(configString + text);
					}
					this.modelBook.ID = Guid.NewGuid();
					string text2 = httpPostedFile.FileName.Substring(httpPostedFile.FileName.LastIndexOf(".") + 1);
					httpPostedFile.SaveAs(string.Concat(new string[]
					{
						configString,
						text,
						this.modelBook.ID.ToString(),
						".",
						text2
					}));
					this.modelBook.Content = text + this.modelBook.ID.ToString() + "." + text2;
					this.modelBook.ColumnId = this.modelMembership.ColumnID;
					this.modelBook.ColumnPath = this.modelMembership.ColumnPath;
					this.modelBook.ReceiveUserId = receiveUserId;
					this.modelBook.SendTime = DateTime.Now;
					this.modelBook.SendUserId = guid;
					this.modelBook.MsgType = 0;
					this.modelBook.TimeSpan = timeSpan;
					if (this.bllBook.Add(this.modelBook))
					{
						string msg_content = "您有一条新的留言";
						ECB.API.Model.xy_app_msg xy_app_msg = new ECB.API.Model.xy_app_msg();
						xy_app_msg.businessId = this.modelBook.ID.ToString();
						xy_app_msg.cateId = "06";
						xy_app_msg.catePath = "06";
						xy_app_msg.msg_content = msg_content;
						xy_app_msg.msg_title = "留言";
						xy_app_msg.msg_type = new int?(2);
						xy_app_msg.receive_type = new int?(2);
						xy_app_msg.send_time = new DateTime?(DateTime.Now);
						xy_app_msg.send_userId = guid;
						xy_app_msg.id = Guid.NewGuid();
						List<string> list = new List<string>();
						list.Add(receiveUserId.ToString());
						if (list.Count > 0)
						{
							xy_app_msg.receive_num = new int?(list.Count);
							new ECB.API.BLL.xy_app_msg().SendMsgToPrents(xy_app_msg, list, "/htmls/app-list/guest-book.html", "");
						}
						actionResult.code = true;
						context.Response.Write(JsonConvert.SerializeObject(actionResult));
					}
				}
			}
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x00067E00 File Offset: 0x00066000
		private void getMsgNoRead(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Guid classId;
			if (Guid.TryParse(context.Request.QueryString["id"], out classId))
			{
				DataTable noReadGuest = this.bllMsgReceive.getNoReadGuest(classId);
				actionResult.data = noReadGuest;
				actionResult.code = (noReadGuest.Rows.Count > 0);
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x040001F8 RID: 504
		private ECB.API.Model.ecb_GuestBook modelBook = new ECB.API.Model.ecb_GuestBook();

		// Token: 0x040001F9 RID: 505
		private ECB.API.BLL.ecb_GuestBook bllBook = new ECB.API.BLL.ecb_GuestBook();

		// Token: 0x040001FA RID: 506
		private ECB.API.BLL.aspnet_Membership bllMembership = new ECB.API.BLL.aspnet_Membership();

		// Token: 0x040001FB RID: 507
		private ECB.API.Model.aspnet_Membership modelMembership = new ECB.API.Model.aspnet_Membership();

		// Token: 0x040001FC RID: 508
		private ECB.API.BLL.xy_app_msg_receive bllMsgReceive = new ECB.API.BLL.xy_app_msg_receive();
	}
}
