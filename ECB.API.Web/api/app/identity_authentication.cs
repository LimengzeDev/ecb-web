using System;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Common.DEncrypt;
using ECB.API.Model;
using Newtonsoft.Json;

namespace ECB.API.Web.api.app
{
	// Token: 0x02000031 RID: 49
	public class identity_authentication : IHttpHandler, IRequiresSessionState
	{
		// Token: 0x0600023F RID: 575 RVA: 0x0002C3BC File Offset: 0x0002A5BC
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			switch (text2)
			{
			case "getFamilyRelations":
				this.GetFamilyRelations(context);
				break;
			case "getCode":
				this.GetCode(context);
				break;
			case "validcode":
				this.ValidCode(context);
				break;
			case "activate":
				this.Activate(context);
				break;
			case "validChildAccount":
				this.ActivateTeacherWithParent(context);
				break;
			case "bindChildAccount":
				this.BindChild(context);
				break;
			case "getParents":
				this.GetParents(context);
				break;
			case "unbindChild":
				this.UnBindChild(context);
				break;
			}
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0002C4EC File Offset: 0x0002A6EC
		private ECB.API.Model.aspnet_Membership ValidAccount(string userName, string password, out string errorMessage)
		{
			ECB.API.Model.aspnet_Membership result = null;
			errorMessage = "";
			MembershipUser user = Membership.GetUser(userName);
			if (user == null)
			{
				ECB.API.BLL.aspnet_Users aspnet_Users = new ECB.API.BLL.aspnet_Users();
				string text = aspnet_Users.GetUserNameByAliasAccount(userName);
				if (!string.IsNullOrEmpty(text))
				{
					userName = text;
					user = Membership.GetUser(userName);
				}
			}
			if (user == null)
			{
				ECB.API.BLL.aspnet_Users aspnet_Users = new ECB.API.BLL.aspnet_Users();
				string text = aspnet_Users.GetUserNameByMobilePhone(DESEncrypt.Encrypt(userName));
				if (!string.IsNullOrEmpty(text))
				{
					userName = text;
					user = Membership.GetUser(userName);
				}
			}
			if (user == null)
			{
				ECB.API.BLL.aspnet_Users aspnet_Users = new ECB.API.BLL.aspnet_Users();
				string text = aspnet_Users.GetUserNameByIdCardNo(userName);
				if (!string.IsNullOrEmpty(text))
				{
					userName = text;
					user = Membership.GetUser(userName);
				}
			}
			if (user == null)
			{
				errorMessage = "无效的用户名！";
			}
			else if (user.IsLockedOut)
			{
				errorMessage = "小孩账号已锁定！请联系学校管理员解锁！";
			}
			else if (Membership.ValidateUser(userName, password))
			{
				Guid userId = new Guid(user.ProviderUserKey.ToString());
				string[] roleLevel = this.GetRoleLevel(userId);
				if (roleLevel.Contains(7.ToString()))
				{
					result = this.bll_membership.GetModel(userId);
				}
				else
				{
					errorMessage = "请输入小孩的账号和密码";
				}
			}
			else
			{
				errorMessage = "账号密码不正确";
			}
			return result;
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0002C660 File Offset: 0x0002A860
		private void GetParents(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string userName = context.Request.QueryString["txtUserName"].Trim();
			string password = context.Request.QueryString["txtPwd"].Trim();
			Guid empty = Guid.Empty;
			string text = context.Request.QueryString["userId"];
			if (!string.IsNullOrEmpty(text))
			{
				Guid.TryParse(text, out empty);
			}
			string empty2 = string.Empty;
			ECB.API.Model.aspnet_Membership aspnet_Membership = this.ValidAccount(userName, password, out empty2);
			if (aspnet_Membership != null)
			{
				DataTable dataTable = this.bll_familyInfo.GetListByStudentId(aspnet_Membership.UserId).Tables[0];
				DataRow[] array = dataTable.Select("UserId='" + empty + "'");
				if (array.Length == 0)
				{
					DataTable dataTable2 = this.bll_dictionary.GetListData("DictTypeId=26").Tables[0];
					DataTable dataTable3 = dataTable2.Clone();
					foreach (object obj in dataTable2.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text2 = dataRow["id"].ToString();
						string value = dataRow["name"].ToString();
						if (dataTable.Select("RelationCode='" + text2 + "'").Length == 0)
						{
							DataRow dataRow2 = dataTable3.NewRow();
							dataRow2["id"] = text2;
							dataRow2["name"] = value;
							dataTable3.Rows.Add(dataRow2);
						}
					}
					actionResult.code = true;
					actionResult.data = dataTable;
					actionResult.obj = dataTable3;
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "您已是小孩的" + array[0]["RelationInfo"].ToString() + ",请勿重复绑定";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = empty2;
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0002C8D8 File Offset: 0x0002AAD8
		private void GetFamilyRelations(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			DataSet listData = this.bll_dictionary.GetListData("DictTypeId=26");
			if (listData != null && listData.Tables[0].Rows.Count > 0)
			{
				actionResult.code = true;
				actionResult.data = listData.Tables[0];
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000243 RID: 579 RVA: 0x0002C954 File Offset: 0x0002AB54
		private void GetFamilyInfo(HttpContext context)
		{
			string text = context.Request.QueryString["txtUserName"].Trim();
			string text2 = context.Request.QueryString["txtPwd"].Trim();
		}

		// Token: 0x06000244 RID: 580 RVA: 0x0002C998 File Offset: 0x0002AB98
		private void GetCode(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Guid empty = Guid.Empty;
			string text = context.Request.QueryString["telphone"];
			string text2 = context.Request.QueryString["userId"];
			if (!string.IsNullOrEmpty(text2))
			{
				Guid.TryParse(text2, out empty);
			}
			bool flag = true;
			string msg = string.Empty;
			string data = string.Empty;
			if (!string.IsNullOrEmpty(text) && this.IsMobilePhone(text))
			{
				string mobilePhone = DESEncrypt.Encrypt(text);
				ECB.API.BLL.ecb_verify_code ecb_verify_code = new ECB.API.BLL.ecb_verify_code();
				ECB.API.Model.ecb_verify_code model = ecb_verify_code.GetModel(mobilePhone);
				if (model != null)
				{
					int recordCount = ecb_verify_code.GetRecordCount(mobilePhone, DateTime.Now.AddHours(-1.0));
					if (recordCount > 10)
					{
						flag = false;
						msg = "操作过于频繁，请稍后再试";
					}
				}
				if (flag)
				{
					ECB.API.BLL.BM_Areas bm_Areas = new ECB.API.BLL.BM_Areas();
					ECB.API.Model.aspnet_Membership aspnet_Membership = this.bll_membership.GetModel(empty);
					if (aspnet_Membership == null)
					{
						aspnet_Membership = this.bll_membership.GetModelByMobilePhone(empty, mobilePhone);
					}
					if (aspnet_Membership == null)
					{
						msg = "发送失败,未找到用户信息";
					}
					else
					{
						string text3 = this.CreateCode();
						string code = DESEncrypt.Encrypt(text3, "Xue@Yun%66");
						string content = string.Empty;
						content = string.Format("请输入验证码{0}完成账号激活（20分钟内有效）。如非本人操作请忽略。", text3);
						string description = "APP账号激活,发送验证码";
						DateTime now = DateTime.Now;
						string timeStamp = identity_authentication.GetTimeStamp(now);
						ECB.API.Model.BM_Areas model2 = bm_Areas.GetModel(1);
						bool flag2 = SmsManager.SendNoValidate(CodeTable.PaymentModule.Free, description, model2, model2.UserId.ToString(), aspnet_Membership.UserId.ToString(), aspnet_Membership.CName, text, content);
						if (flag2)
						{
							ECB.API.Model.ecb_verify_code ecb_verify_code2 = new ECB.API.Model.ecb_verify_code();
							ecb_verify_code2.MobilePhone = mobilePhone;
							ecb_verify_code2.Code = code;
							ecb_verify_code2.CreateTime = new DateTime?(now);
							data = (ecb_verify_code2.TimeStamp = timeStamp);
							ecb_verify_code2.UserId = aspnet_Membership.UserId;
							ecb_verify_code.Add(ecb_verify_code2);
							actionResult.code = true;
							msg = "验证码已发送";
						}
						else
						{
							msg = "发送失败，请稍后重试";
						}
					}
				}
			}
			else
			{
				msg = "无效的手机号";
			}
			actionResult.msg = msg;
			actionResult.data = data;
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000245 RID: 581 RVA: 0x0002CC20 File Offset: 0x0002AE20
		private void ValidCode(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Guid empty = Guid.Empty;
			string code = context.Request.QueryString["code"];
			string timestamp = context.Request.QueryString["timestamp"];
			string text = context.Request.QueryString["telphone"];
			if (!string.IsNullOrEmpty(text) && this.IsMobilePhone(text))
			{
				string encryptMobilePhone = DESEncrypt.Encrypt(text);
				actionResult.code = this.ValidCode(encryptMobilePhone, timestamp, code);
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0002CCCC File Offset: 0x0002AECC
		private void Activate(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Guid empty = Guid.Empty;
			string text = context.Request.QueryString["relationCode"];
			text = DataSecurity.FilteSQLStr(text);
			string text2 = context.Request.QueryString["relationName"];
			text2 = DataSecurity.FilteSQLStr(text2);
			string text3 = context.Request.QueryString["pwd"];
			string text4 = context.Request.QueryString["telphone"];
			text4 = DataSecurity.FilteSQLStr(text4);
			string code = context.Request.QueryString["code"];
			string timestamp = context.Request.QueryString["timestamp"];
			string text5 = context.Request.QueryString["userId"];
			if (!string.IsNullOrEmpty(text5))
			{
				Guid.TryParse(text5, out empty);
			}
			string clientId = context.Request.QueryString["clientId"];
			ECB.API.Model.aspnet_Membership model = new ECB.API.Model.aspnet_Membership();
			if (!string.IsNullOrEmpty(text4) && this.IsMobilePhone(text4) && empty != Guid.Empty)
			{
				string text6 = DESEncrypt.Encrypt(text4);
				bool flag = this.ValidCode(text6, timestamp, code);
				if (flag)
				{
					ECB.API.Model.aspnet_Membership model2 = this.bll_membership.GetModel(empty);
					if (model2.IsActivated == 1)
					{
						actionResult.msg = "当前账号已激活";
					}
					else
					{
						string[] roleLevel = this.GetRoleLevel(empty);
						if (roleLevel.Contains(7.ToString()))
						{
							if (text == "0")
							{
								int recordCount = this.bll_membership.GetRecordCount("MobilePhone='" + text6 + "'");
								if (recordCount > 0)
								{
									actionResult.msg = "抱歉,该电话号码已被注册";
								}
								else if (model2.DPassword == DESEncrypt.Encrypt(text3, "t@oZh1#888~"))
								{
									actionResult.msg = "新密码不能和初始密码一致";
								}
								else
								{
									model2.MobilePhone = text6;
									model2.ClientId = clientId;
									this.ActivateUser(model2, text3);
									ECB.API.Model.JC_StudentInfos model3 = this.bll_studentInfo.GetModel(model2.UserId);
									model3.TelPhone = text4;
									this.bll_studentInfo.Update(model3);
									actionResult.code = true;
									model = model2;
								}
							}
							else
							{
								DataTable dataTable = this.bll_familyInfo.GetListByStudentId(empty).Tables[0];
								dataTable.DefaultView.Sort = "CreateDate desc";
								DataRow[] array = dataTable.Select("RelationCode='" + text + "'");
								if (array != null && array.Length > 0)
								{
									ECB.API.Model.aspnet_Membership aspnet_Membership = this.bll_membership.GetModel(new Guid(array[0]["UserId"].ToString()));
									if (aspnet_Membership.IsActivated == 1)
									{
										if (aspnet_Membership.MobilePhone != null && aspnet_Membership.MobilePhone.Equals(text6))
										{
											actionResult.code = true;
											actionResult.msg = "该账号已激活,正在登录";
											model = aspnet_Membership;
										}
										else
										{
											actionResult.msg = "激活失败,当前身份的账号已经激活";
										}
									}
									else
									{
										int recordCount = this.bll_membership.GetRecordCount("MobilePhone='" + text6 + "'");
										if (recordCount > 0)
										{
											actionResult.msg = "抱歉,该电话号码已被注册";
										}
										else if (aspnet_Membership.DPassword == DESEncrypt.Encrypt(text3, "t@oZh1#888~"))
										{
											actionResult.msg = "新密码不能和初始密码一致";
										}
										else
										{
											aspnet_Membership.MobilePhone = text6;
											aspnet_Membership.ClientId = clientId;
											this.ActivateUser(aspnet_Membership, text3);
											ECB.API.Model.JC_FamilyInfos modelByUserId = this.bll_familyInfo.GetModelByUserId(aspnet_Membership.UserId.ToString());
											modelByUserId.TelPhone = text4;
											this.bll_familyInfo.Update(modelByUserId);
											actionResult.code = true;
											model = aspnet_Membership;
										}
									}
								}
								else
								{
									int recordCount = this.bll_membership.GetRecordCount("MobilePhone='" + text6 + "'");
									if (recordCount > 0)
									{
										actionResult.msg = "抱歉,该电话号码已被注册";
									}
									else if (model2.DPassword == DESEncrypt.Encrypt(text3, "t@oZh1#888~"))
									{
										actionResult.msg = "新密码不能和初始密码一致";
									}
									else
									{
										int num = 0;
										if (dataTable.Rows.Count > 0)
										{
											string text7 = dataTable.DefaultView[0]["UserName"].ToString();
											if (text7.Length > model2.UserName.Length)
											{
												string s = text7.Substring(model2.UserName.Length);
												int.TryParse(s, out num);
											}
										}
										string userName = model2.UserName + (num + 1).ToString();
										ECB.API.Model.aspnet_Membership aspnet_Membership = this.CreateFamilyUser(userName, text4, text3, text, text2, clientId, model2);
										if (aspnet_Membership == null)
										{
											actionResult.msg = "激活失败";
										}
										else
										{
											actionResult.code = true;
											model = aspnet_Membership;
										}
									}
								}
							}
						}
						else
						{
							ECB.API.Model.aspnet_Membership modelByMobilePhone = this.bll_membership.GetModelByMobilePhone(model2.UserId, text6);
							if (modelByMobilePhone != null)
							{
								string[] roleLevel2 = this.GetRoleLevel(modelByMobilePhone.UserId);
								if (roleLevel2.Contains(8.ToString()))
								{
									actionResult.obj = "validchild";
									actionResult.data = modelByMobilePhone.UserId;
								}
								else
								{
									actionResult.msg = "抱歉,该电话号码已被注册";
								}
							}
							else if (model2.DPassword == DESEncrypt.Encrypt(text3, "t@oZh1#888~"))
							{
								actionResult.msg = "新密码不能和初始密码一致";
							}
							else
							{
								model2.MobilePhone = text6;
								model2.ClientId = clientId;
								this.ActivateUser(model2, text3);
								if (roleLevel.Contains(6.ToString()))
								{
									ECB.API.Model.UserInfos modelByUserId2 = this.bll_userInfos.GetModelByUserId(model2.UserId);
									if (modelByUserId2 != null)
									{
										modelByUserId2.MobilePhone = text6;
										this.bll_userInfos.Update(modelByUserId2);
									}
								}
								actionResult.code = true;
								model = model2;
							}
						}
					}
				}
				else
				{
					actionResult.msg = "验证码已失效";
				}
			}
			else
			{
				actionResult.msg = "激活失败,提供的信息不正确";
			}
			if (actionResult.code)
			{
				if (string.IsNullOrEmpty(actionResult.msg))
				{
					actionResult.msg = "激活成功";
				}
				actionResult.data = this.bll_online_user.GetUserInfo(model, "", "");
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0002D454 File Offset: 0x0002B654
		private void ActivateUser(ECB.API.Model.aspnet_Membership model, string pwd)
		{
			model.DPassword = DESEncrypt.Encrypt(pwd, "t@oZh1#888~");
			model.IsActivated = 1;
			model.ActivateTime = DateTime.Now;
			this.bll_membership.Update(model);
			this.bll_users.ResetPassword(model.UserName, pwd);
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0002D4A8 File Offset: 0x0002B6A8
		private void ActivateTeacherWithParent(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			try
			{
				Guid empty = Guid.Empty;
				Guid empty2 = Guid.Empty;
				string text = context.Request.Form["txtUserName"].Trim();
				string text2 = context.Request.Form["txtPwd"].Trim();
				string g = context.Request.Form["familyUserId"].ToString();
				empty2 = new Guid(g);
				string password = context.Request.Form["pwd"];
				string text3 = context.Request.Form["telphone"];
				text3 = DataSecurity.FilteSQLStr(text3);
				string code = context.Request.Form["code"];
				string timestamp = context.Request.Form["timestamp"];
				string text4 = context.Request.Form["userId"];
				if (!string.IsNullOrEmpty(text4))
				{
					Guid.TryParse(text4, out empty);
				}
				string clientId = context.Request.Form["clientId"];
				if (text == "" || text2 == "")
				{
					actionResult.code = false;
					actionResult.msg = "用户名和密码不能为空！";
				}
				else
				{
					string encryptMobilePhone = DESEncrypt.Encrypt(text3);
					if (!this.ValidCode(encryptMobilePhone, timestamp, code))
					{
						actionResult.code = false;
						actionResult.msg = "验证码已失效，请重新获取";
						actionResult.obj = "-1";
					}
					else
					{
						string empty3 = string.Empty;
						ECB.API.Model.aspnet_Membership aspnet_Membership = this.ValidAccount(text, text2, out empty3);
						if (aspnet_Membership != null)
						{
							ECB.API.Model.JC_FamilyInfos modelByUserId = this.bll_familyInfo.GetModelByUserId(empty2.ToString());
							if (this.bll_studentFamily.Exists(modelByUserId.ID, aspnet_Membership.UserId))
							{
								ECB.API.Model.aspnet_Membership model = this.bll_membership.GetModel(empty);
								if (this.AccountMerge(model, modelByUserId, password, text3, encryptMobilePhone, clientId))
								{
									actionResult.code = true;
									actionResult.msg = "激活成功";
									actionResult.data = this.bll_online_user.GetUserInfo(model, "", "");
								}
								else
								{
									actionResult.code = false;
									actionResult.msg = "激活失败，请稍后重试";
								}
							}
							else
							{
								actionResult.code = false;
								actionResult.msg = "请输入您小孩的账号和密码进行身份验证";
							}
						}
						else
						{
							actionResult.code = false;
							actionResult.msg = empty3;
						}
					}
				}
			}
			catch (Exception ex)
			{
				actionResult.code = false;
				actionResult.msg = "激活失败，" + ex.Message.Replace("\r\n", "");
			}
			finally
			{
				context.Response.Write(JsonConvert.SerializeObject(actionResult));
			}
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0002D7E8 File Offset: 0x0002B9E8
		private void BindChild(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			try
			{
				Guid empty = Guid.Empty;
				string text = context.Request.QueryString["relationCode"];
				text = DataSecurity.FilteSQLStr(text);
				string text2 = context.Request.QueryString["relationName"];
				text2 = DataSecurity.FilteSQLStr(text2);
				string text3 = context.Request.QueryString["txtUserName"].Trim();
				string text4 = context.Request.QueryString["txtPwd"].Trim();
				string text5 = context.Request.QueryString["telphone"];
				text5 = DataSecurity.FilteSQLStr(text5);
				string code = context.Request.QueryString["code"];
				string timestamp = context.Request.QueryString["timestamp"];
				string text6 = context.Request.QueryString["userId"];
				if (!string.IsNullOrEmpty(text6))
				{
					Guid.TryParse(text6, out empty);
				}
				if (text3 == "" || text4 == "")
				{
					actionResult.code = false;
					actionResult.msg = "小孩的账号和密码不能为空";
				}
				else
				{
					string text7 = DESEncrypt.Encrypt(text5);
					if (!this.ValidCode(text7, timestamp, code))
					{
						actionResult.code = false;
						actionResult.msg = "验证码已失效，请重新获取";
					}
					else
					{
						string empty2 = string.Empty;
						ECB.API.Model.aspnet_Membership aspnet_Membership = this.ValidAccount(text3, text4, out empty2);
						if (aspnet_Membership != null)
						{
							Guid userId = aspnet_Membership.UserId;
							DataTable dataTable = this.bll_familyInfo.GetListByStudentId(userId).Tables[0];
							DataRow[] array = dataTable.Select("RelationCode='" + text + "'");
							if (array != null && array.Length > 0)
							{
								if (new Guid(array[0]["UserId"].ToString()).Equals(empty))
								{
									actionResult.msg = "您已经是孩子的" + text2 + ",不要重复重新绑定";
								}
								else
								{
									actionResult.msg = "绑定失败，已经存在身份为" + text2 + "的账号";
								}
							}
							else
							{
								array = dataTable.Select("UserId='" + empty.ToString() + "'");
								if (array != null && array.Length > 0)
								{
									actionResult.msg = "您已绑定过其他身份,不要重复重新绑定";
								}
								else
								{
									ECB.API.Model.aspnet_Membership model = this.bll_membership.GetModel(empty);
									if (model.MobilePhone != null && !model.MobilePhone.Equals(text7))
									{
										actionResult.code = false;
										actionResult.msg = "请输入您自己的手机号";
									}
									else
									{
										ECB.API.Model.JC_FamilyInfos jc_FamilyInfos = new ECB.API.Model.JC_FamilyInfos();
										jc_FamilyInfos.ColumnID = new int?(model.ColumnID);
										jc_FamilyInfos.ColumnPath = model.ColumnPath;
										jc_FamilyInfos.UserId = model.UserId;
										jc_FamilyInfos.UserName = model.UserName;
										jc_FamilyInfos.Name = model.CName;
										jc_FamilyInfos.TelPhone = text5;
										jc_FamilyInfos.IsGuardian = true;
										jc_FamilyInfos.ID = Guid.NewGuid();
										ECB.API.Model.JC_FamilyInfos modelByUserId = this.bllFamily.GetModelByUserId(empty.ToString());
										if (modelByUserId == null)
										{
											this.bllFamily.Add(jc_FamilyInfos);
										}
										else
										{
											jc_FamilyInfos.ID = modelByUserId.ID;
											this.bllFamily.Update(jc_FamilyInfos);
										}
										if (!this.bll_userRole.Exists(model.UserId, "Parents", model.ColumnID))
										{
											this.bll_userRole.AddUserToRole("Parents", model.ColumnID, model.UserId);
										}
										this.bllFamily.AddStuFamily(userId, jc_FamilyInfos.ID, text);
										actionResult.code = true;
										actionResult.msg = "绑定成功";
										actionResult.data = this.bll_online_user.GetUserInfo(model, "", "");
									}
								}
							}
						}
						else
						{
							actionResult.code = false;
							actionResult.msg = empty2;
						}
					}
				}
			}
			catch (Exception ex)
			{
				actionResult.code = false;
				actionResult.msg = "绑定失败，" + ex.Message.Replace("\r\n", "");
			}
			finally
			{
				context.Response.Write(JsonConvert.SerializeObject(actionResult));
			}
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0002DCEC File Offset: 0x0002BEEC
		private void UnBindChild(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Guid empty = Guid.Empty;
			string text = context.Request.QueryString["userId"];
			if (!string.IsNullOrEmpty(text))
			{
				Guid.TryParse(text, out empty);
			}
			Guid empty2 = Guid.Empty;
			string text2 = context.Request.QueryString["studentId"];
			if (!string.IsNullOrEmpty(text2))
			{
				Guid.TryParse(text2, out empty2);
			}
			if (empty2 != Guid.Empty && empty != Guid.Empty)
			{
				ECB.API.Model.JC_FamilyInfos modelByUserId = this.bllFamily.GetModelByUserId(empty.ToString());
				if (modelByUserId != null)
				{
					this.bll_studentFamily.Delete(modelByUserId.ID, empty2);
					actionResult.code = true;
					actionResult.msg = "解除成功";
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "解除失败，信息不正确";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "解除失败，信息不正确";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0002DE20 File Offset: 0x0002C020
		private bool AccountMerge(ECB.API.Model.aspnet_Membership user, ECB.API.Model.JC_FamilyInfos family, string password, string telphone, string encryptMobilePhone, string clientId)
		{
			bool result = false;
			try
			{
				string[] roleLevel = this.GetRoleLevel(user.UserId);
				DataSet list = this.bll_studentFamily.GetList("FamilyId='" + family.ID + "'");
				this.bll_users.DeleteFamily(family.UserId);
				if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
				{
					ECB.API.Model.JC_FamilyInfos jc_FamilyInfos = new ECB.API.Model.JC_FamilyInfos();
					jc_FamilyInfos.ColumnID = new int?(user.ColumnID);
					jc_FamilyInfos.ColumnPath = user.ColumnPath;
					jc_FamilyInfos.UserId = user.UserId;
					jc_FamilyInfos.UserName = user.UserName;
					jc_FamilyInfos.Name = user.CName;
					jc_FamilyInfos.TelPhone = telphone;
					jc_FamilyInfos.IsGuardian = true;
					jc_FamilyInfos.ID = Guid.NewGuid();
					ECB.API.Model.JC_FamilyInfos model = this.bllFamily.GetModel(jc_FamilyInfos.TelPhone);
					if (model == null)
					{
						this.bllFamily.Add(jc_FamilyInfos);
					}
					else
					{
						jc_FamilyInfos.ID = model.ID;
						this.bllFamily.Update(jc_FamilyInfos);
					}
					if (!this.bll_userRole.Exists(user.UserId, "Parents", user.ColumnID))
					{
						this.bll_userRole.AddUserToRole("Parents", user.ColumnID, user.UserId);
					}
					foreach (object obj in list.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						this.bllFamily.AddStuFamily(new Guid(dataRow["StudentId"].ToString()), jc_FamilyInfos.ID, dataRow["RelationCode"].ToString());
					}
				}
				user.MobilePhone = encryptMobilePhone;
				user.ClientId = clientId;
				this.ActivateUser(user, password);
				if (roleLevel.Contains(6.ToString()))
				{
					ECB.API.Model.UserInfos modelByUserId = this.bll_userInfos.GetModelByUserId(user.UserId);
					modelByUserId.MobilePhone = encryptMobilePhone;
					this.bll_userInfos.Update(modelByUserId);
				}
				result = true;
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0002E0FC File Offset: 0x0002C2FC
		private ECB.API.Model.aspnet_Membership CreateFamilyUser(string userName, string mobilePhone, string pwd, string relationCode, string relationName, string clientId, ECB.API.Model.aspnet_Membership student)
		{
			MembershipUser membershipUser = null;
			ECB.API.Model.aspnet_Membership aspnet_Membership = null;
			try
			{
				bool flag = false;
				membershipUser = Membership.GetUser(userName);
				if (membershipUser == null)
				{
					membershipUser = Membership.CreateUser(userName, pwd);
				}
				else
				{
					flag = true;
				}
				aspnet_Membership = this.bll_membership.GetModel(new Guid(membershipUser.ProviderUserKey.ToString()));
				aspnet_Membership.UserName = userName;
				if (!flag)
				{
					this.bll_userRole.AddUserToRole("Parents", student.ColumnID, aspnet_Membership.UserId);
					aspnet_Membership.ColumnID = student.ColumnID;
					aspnet_Membership.ColumnPath = student.ColumnPath;
					aspnet_Membership.CName = student.CName + "的" + relationName;
				}
				else if (!this.bll_userRole.Exists(aspnet_Membership.UserId, "Parents", aspnet_Membership.ColumnID))
				{
					this.bll_userRole.AddUserToRole("Parents", aspnet_Membership.ColumnID, aspnet_Membership.UserId);
				}
				ECB.API.Model.JC_FamilyInfos jc_FamilyInfos = new ECB.API.Model.JC_FamilyInfos();
				jc_FamilyInfos.ColumnID = new int?(aspnet_Membership.ColumnID);
				jc_FamilyInfos.ColumnPath = aspnet_Membership.ColumnPath;
				jc_FamilyInfos.UserId = aspnet_Membership.UserId;
				jc_FamilyInfos.UserName = aspnet_Membership.UserName;
				jc_FamilyInfos.Name = aspnet_Membership.CName;
				jc_FamilyInfos.RelationCode = relationCode;
				jc_FamilyInfos.RelationInfo = relationName;
				jc_FamilyInfos.TelPhone = mobilePhone;
				jc_FamilyInfos.IsGuardian = true;
				jc_FamilyInfos.ID = Guid.NewGuid();
				ECB.API.Model.JC_FamilyInfos model = this.bllFamily.GetModel(jc_FamilyInfos.TelPhone);
				if (model == null)
				{
					this.bllFamily.Add(jc_FamilyInfos);
				}
				else
				{
					jc_FamilyInfos.ID = model.ID;
					this.bllFamily.Update(jc_FamilyInfos);
				}
				this.bllFamily.AddStuFamily(student.UserId, jc_FamilyInfos.ID, jc_FamilyInfos.RelationCode);
				aspnet_Membership.MobilePhone = DESEncrypt.Encrypt(mobilePhone);
				aspnet_Membership.ClientId = clientId;
				this.ActivateUser(aspnet_Membership, pwd);
			}
			catch (Exception)
			{
				if (membershipUser != null)
				{
					this.bll_users.DeleteFamily(new Guid(membershipUser.ProviderUserKey.ToString()));
				}
			}
			return aspnet_Membership;
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0002E358 File Offset: 0x0002C558
		private bool ValidCode(string encryptMobilePhone, string timestamp, string code)
		{
			bool result = false;
			ECB.API.BLL.ecb_verify_code ecb_verify_code = new ECB.API.BLL.ecb_verify_code();
			ECB.API.Model.ecb_verify_code model = ecb_verify_code.GetModel(encryptMobilePhone);
			if (model != null)
			{
				if (model.TimeStamp.Equals(timestamp))
				{
					if (model.CreateTime.Value.AddMinutes(20.0) > DateTime.Now)
					{
						if (model.Code.Equals(DESEncrypt.Encrypt(code, "Xue@Yun%66")))
						{
							result = true;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0002E3F8 File Offset: 0x0002C5F8
		private string[] GetRoleLevel(Guid userId)
		{
			string text = this.bll_role.GetRoleLevel(userId);
			if (text == null)
			{
				text = "";
			}
			return text.Split(new char[]
			{
				','
			});
		}

		// Token: 0x0600024F RID: 591 RVA: 0x0002E444 File Offset: 0x0002C644
		public static string GetTimeStamp(DateTime time)
		{
			return identity_authentication.ConvertDateTimeToInt(time).ToString();
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0002E464 File Offset: 0x0002C664
		public static long ConvertDateTimeToInt(DateTime time)
		{
			DateTime dateTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1, 0, 0, 0, 0));
			return (time.Ticks - dateTime.Ticks) / 10000L;
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0002E4AC File Offset: 0x0002C6AC
		private DateTime ConvertStringToDateTime(string timeStamp)
		{
			DateTime dateTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
			long ticks = long.Parse(timeStamp + "0000");
			TimeSpan value = new TimeSpan(ticks);
			return dateTime.Add(value);
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0002E4F8 File Offset: 0x0002C6F8
		public bool IsMobilePhone(object MobilePhone)
		{
			return MobilePhone != null && MobilePhone.ToString() != "" && Regex.IsMatch(MobilePhone.ToString().Trim(), "^[1][345789][0-9]{9}$");
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0002E544 File Offset: 0x0002C744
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

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000254 RID: 596 RVA: 0x0002E5B0 File Offset: 0x0002C7B0
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000109 RID: 265
		private ECB.API.BLL.aspnet_UsersInRoles bll_userRole = new ECB.API.BLL.aspnet_UsersInRoles();

		// Token: 0x0400010A RID: 266
		private ECB.API.BLL.Site_Dictionary bll_dictionary = new ECB.API.BLL.Site_Dictionary();

		// Token: 0x0400010B RID: 267
		private ECB.API.BLL.aspnet_Users bll_users = new ECB.API.BLL.aspnet_Users();

		// Token: 0x0400010C RID: 268
		private ECB.API.BLL.JC_FamilyInfos bll_familyInfo = new ECB.API.BLL.JC_FamilyInfos();

		// Token: 0x0400010D RID: 269
		private ECB.API.BLL.JC_StudentInfos bll_studentInfo = new ECB.API.BLL.JC_StudentInfos();

		// Token: 0x0400010E RID: 270
		private ECB.API.BLL.JC_StudentFamily bll_studentFamily = new ECB.API.BLL.JC_StudentFamily();

		// Token: 0x0400010F RID: 271
		private ECB.API.BLL.UserInfos bll_userInfos = new ECB.API.BLL.UserInfos();

		// Token: 0x04000110 RID: 272
		private ECB.API.BLL.aspnet_Roles bll_role = new ECB.API.BLL.aspnet_Roles();

		// Token: 0x04000111 RID: 273
		private ECB.API.BLL.JC_FamilyInfos bllFamily = new ECB.API.BLL.JC_FamilyInfos();

		// Token: 0x04000112 RID: 274
		private ECB.API.BLL.aspnet_Membership bll_membership = new ECB.API.BLL.aspnet_Membership();

		// Token: 0x04000113 RID: 275
		private ecb_online_user bll_online_user = new ecb_online_user();
	}
}
