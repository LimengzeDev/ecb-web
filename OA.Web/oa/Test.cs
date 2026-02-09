using System;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Common.DEncrypt;
using OA.Model;

namespace OA.Web.oa
{
	// Token: 0x02000113 RID: 275
	public class Test : Page
	{
		// Token: 0x060006EE RID: 1774 RVA: 0x00079954 File Offset: 0x00077B54
		protected void Page_Load(object sender, EventArgs e)
		{
			bool isPostBack = base.IsPostBack;
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x00079960 File Offset: 0x00077B60
		private void LoadUser()
		{
			for (int i = 0; i < 100; i++)
			{
				Random random = new Random();
				string text = "zs" + random.Next(1000, 9999);
				string text2 = random.Next(100000, 999999).ToString();
				string text3 = "张三" + random.Next(1000, 9999);
				string passwordAnswer = random.Next(100000, 999999).ToString();
				string cardId = "";
				string email = text2 + "@qq.com";
				string roleName = "user";
				if (Membership.GetUser(text) == null)
				{
					MembershipCreateStatus membershipCreateStatus;
					MembershipUser membershipUser = Membership.CreateUser(text, text2, email, text3, passwordAnswer, true, out membershipCreateStatus);
					if (membershipUser != null)
					{
						if (!Roles.IsUserInRole(text, roleName))
						{
							Roles.AddUserToRole(text, roleName);
						}
						this.modeluserinfo = this.blluserinfo.GetModel(new Guid(membershipUser.ProviderUserKey.ToString()));
						if (this.modeluserinfo == null)
						{
							if (!this.blluserinfo.Exists(new Guid(membershipUser.ProviderUserKey.ToString())))
							{
								this.modeluserinfo = new OA.Model.OA_UserInfo();
								this.modeluserinfo.UserID = new Guid(membershipUser.ProviderUserKey.ToString());
								this.modeluserinfo.UserName = text;
								this.modeluserinfo.CnName = text3;
								this.modeluserinfo.UserPwd = DESEncrypt.Encrypt(text2);
								this.modeluserinfo.CardId = cardId;
								this.blluserinfo.Add(this.modeluserinfo);
							}
							MessageBox.Show(this.Page, "添加成功!");
						}
					}
				}
			}
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x00079B1C File Offset: 0x00077D1C
		protected void CreateUserWizard1_CreatedUser(object sender, EventArgs e)
		{
			try
			{
				string msg = "";
				string text = this.CreateUserWizard1.UserName.Trim();
				string password = this.CreateUserWizard1.Password;
				string text2 = "";
				string text3 = "";
				string email = "441525808@qq.com";
				string roleName = "administrator";
				if (Membership.GetUser(text) == null)
				{
					MembershipCreateStatus membershipCreateStatus;
					MembershipUser membershipUser = Membership.CreateUser(text, password, email, text2, text3, true, out membershipCreateStatus);
					if (membershipUser != null)
					{
						if (!Roles.IsUserInRole(text, roleName))
						{
							Roles.AddUserToRole(text, roleName);
						}
						this.modeluserinfo = this.blluserinfo.GetModel(new Guid(membershipUser.ProviderUserKey.ToString()));
						if (this.modeluserinfo == null)
						{
							if (!this.blluserinfo.Exists(new Guid(membershipUser.ProviderUserKey.ToString())))
							{
								this.modeluserinfo = new OA.Model.OA_UserInfo();
								this.modeluserinfo.UserID = new Guid(membershipUser.ProviderUserKey.ToString());
								this.modeluserinfo.UserName = text;
								this.modeluserinfo.CnName = text2;
								this.modeluserinfo.UserPwd = DESEncrypt.Encrypt(password);
								this.modeluserinfo.CardId = text3;
								this.blluserinfo.Add(this.modeluserinfo);
							}
							MessageBox.Show(this.Page, "添加成功!");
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
							msg = "密码提示问题答案的格式设置不正确！";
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
			}
			catch (Exception ex)
			{
				MessageBox.Show(this.Page, "添加失败!" + ex.Message);
			}
		}

		// Token: 0x04000B99 RID: 2969
		private OA.BLL.OA_UserInfo blluserinfo = new OA.BLL.OA_UserInfo();

		// Token: 0x04000B9A RID: 2970
		private OA.Model.OA_UserInfo modeluserinfo = new OA.Model.OA_UserInfo();

		// Token: 0x04000B9B RID: 2971
		protected HtmlForm form1;

		// Token: 0x04000B9C RID: 2972
		protected CreateUserWizard CreateUserWizard1;

		// Token: 0x04000B9D RID: 2973
		protected CreateUserWizardStep CreateUserWizardStep1;

		// Token: 0x04000B9E RID: 2974
		protected CompleteWizardStep CompleteWizardStep1;
	}
}
