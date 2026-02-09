using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Model;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.Office
{
	// Token: 0x02000090 RID: 144
	public class Office_Personnel_show : AdminCommonJC
	{
		// Token: 0x06000317 RID: 791 RVA: 0x0003E250 File Offset: 0x0003C450
		protected void Page_Load(object sender, EventArgs e)
		{
			string text = base.Request.QueryString["id"];
			if (!base.IsPostBack && text != null && text != "")
			{
				Guid userID = new Guid(base.Request.QueryString["id"]);
				this.ShowInfo(userID);
			}
		}

		// Token: 0x06000318 RID: 792 RVA: 0x0003E2B0 File Offset: 0x0003C4B0
		private void ShowInfo(Guid UserID)
		{
			this.modelUserinfo = this.bllUserinfo.GetModel(UserID);
			this.txtUserName.Text = this.modelUserinfo.UserName;
			this.txtCnName.Text = this.modelUserinfo.CnName;
			this.txtShowName.Text = this.modelUserinfo.ShowName;
			this.txtUserFace.Src = this.modelUserinfo.UserFace;
			this.txtQQ.Text = this.modelUserinfo.QQ;
			this.txtMsn.Text = this.modelUserinfo.Msn;
			this.txtEmail.Text = this.modelUserinfo.Email;
			this.txtCardId.Text = this.modelUserinfo.CardId;
			this.txtSex.Text = this.modelUserinfo.Sex;
			this.txtBirthday.Text = this.modelUserinfo.Birthday.ToString();
			this.txtAddress.Text = this.modelUserinfo.Address;
			this.txtZipCode.Text = this.modelUserinfo.ZipCode;
			this.txtPhone.Text = this.modelUserinfo.Phone.ToString();
			this.txtMobilePhone.Text = this.modelUserinfo.MobilePhone;
			this.txtUserNote.Text = this.modelUserinfo.UserNote;
			this.txtServiceScore.Text = this.modelUserinfo.ServiceScore.ToString();
			if (this.modelUserinfo.IsPass)
			{
				this.txtIsPass.Text = "审核通过";
			}
			else
			{
				this.txtIsPass.Text = "未审核";
			}
			if (this.modelUserinfo.isWork)
			{
				this.txtisWork.Text = "在职";
			}
			else
			{
				this.txtisWork.Text = "离职";
			}
			this.txtWorkingTime.Text = this.modelUserinfo.WorkingTime.ToString();
			this.txtGraduateSchool.Text = this.modelUserinfo.GraduateSchool;
			this.txtGraduateTime.Text = this.modelUserinfo.GraduateTime.ToString();
			this.txtMajorName.Text = this.modelUserinfo.MajorName;
		}

		// Token: 0x0400072A RID: 1834
		private OA.BLL.OA_UserInfo bllUserinfo = new OA.BLL.OA_UserInfo();

		// Token: 0x0400072B RID: 1835
		private OA.Model.OA_UserInfo modelUserinfo = new OA.Model.OA_UserInfo();

		// Token: 0x0400072C RID: 1836
		protected HtmlForm form1;

		// Token: 0x0400072D RID: 1837
		protected Label txtCnName;

		// Token: 0x0400072E RID: 1838
		protected Label txtShowName;

		// Token: 0x0400072F RID: 1839
		protected Label txtQQ;

		// Token: 0x04000730 RID: 1840
		protected HtmlImage txtUserFace;

		// Token: 0x04000731 RID: 1841
		protected Label txtSex;

		// Token: 0x04000732 RID: 1842
		protected Label txtBirthday;

		// Token: 0x04000733 RID: 1843
		protected Label txtMsn;

		// Token: 0x04000734 RID: 1844
		protected Label txtUserName;

		// Token: 0x04000735 RID: 1845
		protected Label txtEmail;

		// Token: 0x04000736 RID: 1846
		protected Label txtCardId;

		// Token: 0x04000737 RID: 1847
		protected Label txtMobilePhone;

		// Token: 0x04000738 RID: 1848
		protected Label txtPhone;

		// Token: 0x04000739 RID: 1849
		protected Label txtZipCode;

		// Token: 0x0400073A RID: 1850
		protected Label Label9;

		// Token: 0x0400073B RID: 1851
		protected Label txtisWork;

		// Token: 0x0400073C RID: 1852
		protected Label txtUserNote;

		// Token: 0x0400073D RID: 1853
		protected Label txtAddress;

		// Token: 0x0400073E RID: 1854
		protected Label txtGraduateSchool;

		// Token: 0x0400073F RID: 1855
		protected Label txtMajorName;

		// Token: 0x04000740 RID: 1856
		protected Label txtGraduateTime;

		// Token: 0x04000741 RID: 1857
		protected Label txtServiceScore;

		// Token: 0x04000742 RID: 1858
		protected Label txtIsPass;

		// Token: 0x04000743 RID: 1859
		protected Label txtWorkingTime;
	}
}
