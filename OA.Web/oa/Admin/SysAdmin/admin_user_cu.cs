using System;
using System.Linq;
using System.Web.Security;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Common.DEncrypt;
using OA.Model;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.SysAdmin
{
	// Token: 0x020000A8 RID: 168
	public class admin_user_cu : AdminCommonJC
	{
		// Token: 0x0600036F RID: 879 RVA: 0x00041984 File Offset: 0x0003FB84
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.dropRoleView.DataSource = this.bllrole.GetList("RoleLevel<=" + base.RoleLevel);
				this.dropRoleView.DataTextField = "Description";
				this.dropRoleView.DataValueField = "RoleName";
				this.dropRoleView.DataBind();
				if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
				{
					this.DefaultDataBound(base.Request.QueryString["id"]);
				}
			}
		}

		// Token: 0x06000370 RID: 880 RVA: 0x00041A24 File Offset: 0x0003FC24
		private void DefaultDataBound(string id)
		{
			this.modelUserInfo = this.bllUserInfo.GetModel(new Guid(id));
			if (this.modelUserInfo != null)
			{
				if (this.modelUserInfo.ShowName.ToLower().Equals("admin"))
				{
					MessageBox.ShowAndRedirect(this, "管理员无法被修改", "/oa/Admin/SysAdmin/admin_user.aspx");
				}
				this.txtUserName.Value = this.modelUserInfo.UserName;
				this.txtUserName.Attributes["readonly"] = "readonly";
				this.txtRealName.Value = this.modelUserInfo.ShowName;
				this.txtEmail.Value = this.modelUserInfo.Email;
				this.dropRoleView.Value = Roles.GetRolesForUser(this.modelUserInfo.UserName)[0];
				this.lipwd.Visible = false;
				this.btnEdit.Visible = true;
				this.btnAdd.Visible = false;
			}
		}

		// Token: 0x06000371 RID: 881 RVA: 0x00041B1C File Offset: 0x0003FD1C
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			try
			{
				string msg = "";
				string text = this.txtUserName.Value.Trim();
				string text2 = this.txtPassWord.Value.Trim();
				string text3 = this.txtRealName.Value.Trim();
				string email = this.txtEmail.Value.Trim();
				string roleName = this.dropRoleView.Value.Trim();
				if (Membership.GetUser(text) == null)
				{
					MembershipCreateStatus membershipCreateStatus;
					MembershipUser membershipUser = Membership.CreateUser(text, text2, email, "你的真实姓名", text3, true, out membershipCreateStatus);
					if (membershipUser != null)
					{
						if (!Roles.IsUserInRole(text, roleName))
						{
							Roles.AddUserToRole(text, roleName);
						}
						this.modelUserInfo = this.bllUserInfo.GetModel(new Guid(membershipUser.ProviderUserKey.ToString()));
						if (this.modelUserInfo == null)
						{
							if (!this.bllUserInfo.Exists(new Guid(membershipUser.ProviderUserKey.ToString())))
							{
								this.modelUserInfo = new OA.Model.OA_UserInfo();
								this.modelUserInfo.UserID = new Guid(membershipUser.ProviderUserKey.ToString());
								this.modelUserInfo.UserName = text;
								this.modelUserInfo.ShowName = text3;
								this.modelUserInfo.CnName = text3;
								this.modelUserInfo.UserPwd = DESEncrypt.Encrypt(text2);
								this.modelUserInfo.AlipayPwd = text2;
								this.modelUserInfo.CardId = "";
								this.modelUserInfo.Email = email;
								this.modelUserInfo.ColumnId = new int?(base.modelAreaUser.ColumnID);
								this.modelUserInfo.ColumnPath = base.modelAreaUser.ColumnPath;
								this.bllUserInfo.Add(this.modelUserInfo);
							}
							MessageBox.ShowAndRedirect(this.Page, "添加成功!", "admin_user.aspx");
						}
					}
					else
					{
						switch (membershipCreateStatus)
						{
						case MembershipCreateStatus.InvalidUserName:
							msg = "未找到用户名！";
							break;
						case MembershipCreateStatus.InvalidPassword:
							msg = "密码格式不正确！";
							break;
						case MembershipCreateStatus.InvalidQuestion:
							msg = "密码提示问题格式不正确！";
							break;
						case MembershipCreateStatus.InvalidAnswer:
							msg = "真实姓名格式设置不正确！";
							break;
						case MembershipCreateStatus.InvalidEmail:
							msg = "电子邮件格式不正确！";
							break;
						case MembershipCreateStatus.DuplicateUserName:
							msg = "用户名已存在！";
							break;
						case MembershipCreateStatus.DuplicateEmail:
							msg = "电子邮件已存在！";
							break;
						case MembershipCreateStatus.InvalidProviderUserKey:
							msg = "用户ID无效！";
							break;
						case MembershipCreateStatus.DuplicateProviderUserKey:
							msg = "用户ID已存在！";
							break;
						case MembershipCreateStatus.ProviderError:
							msg = "其他错误！";
							break;
						}
						MessageBox.Show(this, msg);
					}
				}
				else
				{
					MessageBox.Show(this, "用户名 " + text + " 已存在.");
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(this.Page, "添加失败!" + ex.Message);
			}
		}

		// Token: 0x06000372 RID: 882 RVA: 0x00041DD8 File Offset: 0x0003FFD8
		protected void btnEdit_Click(object sender, EventArgs e)
		{
			try
			{
				string username = this.txtUserName.Value.Trim();
				string text = this.txtRealName.Value.Trim();
				string text2 = this.txtEmail.Value.Trim();
				string roleName = this.dropRoleView.Value.Trim();
				MembershipUser user = Membership.GetUser(username);
				if (user != null)
				{
					this.modelUserInfo = this.bllUserInfo.GetModel(new Guid(user.ProviderUserKey.ToString()));
					if (this.modelUserInfo != null)
					{
						if (text2 != this.modelUserInfo.Email)
						{
							user.Email = text2;
							Membership.UpdateUser(user);
						}
						this.modelUserInfo.ShowName = text;
						this.modelUserInfo.CnName = text;
						this.modelUserInfo.Email = text2;
						this.bllUserInfo.Update(this.modelUserInfo);
						if (base.RoleLevel.Contains(4.ToString()))
						{
							Roles.RemoveUserFromRoles(username, Roles.GetRolesForUser(username));
							Roles.AddUserToRole(username, roleName);
						}
					}
				}
				MessageBox.ShowAndRedirect(this, "操作成功！", "/oa/Admin/SysAdmin/admin_user.aspx");
			}
			catch (Exception ex)
			{
				MessageBox.Show(this.Page, "修改失败!" + ex.Message);
			}
		}

		// Token: 0x0400081B RID: 2075
		private OA.BLL.OA_UserInfo bllUserInfo = new OA.BLL.OA_UserInfo();

		// Token: 0x0400081C RID: 2076
		private OA.Model.OA_UserInfo modelUserInfo = new OA.Model.OA_UserInfo();

		// Token: 0x0400081D RID: 2077
		private OA.BLL.aspnet_Roles bllrole = new OA.BLL.aspnet_Roles();

		// Token: 0x0400081E RID: 2078
		private OA.Model.aspnet_Roles modelrole = new OA.Model.aspnet_Roles();

		// Token: 0x0400081F RID: 2079
		protected HtmlForm form1;

		// Token: 0x04000820 RID: 2080
		protected HtmlInputText txtUserName;

		// Token: 0x04000821 RID: 2081
		protected HtmlGenericControl lipwd;

		// Token: 0x04000822 RID: 2082
		protected HtmlInputText txtPassWord;

		// Token: 0x04000823 RID: 2083
		protected HtmlInputText txtRealName;

		// Token: 0x04000824 RID: 2084
		protected HtmlInputText txtEmail;

		// Token: 0x04000825 RID: 2085
		protected HtmlSelect dropRoleView;

		// Token: 0x04000826 RID: 2086
		protected Button btnAdd;

		// Token: 0x04000827 RID: 2087
		protected Button btnEdit;
	}
}
