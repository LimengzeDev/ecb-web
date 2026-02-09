using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XWRZ.BLL;
using XWRZ.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace XWRZ.Web.xwrz
{
	// Token: 0x02000003 RID: 3
	public class DutyRecords_edit : Page
	{
		// Token: 0x06000005 RID: 5 RVA: 0x00002214 File Offset: 0x00000414
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.User.Identity.IsAuthenticated)
			{
				if (!string.IsNullOrEmpty(base.Request.QueryString["classid"]))
				{
					Guid.TryParse(base.Request.QueryString["classid"], out this.classId);
				}
				if (!string.IsNullOrEmpty(base.Request.QueryString["itemId"]))
				{
					int.TryParse(base.Request.QueryString["itemId"], out this.itemId);
				}
				if (!string.IsNullOrEmpty(base.Request.QueryString["week"]))
				{
					int.TryParse(base.Request.QueryString["week"], out this.week);
				}
				if (!string.IsNullOrEmpty(base.Request.QueryString["duty"]))
				{
					int.TryParse(base.Request.QueryString["duty"], out this.duty_info_Id);
				}
				this.modelDutyInfo = new XWRZ.BLL.xwrz_duty_info().GetModel(this.duty_info_Id);
				if (!base.IsPostBack)
				{
					this.Show();
				}
			}
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002350 File Offset: 0x00000550
		private void Show()
		{
			XWRZ.Model.xwrz_items model = new XWRZ.BLL.xwrz_items().GetModel(this.itemId);
			if (model != null)
			{
				this.RangeValidator1.MaximumValue = model.MaxScore.ToString();
				this.RangeValidator1.ErrorMessage = string.Concat(new object[]
				{
					"满分",
					model.MaxScore,
					",得分必须0到",
					model.MaxScore,
					"之间"
				});
			}
			if (this.classId == Guid.Empty || this.week == 0 || (model == null && !this.isDuty()))
			{
				this.btnSubimt.Visible = false;
			}
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002408 File Offset: 0x00000608
		private bool isDuty()
		{
			return this.modelDutyInfo != null && this.modelDutyInfo.StartTime <= DateTime.Now && this.modelDutyInfo.EndTime >= DateTime.Now && new XWRZ.BLL.xwrz_duty_member().GetRecordCount(string.Concat(new object[]
			{
				"UserId='",
				this._ac.UserId,
				"'AND dutyId=",
				this.modelDutyInfo.Id
			})) > 0;
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000024D1 File Offset: 0x000006D1
		protected void btnSubimt_Click(object sender, EventArgs e)
		{
			if (this.isDuty())
			{
				return;
			}
			MessageBox.ResponseScript(this, "alert('操作超时!');");
		}

		// Token: 0x04000001 RID: 1
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x04000002 RID: 2
		private XWRZ.Model.xwrz_duty_info modelDutyInfo = new XWRZ.Model.xwrz_duty_info();

		// Token: 0x04000003 RID: 3
		private Guid classId = Guid.Empty;

		// Token: 0x04000004 RID: 4
		private int itemId;

		// Token: 0x04000005 RID: 5
		private int week;

		// Token: 0x04000006 RID: 6
		private int duty_info_Id;

		// Token: 0x04000007 RID: 7
		protected HtmlForm form1;

		// Token: 0x04000008 RID: 8
		protected TextBox txtTitle;

		// Token: 0x04000009 RID: 9
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x0400000A RID: 10
		protected TextBox txtScore;

		// Token: 0x0400000B RID: 11
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x0400000C RID: 12
		protected RangeValidator RangeValidator1;

		// Token: 0x0400000D RID: 13
		protected TextBox txtDesc;

		// Token: 0x0400000E RID: 14
		protected Button btnSubimt;
	}
}
