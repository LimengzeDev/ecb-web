using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200013F RID: 319
	public class JC_ClassNotes_list : AdminCommonJC
	{
		// Token: 0x060008CE RID: 2254 RVA: 0x000C0BC8 File Offset: 0x000BEDC8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Area_Class1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.InitData();
			}
		}

		// Token: 0x060008CF RID: 2255 RVA: 0x000C0BF0 File Offset: 0x000BEDF0
		private void InitData()
		{
			this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_ClassNotes", this._strWhere, null);
			DataSet list = GetRecordByPageOrder.GetList("JC_ClassNotes a left join UserInfos b on a.UserID=b.UserID", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.TName", this._strWhere, " NoteDate DESC ", null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x060008D0 RID: 2256 RVA: 0x000C0C68 File Offset: 0x000BEE68
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x060008D1 RID: 2257 RVA: 0x000C0C70 File Offset: 0x000BEE70
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x060008D2 RID: 2258 RVA: 0x000C0C78 File Offset: 0x000BEE78
		private void GetWhere()
		{
			if (this.Area_Class1.CurrentLevel < 4)
			{
				MessageBox.Show(this, "layer.msg('请选择学校')");
				return;
			}
			this._strWhere = string.Concat(new object[]
			{
				" GradeId in (select id from jc_gradeinfos where SchoolColumnId=",
				this.Area_Class1.CurrentColumnId,
				" AND SchoolYear in (select SchoolYear from JC_TermInfos where IsCurrentTerm=1 and SchoolColumnId=",
				this.Area_Class1.CurrentColumnId,
				"))"
			});
			if (!string.IsNullOrEmpty(this.Area_Class1.ClassId))
			{
				this._strWhere = this._strWhere + " and ClassID='" + this.Area_Class1.ClassId + "'";
				return;
			}
			if (!string.IsNullOrEmpty(this.Area_Class1.GradeId))
			{
				this._strWhere = this._strWhere + " and GradeID='" + this.Area_Class1.GradeId + "'";
			}
		}

		// Token: 0x060008D3 RID: 2259 RVA: 0x000C0D78 File Offset: 0x000BEF78
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked && this.bllClassNotes.GetRecordCount("ID='" + this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString() + "'") != 0)
				{
					this.bllClassNotes.Delete(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
				}
			}
			this.InitData();
		}

		// Token: 0x060008D4 RID: 2260 RVA: 0x000C0E68 File Offset: 0x000BF068
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			base.Response.Redirect(string.Concat(new object[]
			{
				"JC_ClassNotes_edit.aspx?t=",
				DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
				"&CtlId=btnAdd&MenuId=",
				base.Request.QueryString["MenuId"],
				"&action=",
				CodeTable.ActionType.Add
			}));
		}

		// Token: 0x060008D5 RID: 2261 RVA: 0x000C0EE3 File Offset: 0x000BF0E3
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x04001091 RID: 4241
		private string _strWhere = "";

		// Token: 0x04001092 RID: 4242
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04001093 RID: 4243
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04001094 RID: 4244
		private YunEdu.BLL.JC_GradeInfos bllGradeInfos = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04001095 RID: 4245
		private YunEdu.Model.JC_GradeInfos modeGradeInfos = new YunEdu.Model.JC_GradeInfos();

		// Token: 0x04001096 RID: 4246
		private YunEdu.BLL.JC_TermInfos bllTermInfos = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x04001097 RID: 4247
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04001098 RID: 4248
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04001099 RID: 4249
		private YunEdu.BLL.JC_ClassNotes bllClassNotes = new YunEdu.BLL.JC_ClassNotes();

		// Token: 0x0400109A RID: 4250
		private Guid _ID;

		// Token: 0x0400109B RID: 4251
		protected HtmlForm form1;

		// Token: 0x0400109C RID: 4252
		protected Panel pnlButtons;

		// Token: 0x0400109D RID: 4253
		protected Area_Class Area_Class1;

		// Token: 0x0400109E RID: 4254
		protected Button btnSearch;

		// Token: 0x0400109F RID: 4255
		protected Button btnDel;

		// Token: 0x040010A0 RID: 4256
		protected Button btnAdd;

		// Token: 0x040010A1 RID: 4257
		protected GridView gvInfo;

		// Token: 0x040010A2 RID: 4258
		protected Panel pnlPage;

		// Token: 0x040010A3 RID: 4259
		protected AspNetPager AspNetPager1;
	}
}
