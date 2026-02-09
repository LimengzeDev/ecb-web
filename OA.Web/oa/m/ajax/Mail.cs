using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using Newtonsoft.Json;
using OA.BLL;
using OA.Common;
using OA.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace OA.Web.oa.m.ajax
{
	// Token: 0x02000103 RID: 259
	public class Mail : IHttpHandler
	{
		// Token: 0x06000640 RID: 1600 RVA: 0x000764C0 File Offset: 0x000746C0
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.Form["type"];
			string a;
			if ((a = text) != null)
			{
				if (a == "mailreceivelist")
				{
					this.GetMailReceiveList(context);
					return;
				}
				if (a == "mailinfo")
				{
					this.GetMailInfo(context);
					return;
				}
				if (!(a == "SendMail"))
				{
					return;
				}
				this.SendMail(context);
			}
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x00076528 File Offset: 0x00074728
		public int GetColumnID(string userId)
		{
			if (this._columnId == 0)
			{
				OA.BLL.BM_Areas bm_Areas = new OA.BLL.BM_Areas();
				DataSet areaInfo = bm_Areas.GetAreaInfo(new Guid(userId));
				if (areaInfo.Tables[0].Rows.Count > 0)
				{
					this._columnId = int.Parse(areaInfo.Tables[0].Rows[0]["ColumnID"].ToString());
				}
				else
				{
					this._columnId = 0;
				}
			}
			return this._columnId;
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x000765AC File Offset: 0x000747AC
		public string GetColumnPath(string userId)
		{
			if (this._columnPath == "")
			{
				OA.BLL.BM_Areas bm_Areas = new OA.BLL.BM_Areas();
				DataSet areaInfo = bm_Areas.GetAreaInfo(new Guid(userId));
				if (areaInfo.Tables[0].Rows.Count > 0)
				{
					this._columnPath = areaInfo.Tables[0].Rows[0]["ColumnPath"].ToString();
				}
				else
				{
					this._columnPath = "";
				}
			}
			return this._columnPath;
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x00076638 File Offset: 0x00074838
		private void GetMailReceiveList(HttpContext context)
		{
			Guid guid;
			Guid.TryParse(this._ac.UserId, out guid);
			int pageIndex = int.Parse(context.Request.Form["page"]);
			string text = context.Request.Form["keyword"];
			Mail.MailReceiveList mailReceiveList = new Mail.MailReceiveList();
			string text2 = "States = 1 and MailID in(SELECT MailID FROM OA_MailReceive WHERE IsDelete = 0 and ReceiverID = '" + guid + "')";
			if (!string.IsNullOrEmpty(text))
			{
				text2 = text2 + " and MailTitle like '" + YunEdu.Common.DataSecurity.FilteSQLStr(text) + "%'";
			}
			string orderConditon = "SendTime desc";
			string fieldShow = "[MailID],[MailTitle],[SenderID],[SendTime]";
			IList<Mail.MailReceive> list = new List<Mail.MailReceive>();
			foreach (object obj in OA.Common.GetRecordByPageOrder.GetListByPage("OA_MailInfo", 5, pageIndex, fieldShow, text2, orderConditon).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					list.Add(new Mail.MailReceive
					{
						MailID = dataRow["MailID"].ToString(),
						MailTitle = dataRow["MailTitle"].ToString(),
						SendUser = new OA.BLL.aspnet_Users().GetCName(new Guid(dataRow["SenderID"].ToString())),
						SendTime = dataRow["SendTime"].ToString()
					});
				}
				catch (Exception)
				{
				}
			}
			mailReceiveList.MailReceive = list;
			mailReceiveList.totalCount = OA.Common.GetRecordByPageOrder.GetCount("OA_MailInfo", text2);
			mailReceiveList.totalPages = (mailReceiveList.totalCount + 5 - 1) / 5;
			if (mailReceiveList.totalPages == 0)
			{
				mailReceiveList.totalCount = 0;
				mailReceiveList.totalPages = 1;
			}
			context.Response.Write(JsonConvert.SerializeObject(mailReceiveList));
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x00076830 File Offset: 0x00074A30
		public void GetMailInfo(HttpContext context)
		{
			string text = context.Request.Form["mailId"];
			Mail.MailInfo mailInfo = new Mail.MailInfo();
			if (OA.Common.DataSecurity.IsGuid(text))
			{
				this.model_mail = this.bll_mail.GetModel(new Guid(text));
				mailInfo.Title = this.model_mail.MailTitle;
				mailInfo.Sender = this.bll_user.GetCName(this.model_mail.SenderID);
				mailInfo.SendNo = this.bll_user.GetModel(this.model_mail.SenderID).UserName;
				mailInfo.Time = this.model_mail.SendTime.Value.ToString("yyyy-MM-dd HH:mm");
				DataSet list = this.bll_mailReceive.GetList("MailID='" + this.model_mail.MailID + "'");
				IList<Mail.ReceiveUser> list2 = new List<Mail.ReceiveUser>();
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					list2.Add(new Mail.ReceiveUser
					{
						Name = this.bll_user.GetCName(new Guid(dataRow["ReceiverID"].ToString())),
						No = this.bll_user.GetModel(new Guid(dataRow["ReceiverID"].ToString())).UserName
					});
				}
				mailInfo.Receiver = list2;
				mailInfo.Content = this.model_mail.MailContent;
				if (this.model_mail.IsFiles)
				{
					mailInfo.Files = this.bll_files.GetModelList("MailID='" + this.model_mail.MailID + "'");
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(mailInfo));
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x00076A44 File Offset: 0x00074C44
		public void SendMail(HttpContext context)
		{
			string s = "";
			string text = context.Request.Form["rUser"];
			string text2 = context.Request.Form["txtTitle"];
			string text3 = string.IsNullOrEmpty(context.Request.Form["isImportant"]) ? "off" : context.Request.Form["isImportant"];
			string text4 = string.IsNullOrEmpty(context.Request.Form["chIsHuizhi"]) ? "off" : context.Request.Form["chIsHuizhi"];
			string mailContent = context.Request.Form["txtContent"];
			string s2 = context.Request.Form["flag"];
			try
			{
				this.model_mail = new OA.Model.OA_MailInfo();
				this.model_mail.MailID = Guid.NewGuid();
				this.model_mail.ColumnID = new int?(this._ac.modelAreaUser.ColumnID);
				this.model_mail.ColumnPath = this._ac.modelAreaUser.ColumnPath;
				this.model_mail.SenderID = new Guid(this._ac.UserId);
				this.model_mail.SendTime = new DateTime?(DateTime.Now);
				this.model_mail.States = new int?(int.Parse(s2));
				List<OA.Model.JC_Department> modelByUserId = this.bllDept.GetModelByUserId(new Guid(this._ac.UserId));
				if (modelByUserId != null && modelByUserId.Count > 0)
				{
					this.model_mail.DeptID = new int?(modelByUserId[0].ID);
				}
				this.model_mail.MailTitle = OA.Common.DataSecurity.FilteSQLStrAll(text2.Trim());
				this.model_mail.MailContent = mailContent;
				this.model_mail.MailRank = new int?(int.Parse(text3.Equals("on") ? "1" : "0"));
				this.model_mail.IsReceipt = (int.Parse(text4.Equals("on") ? "1" : "0") == 1);
				this.model_mail.IsFiles = false;
				this.model_mail.IsDelete = false;
				this.model_mail.IsDustbin = false;
				this.model_mail.AllReceiverID = text;
				bool flag = this.bll_mail.Add(this.model_mail);
				if (flag)
				{
					OA.Model.OA_MailReceive oa_MailReceive = new OA.Model.OA_MailReceive();
					for (int i = 0; i < this.model_mail.AllReceiverID.Split(new char[]
					{
						','
					}).Length; i++)
					{
						string text5 = this.model_mail.AllReceiverID.Split(new char[]
						{
							','
						})[i];
						if (text5 != "")
						{
							oa_MailReceive.MailID = this.model_mail.MailID;
							oa_MailReceive.ReceiverID = new Guid(text5);
							OA.Model.UserInfos userInfos = new OA.Model.UserInfos();
							userInfos = new OA.BLL.UserInfos().GetModelByUserId(new Guid(text5));
							if (userInfos != null)
							{
								DataSet list = new OA.BLL.JC_TeacherDept().GetList("TeacherNo='" + userInfos.UserNo + "'");
								oa_MailReceive.DeptID = new int?((list.Tables[0].Rows.Count > 0) ? int.Parse(list.Tables[0].Rows[0]["DeptId"].ToString()) : 0);
							}
							oa_MailReceive.ColumnID = new int?(this.GetColumnID(text5));
							oa_MailReceive.ColumnPath = this.GetColumnPath(text5);
							oa_MailReceive.IsRead = false;
							oa_MailReceive.IsDelete = false;
							this.bll_mailReceive.Add(oa_MailReceive);
						}
					}
				}
				s = "success";
				QySendMessageApi qySendMessageApi = new QySendMessageApi();
				text = text.Substring(0, text.Length - 1);
				string[] array = text.Split(new char[]
				{
					','
				});
				string text6 = "";
				string text7 = "";
				string cname = this.bll_user.GetCName(new Guid(this._ac.UserId));
				string str = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/oa/mail/mail_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
				new List<string>();
				foreach (string str2 in array)
				{
					text7 = text7 + "'" + str2 + "',";
				}
				text7 = text7.Substring(0, text7.Length - 1);
				int num = 0;
				List<YunEdu.Model.aspnet_Users> modelList = this.bll_user.GetModelList(string.Format("UserId in ({0})", text7));
				foreach (YunEdu.Model.aspnet_Users aspnet_Users in modelList)
				{
					num++;
					text6 = text6 + aspnet_Users.UserName + "|";
					if (num % 100 == 0 || num == modelList.Count)
					{
						QyNewsMessage qyNewsMessage = new QyNewsMessage();
						QyArticlesNews qyArticlesNews = new QyArticlesNews();
						text6 = text6.Substring(0, text6.Length - 1);
						if (text2.Length > 18)
						{
							text2 = text2.Substring(0, 18) + "...";
						}
						qyArticlesNews.title = text2;
						qyArticlesNews.description = cname + "给您发送了一封邮件。";
						qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/evaluate.jpg";
						qyArticlesNews.url = context.Request.Url.Authority + "/m/oa/mail/mail_list.html?category=oa&MenuId=" + str;
						qyNewsMessage.news.articles.Add(qyArticlesNews);
						qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.我的邮件, "");
						qyNewsMessage.touser = text6;
						qyNewsMessage.toparty = null;
						qyNewsMessage.totag = null;
						qySendMessageApi.SendMessage(qyNewsMessage);
						text6 = "";
					}
				}
			}
			catch (Exception ex)
			{
				s = ex.Message;
			}
			context.Response.Write(s);
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000646 RID: 1606 RVA: 0x000770E4 File Offset: 0x000752E4
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000B3D RID: 2877
		private const int PageSize = 5;

		// Token: 0x04000B3E RID: 2878
		private OA.BLL.OA_MailInfo bll_mail = new OA.BLL.OA_MailInfo();

		// Token: 0x04000B3F RID: 2879
		private OA.Model.OA_MailInfo model_mail = new OA.Model.OA_MailInfo();

		// Token: 0x04000B40 RID: 2880
		private OA.BLL.JC_Department bllDept = new OA.BLL.JC_Department();

		// Token: 0x04000B41 RID: 2881
		private OA.BLL.OA_MailReceive bll_mailReceive = new OA.BLL.OA_MailReceive();

		// Token: 0x04000B42 RID: 2882
		private OA.BLL.OA_Files bll_files = new OA.BLL.OA_Files();

		// Token: 0x04000B43 RID: 2883
		private YunEdu.BLL.aspnet_Users bll_user = new YunEdu.BLL.aspnet_Users();

		// Token: 0x04000B44 RID: 2884
		private YunEdu.BLL.aspnet_Modules_m bllmodule_m = new YunEdu.BLL.aspnet_Modules_m();

		// Token: 0x04000B45 RID: 2885
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x04000B46 RID: 2886
		private int _columnId;

		// Token: 0x04000B47 RID: 2887
		private string _columnPath = "";

		// Token: 0x02000104 RID: 260
		public class MailReceiveList
		{
			// Token: 0x170000B3 RID: 179
			// (get) Token: 0x06000648 RID: 1608 RVA: 0x0007715E File Offset: 0x0007535E
			// (set) Token: 0x06000649 RID: 1609 RVA: 0x00077166 File Offset: 0x00075366
			public IList<Mail.MailReceive> MailReceive { get; set; }

			// Token: 0x170000B4 RID: 180
			// (get) Token: 0x0600064A RID: 1610 RVA: 0x0007716F File Offset: 0x0007536F
			// (set) Token: 0x0600064B RID: 1611 RVA: 0x00077177 File Offset: 0x00075377
			public int totalPages { get; set; }

			// Token: 0x170000B5 RID: 181
			// (get) Token: 0x0600064C RID: 1612 RVA: 0x00077180 File Offset: 0x00075380
			// (set) Token: 0x0600064D RID: 1613 RVA: 0x00077188 File Offset: 0x00075388
			public int totalCount { get; set; }
		}

		// Token: 0x02000105 RID: 261
		public class MailReceive
		{
			// Token: 0x170000B6 RID: 182
			// (get) Token: 0x0600064F RID: 1615 RVA: 0x00077199 File Offset: 0x00075399
			// (set) Token: 0x06000650 RID: 1616 RVA: 0x000771A1 File Offset: 0x000753A1
			public string MailID { get; set; }

			// Token: 0x170000B7 RID: 183
			// (get) Token: 0x06000651 RID: 1617 RVA: 0x000771AA File Offset: 0x000753AA
			// (set) Token: 0x06000652 RID: 1618 RVA: 0x000771B2 File Offset: 0x000753B2
			public string MailTitle { get; set; }

			// Token: 0x170000B8 RID: 184
			// (get) Token: 0x06000653 RID: 1619 RVA: 0x000771BB File Offset: 0x000753BB
			// (set) Token: 0x06000654 RID: 1620 RVA: 0x000771C3 File Offset: 0x000753C3
			public string SendUser { get; set; }

			// Token: 0x170000B9 RID: 185
			// (get) Token: 0x06000655 RID: 1621 RVA: 0x000771CC File Offset: 0x000753CC
			// (set) Token: 0x06000656 RID: 1622 RVA: 0x000771D4 File Offset: 0x000753D4
			public string SendTime { get; set; }
		}

		// Token: 0x02000106 RID: 262
		public class ReceiveUser
		{
			// Token: 0x170000BA RID: 186
			// (get) Token: 0x06000658 RID: 1624 RVA: 0x000771E5 File Offset: 0x000753E5
			// (set) Token: 0x06000659 RID: 1625 RVA: 0x000771ED File Offset: 0x000753ED
			public string Name { get; set; }

			// Token: 0x170000BB RID: 187
			// (get) Token: 0x0600065A RID: 1626 RVA: 0x000771F6 File Offset: 0x000753F6
			// (set) Token: 0x0600065B RID: 1627 RVA: 0x000771FE File Offset: 0x000753FE
			public string No { get; set; }
		}

		// Token: 0x02000107 RID: 263
		public class MailSend
		{
			// Token: 0x170000BC RID: 188
			// (get) Token: 0x0600065D RID: 1629 RVA: 0x0007720F File Offset: 0x0007540F
			// (set) Token: 0x0600065E RID: 1630 RVA: 0x00077217 File Offset: 0x00075417
			public string ReceiverId { get; set; }

			// Token: 0x170000BD RID: 189
			// (get) Token: 0x0600065F RID: 1631 RVA: 0x00077220 File Offset: 0x00075420
			// (set) Token: 0x06000660 RID: 1632 RVA: 0x00077228 File Offset: 0x00075428
			public string Title { get; set; }

			// Token: 0x170000BE RID: 190
			// (get) Token: 0x06000661 RID: 1633 RVA: 0x00077231 File Offset: 0x00075431
			// (set) Token: 0x06000662 RID: 1634 RVA: 0x00077239 File Offset: 0x00075439
			public string Content { get; set; }

			// Token: 0x170000BF RID: 191
			// (get) Token: 0x06000663 RID: 1635 RVA: 0x00077242 File Offset: 0x00075442
			// (set) Token: 0x06000664 RID: 1636 RVA: 0x0007724A File Offset: 0x0007544A
			public string IsImportant { get; set; }

			// Token: 0x170000C0 RID: 192
			// (get) Token: 0x06000665 RID: 1637 RVA: 0x00077253 File Offset: 0x00075453
			// (set) Token: 0x06000666 RID: 1638 RVA: 0x0007725B File Offset: 0x0007545B
			public string IsHuiZhi { get; set; }

			// Token: 0x170000C1 RID: 193
			// (get) Token: 0x06000667 RID: 1639 RVA: 0x00077264 File Offset: 0x00075464
			// (set) Token: 0x06000668 RID: 1640 RVA: 0x0007726C File Offset: 0x0007546C
			public string flag { get; set; }

			// Token: 0x170000C2 RID: 194
			// (get) Token: 0x06000669 RID: 1641 RVA: 0x00077275 File Offset: 0x00075475
			// (set) Token: 0x0600066A RID: 1642 RVA: 0x0007727D File Offset: 0x0007547D
			public string UserId { get; set; }
		}

		// Token: 0x02000108 RID: 264
		public class MailInfo
		{
			// Token: 0x170000C3 RID: 195
			// (get) Token: 0x0600066C RID: 1644 RVA: 0x0007728E File Offset: 0x0007548E
			// (set) Token: 0x0600066D RID: 1645 RVA: 0x00077296 File Offset: 0x00075496
			public string Title { get; set; }

			// Token: 0x170000C4 RID: 196
			// (get) Token: 0x0600066E RID: 1646 RVA: 0x0007729F File Offset: 0x0007549F
			// (set) Token: 0x0600066F RID: 1647 RVA: 0x000772A7 File Offset: 0x000754A7
			public string Sender { get; set; }

			// Token: 0x170000C5 RID: 197
			// (get) Token: 0x06000670 RID: 1648 RVA: 0x000772B0 File Offset: 0x000754B0
			// (set) Token: 0x06000671 RID: 1649 RVA: 0x000772B8 File Offset: 0x000754B8
			public string SendNo { get; set; }

			// Token: 0x170000C6 RID: 198
			// (get) Token: 0x06000672 RID: 1650 RVA: 0x000772C1 File Offset: 0x000754C1
			// (set) Token: 0x06000673 RID: 1651 RVA: 0x000772C9 File Offset: 0x000754C9
			public string Time { get; set; }

			// Token: 0x170000C7 RID: 199
			// (get) Token: 0x06000674 RID: 1652 RVA: 0x000772D2 File Offset: 0x000754D2
			// (set) Token: 0x06000675 RID: 1653 RVA: 0x000772DA File Offset: 0x000754DA
			public IList<Mail.ReceiveUser> Receiver { get; set; }

			// Token: 0x170000C8 RID: 200
			// (get) Token: 0x06000676 RID: 1654 RVA: 0x000772E3 File Offset: 0x000754E3
			// (set) Token: 0x06000677 RID: 1655 RVA: 0x000772EB File Offset: 0x000754EB
			public string Content { get; set; }

			// Token: 0x170000C9 RID: 201
			// (get) Token: 0x06000678 RID: 1656 RVA: 0x000772F4 File Offset: 0x000754F4
			// (set) Token: 0x06000679 RID: 1657 RVA: 0x000772FC File Offset: 0x000754FC
			public IList<OA.Model.OA_Files> Files { get; set; }
		}
	}
}
