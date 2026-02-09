using System;
using System.Data;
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
	// Token: 0x02000175 RID: 373
	public class JC_SchoolNotes_list : AdminCommonJC
	{
		// Token: 0x06000A96 RID: 2710 RVA: 0x000E7A7D File Offset: 0x000E5C7D
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Area_Basic.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.InitData();
			}
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x000E7AA4 File Offset: 0x000E5CA4
		private void InitData()
		{
			this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_SchoolNotes", this._strWhere, null);
			DataSet list = GetRecordByPageOrder.GetList("JC_SchoolNotes", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", this._strWhere, "NoteDate DESC ", null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x000E7B1C File Offset: 0x000E5D1C
		public string GetCName(string strUserId)
		{
			string result = string.Empty;
			if (!string.IsNullOrEmpty(strUserId))
			{
				Guid userId = new Guid(strUserId);
				result = this.bllUser.GetCName(userId);
			}
			return result;
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x000E7B4D File Offset: 0x000E5D4D
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000A9A RID: 2714 RVA: 0x000E7B55 File Offset: 0x000E5D55
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x000E7B60 File Offset: 0x000E5D60
		private void GetWhere()
		{
			this._strWhere = string.Format("SchoolColumnID='{0}'", this.Area_Basic.CurrentColumnId);
			if (!string.IsNullOrEmpty(this.txtDes.Text.Trim()))
			{
				this._strWhere += " and ";
				this._strWhere += string.Format("(NoteTitle like '%{0}%' or NoteContent like '%{0}%')", this.txtDes.Text);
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
				this._strWhere = this._strWhere + " and NoteType=" + this.ddlNotesType.SelectedValue;
			}
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x000E7C84 File Offset: 0x000E5E84
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked && this.bllSchoolNotes.GetRecordCount("ID='" + this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString() + "'") != 0)
				{
					this.bllSchoolNotes.Delete(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
				}
			}
			this.InitData();
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x000E7D74 File Offset: 0x000E5F74
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000A9E RID: 2718 RVA: 0x000E7D80 File Offset: 0x000E5F80
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				Label label = (Label)e.Row.FindControl("btnEdit");
				label.Attributes.Add("onclick", string.Concat(new object[]
				{
					"javascript:Edit('",
					label.ClientID,
					"','",
					DataBinder.Eval(e.Row.DataItem, "ID"),
					"')"
				}));
				Label label2 = (Label)e.Row.FindControl("btnShow");
				label2.Attributes.Add("onclick", string.Concat(new object[]
				{
					"javascript:Show('",
					label2.ClientID,
					"','",
					DataBinder.Eval(e.Row.DataItem, "ID"),
					"')"
				}));
			}
		}

		// Token: 0x040015BD RID: 5565
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040015BE RID: 5566
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040015BF RID: 5567
		private YunEdu.BLL.JC_SchoolNotes bllSchoolNotes = new YunEdu.BLL.JC_SchoolNotes();

		// Token: 0x040015C0 RID: 5568
		private YunEdu.BLL.aspnet_Users bllUser = new YunEdu.BLL.aspnet_Users();

		// Token: 0x040015C1 RID: 5569
		private YunEdu.BLL.JC_Message bllMsg = new YunEdu.BLL.JC_Message();

		// Token: 0x040015C2 RID: 5570
		private string _strWhere = string.Empty;

		// Token: 0x040015C3 RID: 5571
		protected HtmlForm form1;

		// Token: 0x040015C4 RID: 5572
		protected Panel pnlButtons;

		// Token: 0x040015C5 RID: 5573
		protected Button btnOpen;

		// Token: 0x040015C6 RID: 5574
		protected Button btnDel;

		// Token: 0x040015C7 RID: 5575
		protected Label btnAdd;

		// Token: 0x040015C8 RID: 5576
		protected Panel pnlSearch;

		// Token: 0x040015C9 RID: 5577
		protected Area_Basic Area_Basic;

		// Token: 0x040015CA RID: 5578
		protected DropDownList ddlNotesType;

		// Token: 0x040015CB RID: 5579
		protected TextBox txtStartTime;

		// Token: 0x040015CC RID: 5580
		protected TextBox txtEndTime;

		// Token: 0x040015CD RID: 5581
		protected TextBox txtDes;

		// Token: 0x040015CE RID: 5582
		protected Button btnSearch;

		// Token: 0x040015CF RID: 5583
		protected GridView gvInfo;

		// Token: 0x040015D0 RID: 5584
		protected HiddenField hidSchoolId;

		// Token: 0x040015D1 RID: 5585
		protected Panel pnlPage;

		// Token: 0x040015D2 RID: 5586
		protected AspNetPager AspNetPager1;
	}
}
