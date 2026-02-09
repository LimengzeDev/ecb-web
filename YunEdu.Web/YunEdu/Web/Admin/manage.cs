using System;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin
{
	// Token: 0x02000071 RID: 113
	public class manage : AdminCommonJC
	{
		// Token: 0x060002CA RID: 714 RVA: 0x00034420 File Offset: 0x00032620
		protected void Page_Load(object sender, EventArgs e)
		{
			try
			{
				this._domain = DESEncrypt.Encrypt(base.Request.Url.Authority.ToLower(), "Xue@Yun%66");
				base.CheckIsHistory(false);
				this._appIdEncrypt = base.Request.QueryString["id"];
				Guid guid = new Guid(DESEncrypt.Decrypt(this._appIdEncrypt));
				this.hid_appId.Value = this._appIdEncrypt;
				YunEdu.BLL.aspnet_Applications aspnet_Applications = new YunEdu.BLL.aspnet_Applications();
				YunEdu.Model.aspnet_Applications model = aspnet_Applications.GetModel(guid);
				if (model == null)
				{
					throw new Exception("系统参数错误！");
				}
				YunEdu.BLL.aspnet_AccessRecords aspnet_AccessRecords = new YunEdu.BLL.aspnet_AccessRecords();
				YunEdu.Model.aspnet_AccessRecords aspnet_AccessRecords2 = new YunEdu.Model.aspnet_AccessRecords();
				string roleLevel = "";
				if (HttpContext.Current.Request.Cookies["RoleLevel"] != null)
				{
					roleLevel = DESEncrypt.Decrypt(HttpContext.Current.Request.Cookies["RoleLevel"].Value);
				}
				aspnet_AccessRecords2.id = Guid.NewGuid();
				aspnet_AccessRecords2.ModuleId = model.AppCode;
				aspnet_AccessRecords2.AppId = guid;
				aspnet_AccessRecords2.UserId = new Guid(base.UserId);
				aspnet_AccessRecords2.AccessTime = new DateTime?(DateTime.Now);
				aspnet_AccessRecords2.AccessType = new int?(1);
				aspnet_AccessRecords2.ColumnId = new int?(base.modelAreaUser.ColumnID);
				aspnet_AccessRecords2.ColumnPath = base.modelAreaUser.ColumnPath;
				aspnet_AccessRecords2.RoleLevel = roleLevel;
				aspnet_AccessRecords2.FromIP = base.Request.UserHostAddress;
				aspnet_AccessRecords.Add(aspnet_AccessRecords2);
				this.ltl_title.Text = (model.Description.Contains("系统") ? model.Description : (model.Description + "系统"));
				this._pageTitle = this.ltl_title.Text;
				this._appNameEncrypt = DESEncrypt.Encrypt(this._pageTitle);
			}
			catch
			{
				throw new Exception("系统配置错误！");
			}
		}

		// Token: 0x060002CB RID: 715 RVA: 0x00034628 File Offset: 0x00032828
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

		// Token: 0x060002CC RID: 716 RVA: 0x000346D4 File Offset: 0x000328D4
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

		// Token: 0x060002CD RID: 717 RVA: 0x000347E4 File Offset: 0x000329E4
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

		// Token: 0x060002CE RID: 718 RVA: 0x00034850 File Offset: 0x00032A50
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

		// Token: 0x060002CF RID: 719 RVA: 0x00034908 File Offset: 0x00032B08
		private void ShowMsg(string title, string content, bool isLogout)
		{
			if (isLogout)
			{
				MessageBox.ResponseScript(this, string.Format("layer.open({{\r\n                    type: 0,\r\n                    title: '{0}',\r\n                    shadeClose: false,\r\n                    closeBtn: false,\r\n                    btn:['知道了'],\r\n                    yes: function(index, layero){{\r\n                            window.location.href='/admin/loginout.aspx';\r\n                    }},\r\n                    anim:5,\r\n                    shade:[1,'#458ACB'],\r\n                    offset: '80px',\r\n                    zIndex:{1},\r\n                    content: '{2}'\r\n                }});", title, DateTime.Now.ToString("yyyyMMdd"), content));
				return;
			}
			MessageBox.ResponseScript(this, string.Format("layer.open({{\r\n                    type: 0,\r\n                    title: '{0}',\r\n                    shadeClose: false,\r\n                    closeBtn: false,\r\n                    btn:'知道了',\r\n                    anim:5,\r\n                    shade:[1,'#458ACB'],\r\n                    offset: '80px',\r\n                    zIndex:{1},\r\n                    content: '{2}'\r\n                }});", title, DateTime.Now.ToString("yyyyMMdd"), content));
		}

		// Token: 0x04000596 RID: 1430
		public string _pageTitle = string.Empty;

		// Token: 0x04000597 RID: 1431
		public string _appIdEncrypt;

		// Token: 0x04000598 RID: 1432
		public string _appNameEncrypt;

		// Token: 0x04000599 RID: 1433
		private string _domain = "AFE64E7388CD73268CBAF94F1611526B0EAE2924A00A0553";

		// Token: 0x0400059A RID: 1434
		protected HtmlForm form1;

		// Token: 0x0400059B RID: 1435
		protected Literal ltl_title;

		// Token: 0x0400059C RID: 1436
		protected HiddenField hid_appId;
	}
}
