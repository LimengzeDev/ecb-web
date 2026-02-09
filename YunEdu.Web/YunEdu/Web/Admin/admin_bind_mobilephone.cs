using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Net;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Security;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml;
using log4net;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.Web.Admin
{
	// Token: 0x020000A6 RID: 166
	public class admin_bind_mobilephone : AdminCommonJC
	{
		// Token: 0x060003E9 RID: 1001 RVA: 0x00043EF8 File Offset: 0x000420F8
		protected void Page_Load(object sender, EventArgs e)
		{
			this._strMenuId = base.Request.QueryString["MenuId"];
			if (!string.IsNullOrEmpty(base.Request.Form["type"]))
			{
				string text = base.Request.Form["type"];
				string a;
				if ((a = text) != null)
				{
					if (!(a == "validatePwd"))
					{
						if (!(a == "getCode"))
						{
							if (!(a == "bindMobilePhone"))
							{
								if (a == "validateOldPhone")
								{
									this.ValidateOldPhone();
								}
							}
							else
							{
								this.BindMobilePhone();
							}
						}
						else
						{
							this.GetCode();
						}
					}
					else
					{
						this.ValidatePwd();
					}
				}
			}
			if (!base.IsPostBack)
			{
				this.txtUserName.Text = base.UserName;
				if (this.HasBindMobilePhone(base.MyUser))
				{
					this.liValidateOldPhone.Visible = true;
					this.step2.Visible = true;
				}
			}
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x00043FEC File Offset: 0x000421EC
		private void ValidatePwd()
		{
			string s = string.Empty;
			string userName = base.UserName;
			string password = base.Request.Form["txtPassword"];
			string text = base.Request.Form["txtCodeOld"];
			if (Membership.GetUser(userName) == null)
			{
				s = "{\"success\":\"0\",\"msg\":\"用户不存在！\"}";
			}
			else if (!Membership.ValidateUser(userName, password))
			{
				s = "{\"success\":\"0\",\"msg\":\"账号或者密码不正确！\"}";
			}
			else if (text != null)
			{
				if (this.Session["rewetPwdCode"] == null || string.IsNullOrEmpty(this.Session["rewetPwdCode"].ToString()))
				{
					s = "{\"success\":\"0\",\"msg\":\"验证码不正确！\"}";
				}
				else if (text.Equals(DESEncrypt.Decrypt(this.Session["rewetPwdCode"].ToString())))
				{
					s = "{\"success\":\"1\",\"UserName\":\"" + DESEncrypt.Encrypt(userName) + "\"}";
					this.Session["rewetPwdCode"] = null;
				}
				else
				{
					s = "{\"success\":\"0\",\"msg\":\"验证码不正确！\"}";
				}
			}
			else
			{
				s = "{\"success\":\"1\",\"UserName\":\"" + DESEncrypt.Encrypt(userName) + "\"}";
			}
			base.Response.Clear();
			base.Response.Write(s);
			base.Response.End();
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x00044124 File Offset: 0x00042324
		private void ValidateOldPhone()
		{
			string s = string.Empty;
			string text = base.Request.Form["phone"];
			string text2 = base.Request.Form["code"];
			MembershipUser user = Membership.GetUser(base.UserName);
			if (user != null)
			{
				if (this.Session["rewetPwdCode"] == null || string.IsNullOrEmpty(this.Session["rewetPwdCode"].ToString()))
				{
					s = "{\"success\":\"0\",\"msg\":\"验证码不正确！\"}";
				}
				else
				{
					string value = DESEncrypt.Decrypt(this.Session["rewetPwdCode"].ToString());
					if (text2.Equals(value))
					{
						s = "{\"success\":\"1\"}";
					}
					else
					{
						s = "{\"success\":\"0\",\"msg\":\"验证码不正确！\"}";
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

		// Token: 0x060003EC RID: 1004 RVA: 0x00044204 File Offset: 0x00042404
		private void BindMobilePhone()
		{
			string text = base.Request.Form["phone"];
			string value = base.Request.Form["code"];
			string s;
			if (this.Session["rewetPwdCode"] == null || string.IsNullOrEmpty(this.Session["rewetPwdCode"].ToString()))
			{
				s = "{\"success\":\"0\",\"msg\":\"验证码不正确！\"}";
				base.Response.Clear();
				base.Response.Write(s);
				base.Response.End();
			}
			string text2 = DESEncrypt.Decrypt(this.Session["rewetPwdCode"].ToString());
			string username = string.Empty;
			if (!string.IsNullOrEmpty(base.Request.Form["UserName"]))
			{
				username = DESEncrypt.Decrypt(base.Request.Form["UserName"]);
			}
			MembershipUser user = Membership.GetUser(username);
			if (user != null)
			{
				if (text2.Equals(value))
				{
					YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
					aspnet_Membership.GetModel(new Guid(user.ProviderUserKey.ToString()));
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("update aspnet_Membership set MobilePhone=@MobilePhone where UserId=@UserId");
					SqlParameter[] array = new SqlParameter[]
					{
						new SqlParameter("@MobilePhone", SqlDbType.NVarChar, 50),
						new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
					};
					array[0].Value = DESEncrypt.Encrypt(text);
					array[1].Value = new Guid(user.ProviderUserKey.ToString());
					int num = GetRecordByPageOrder.ExeSql(stringBuilder.ToString(), array, DbHelperSQL.CommonConnection);
					if (num == 1)
					{
						array[0].Value = text;
						stringBuilder.Clear();
						stringBuilder.Append("update JC_StudentInfos set TelPhone=@MobilePhone where ID=@UserId ");
						GetRecordByPageOrder.ExeSql(stringBuilder.ToString(), array, null);
						stringBuilder.Clear();
						stringBuilder.Append("update JC_FamilyInfos set TelPhone=@MobilePhone where UserId=@UserId ");
						GetRecordByPageOrder.ExeSql(stringBuilder.ToString(), array, null);
						stringBuilder.Clear();
						array[0].Value = DESEncrypt.Encrypt(text);
						stringBuilder.Append("update UserInfos set MobilePhone=@MobilePhone where UserId=@UserId ");
						GetRecordByPageOrder.ExeSql(stringBuilder.ToString(), array, null);
						stringBuilder.Clear();
						array[0].Value = text;
						stringBuilder.Append("update BM_Areas set Phone=@MobilePhone where UserId=@UserId ");
						GetRecordByPageOrder.ExeSql(stringBuilder.ToString(), array, null);
						s = "{\"success\":\"1\"}";
						this.Session["rewetPwdCode"] = null;
					}
					else
					{
						s = "{\"success\":\"0\"}";
					}
				}
				else
				{
					s = "{\"success\":\"0\",\"msg\":\"验证码不正确！\"}";
				}
			}
			else
			{
				s = "{\"success\":\"0\",\"msg\":\"未找到用户！\"}";
			}
			base.Response.Clear();
			base.Response.Write(s);
			base.Response.End();
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x000444C8 File Offset: 0x000426C8
		protected void GetCode()
		{
			string a = base.Request.Form["GetType"];
			string text = base.Request.Form["phone"];
			string userName = base.UserName;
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
					string text2 = DESEncrypt.Decrypt(model.MobilePhone);
					if (!string.IsNullOrEmpty(text2))
					{
						flag2 = true;
						if (text2.Equals(text))
						{
							flag = true;
						}
					}
				}
				if (!flag2)
				{
					flag = true;
				}
				else if (!flag)
				{
					if (a == "new")
					{
						flag = true;
					}
					else
					{
						s = "{\"success\":\"0\",\"msg\":\"请填写预留手机号！\"}";
					}
				}
				if (flag)
				{
					string text3 = "0|1|2|3|4|5|6|7|8|9";
					string[] array = text3.Split(new char[]
					{
						'|'
					});
					Random random = new Random();
					string text4 = string.Empty;
					for (int i = 0; i < 6; i++)
					{
						text4 += array[random.Next(0, array.Length)];
					}
					string value = DESEncrypt.Encrypt(text4);
					string text5 = FormsAuthentication.HashPasswordForStoringInConfigFile("another", "MD5");
					string text6 = "";
					XmlDocument xmlDocument = new XmlDocument();
					xmlDocument.Load(base.Server.MapPath("/config/site.config.xml"));
					string str = ConfigurationManager.AppSettings["AppConfigId"].ToString();
					if (xmlDocument != null)
					{
						XmlNode xmlNode = xmlDocument.SelectSingleNode("/config/Area[@id='" + str + "']");
						if (xmlNode != null)
						{
							text6 = string.Concat(new string[]
							{
								"【",
								xmlNode.Attributes["name"].Value,
								"】 账号：",
								userName,
								" 更换绑定手机，验证码：",
								text4,
								" 有效时间20分钟"
							});
						}
					}
					string url = string.Concat(new string[]
					{
						"http://18dx.cn/API/Services.aspx?action=msgsend&user=blogcat@gmail.com&mobile=",
						text,
						"&content=",
						text6,
						"&hashcode=",
						text5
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
							admin_bind_mobilephone.log.Info(string.Format("获取手机验证码\r\nIP地址：{0}\r\n接收短信手机号：{1}\r\n账号：{2}\r\n时间：{3}", new object[]
							{
								this.GetHostAddress(),
								text,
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

		// Token: 0x060003EE RID: 1006 RVA: 0x000447EC File Offset: 0x000429EC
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

		// Token: 0x060003EF RID: 1007 RVA: 0x00044890 File Offset: 0x00042A90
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

		// Token: 0x060003F0 RID: 1008 RVA: 0x000448E7 File Offset: 0x00042AE7
		public bool CheckIP(string ip)
		{
			return Regex.IsMatch(ip, "^((2[0-4]\\d|25[0-5]|[01]?\\d\\d?)\\.){3}(2[0-4]\\d|25[0-5]|[01]?\\d\\d?)$");
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x000448F4 File Offset: 0x00042AF4
		private bool HasBindMobilePhone(MembershipUser user)
		{
			YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
			YunEdu.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(user.ProviderUserKey.ToString()));
			bool result = false;
			if (!string.IsNullOrEmpty(model.MobilePhone))
			{
				string value = DESEncrypt.Decrypt(model.MobilePhone);
				if (!string.IsNullOrEmpty(value))
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x040007E4 RID: 2020
		private static ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

		// Token: 0x040007E5 RID: 2021
		public string _strMenuId = string.Empty;

		// Token: 0x040007E6 RID: 2022
		protected HtmlGenericControl liValidateOldPhone;

		// Token: 0x040007E7 RID: 2023
		protected HtmlForm step1_frm;

		// Token: 0x040007E8 RID: 2024
		protected Label txtUserName;

		// Token: 0x040007E9 RID: 2025
		protected HiddenField hidUserName;

		// Token: 0x040007EA RID: 2026
		protected HtmlGenericControl step2;
	}
}
