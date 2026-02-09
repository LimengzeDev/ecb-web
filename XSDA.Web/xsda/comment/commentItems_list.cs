using System;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using XSDA.BLL;
using XSDA.Model;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace XSDA.Web.xsda.comment
{
	// Token: 0x02000012 RID: 18
	public class commentItems_list : AdminCommonJC
	{
		// Token: 0x0600005D RID: 93 RVA: 0x0000811C File Offset: 0x0000631C
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			if (!base.IsPostBack && base.modelAreaUser.ColumnDepth > 3)
			{
				this.Bind();
			}
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00008150 File Offset: 0x00006350
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			this.chkAll1.Checked = false;
			this.gvInfo.Columns[0].Visible = (this.chkAll1.Visible = this.btnDel.Visible);
			if (base.modelAreaUser.ColumnDepth > 3)
			{
				this.gvInfo.Columns[1].Visible = false;
			}
			if (this.gvInfo.Rows.Count == 0)
			{
				this.chkAll1.Visible = (this.btnDel.Visible = (this.btnSort.Visible = false));
			}
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00008200 File Offset: 0x00006400
		private void Bind()
		{
			this.AspNetPager1.RecordCount = this.bllCommentItems.GetRecordCount(this.GetWhere());
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList("DA_ZD_CommentItems", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", this.GetWhere(), "SchoolColumnId,OrderId,ModifyTime desc,CreateTime desc", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00008270 File Offset: 0x00006470
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(" SchoolColumnId={0} ", this.Area_Basic1.CurrentColumnId);
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and Name like '%{0}%'", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000061 RID: 97 RVA: 0x000082DD File Offset: 0x000064DD
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000062 RID: 98 RVA: 0x000082E5 File Offset: 0x000064E5
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000063 RID: 99 RVA: 0x000082F0 File Offset: 0x000064F0
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					this.modelCommentItems = this.bllCommentItems.GetModel(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
					if (this.modelCommentItems != null)
					{
						this.bllCommentItems.Delete(this.modelCommentItems.ID);
					}
				}
			}
			this.Bind();
		}

		// Token: 0x06000064 RID: 100 RVA: 0x000083C4 File Offset: 0x000065C4
		public string GetSchoolName(string strSchoolId)
		{
			string result = string.Empty;
			if (!string.IsNullOrEmpty(strSchoolId))
			{
				YunEdu.Model.BM_Areas model = new YunEdu.BLL.BM_Areas().GetModel(int.Parse(strSchoolId));
				if (model != null)
				{
					result = model.AreaName;
				}
			}
			return result;
		}

		// Token: 0x06000065 RID: 101 RVA: 0x000083FC File Offset: 0x000065FC
		protected void btnSort_Click(object sender, EventArgs e)
		{
			int value = 0;
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				this.modelCommentItems = this.bllCommentItems.GetModel((Guid)this.gvInfo.DataKeys[gridViewRow.RowIndex][0]);
				if (this.modelCommentItems != null)
				{
					TextBox textBox = (TextBox)gridViewRow.FindControl("txtOrder");
					if (int.TryParse(textBox.Text, out value))
					{
						this.modelCommentItems.OrderId = new int?(value);
						this.bllCommentItems.Update(this.modelCommentItems);
					}
				}
			}
			this.Bind();
		}

		// Token: 0x04000079 RID: 121
		private YunEdu.Model.BM_Areas modelBM = new YunEdu.Model.BM_Areas();

		// Token: 0x0400007A RID: 122
		private YunEdu.BLL.BM_Areas bllBM = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400007B RID: 123
		private XSDA.BLL.DA_ZD_CommentItems bllCommentItems = new XSDA.BLL.DA_ZD_CommentItems();

		// Token: 0x0400007C RID: 124
		private XSDA.Model.DA_ZD_CommentItems modelCommentItems = new XSDA.Model.DA_ZD_CommentItems();

		// Token: 0x0400007D RID: 125
		protected HtmlForm form1;

		// Token: 0x0400007E RID: 126
		protected Panel PnlAdminTop;

		// Token: 0x0400007F RID: 127
		protected Area_Basic Area_Basic1;

		// Token: 0x04000080 RID: 128
		protected TextBox txtKeywords;

		// Token: 0x04000081 RID: 129
		protected Button btnSearch;

		// Token: 0x04000082 RID: 130
		protected CustomValidator CustomValidator1;

		// Token: 0x04000083 RID: 131
		protected GridView gvInfo;

		// Token: 0x04000084 RID: 132
		protected Panel pnlPage;

		// Token: 0x04000085 RID: 133
		protected AspNetPager AspNetPager1;

		// Token: 0x04000086 RID: 134
		protected Panel pnlButtons;

		// Token: 0x04000087 RID: 135
		protected CheckBox chkAll1;

		// Token: 0x04000088 RID: 136
		protected Button btnDel;

		// Token: 0x04000089 RID: 137
		protected HtmlInputButton btnAdd;

		// Token: 0x0400008A RID: 138
		protected Button btnSort;
	}
}
