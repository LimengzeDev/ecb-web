using System;
using System.Data;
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
	// Token: 0x02000047 RID: 71
	public class WX_QY_Info_edit : AdminCommonJC
	{
		// Token: 0x060001A3 RID: 419 RVA: 0x0001CC0C File Offset: 0x0001AE0C
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				int.TryParse(base.Request.QueryString["id"], out this.id);
			}
			if (!base.IsPostBack)
			{
				this.Show();
			}
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x0001CC74 File Offset: 0x0001AE74
		private void Show()
		{
			WXZB.Model.ZB_QY_Info model = new WXZB.BLL.ZB_QY_Info().GetModel(this.id);
			if (model != null)
			{
				this.txtName.Text = model.CompanyName;
				this.txtPhone.Text = model.CompanyPhone;
				this.txtIntro.Text = model.CompanyIntro;
				this.txtAddress.Text = model.CompanyAddress;
				this.txtType.Text = model.CompanyType;
				this.txtManager.Text = model.CompanyManager;
			}
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x0001CD0C File Offset: 0x0001AF0C
		protected void btnSubimt_Click(object sender, EventArgs e)
		{
			WXZB.Model.ZB_QY_Info zb_QY_Info = new WXZB.BLL.ZB_QY_Info().GetModel(this.id);
			if (zb_QY_Info != null)
			{
				zb_QY_Info.CompanyName = this.txtName.Text.Trim();
				zb_QY_Info.CompanyPhone = this.txtPhone.Text.Trim();
				zb_QY_Info.CompanyIntro = this.txtIntro.Text;
				zb_QY_Info.CompanyAddress = this.txtAddress.Text.Trim();
				zb_QY_Info.CompanyType = this.txtType.Text.Trim();
				zb_QY_Info.CompanyManager = this.txtManager.Text.Trim();
				new WXZB.BLL.ZB_QY_Info().Update(zb_QY_Info);
				YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(zb_QY_Info.UserId);
				if (PageValidate.IsMobilePhone(zb_QY_Info.CompanyPhone))
				{
					model.MobilePhone = DESEncrypt.Encrypt(zb_QY_Info.CompanyPhone);
				}
				new YunEdu.BLL.aspnet_Membership().Update(model);
				MessageBox.ResponseScript(this, "alert('保存成功!');Close('refresh');");
			}
			else
			{
				zb_QY_Info = new WXZB.Model.ZB_QY_Info();
				zb_QY_Info.CompanyName = this.txtName.Text;
				zb_QY_Info.CompanyPhone = this.txtPhone.Text;
				zb_QY_Info.CompanyIntro = this.txtIntro.Text;
				zb_QY_Info.CompanyAddress = this.txtAddress.Text;
				zb_QY_Info.CompanyType = this.txtType.Text;
				zb_QY_Info.CompanyManager = this.txtManager.Text;
				zb_QY_Info.SetupTime = new DateTime?(DateTime.Now);
				zb_QY_Info.ColumnId = new int?(base.modelAreaUser.ColumnID);
				zb_QY_Info.ColumnPath = base.modelAreaUser.ColumnPath;
				zb_QY_Info.UserName = "Q" + base.modelAreaUser.UserName + "0001";
				DataSet model2 = GetRecordByPageOrder.GetModel("ZB_QY_Info", "max(UserName)", "UserName like 'q" + base.modelAreaUser.UserName + "%'", null);
				if (model2.Tables[0].Rows.Count > 0 && !string.IsNullOrEmpty(model2.Tables[0].Rows[0][0].ToString()))
				{
					zb_QY_Info.UserName = "Q" + (long.Parse(model2.Tables[0].Rows[0][0].ToString().Substring(1)) + 1L).ToString();
					while (!string.IsNullOrEmpty(new YunEdu.BLL.aspnet_Users().GetUserId(zb_QY_Info.UserName)))
					{
						zb_QY_Info.UserName = "Q" + (long.Parse(zb_QY_Info.UserName.Substring(1)) + 1L).ToString();
					}
				}
				MembershipUser membershipUser = Membership.CreateUser(zb_QY_Info.UserName, "123456");
				if (membershipUser != null)
				{
					zb_QY_Info.UserId = new Guid(membershipUser.ProviderUserKey.ToString());
					try
					{
						YunEdu.BLL.aspnet_UsersInRoles aspnet_UsersInRoles = new YunEdu.BLL.aspnet_UsersInRoles();
						YunEdu.BLL.aspnet_Roles aspnet_Roles = new YunEdu.BLL.aspnet_Roles();
						YunEdu.Model.aspnet_Roles model3 = aspnet_Roles.GetModel(AdminCommonJC.ApplicationId, "QyAdmin", 0);
						if (model3 != null)
						{
							aspnet_UsersInRoles.Add(new YunEdu.Model.aspnet_UsersInRoles
							{
								RoleId = model3.RoleId,
								UserId = zb_QY_Info.UserId,
								ColumnID = model3.ColumnID,
								ColumnDepth = model3.ColumnDepth,
								ColumnPath = model3.ColumnPath
							});
							try
							{
								YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(zb_QY_Info.UserId);
								model.ColumnID = model3.ColumnID;
								model.ColumnPath = model3.ColumnPath;
								model.DPassword = DESEncrypt.Encrypt("123456", "t@oZh1#888~");
								model.CName = zb_QY_Info.CompanyName;
								if (PageValidate.IsMobilePhone(this.txtPhone.Text.Trim()))
								{
									model.MobilePhone = DESEncrypt.Encrypt(this.txtPhone.Text.Trim());
								}
								new YunEdu.BLL.aspnet_Membership().Update(model);
								new WXZB.BLL.ZB_QY_Info().Add(zb_QY_Info);
							}
							catch
							{
								new YunEdu.BLL.aspnet_Users().Delete(AdminCommonJC.ApplicationName, zb_QY_Info.UserId);
								MessageBox.Show(this, "保存失败！出现错误");
								return;
							}
							MessageBox.ResponseScript(this, "alert('保存成功!');Close('refresh');");
						}
						else
						{
							new YunEdu.BLL.aspnet_Users().Delete(AdminCommonJC.ApplicationName, zb_QY_Info.UserId);
							MessageBox.Show(this, "保存失败！你没有创建【企业管理员】角色");
						}
					}
					catch
					{
						new YunEdu.BLL.aspnet_Users().Delete(AdminCommonJC.ApplicationName, zb_QY_Info.UserId);
					}
				}
				else
				{
					MessageBox.Show(this, "保存失败！创建用户出现错误");
				}
			}
		}

		// Token: 0x040003C9 RID: 969
		private int id = 0;

		// Token: 0x040003CA RID: 970
		protected HtmlForm form1;

		// Token: 0x040003CB RID: 971
		protected TextBox txtName;

		// Token: 0x040003CC RID: 972
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x040003CD RID: 973
		protected TextBox txtManager;

		// Token: 0x040003CE RID: 974
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x040003CF RID: 975
		protected TextBox txtType;

		// Token: 0x040003D0 RID: 976
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x040003D1 RID: 977
		protected TextBox txtPhone;

		// Token: 0x040003D2 RID: 978
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x040003D3 RID: 979
		protected TextBox txtAddress;

		// Token: 0x040003D4 RID: 980
		protected TextBox txtIntro;

		// Token: 0x040003D5 RID: 981
		protected Button btnSubimt;
	}
}
