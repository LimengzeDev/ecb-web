using System;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using JSSurvey.BLL;
using JSSurvey.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.Common;

namespace JSSurvey.Web.JSSurvey
{
	// Token: 0x02000007 RID: 7
	public class jspj_model_list : AdminCommonJC
	{
		// Token: 0x06000028 RID: 40 RVA: 0x00004DF0 File Offset: 0x00002FF0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.RoleLevel.Contains(1.ToString()))
			{
				throw new Exception("你没有超级管理权限");
			}
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00004E38 File Offset: 0x00003038
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			if (this.gvInfo.Rows.Count == 0)
			{
				this.btnDel.Visible = false;
			}
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00004E78 File Offset: 0x00003078
		private void Bind()
		{
			base.CheckIsHistory(false);
			this.AspNetPager1.RecordCount = this.bllModel.GetRecordCount(this.GetWhere());
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList("jspj_model", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", this.GetWhere(), "name", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00004EF4 File Offset: 0x000030F4
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				stringBuilder.AppendFormat("charindex('{0}',name)>0 ", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00004F4E File Offset: 0x0000314E
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00004F58 File Offset: 0x00003158
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00004F64 File Offset: 0x00003164
		protected void btnDel_Click(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					this.bllModel.Delete(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
				}
			}
			this.Bind();
		}

		// Token: 0x0400002D RID: 45
		private JSSurvey.BLL.jspj_model bllModel = new JSSurvey.BLL.jspj_model();

		// Token: 0x0400002E RID: 46
		private JSSurvey.Model.jspj_model modelModel = new JSSurvey.Model.jspj_model();

		// Token: 0x0400002F RID: 47
		protected HtmlForm form1;

		// Token: 0x04000030 RID: 48
		protected Panel pnlSearch;

		// Token: 0x04000031 RID: 49
		protected TextBox txtKeywords;

		// Token: 0x04000032 RID: 50
		protected Button btnSearch;

		// Token: 0x04000033 RID: 51
		protected HtmlInputButton btnAdd;

		// Token: 0x04000034 RID: 52
		protected Button btnDel;

		// Token: 0x04000035 RID: 53
		protected GridView gvInfo;

		// Token: 0x04000036 RID: 54
		protected Panel pnlButton;

		// Token: 0x04000037 RID: 55
		protected AspNetPager AspNetPager1;
	}
}
