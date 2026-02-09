using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin
{
	// Token: 0x0200012C RID: 300
	public class home : AdminCommonJC
	{
		// Token: 0x0600080A RID: 2058 RVA: 0x000B2DA8 File Offset: 0x000B0FA8
		protected void Page_Load(object sender, EventArgs e)
		{
			this._domain = DESEncrypt.Encrypt(base.Request.Url.Authority.ToLower(), "Xue@Yun%66");
			if (!(base.Request.Cookies["IsEnableWelcome"].Value.ToLower() == "true"))
			{
				base.Response.Redirect("/admin/main.aspx");
				return;
			}
			if (base.RoleLevel.Contains(1.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(3.ToString()))
			{
				if (!base.IsPostBack)
				{
					this.InitPageView();
					this.DefaultBound();
					this.ValidatePwd();
					this.ValidateUserName();
					if (base.User.Identity.IsAuthenticated)
					{
						this.ltl_welcome.Text = string.Concat(new string[]
						{
							"<span class=\"welcome\">欢迎您：<h1>",
							DESEncrypt.Decrypt(base.Request.Cookies["UserCName"].Value),
							"</h1>【",
							DESEncrypt.Decrypt(base.Request.Cookies["RolesDescription"].Value),
							"】<a class=\"modify_pwd\" onclick=\"changePassword(this);\" href=\"javascript:void(0);\">修改密码</a></span>"
						});
						return;
					}
					this.ltl_welcome.Text = "<span class=\"welcome\">您好，<a class=\"modify_pwd\" href=\"/login.aspx\">请登录</a></span>";
					return;
				}
			}
			else
			{
				base.Response.Redirect("/admin/home_school.aspx");
			}
		}

		// Token: 0x0600080B RID: 2059 RVA: 0x000B2F38 File Offset: 0x000B1138
		private void CheckRegisterCode()
		{
			try
			{
				YunEdu.BLL.JC_Config jc_Config = new YunEdu.BLL.JC_Config();
				YunEdu.Model.JC_Config model = jc_Config.GetModel(base.modelAreaUser.ColumnID, this._domain);
				if (model != null)
				{
					this.CheckRegisterCode(model);
				}
				else
				{
					model = jc_Config.GetModel(base.modelAreaUser.ColumnPath, this._domain);
					if (model != null)
					{
						this.CheckRegisterCode(model);
					}
					else
					{
						this.ShowMsg("消息", "配置信息不存在或错误！", true);
					}
				}
			}
			catch (Exception ex)
			{
				this.ShowMsg("消息", string.Format("错误：{0}", ex.Message.Replace("\r\n", "")), true);
			}
		}

		// Token: 0x0600080C RID: 2060 RVA: 0x000B2FE4 File Offset: 0x000B11E4
		private void CheckRegisterCode(YunEdu.Model.JC_Config model_config)
		{
			try
			{
				string input = DESEncrypt.Decrypt(model_config.RegisterCode, "Xue@Yun%66*taozhi");
				JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
				RegisterCode registerCode = javaScriptSerializer.Deserialize<RegisterCode>(input);
				if (registerCode.Domain.ToLower().Trim() != this._domain.ToLower().Trim())
				{
					this.ShowMsg("消息", "授权码不匹配！", true);
				}
				else if (DateTime.Now > registerCode.ExpireTime)
				{
					if (registerCode.ExpireDo == 2)
					{
						this.ShowMsg("服务过期提醒", registerCode.ExpireContent, false);
					}
					else if (registerCode.ExpireDo == 1)
					{
						this.ShowMsg("服务过期提醒", registerCode.ExpireContent, true);
					}
				}
				else if (DateTime.Now > registerCode.ExpireTime.AddDays((double)(-(double)registerCode.PromptDays)))
				{
					this.ShowMsg("服务将要到期提醒", registerCode.PromptContent, false);
				}
			}
			catch
			{
				this.ShowMsg("消息", "授权码不正确！", true);
			}
		}

		// Token: 0x0600080D RID: 2061 RVA: 0x000B30F4 File Offset: 0x000B12F4
		private void CheckConfig()
		{
			YunEdu.BLL.JC_Config jc_Config = new YunEdu.BLL.JC_Config();
			YunEdu.Model.JC_Config model = jc_Config.GetModel(base.modelAreaUser.ColumnID, this._domain);
			if (model != null)
			{
				this.CheckAuthResult(model);
				return;
			}
			model = jc_Config.GetModel(base.modelAreaUser.ColumnPath, this._domain);
			if (model != null)
			{
				this.CheckAuthResult(model);
				return;
			}
			this.ShowMsg("消息", "配置信息不存在或错误！", true);
		}

		// Token: 0x0600080E RID: 2062 RVA: 0x000B3160 File Offset: 0x000B1360
		private void CheckAuthResult(YunEdu.Model.JC_Config model_config)
		{
			try
			{
				string text = DESEncrypt.Decrypt(model_config.AuthResult, "Xue@Yun%66");
				if (!string.IsNullOrWhiteSpace(text))
				{
					JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
					AuthResult authResult = javaScriptSerializer.Deserialize<AuthResult>(text);
					if (authResult.IsExpire == 1)
					{
						if (authResult.ExpireDo == 2)
						{
							this.ShowMsg("服务过期提醒", authResult.ExpireContent, false);
						}
						else if (authResult.ExpireDo == 1)
						{
							this.ShowMsg("服务过期提醒", authResult.ExpireContent, true);
						}
					}
					else if (authResult.IsPrompt == 1)
					{
						this.ShowMsg("服务将要到期提醒", authResult.PromptContent, false);
					}
				}
			}
			catch
			{
				base.Response.Redirect("/admin/loginout.aspx");
			}
		}

		// Token: 0x0600080F RID: 2063 RVA: 0x000B3218 File Offset: 0x000B1418
		private void ShowMsg(string title, string content, bool isLogout)
		{
			if (isLogout)
			{
				MessageBox.ResponseScript(this, string.Format("layer.open({{\r\n                    type: 0,\r\n                    title: '{0}',\r\n                    shadeClose: false,\r\n                    closeBtn: false,\r\n                    btn:['知道了'],\r\n                    yes: function(index, layero){{\r\n                            window.location.href='/admin/loginout.aspx';\r\n                    }},\r\n                    anim:5,\r\n                    shade:[1,'#458ACB'],\r\n                    offset: '80px',\r\n                    zIndex:{1},\r\n                    content: '{2}'\r\n                }});", title, DateTime.Now.ToString("yyyyMMdd"), content));
				return;
			}
			MessageBox.ResponseScript(this, string.Format("layer.open({{\r\n                    type: 0,\r\n                    title: '{0}',\r\n                    shadeClose: false,\r\n                    closeBtn: false,\r\n                    btn:'知道了',\r\n                    anim:5,\r\n                    shade:[1,'#458ACB'],\r\n                    offset: '80px',\r\n                    zIndex:{1},\r\n                    content: '{2}'\r\n                }});", title, DateTime.Now.ToString("yyyyMMdd"), content));
		}

		// Token: 0x06000810 RID: 2064 RVA: 0x000B3274 File Offset: 0x000B1474
		private void InitPageView()
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(base.Server.MapPath("/config/site.config.xml"));
			if (xmlDocument != null)
			{
				XmlNode xmlNode = xmlDocument.SelectSingleNode(string.Format("/config/Area[@domain='{0}']", this._domain));
				if (xmlNode == null)
				{
					xmlNode = xmlDocument.SelectSingleNode(string.Format("/config/Area[@configId='{0}']", "00000000-0000-0000-0000-000000000000"));
				}
				if (xmlNode != null)
				{
					this._columnId = int.Parse(xmlNode.Attributes["id"].Value);
					this._columnPath = xmlNode.Attributes["path"].Value;
					string value = xmlNode.Attributes["name"].Value;
					if (string.IsNullOrEmpty(value))
					{
						this._pageTitle = "学云教育云平台";
					}
					else
					{
						this._pageTitle = value;
					}
					foreach (object obj in xmlNode)
					{
						XmlNode xmlNode2 = (XmlNode)obj;
						if (xmlNode2.Name == "welcome")
						{
							foreach (object obj2 in xmlNode2.ChildNodes)
							{
								XmlNode xmlNode3 = (XmlNode)obj2;
								if (xmlNode3.Name == "logoPic")
								{
									this._welcomeLogoPic = xmlNode3.InnerText;
								}
							}
						}
						if (xmlNode2.Name == "browser")
						{
							foreach (object obj3 in xmlNode2.ChildNodes)
							{
								XmlNode xmlNode4 = (XmlNode)obj3;
								if (xmlNode4.Name == "ico")
								{
									this._favicon = xmlNode4.InnerText;
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000811 RID: 2065 RVA: 0x000B348C File Offset: 0x000B168C
		private bool CheckFamilyChild()
		{
			bool result = false;
			if (base.RoleLevel.Contains(8.ToString()) && (base.Request.Cookies["StudentId"] == null || string.IsNullOrWhiteSpace(base.Request.Cookies["StudentId"].Value)))
			{
				YunEdu.BLL.JC_StudentFamily jc_StudentFamily = new YunEdu.BLL.JC_StudentFamily();
				DataSet childs = jc_StudentFamily.GetChilds(new Guid(base.UserId));
				if (childs != null && childs.Tables[0].Rows.Count > 1)
				{
					result = true;
					this._isOpenSelectChild = "true";
					this.ddlStudentList.DataSource = childs;
					this.ddlStudentList.DataTextField = "StudentName";
					this.ddlStudentList.DataValueField = "StudentId";
					this.ddlStudentList.DataBind();
				}
			}
			return result;
		}

		// Token: 0x06000812 RID: 2066 RVA: 0x000B3568 File Offset: 0x000B1768
		private void ValidateUserName()
		{
			YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
			YunEdu.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(base.UserId));
			if (string.IsNullOrEmpty(model.AliasAccount))
			{
				this._isOpenSetUserName = "true";
			}
		}

		// Token: 0x06000813 RID: 2067 RVA: 0x000B35A8 File Offset: 0x000B17A8
		private void ValidatePwd()
		{
			YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
			if (aspnet_Membership.ValidatePwd(new Guid(base.UserId)))
			{
				this._isNeedChangePwd = "true";
			}
		}

		// Token: 0x06000814 RID: 2068 RVA: 0x000B35DC File Offset: 0x000B17DC
		private void DefaultBound()
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			YunEdu.BLL.aspnet_RolesAuthority aspnet_RolesAuthority = new YunEdu.BLL.aspnet_RolesAuthority();
			string roleWellcomeByUser = aspnet_RolesAuthority.GetRoleWellcomeByUser(new Guid(base.UserId), base.modelAreaUser.ColumnPath, CodeTable.ModuleType.WelcomeMenu);
			if (!string.IsNullOrEmpty(roleWellcomeByUser))
			{
				YunEdu.BLL.aspnet_Welcome aspnet_Welcome = new YunEdu.BLL.aspnet_Welcome();
				int num = 2;
				int num2 = base.modelAreaUser.ColumnID;
				if (num2 > 0 && !aspnet_Welcome.ExistsWelcome(num, num2))
				{
					num2 = 0;
				}
				this._strWhere = string.Format("   IsShow=1 and IsButton=0 and ModuleType={1} and charindex(convert(varchar(50),'|'+ModuleId +'|'),'{0}')>0 and ParentModuleId>0 and ModuleDepth=2 and columnId={2}", roleWellcomeByUser, num, num2);
				DataSet moduleTree = aspnet_Welcome.GetModuleTree(this._strWhere, 0);
				if (moduleTree != null && moduleTree.Tables[0].Rows.Count > 0)
				{
					foreach (object obj in moduleTree.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text = "";
						if (aspnet_Welcome.IsHasChild(dataRow["id"].ToString(), num2, num))
						{
							stringBuilder.AppendFormat("<a class=\"box {0}\" href=\"{1}\" s=\"#{3}\" onclick=\"showDialog(this);\" style=\"background:{2};\">", new object[]
							{
								text,
								"javascript:void(0);",
								dataRow["ModuleColor"].ToString(),
								dataRow["id"].ToString()
							});
							this._strWhere = string.Format("  IsButton=0 and ModuleType={1} and charindex(convert(varchar(50),'|'+ModuleId +'|'),'{0}')>0 and ParentModuleId='{2}' and ModuleDepth=3 and columnId={3}", new object[]
							{
								roleWellcomeByUser,
								num,
								dataRow["id"].ToString(),
								num2
							});
							DataRowCollection rows = aspnet_Welcome.GetModuleTree(this._strWhere, 0).Tables[0].Rows;
							stringBuilder2.AppendFormat("<div id='{0}' class=\"SecondMenu\">", dataRow["id"].ToString());
							foreach (object obj2 in rows)
							{
								DataRow dataRow2 = (DataRow)obj2;
								string arg = dataRow2["ModuleUrl"].ToString().Trim();
								if (dataRow2["ModuleUrl"].ToString().Trim() == "")
								{
									arg = "javascript:void(0);";
								}
								stringBuilder2.AppendFormat("<a class=\"sbox {0}\" href=\"{1}\"  target=\"_blank\"  style=\"background:{2};\">", "", arg, dataRow2["ModuleColor"].ToString());
								stringBuilder2.AppendFormat("<span class=\"text\">{0}</span>", dataRow2["ModuleName"].ToString());
								stringBuilder2.AppendFormat("<img class=\"icon\" src=\"{0}\" />", dataRow2["ModuleImg"].ToString());
								stringBuilder2.Append("</a>");
							}
							stringBuilder2.Append("</div>");
						}
						else
						{
							stringBuilder.AppendFormat("<a class=\"box {0}\" href=\"{1}\" target=\"_blank\"  style=\"background:{2};\">", text, (dataRow["ModuleUrl"].ToString().Trim() == "") ? "javascript:void(0);" : dataRow["ModuleUrl"].ToString().Trim(), dataRow["ModuleColor"].ToString());
						}
						stringBuilder.AppendFormat("<span class=\"text\">{0}</span>", dataRow["ModuleName"].ToString());
						stringBuilder.AppendFormat("<img class=\"icon\" src=\"{0}\" />", dataRow["ModuleImg"].ToString());
						stringBuilder.Append("</a>");
					}
				}
			}
			this.Literal1.Text = stringBuilder.ToString();
			this.Literal2.Text = stringBuilder2.ToString();
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x000B39E4 File Offset: 0x000B1BE4
		protected void btnSelectStudent_Click(object sender, EventArgs e)
		{
			HttpCookie httpCookie = new HttpCookie("StudentId");
			httpCookie.Value = DESEncrypt.Encrypt(this.ddlStudentList.SelectedValue);
			httpCookie.Expires = DateTime.Now.AddHours(20.0);
			base.Response.Cookies.Add(httpCookie);
			base.Response.Redirect(base.Request.Url.ToString());
		}

		// Token: 0x04000F3D RID: 3901
		public string _welcomeLogoPic = string.Empty;

		// Token: 0x04000F3E RID: 3902
		public string _pageTitle = string.Empty;

		// Token: 0x04000F3F RID: 3903
		public string _favicon = string.Empty;

		// Token: 0x04000F40 RID: 3904
		public string _isOpenSetUserName = "false";

		// Token: 0x04000F41 RID: 3905
		public string _isNeedChangePwd = "false";

		// Token: 0x04000F42 RID: 3906
		public string _isOpenSelectChild = "false";

		// Token: 0x04000F43 RID: 3907
		private string _strWhere = "";

		// Token: 0x04000F44 RID: 3908
		private string _columnPath = "";

		// Token: 0x04000F45 RID: 3909
		private int _columnId;

		// Token: 0x04000F46 RID: 3910
		private string _domain = "AFE64E7388CD73268CBAF94F1611526B0EAE2924A00A0553";

		// Token: 0x04000F47 RID: 3911
		protected Literal ltl_welcome;

		// Token: 0x04000F48 RID: 3912
		protected Literal Literal1;

		// Token: 0x04000F49 RID: 3913
		protected Literal Literal2;

		// Token: 0x04000F4A RID: 3914
		protected HtmlForm form1;

		// Token: 0x04000F4B RID: 3915
		protected DropDownList ddlStudentList;

		// Token: 0x04000F4C RID: 3916
		protected Button btnSelectStudent;
	}
}
