using System;
using System.Web;
using System.Web.Security;
using ECB.API.BLL;
using ECB.API.Common.DEncrypt;
using ECB.API.Model;
using Newtonsoft.Json;

namespace ECB.API.Web.api.app
{
	// Token: 0x02000034 RID: 52
	public class login : IHttpHandler
	{
		// Token: 0x06000265 RID: 613 RVA: 0x000317CC File Offset: 0x0002F9CC
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			if (text2 != null)
			{
				if (!(text2 == "login"))
				{
					if (!(text2 == "update"))
					{
						if (!(text2 == "UpdateClientId"))
						{
							if (!(text2 == "loginout"))
							{
								if (text2 == "login_qrcode")
								{
									this.LoginWithQRCode(context);
								}
							}
							else
							{
								this.LoginOut(context);
							}
						}
						else
						{
							this.UpdateClientId(context);
						}
					}
					else
					{
						this.Update(context);
					}
				}
				else
				{
					this.Login(context);
				}
			}
		}

		// Token: 0x06000266 RID: 614 RVA: 0x0003186C File Offset: 0x0002FA6C
		private void Login(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			try
			{
				string text = context.Request.Form["txtUserName"].Trim();
				string text2 = context.Request.Form["txtPwd"].Trim();
				this._clientId = context.Request.Form["ClientId"];
				if (text == "" || text2 == "")
				{
					actionResult.code = false;
					actionResult.msg = "用户名和密码不能为空！";
				}
				else
				{
					MembershipUser user = Membership.GetUser(text);
					if (user == null)
					{
						ECB.API.BLL.aspnet_Users aspnet_Users = new ECB.API.BLL.aspnet_Users();
						string text3 = aspnet_Users.GetUserNameByAliasAccount(text);
						if (!string.IsNullOrEmpty(text3))
						{
							text = text3;
							user = Membership.GetUser(text);
						}
					}
					if (user == null)
					{
						ECB.API.BLL.aspnet_Users aspnet_Users = new ECB.API.BLL.aspnet_Users();
						string text3 = aspnet_Users.GetUserNameByMobilePhone(DESEncrypt.Encrypt(text));
						if (!string.IsNullOrEmpty(text3))
						{
							text = text3;
							user = Membership.GetUser(text);
						}
					}
					if (user == null)
					{
						ECB.API.BLL.aspnet_Users aspnet_Users = new ECB.API.BLL.aspnet_Users();
						string text3 = aspnet_Users.GetUserNameByIdCardNo(text);
						if (!string.IsNullOrEmpty(text3))
						{
							text = text3;
							user = Membership.GetUser(text);
						}
					}
					if (user == null)
					{
						actionResult.code = false;
						actionResult.msg = "无效的用户名！";
					}
					else if (user.IsLockedOut)
					{
						actionResult.code = false;
						actionResult.msg = "此用户因为错误登录次数过多已被系统锁定！请联系学校管理员解锁！";
					}
					else if (Membership.ValidateUser(text, text2))
					{
						string g = user.ProviderUserKey.ToString();
						Guid userId = new Guid(g);
						OnlineUserInfo userInfo = this.bll_online_user.GetUserInfo(userId, this._clientId, "");
						actionResult.code = true;
						actionResult.msg = "登录成功！";
						actionResult.data = userInfo;
					}
					else
					{
						actionResult.code = false;
						actionResult.msg = "用户名或密码错误！";
					}
				}
			}
			catch (Exception ex)
			{
				actionResult.code = false;
				actionResult.msg = "登录失败，" + ex.Message.Replace("\r\n", "");
			}
			finally
			{
				context.Response.Write(JsonConvert.SerializeObject(actionResult));
			}
		}

