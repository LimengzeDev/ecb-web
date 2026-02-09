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
	// Token: 0x0200004C RID: 76
	public class OA_GongWen_Sign_list : AdminCommonJC
	{
		// Token: 0x060001EF RID: 495 RVA: 0x00029C6C File Offset: 0x00027E6C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				CommonEnum.DropDownList(this.ddlStatus, typeof(CommonEnum.Inside));
				this.dataBind();
			}
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x00029C94 File Offset: 0x00027E94
		public void dataBind()
		{
			this.AspNetPager1.PageSize = Convert.ToInt32(this.ddlSize.SelectedValue);
			string text = "dbo.OA_GongWen_New g ";
			string showField = "g.*";
			string orderField = "CreateTime desc";
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = YunEdu.Common.GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = YunEdu.Common.GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x00029D20 File Offset: 0x00027F20
		public string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder(string.Concat(new string[]
			{
				" Id in (select GongWenId from OA_GongWen_View_Record where ViewerType='",
				Convert.ToInt32(CommonEnum.ViewerType.qianfa).ToString(),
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

		// Token: 0x060001F2 RID: 498 RVA: 0x00029EDC File Offset: 0x000280DC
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
				}
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("btnEdit");
				if (dataRowView["InsidenCode"].ToString() == Convert.ToInt32(CommonEnum.Inside.ToQianFa).ToString())
				{
					hyperLink.Visible = true;
					return;
				}
				hyperLink.Visible = false;
			}
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x0002A005 File Offset: 0x00028205
		public string GetCNameLast(Guid gongwenId, CommonEnum.ViewerType viewType, string Code)
		{
			return this.bllGongWenView.GetNameStringLast(gongwenId, viewType, Code);
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x0002A015 File Offset: 0x00028215
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.dataBind();
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x0002A01D File Offset: 0x0002821D
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.dataBind();
		}

		// Token: 0x0400037F RID: 895
		private OA.Model.OA_GongWen_New modelGongWen = new OA.Model.OA_GongWen_New();

		// Token: 0x04000380 RID: 896
		private OA.BLL.OA_GongWen_New bllGongWen = new OA.BLL.OA_GongWen_New();

		// Token: 0x04000381 RID: 897
		private OA.Model.OA_GongWen_View_Record mdoelGongWenView = new OA.Model.OA_GongWen_View_Record();

		// Token: 0x04000382 RID: 898
		private OA.BLL.OA_GongWen_View_Record bllGongWenView = new OA.BLL.OA_GongWen_View_Record();

		// Token: 0x04000383 RID: 899
		private YunEdu.Model.aspnet_Membership modelship = new YunEdu.Model.aspnet_Membership();

		// Token: 0x04000384 RID: 900
		private YunEdu.BLL.aspnet_Membership bllship = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04000385 RID: 901
		protected HtmlForm form1;

		// Token: 0x04000386 RID: 902
		protected DropDownList ddlSize;

		// Token: 0x04000387 RID: 903
		protected DropDownList ddlStatus;

		// Token: 0x04000388 RID: 904
		protected TextBox txtStart;

		// Token: 0x04000389 RID: 905
		protected TextBox txtEnd;

		// Token: 0x0400038A RID: 906
		protected DropDownList ddlType;

		// Token: 0x0400038B RID: 907
		protected TextBox txtKeyWord;

		// Token: 0x0400038C RID: 908
		protected Button btnSearch;

		// Token: 0x0400038D RID: 909
		protected GridView gvInfo;

		// Token: 0x0400038E RID: 910
		protected AspNetPager AspNetPager1;
	}
}
