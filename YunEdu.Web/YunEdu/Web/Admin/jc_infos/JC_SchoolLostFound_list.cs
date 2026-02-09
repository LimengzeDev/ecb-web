using System;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200016D RID: 365
	public class JC_SchoolLostFound_list : AdminCommonJC
	{
		// Token: 0x06000A68 RID: 2664 RVA: 0x000E4597 File Offset: 0x000E2797
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Area_Basic.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.InitData();
			}
		}

		// Token: 0x06000A69 RID: 2665 RVA: 0x000E45C0 File Offset: 0x000E27C0
		private void InitData()
		{
			base.CheckIsHistory(false);
			this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_SchoolLostFound", this._strWhere, null);
			DataSet list = GetRecordByPageOrder.GetList("JC_SchoolLostFound", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", this._strWhere, "FoundStatus ASC , PickDate DESC ", null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x06000A6A RID: 2666 RVA: 0x000E4640 File Offset: 0x000E2840
		private void GetWhere()
		{
			if (this.Area_Basic.CurrentColumnId != null)
			{
				this._strWhere += string.Format(" and SchoolColumnID='{0}'", this.Area_Basic.CurrentColumnId);
			}
			if (!string.IsNullOrEmpty(this.txtSearch.Text))
			{
				this._strWhere += string.Format(" and (LostName like '%{0}%' or LostDesc like '%{0}%')", this.txtSearch.Text.Trim());
			}
			if (!string.IsNullOrEmpty(this.ddlStatus.SelectedValue))
			{
				this._strWhere = this._strWhere + " and FoundStatus=" + this.ddlStatus.SelectedValue;
			}
		}

		// Token: 0x06000A6B RID: 2667 RVA: 0x000E4700 File Offset: 0x000E2900
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					if (base.RoleLevel.Contains(4.ToString()))
					{
						if (this.bllLostFound.GetRecordCount("ID='" + this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString() + "'") != 0)
						{
							this.bllLostFound.Delete(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
						}
					}
					else
					{
						DataRowView dataRowView = this.gvInfo.Rows[gridViewRow.RowIndex].DataItem as DataRowView;
						if (dataRowView == null || dataRowView["LastEditBy"] == null || string.IsNullOrEmpty(dataRowView["LastEditBy"].ToString()))
						{
							MessageBox.Show(this, "不能删除其他人的记录！");
							break;
						}
						if (!(dataRowView["LastEditBy"].ToString() == base.UserId))
						{
							MessageBox.Show(this, "不能删除其他人的记录！");
							break;
						}
						this.bllLostFound.Delete(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
					}
				}
			}
			this.InitData();
		}

		// Token: 0x06000A6C RID: 2668 RVA: 0x000E48D8 File Offset: 0x000E2AD8
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000A6D RID: 2669 RVA: 0x000E48E0 File Offset: 0x000E2AE0
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000A6E RID: 2670 RVA: 0x000E48EC File Offset: 0x000E2AEC
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				Button button = (Button)e.Row.FindControl("btnShow");
				button.Attributes.Add("onclick", string.Concat(new object[]
				{
					"javascript:Show('",
					button.ClientID,
					"','",
					DataBinder.Eval(e.Row.DataItem, "ID"),
					"')"
				}));
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("btnEdit");
				Button button2 = (Button)e.Row.FindControl("btnReceive");
				button2.Attributes.Add("onclick", string.Concat(new object[]
				{
					"javascript:Receive('",
					button2.ClientID,
					"','",
					DataBinder.Eval(e.Row.DataItem, "ID"),
					"')"
				}));
				if (this.gvInfo.DataKeys[e.Row.RowIndex].Values["FoundStatus"] != null && this.gvInfo.DataKeys[e.Row.RowIndex].Values["FoundStatus"].ToString() == "1")
				{
					button2.CssClass = "btnGreen";
					button2.Text = "修改";
				}
				if (dataRowView != null && dataRowView["LastEditBy"] != null && !string.IsNullOrEmpty(dataRowView["LastEditBy"].ToString()))
				{
					if (!(dataRowView["LastEditBy"].ToString() == base.UserId))
					{
						hyperLink.Attributes.Add("onclick", "javascript:ShowMsg('不能修改其他人的记录！')");
						return;
					}
					if (this.gvInfo.DataKeys[e.Row.RowIndex].Values["FoundStatus"] != null && this.gvInfo.DataKeys[e.Row.RowIndex].Values["FoundStatus"].ToString() == "1")
					{
						hyperLink.Attributes.Add("onclick", "javascript:ShowMsg('已领取后不可再编辑！')");
						return;
					}
					hyperLink.Attributes.Add("onclick", string.Concat(new object[]
					{
						"javascript:Edit('",
						hyperLink.ClientID,
						"','",
						DataBinder.Eval(e.Row.DataItem, "ID"),
						"')"
					}));
					return;
				}
				else
				{
					hyperLink.Attributes.Add("onclick", "javascript:ShowMsg('不能修改其他人的记录！')");
				}
			}
		}

		// Token: 0x06000A6F RID: 2671 RVA: 0x000E4BEA File Offset: 0x000E2DEA
		public string DelHTML(string str)
		{
			return StringPlus.DelHTML1(str);
		}

		// Token: 0x06000A70 RID: 2672 RVA: 0x000E4BF2 File Offset: 0x000E2DF2
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x0400152C RID: 5420
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400152D RID: 5421
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400152E RID: 5422
		private YunEdu.BLL.JC_SchoolLostFound bllLostFound = new YunEdu.BLL.JC_SchoolLostFound();

		// Token: 0x0400152F RID: 5423
		private YunEdu.Model.JC_SchoolLostFound modeLostFound = new YunEdu.Model.JC_SchoolLostFound();

		// Token: 0x04001530 RID: 5424
		private string _strWhere = " 1=1 ";

		// Token: 0x04001531 RID: 5425
		protected HtmlForm form1;

		// Token: 0x04001532 RID: 5426
		protected Panel pnlButtons;

		// Token: 0x04001533 RID: 5427
		protected Area_Basic Area_Basic;

		// Token: 0x04001534 RID: 5428
		protected TextBox txtSearch;

		// Token: 0x04001535 RID: 5429
		protected DropDownList ddlStatus;

		// Token: 0x04001536 RID: 5430
		protected Button btnSearch;

		// Token: 0x04001537 RID: 5431
		protected Button btnDel;

		// Token: 0x04001538 RID: 5432
		protected Button btnAdd;

		// Token: 0x04001539 RID: 5433
		protected GridView gvInfo;

		// Token: 0x0400153A RID: 5434
		protected Panel pnlPage;

		// Token: 0x0400153B RID: 5435
		protected AspNetPager AspNetPager1;
	}
}
