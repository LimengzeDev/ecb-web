using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000062 RID: 98
	public class JC_StationSms_manage : AdminCommonJC
	{
		// Token: 0x06000253 RID: 595 RVA: 0x0002CA28 File Offset: 0x0002AC28
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.InitData();
			}
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0002CA38 File Offset: 0x0002AC38
		private void InitData()
		{
			this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_StationSMS_Info", this._strWhere, null);
			DataSet list = GetRecordByPageOrder.GetList("JC_StationSMS_Info", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", this._strWhere, "NoteDate DESC ", null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0002CAB0 File Offset: 0x0002ACB0
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000256 RID: 598 RVA: 0x0002CAB8 File Offset: 0x0002ACB8
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000257 RID: 599 RVA: 0x0002CAC0 File Offset: 0x0002ACC0
		private void GetWhere()
		{
			this._strWhere = "UserID='" + base.UserId + "'";
			if (!string.IsNullOrEmpty(this.txtDes.Text.Trim()))
			{
				this._strWhere += string.Format(" and (NoteTitle like '{0}%' or NoteContent like '{0}%')", this.txtDes.Text);
			}
			if (!string.IsNullOrEmpty(this.txtStartTime.Text))
			{
				this._strWhere += string.Format(" and NoteDate>='{0}'", this.txtStartTime.Text);
			}
			if (!string.IsNullOrEmpty(this.txtEndTime.Text))
			{
				this._strWhere += string.Format(" and NoteDate<='{0}'", this.txtEndTime.Text);
			}
			if (!string.IsNullOrEmpty(this.ddlNotesType.SelectedValue))
			{
				this._strWhere = this._strWhere + " and SmsType=" + this.ddlNotesType.SelectedValue;
			}
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0002CBC8 File Offset: 0x0002ADC8
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked && this.bllStation.GetRecordCount("ID='" + this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString() + "'") != 0 && this.bllStation.Delete(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString())))
				{
					this.bllSmsUsers.DeleteByStation(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
				}
			}
			this.InitData();
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0002CCF0 File Offset: 0x0002AEF0
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0002CCFC File Offset: 0x0002AEFC
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				Label label = (Label)e.Row.FindControl("btnEdit");
				label.Attributes.Add("onclick", "javascript:Edit('" + DataBinder.Eval(e.Row.DataItem, "ID") + "')");
				Label label2 = (Label)e.Row.FindControl("btnShow");
				label2.Attributes.Add("onclick", "javascript:Show('" + DataBinder.Eval(e.Row.DataItem, "ID") + "')");
			}
		}

		// Token: 0x040004C8 RID: 1224
		private aspnet_Users bllUser = new aspnet_Users();

		// Token: 0x040004C9 RID: 1225
		private JC_StationSMS_Info bllStation = new JC_StationSMS_Info();

		// Token: 0x040004CA RID: 1226
		private JC_StationSMS_Users bllSmsUsers = new JC_StationSMS_Users();

		// Token: 0x040004CB RID: 1227
		private string _strWhere = string.Empty;

		// Token: 0x040004CC RID: 1228
		protected HtmlForm form1;

		// Token: 0x040004CD RID: 1229
		protected Panel PnlAdminTop;

		// Token: 0x040004CE RID: 1230
		protected DropDownList ddlNotesType;

		// Token: 0x040004CF RID: 1231
		protected TextBox txtStartTime;

		// Token: 0x040004D0 RID: 1232
		protected TextBox txtEndTime;

		// Token: 0x040004D1 RID: 1233
		protected TextBox txtDes;

		// Token: 0x040004D2 RID: 1234
		protected Button btnSearch;

		// Token: 0x040004D3 RID: 1235
		protected GridView gvInfo;

		// Token: 0x040004D4 RID: 1236
		protected HiddenField hidSchoolId;

		// Token: 0x040004D5 RID: 1237
		protected Panel pnlPage;

		// Token: 0x040004D6 RID: 1238
		protected AspNetPager AspNetPager1;

		// Token: 0x040004D7 RID: 1239
		protected Panel pnlButtons;

		// Token: 0x040004D8 RID: 1240
		protected Button btnDel;
	}
}
