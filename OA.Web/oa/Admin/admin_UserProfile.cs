using System;
using System.Web.Security;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Model;
using YunEdu.Authority;

namespace OA.Web.oa.Admin
{
	// Token: 0x0200001E RID: 30
	public class admin_UserProfile : AdminCommonJC
	{
		// Token: 0x060000D4 RID: 212 RVA: 0x00017766 File Offset: 0x00015966
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.GetUserInfomation();
			}
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00017778 File Offset: 0x00015978
		private void GetUserInfomation()
		{
			Membership.GetUser(base.UserName);
			this.modelUserinfo = this.bllUserinfo.GetModel(new Guid(base.UserId));
			if (this.modelUserinfo != null)
			{
				this.ltName.Text = this.modelUserinfo.CnName + "的个人信息";
				this.txtUserName.Value = this.modelUserinfo.UserName;
				this.txtCnName.Value = this.modelUserinfo.CnName;
				this.txtShowName.Value = this.modelUserinfo.ShowName;
				this.txtFace.Src = this.modelUserinfo.UserFace;
				this.txtQQ.Value = this.modelUserinfo.QQ;
				this.txtMsn.Value = this.modelUserinfo.Msn;
				this.txtEmail.Value = this.modelUserinfo.Email;
				this.txtCardId.Value = this.modelUserinfo.CardId;
				this.txtSex.Value = this.modelUserinfo.Sex;
				this.txtBirthday.Value = this.modelUserinfo.Birthday.ToString();
				this.txtAddress.Value = this.modelUserinfo.Address;
				this.txtZipCode.Value = this.modelUserinfo.ZipCode;
				this.txtPhone.Value = this.modelUserinfo.Phone.ToString();
				this.txtMobilePhone.Value = this.modelUserinfo.MobilePhone;
				this.txtCardPicture.Value = this.modelUserinfo.CardPicture;
				this.chkisWork.Checked = this.modelUserinfo.isWork;
				this.txtWorkingTime.Value = this.modelUserinfo.WorkingTime.ToString();
				this.txtGraduateSchool.Value = this.modelUserinfo.GraduateSchool;
				this.txtGraduateTime.Value = this.modelUserinfo.GraduateTime.ToString();
				this.txtMajorName.Value = this.modelUserinfo.MajorName;
			}
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x000179C0 File Offset: 0x00015BC0
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			bool @checked = this.chkisWork.Checked;
			try
			{
				this.modelUserinfo = this.bllUserinfo.GetModel(new Guid(base.UserId));
				if (this.modelUserinfo != null)
				{
					int recordCount = this.bllUserinfo.GetRecordCount(string.Concat(new object[]
					{
						"ShowName='",
						this.txtShowName.Value,
						"' and UserID <> '",
						this.modelUserinfo.UserID,
						"'"
					}));
					if (recordCount > 100)
					{
						MessageBox.Show(this, "该昵称已存在");
					}
					else
					{
						this.modelUserinfo.UserName = this.txtUserName.Value;
						this.modelUserinfo.CnName = this.txtCnName.Value;
						this.modelUserinfo.ShowName = this.txtShowName.Value;
						this.modelUserinfo.UserFace = this.txtUserFace.Value;
						this.modelUserinfo.QQ = this.txtQQ.Value;
						this.modelUserinfo.Msn = this.txtMsn.Value;
						this.modelUserinfo.Email = this.txtEmail.Value;
						this.modelUserinfo.CardId = this.txtCardId.Value;
						this.modelUserinfo.Sex = this.txtSex.Value;
						this.modelUserinfo.Birthday = new DateTime?(DateTime.Parse(this.txtBirthday.Value));
						this.modelUserinfo.Address = this.txtAddress.Value;
						this.modelUserinfo.ZipCode = this.txtZipCode.Value;
						this.modelUserinfo.Phone = this.txtPhone.Value;
						this.modelUserinfo.MobilePhone = this.txtMobilePhone.Value;
						this.modelUserinfo.CardPicture = this.txtCardPicture.Value;
						this.modelUserinfo.isWork = @checked;
						this.modelUserinfo.WorkingTime = new DateTime?(DateTime.Parse(this.txtWorkingTime.Value));
						this.modelUserinfo.GraduateSchool = this.txtGraduateSchool.Value;
						this.modelUserinfo.GraduateTime = new DateTime?(DateTime.Parse(this.txtGraduateTime.Value));
						this.modelUserinfo.MajorName = this.txtMajorName.Value;
						this.modelUserinfo.CreateTime = new DateTime?(DateTime.Now);
						if (!string.IsNullOrEmpty(this.txtBirthday.Value))
						{
							this.modelUserinfo.Birthday = new DateTime?(DateTime.Parse(this.txtBirthday.Value));
						}
						this.bllUserinfo.Update(this.modelUserinfo);
						MessageBox.ShowAndRedirect(this, "修改个人资料成功！", "admin_UserProfile.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
					}
				}
			}
			catch (Exception)
			{
				base.Response.Redirect("~/error/error.aspx", true);
			}
		}

		// Token: 0x040000A5 RID: 165
		private OA.BLL.OA_UserInfo bllUserinfo = new OA.BLL.OA_UserInfo();

		// Token: 0x040000A6 RID: 166
		private OA.Model.OA_UserInfo modelUserinfo = new OA.Model.OA_UserInfo();

		// Token: 0x040000A7 RID: 167
		protected HtmlForm form1;

		// Token: 0x040000A8 RID: 168
		protected Literal ltName;

		// Token: 0x040000A9 RID: 169
		protected HtmlInputText txtUserName;

		// Token: 0x040000AA RID: 170
		protected HtmlInputText txtCnName;

		// Token: 0x040000AB RID: 171
		protected HtmlInputText txtShowName;

		// Token: 0x040000AC RID: 172
		protected HtmlImage txtFace;

		// Token: 0x040000AD RID: 173
		protected HtmlInputText txtUserFace;

		// Token: 0x040000AE RID: 174
		protected HtmlInputText txtQQ;

		// Token: 0x040000AF RID: 175
		protected HtmlInputText txtMsn;

		// Token: 0x040000B0 RID: 176
		protected HtmlInputText txtEmail;

		// Token: 0x040000B1 RID: 177
		protected HtmlInputText txtCardId;

		// Token: 0x040000B2 RID: 178
		protected HtmlInputText txtSex;

		// Token: 0x040000B3 RID: 179
		protected HtmlInputText txtBirthday;

		// Token: 0x040000B4 RID: 180
		protected HtmlInputText txtAddress;

		// Token: 0x040000B5 RID: 181
		protected HtmlInputText txtZipCode;

		// Token: 0x040000B6 RID: 182
		protected HtmlInputText txtPhone;

		// Token: 0x040000B7 RID: 183
		protected HtmlInputText txtMobilePhone;

		// Token: 0x040000B8 RID: 184
		protected HtmlInputText txtCardPicture;

		// Token: 0x040000B9 RID: 185
		protected CheckBox chkisWork;

		// Token: 0x040000BA RID: 186
		protected HtmlInputText txtWorkingTime;

		// Token: 0x040000BB RID: 187
		protected HtmlInputText txtGraduateSchool;

		// Token: 0x040000BC RID: 188
		protected HtmlInputText txtGraduateTime;

		// Token: 0x040000BD RID: 189
		protected HtmlInputText txtMajorName;

		// Token: 0x040000BE RID: 190
		protected Button btnSubmit;
	}
}
