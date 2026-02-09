using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200016F RID: 367
	public class JC_SchoolLostFound_Receive : AdminCommonJC
	{
		// Token: 0x06000A77 RID: 2679 RVA: 0x000E5200 File Offset: 0x000E3400
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["ID"] != null)
			{
				this._id = new Guid(base.Request.QueryString["ID"]);
			}
			if (base.IsPostBack)
			{
				return;
			}
			if (this._id != Guid.Empty)
			{
				this.btnSubmit.Text = "领取";
				this.ShowInfo(this._id);
				return;
			}
			throw new Exception("当前用户没有权限!");
		}

		// Token: 0x06000A78 RID: 2680 RVA: 0x000E5288 File Offset: 0x000E3488
		private void ShowInfo(Guid id)
		{
			this.modeLostFound = this.bllLostFound.GetModel(id);
			this.modeArea = this.bllArea.GetModel(this.modeLostFound.SchoolColumnID.Value);
			if (this.modeArea != null)
			{
				this.lblSchool.Text = this.modeArea.AreaName;
			}
			this.lblLostName.Text = this.modeLostFound.LostName;
			this.lblLostDesc.Text = this.modeLostFound.LostDesc;
			this.lblPickDate.Text = this.modeLostFound.PickDate.Value.ToString("yyyy-MM-dd HH:mm");
			this.lblFinder.Text = this.modeLostFound.Finder;
			this.lblFinderContacts.Text = this.modeLostFound.FinderContacts;
			this.lblPickPlace.Text = this.modeLostFound.PickPlace;
			if (this.modeLostFound.FoundStatus == 1)
			{
				this.btnSubmit.Text = "修改";
				this.txtReceiveDate.Text = ((this.modeLostFound.ReceiveDate == null) ? "" : this.modeLostFound.ReceiveDate.Value.ToString("yyyy-MM-dd HH:mm"));
				this.txtLoser.Text = this.modeLostFound.Loser;
				this.txtLoserContacts.Text = this.modeLostFound.LoserContacts;
			}
		}

		// Token: 0x06000A79 RID: 2681 RVA: 0x000E5430 File Offset: 0x000E3630
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (this.txtReceiveDate.Text == "")
			{
				this.txtReceiveDate.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
			}
			this.modeLostFound = this.bllLostFound.GetModel(this._id);
			this.modeLostFound.FoundStatus = new int?(1);
			this.modeLostFound.ReceiveDate = new DateTime?(Convert.ToDateTime(this.txtReceiveDate.Text));
			this.modeLostFound.Loser = this.txtLoser.Text;
			this.modeLostFound.LoserContacts = this.txtLoserContacts.Text;
			this.modeLostFound.LastEditDate = new DateTime?(DateTime.Now);
			this.modeLostFound.LastEditBy = new Guid(base.UserId);
			if (this.bllLostFound.Update(this.modeLostFound))
			{
				MessageBox.Show(this, this.btnSubmit.Text + "成功!");
				this.Page.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg1", "<script>Reload();</script>");
			}
		}

		// Token: 0x0400154E RID: 5454
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400154F RID: 5455
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04001550 RID: 5456
		private YunEdu.BLL.JC_SchoolLostFound bllLostFound = new YunEdu.BLL.JC_SchoolLostFound();

		// Token: 0x04001551 RID: 5457
		private YunEdu.Model.JC_SchoolLostFound modeLostFound = new YunEdu.Model.JC_SchoolLostFound();

		// Token: 0x04001552 RID: 5458
		private Guid _id;

		// Token: 0x04001553 RID: 5459
		protected HtmlForm form1;

		// Token: 0x04001554 RID: 5460
		protected Label lblSchool;

		// Token: 0x04001555 RID: 5461
		protected HiddenField hidSchoolId;

		// Token: 0x04001556 RID: 5462
		protected Label lblLostName;

		// Token: 0x04001557 RID: 5463
		protected Label lblPickDate;

		// Token: 0x04001558 RID: 5464
		protected Label lblPickPlace;

		// Token: 0x04001559 RID: 5465
		protected Label lblFinder;

		// Token: 0x0400155A RID: 5466
		protected Label lblFinderContacts;

		// Token: 0x0400155B RID: 5467
		protected Label lblLostDesc;

		// Token: 0x0400155C RID: 5468
		protected TextBox txtLoser;

		// Token: 0x0400155D RID: 5469
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x0400155E RID: 5470
		protected TextBox txtReceiveDate;

		// Token: 0x0400155F RID: 5471
		protected TextBox txtLoserContacts;

		// Token: 0x04001560 RID: 5472
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x04001561 RID: 5473
		protected Button btnSubmit;
	}
}
