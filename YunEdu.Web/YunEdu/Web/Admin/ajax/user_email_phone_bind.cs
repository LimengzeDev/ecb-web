using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.SessionState;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.Web.Admin.sms;

namespace YunEdu.Web.Admin.ajax
{
	// Token: 0x02000041 RID: 65
	public class user_email_phone_bind : IHttpHandler, IRequiresSessionState
	{
		// Token: 0x0600016D RID: 365 RVA: 0x00015AD8 File Offset: 0x00013CD8
		public void ProcessRequest(HttpContext context)
		{
			if (context.User.Identity.IsAuthenticated)
			{
				string text = context.Request.QueryString["action"];
				string key;
				if (!string.IsNullOrEmpty(text) && (key = text) != null)
				{
					if (<PrivateImplementationDetails>{124AE444-1146-4B00-AC3A-E07DABCFDF45}.$$method0x600016d-1 == null)
					{
						<PrivateImplementationDetails>{124AE444-1146-4B00-AC3A-E07DABCFDF45}.$$method0x600016d-1 = new Dictionary<string, int>(7)
						{
							{
								"getcheckcode",
								0
							},
							{
								"getemailcheckcode",
								1
							},
							{
								"getnewcode",
								2
							},
							{
								"checkPhone",
								3
							},
							{
								"modifyPhone",
								4
							},
							{
								"modifyEmail",
								5
							},
							{
								"checkEmail",
								6
							}
						};
					}
					int num;
					if (<PrivateImplementationDetails>{124AE444-1146-4B00-AC3A-E07DABCFDF45}.$$method0x600016d-1.TryGetValue(key, out num))
					{
						switch (num)
						{
						case 0:
							this.GetCheckCode(context, "1");
							return;
						case 1:
							this.GetCheckCode(context, "2");
							return;
						case 2:
							this.GetNewCode(context);
							return;
						case 3:
							this.CheckPhone(context);
							return;
						case 4:
							this.ModifyPhone(context);
							return;
						case 5:
							this.ModifyEmail(context);
							return;
						case 6:
							this.CheckEmail(context);
							break;
						default:
							return;
						}
					}
				}
			}
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00015C04 File Offset: 0x00013E04
		private void CheckEmail(HttpContext context)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("code", "");
			dictionary.Add("msg", "");
			string value = context.Request.QueryString["check_code"];
			if (!string.IsNullOrEmpty(value))
			{
				if (context.Session["EMAIL_USER_CHECK_CODE" + this._ac.UserId] != null && !string.IsNullOrEmpty(context.Session["EMAIL_USER_CHECK_CODE" + this._ac.UserId].ToString()))
				{
					try
					{
						string text = DESEncrypt.Decrypt(context.Session["EMAIL_USER_CHECK_CODE" + this._ac.UserId].ToString());
						if (text.Equals(value))
						{
							dictionary["code"] = "0";
							context.Session["EMAIL_USER_CHECK_STATUS" + this._ac.UserId] = DESEncrypt.Encrypt("true");
						}
						else
						{
							dictionary["code"] = "3";
							dictionary["msg"] = "验证码不正确";
						}
						goto IL_192;
					}
					catch (Exception)
					{
						dictionary["code"] = "3";
						dictionary["msg"] = "验证码不正确";
						goto IL_192;
					}
				}
				dictionary["code"] = "2";
				dictionary["msg"] = "超时，请重新获取验证码";
			}
			else
			{
				dictionary["code"] = "1";
				dictionary["msg"] = "请填写验证码";
			}
			IL_192:
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00015DC4 File Offset: 0x00013FC4
		private void ModifyEmail(HttpContext context)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("code", "");
			dictionary.Add("msg", "");
			string text = context.Request.QueryString["email"];
			text = (string.IsNullOrEmpty(text) ? "" : text);
			string value = context.Request.QueryString["code"];
			if (!PageValidate.IsEmail(text))
			{
				dictionary["code"] = "1";
				dictionary["msg"] = "请输入有效的邮箱";
			}
			else if (string.IsNullOrEmpty(value))
			{
				dictionary["code"] = "2";
				dictionary["msg"] = "请输入验证码";
			}
			else
			{
				YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
				YunEdu.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(this._ac.UserId));
				bool flag = false;
				if (string.IsNullOrEmpty(model.Email))
				{
					flag = true;
				}
				else if (context.Session["EMAIL_USER_CHECK_STATUS" + this._ac.UserId] != null && DESEncrypt.Decrypt(context.Session["EMAIL_USER_CHECK_STATUS" + this._ac.UserId].ToString()).Equals("true"))
				{
					flag = true;
				}
				if (flag)
				{
					if (context.Session["EMAIL_USER_NEW_EMAIL" + this._ac.UserId] != null && context.Session["EMAIL_USER_NEW_CODE" + this._ac.UserId] != null && !string.IsNullOrEmpty(context.Session["EMAIL_USER_NEW_EMAIL" + this._ac.UserId].ToString()) && !string.IsNullOrEmpty(context.Session["EMAIL_USER_NEW_CODE" + this._ac.UserId].ToString()))
					{
						try
						{
							string text2 = context.Session["EMAIL_USER_NEW_EMAIL" + this._ac.UserId].ToString();
							string text3 = DESEncrypt.Decrypt(context.Session["EMAIL_USER_NEW_CODE" + this._ac.UserId].ToString());
							if (!text2.Equals(text))
							{
								dictionary["code"] = "5";
								dictionary["msg"] = "填写的邮箱与获取验证码时邮箱不同";
							}
							else if (!text3.Equals(value))
							{
								dictionary["code"] = "6";
								dictionary["msg"] = "验证码不正确";
							}
							else
							{
								model.Email = text2;
								DataSet list = aspnet_Membership.GetList("Email='" + model.Email + "'");
								if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
								{
									dictionary["code"] = "7";
									dictionary["msg"] = "该邮箱已经被使用";
								}
								else
								{
									aspnet_Membership.Update(model);
									context.Session["EMAIL_USER_CHECK_CODE" + this._ac.UserId] = null;
									context.Session["EMAIL_USER_CHECK_STATUS" + this._ac.UserId] = null;
									context.Session["EMAIL_USER_NEW_CODE" + this._ac.UserId] = null;
									context.Session["EMAIL_USER_NEW_EMAIL" + this._ac.UserId] = null;
									dictionary["code"] = "0";
									dictionary["msg"] = "已成功绑定邮箱：" + text2.Substring(0, 3) + "*****" + text2.Substring(text2.LastIndexOf('@') - 1);
								}
							}
							goto IL_45E;
						}
						catch (Exception)
						{
							dictionary["code"] = "4";
							dictionary["msg"] = "超时，请重新获取验证码";
							goto IL_45E;
						}
					}
					dictionary["code"] = "4";
					dictionary["msg"] = "超时，请重新获取验证码！";
				}
				else
				{
					dictionary["code"] = "3";
					dictionary["msg"] = "错误，非法请求";
				}
			}
			IL_45E:
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x06000170 RID: 368 RVA: 0x0001625C File Offset: 0x0001445C
		private void CheckPhone(HttpContext context)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("code", "");
			dictionary.Add("msg", "");
			string value = context.Request.QueryString["check_code"];
			if (!string.IsNullOrEmpty(value))
			{
				if (context.Session["PHONE_USER_CHECK_CODE" + this._ac.UserId] != null && !string.IsNullOrEmpty(context.Session["PHONE_USER_CHECK_CODE" + this._ac.UserId].ToString()))
				{
					try
					{
						string text = DESEncrypt.Decrypt(context.Session["PHONE_USER_CHECK_CODE" + this._ac.UserId].ToString());
						if (text.Equals(value))
						{
							dictionary["code"] = "0";
							context.Session["PHONE_USER_CHECK_STATUS" + this._ac.UserId] = DESEncrypt.Encrypt("true");
						}
						else
						{
							dictionary["code"] = "3";
							dictionary["msg"] = "验证码不正确";
						}
						goto IL_192;
					}
					catch (Exception)
					{
						dictionary["code"] = "3";
						dictionary["msg"] = "验证码不正确";
						goto IL_192;
					}
				}
				dictionary["code"] = "2";
				dictionary["msg"] = "超时，请重新获取验证码";
			}
			else
			{
				dictionary["code"] = "1";
				dictionary["msg"] = "请填写验证码";
			}
			IL_192:
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x06000171 RID: 369 RVA: 0x0001641C File Offset: 0x0001461C
		private void ModifyPhone(HttpContext context)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("code", "");
			dictionary.Add("msg", "");
			string text = context.Request.QueryString["phone"];
			string value = context.Request.QueryString["code"];
			if (!PageValidate.IsMobilePhone(text))
			{
				dictionary["code"] = "1";
				dictionary["msg"] = "请输入有效的手机号";
			}
			else if (string.IsNullOrEmpty(value))
			{
				dictionary["code"] = "2";
				dictionary["msg"] = "请输入验证码";
			}
			else
			{
				YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
				YunEdu.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(this._ac.UserId));
				bool flag = false;
				if (string.IsNullOrEmpty(model.Email))
				{
					flag = true;
				}
				else if (context.Session["PHONE_USER_CHECK_STATUS" + this._ac.UserId] != null && DESEncrypt.Decrypt(context.Session["PHONE_USER_CHECK_STATUS" + this._ac.UserId].ToString()).Equals("true"))
				{
					flag = true;
				}
				if (flag)
				{
					if (context.Session["PHONE_USER_NEW_PHONE" + this._ac.UserId] != null && context.Session["PHONE_USER_NEW_CODE" + this._ac.UserId] != null && !string.IsNullOrEmpty(context.Session["PHONE_USER_NEW_PHONE" + this._ac.UserId].ToString()) && !string.IsNullOrEmpty(context.Session["PHONE_USER_NEW_CODE" + this._ac.UserId].ToString()))
					{
						try
						{
							string text2 = context.Session["PHONE_USER_NEW_PHONE" + this._ac.UserId].ToString();
							string text3 = DESEncrypt.Decrypt(context.Session["PHONE_USER_NEW_CODE" + this._ac.UserId].ToString());
							if (!text2.Equals(text))
							{
								dictionary["code"] = "5";
								dictionary["msg"] = "填写的手机号与获取验证码时手机号不同";
							}
							else if (!text3.Equals(value))
							{
								dictionary["code"] = "6";
								dictionary["msg"] = "验证码不正确";
							}
							else
							{
								model.MobilePhone = DESEncrypt.Encrypt(text2);
								DataSet list = aspnet_Membership.GetList("MobilePhone='" + model.MobilePhone + "'");
								if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
								{
									dictionary["code"] = "7";
									dictionary["msg"] = "该手机号已被使用";
								}
								else
								{
									aspnet_Membership.Update(model);
									if (this._ac.RoleLevel.Contains(6.ToString()))
									{
										YunEdu.BLL.UserInfos userInfos = new YunEdu.BLL.UserInfos();
										YunEdu.Model.UserInfos modelByUserId = userInfos.GetModelByUserId(new Guid(this._ac.UserId));
										modelByUserId.MobilePhone = model.MobilePhone;
										userInfos.Update(modelByUserId);
									}
									else if (this._ac.RoleLevel.Contains(7.ToString()))
									{
										YunEdu.BLL.JC_StudentInfos jc_StudentInfos = new YunEdu.BLL.JC_StudentInfos();
										YunEdu.Model.JC_StudentInfos model2 = jc_StudentInfos.GetModel(new Guid(this._ac.UserId));
										model2.TelPhone = text2;
										jc_StudentInfos.Update(model2);
									}
									else if (this._ac.RoleLevel.Contains(8.ToString()))
									{
										YunEdu.BLL.JC_FamilyInfos jc_FamilyInfos = new YunEdu.BLL.JC_FamilyInfos();
										YunEdu.Model.JC_FamilyInfos model3 = jc_FamilyInfos.GetModel(new Guid(this._ac.UserId));
										model3.TelPhone = text2;
										jc_FamilyInfos.Update(model3);
									}
									context.Session["PHONE_USER_CHECK_CODE" + this._ac.UserId] = null;
									context.Session["PHONE_USER_CHECK_STATUS" + this._ac.UserId] = null;
									context.Session["PHONE_USER_NEW_CODE" + this._ac.UserId] = null;
									context.Session["PHONE_USER_NEW_PHONE" + this._ac.UserId] = null;
									dictionary["code"] = "0";
									dictionary["msg"] = "已成功绑定手机号：" + text2.Substring(0, 3) + "*****" + text2.Substring(text2.Length - 3);
								}
							}
							goto IL_549;
						}
						catch (Exception)
						{
							dictionary["code"] = "4";
							dictionary["msg"] = "超时，请重新获取验证码";
							goto IL_549;
						}
					}
					dictionary["code"] = "4";
					dictionary["msg"] = "超时，请重新获取验证码";
				}
				else
				{
					dictionary["code"] = "3";
					dictionary["msg"] = "错误，非法请求";
				}
			}
			IL_549:
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x06000172 RID: 370 RVA: 0x000169A0 File Offset: 0x00014BA0
		private void GetNewCode(HttpContext context)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			string empty = string.Empty;
			string value = string.Empty;
			string text = context.Request.QueryString["phone"];
			string text2 = context.Request.QueryString["email"];
			string text3 = context.Request.QueryString["check_type"];
			YunEdu.Model.aspnet_Membership model = this.bllMembership.GetModel(new Guid(this._ac.UserId));
			string code = this.GetCode(model, text3, text, text2, ref empty);
			string value2 = DESEncrypt.Encrypt(code);
			dictionary.Add("code", empty);
			string key;
			switch (key = empty)
			{
			case "1":
				value = "请选择验证方式";
				break;
			case "9":
				value = "获取验证码失败";
				break;
			case "0":
				value = "成功获取验证码";
				if (text3 == "1")
				{
					context.Session["PHONE_USER_NEW_CODE" + this._ac.UserId] = value2;
					context.Session["PHONE_USER_NEW_PHONE" + this._ac.UserId] = text;
				}
				else if (text3 == "2")
				{
					context.Session["EMAIL_USER_NEW_CODE" + this._ac.UserId] = value2;
					context.Session["EMAIL_USER_NEW_EMAIL" + this._ac.UserId] = text2;
				}
				context.Session.Timeout = 20;
				break;
			case "21":
				value = "请填写有效的邮箱";
				break;
			case "11":
				value = "请填写有效的手机号";
				break;
			case "12":
				value = "未开通短信平台";
				break;
			}
			dictionary.Add("msg", value);
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00016BEC File Offset: 0x00014DEC
		private void GetCheckCode(HttpContext context, string type)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			string empty = string.Empty;
			string value = string.Empty;
			string phone = string.Empty;
			string email = string.Empty;
			string check_type = context.Request.QueryString["check_type"];
			YunEdu.Model.aspnet_Membership model = this.bllMembership.GetModel(new Guid(this._ac.UserId));
			if (!string.IsNullOrEmpty(model.MobilePhone))
			{
				phone = DESEncrypt.Decrypt(model.MobilePhone);
			}
			email = model.Email;
			string code = this.GetCode(model, check_type, phone, email, ref empty);
			string value2 = DESEncrypt.Encrypt(code);
			dictionary.Add("code", empty);
			string key;
			switch (key = empty)
			{
			case "1":
				value = "请选择验证方式";
				break;
			case "9":
				value = "获取验证码失败";
				break;
			case "0":
				value = "成功获取验证码";
				if (type == "1")
				{
					context.Session["PHONE_USER_CHECK_CODE" + this._ac.UserId] = value2;
				}
				else if (type == "2")
				{
					context.Session["EMAIL_USER_CHECK_CODE" + this._ac.UserId] = value2;
				}
				context.Session.Timeout = 20;
				break;
			case "21":
				value = "未找到预览邮箱";
				break;
			case "11":
				value = "未找到预留手机";
				break;
			case "12":
				value = "未开通短信平台";
				break;
			}
			dictionary.Add("msg", value);
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x06000174 RID: 372 RVA: 0x00016DF4 File Offset: 0x00014FF4
		private string GetCode(YunEdu.Model.aspnet_Membership model, string check_type, string phone, string email, ref string errorcode)
		{
			string text = string.Empty;
			if (!string.IsNullOrEmpty(check_type))
			{
				bool flag = false;
				bool flag2 = false;
				text = this.CreateCode();
				string text2 = string.Empty;
				text2 = string.Format("学云云平台：{0}是您本次身份验证码，20分钟有效，学云工作人员绝不会向您索取此验证码，切勿告知他人。", text);
				if (check_type.Equals(1.ToString()))
				{
					if (!string.IsNullOrEmpty(phone) && PageValidate.IsMobilePhone(phone))
					{
						if (sms_send.IsSmsEnable(this._ac.modelAreaUser))
						{
							flag = true;
							flag2 = sms_send.SendNoValidate(CodeTable.PaymentModule.Free, "修改绑定手机号，发送验证码", this._ac.modelAreaUser, this._ac.UserId, this._ac.UserId, model.CName, phone, text2);
						}
						else
						{
							errorcode = "12";
						}
					}
					else
					{
						errorcode = "11";
					}
				}
				else if (check_type.Equals(2.ToString()))
				{
					if (!string.IsNullOrEmpty(email) && PageValidate.IsEmail(email))
					{
						flag = true;
						flag2 = MailSender.SendForQQ("service@jxncxy.com", "Abwgowcpqzcqechj1", "学云教育官方客服", email, "教育云平台身份校验码", text2, false, null);
					}
					else
					{
						errorcode = "21";
					}
				}
				else
				{
					errorcode = "1";
				}
				if (flag)
				{
					if (flag2)
					{
						errorcode = "0";
					}
					else
					{
						errorcode = "9";
					}
				}
			}
			else
			{
				errorcode = "1";
			}
			return text;
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00016F2C File Offset: 0x0001512C
		private string CreateCode()
		{
			string text = "0|1|2|3|4|5|6|7|8|9";
			string[] array = text.Split(new char[]
			{
				'|'
			});
			Random random = new Random();
			string text2 = string.Empty;
			for (int i = 0; i < 6; i++)
			{
				text2 += array[random.Next(0, array.Length)];
			}
			return text2;
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000176 RID: 374 RVA: 0x00016F86 File Offset: 0x00015186
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040002AC RID: 684
		private const string PHONE_CHECK_CODE = "PHONE_USER_CHECK_CODE";

		// Token: 0x040002AD RID: 685
		private const string PHONE_CHECK_STATUS = "PHONE_USER_CHECK_STATUS";

		// Token: 0x040002AE RID: 686
		private const string PHONE_NEW_CODE = "PHONE_USER_NEW_CODE";

		// Token: 0x040002AF RID: 687
		private const string PHONE_NEW_PHONE = "PHONE_USER_NEW_PHONE";

		// Token: 0x040002B0 RID: 688
		private const string EMAIL_CHECK_CODE = "EMAIL_USER_CHECK_CODE";

		// Token: 0x040002B1 RID: 689
		private const string EMAIL_CHECK_STATUS = "EMAIL_USER_CHECK_STATUS";

		// Token: 0x040002B2 RID: 690
		private const string EMAIL_NEW_CODE = "EMAIL_USER_NEW_CODE";

		// Token: 0x040002B3 RID: 691
		private const string EMAIL_NEW_EMAIL = "EMAIL_USER_NEW_EMAIL";

		// Token: 0x040002B4 RID: 692
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x040002B5 RID: 693
		private YunEdu.BLL.aspnet_Membership bllMembership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x02000042 RID: 66
		private enum CheckType
		{
			// Token: 0x040002B7 RID: 695
			[EnumDescription("手机")]
			Phone = 1,
			// Token: 0x040002B8 RID: 696
			[EnumDescription("邮箱")]
			Email
		}
	}
}
