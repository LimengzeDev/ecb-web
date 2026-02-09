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
	// Token: 0x02000006 RID: 6
	public class jspj_model_level : AdminCommonJC
	{
		// Token: 0x0600001F RID: 31 RVA: 0x000049DC File Offset: 0x00002BDC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.RoleLevel.Contains(1.ToString()))
			{
				throw new Exception("你没有超级管理权限");
			}
			if (!base.IsPostBack)
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlModel, new JSSurvey.BLL.jspj_model().GetList("").Tables[0], "", "name", "id", "请选择", "");
				this.Bind();
			}
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00004A60 File Offset: 0x00002C60
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			if (this.gvInfo.Rows.Count == 0)
			{
				this.btnDel.Visible = false;
			}
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00004AA0 File Offset: 0x00002CA0
		private void Bind()
		{
			base.CheckIsHistory(false);
			this.AspNetPager1.RecordCount = this.bllModel_Level.GetRecordCount(this.GetWhere());
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList("jspj_model_level", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", this.GetWhere(), "ModelId,SortId", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00004B1C File Offset: 0x00002D1C
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("1=1");
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and charindex('{0}',name)>0 ", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			if (!string.IsNullOrEmpty(this.ddlModel.SelectedValue))
			{
				stringBuilder.AppendLine(" and ModelId='" + this.ddlModel.SelectedValue + "'");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00004BB2 File Offset: 0x00002DB2
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00004BBC File Offset: 0x00002DBC
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00004BC8 File Offset: 0x00002DC8
		protected void btnDel_Click(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					this.modelModel_Level = this.bllModel_Level.GetModel(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
					if (this.modelModel_Level != null)
					{
						this.bllModel_Level.Delete(this.modelModel_Level.Id);
					}
				}
			}
			this.Bind();
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00004CC8 File Offset: 0x00002EC8
		protected void btnSort_Click(object sender, EventArgs e)
		{
			int sortId = 0;
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				this.modelModel_Level = this.bllModel_Level.GetModel((Guid)this.gvInfo.DataKeys[gridViewRow.RowIndex][0]);
				if (this.modelModel_Level != null)
				{
					TextBox textBox = (TextBox)gridViewRow.FindControl("txtOrder");
					if (int.TryParse(textBox.Text, out sortId))
					{
						this.modelModel_Level.SortId = sortId;
						this.bllModel_Level.Update(this.modelModel_Level);
					}
				}
			}
			this.Bind();
		}

		// Token: 0x04000020 RID: 32
		private JSSurvey.BLL.jspj_model_level bllModel_Level = new JSSurvey.BLL.jspj_model_level();

		// Token: 0x04000021 RID: 33
		private JSSurvey.Model.jspj_model_level modelModel_Level = new JSSurvey.Model.jspj_model_level();

		// Token: 0x04000022 RID: 34
		protected HtmlForm form1;

		// Token: 0x04000023 RID: 35
		protected Panel pnlSearch;

		// Token: 0x04000024 RID: 36
		protected DropDownList ddlModel;

		// Token: 0x04000025 RID: 37
		protected TextBox txtKeywords;

		// Token: 0x04000026 RID: 38
		protected Button btnSearch;

		// Token: 0x04000027 RID: 39
		protected HtmlInputButton btnAdd;

		// Token: 0x04000028 RID: 40
		protected Button btnDel;

		// Token: 0x04000029 RID: 41
		protected Button btnSort;

		// Token: 0x0400002A RID: 42
		protected GridView gvInfo;

		// Token: 0x0400002B RID: 43
		protected Panel pnlButtons;

		// Token: 0x0400002C RID: 44
		protected AspNetPager AspNetPager1;
	}
}
