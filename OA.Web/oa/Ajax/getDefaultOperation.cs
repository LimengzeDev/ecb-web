using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.SessionState;
using Newtonsoft.Json;
using OA.BLL;
using OA.Common;
using OA.Model;
using OA.Modules.Page;
using YunEdu.Authority;

namespace OA.Web.oa.Ajax
{
	// Token: 0x020000B2 RID: 178
	public class getDefaultOperation : IHttpHandler, IRequiresSessionState
	{
		// Token: 0x060003B8 RID: 952 RVA: 0x000457F4 File Offset: 0x000439F4
		public void ProcessRequest(HttpContext context)
		{
			if (context.Request.QueryString["tp"] != null)
			{
				this._type = context.Request.QueryString["tp"];
			}
			string type;
			switch (type = this._type)
			{
			case "todayqiandao":
				this.GetQianDaoInfo(context);
				return;
			case "doqiandao":
				this.DoQianDao(context);
				return;
			case "messagelist":
				this.MessageList(context);
				return;
			case "setread":
				this.SetRead(context);
				return;
			case "readall":
				this.ReadAll(context);
				return;
			case "loadgongwen_revice":
				this.LoadGongWen("revice", context);
				return;
			case "loadgongwen_my":
				this.LoadGongWen("my", context);
				return;
			case "loadmail":
				this.LoadMail(context);
				return;
			case "loadgongwen":
				this.LoadGongWen("revice", context);
				break;

				return;
			}
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x00045958 File Offset: 0x00043B58
		private void GetQianDaoInfo(HttpContext context)
		{
			this._strWhere = string.Concat(new string[]
			{
				"UserID='",
				this._ac.UserId,
				"' and KaoQingTime BETWEEN '",
				DateTime.Now.ToShortDateString(),
				" 00:00:00' AND '",
				DateTime.Now.ToShortDateString(),
				" 23:59:59'"
			});
			DataSet list = this.blltsheet.GetList(this._strWhere);
			string text = "";
			string text2 = "";
			string text3 = "0";
			foreach (object obj in list.Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				DateTime dateTime = DateTime.Parse(dataRow["KaoQingTime"].ToString());
				string a;
				if ((a = dataRow["Type"].ToString()) != null)
				{
					if (!(a == "1"))
					{
						if (a == "2")
						{
							text2 = dateTime.ToString("HH:mm");
						}
					}
					else
					{
						text = dateTime.ToString("HH:mm");
					}
				}
			}
			if (text == "")
			{
				text3 = "1";
				text = "未签";
			}
			if (text2 == "")
			{
				text3 = "1";
				text2 = "未签";
			}
			context.Response.Write(string.Concat(new string[]
			{
				"{\"Start\":\"",
				Json.String2Json(text),
				"\",\"End\":\"",
				Json.String2Json(text2),
				"\",\"CanQD\":\"",
				text3,
				"\"}"
			}));
		}

		// Token: 0x060003BA RID: 954 RVA: 0x00045B40 File Offset: 0x00043D40
		private void DoQianDao(HttpContext context)
		{
			OA.BLL.OA_WorkCheckSetting oa_WorkCheckSetting = new OA.BLL.OA_WorkCheckSetting();
			OA.Model.OA_WorkCheckSetting oa_WorkCheckSetting2 = oa_WorkCheckSetting.GetModel(oa_WorkCheckSetting.GetSetID(this._ac.modelAreaUser.ColumnPath));
			if (oa_WorkCheckSetting2 == null)
			{
				oa_WorkCheckSetting2 = oa_WorkCheckSetting.GetNomalSet();
			}
			getDefaultOperation.QianDaoModel qianDaoModel = new getDefaultOperation.QianDaoModel();
			this._strWhere = string.Concat(new string[]
			{
				"UserID='",
				this._ac.UserId,
				"' and KaoQingTime BETWEEN '",
				DateTime.Now.ToShortDateString(),
				" 00:00:00' AND '",
				DateTime.Now.ToShortDateString(),
				" 23:59:59'"
			});
			int recordCount = this.blltsheet.GetRecordCount(this._strWhere);
			if (recordCount < 2)
			{
				this.modeltsheet = new OA.Model.OA_TimeSheets();
				this.modeltsheet.KaoQingTime = new DateTime?(DateTime.Now);
				this.modeltsheet.UserID = new Guid(this._ac.UserId);
				this._strWhere += " and Type=1";
				if (this.blltsheet.GetRecordCount(this._strWhere) > 0)
				{
					this.modeltsheet.Type = new int?(2);
					qianDaoModel.IsKQOver = true;
				}
				else
				{
					this.modeltsheet.Type = new int?(1);
				}
				this.modeltsheet.AreaId = new int?(this._ac.modelAreaUser.ColumnID);
				this.modeltsheet.AreaPath = this._ac.modelAreaUser.ColumnPath;
				this.modeltsheet.WorkBeginTime = oa_WorkCheckSetting2.WorkBeginTime;
				this.modeltsheet.WorkEndTime = oa_WorkCheckSetting2.WorkEndTime;
				this.blltsheet.Add(this.modeltsheet);
				qianDaoModel.IsSuccess = true;
				qianDaoModel.KQTime = this.modeltsheet.KaoQingTime.Value.ToString("HH:mm");
				qianDaoModel.Type = this.modeltsheet.Type.Value;
			}
			else
			{
				qianDaoModel.IsSuccess = false;
			}
			context.Response.Write(JsonConvert.SerializeObject(qianDaoModel));
		}

		// Token: 0x060003BB RID: 955 RVA: 0x00045D68 File Offset: 0x00043F68
		private void MessageList(HttpContext context)
		{
			if (context.Request.QueryString["page"] != null)
			{
				this._page = context.Request.QueryString["page"].ToString();
				context.Session["msgPage"] = this._page;
			}
			this._strWhere = "(IsGlobal=1 or MessageID in (select MessageID from OA_MessageRead where ReadUser='" + this._ac.UserId + "'))";
			AdminHomePage.ModelList modelList = new AdminHomePage.ModelList();
			this.sb = new StringBuilder();
			int num = 0;
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_Messages", this._pageSize, int.Parse(this._page), "*", this._strWhere, this._orderCondition).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					this.sb.Append("<tr>");
					string str = (dataRow["IsImportant"].ToString() == "True") ? "<font color=red>[重要]</font>" : "";
					this.sb.Append("<td><input name=\"chkItem1\" type=\"checkbox\" class=\"checkboxes\" value=\"" + dataRow["MessageID"].ToString() + "\" /></td>");
					this.sb.Append("<td>" + str + dataRow["MsgTitle"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["MsgContent"].ToString() + "</td>");
					string cname = new OA.BLL.aspnet_Users().GetCName(new Guid(dataRow["FromUser"].ToString()));
					this.sb.Append("<td>" + cname + "</td>");
					this.sb.Append("<td>" + dataRow["CreateTime"].ToString() + "</td>");
					string messageStauts = this.bllread.GetMessageStauts(dataRow["MessageID"].ToString(), this._ac.UserId);
					this.sb.Append("<td>" + messageStauts + "</td>");
					if (messageStauts.Equals("<font color='red'>未读</font>"))
					{
						this.sb.Append(string.Concat(new object[]
						{
							"<td><a id=\"read_",
							num,
							"\" href=\"javascript:SetRead('",
							dataRow["MessageID"].ToString(),
							"');\">设为已读</a></td>"
						}));
					}
					else
					{
						this.sb.Append("<td>--</td>");
					}
					this.sb.Append("</tr>");
					num++;
				}
				catch (Exception)
				{
				}
			}
			modelList.Content = this.sb.ToString();
			modelList.totalCount = GetRecordByPageOrder.GetCount("OA_Messages", this._strWhere);
			modelList.totalPages = (modelList.totalCount + this._pageSize - 1) / this._pageSize;
			if (modelList.totalPages == 0)
			{
				modelList.Content = "<tr><td colspan=\"7\">暂无消息记录。</td></tr>";
				modelList.totalCount = 0;
				modelList.totalPages = 1;
			}
			context.Response.Write(JsonConvert.SerializeObject(modelList));
		}

