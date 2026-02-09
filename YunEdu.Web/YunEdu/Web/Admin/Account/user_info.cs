using System;
using System.IO;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.Account
{
	// Token: 0x0200001E RID: 30
	public class user_info : AdminCommonJC
	{
		// Token: 0x06000098 RID: 152 RVA: 0x00008130 File Offset: 0x00006330
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
				YunEdu.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(base.UserId));
				if (model != null)
				{
					string imageUrl = "/admin/images/photo_default.png";
					if (!string.IsNullOrWhiteSpace(model.Photo) && File.Exists(base.Server.MapPath(model.Photo)))
					{
						imageUrl = model.Photo;
					}
					this.imgPhoto.ImageUrl = imageUrl;
					this.lblAccount.Text = DESEncrypt.Decrypt(base.Request.Cookies["UserName"].Value);
					this.lblCName.Text = model.CName;
					this.lblRoleName.Text = DESEncrypt.Decrypt(base.Request.Cookies["RolesDescription"].Value);
					this.lblLastLoginTime.Text = model.LastLoginDate.AddHours(8.0).ToString();
					this.lblTeacherNo.Text = model.TeacherNo;
					this.lblStudentCode.Text = model.StudentCode;
				}
				if (base.RoleLevel.Contains(7.ToString()))
				{
					this.ltl_StudentCode.Visible = true;
				}
				if (base.RoleLevel.Contains(6.ToString()) || base.RoleLevel.Contains(4.ToString()))
				{
					this.ltl_TeacherNo.Visible = true;
				}
			}
		}

		// Token: 0x0400019C RID: 412
		protected HtmlForm form1;

		// Token: 0x0400019D RID: 413
		protected Image imgPhoto;

		// Token: 0x0400019E RID: 414
		protected Label lblAccount;

		// Token: 0x0400019F RID: 415
		protected Label lblCName;

		// Token: 0x040001A0 RID: 416
		protected Label lblRoleName;

		// Token: 0x040001A1 RID: 417
		protected Label lblLastLoginTime;

		// Token: 0x040001A2 RID: 418
		protected HtmlGenericControl ltl_TeacherNo;

		// Token: 0x040001A3 RID: 419
		protected Label lblTeacherNo;

		// Token: 0x040001A4 RID: 420
		protected HtmlGenericControl ltl_StudentCode;

		// Token: 0x040001A5 RID: 421
		protected Label lblStudentCode;
	}
}
