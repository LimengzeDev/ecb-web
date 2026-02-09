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
	// Token: 0x0200002E RID: 46
	public class OA_GongWen_BatchRun_list : AdminCommonJC
	{
		// Token: 0x0600010A RID: 266 RVA: 0x0001A67F File Offset: 0x0001887F
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				CommonEnum.DropDownList(this.ddlStatus, typeof(CommonEnum.Issued));
				this.ddlStatus.Items.RemoveAt(1);
				this.dataBind();
			}
		}

		// Token: 0x0600010B RID: 267 RVA: 0x0001A6B8 File Offset: 0x000188B8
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

		// Token: 0x0600010C RID: 268 RVA: 0x0001A744 File Offset: 0x00018944
		public string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder(string.Concat(new string[]
			{
				"Id in (select GongWenId from OA_GongWen_View_Record where ViewerType='",
				Convert.ToInt32(CommonEnum.ViewerType.pibanren).ToString(),
				"' and Viewer='",
				base.UserId,
				"')"
			}));
			if (this.ddlStatus.SelectedValue != "-1")
			{
				stringBuilder.Append(" and LevelIssued='" + this.ddlStatus.SelectedValue + "'");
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

		// Token: 0x0600010D RID: 269 RVA: 0x0001A900 File Offset: 0x00018B00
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
					HyperLink hyperLink = (HyperLink)e.Row.FindControl("btnEdit");
					if (!this.bllGongWenView.Exists(string.Concat(new object[]
					{
						"GongWenId='",
						this.modelGongWen.Id,
						"' AND Viewer='",
						base.UserId,
						"' AND ViewerType='",
						Convert.ToInt32(CommonEnum.ViewerType.pibanren),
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

		// Token: 0x0600010E RID: 270 RVA: 0x0001AA73 File Offset: 0x00018C73
		public string GetCNameLast(Guid gongwenId, CommonEnum.ViewerType viewType, string Code)
		{
			return this.bllGongWenView.GetNameStringLast(gongwenId, viewType, Code);
		}

		// Token: 0x0600010F RID: 271 RVA: 0x0001AA83 File Offset: 0x00018C83
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.dataBind();
		}

		// Token: 0x06000110 RID: 272 RVA: 0x0001AA8B File Offset: 0x00018C8B
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.dataBind();
		}

		// Token: 0x04000188 RID: 392
		private OA.Model.OA_GongWen_New modelGongWen = new OA.Model.OA_GongWen_New();

		// Token: 0x04000189 RID: 393
		private OA.BLL.OA_GongWen_New bllGongWen = new OA.BLL.OA_GongWen_New();

		// Token: 0x0400018A RID: 394
		private OA.Model.OA_GongWen_View_Record mdoelGongWenView = new OA.Model.OA_GongWen_View_Record();

		// Token: 0x0400018B RID: 395
		private OA.BLL.OA_GongWen_View_Record bllGongWenView = new OA.BLL.OA_GongWen_View_Record();

		// Token: 0x0400018C RID: 396
		private YunEdu.Model.aspnet_Membership modelship = new YunEdu.Model.aspnet_Membership();

		// Token: 0x0400018D RID: 397
		private YunEdu.BLL.aspnet_Membership bllship = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x0400018E RID: 398
		protected HtmlForm form1;

		// Token: 0x0400018F RID: 399
		protected DropDownList ddlSize;

		// Token: 0x04000190 RID: 400
		protected DropDownList ddlStatus;

		// Token: 0x04000191 RID: 401
		protected TextBox txtStart;

		// Token: 0x04000192 RID: 402
		protected TextBox txtEnd;

		// Token: 0x04000193 RID: 403
		protected DropDownList ddlType;

		// Token: 0x04000194 RID: 404
		protected TextBox txtKeyWord;

		// Token: 0x04000195 RID: 405
		protected Button btnSearch;

		// Token: 0x04000196 RID: 406
		protected GridView gvInfo;

		// Token: 0x04000197 RID: 407
		protected AspNetPager AspNetPager1;
	}
}