		// Token: 0x060003BC RID: 956 RVA: 0x00046110 File Offset: 0x00044310
		private void SetRead(HttpContext context)
		{
			try
			{
				if (!string.IsNullOrEmpty(context.Request.Form["id"]))
				{
					this._idlist = StringPlus.SQLSafe(context.Request.Form["id"]);
					for (int i = 0; i < this._idlist.Split(new char[]
					{
						','
					}).Length; i++)
					{
						string text = this._idlist.Split(new char[]
						{
							','
						})[i];
						if (!string.IsNullOrEmpty(text))
						{
							OA.Model.OA_MessageRead oa_MessageRead = this.bllread.GetModelByMsgID(text, this._ac.UserId);
							if (oa_MessageRead != null)
							{
								oa_MessageRead.IsRead = true;
								oa_MessageRead.ReadTime = new DateTime?(DateTime.Now);
								this.bllread.Update(oa_MessageRead);
							}
							else
							{
								oa_MessageRead = new OA.Model.OA_MessageRead();
								oa_MessageRead.IsRead = true;
								oa_MessageRead.MessageID = new int?(int.Parse(text));
								oa_MessageRead.ReadTime = new DateTime?(DateTime.Now);
								oa_MessageRead.ReadUser = new Guid(this._ac.UserId);
								this.bllread.Add(oa_MessageRead);
							}
						}
					}
				}
				context.Response.Write("success");
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message.ToString());
			}
			finally
			{
				context.Response.End();
			}
		}

