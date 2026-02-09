using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000063 RID: 99
	public class JC_StationSms_show : AdminCommonJC
	{
		// Token: 0x0600025C RID: 604 RVA: 0x0002CDE2 File Offset: 0x0002AFE2
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.InitData();
			}
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0002CDF4 File Offset: 0x0002AFF4
		private void InitData()
		{
			this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_StationSMS_Info", this._strWhere, null);
			DataSet list = GetRecordByPageOrder.GetList("JC_StationSMS_Info", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", this._strWhere, "NoteDate DESC ", null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0002CE6C File Offset: 0x0002B06C
		private void GetWhere()
		{
			this._strWhere += string.Format(" and ID in (select StationID from JC_StationSMS_Users where UserName='{0}')", base.UserName);
			if (!string.IsNullOrEmpty(this.txtDes.Text.Trim()))
			{
				this._strWhere += string.Format(" and (NoteTitle like '%{0}%' or NoteContent like '%{0}%')", this.txtDes.Text);
			}
			if (!string.IsNullOrEmpty(this.ddlNotesType.SelectedValue))
			{
				this._strWhere = this._strWhere + " and SmsType=" + this.ddlNotesType.SelectedValue;
			}
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0002CF0A File Offset: 0x0002B10A
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0002CF12 File Offset: 0x0002B112
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0002CF1C File Offset: 0x0002B11C
		protected void gvInfo_ItemDataBound(object sender, RepeaterItemEventArgs e)
		{
			if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
			{
				Label label = (Label)e.Item.FindControl("hlkShow");
				label.Attributes.Add("onclick", "javascript:Show('" + DataBinder.Eval(e.Item.DataItem, "ID") + "')");
			}
		}

		// Token: 0x040004D9 RID: 1241
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040004DA RID: 1242
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040004DB RID: 1243
		private string _strWhere = "1=1";

		// Token: 0x040004DC RID: 1244
		protected HtmlForm form1;

		// Token: 0x040004DD RID: 1245
		protected Panel PnlAdminTop;

		// Token: 0x040004DE RID: 1246
		protected DropDownList ddlNotesType;

		// Token: 0x040004DF RID: 1247
		protected TextBox txtDes;

		// Token: 0x040004E0 RID: 1248
		protected Button btnSearch;

		// Token: 0x040004E1 RID: 1249
		protected Repeater gvInfo;

		// Token: 0x040004E2 RID: 1250
		protected HiddenField hidSchoolId;

		// Token: 0x040004E3 RID: 1251
		protected Panel pnlPage;

		// Token: 0x040004E4 RID: 1252
		protected AspNetPager AspNetPager1;
	}
}
