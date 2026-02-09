using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000170 RID: 368
	public class JC_SchoolLostFound_show : AdminCommonJC
	{
		// Token: 0x06000A7B RID: 2683 RVA: 0x000E5594 File Offset: 0x000E3794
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
				this.ShowInfo(this._id);
				return;
			}
			throw new Exception("当前用户没有权限!");
		}

		// Token: 0x06000A7C RID: 2684 RVA: 0x000E560C File Offset: 0x000E380C
		private void ShowInfo(Guid id)
		{
			this.modeLostFound = this.bllLostFound.GetModel(id);
			this.modeArea = this.bllArea.GetModel(this.modeLostFound.SchoolColumnID.Value);
			if (this.modeArea != null && this.modeLostFound != null)
			{
				if (this.modeLostFound.FoundStatus != null)
				{
					this.bReceive = (this.modeLostFound.FoundStatus.Value == 1);
				}
				this.lblSchool.Text = this.modeArea.AreaName;
				this.lblLostName.Text = this.modeLostFound.LostName;
				this.lblLostDesc.Text = this.modeLostFound.LostDesc;
				this.lblPickDate.Text = this.modeLostFound.PickDate.Value.ToString("yyyy-MM-dd HH:mm");
				this.lblFinder.Text = this.modeLostFound.Finder;
				this.lblFinderContacts.Text = this.modeLostFound.FinderContacts;
				this.lblPickPlace.Text = this.modeLostFound.PickPlace;
				if (this.modeLostFound.FoundStatus == 1)
				{
					this.lblReceiveDate.Text = ((this.modeLostFound.ReceiveDate == null) ? "" : this.modeLostFound.ReceiveDate.Value.ToString("yyyy-MM-dd HH:mm"));
					this.lblLoser.Text = this.modeLostFound.Loser;
					this.lblLoserContacts.Text = this.modeLostFound.LoserContacts;
				}
			}
		}

		// Token: 0x04001562 RID: 5474
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04001563 RID: 5475
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04001564 RID: 5476
		private YunEdu.BLL.JC_SchoolLostFound bllLostFound = new YunEdu.BLL.JC_SchoolLostFound();

		// Token: 0x04001565 RID: 5477
		private YunEdu.Model.JC_SchoolLostFound modeLostFound = new YunEdu.Model.JC_SchoolLostFound();

		// Token: 0x04001566 RID: 5478
		public bool bReceive;

		// Token: 0x04001567 RID: 5479
		private Guid _id;

		// Token: 0x04001568 RID: 5480
		protected HtmlForm form1;

		// Token: 0x04001569 RID: 5481
		protected Label lblSchool;

		// Token: 0x0400156A RID: 5482
		protected HiddenField hidSchoolId;

		// Token: 0x0400156B RID: 5483
		protected Label lblLostName;

		// Token: 0x0400156C RID: 5484
		protected Label lblPickDate;

		// Token: 0x0400156D RID: 5485
		protected Label lblPickPlace;

		// Token: 0x0400156E RID: 5486
		protected Label lblFinder;

		// Token: 0x0400156F RID: 5487
		protected Label lblFinderContacts;

		// Token: 0x04001570 RID: 5488
		protected Label lblLostDesc;

		// Token: 0x04001571 RID: 5489
		protected Label lblLoser;

		// Token: 0x04001572 RID: 5490
		protected Label lblReceiveDate;

		// Token: 0x04001573 RID: 5491
		protected Label lblLoserContacts;
	}
}