		// Token: 0x06000267 RID: 615 RVA: 0x00031B20 File Offset: 0x0002FD20
		private void LoginWithQRCode(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			try
			{
				string text = context.Request.Form["userName"].Trim();
				string text2 = context.Request.Form["pwd"].Trim();
				this._clientId = context.Request.Form["ClientId"];
				if (text == "" || text2 == "")
				{
					actionResult.code = false;
					actionResult.msg = "用户名和密码不能为空！";
				}
				else
				{
					try
					{
						text = DESEncrypt.Decrypt(text, "Xue@Yun%66");
						text2 = DESEncrypt.Decrypt(text2, "t@oZh1#888~");
					}
					catch (Exception)
					{
						text = "";
						text2 = "";
					}
					if (text == "" || text2 == "")
					{
						actionResult.code = false;
						actionResult.msg = "用户名和密码不能为空！";
					}
					else
					{
						MembershipUser user = Membership.GetUser(text);
						if (user == null)
						{
							ECB.API.BLL.aspnet_Users aspnet_Users = new ECB.API.BLL.aspnet_Users();
							string text3 = aspnet_Users.GetUserNameByAliasAccount(text);
							if (!string.IsNullOrEmpty(text3))
							{
								text = text3;
								user = Membership.GetUser(text);
							}
						}
						if (user == null)
						{
							ECB.API.BLL.aspnet_Users aspnet_Users = new ECB.API.BLL.aspnet_Users();
							string text3 = aspnet_Users.GetUserNameByMobilePhone(DESEncrypt.Encrypt(text));
							if (!string.IsNullOrEmpty(text3))
							{
								text = text3;
								user = Membership.GetUser(text);
							}
						}
						if (user == null)
						{
							ECB.API.BLL.aspnet_Users aspnet_Users = new ECB.API.BLL.aspnet_Users();
							string text3 = aspnet_Users.GetUserNameByIdCardNo(text);
							if (!string.IsNullOrEmpty(text3))
							{
								text = text3;
								user = Membership.GetUser(text);
							}
						}
						if (user == null)
						{
							actionResult.code = false;
							actionResult.msg = "无效的用户名！";
						}
						else if (user.IsLockedOut)
						{
							actionResult.code = false;
							actionResult.msg = "此用户因为错误登录次数过多已被系统锁定！请联系学校管理员解锁！";
						}
						else if (Membership.ValidateUser(text, text2))
						{
							string g = user.ProviderUserKey.ToString();
							Guid userId = new Guid(g);
							OnlineUserInfo userInfo = this.bll_online_user.GetUserInfo(userId, this._clientId, "");
							actionResult.code = true;
							actionResult.msg = "登录成功！";
							actionResult.data = userInfo;
						}
						else
						{
							actionResult.code = false;
							actionResult.msg = "用户名或密码错误！";
						}
					}
				}
			}
			catch (Exception ex)
			{
				actionResult.code = false;
				actionResult.msg = "登录失败，" + ex.Message.Replace("\r\n", "");
			}
			finally
			{
				context.Response.Write(JsonConvert.SerializeObject(actionResult));
			}
		}

		// Token: 0x06000268 RID: 616 RVA: 0x00031E5C File Offset: 0x0003005C
		private void LoginOut(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			try
			{
				Guid empty = Guid.Empty;
				string text = context.Request.QueryString["userId"];
				if (!string.IsNullOrEmpty(text))
				{
					Guid.TryParse(text, out empty);
				}
				if (empty == Guid.Empty)
				{
					actionResult.code = false;
				}
				else
				{
					ECB.API.BLL.aspnet_Membership aspnet_Membership = new ECB.API.BLL.aspnet_Membership();
					ECB.API.Model.aspnet_Membership model = aspnet_Membership.GetModel(empty);
					if (model != null)
					{
						model.ClientId = "";
						aspnet_Membership.Update(model);
						actionResult.code = true;
					}
					else
					{
						actionResult.code = false;
					}
				}
			}
			catch (Exception ex)
			{
				actionResult.code = false;
			}
			finally
			{
				context.Response.Write(JsonConvert.SerializeObject(actionResult));
			}
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00031F50 File Offset: 0x00030150
		private void Update(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["userId"];
			string value = context.Request.QueryString["userName"];
			string appVersion = "";
			if (context.Request.QueryString["appVersion"] != null)
			{
				appVersion = new Version(context.Request.QueryString["appVersion"]).ToString();
			}
			Guid empty = Guid.Empty;
			if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(value) && Guid.TryParse(text, out empty))
			{
				try
				{
					OnlineUserInfo userInfo = this.bll_online_user.GetUserInfo(empty, "", appVersion);
					if (userInfo == null)
					{
						actionResult.code = false;
					}
					else
					{
						actionResult.code = true;
						actionResult.data = userInfo;
					}
				}
				catch (Exception ex)
				{
					actionResult.code = false;
				}
			}
			else
			{
				actionResult.code = false;
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600026A RID: 618 RVA: 0x00032088 File Offset: 0x00030288
		private void UpdateClientId(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			try
			{
				Guid guid = new Guid(context.Request.Form["UserId"].Trim());
				string clientId = context.Request.Form["ClientId"];
				if (guid == Guid.Empty)
				{
					actionResult.code = false;
				}
				else
				{
					ECB.API.BLL.aspnet_Membership aspnet_Membership = new ECB.API.BLL.aspnet_Membership();
					ECB.API.Model.aspnet_Membership model = aspnet_Membership.GetModel(guid);
					if (model != null)
					{
						model.ClientId = clientId;
						aspnet_Membership.Update(model);
						actionResult.code = true;
					}
					else
					{
						actionResult.code = false;
					}
				}
			}
			catch (Exception ex)
			{
				actionResult.code = false;
			}
			finally
			{
				context.Response.Write(JsonConvert.SerializeObject(actionResult));
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x0600026B RID: 619 RVA: 0x00032180 File Offset: 0x00030380
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000117 RID: 279
		private ecb_online_user bll_online_user = new ecb_online_user();

		// Token: 0x04000118 RID: 280
		private string _clientId = string.Empty;
	}
}
