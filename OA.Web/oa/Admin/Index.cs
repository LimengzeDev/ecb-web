using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common.DEncrypt;
using OA.SSO;
using YunEdu.Authority;

namespace OA.Web.oa.Admin
{
	// Token: 0x0200006C RID: 108
	public class Index : AdminCommonJC
	{
		// Token: 0x0600026E RID: 622 RVA: 0x00030EC4 File Offset: 0x0002F0C4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.baseYunEduServer = AppConnection.GetOauth(base.Request.Url.Authority.ToLower()).SSOServicePath;
				this.ltHeader.Text = this.HeaderHtml(base.UserId);
				Guid applicationId = new aspnet_Applications().GetApplicationId();
				this.hid_appId.Value = applicationId.ToString();
				this._moduleStr = base.AuthorityStr;
				if (!string.IsNullOrEmpty(this._moduleStr))
				{
					this._strWhere = string.Format(" AppId='{2}' and ParentModuleId='0' and ModuleType={1} and charindex('|'+ModuleId+'|','{0}')>0", this._moduleStr, 1, applicationId);
					aspnet_Modules aspnet_Modules = new aspnet_Modules();
					DataSet list = aspnet_Modules.GetList(0, this._strWhere, "SortId");
					if (list != null && list.Tables.Count > 0)
					{
						this._strResult.Append("<div class=\"dl-main-nav\"><ul id=\"J_Nav\" class=\"nav-list ks-clear\">");
						DataTable dataTable = list.Tables[0];
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							this._strResult.AppendFormat("<li class=\"nav-item\"><a style=\"background:url({0}) no-repeat center 10px;\">{1}</a></li>\r\n", this.baseYunEduServer + dataRow["ModuleImg"].ToString(), dataRow["ModuleName"].ToString());
						}
						this._strResult.Append("</ul></div>");
						this.ltNavList.Text = this._strResult.ToString();
					}
				}
				base.Title = "数字办公系统";
			}
		}

		// Token: 0x0600026F RID: 623 RVA: 0x00031084 File Offset: 0x0002F284
		public string HeaderHtml(string userId)
		{
			string result;
			try
			{
				string absoluteUri = base.Request.Url.AbsoluteUri;
				this.sso_service_path = AppConnection.GetOauth(base.Request.Url.Authority.ToLower()).SSOServicePath;
				aspnet_Users aspnet_Users = new aspnet_Users();
				string cname = aspnet_Users.GetCName(new Guid(userId));
				string text = "【" + DESEncrypt.Decrypt(base.Request.Cookies["RolesDescription"].Value) + "】";
				if (userId != "")
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("<ul>");
					stringBuilder.Append("<li><a href=\"" + this.sso_service_path + "\" target=\"_parent\">返回教育云</a></li>");
					stringBuilder.Append("<li><a href=\"javascript:logout();\" target=\"_parent\">[退出]</a></li>");
					stringBuilder.Append("</ul>");
					stringBuilder.Append("<div class=\"user\">");
					stringBuilder.AppendFormat("<span title={0}>{1}</span>", text, cname + text);
					stringBuilder.Append("<i>消息</i>");
					stringBuilder.AppendFormat("<b>{0}</b>", this.bllmessage.GetUserMessageCount(userId, false, false));
					stringBuilder.Append("</div>");
					result = stringBuilder.ToString();
				}
				else
				{
					result = "用户不存在";
				}
			}
			catch (Exception ex)
			{
				result = ex.Message;
			}
			return result;
		}

		// Token: 0x04000539 RID: 1337
		private OA_Messages bllmessage = new OA_Messages();

		// Token: 0x0400053A RID: 1338
		private string _strWhere = "";

		// Token: 0x0400053B RID: 1339
		private string _moduleStr = "";

		// Token: 0x0400053C RID: 1340
		private StringBuilder _strResult = new StringBuilder();

		// Token: 0x0400053D RID: 1341
		private string baseYunEduServer = "";

		// Token: 0x0400053E RID: 1342
		private string sso_service_path = "";

		// Token: 0x0400053F RID: 1343
		protected HtmlHead Head1;

		// Token: 0x04000540 RID: 1344
		protected HtmlForm form1;

		// Token: 0x04000541 RID: 1345
		protected Literal Literal1;

		// Token: 0x04000542 RID: 1346
		protected Literal ltNavList;

		// Token: 0x04000543 RID: 1347
		protected Literal ltHeader;

		// Token: 0x04000544 RID: 1348
		protected HiddenField hid_appId;
	}
}
