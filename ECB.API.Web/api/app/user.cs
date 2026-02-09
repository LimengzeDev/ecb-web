using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Security;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Common.DEncrypt;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.app
{
	// Token: 0x0200005D RID: 93
	public class user : IHttpHandler
	{
		// Token: 0x060003D8 RID: 984 RVA: 0x0004DE64 File Offset: 0x0004C064
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = text;
				switch (text2)
				{
				case "ChangePwd":
					this.ChangePwd(context);
					break;
				case "UserInfo":
					this.UserInfo(context);
					break;
				case "ChangeUserInfo":
					this.ChangeUserInfo(context);
					break;
				case "UploadAvatar":
					this.UploadAvatar(context);
					break;
				case "SaveFeedBack":
					this.SaveFeedBack(context);
					break;
				case "updateMyAppList":
					this.UpdateMyAppList(context);
					break;
				case "ChangePhone":
					this.ChangePhone(context);
					break;
				case "changePwdWithPhone":
					this.ChangePwdWithPhone(context);
					break;
				case "uploadFaceImg":
					this.UploadFaceImg(context);
					break;
				case "delFaceImg":
					this.DeleteFaceImg(context);
					break;
				}
			}
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x0004DFDC File Offset: 0x0004C1DC
		private void ChangePhone(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Guid empty = Guid.Empty;
			string text = context.Request.QueryString["telphone"];
			text = DataSecurity.FilteSQLStr(text);
			string code = context.Request.QueryString["code"];
			string timestamp = context.Request.QueryString["timestamp"];
			string text2 = context.Request.QueryString["userId"];
			string text3 = context.Request.QueryString["isParent"];
			if (!string.IsNullOrEmpty(text2))
			{
				Guid.TryParse(text2, out empty);
			}
			if (!string.IsNullOrEmpty(text) && this.IsMobilePhone(text) && empty != Guid.Empty)
			{
				string text4 = DESEncrypt.Encrypt(text);
				ECB.API.Model.aspnet_Membership modelByMobilePhone = new ECB.API.BLL.aspnet_Membership().GetModelByMobilePhone(Guid.Empty, text4);
				if (modelByMobilePhone != null)
				{
					actionResult.code = false;
					actionResult.msg = "该手机号已被绑定";
				}
				else
				{
					bool flag = this.ValidCode(text4, timestamp, code);
					if (flag)
					{
						ECB.API.Model.aspnet_Membership model = this.bll_Membership.GetModel(empty);
						model.MobilePhone = DESEncrypt.Encrypt(text);
						if (this.bll_Membership.Update(model))
						{
							actionResult.code = true;
							actionResult.msg = "更换成功";
							actionResult.data = this.bll_online_user.GetUserInfo(model, "", "");
						}
						else
						{
							actionResult.code = false;
							actionResult.msg = "更换失败";
						}
						DataTable dataTable = this.bll_UserInfos.GetList(1, "UserId='" + empty + "'", "UserId").Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							ECB.API.Model.UserInfos model2 = this.bll_UserInfos.GetModel(new Guid(dataTable.Rows[0][0].ToString()));
							model2.Telephone = DESEncrypt.Encrypt(text);
							if (this.bll_UserInfos.Update(model2))
							{
								actionResult.code = true;
								actionResult.msg = "更换成功";
							}
							else
							{
								actionResult.code = false;
								actionResult.msg = "更换失败";
							}
						}
						if (text3.Contains("true"))
						{
							dataTable = this.bll_FamilyInfos.GetFamilyList("UserId='" + empty + "'").Tables[0];
							if (dataTable.Rows.Count > 0)
							{
								foreach (object obj in dataTable.Rows)
								{
									DataRow dataRow = (DataRow)obj;
									ECB.API.Model.JC_FamilyInfos model3 = this.bll_FamilyInfos.GetModel(new Guid(dataTable.Rows[0]["ID"].ToString()));
									if (model3 != null)
									{
										model3.TelPhone = text;
										this.bll_FamilyInfos.Update(model3);
									}
								}
							}
						}
					}
					else
					{
						actionResult.code = false;
						actionResult.msg = "验证码错误";
					}
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "修改失败,提供的信息不正确";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060003DA RID: 986 RVA: 0x0004E3B4 File Offset: 0x0004C5B4
		private void ChangePwd(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string password = context.Request.Form["oldpassword"];
			string newPassword = context.Request.Form["newpassword"];
			string text = context.Request.Form["UserName"];
			if (!string.IsNullOrEmpty(text))
			{
				if (Membership.ValidateUser(text, password))
				{
					MembershipUser user = Membership.GetUser(text);
					string oldPassword = user.ResetPassword();
					if (user.ChangePassword(oldPassword, newPassword))
					{
						actionResult.code = true;
						actionResult.msg = "密码修改成功！";
					}
					else
					{
						actionResult.code = false;
						actionResult.msg = "密码修改失败！";
					}
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "旧密码错误！";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "用户身份失效，请重新登录";
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x060003DB RID: 987 RVA: 0x0004E4EC File Offset: 0x0004C6EC
		private void UserInfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["userId"];
			string text2 = context.Request.QueryString["isTea"];
			string text3 = context.Request.QueryString["columnId"];
			string text4 = context.Request.QueryString["UserName"];
			if (!string.IsNullOrEmpty(text))
			{
				DataTable dataTable = this.bll_Membership.GetList(1, "UserId='" + text + "'", "UserId").Tables[0];
				dataTable.Columns.Add("UserQQ");
				dataTable.Columns.Add("Birthday");
				dataTable.Columns.Add("MyChild");
				ECB.API.BLL.JC_StudentFamily jc_StudentFamily = new ECB.API.BLL.JC_StudentFamily();
				DataSet childsList = jc_StudentFamily.GetChildsList(new Guid(text));
				if (childsList != null && childsList.Tables[0].Rows.Count > 0)
				{
					foreach (object obj in childsList.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						DataRow dataRow3;
						DataRow dataRow2 = dataRow3 = dataTable.Rows[0];
						string columnName = "MyChild";
						object obj2 = dataRow3["MyChild"];
						dataRow2[columnName] = string.Concat(new object[]
						{
							obj2,
							dataRow["ClassName"].ToString(),
							" ",
							dataRow["StudentName"].ToString(),
							"|"
						});
					}
				}
				dataTable.Rows[0]["MyChild"] = dataTable.Rows[0]["MyChild"].ToString().TrimEnd(new char[]
				{
					'|'
				});
				DataTable dataTable2 = this.bll_UserInfos.GetList(1, "UserId='" + text + "'", "UserId").Tables[0];
				if (dataTable2.Rows.Count > 0)
				{
					dataTable.Rows[0]["UserQQ"] = dataTable2.Rows[0]["UserQQ"];
					dataTable.Rows[0]["Birthday"] = dataTable2.Rows[0]["Birthday"];
				}
				dataTable.Rows[0]["MobilePhone"] = ((dataTable.Rows[0]["MobilePhone"].ToString() != "") ? DESEncrypt.Decrypt(dataTable.Rows[0]["MobilePhone"].ToString()) : "");
				DataTable dataTable3 = new ECB.API.BLL.JC_Department().GetList(string.Concat(new string[]
				{
					"ColumnId=",
					text3,
					" and ID in (select DeptId from JC_TeacherDept where TeacherNo='",
					text4,
					"')"
				})).Tables[0];
				string text5 = "";
				if (dataTable3.Rows.Count > 0)
				{
					string[] array = dataTable3.Rows[0]["DeptPath"].ToString().Split(new char[]
					{
						'|'
					});
					foreach (string text6 in array)
					{
						if (text6 != "")
						{
							text5 = text5 + new ECB.API.BLL.JC_Department().GetModel(int.Parse(text6)).DeptName + "-";
						}
					}
					text5 = text5.TrimEnd(new char[]
					{
						'-'
					});
				}
				actionResult.obj = "{\"deptname\":\"" + text5 + "\"}";
				if (dataTable.Rows.Count > 0)
				{
					actionResult.code = true;
					actionResult.data = dataTable;
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "用户身份失效，请重新登录";
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x060003DC RID: 988 RVA: 0x0004EA0C File Offset: 0x0004CC0C
		private void ChangeUserInfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.Form["userId"];
			string text2 = context.Request.Form["isParent"];
			string text3 = context.Request.Form["txtname"];
			string text4 = context.Request.Form["phone"];
			string userQQ = context.Request.Form["QQ"];
			string birthday = context.Request.Form["birthday"];
			if (!string.IsNullOrEmpty(text))
			{
				DataTable dataTable = this.bll_UserInfos.GetList(1, "UserId='" + text + "'", "UserId").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					ECB.API.Model.UserInfos model = this.bll_UserInfos.GetModel(new Guid(dataTable.Rows[0][0].ToString()));
					model.TName = text3;
					model.Telephone = DESEncrypt.Encrypt(text4);
					model.UserQQ = userQQ;
					model.Birthday = birthday;
					if (this.bll_UserInfos.Update(model))
					{
						actionResult.code = true;
						actionResult.msg = "修改成功";
					}
					else
					{
						actionResult.code = false;
						actionResult.msg = "修改失败";
					}
				}
				if (text2.Contains("true"))
				{
					dataTable = this.bll_FamilyInfos.GetList(1, "UserId='" + text + "'", "UserId").Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						ECB.API.Model.JC_FamilyInfos model2 = this.bll_FamilyInfos.GetModel(new Guid(dataTable.Rows[0][0].ToString()));
						model2.Name = text3;
						model2.TelPhone = text4;
						if (this.bll_FamilyInfos.Update(model2))
						{
							actionResult.code = true;
							actionResult.msg = "修改成功";
						}
						else
						{
							actionResult.code = false;
							actionResult.msg = "修改失败";
						}
					}
				}
				if (actionResult.code)
				{
					ECB.API.Model.aspnet_Membership model3 = this.bll_Membership.GetModel(new Guid(text));
					model3.MobilePhone = DESEncrypt.Encrypt(text4);
					model3.CName = text3;
					this.bll_Membership.Update(model3);
					actionResult.data = this.bll_online_user.GetUserInfo(model3, "", "");
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "用户身份失效，请重新登录";
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x060003DD RID: 989 RVA: 0x0004ED40 File Offset: 0x0004CF40
		private void UploadAvatar(HttpContext context)
		{
			string s = "{\"code\":0,\"msg\":\"上传失败！\"}";
			Guid userId = Guid.Parse(context.Request.Form["UserId"]);
			string text = context.Request.Form["UserName"];
			ECB.API.Model.aspnet_Membership model = this.bll_Membership.GetModel(userId);
			if (model != null)
			{
				string text2 = model.ColumnPath.Replace("|", "/");
				string arg = string.Format("/userfiles/{0}/{1}/{2}/{3}/{4}/", new object[]
				{
					CodeTable.FileType.images,
					model.ColumnID,
					model.UserId,
					DateTime.Now.ToString("yyyy"),
					DateTime.Now.ToString("MM")
				});
				string text3 = string.Format("{0}{1}", ConfigHelper.GetConfigString("UPLOADROOT"), arg);
				HttpPostedFile httpPostedFile = context.Request.Files[0];
				if (httpPostedFile != null)
				{
					if (!Directory.Exists(text3))
					{
						Directory.CreateDirectory(text3);
					}
					httpPostedFile.SaveAs(text3 + httpPostedFile.FileName);
					model.Photo = (text3 + httpPostedFile.FileName).Replace(ConfigHelper.GetConfigString("UPLOADROOT"), "");
					if (this.bll_Membership.Update(model))
					{
						s = string.Format("{{ \"code\": 1, \"msg\": \"{0}\", \"url\": \"{1}\"}}", "上传成功！", model.Photo);
					}
				}
			}
			context.Response.Write(s);
		}

		// Token: 0x060003DE RID: 990 RVA: 0x0004EEF0 File Offset: 0x0004D0F0
		private void SaveFeedBack(HttpContext context)
		{
			string arg = context.Request.QueryString["UserName"];
			string g = context.Request.QueryString["UserId"];
			string str = context.Request.Form["md"];
			string str2 = context.Request.Form["os"];
			string content = context.Request.Form["content"];
			string contact = context.Request.Form["contact"];
			string s = context.Request.Form["score"];
			string s2 = "";
			List<AttachmentFile> list = new List<AttachmentFile>();
			string text = string.Format("/userfiles/feedback/{0}/{1}/", DateTime.Now.ToString("yyyy"), arg);
			string text2 = string.Format("{0}{1}", ConfigHelper.GetConfigString("UPLOADROOT"), text);
			for (int i = 0; i < context.Request.Files.Count; i++)
			{
				HttpPostedFile httpPostedFile = context.Request.Files[i];
				if (httpPostedFile != null)
				{
					if (!Directory.Exists(text2))
					{
						Directory.CreateDirectory(text2);
					}
					string filename = text2 + httpPostedFile.FileName;
					httpPostedFile.SaveAs(filename);
					list.Add(new AttachmentFile
					{
						Name = httpPostedFile.FileName,
						Path = text + httpPostedFile.FileName
					});
				}
			}
			ECB.API.Model.xy_Feedback xy_Feedback = new ECB.API.Model.xy_Feedback();
			xy_Feedback.Id = Guid.NewGuid();
			xy_Feedback.Score = int.Parse(s);
			xy_Feedback.contact = contact;
			xy_Feedback.content = content;
			xy_Feedback.CreatTime = new DateTime?(DateTime.Now);
			xy_Feedback.deviceInfo = str + "版本" + str2;
			xy_Feedback.CreatUser = new Guid(g);
			if (new ECB.API.BLL.xy_Feedback().Add(xy_Feedback, list))
			{
				context.Response.Write(s2);
			}
		}

		// Token: 0x060003DF RID: 991 RVA: 0x0004F130 File Offset: 0x0004D330
		private void UpdateMyAppList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Guid empty = Guid.Empty;
			string appIds = context.Request.Form["appList"];
			string text = context.Request.Form["UserId"];
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out empty))
			{
				ECB.API.BLL.ecb_User_AppMenus ecb_User_AppMenus = new ECB.API.BLL.ecb_User_AppMenus();
				ECB.API.Model.ecb_User_AppMenus modelByUserId = ecb_User_AppMenus.GetModelByUserId(empty);
				if (modelByUserId != null)
				{
					modelByUserId.AppIds = appIds;
					ecb_User_AppMenus.Update(modelByUserId);
					actionResult.code = true;
				}
				else
				{
					ECB.API.Model.aspnet_Membership model = this.bll_Membership.GetModel(empty);
					ecb_User_AppMenus.Add(new ECB.API.Model.ecb_User_AppMenus
					{
						ColumnId = model.ColumnID,
						ColumnPath = model.ColumnPath,
						UserId = model.UserId,
						AppIds = appIds
					});
					actionResult.code = true;
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "用户身份失效，请重新登录";
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x0004F288 File Offset: 0x0004D488
		private void ChangePwdWithPhone(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Guid empty = Guid.Empty;
			string newPassword = context.Request.QueryString["pwd"];
			string text = context.Request.QueryString["telphone"];
			text = DataSecurity.FilteSQLStr(text);
			string code = context.Request.QueryString["code"];
			string timestamp = context.Request.QueryString["timestamp"];
			if (!string.IsNullOrEmpty(text) && this.IsMobilePhone(text))
			{
				string text2 = DESEncrypt.Encrypt(text);
				bool flag = this.ValidCode(text2, timestamp, code);
				if (flag)
				{
					ECB.API.Model.aspnet_Membership modelByMobilePhone = this.bll_Membership.GetModelByMobilePhone(Guid.Empty, text2);
					if (modelByMobilePhone != null)
					{
						MembershipUser user = Membership.GetUser(modelByMobilePhone.UserName);
						string oldPassword = user.ResetPassword();
						if (user.ChangePassword(oldPassword, newPassword))
						{
							actionResult.code = true;
							actionResult.msg = "密码修改成功！";
						}
						else
						{
							actionResult.msg = "密码修改失败！";
						}
					}
					else
					{
						actionResult.msg = "用户信息不存在";
					}
				}
				else
				{
					actionResult.msg = "验证码已失效";
				}
			}
			else
			{
				actionResult.msg = "请填写手机号";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x0004F400 File Offset: 0x0004D600
		public bool IsMobilePhone(object MobilePhone)
		{
			return MobilePhone != null && MobilePhone.ToString() != "" && Regex.IsMatch(MobilePhone.ToString().Trim(), "^[1][345789][0-9]{9}$");
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x0004F44C File Offset: 0x0004D64C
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

		// Token: 0x060003E3 RID: 995 RVA: 0x0004F4EC File Offset: 0x0004D6EC
		private void UploadFaceImg(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.Form["img"];
			string input = context.Request.Form["userId"];
			Guid empty = Guid.Empty;
			Guid.TryParse(input, out empty);
			if (!string.IsNullOrEmpty(text) && empty != Guid.Empty)
			{
				ECB.API.Model.aspnet_Membership model = this.bll_Membership.GetModel(empty);
				if (model != null)
				{
					ECB.API.BLL.aspnet_Roles aspnet_Roles = new ECB.API.BLL.aspnet_Roles();
					string text2 = aspnet_Roles.GetRoleLevel(model.UserId);
					if (text2 == null)
					{
						text2 = "";
					}
					string arg = string.Empty;
					if (text2.Contains(7.ToString()))
					{
						arg = "student";
					}
					else if (text2.Contains(6.ToString()))
					{
						arg = "teacher";
					}
					else if (text2.Contains(8.ToString()))
					{
						arg = "parent";
					}
					byte[] array = Convert.FromBase64String(text);
					MemoryStream memoryStream = new MemoryStream(array, 0, array.Length);
					memoryStream.Write(array, 0, array.Length);
					Image image = Image.FromStream(memoryStream);
					string text3 = empty.ToString().ToLower() + ".png";
					string configString = ConfigHelper.GetConfigString("UPLOADROOT");
					string text4 = string.Format("/userfiles/{0}/{1}/{2}/", CodeTable.FileType.images, "BP_" + model.ColumnID.ToString(), arg);
					if (!Directory.Exists(configString + text4))
					{
						Directory.CreateDirectory(configString + text4);
					}
					image.Save(configString + text4 + text3);
					model.IsFace = 1;
					model.Photo = text4 + text3;
					this.bll_Membership.Update(model);
					actionResult.code = true;
					actionResult.msg = "上传成功";
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "未获取到用户信息";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "参数不正确";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x0004F764 File Offset: 0x0004D964
		private void DeleteFaceImg(HttpContext context)
		{
			string input = context.Request.Form["userId"];
			ActionResult actionResult = new ActionResult();
			Guid empty = Guid.Empty;
			Guid.TryParse(input, out empty);
			if (empty != Guid.Empty)
			{
				ECB.API.Model.aspnet_Membership model = this.bll_Membership.GetModel(empty);
				if (model != null)
				{
					ECB.API.BLL.aspnet_Roles aspnet_Roles = new ECB.API.BLL.aspnet_Roles();
					string text = aspnet_Roles.GetRoleLevel(model.UserId);
					if (text == null)
					{
						text = "";
					}
					string arg = string.Empty;
					if (text.Contains(7.ToString()))
					{
						arg = "student";
					}
					else if (text.Contains(6.ToString()))
					{
						arg = "teacher";
					}
					else if (text.Contains(8.ToString()))
					{
						arg = "parent";
					}
					string text2 = empty.ToString().ToLower() + ".png";
					string configString = ConfigHelper.GetConfigString("UPLOADROOT");
					string text3 = string.Format("/userfiles/{0}/{1}/{2}/", CodeTable.FileType.images, "BP_" + model.ColumnID.ToString(), arg);
					string path = configString + text3 + text2;
					if (File.Exists(path))
					{
						File.Delete(path);
					}
					model.IsFace = 0;
					if (model.Photo.Equals(text3 + text2))
					{
						model.Photo = "";
					}
					this.bll_Membership.Update(model);
					actionResult.code = true;
					actionResult.msg = "删除成功";
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "未获取到用户信息";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "参数不正确";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060003E5 RID: 997 RVA: 0x0004F98C File Offset: 0x0004DB8C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040001A2 RID: 418
		private ECB.API.BLL.aspnet_Membership bll_Membership = new ECB.API.BLL.aspnet_Membership();

		// Token: 0x040001A3 RID: 419
		private ECB.API.BLL.JC_FamilyInfos bll_FamilyInfos = new ECB.API.BLL.JC_FamilyInfos();

		// Token: 0x040001A4 RID: 420
		private ECB.API.BLL.UserInfos bll_UserInfos = new ECB.API.BLL.UserInfos();

		// Token: 0x040001A5 RID: 421
		private ecb_online_user bll_online_user = new ecb_online_user();
	}
}
