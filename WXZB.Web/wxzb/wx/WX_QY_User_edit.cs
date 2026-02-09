using System;
using System.Data;
using System.Linq;
using System.Web.Security;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace WXZB.Web.wxzb.wx
{
	// Token: 0x02000049 RID: 73
	public class WX_QY_User_edit : AdminCommonJC
	{
		// Token: 0x060001AF RID: 431 RVA: 0x0001D6C4 File Offset: 0x0001B8C4
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				Guid.TryParse(base.Request.QueryString["id"], out this.id);
			}
			if (base.RoleList.Contains("QyAdmin"))
			{
				this.modelCompany = this.bllCompany.GetModelByUserId(new Guid(base.UserId));
				if (this.modelCompany != null)
				{
					this.CompanyId = this.modelCompany.Id;
				}
				if (!base.IsPostBack)
				{
					this.Show();
				}
				return;
			}
			throw new Exception("当前用户非企业管理员");
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0001D790 File Offset: 0x0001B990
		private void Show()
		{
			WXZB.Model.ZB_QY_User model = new WXZB.BLL.ZB_QY_User().GetModel(this.id);
			if (model != null)
			{
				this.txtName.Text = model.CName;
				this.txtQQ.Text = model.QQ;
				this.txtPhone.Text = model.Phone;
				this.rbtnlistSex.SelectedValue = model.Sex;
				this.txtEmail.Text = model.Email;
			}
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0001D814 File Offset: 0x0001BA14
		protected void btnSubimt_Click(object sender, EventArgs e)
		{
			WXZB.Model.ZB_QY_User zb_QY_User = new WXZB.BLL.ZB_QY_User().GetModel(this.id);
			if (zb_QY_User != null)
			{
				zb_QY_User.CName = this.txtName.Text.Trim();
				zb_QY_User.Phone = this.txtPhone.Text.Trim();
				zb_QY_User.QQ = this.txtQQ.Text.Trim();
				zb_QY_User.Email = this.txtEmail.Text.Trim();
				zb_QY_User.Sex = this.rbtnlistSex.SelectedValue;
				new WXZB.BLL.ZB_QY_User().Update(zb_QY_User);
				YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(zb_QY_User.UserId);
				model.CName = zb_QY_User.CName;
				if (PageValidate.IsMobilePhone(zb_QY_User.Phone))
				{
					model.MobilePhone = DESEncrypt.Encrypt(zb_QY_User.Phone);
				}
				if (PageValidate.IsEmail(zb_QY_User.Email))
				{
					model.Email = zb_QY_User.Email;
				}
				new YunEdu.BLL.aspnet_Membership().Update(model);
				MessageBox.ResponseScript(this, "alert('保存成功!');Close('refresh');");
			}
			else
			{
				zb_QY_User = new WXZB.Model.ZB_QY_User();
				zb_QY_User.Id = Guid.NewGuid();
				zb_QY_User.CompanyId = this.CompanyId;
				zb_QY_User.CName = this.txtName.Text.Trim();
				zb_QY_User.Phone = this.txtPhone.Text.Trim();
				zb_QY_User.QQ = this.txtQQ.Text.Trim();
				zb_QY_User.Email = this.txtEmail.Text.Trim();
				zb_QY_User.Sex = this.rbtnlistSex.SelectedValue;
				zb_QY_User.CreateTime = new DateTime?(DateTime.Now);
				zb_QY_User.ColumnId = new int?(base.modelAreaUser.ColumnID);
				zb_QY_User.ColumnPath = base.modelAreaUser.ColumnPath;
				zb_QY_User.UserName = "Q" + base.modelAreaUser.UserName + "0001";
				DataSet model2 = GetRecordByPageOrder.GetModel("ZB_QY_User", "max(UserName)", "UserName like 'q" + base.modelAreaUser.UserName + "%'", null);
				if (model2.Tables[0].Rows.Count > 0 && !string.IsNullOrEmpty(model2.Tables[0].Rows[0][0].ToString()))
				{
					zb_QY_User.UserName = "Q" + (long.Parse(model2.Tables[0].Rows[0][0].ToString().Substring(1)) + 1L).ToString();
					while (!string.IsNullOrEmpty(new YunEdu.BLL.aspnet_Users().GetUserId(zb_QY_User.UserName)))
					{
						zb_QY_User.UserName = "Q" + (long.Parse(zb_QY_User.UserName.Substring(1)) + 1L).ToString();
					}
				}
				MembershipUser membershipUser = Membership.CreateUser(zb_QY_User.UserName, "123456");
				if (membershipUser != null)
				{
					try
					{
						YunEdu.BLL.aspnet_UsersInRoles aspnet_UsersInRoles = new YunEdu.BLL.aspnet_UsersInRoles();
						YunEdu.BLL.aspnet_Roles aspnet_Roles = new YunEdu.BLL.aspnet_Roles();
						YunEdu.Model.aspnet_Roles model3 = aspnet_Roles.GetModel(AdminCommonJC.ApplicationId, "QyUser", 0);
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
							try
							{
								YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(new Guid(membershipUser.ProviderUserKey.ToString()));
								model.ColumnID = model3.ColumnID;
								model.ColumnPath = model3.ColumnPath;
								model.CName = zb_QY_User.CName;
								model.DPassword = DESEncrypt.Encrypt("123456", "t@oZh1#888~");
								if (PageValidate.IsMobilePhone(this.txtPhone.Text.Trim()))
								{
									model.MobilePhone = DESEncrypt.Encrypt(this.txtPhone.Text.Trim());
								}
								if (PageValidate.IsEmail(this.txtEmail.Text.Trim()))
								{
									model.Email = this.txtEmail.Text.Trim();
								}
								new YunEdu.BLL.aspnet_Membership().Update(model);
								zb_QY_User.UserId = model.UserId;
								new WXZB.BLL.ZB_QY_User().Add(zb_QY_User);
							}
							catch
							{
								new YunEdu.BLL.aspnet_Users().Delete(AdminCommonJC.ApplicationName, new Guid(membershipUser.ProviderUserKey.ToString()));
								MessageBox.Show(this, "保存失败！出现错误");
								return;
							}
							MessageBox.ResponseScript(this, "alert('保存成功!');Close('refresh');");
						}
						else
						{
							new YunEdu.BLL.aspnet_Users().Delete(AdminCommonJC.ApplicationName, new Guid(membershipUser.ProviderUserKey.ToString()));
							MessageBox.Show(this, "保存失败！你没有创建【企业维修员】角色");
						}
					}
					catch
					{
						new YunEdu.BLL.aspnet_Users().Delete(AdminCommonJC.ApplicationName, new Guid(membershipUser.ProviderUserKey.ToString()));
					}
				}
				else
				{
					MessageBox.Show(this, "保存失败！创建用户出现错误");
				}
			}
		}

		// Token: 0x040003E1 RID: 993
		private Guid id = Guid.Empty;

		// Token: 0x040003E2 RID: 994
		private WXZB.BLL.ZB_Companiess bllCompany = new WXZB.BLL.ZB_Companiess();

		// Token: 0x040003E3 RID: 995
		private WXZB.Model.ZB_Companiess modelCompany = new WXZB.Model.ZB_Companiess();

		// Token: 0x040003E4 RID: 996
		private Guid CompanyId = Guid.Empty;

		// Token: 0x040003E5 RID: 997
		protected HtmlForm form1;

		// Token: 0x040003E6 RID: 998
		protected TextBox txtName;

		// Token: 0x040003E7 RID: 999
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x040003E8 RID: 1000
		protected RadioButtonList rbtnlistSex;

		// Token: 0x040003E9 RID: 1001
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x040003EA RID: 1002
		protected TextBox txtPhone;

		// Token: 0x040003EB RID: 1003
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x040003EC RID: 1004
		protected TextBox txtQQ;

		// Token: 0x040003ED RID: 1005
		protected TextBox txtEmail;

		// Token: 0x040003EE RID: 1006
		protected Button btnSubimt;
	}
}
