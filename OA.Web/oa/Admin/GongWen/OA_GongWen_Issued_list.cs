using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace OA.Web.oa.Admin.GongWen
{
	// Token: 0x02000036 RID: 54
	public class OA_GongWen_Issued_list : AdminCommonJC
	{
		// Token: 0x06000153 RID: 339 RVA: 0x0001F9ED File Offset: 0x0001DBED
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				CommonEnum.DropDownList(this.ddlStatus, typeof(CommonEnum.Issued));
				this.ddlStatus.Items.RemoveAt(1);
				this.dataBind();
			}
		}

		// Token: 0x06000154 RID: 340 RVA: 0x0001FA24 File Offset: 0x0001DC24
		public void dataBind()
		{
			this.AspNetPager1.PageSize = Convert.ToInt32(this.ddlSize.SelectedValue);
			string text = "dbo.OA_GongWen_New ";
			string showField = "*";
			string orderField = "CreateTime desc";
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = YunEdu.Common.GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = YunEdu.Common.GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000155 RID: 341 RVA: 0x0001FAB0 File Offset: 0x0001DCB0
		public string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("LevelIssued>0 and InsidenCode='" + Convert.ToInt32(CommonEnum.Inside.End) + "'");
			if (this.ddlStatus.SelectedValue != "-1")
			{
				stringBuilder.Append(" and IssuedCode='" + this.ddlStatus.SelectedValue + "'");
			}
			if (this.txtStart.Text.Trim() != "")
			{
				stringBuilder.Append(" and CreateTime >='" + this.txtStart.Text.Trim() + "'");
			}
			if (this.txtEnd.Text.Trim() != "")
			{
				stringBuilder.Append(" and CreateTime <='" + Convert.ToDateTime(this.txtEnd.Text.Trim()).AddDays(1.0) + "'");
			}
			if (this.txtKeyWord.Text.Trim().Length > 0)
			{
				if (this.ddlType.SelectedValue == "1")
				{
					stringBuilder.AppendFormat(" and ReciveNo like '{0}%'", YunEdu.Common.DataSecurity.FilteSQLStrAll(this.txtKeyWord.Text.Trim()));
				}
				if (this.ddlType.SelectedValue == "2")
				{
					stringBuilder.AppendFormat(" and ReciveTitle like '{0}%'", YunEdu.Common.DataSecurity.FilteSQLStrAll(this.txtKeyWord.Text.Trim()));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000156 RID: 342 RVA: 0x0001FC48 File Offset: 0x0001DE48
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.modelGongWen = this.bllGongWen.GetModel(new Guid(dataRowView["ID"].ToString()));
				if (this.modelGongWen != null)
				{
					this.modelship = this.bllship.GetModel(this.modelGongWen.Creator);
					if (this.modelship != null)
					{
						Label label = (Label)e.Row.FindControl("lblCreator");
						label.Text = this.modelship.CName;
					}
					Label label2 = (Label)e.Row.FindControl("lblStatus");
					label2.Text = CommonEnum.GetIssuedDescription(this.modelGongWen.IssuedCode.ToString());
				}
			}
		}

		// Token: 0x06000157 RID: 343 RVA: 0x0001FD21 File Offset: 0x0001DF21
		public string GetCNameLast(Guid gongwenId, CommonEnum.ViewerType viewType, string Code)
		{
			return this.bllGongWenView.GetNameStringLast(gongwenId, viewType, Code);
		}

		// Token: 0x06000158 RID: 344 RVA: 0x0001FD31 File Offset: 0x0001DF31
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.dataBind();
		}

		// Token: 0x06000159 RID: 345 RVA: 0x0001FD39 File Offset: 0x0001DF39
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.dataBind();
		}

		// Token: 0x0400022C RID: 556
		private OA.Model.OA_GongWen_New modelGongWen = new OA.Model.OA_GongWen_New();

		// Token: 0x0400022D RID: 557
		private OA.BLL.OA_GongWen_New bllGongWen = new OA.BLL.OA_GongWen_New();

		// Token: 0x0400022E RID: 558
		private OA.Model.OA_GongWen_View_Record modelGongWenView = new OA.Model.OA_GongWen_View_Record();

		// Token: 0x0400022F RID: 559
		private OA.BLL.OA_GongWen_View_Record bllGongWenView = new OA.BLL.OA_GongWen_View_Record();

		// Token: 0x04000230 RID: 560
		private YunEdu.Model.aspnet_Membership modelship = new YunEdu.Model.aspnet_Membership();

		// Token: 0x04000231 RID: 561
		private YunEdu.BLL.aspnet_Membership bllship = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04000232 RID: 562
		private OA.BLL.OA_GongWen_Operations bll_operations = new OA.BLL.OA_GongWen_Operations();

		// Token: 0x04000233 RID: 563
		private YunEdu.BLL.aspnet_Users bll_users = new YunEdu.BLL.aspnet_Users();

		// Token: 0x04000234 RID: 564
		private OA.BLL.OA_GongWen_Files_New bll_gongwen_file = new OA.BLL.OA_GongWen_Files_New();

		// Token: 0x04000235 RID: 565
		protected HtmlForm form1;

		// Token: 0x04000236 RID: 566
		protected DropDownList ddlSize;

		// Token: 0x04000237 RID: 567
		protected DropDownList ddlStatus;

		// Token: 0x04000238 RID: 568
		protected TextBox txtStart;

		// Token: 0x04000239 RID: 569
		protected TextBox txtEnd;

		// Token: 0x0400023A RID: 570
		protected DropDownList ddlType;

		// Token: 0x0400023B RID: 571
		protected TextBox txtKeyWord;

		// Token: 0x0400023C RID: 572
		protected Button btnSearch;

		// Token: 0x0400023D RID: 573
		protected GridView gvInfo;

		// Token: 0x0400023E RID: 574
		protected AspNetPager AspNetPager1;
	}
}
