using System;
using System.Collections.Generic;
using System.Data;
using System.Web.Http;
using Newtonsoft.Json;
using OA.BLL;
using OA.Common;
using OA.Model;

namespace OA.WebApi
{
	// Token: 0x02000012 RID: 18
	public class MailController : BaseController
	{
		// Token: 0x060000A4 RID: 164 RVA: 0x00004160 File Offset: 0x00002360
		[HttpGet]
		[ActionName("maillist")]
		public string MailList(string user, int d)
		{
			Guid guid;
			Guid.TryParse(user, out guid);
			this._page = d;
			MailController.MailReceiveList mailReceiveList = new MailController.MailReceiveList();
			this._strWhere = "States = 1 and MailID in(SELECT MailID FROM OA_MailReceive WHERE IsDelete = 0 and ReceiverID = '" + guid + "')";
			this._orderCondition = "SendTime desc";
			this._field = "[MailID],[MailTitle],[SenderID],[SendTime]";
			IList<MailController.MailReceive> list = new List<MailController.MailReceive>();
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_MailInfo", this._pageSize, this._page, this._field, this._strWhere, this._orderCondition).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					list.Add(new MailController.MailReceive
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
			mailReceiveList.totalCount = GetRecordByPageOrder.GetCount("OA_MailInfo", this._strWhere);
			mailReceiveList.totalPages = (mailReceiveList.totalCount + this._pageSize - 1) / this._pageSize;
			if (mailReceiveList.totalPages == 0)
			{
				mailReceiveList.totalCount = 0;
				mailReceiveList.totalPages = 1;
			}
			return JsonConvert.SerializeObject(mailReceiveList);
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00004320 File Offset: 0x00002520
		[ActionName("mailinfo")]
		[HttpGet]
		public string GetMailInfo(string user, string d)
		{
			MailController.MailInfo mailInfo = new MailController.MailInfo();
			if (DataSecurity.IsGuid(d))
			{
				this.modelMail = this.bllMail.GetModel(new Guid(d));
				mailInfo.Title = this.modelMail.MailTitle;
				mailInfo.Sender = this.bllUsers.GetCName(this.modelMail.SenderID);
				try
				{
					mailInfo.SendNo = this.blluser.GetModelByUserId(this.modelMail.SenderID).UserNo;
				}
				catch
				{
					mailInfo.SendNo = "";
				}
				mailInfo.Time = this.modelMail.SendTime.Value.ToString("yyyy-MM-dd HH:mm");
				DataSet list = this.bllMR.GetList("MailID='" + d + "'");
				IList<MailController.ReceiveUser> list2 = new List<MailController.ReceiveUser>();
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					MailController.ReceiveUser receiveUser = new MailController.ReceiveUser();
					receiveUser.Name = this.bllUsers.GetCName(new Guid(dataRow["ReceiverID"].ToString()));
					try
					{
						receiveUser.No = this.blluser.GetModelByUserId(new Guid(dataRow["ReceiverID"].ToString())).UserNo;
					}
					catch
					{
						receiveUser.No = "";
					}
					list2.Add(receiveUser);
				}
				mailInfo.Receiver = list2;
				mailInfo.Content = this.modelMail.MailContent;
				if (this.modelMail.IsFiles)
				{
					mailInfo.Files = this.bllFiles.GetModelList("MailID='" + d + "'");
				}
			}
			return JsonConvert.SerializeObject(mailInfo);
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00004534 File Offset: 0x00002734
		[HttpPost]
		[ActionName("sendmail")]
		public string SendMail(MailController.MailSend mail)
		{
			OA.BLL.OA_MailInfo oa_MailInfo = new OA.BLL.OA_MailInfo();
			OA.Model.OA_MailInfo oa_MailInfo2 = new OA.Model.OA_MailInfo();
			OA.BLL.JC_Department jc_Department = new OA.BLL.JC_Department();
			OA.BLL.OA_MailReceive oa_MailReceive = new OA.BLL.OA_MailReceive();
			string result = "";
			try
			{
				oa_MailInfo2.MailID = Guid.NewGuid();
				oa_MailInfo2.ColumnID = new int?(base.GetColumnID(mail.UserId));
				oa_MailInfo2.ColumnPath = base.GetColumnPath(mail.UserId);
				oa_MailInfo2.SenderID = new Guid(mail.UserId);
				oa_MailInfo2.SendTime = new DateTime?(DateTime.Now);
				oa_MailInfo2.States = new int?(int.Parse(mail.flag));
				List<OA.Model.JC_Department> modelByUserId = jc_Department.GetModelByUserId(new Guid(mail.UserId));
				if (modelByUserId != null && modelByUserId.Count > 0)
				{
					oa_MailInfo2.DeptID = new int?(modelByUserId[0].ID);
				}
				oa_MailInfo2.MailTitle = DataSecurity.FilteSQLStrAll(mail.Title.Trim());
				oa_MailInfo2.MailContent = mail.Content;
				oa_MailInfo2.MailRank = new int?(int.Parse(mail.IsImportant));
				oa_MailInfo2.IsReceipt = (int.Parse(mail.IsHuiZhi) == 1);
				oa_MailInfo2.IsFiles = false;
				oa_MailInfo2.IsDelete = false;
				oa_MailInfo2.IsDustbin = false;
				oa_MailInfo2.AllReceiverID = mail.ReceiverId;
				bool flag = oa_MailInfo.Add(oa_MailInfo2);
				if (flag)
				{
					OA.Model.OA_MailReceive oa_MailReceive2 = new OA.Model.OA_MailReceive();
					for (int i = 0; i < oa_MailInfo2.AllReceiverID.Split(new char[]
					{
						','
					}).Length; i++)
					{
						string text = oa_MailInfo2.AllReceiverID.Split(new char[]
						{
							','
						})[i];
						if (text != "")
						{
							oa_MailReceive2.MailID = oa_MailInfo2.MailID;
							oa_MailReceive2.ReceiverID = new Guid(text);
							OA.Model.UserInfos userInfos = new OA.Model.UserInfos();
							userInfos = new OA.BLL.UserInfos().GetModelByUserId(new Guid(text));
							if (userInfos != null)
							{
								DataSet list = new OA.BLL.JC_TeacherDept().GetList("TeacherNo='" + userInfos.UserNo + "'");
								oa_MailReceive2.DeptID = new int?((list.Tables[0].Rows.Count > 0) ? int.Parse(list.Tables[0].Rows[0]["DeptId"].ToString()) : 0);
							}
							oa_MailReceive2.ColumnID = new int?(base.GetColumnID(text));
							oa_MailReceive2.ColumnPath = base.GetColumnPath(text);
							oa_MailReceive2.IsRead = false;
							oa_MailReceive2.IsDelete = false;
							oa_MailReceive.Add(oa_MailReceive2);
						}
					}
				}
				result = "success";
			}
			catch (Exception ex)
			{
				result = ex.Message;
			}
			return result;
		}

		// Token: 0x04000053 RID: 83
		private OA.BLL.OA_MailInfo bllMail = new OA.BLL.OA_MailInfo();

		// Token: 0x04000054 RID: 84
		private OA.Model.OA_MailInfo modelMail = new OA.Model.OA_MailInfo();

		// Token: 0x04000055 RID: 85
		private OA.BLL.OA_MailReceive bllMR = new OA.BLL.OA_MailReceive();

		// Token: 0x04000056 RID: 86
		private OA.Model.OA_MailReceive modelMR = new OA.Model.OA_MailReceive();

		// Token: 0x04000057 RID: 87
		private OA.BLL.UserInfos blluser = new OA.BLL.UserInfos();

		// Token: 0x04000058 RID: 88
		private OA.Model.UserInfos modeluser = new OA.Model.UserInfos();

		// Token: 0x04000059 RID: 89
		private OA.BLL.JC_Department bllDept = new OA.BLL.JC_Department();

		// Token: 0x0400005A RID: 90
		private OA.Model.aspnet_Users modelUsers = new OA.Model.aspnet_Users();

		// Token: 0x0400005B RID: 91
		private OA.BLL.aspnet_Users bllUsers = new OA.BLL.aspnet_Users();

		// Token: 0x0400005C RID: 92
		private OA.BLL.OA_Files bllFiles = new OA.BLL.OA_Files();

		// Token: 0x0400005D RID: 93
		private OA.Model.OA_Files modelFiles = new OA.Model.OA_Files();

		// Token: 0x0400005E RID: 94
		private string _strWhere = "1=1";

		// Token: 0x0400005F RID: 95
		private string _orderCondition = "";

		// Token: 0x04000060 RID: 96
		private string _field = "";

		// Token: 0x04000061 RID: 97
		private int _page = 1;

		// Token: 0x04000062 RID: 98
		private int _pageSize = 5;

		// Token: 0x02000013 RID: 19
		public class MailReceiveList
		{
			// Token: 0x17000040 RID: 64
			// (get) Token: 0x060000A8 RID: 168 RVA: 0x000048C7 File Offset: 0x00002AC7
			// (set) Token: 0x060000A9 RID: 169 RVA: 0x000048CF File Offset: 0x00002ACF
			public IList<MailController.MailReceive> MailReceive { get; set; }

			// Token: 0x17000041 RID: 65
			// (get) Token: 0x060000AA RID: 170 RVA: 0x000048D8 File Offset: 0x00002AD8
			// (set) Token: 0x060000AB RID: 171 RVA: 0x000048E0 File Offset: 0x00002AE0
			public int totalPages { get; set; }

			// Token: 0x17000042 RID: 66
			// (get) Token: 0x060000AC RID: 172 RVA: 0x000048E9 File Offset: 0x00002AE9
			// (set) Token: 0x060000AD RID: 173 RVA: 0x000048F1 File Offset: 0x00002AF1
			public int totalCount { get; set; }
		}

		// Token: 0x02000014 RID: 20
		public class MailReceive
		{
			// Token: 0x17000043 RID: 67
			// (get) Token: 0x060000AF RID: 175 RVA: 0x00004902 File Offset: 0x00002B02
			// (set) Token: 0x060000B0 RID: 176 RVA: 0x0000490A File Offset: 0x00002B0A
			public string MailID { get; set; }

			// Token: 0x17000044 RID: 68
			// (get) Token: 0x060000B1 RID: 177 RVA: 0x00004913 File Offset: 0x00002B13
			// (set) Token: 0x060000B2 RID: 178 RVA: 0x0000491B File Offset: 0x00002B1B
			public string MailTitle { get; set; }

			// Token: 0x17000045 RID: 69
			// (get) Token: 0x060000B3 RID: 179 RVA: 0x00004924 File Offset: 0x00002B24
			// (set) Token: 0x060000B4 RID: 180 RVA: 0x0000492C File Offset: 0x00002B2C
			public string SendUser { get; set; }

			// Token: 0x17000046 RID: 70
			// (get) Token: 0x060000B5 RID: 181 RVA: 0x00004935 File Offset: 0x00002B35
			// (set) Token: 0x060000B6 RID: 182 RVA: 0x0000493D File Offset: 0x00002B3D
			public string SendTime { get; set; }
		}

		// Token: 0x02000015 RID: 21
		public class ReceiveUser
		{
			// Token: 0x17000047 RID: 71
			// (get) Token: 0x060000B8 RID: 184 RVA: 0x0000494E File Offset: 0x00002B4E
			// (set) Token: 0x060000B9 RID: 185 RVA: 0x00004956 File Offset: 0x00002B56
			public string Name { get; set; }

			// Token: 0x17000048 RID: 72
			// (get) Token: 0x060000BA RID: 186 RVA: 0x0000495F File Offset: 0x00002B5F
			// (set) Token: 0x060000BB RID: 187 RVA: 0x00004967 File Offset: 0x00002B67
			public string No { get; set; }
		}

		// Token: 0x02000016 RID: 22
		public class MailSend
		{
			// Token: 0x17000049 RID: 73
			// (get) Token: 0x060000BD RID: 189 RVA: 0x00004978 File Offset: 0x00002B78
			// (set) Token: 0x060000BE RID: 190 RVA: 0x00004980 File Offset: 0x00002B80
			public string ReceiverId { get; set; }

			// Token: 0x1700004A RID: 74
			// (get) Token: 0x060000BF RID: 191 RVA: 0x00004989 File Offset: 0x00002B89
			// (set) Token: 0x060000C0 RID: 192 RVA: 0x00004991 File Offset: 0x00002B91
			public string Title { get; set; }

			// Token: 0x1700004B RID: 75
			// (get) Token: 0x060000C1 RID: 193 RVA: 0x0000499A File Offset: 0x00002B9A
			// (set) Token: 0x060000C2 RID: 194 RVA: 0x000049A2 File Offset: 0x00002BA2
			public string Content { get; set; }

			// Token: 0x1700004C RID: 76
			// (get) Token: 0x060000C3 RID: 195 RVA: 0x000049AB File Offset: 0x00002BAB
			// (set) Token: 0x060000C4 RID: 196 RVA: 0x000049B3 File Offset: 0x00002BB3
			public string IsImportant { get; set; }

			// Token: 0x1700004D RID: 77
			// (get) Token: 0x060000C5 RID: 197 RVA: 0x000049BC File Offset: 0x00002BBC
			// (set) Token: 0x060000C6 RID: 198 RVA: 0x000049C4 File Offset: 0x00002BC4
			public string IsHuiZhi { get; set; }

			// Token: 0x1700004E RID: 78
			// (get) Token: 0x060000C7 RID: 199 RVA: 0x000049CD File Offset: 0x00002BCD
			// (set) Token: 0x060000C8 RID: 200 RVA: 0x000049D5 File Offset: 0x00002BD5
			public string flag { get; set; }

			// Token: 0x1700004F RID: 79
			// (get) Token: 0x060000C9 RID: 201 RVA: 0x000049DE File Offset: 0x00002BDE
			// (set) Token: 0x060000CA RID: 202 RVA: 0x000049E6 File Offset: 0x00002BE6
			public string UserId { get; set; }
		}

		// Token: 0x02000017 RID: 23
		public class MailInfo
		{
			// Token: 0x17000050 RID: 80
			// (get) Token: 0x060000CC RID: 204 RVA: 0x000049F7 File Offset: 0x00002BF7
			// (set) Token: 0x060000CD RID: 205 RVA: 0x000049FF File Offset: 0x00002BFF
			public string Title { get; set; }

			// Token: 0x17000051 RID: 81
			// (get) Token: 0x060000CE RID: 206 RVA: 0x00004A08 File Offset: 0x00002C08
			// (set) Token: 0x060000CF RID: 207 RVA: 0x00004A10 File Offset: 0x00002C10
			public string Sender { get; set; }

			// Token: 0x17000052 RID: 82
			// (get) Token: 0x060000D0 RID: 208 RVA: 0x00004A19 File Offset: 0x00002C19
			// (set) Token: 0x060000D1 RID: 209 RVA: 0x00004A21 File Offset: 0x00002C21
			public string SendNo { get; set; }

			// Token: 0x17000053 RID: 83
			// (get) Token: 0x060000D2 RID: 210 RVA: 0x00004A2A File Offset: 0x00002C2A
			// (set) Token: 0x060000D3 RID: 211 RVA: 0x00004A32 File Offset: 0x00002C32
			public string Time { get; set; }

			// Token: 0x17000054 RID: 84
			// (get) Token: 0x060000D4 RID: 212 RVA: 0x00004A3B File Offset: 0x00002C3B
			// (set) Token: 0x060000D5 RID: 213 RVA: 0x00004A43 File Offset: 0x00002C43
			public IList<MailController.ReceiveUser> Receiver { get; set; }

			// Token: 0x17000055 RID: 85
			// (get) Token: 0x060000D6 RID: 214 RVA: 0x00004A4C File Offset: 0x00002C4C
			// (set) Token: 0x060000D7 RID: 215 RVA: 0x00004A54 File Offset: 0x00002C54
			public string Content { get; set; }

			// Token: 0x17000056 RID: 86
			// (get) Token: 0x060000D8 RID: 216 RVA: 0x00004A5D File Offset: 0x00002C5D
			// (set) Token: 0x060000D9 RID: 217 RVA: 0x00004A65 File Offset: 0x00002C65
			public IList<OA.Model.OA_Files> Files { get; set; }
		}
	}
}
