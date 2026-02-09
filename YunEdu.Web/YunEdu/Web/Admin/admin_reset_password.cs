using System;
using System.Configuration;
using System.IO;
using System.Net;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml;
using log4net;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin
{
	// Token: 0x020000AC RID: 172
	public class admin_reset_password : Page
	{
		// Token: 0x0600043E RID: 1086 RVA: 0x0004E4D8 File Offset: 0x0004C6D8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				if (!string.IsNullOrEmpty(base.Request.QueryString["type"]) && base.Request.QueryString["type"] == "getCode")
				{
					this.GetCode(base.Request.QueryString["phone"], base.Request.QueryString["UserName"]);
				}
				if (!string.IsNullOrEmpty(base.Request.QueryString["category"]))
				{
					this._strCategory = base.Request.QueryString["category"].ToString();
					if (this._strCategory.Equals("2"))
					{
						this._strTitle = "忘记短号";
					}
				}
			}
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x0004E5B8 File Offset: 0x0004C7B8
		protected void GetCode(string phone, string userName)
		{
			string s = "";
			MembershipUser user = Membership.GetUser(userName);
			YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
			if (user != null)
			{
				YunEdu.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(user.ProviderUserKey.ToString()));
				bool flag = false;
				bool flag2 = false;
				if (!string.IsNullOrEmpty(model.MobilePhone))
				{
					string text = DESEncrypt.Decrypt(model.MobilePhone);
					if (!string.IsNullOrEmpty(text))
					{
						flag2 = true;
						if (text.Equals(phone))
						{
							flag = true;
						}
					}
				}
				if (!flag2)
				{
					s = "{\"success\":\"0\",\"msg\":\"没有预留手机号，请联系管理员！\"}";
				}
				else if (!flag)
				{
					s = "{\"success\":\"0\",\"msg\":\"请填写预留手机号！\"}";
				}
				if (flag)
				{
					string text2 = "0|1|2|3|4|5|6|7|8|9";
					string[] array = text2.Split(new char[]
					{
						'|'
					});
					Random random = new Random();
					string text3 = string.Empty;
					for (int i = 0; i < 6; i++)
					{
						text3 += array[random.Next(0, array.Length)];
					}
					string value = DESEncrypt.Encrypt(text3);
					string text4 = FormsAuthentication.HashPasswordForStoringInConfigFile("another", "MD5");
					string text5 = "";
					XmlDocument xmlDocument = new XmlDocument();
					xmlDocument.Load(base.Server.MapPath("/config/site.config.xml"));
					string str = ConfigurationManager.AppSettings["AppConfigId"].ToString();
					if (xmlDocument != null)
					{
						XmlNode xmlNode = xmlDocument.SelectSingleNode("/config/Area[@id='" + str + "']");
						if (xmlNode != null)
						{
							text5 = string.Concat(new string[]
							{
								"【",
								xmlNode.Attributes["name"].Value,
								"】 重置账号：",
								userName,
								" 密码，验证码：",
								text3,
								" 有效时间20分钟"
							});
						}
					}
					string url = string.Concat(new string[]
					{
						"http://18dx.cn/API/Services.aspx?action=msgsend&user=blogcat@gmail.com&mobile=",
						phone,
						"&content=",
						text5,
						"&hashcode=",
						text4
					});
					string htmlFromUrl = this.GetHtmlFromUrl(url);
					if (!string.IsNullOrEmpty(htmlFromUrl))
					{
						string[] array2 = htmlFromUrl.Split(new char[]
						{
							'&'
						});
						if (array2.Length > 0 && array2[0] == "1")
						{
							admin_reset_password.log.Info(string.Format("获取手机验证码\r\nIP地址：{0}\r\n接收短信手机号：{1}\r\n账号：{2}\r\n时间：{3}", new object[]
							{
								this.GetHostAddress(),
								phone,
								userName,
								DateTime.Now.ToString()
							}));
							s = "{\"success\":\"1\"}";
							this.Session["rewetPwdCode"] = value;
							this.Session.Timeout = 20;
						}
					}
				}
			}
			else
			{
				s = "{\"success\":\"0\",\"msg\":\"账号不存在！\"}";
			}
			base.Response.Clear();
			base.Response.Write(s);
			base.Response.End();
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x0004E894 File Offset: 0x0004CA94
		public string GetHtmlFromUrl(string url)
		{
			string result = null;
			if (url == null || url.Trim().ToString() == "")
			{
				return result;
			}
			string requestUriString = url.Trim().ToString();
			try
			{
				HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUriString);
				httpWebRequest.UserAgent = "Mozilla/4.0 (compatible; MSIE 6.0; Windows NT 5.1)";
				httpWebRequest.Method = "GET";
				httpWebRequest.Timeout = 1800000;
				WebResponse response = httpWebRequest.GetResponse();
				Stream responseStream = response.GetResponseStream();
				StreamReader streamReader = new StreamReader(responseStream, Encoding.Default);
				result = streamReader.ReadToEnd();
			}
			catch (Exception)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x0004E938 File Offset: 0x0004CB38
		protected void btnNext_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(this.txtUserName.Text.Trim()))
			{
				MessageBox.Show(this, "请填写账号！");
				return;
			}
			if (string.IsNullOrEmpty(this.txtCode.Text.Trim()))
			{
				MessageBox.Show(this, "请填写验证码！");
				return;
			}
			if (this.Session["rewetPwdCode"] == null || string.IsNullOrEmpty(this.Session["rewetPwdCode"].ToString()))
			{
				MessageBox.Show(this, "验证码不正确！");
				return;
			}
			string text = DESEncrypt.Decrypt(this.Session["rewetPwdCode"].ToString());
			MembershipUser user = Membership.GetUser(this.txtUserName.Text.Trim());
			if (user == null)
			{
				MessageBox.Show(this, "该账号不存在！");
				return;
			}
			if (text.Equals(this.txtCode.Text.Trim()))
			{
				if (this._strCategory.Equals("1"))
				{
					admin_reset_password.log.Info(string.Format("手机验证码验证通过，跳转至重置密码\r\nIP地址：{0}\r\n接收短信手机号：{1}\r\n账号：{2}\r\n时间：{3}", new object[]
					{
						this.GetHostAddress(),
						this.txtTelPhone.Text.Trim(),
						user.UserName,
						DateTime.Now.ToString()
					}));
					base.Response.Redirect("/admin/teacher_infos/admin_reset_password_edit.aspx?UserName=" + DESEncrypt.Encrypt(user.UserName));
					return;
				}
				if (this._strCategory.Equals("2"))
				{
					admin_reset_password.log.Info(string.Format("手机验证码验证通过，跳转至获取短号\r\nIP地址：{0}\r\n接收短信手机号：{1}\r\n账号：{2}\r\n时间：{3}", new object[]
					{
						this.GetHostAddress(),
						this.txtTelPhone.Text.Trim(),
						user.UserName,
						DateTime.Now.ToString()
					}));
					base.Response.Redirect("/admin/teacher_infos/admin_GetShortUserName.aspx?UserName=" + DESEncrypt.Encrypt(user.UserName));
					return;
				}
			}
			else
			{
				MessageBox.Show(this, "验证码不正确！");
			}
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x0004EB4C File Offset: 0x0004CD4C
		public string GetHostAddress()
		{
			string text = HttpContext.Current.Request.UserHostAddress;
			if (string.IsNullOrEmpty(text))
			{
				text = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
			}
			if (!string.IsNullOrEmpty(text) && this.CheckIP(text))
			{
				return text;
			}
			return "127.0.0.1";
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x0004EBA3 File Offset: 0x0004CDA3
		public bool CheckIP(string ip)
		{
			return Regex.IsMatch(ip, "^((2[0-4]\\d|25[0-5]|[01]?\\d\\d?)\\.){3}(2[0-4]\\d|25[0-5]|[01]?\\d\\d?)$");
		}

		// Token: 0x04000873 RID: 2163
		private static ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

		// Token: 0x04000874 RID: 2164
		public string _strTitle = "忘记密码";

		// Token: 0x04000875 RID: 2165
		private string _strCategory = "1";

		// Token: 0x04000876 RID: 2166
		protected HtmlForm form1;

		// Token: 0x04000877 RID: 2167
		protected TextBox txtUserName;

		// Token: 0x04000878 RID: 2168
		protected TextBox txtTelPhone;

		// Token: 0x04000879 RID: 2169
		protected TextBox txtCode;

		// Token: 0x0400087A RID: 2170
		protected Button btnNext;

		// Token: 0x0400087B RID: 2171
		protected HiddenField hidCode;
	}
}
