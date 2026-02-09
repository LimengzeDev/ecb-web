using System;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.ajax
{
	// Token: 0x02000030 RID: 48
	public class GetFamily : IHttpHandler
	{
		// Token: 0x06000109 RID: 265 RVA: 0x0000EA9C File Offset: 0x0000CC9C
		public void ProcessRequest(HttpContext context)
		{
			this._studentId = context.Request.QueryString["studentId"];
			this._action = context.Request.QueryString["action"];
			this.ID = context.Request.QueryString["ID"];
			if (this.ac.RoleLevel.Contains(8.ToString()) && string.IsNullOrEmpty(this._studentId))
			{
				this._studentId = this.ac.StudentId.ToString();
				this._action = "Edit";
			}
			string a;
			if ((a = context.Request.QueryString["type"]) != null)
			{
				if (a == "save")
				{
					this.Save(context);
					context.Response.End();
					return;
				}
				if (!(a == "relation"))
				{
					return;
				}
				this.Relation(context);
				context.Response.End();
			}
		}

		// Token: 0x0600010A RID: 266 RVA: 0x0000EBA8 File Offset: 0x0000CDA8
		protected void Save(HttpContext context)
		{
			GetFamily.Resault resault = new GetFamily.Resault();
			string name = context.Request.QueryString["Name"];
			string text = context.Request.QueryString["RelationCode"];
			string relationInfo = context.Request.QueryString["RelationInfo"];
			string nationCode = context.Request.QueryString["NationCode"];
			string workUnit = context.Request.QueryString["WorkUnit"];
			string currentAddress = context.Request.QueryString["CurrentAddress"];
			string registerPlace = context.Request.QueryString["RegisterPlace"];
			string text2 = context.Request.QueryString["TelPhone"];
			string text3 = context.Request.QueryString["IsGuardian"];
			string text4 = context.Request.QueryString["CardTypeCode"];
			string text5 = context.Request.QueryString["IdCardNo"];
			string duty = context.Request.QueryString["Duty"];
			if (this._action == CodeTable.ActionType.Edit.ToString())
			{
				this.modelFamily = this.bllFamily.GetModel(new Guid(this.ID));
				if (this.modelFamily == null)
				{
					resault.code = "-1";
					resault.msg = "保存失败，未获取到家长数据！";
					context.Response.Write(JsonConvert.SerializeObject(resault));
					return;
				}
			}
			if (!PageValidate.IsMobilePhone(text2))
			{
				resault.code = "-1";
				resault.msg = "手机号有误！";
				context.Response.Write(JsonConvert.SerializeObject(resault));
				return;
			}
			if (text3 == "true")
			{
				DataTable dataTable = new YunEdu.BLL.aspnet_Membership().GetList("MobilePhone='" + DESEncrypt.Encrypt(text2) + "'").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					if (this._action == CodeTable.ActionType.Edit.ToString() && dataTable.Rows[0]["UserId"].ToString() != this.modelFamily.UserId.ToString())
					{
						resault.code = "-1";
						resault.msg = "手机号已存在！";
						context.Response.Write(JsonConvert.SerializeObject(resault));
						return;
					}
					if (this._action == CodeTable.ActionType.Add.ToString() && this.bllFamily.GetModel(name, text2) == null)
					{
						resault.code = "-1";
						resault.msg = "手机号已存在！";
						context.Response.Write(JsonConvert.SerializeObject(resault));
						return;
					}
				}
			}
			if (!string.IsNullOrEmpty(text5))
			{
				if (!PageValidate.CheckIDCard(text5))
				{
					resault.code = "-1";
					resault.msg = "请输入正确的身份证号码！";
					context.Response.Write(JsonConvert.SerializeObject(resault));
					return;
				}
				if (text3 == "true")
				{
					DataTable dataTable2 = new YunEdu.BLL.aspnet_Membership().GetList("IDCardNo='" + text5.ToUpper() + "'").Tables[0];
					if (dataTable2 != null && dataTable2.Rows.Count > 0)
					{
						if (this._action == CodeTable.ActionType.Add.ToString())
						{
							resault.code = "-1";
							resault.msg = "身份证号已存在！";
							context.Response.Write(JsonConvert.SerializeObject(resault));
							return;
						}
						if (this._action == CodeTable.ActionType.Edit.ToString() && dataTable2.Rows[0]["UserID"].ToString() != this.modelFamily.UserId.ToString())
						{
							resault.code = "-1";
							resault.msg = "身份证号已存在！";
							context.Response.Write(JsonConvert.SerializeObject(resault));
							return;
						}
					}
				}
			}
			YunEdu.Model.JC_StudentInfos model = this.bll_student.GetModel(new Guid(this._studentId));
			if (model == null || string.IsNullOrEmpty(model.UserName))
			{
				resault.code = "-1";
				resault.msg = "保存失败，未获取到学生数据！";
				context.Response.Write(JsonConvert.SerializeObject(resault));
				return;
			}
			if (this._action == CodeTable.ActionType.Add.ToString())
			{
				YunEdu.Model.JC_FamilyInfos model2 = this.bllFamily.GetModel(name, text2);
				if (model2 != null)
				{
					if (this.bllFamily.GetRecordStuFamily(string.Format("StudentId='{0}' AND FamilyId='{1}'", model.ID, model2.ID)) > 0)
					{
						resault.code = "-1";
						resault.msg = "保存失败，已添加相同的家长！";
						context.Response.Write(JsonConvert.SerializeObject(resault));
						return;
					}
					if (this.bllFamily.GetRecordStuFamily(string.Format("FamilyId='{0}'", model2.ID)) > 0)
					{
						resault.code = "1";
						resault.msg = "需要确认是否关联！";
						context.Response.Write(JsonConvert.SerializeObject(resault));
						return;
					}
				}
			}
			this.modelFamily.Name = name;
			this.modelFamily.RelationCode = text;
			this.modelFamily.RelationInfo = relationInfo;
			this.modelFamily.NationCode = nationCode;
			this.modelFamily.WorkUnit = workUnit;
			this.modelFamily.CurrentAddress = currentAddress;
			this.modelFamily.RegisterPlace = registerPlace;
			this.modelFamily.TelPhone = text2;
			this.modelFamily.CardTypeCode = text3;
			this.modelFamily.IdCardNo = text5;
			this.modelFamily.Duty = duty;
			this.modelFamily.ColumnID = model.ColumnId;
			this.modelFamily.ColumnPath = model.ColumnPath;
			if (this._action == CodeTable.ActionType.Add.ToString())
			{
				this.modelFamily.IsGuardian = (text3 == "true");
				if (this.modelFamily.IsGuardian)
				{
					int recordCount = this.bllFamily.GetRecordCount("StudentId = '" + model.ID + "' and UserId is not null");
					string text6 = "";
					if (recordCount >= 2)
					{
						resault.code = "-1";
						resault.msg = "已有两个监护人，不能创建更多家长用户！";
						context.Response.Write(JsonConvert.SerializeObject(resault));
						return;
					}
					text6 = this.bllFamily.GetUserNameByTelPhone(this.modelFamily.TelPhone);
					string text7 = "123456";
					MembershipUser membershipUser = null;
					try
					{
						membershipUser = Membership.CreateUser(text6, text7);
					}
					catch (Exception)
					{
						resault.code = "-1";
						resault.msg = "用户名:" + text6 + "已存在！";
						context.Response.Write(JsonConvert.SerializeObject(resault));
						return;
					}
					if (membershipUser == null)
					{
						return;
					}
					try
					{
						YunEdu.BLL.aspnet_UsersInRoles aspnet_UsersInRoles = new YunEdu.BLL.aspnet_UsersInRoles();
						YunEdu.BLL.aspnet_Roles aspnet_Roles = new YunEdu.BLL.aspnet_Roles();
						YunEdu.Model.aspnet_Roles model3 = aspnet_Roles.GetModel(AdminCommonJC.ApplicationId, "Parents", model.ColumnId.Value);
						if (model3 != null)
						{
							aspnet_UsersInRoles.Add(new YunEdu.Model.aspnet_UsersInRoles
							{
								RoleId = model3.RoleId,
								UserId = new Guid(membershipUser.ProviderUserKey.ToString()),
								ColumnID = model3.ColumnID,
								ColumnDepth = model3.ColumnDepth,
								ColumnPath = model3.ColumnPath
							});
							this.modelFamily.UserId = new Guid(membershipUser.ProviderUserKey.ToString());
							this.modelFamily.UserName = membershipUser.UserName;
							try
							{
								this.modelFamily.ID = Guid.NewGuid();
								this.bllFamily.Add(this.modelFamily);
								this.modelMembership = this.bllMembership.GetModel(new Guid(membershipUser.ProviderUserKey.ToString()));
								this.modelMembership.ColumnID = this.modelFamily.ColumnID.Value;
								this.modelMembership.ColumnPath = this.modelFamily.ColumnPath;
								this.modelMembership.DPassword = DESEncrypt.Encrypt(text7, "t@oZh1#888~");
								this.modelMembership.MobilePhone = DESEncrypt.Encrypt(this.modelFamily.TelPhone);
								this.modelMembership.CName = this.modelFamily.Name;
								this.modelMembership.IDCardNo = this.modelFamily.IdCardNo;
								this.modelMembership.UserName = text6;
								this.bllMembership.Update(this.modelMembership);
							}
							catch (Exception)
							{
								this.bllUsers.Delete(AdminCommonJC.ApplicationName, new Guid(membershipUser.ProviderUserKey.ToString()));
								resault.code = "-1";
								resault.msg = "保存失败！";
								context.Response.Write(JsonConvert.SerializeObject(resault));
								return;
							}
							this.bllFamily.AddStuFamily(model.ID, this.modelFamily.ID, text);
							resault.code = "0";
							resault.msg = "保存成功！";
							context.Response.Write(JsonConvert.SerializeObject(resault));
							return;
						}
						resault.code = "-1";
						resault.msg = "保存失败！当前学校不存在家长角色！";
						context.Response.Write(JsonConvert.SerializeObject(resault));
						return;
					}
					catch (Exception)
					{
						new YunEdu.BLL.aspnet_Users().DeleteFamily(new Guid(membershipUser.ProviderUserKey.ToString()));
						resault.code = "-1";
						resault.msg = "保存失败！";
						context.Response.Write(JsonConvert.SerializeObject(resault));
						return;
					}
				}
				if (!this.bllFamily.Add(this.modelFamily))
				{
					return;
				}
				this.bllFamily.AddStuFamily(model.ID, this.modelFamily.ID, text);
				resault.code = "0";
				resault.msg = "保存成功！";
				context.Response.Write(JsonConvert.SerializeObject(resault));
			}
			else
			{
				if (!(this._action == CodeTable.ActionType.Edit.ToString()))
				{
					return;
				}
				if (!this.modelFamily.IsGuardian && text3 == "true")
				{
					int num = this.bllFamily.GetRecordCount("StudentId = '" + model.ID + "' and UserId is not null");
					if (num >= 2)
					{
						resault.code = "-1";
						resault.msg = "当前学生已有两个家长用户，不能创建更多家长用户！";
						context.Response.Write(JsonConvert.SerializeObject(resault));
						return;
					}
					num++;
					string userNameByTelPhone = this.bllFamily.GetUserNameByTelPhone(this.modelFamily.TelPhone);
					string text8 = "123456";
					MembershipUser membershipUser2 = null;
					try
					{
						membershipUser2 = Membership.CreateUser(userNameByTelPhone, text8);
					}
					catch (Exception)
					{
						resault.code = "-1";
						resault.msg = "用户名:" + userNameByTelPhone + "已存在！";
						context.Response.Write(JsonConvert.SerializeObject(resault));
						context.Response.End();
					}
					if (membershipUser2 != null)
					{
						YunEdu.BLL.aspnet_UsersInRoles aspnet_UsersInRoles2 = new YunEdu.BLL.aspnet_UsersInRoles();
						YunEdu.BLL.aspnet_Roles aspnet_Roles2 = new YunEdu.BLL.aspnet_Roles();
						YunEdu.Model.aspnet_Roles model4 = aspnet_Roles2.GetModel(AdminCommonJC.ApplicationId, "Parents", model.ColumnId.Value);
						aspnet_UsersInRoles2.Add(new YunEdu.Model.aspnet_UsersInRoles
						{
							RoleId = model4.RoleId,
							UserId = new Guid(membershipUser2.ProviderUserKey.ToString()),
							ColumnID = model4.ColumnID,
							ColumnDepth = model4.ColumnDepth,
							ColumnPath = model4.ColumnPath
						});
						this.modelFamily.IsGuardian = true;
						this.modelFamily.UserId = new Guid(membershipUser2.ProviderUserKey.ToString());
						this.modelFamily.UserName = membershipUser2.UserName;
						try
						{
							this.bllFamily.Update(this.modelFamily);
							this.modelMembership = this.bllMembership.GetModel(new Guid(membershipUser2.ProviderUserKey.ToString()));
							this.modelMembership.ColumnID = this.modelFamily.ColumnID.Value;
							this.modelMembership.ColumnPath = this.modelFamily.ColumnPath;
							this.modelMembership.DPassword = DESEncrypt.Encrypt(text8, "t@oZh1#888~");
							this.modelMembership.MobilePhone = DESEncrypt.Encrypt(this.modelFamily.TelPhone);
							this.modelMembership.CName = this.modelFamily.Name;
							this.modelMembership.UserName = userNameByTelPhone;
							if (PageValidate.CheckIDCard(this.modelFamily.IdCardNo))
							{
								this.modelMembership.IDCardNo = this.modelFamily.IdCardNo;
							}
							this.bllMembership.Update(this.modelMembership);
						}
						catch (Exception)
						{
							new YunEdu.BLL.aspnet_Users().DeleteFamily(new Guid(membershipUser2.ProviderUserKey.ToString()));
							resault.code = "-1";
							resault.msg = "保存失败！";
							context.Response.Write(JsonConvert.SerializeObject(resault));
							return;
						}
						this.bllFamily.AddStuFamily(model.ID, this.modelFamily.ID, text);
						resault.code = "0";
						resault.msg = "保存成功！";
						context.Response.Write(JsonConvert.SerializeObject(resault));
						return;
					}
					return;
				}
				else if (this.modelFamily.IsGuardian && text3 == "false")
				{
					this.bllUsers.Delete(AdminCommonJC.ApplicationName, this.modelFamily.UserId);
					this.bllMembership.Delete(this.modelFamily.UserId);
					this.modelFamily.IsGuardian = false;
					this.modelFamily.UserId = Guid.Empty;
					this.modelFamily.UserName = "";
					if (this.bllFamily.Update(this.modelFamily))
					{
						this.bllFamily.AddStuFamily(model.ID, this.modelFamily.ID, text);
						resault.code = "0";
						resault.msg = "保存成功！";
						context.Response.Write(JsonConvert.SerializeObject(resault));
						return;
					}
					return;
				}
				else
				{
					if (this.bllFamily.Update(this.modelFamily))
					{
						this.modelFamily.IsGuardian = (text3 == "true");
						if (this.modelFamily.IsGuardian)
						{
							this.modelMembership = this.bllMembership.GetModel(this.modelFamily.UserId);
							if (this.modelMembership != null)
							{
								this.modelMembership.MobilePhone = DESEncrypt.Encrypt(this.modelFamily.TelPhone);
								this.modelMembership.CName = this.modelFamily.Name;
								if (PageValidate.CheckIDCard(this.modelFamily.IdCardNo))
								{
									this.modelMembership.IDCardNo = this.modelFamily.IdCardNo;
								}
								this.bllMembership.Update(this.modelMembership);
							}
						}
						this.bllFamily.AddStuFamily(model.ID, this.modelFamily.ID, text);
						resault.code = "0";
						resault.msg = "保存成功！";
						context.Response.Write(JsonConvert.SerializeObject(resault));
						return;
					}
					return;
				}
			}
		}

		// Token: 0x0600010B RID: 267 RVA: 0x0000FBB8 File Offset: 0x0000DDB8
		private void Relation(HttpContext context)
		{
			GetFamily.Resault resault = new GetFamily.Resault();
			string name = context.Request.QueryString["Name"];
			string relation = context.Request.QueryString["RelationCode"];
			string mobilePhone = context.Request.QueryString["TelPhone"];
			YunEdu.Model.JC_StudentInfos model = this.bll_student.GetModel(new Guid(this._studentId));
			if (model == null || string.IsNullOrEmpty(model.UserName))
			{
				resault.code = "-1";
				resault.msg = "保存失败，未获取到学生数据！";
				context.Response.Write(JsonConvert.SerializeObject(resault));
				return;
			}
			YunEdu.Model.JC_FamilyInfos model2 = this.bllFamily.GetModel(name, mobilePhone);
			if (model2 != null && this.bllFamily.GetRecordStuFamily(string.Format("FamilyId='{0}'", model2.ID)) > 0)
			{
				if (this.bllFamily.GetRecordCount(string.Format("StudentId='{0}' AND FamilyId='{1}'", model.ID, model2.ID)) == 0)
				{
					this.bllFamily.AddStuFamily(model.ID, model2.ID, relation);
				}
				resault.code = "0";
				resault.msg = "关联成功！";
				context.Response.Write(JsonConvert.SerializeObject(resault));
				return;
			}
			resault.code = "-1";
			resault.msg = "关联失败！";
			context.Response.Write(JsonConvert.SerializeObject(resault));
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600010C RID: 268 RVA: 0x0000FD32 File Offset: 0x0000DF32
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000262 RID: 610
		private YunEdu.BLL.JC_FamilyInfos bllFamily = new YunEdu.BLL.JC_FamilyInfos();

		// Token: 0x04000263 RID: 611
		private YunEdu.BLL.aspnet_Users bllUsers = new YunEdu.BLL.aspnet_Users();

		// Token: 0x04000264 RID: 612
		private YunEdu.Model.JC_FamilyInfos modelFamily = new YunEdu.Model.JC_FamilyInfos();

		// Token: 0x04000265 RID: 613
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04000266 RID: 614
		private YunEdu.Model.aspnet_Membership modelMembership = new YunEdu.Model.aspnet_Membership();

		// Token: 0x04000267 RID: 615
		private YunEdu.BLL.aspnet_Membership bllMembership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04000268 RID: 616
		private YunEdu.BLL.JC_StudentInfos bll_student = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000269 RID: 617
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x0400026A RID: 618
		private string _studentId = string.Empty;

		// Token: 0x0400026B RID: 619
		private string _action = "Edit";

		// Token: 0x0400026C RID: 620
		private string ID = "";

		// Token: 0x02000031 RID: 49
		private class Resault
		{
			// Token: 0x0400026D RID: 621
			public string code;

			// Token: 0x0400026E RID: 622
			public string msg;
		}
	}
}
