using System;
using System.Data;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.DBUtility;
using YunEdu.Model;
using YunEdu.SSO;

namespace YunEdu.Web.Admin.ajax
{
	// Token: 0x02000108 RID: 264
	public class GetSSOHandler : IHttpHandler
	{
		// Token: 0x06000700 RID: 1792 RVA: 0x000974E0 File Offset: 0x000956E0
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			context.Response.ContentEncoding = Encoding.UTF8;
			string key;
			switch (key = context.Request["type"])
			{
			case "sso_setting":
				context.Response.Write(this.SSOSetting(context));
				return;
			case "setting_list":
				context.Response.Write(this.SettingList(context));
				return;
			case "app_list":
				context.Response.Write(this.GetAppList(context));
				return;
			case "app_del":
				context.Response.Write(this.DelApp(context));
				return;
			case "useronline":
				context.Response.Write(this.UserOnline());
				return;
			case "user_off":
				context.Response.Write(this.UserOffline(context));
				return;
			case "user_logon":
				context.Response.Write(this.UserLogon(context));
				break;

				return;
			}
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x00097648 File Offset: 0x00095848
		private string SettingList(HttpContext context)
		{
			string text = context.Request.Form["hid"];
			this.sb = new StringBuilder();
			if (!string.IsNullOrEmpty(text) && text != "1")
			{
				this._strWhere = "AreaID=" + text;
			}
			DataSet list = this.bllconfig.GetList(this._strWhere);
			foreach (object obj in list.Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				this.sb.Append("<tr>");
				this.sb.AppendFormat("<td><input name=chkItem1 type=\"checkbox\" class=\"checkboxes\" value=\"{0}\" /></td>", dataRow["ConfigID"].ToString());
				this.sb.AppendFormat("<td align=center>{0}</td>", this.blloauth_config.GetJc_ConfigArea(dataRow["ConfigID"].ToString()));
				this.sb.AppendFormat("<td align=center>{0}</td>", this.blloauth_config.GetJc_ConfigName(dataRow["ConfigID"].ToString()));
				this.sb.AppendFormat("<td align=center>{0}</td>", dataRow["SSOServicePath"].ToString());
				this.sb.AppendFormat("<td><img src=/admin/images/{0}.gif></td>", dataRow["IsOpenSSO"].ToString());
				this.sb.AppendFormat("<td><a href=jc_sso_setting.aspx?&ctlId=btnEdit&act=Edit&id={0} class=btnGray>修改</a></td>", dataRow["ConfigID"].ToString());
				this.sb.Append("</tr>");
			}
			return this.sb.ToString();
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x0009781C File Offset: 0x00095A1C
		private string SSOSetting(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = context.Request.Form["ptid"];
			YunEdu.Model.OAuth_Config config = YunEdu.BLL.OAuth_Config.GetConfig(text);
			if (config != null)
			{
				stringBuilder.Append("{");
				stringBuilder.Append("\"config\":[{");
				stringBuilder.Append("\"SSOServicePath\":\"" + config.SSOServicePath + "\",");
				stringBuilder.Append("\"SSOLoginPath\":\"" + config.SSOLoginPath + "\",");
				stringBuilder.Append("\"SSOLogoutPath\":\"" + config.SSOLogoutPath + "\"");
				stringBuilder.Append("}]");
				stringBuilder.Append("}");
			}
			else
			{
				YunEdu.Model.JC_Config model = new YunEdu.BLL.JC_Config().GetModel(new Guid(text));
				string text2 = DESEncrypt.Decrypt(model.DomainName, "Xue@Yun%66");
				if (!text2.Contains("http"))
				{
					text2 = "http://" + text2;
				}
				if (text2.LastIndexOf('/') != text2.Length)
				{
					text2 += "/";
				}
				stringBuilder.Append("{");
				stringBuilder.Append("\"jc\":[{");
				stringBuilder.Append("\"jcPath\":\"" + text2 + "\"");
				stringBuilder.Append("}]");
				stringBuilder.Append("}");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x00097988 File Offset: 0x00095B88
		private string GetAppList(HttpContext context)
		{
			string text = context.Request.Form["hid"];
			this.sb = new StringBuilder();
			if (!string.IsNullOrEmpty(text) && text != "1")
			{
				this._strWhere = "ConfigID in (SELECT ConfigID FROM OAuth_Config WHERE AreaID=" + text + ")";
			}
			DataSet list = this.bllwebsite.GetList(this._strWhere);
			foreach (object obj in list.Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				this.sb.Append("<tr>");
				this.sb.AppendFormat("<td><input name=chkItem1 type=\"checkbox\" class=\"checkboxes\" value=\"{0}\" /></td>", dataRow["WebSiteID"].ToString());
				this.sb.AppendFormat("<td align=center>{0}</td>", this.blloauth_config.GetJc_ConfigArea(dataRow["ConfigID"].ToString()));
				this.sb.AppendFormat("<td align=center>{0}</td>", this.blloauth_config.GetJc_ConfigName(dataRow["ConfigID"].ToString()));
				this.sb.AppendFormat("<td align=center>{0}</td>", this.blloauth_config.GetJc_ConfigUrl(dataRow["ConfigID"].ToString()));
				this.sb.AppendFormat("<td align=center>{0}</td>", "");
				this.sb.AppendFormat("<td align=center>{0}</td>", dataRow["SiteName"].ToString());
				this.sb.AppendFormat("<td align=center>{0}</td>", dataRow["AppKey"].ToString());
				this.sb.AppendFormat("<td>{0}</td>", dataRow["SiteDomain"].ToString());
				this.sb.AppendFormat("<td><img src=/admin/images/{0}.gif></td>", dataRow["IsUsed"].ToString());
				this.sb.AppendFormat("<td>{0}</td>", dataRow["SiteSummary"].ToString());
				this.sb.AppendFormat("<td><a id={0} class=btnGray href=javascript:void(0); onclick=showDialog('{1}','{2}');>详细</a> <a id={3} href=javascript:void(0); onclick=showDialog('{4}','{5}'); class=btnGray>修改</a></td>", new object[]
				{
					"btnShow_" + dataRow["WebSiteID"].ToString(),
					"btnShow_" + dataRow["WebSiteID"].ToString(),
					dataRow["WebSiteID"].ToString(),
					"btnEdit_" + dataRow["WebSiteID"].ToString(),
					"btnEdit_" + dataRow["WebSiteID"].ToString(),
					dataRow["WebSiteID"].ToString()
				});
				this.sb.Append("</tr>");
			}
			return this.sb.ToString();
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x00097CA0 File Offset: 0x00095EA0
		private string DelApp(HttpContext context)
		{
			string text = "0";
			string result = "";
			try
			{
				if (!string.IsNullOrEmpty(context.Request.Form["val"]))
				{
					text = "";
					string text2 = StringPlus.SQLSafe(context.Request.Form["val"]);
					for (int i = 0; i < text2.Split(new char[]
					{
						','
					}).Length; i++)
					{
						string text3 = text2.Split(new char[]
						{
							','
						})[i];
						if (!string.IsNullOrWhiteSpace(text3))
						{
							this.modelwebsite = this.bllwebsite.GetModel(int.Parse(text3));
							if (this.modelwebsite != null)
							{
								this.bllwebsite.Delete(this.modelwebsite.WebSiteID);
								text += "1";
							}
							else
							{
								text += "2";
							}
						}
					}
				}
				if (text == "0")
				{
					result = "操作失败！请重新尝试或刷新页面。";
				}
				else if (text.Contains("2"))
				{
					result = "部分操作失败！可能是ID不存在。";
				}
				else
				{
					result = "操作成功！";
				}
			}
			catch (Exception)
			{
				result = "error";
			}
			return result;
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x00097DEC File Offset: 0x00095FEC
		private string UserOnline()
		{
			GetSSOHandler.ModelList modelList = new GetSSOHandler.ModelList();
			this.sb = new StringBuilder();
			foreach (object obj in GetRecordByPageOrder.GetList("OAuth_UserOnline", this._pageSize, int.Parse(this._page), "*", this._strWhere, this._orderCondition, DbHelperSQL.CommonConnection).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					this.sb.Append("<tr>");
					this.sb.Append("<td><input name=\"chkItem1\" type=\"checkbox\" class=\"checkboxes\" value=\"" + dataRow["OnlineID"].ToString() + "\" /></td>");
					this.sb.Append("<td>" + dataRow["UserName"].ToString() + "</td>");
					this.sb.Append("<td align=center>" + dataRow["Ticket"].ToString() + "</td>");
					this.sb.Append("<td align=center>" + dataRow["LoginTime"].ToString() + "</td>");
					this.sb.Append("<td align=center>" + dataRow["RefreshTime"].ToString() + "</td>");
					this.sb.Append("<td align=center>" + dataRow["UserFrom"].ToString() + "</td>");
					this.sb.Append("<td align=center>" + dataRow["LoginIP"].ToString() + "</td>");
					this.sb.Append("<td align=center>" + dataRow["ColumnPath"].ToString() + "</td>");
					this.sb.Append("<td align=center>" + ((dataRow["ServerType"].ToString() == "1") ? "本地" : dataRow["ServerType"].ToString()) + "</td>");
					this.sb.Append("<td>");
					this.sb.AppendFormat("<a id={0} class=btnGray href=javascript:void(0); onclick=\"showDialog('{1}', '{2}');\">查看</a>", "btnShow_" + dataRow["OnlineID"].ToString(), "btnShow_" + dataRow["OnlineID"].ToString(), dataRow["Ticket"].ToString());
					this.sb.AppendFormat(" <a class=btnYellow href=javascript:Offline('{0}');>下线</a>", dataRow["Ticket"].ToString());
					this.sb.Append("</td>");
					this.sb.Append("</tr>");
				}
				catch (Exception)
				{
				}
			}
			modelList.Content = this.sb.ToString();
			modelList.totalCount = GetRecordByPageOrder.GetCount("OAuth_UserOnline", this._strWhere, DbHelperSQL.CommonConnection);
			modelList.totalPages = (modelList.totalCount + this._pageSize - 1) / this._pageSize;
			if (modelList.totalPages == 0)
			{
				modelList.Content = "<tr><td colspan=\"11\">暂无数据</td></tr>";
				modelList.totalCount = 0;
				modelList.totalPages = 1;
			}
			return JsonConvert.SerializeObject(modelList);
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x00098188 File Offset: 0x00096388
		private string UserLogon(HttpContext context)
		{
			this.sb = new StringBuilder();
			DataSet list = new YunEdu.BLL.OAuth_UserLogon().GetList("Ticket='" + context.Request.QueryString["token"] + "'");
			foreach (object obj in list.Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				WebLoginUser webLoginUser = new WebLoginUser();
				webLoginUser = webLoginUser.GetByToken(context.Request.QueryString["token"]);
				this.modelwebsite = this.bllwebsite.GetModelByAppKey(dataRow["AppKey"].ToString());
				this.modelapplication = this.bllapplication.GetModel(this.modelwebsite.ApplicationID);
				this.sb.Append("<tr>");
				this.sb.AppendFormat("<td align=center>{0}</td>", webLoginUser.UserName);
				this.sb.AppendFormat("<td align=center>{0}</td>", this.modelapplication.ApplicationName + "[" + this.modelapplication.Description + "]");
				this.sb.AppendFormat("<td align=center>{0}</td>", dataRow["LogonTime"].ToString());
				this.sb.AppendFormat("<td align=center>{0}</td>", dataRow["LastUpdateTime"].ToString());
				this.sb.Append("</tr>");
			}
			if (this.sb.Length == 0)
			{
				this.sb.Append("<td colspan=4>暂未登录其他子系统</td>");
			}
			return this.sb.ToString();
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x00098370 File Offset: 0x00096570
		private string UserOffline(HttpContext context)
		{
			string result = "";
			try
			{
				string token = context.Request.Form["token"];
				WebLoginUser webLoginUser = new WebLoginUser();
				webLoginUser.SignOut(token);
				result = "success";
			}
			catch (Exception ex)
			{
				result = ex.Message;
			}
			return result;
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000708 RID: 1800 RVA: 0x000983CC File Offset: 0x000965CC
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000D5D RID: 3421
		private YunEdu.BLL.OAuth_Config bllconfig = new YunEdu.BLL.OAuth_Config();

		// Token: 0x04000D5E RID: 3422
		private YunEdu.Model.OAuth_Config modelconfig = new YunEdu.Model.OAuth_Config();

		// Token: 0x04000D5F RID: 3423
		private YunEdu.BLL.OAuth_WebSites bllwebsite = new YunEdu.BLL.OAuth_WebSites();

		// Token: 0x04000D60 RID: 3424
		private YunEdu.Model.OAuth_WebSites modelwebsite = new YunEdu.Model.OAuth_WebSites();

		// Token: 0x04000D61 RID: 3425
		private YunEdu.BLL.aspnet_Applications bllapplication = new YunEdu.BLL.aspnet_Applications();

		// Token: 0x04000D62 RID: 3426
		private YunEdu.Model.aspnet_Applications modelapplication = new YunEdu.Model.aspnet_Applications();

		// Token: 0x04000D63 RID: 3427
		private YunEdu.BLL.OAuth_Config blloauth_config = new YunEdu.BLL.OAuth_Config();

		// Token: 0x04000D64 RID: 3428
		private string _page = "1";

		// Token: 0x04000D65 RID: 3429
		private string _strWhere = "1=1";

		// Token: 0x04000D66 RID: 3430
		private string _orderCondition = "LoginTime desc";

		// Token: 0x04000D67 RID: 3431
		private int _pageSize = 15;

		// Token: 0x04000D68 RID: 3432
		private StringBuilder sb = new StringBuilder();

		// Token: 0x02000109 RID: 265
		public class ModelList
		{
			// Token: 0x1700005E RID: 94
			// (get) Token: 0x0600070A RID: 1802 RVA: 0x00098464 File Offset: 0x00096664
			// (set) Token: 0x0600070B RID: 1803 RVA: 0x0009846C File Offset: 0x0009666C
			public string Content { get; set; }

			// Token: 0x1700005F RID: 95
			// (get) Token: 0x0600070C RID: 1804 RVA: 0x00098475 File Offset: 0x00096675
			// (set) Token: 0x0600070D RID: 1805 RVA: 0x0009847D File Offset: 0x0009667D
			public int totalPages { get; set; }

			// Token: 0x17000060 RID: 96
			// (get) Token: 0x0600070E RID: 1806 RVA: 0x00098486 File Offset: 0x00096686
			// (set) Token: 0x0600070F RID: 1807 RVA: 0x0009848E File Offset: 0x0009668E
			public int totalCount { get; set; }
		}
	}
}
