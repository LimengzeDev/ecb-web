using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web;
using System.Web.Security;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.app
{
	// Token: 0x0200002F RID: 47
	public class guest_manager : IHttpHandler
	{
		// Token: 0x06000228 RID: 552 RVA: 0x0002ABEC File Offset: 0x00028DEC
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			switch (text2)
			{
			case "getFamilys":
				this.GetFamilys(context);
				break;
			case "addVoiceGuest":
				this.AddVoiceGuest(context);
				break;
			case "addTextGuest":
				this.AddTextGuest(context);
				break;
			case "getChilds":
				this.GetChilds(context);
				break;
			case "getPreList":
				this.GetPreList(context);
				break;
			case "getAfterList":
				this.GetAfterList(context);
				break;
			case "getList":
				this.GetList(context);
				break;
			case "getClassList":
				this.GetClassList(context);
				break;
			}
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0002AD1C File Offset: 0x00028F1C
		private void AddVoiceGuest(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.Form["userId"];
			string text2 = context.Request.Form["toUserIds"];
			string text3 = context.Request.Form["time"];
			HttpPostedFile httpPostedFile = context.Request.Files["msg"];
			int timeSpan = 0;
			if (!string.IsNullOrEmpty(text3))
			{
				int.TryParse(text3, out timeSpan);
			}
			if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
			{
				ECB.API.BLL.ecb_GuestBook ecb_GuestBook = new ECB.API.BLL.ecb_GuestBook();
				ECB.API.BLL.aspnet_Membership aspnet_Membership = new ECB.API.BLL.aspnet_Membership();
				ECB.API.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(text));
				if (model != null)
				{
					string configString = ConfigHelper.GetConfigString("UPLOADROOT");
					string text4 = string.Format("/userfiles/{0}/{1}/{2}/{3}/{4}/", new object[]
					{
						CodeTable.FileType.audios,
						model.ColumnID,
						model.UserId,
						DateTime.Now.ToString("yyyy"),
						DateTime.Now.ToString("MM")
					});
					if (!Directory.Exists(configString + text4))
					{
						Directory.CreateDirectory(configString + text4);
					}
					string text5 = Guid.NewGuid().ToString() + ".amr";
					string filename = configString + text4 + text5;
					httpPostedFile.SaveAs(filename);
					string text6 = text4 + text5;
					foreach (string text7 in text2.Split(new char[]
					{
						','
					}))
					{
						ECB.API.Model.ecb_GuestBook ecb_GuestBook2 = new ECB.API.Model.ecb_GuestBook();
						ecb_GuestBook2.ID = Guid.NewGuid();
						ecb_GuestBook2.ColumnId = model.ColumnID;
						ecb_GuestBook2.ColumnPath = model.ColumnPath;
						ecb_GuestBook2.Content = text6;
						ecb_GuestBook2.MsgType = 0;
						ecb_GuestBook2.ReceiveUserId = new Guid(text7);
						ecb_GuestBook2.SendTime = DateTime.Now;
						ecb_GuestBook2.SendUserId = model.UserId;
						ecb_GuestBook2.TimeSpan = timeSpan;
						if (ecb_GuestBook.Add(ecb_GuestBook2))
						{
							ECB.API.Model.xy_app_msg xy_app_msg = new ECB.API.Model.xy_app_msg();
							xy_app_msg.businessId = ecb_GuestBook2.ID.ToString();
							xy_app_msg.cateId = "06";
							xy_app_msg.catePath = "06";
							xy_app_msg.msg_content = "您有一条新的留言！";
							xy_app_msg.msg_title = "留言";
							xy_app_msg.msg_type = new int?(2);
							xy_app_msg.receive_type = new int?(3);
							xy_app_msg.send_time = new DateTime?(DateTime.Now);
							xy_app_msg.send_userId = new Guid(text);
							xy_app_msg.id = Guid.NewGuid();
							List<string> list = new List<string>();
							list.Add(text7);
							if (list.Count > 0)
							{
								xy_app_msg.receive_num = new int?(list.Count);
								new ECB.API.BLL.xy_app_msg().SendMsgToPrents(xy_app_msg, list, "/htmls/app-list/guest-book.html", "");
							}
						}
					}
					actionResult.code = true;
					actionResult.msg = "发送成功";
					actionResult.data = text6;
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "用户身份失效，请重新登录";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "用户身份失效，请重新登录";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600022A RID: 554 RVA: 0x0002B0F4 File Offset: 0x000292F4
		private void AddTextGuest(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.Form["userId"];
			string text2 = context.Request.Form["toUserIds"];
			string content = context.Request.Form["msg"];
			if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
			{
				ECB.API.BLL.ecb_GuestBook ecb_GuestBook = new ECB.API.BLL.ecb_GuestBook();
				ECB.API.BLL.aspnet_Membership aspnet_Membership = new ECB.API.BLL.aspnet_Membership();
				ECB.API.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(text));
				if (model != null)
				{
					foreach (string text3 in text2.Split(new char[]
					{
						','
					}))
					{
						ECB.API.Model.ecb_GuestBook ecb_GuestBook2 = new ECB.API.Model.ecb_GuestBook();
						ecb_GuestBook2.ID = Guid.NewGuid();
						ecb_GuestBook2.ColumnId = model.ColumnID;
						ecb_GuestBook2.ColumnPath = model.ColumnPath;
						ecb_GuestBook2.Content = content;
						ecb_GuestBook2.MsgType = 1;
						ecb_GuestBook2.ReceiveUserId = new Guid(text3);
						ecb_GuestBook2.SendTime = DateTime.Now;
						ecb_GuestBook2.SendUserId = model.UserId;
						if (ecb_GuestBook.Add(ecb_GuestBook2))
						{
							ECB.API.Model.xy_app_msg xy_app_msg = new ECB.API.Model.xy_app_msg();
							xy_app_msg.businessId = ecb_GuestBook2.ID.ToString();
							xy_app_msg.cateId = "06";
							xy_app_msg.catePath = "06";
							xy_app_msg.msg_content = "您有一条新的留言！";
							xy_app_msg.msg_title = "留言";
							xy_app_msg.msg_type = new int?(2);
							xy_app_msg.receive_type = new int?(3);
							xy_app_msg.send_time = new DateTime?(DateTime.Now);
							xy_app_msg.send_userId = new Guid(text);
							xy_app_msg.id = Guid.NewGuid();
							List<string> list = new List<string>();
							list.Add(text3);
							if (list.Count > 0)
							{
								xy_app_msg.receive_num = new int?(list.Count);
								new ECB.API.BLL.xy_app_msg().SendMsgToPrents(xy_app_msg, list, "/htmls/app-list/guest-book.html", "");
							}
						}
					}
					actionResult.code = true;
					actionResult.msg = "发送成功";
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "用户身份失效，请重新登录";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "用户身份失效，请重新登录";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600022B RID: 555 RVA: 0x0002B3A8 File Offset: 0x000295A8
		private void GetFamilys(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["ClassId"];
			if (!string.IsNullOrEmpty(text))
			{
				ECB.API.BLL.JC_StudentInfos jc_StudentInfos = new ECB.API.BLL.JC_StudentInfos();
				DataSet familys = jc_StudentInfos.GetFamilys(new Guid(text));
				if (familys != null && familys.Tables.Count > 0 && familys.Tables[0].Rows.Count > 0)
				{
					List<guest_manager.CollapseEntity> list = new List<guest_manager.CollapseEntity>();
					foreach (object obj in familys.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						guest_manager.CollapseEntity item = new guest_manager.CollapseEntity
						{
							id = dataRow["UserId"].ToString(),
							name = dataRow["Name"].ToString(),
							photo = ((dataRow["Photo"] != null) ? dataRow["Photo"].ToString() : "")
						};
						list.Add(item);
					}
					actionResult.code = true;
					actionResult.data = list;
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "未获信息";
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

		// Token: 0x0600022C RID: 556 RVA: 0x0002B59C File Offset: 0x0002979C
		private void GetChilds(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["userId"];
			if (!string.IsNullOrEmpty(text))
			{
				ECB.API.BLL.JC_StudentFamily jc_StudentFamily = new ECB.API.BLL.JC_StudentFamily();
				DataSet childs = jc_StudentFamily.GetChilds(new Guid(text));
				if (childs != null && childs.Tables.Count > 0 && childs.Tables[0].Rows.Count > 0)
				{
					List<guest_manager.CollapseEntity> list = new List<guest_manager.CollapseEntity>();
					foreach (object obj in childs.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						guest_manager.CollapseEntity item = new guest_manager.CollapseEntity
						{
							id = dataRow["StudentId"].ToString(),
							name = dataRow["StudentName"].ToString(),
							photo = ((dataRow["Photo"] != null) ? dataRow["Photo"].ToString() : "")
						};
						list.Add(item);
					}
					actionResult.code = true;
					actionResult.data = list;
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "未获取到信息";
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

		// Token: 0x0600022D RID: 557 RVA: 0x0002B790 File Offset: 0x00029990
		private void GetPreList(HttpContext context)
		{
			Guid empty = Guid.Empty;
			int count = 10;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["userId"];
			string text2 = context.Request.QueryString["pageSize"];
			string text3 = context.Request.QueryString["id"];
			if (!string.IsNullOrEmpty(text2) && text2 != "0")
			{
				int.TryParse(text2, out count);
			}
			if (!string.IsNullOrEmpty(text3))
			{
				Guid.TryParse(text3, out empty);
			}
			Guid userId;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out userId))
			{
				DateTime endTime = DateTime.Now;
				ECB.API.BLL.ecb_GuestBook ecb_GuestBook = new ECB.API.BLL.ecb_GuestBook();
				if (empty != Guid.Empty)
				{
					ECB.API.Model.ecb_GuestBook model = ecb_GuestBook.GetModel(empty);
					bool flag;
					if (model != null)
					{
						DateTime sendTime = model.SendTime;
						flag = (1 == 0);
					}
					else
					{
						flag = true;
					}
					if (!flag)
					{
						endTime = model.SendTime;
					}
				}
				DataTable dataTable = ecb_GuestBook.GetPreList(count, userId, empty, endTime).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (dataRow["MsgType"].ToString() == "1")
						{
							if (userId.ToString().ToLower() == dataRow["ReceiveUserId"].ToString().ToLower())
							{
								this.readmsg(userId, dataRow["ID"].ToString());
							}
						}
					}
					actionResult.data = dataTable;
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

		// Token: 0x0600022E RID: 558 RVA: 0x0002BA18 File Offset: 0x00029C18
		public void readmsg(Guid userId, string Ids)
		{
			if (!string.IsNullOrEmpty(Ids))
			{
				ECB.API.BLL.xy_app_msg_receive xy_app_msg_receive = new ECB.API.BLL.xy_app_msg_receive();
				Ids = DataSecurity.FilteSQLStr(Ids);
				Ids = "'" + Ids.Replace(",", "','") + "'";
				xy_app_msg_receive.ReadMessage(userId, Ids);
			}
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0002BA6C File Offset: 0x00029C6C
		private void GetAfterList(HttpContext context)
		{
			Guid empty = Guid.Empty;
			int count = 10;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["userId"];
			string text2 = context.Request.QueryString["pageSize"];
			string text3 = context.Request.QueryString["id"];
			if (!string.IsNullOrEmpty(text2) && text2 != "0")
			{
				int.TryParse(text2, out count);
			}
			if (!string.IsNullOrEmpty(text3))
			{
				Guid.TryParse(text3, out empty);
			}
			Guid userId;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out userId))
			{
				DateTime endTime = DateTime.Now.AddDays(-1.0);
				ECB.API.BLL.ecb_GuestBook ecb_GuestBook = new ECB.API.BLL.ecb_GuestBook();
				if (empty != Guid.Empty)
				{
					ECB.API.Model.ecb_GuestBook model = ecb_GuestBook.GetModel(empty);
					bool flag;
					if (model != null)
					{
						DateTime sendTime = model.SendTime;
						flag = (1 == 0);
					}
					else
					{
						flag = true;
					}
					if (!flag)
					{
						endTime = model.SendTime;
					}
				}
				DataTable dataTable = ecb_GuestBook.GetAfterList(count, userId, empty, endTime).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (dataRow["MsgType"].ToString() == "1")
						{
							if (userId.ToString().ToLower() == dataRow["ReceiveUserId"].ToString().ToLower())
							{
								this.readmsg(userId, dataRow["ID"].ToString());
							}
						}
					}
					actionResult.data = dataTable;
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

		// Token: 0x06000230 RID: 560 RVA: 0x0002BD04 File Offset: 0x00029F04
		private void GetList(HttpContext context)
		{
			DateTime now = DateTime.Now;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["userId"];
			string text2 = context.Request.QueryString["date"];
			if (!string.IsNullOrEmpty(text2))
			{
				DateTime.TryParse(text2, out now);
			}
			Guid userId;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out userId))
			{
				ECB.API.BLL.ecb_GuestBook ecb_GuestBook = new ECB.API.BLL.ecb_GuestBook();
				if (now == DateTime.MinValue)
				{
					now = DateTime.Now;
				}
				DateTime begin = DateTime.Parse(now.AddDays(-1.0).ToString("yyyy-MM-dd 23:59:59"));
				DateTime end = DateTime.Parse(now.AddDays(1.0).ToString("yyyy-MM-dd 00:00:00"));
				DataTable dataTable = ecb_GuestBook.GetList(userId, begin, end).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					actionResult.data = dataTable;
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

		// Token: 0x06000231 RID: 561 RVA: 0x0002BE7C File Offset: 0x0002A07C
		private void GetClassList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			ECB.API.BLL.JC_GradeInfos jc_GradeInfos = new ECB.API.BLL.JC_GradeInfos();
			ECB.API.BLL.JC_ClassInfos jc_ClassInfos = new ECB.API.BLL.JC_ClassInfos();
			ECB.API.BLL.JC_Subjects jc_Subjects = new ECB.API.BLL.JC_Subjects();
			int columnId = 0;
			string text = context.Request.QueryString["columnId"];
			string text2 = context.Request.QueryString["isHeadTeacher"];
			string text3 = DataSecurity.FilteSQLStrAll(context.Request.QueryString["userName"]);
			actionResult.code = false;
			actionResult.msg = "未获取到请假信息";
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out columnId))
			{
				List<guest_manager.CollapseEntity> list = new List<guest_manager.CollapseEntity>();
				MembershipUser user = Membership.GetUser(text3);
				string text4 = "";
				if (user != null)
				{
					text4 = new ECB.API.BLL.aspnet_Roles().GetRoleLevel(new Guid(user.ProviderUserKey.ToString()));
				}
				DataSet dataSet;
				if (text4.Contains(6.ToString()) && !text4.Contains(4.ToString()))
				{
					dataSet = jc_Subjects.GetGradeByTeacher(columnId, text3);
				}
				else
				{
					dataSet = jc_GradeInfos.GetGradeBySchoolId(columnId.ToString());
				}
				if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
				{
					foreach (object obj in dataSet.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						DataSet dataSet2;
						if (text4.Contains(6.ToString()) && !text4.Contains(4.ToString()))
						{
							dataSet2 = jc_Subjects.GetTeachClass(columnId, text3, dataRow["ID"].ToString());
						}
						else
						{
							dataSet2 = jc_ClassInfos.GetList("GradeId='" + dataRow["ID"].ToString() + "'");
						}
						if (dataSet2.Tables[0].Rows.Count > 0)
						{
							guest_manager.CollapseEntity collapseEntity = new guest_manager.CollapseEntity
							{
								id = dataRow["ID"].ToString(),
								name = dataRow["GradeName"].ToString(),
								parentId = text.ToString()
							};
							if (dataSet2 != null && dataSet2.Tables.Count > 0 && dataSet2.Tables[0].Rows.Count > 0)
							{
								foreach (object obj2 in dataSet2.Tables[0].Rows)
								{
									DataRow dataRow2 = (DataRow)obj2;
									guest_manager.CollapseEntity item = new guest_manager.CollapseEntity
									{
										id = dataRow2["ID"].ToString(),
										name = dataRow2["ClassName"].ToString(),
										parentId = collapseEntity.id
									};
									collapseEntity.childs.Add(item);
								}
							}
							list.Add(collapseEntity);
						}
					}
				}
				if (list.Count > 0)
				{
					actionResult.code = true;
					actionResult.data = list;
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

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000232 RID: 562 RVA: 0x0002C2EC File Offset: 0x0002A4EC
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x02000030 RID: 48
		private class CollapseEntity
		{
			// Token: 0x1700008D RID: 141
			// (get) Token: 0x06000234 RID: 564 RVA: 0x0002C308 File Offset: 0x0002A508
			// (set) Token: 0x06000235 RID: 565 RVA: 0x0002C31F File Offset: 0x0002A51F
			public string name { get; set; }

			// Token: 0x1700008E RID: 142
			// (get) Token: 0x06000236 RID: 566 RVA: 0x0002C328 File Offset: 0x0002A528
			// (set) Token: 0x06000237 RID: 567 RVA: 0x0002C33F File Offset: 0x0002A53F
			public string id { get; set; }

			// Token: 0x1700008F RID: 143
			// (get) Token: 0x06000238 RID: 568 RVA: 0x0002C348 File Offset: 0x0002A548
			// (set) Token: 0x06000239 RID: 569 RVA: 0x0002C35F File Offset: 0x0002A55F
			public string photo { get; set; }

			// Token: 0x17000090 RID: 144
			// (get) Token: 0x0600023A RID: 570 RVA: 0x0002C368 File Offset: 0x0002A568
			// (set) Token: 0x0600023B RID: 571 RVA: 0x0002C37F File Offset: 0x0002A57F
			public string path { get; set; }

			// Token: 0x17000091 RID: 145
			// (get) Token: 0x0600023C RID: 572 RVA: 0x0002C388 File Offset: 0x0002A588
			// (set) Token: 0x0600023D RID: 573 RVA: 0x0002C39F File Offset: 0x0002A59F
			public string parentId { get; set; }

			// Token: 0x04000103 RID: 259
			public List<guest_manager.CollapseEntity> childs = new List<guest_manager.CollapseEntity>();
		}
	}
}