		// Token: 0x060003BD RID: 957 RVA: 0x000462B4 File Offset: 0x000444B4
		private void ReadAll(HttpContext context)
		{
			try
			{
				string strWhere = "(MessageID in (select MessageID from OA_MessageRead where ReadUser='" + this._ac.UserId + "' and IsRead=0))";
				foreach (object obj in this.bllmessage.GetList(strWhere).Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string text = dataRow["MessageID"].ToString();
					if (!string.IsNullOrEmpty(text))
					{
						OA.Model.OA_MessageRead oa_MessageRead = this.bllread.GetModelByMsgID(text, this._ac.UserId);
						if (oa_MessageRead != null)
						{
							oa_MessageRead.IsRead = true;
							oa_MessageRead.ReadTime = new DateTime?(DateTime.Now);
							this.bllread.Update(oa_MessageRead);
						}
						else
						{
							oa_MessageRead = new OA.Model.OA_MessageRead();
							oa_MessageRead.IsRead = true;
							oa_MessageRead.MessageID = new int?(int.Parse(text));
							oa_MessageRead.ReadTime = new DateTime?(DateTime.Now);
							oa_MessageRead.ReadUser = new Guid(this._ac.UserId);
							this.bllread.Add(oa_MessageRead);
						}
					}
				}
				context.Response.Write("success");
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message.ToString());
			}
			finally
			{
				context.Response.End();
			}
		}

		// Token: 0x060003BE RID: 958 RVA: 0x0004646C File Offset: 0x0004466C
		private void LoadGongWen(string type, HttpContext context)
		{
			this._pageSize = 5;
			this._orderCondition = "GongWenID desc";
			if (type != null)
			{
				if (!(type == "revice"))
				{
					if (type == "my")
					{
						this._strWhere = "SendUserID='" + this._ac.UserId + "'";
					}
				}
				else
				{
					this._strWhere = string.Concat(new string[]
					{
						"GongWenStatus=1 and (IsGlobal=1 or (LiuChengID > 0 and NowNode in (SELECT LiuChengID FROM OA_LiuCheng WHERE CheckUsers LIKE '%",
						this._ac.UserId,
						"%')) or ReceiveUsers LIKE '%",
						this._ac.UserId,
						"%')"
					});
				}
			}
			new AdminHomePage.ModelList();
			this.sb = new StringBuilder();
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_GongWen", this._pageSize, int.Parse(this._page), "*", this._strWhere, this._orderCondition).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					this.sb.AppendFormat("<li><a href={0}>{1}</a><span>[{2}]</span></li>", "/oa/Admin/office/Office_GongWen_Look.aspx?id=" + dataRow["GongWenID"].ToString(), dataRow["GongWenTitle"].ToString(), DateTime.Parse(dataRow["UpdateTime"].ToString()).ToShortDateString());
				}
				catch (Exception)
				{
				}
			}
			context.Response.Write(this.sb.ToString());
		}

		// Token: 0x060003BF RID: 959 RVA: 0x00046628 File Offset: 0x00044828
		private void LoadMail(HttpContext context)
		{
			this._pageSize = 6;
			this._orderCondition = "SendTime desc";
			this._strWhere = "States = 1 and MailID in(SELECT MailID FROM OA_MailReceive WHERE IsDelete = 0 and IsRead = 0 and ReceiverID = '" + this._ac.UserId + "')";
			new AdminHomePage.ModelList();
			this.sb = new StringBuilder();
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_MailInfo", this._pageSize, int.Parse(this._page), "*", this._strWhere, this._orderCondition).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					this.sb.AppendFormat("<li><a href={0}>{1}</a></li>", "/oa/Admin/Mail/mail_content_display.aspx?id=" + dataRow["MailID"].ToString(), dataRow["MailTitle"].ToString());
				}
				catch (Exception)
				{
				}
			}
			context.Response.Write(this.sb.ToString());
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060003C0 RID: 960 RVA: 0x00046758 File Offset: 0x00044958
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040008B7 RID: 2231
		private OA.BLL.OA_TimeSheets blltsheet = new OA.BLL.OA_TimeSheets();

		// Token: 0x040008B8 RID: 2232
		private OA.Model.OA_TimeSheets modeltsheet = new OA.Model.OA_TimeSheets();

		// Token: 0x040008B9 RID: 2233
		private OA.BLL.OA_Messages bllmessage = new OA.BLL.OA_Messages();

		// Token: 0x040008BA RID: 2234
		private OA.Model.OA_Messages modelmessage = new OA.Model.OA_Messages();

		// Token: 0x040008BB RID: 2235
		private OA.BLL.OA_MessageRead bllread = new OA.BLL.OA_MessageRead();

		// Token: 0x040008BC RID: 2236
		private OA.BLL.OA_UserInfo blluser = new OA.BLL.OA_UserInfo();

		// Token: 0x040008BD RID: 2237
		private OA.Model.OA_UserInfo modeluser = new OA.Model.OA_UserInfo();

		// Token: 0x040008BE RID: 2238
		private OA.BLL.JC_MessageRead bllMessageRead = new OA.BLL.JC_MessageRead();

		// Token: 0x040008BF RID: 2239
		private OA.Model.JC_MessageRead modelMessageRead = new OA.Model.JC_MessageRead();

		// Token: 0x040008C0 RID: 2240
		private string _idlist = "";

		// Token: 0x040008C1 RID: 2241
		private string _type = "";

		// Token: 0x040008C2 RID: 2242
		private string _page = "1";

		// Token: 0x040008C3 RID: 2243
		private string _strWhere = "1=1";

		// Token: 0x040008C4 RID: 2244
		private string _orderCondition = "CreateTime desc";

		// Token: 0x040008C5 RID: 2245
		private int _pageSize = 15;

		// Token: 0x040008C6 RID: 2246
		private StringBuilder sb = new StringBuilder();

		// Token: 0x040008C7 RID: 2247
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x020000B3 RID: 179
		public class QianDaoModel
		{
			// Token: 0x17000024 RID: 36
			// (get) Token: 0x060003C2 RID: 962 RVA: 0x00046827 File Offset: 0x00044A27
			// (set) Token: 0x060003C3 RID: 963 RVA: 0x0004682F File Offset: 0x00044A2F
			public string KQTime { get; set; }

			// Token: 0x17000025 RID: 37
			// (get) Token: 0x060003C4 RID: 964 RVA: 0x00046838 File Offset: 0x00044A38
			// (set) Token: 0x060003C5 RID: 965 RVA: 0x00046840 File Offset: 0x00044A40
			public int Type { get; set; }

			// Token: 0x17000026 RID: 38
			// (get) Token: 0x060003C6 RID: 966 RVA: 0x00046849 File Offset: 0x00044A49
			// (set) Token: 0x060003C7 RID: 967 RVA: 0x00046851 File Offset: 0x00044A51
			public bool IsSuccess { get; set; }

			// Token: 0x17000027 RID: 39
			// (get) Token: 0x060003C8 RID: 968 RVA: 0x0004685A File Offset: 0x00044A5A
			// (set) Token: 0x060003C9 RID: 969 RVA: 0x00046862 File Offset: 0x00044A62
			public bool IsKQOver { get; set; }
		}
	}
}
