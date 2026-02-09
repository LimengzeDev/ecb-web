using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Model;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.Office
{
	// Token: 0x0200009C RID: 156
	public class Office_WorkSetting : AdminCommonJC
	{
		// Token: 0x06000341 RID: 833 RVA: 0x000405D4 File Offset: 0x0003E7D4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.DefaultDataBound();
			}
		}

		// Token: 0x06000342 RID: 834 RVA: 0x000405E4 File Offset: 0x0003E7E4
		private void DefaultDataBound()
		{
			this.modelset = this.bllset.GetModel(this.bllset.GetSetID(base.modelAreaUser.ColumnPath));
			if (this.modelset != null)
			{
				this.hfWorkDate.Value = this.modelset.WorkDate;
				this.txtBeginTime.Value = this.modelset.WorkBeginTime;
				this.txtEndTime.Value = this.modelset.WorkEndTime;
				this.txtStartTime.Value = this.modelset.StartDate.Value.ToShortDateString();
				this.DropDownList1.SelectedValue = this.modelset.Season;
			}
		}

		// Token: 0x06000343 RID: 835 RVA: 0x000406A0 File Offset: 0x0003E8A0
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			string text = "edit";
			this.modelset = this.bllset.GetModel(this.bllset.GetSetID(base.modelAreaUser.ColumnPath));
			if (this.modelset == null)
			{
				this.modelset = new OA.Model.OA_WorkCheckSetting();
				text = "add";
			}
			this.modelset.WorkDate = this.hfWorkDate.Value;
			this.modelset.WorkBeginTime = this.txtBeginTime.Value;
			this.modelset.WorkEndTime = this.txtEndTime.Value;
			this.modelset.StartDate = new DateTime?(DateTime.Parse(this.txtStartTime.Value));
			this.modelset.CreateTime = new DateTime?(DateTime.Now);
			this.modelset.CreateUser = new Guid(base.UserId);
			this.modelset.Season = this.DropDownList1.SelectedValue;
			this.modelUserinfo = this.bllUserinfo.GetModel(new Guid(base.UserId));
			this.modelset.AreaId = new int?(base.modelAreaUser.ColumnID);
			this.modelset.AreaPath = base.modelAreaUser.ColumnPath;
			if (text.Equals("add"))
			{
				this.bllset.Add(this.modelset);
				return;
			}
			this.bllset.Update(this.modelset);
		}

		// Token: 0x040007C9 RID: 1993
		private OA.BLL.OA_WorkCheckSetting bllset = new OA.BLL.OA_WorkCheckSetting();

		// Token: 0x040007CA RID: 1994
		private OA.Model.OA_WorkCheckSetting modelset = new OA.Model.OA_WorkCheckSetting();

		// Token: 0x040007CB RID: 1995
		private OA.BLL.OA_UserInfo bllUserinfo = new OA.BLL.OA_UserInfo();

		// Token: 0x040007CC RID: 1996
		private OA.Model.OA_UserInfo modelUserinfo = new OA.Model.OA_UserInfo();

		// Token: 0x040007CD RID: 1997
		protected HtmlForm form1;

		// Token: 0x040007CE RID: 1998
		protected Literal Literal1;

		// Token: 0x040007CF RID: 1999
		protected HiddenField hfWorkDate;

		// Token: 0x040007D0 RID: 2000
		protected DropDownList DropDownList1;

		// Token: 0x040007D1 RID: 2001
		protected HtmlInputText txtBeginTime;

		// Token: 0x040007D2 RID: 2002
		protected HtmlInputText txtEndTime;

		// Token: 0x040007D3 RID: 2003
		protected HtmlInputText txtStartTime;

		// Token: 0x040007D4 RID: 2004
		protected Button btnSubmit;
	}
}
