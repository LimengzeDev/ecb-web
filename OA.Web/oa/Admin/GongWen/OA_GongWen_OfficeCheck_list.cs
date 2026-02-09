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
	// Token: 0x02000039 RID: 57
	public class OA_GongWen_OfficeCheck_list : AdminCommonJC
	{
		// Token: 0x06000169 RID: 361 RVA: 0x000216E8 File Offset: 0x0001F8E8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				CommonEnum.DropDownList(this.ddlStatus, typeof(CommonEnum.Inside));
				this.ddlStatus.Items.RemoveAt(3);
				this.ddlStatus.Items.RemoveAt(2);
				this.ddlStatus.Items.RemoveAt(1);
				this.dataBind();
			}
		}

		// Token: 0x0600016A RID: 362 RVA: 0x0002174C File Offset: 0x0001F94C
		public void dataBind()
		{
			this.AspNetPager1.PageSize = Convert.ToInt32(this.ddlSize.SelectedValue);
			string text = "dbo.OA_GongWen_New g";
			string showField = "g.*";
			string orderField = "CreateTime desc";
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = YunEdu.Common.GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = YunEdu.Common.GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x0600016B RID: 363 RVA: 0x000217D8 File Offset: 0x0001F9D8
		public string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder(string.Concat(new string[]
			{
				"Id in (select GongWenId from OA_GongWen_View_Record where ViewerType='",
				Convert.ToInt32(CommonEnum.ViewerType.bangongshi).ToString(),
				"' and Viewer='",
				base.UserId,
				"')"
			}));
			if (this.ddlStatus.SelectedValue != "-1")
			{
				stringBuilder.Append(" and InsidenCode='" + this.ddlStatus.SelectedValue + "'");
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
					stringBuilder.AppendFormat(" and GongWenNo like '{0}%'", YunEdu.Common.DataSecurity.FilteSQLStrAll(this.txtKeyWord.Text.Trim()));
				}
				if (this.ddlType.SelectedValue == "2")
				{
					stringBuilder.AppendFormat(" and Title like '{0}%'", YunEdu.Common.DataSecurity.FilteSQLStrAll(this.txtKeyWord.Text.Trim()));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00021994 File Offset: 0x0001FB94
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
					label2.Text = CommonEnum.GetInsideDescription(this.modelGongWen.InsidenCode.ToString());
					HyperLink hyperLink = (HyperLink)e.Row.FindControl("btnEdit");
					if (!this.bllGongWenView.Exists(string.Concat(new object[]
					{
						"GongWenId='",
						this.modelGongWen.Id,
						"' AND Viewer='",
						base.UserId,
						"' AND ViewerType='",
						Convert.ToInt32(CommonEnum.ViewerType.bangongshi),
						"' AND IsRead=1"
					})))
					{
						hyperLink.Visible = true;
						return;
					}
					hyperLink.Visible = false;
				}
			}
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00021B07 File Offset: 0x0001FD07
		public string GetCNameLast(Guid gongwenId, CommonEnum.ViewerType viewType, string Code)
		{
			return this.bllGongWenView.GetNameStringLast(gongwenId, viewType, Code);
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00021B17 File Offset: 0x0001FD17
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.dataBind();
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00021B1F File Offset: 0x0001FD1F
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.dataBind();
		}

		// Token: 0x04000265 RID: 613
		private OA.Model.OA_GongWen_New modelGongWen = new OA.Model.OA_GongWen_New();

		// Token: 0x04000266 RID: 614
		private OA.BLL.OA_GongWen_New bllGongWen = new OA.BLL.OA_GongWen_New();

		// Token: 0x04000267 RID: 615
		private OA.Model.OA_GongWen_View_Record mdoelGongWenView = new OA.Model.OA_GongWen_View_Record();

		// Token: 0x04000268 RID: 616
		private OA.BLL.OA_GongWen_View_Record bllGongWenView = new OA.BLL.OA_GongWen_View_Record();

		// Token: 0x04000269 RID: 617
		private YunEdu.Model.aspnet_Membership modelship = new YunEdu.Model.aspnet_Membership();

		// Token: 0x0400026A RID: 618
		private YunEdu.BLL.aspnet_Membership bllship = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x0400026B RID: 619
		protected HtmlForm form1;

		// Token: 0x0400026C RID: 620
		protected DropDownList ddlSize;

		// Token: 0x0400026D RID: 621
		protected DropDownList ddlStatus;

		// Token: 0x0400026E RID: 622
		protected TextBox txtStart;

		// Token: 0x0400026F RID: 623
		protected TextBox txtEnd;

		// Token: 0x04000270 RID: 624
		protected DropDownList ddlType;

		// Token: 0x04000271 RID: 625
		protected TextBox txtKeyWord;

		// Token: 0x04000272 RID: 626
		protected Button btnSearch;

		// Token: 0x04000273 RID: 627
		protected GridView gvInfo;

		// Token: 0x04000274 RID: 628
		protected AspNetPager AspNetPager1;
	}
}
