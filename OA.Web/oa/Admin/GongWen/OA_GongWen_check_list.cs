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
using YunEdu.Common;

namespace OA.Web.oa.Admin.GongWen
{
	// Token: 0x02000030 RID: 48
	public class OA_GongWen_check_list : AdminCommonJC
	{
		// Token: 0x0600011B RID: 283 RVA: 0x0001BBFD File Offset: 0x00019DFD
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				CommonEnum.DropDownList(this.ddlStatus, typeof(CommonEnum.Inside));
				this.Bind();
			}
		}

		// Token: 0x0600011C RID: 284 RVA: 0x0001BC24 File Offset: 0x00019E24
		private void Bind()
		{
			this.AspNetPager1.PageSize = Convert.ToInt32(this.ddlSize.SelectedValue);
			string text = "OA_GongWen_New a LEFT JOIN aspnet_Membership b ON a.Creator = b.UserId";
			string showField = "a.*,b.CName";
			string orderField = "a.CreateTime DESC";
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = YunEdu.Common.GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = YunEdu.Common.GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x0600011D RID: 285 RVA: 0x0001BCB0 File Offset: 0x00019EB0
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("a.ColumnID='" + base.modelAreaUser.ColumnID + "'");
			stringBuilder.AppendFormat(" and Issued = '0' AND EXISTS(SELECT * FROM OA_GongWen_View_Record WHERE GongWenId = a.Id AND Viewer ='" + base.UserId + "')  ", new object[0]);
			if (this.ddlstyle.SelectedValue == "2" && !string.IsNullOrEmpty(this.txtbox.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and charindex('{0}',Title)>0 ", YunEdu.Common.DataSecurity.FilteSQLStrAll(this.txtbox.Text.Trim()));
			}
			if (this.ddlstyle.SelectedValue == "1" && !string.IsNullOrEmpty(this.txtbox.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and charindex('{0}',GongWenNo)>0 ", YunEdu.Common.DataSecurity.FilteSQLStrAll(this.txtbox.Text.Trim()));
			}
			if (this.ddlStatus.SelectedValue != "-1")
			{
				stringBuilder.Append(" and InsidenCode='" + this.ddlStatus.SelectedValue + "'");
			}
			if (this.txtStart.Text != "")
			{
				DateTime minValue = DateTime.MinValue;
				if (DateTime.TryParse(this.txtStart.Text.Trim(), out minValue) || minValue < DateTime.Now.AddDays(1.0))
				{
					stringBuilder.Append(" and '" + minValue + "'  < CreateTime   ");
				}
			}
			if (this.txtEnd.Text != "")
			{
				DateTime minValue2 = DateTime.MinValue;
				if (DateTime.TryParse(this.txtEnd.Text.Trim(), out minValue2) || minValue2 < DateTime.Now.AddDays(1.0))
				{
					stringBuilder.Append(" and CreateTime < '" + minValue2.AddDays(1.0) + "' ");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600011E RID: 286 RVA: 0x0001BED0 File Offset: 0x0001A0D0
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				Label label = (Label)e.Row.FindControl("lblhegaoren");
				Label label2 = (Label)e.Row.FindControl("lblqianfauser");
				Label label3 = (Label)e.Row.FindControl("lblMainReciver");
				Label label4 = (Label)e.Row.FindControl("lblOtherReciver");
				Label label5 = (Label)e.Row.FindControl("lblStatus");
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("btnEdit");
				this.model_gongwen = this.bll_gongwen.GetModel(new Guid(dataRowView["Id"].ToString()));
				if (this.model_gongwen != null)
				{
					string value = (dataRowView["InsidenCode"] != null) ? dataRowView["InsidenCode"].ToString() : "";
					int.Parse(dataRowView["LevelInside"].ToString());
					label5.Text = CommonEnum.GetInsideDescription(value);
					label.Text = this.bll_gongwen_record.GetNameStringLast(new Guid(dataRowView["Id"].ToString()), CommonEnum.ViewerType.hegaoren, "LevelInside");
					label.Attributes["title"] = label.Text;
					label3.Text = this.bll_gongwen_record.GetNameStringLast(new Guid(dataRowView["Id"].ToString()), CommonEnum.ViewerType.zhusongren, "LevelInside");
					label3.Attributes["title"] = label3.Text;
					label4.Text = this.bll_gongwen_record.GetNameStringLast(new Guid(dataRowView["Id"].ToString()), CommonEnum.ViewerType.chaosongren, "LevelInside");
					label4.Attributes["title"] = label4.Text;
					if (this.model_gongwen.InsidenCode == Convert.ToString(4) || this.model_gongwen.InsidenCode == Convert.ToString(5) || this.model_gongwen.InsidenCode == Convert.ToString(3))
					{
						label2.Text = this.bll_gongwen_record.GetNameStringLast(new Guid(dataRowView["Id"].ToString()), CommonEnum.ViewerType.qianfa, "LevelInside");
						label2.Attributes["title"] = label2.Text;
					}
					if (this.model_gongwen.InsidenCode == Convert.ToString(1))
					{
						OA.Model.OA_GongWen_View_Record viewer = this.bll_gongwen_record.GetViewer(this.model_gongwen.Id, CommonEnum.ViewerType.hegaoren, true);
						if (viewer != null && viewer.Viewer == new Guid(base.UserId))
						{
							hyperLink.Visible = true;
						}
					}
				}
			}
		}

		// Token: 0x0600011F RID: 287 RVA: 0x0001C1AB File Offset: 0x0001A3AB
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000120 RID: 288 RVA: 0x0001C1B3 File Offset: 0x0001A3B3
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000121 RID: 289 RVA: 0x0001C1BB File Offset: 0x0001A3BB
		protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x040001B8 RID: 440
		private OA.Model.OA_GongWen_New model_gongwen = new OA.Model.OA_GongWen_New();

		// Token: 0x040001B9 RID: 441
		private OA.BLL.OA_GongWen_New bll_gongwen = new OA.BLL.OA_GongWen_New();

		// Token: 0x040001BA RID: 442
		private OA.Model.OA_GongWen_View_Record model_gongwen_record = new OA.Model.OA_GongWen_View_Record();

		// Token: 0x040001BB RID: 443
		private OA.BLL.OA_GongWen_View_Record bll_gongwen_record = new OA.BLL.OA_GongWen_View_Record();

		// Token: 0x040001BC RID: 444
		protected HtmlForm form1;

		// Token: 0x040001BD RID: 445
		protected Panel PnlButtons;

		// Token: 0x040001BE RID: 446
		protected DropDownList ddlSize;

		// Token: 0x040001BF RID: 447
		protected Label Label1;

		// Token: 0x040001C0 RID: 448
		protected DropDownList ddlStatus;

		// Token: 0x040001C1 RID: 449
		protected Label Label2;

		// Token: 0x040001C2 RID: 450
		protected TextBox txtStart;

		// Token: 0x040001C3 RID: 451
		protected TextBox txtEnd;

		// Token: 0x040001C4 RID: 452
		protected DropDownList ddlstyle;

		// Token: 0x040001C5 RID: 453
		protected TextBox txtbox;

		// Token: 0x040001C6 RID: 454
		protected Button btnSearch;

		// Token: 0x040001C7 RID: 455
		protected GridView gvInfo;

		// Token: 0x040001C8 RID: 456
		protected AspNetPager AspNetPager1;
	}
}
