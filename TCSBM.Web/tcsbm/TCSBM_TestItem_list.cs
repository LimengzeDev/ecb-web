using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using TCSBM.BLL;
using TCSBM.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;

namespace TCSBM.Web.tcsbm
{
	// Token: 0x0200000E RID: 14
	public class TCSBM_TestItem_list : AdminCommonJC
	{
		// Token: 0x06000051 RID: 81 RVA: 0x0000AEFC File Offset: 0x000090FC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.BindProject();
				this.BindgvData();
			}
		}

		// Token: 0x06000052 RID: 82 RVA: 0x0000AF24 File Offset: 0x00009124
		private string SetRecordCount()
		{
			string strWhere = this.GetStrWhere();
			this.AspNetPager1.RecordCount = this.bll_TestItem.GetRecordCount(strWhere);
			return strWhere;
		}

		// Token: 0x06000053 RID: 83 RVA: 0x0000AF58 File Offset: 0x00009158
		public void BindgvData()
		{
			base.CheckIsHistory(false);
			this.SetRecordCount();
			this.gvData.DataSource = this.bll_TestItem.GetListByPage(this.GetStrWhere(), " EnrolItemId", (this.AspNetPager1.CurrentPageIndex - 1) * this.AspNetPager1.PageSize + 1, this.AspNetPager1.CurrentPageIndex * this.AspNetPager1.PageSize);
			this.gvData.DataBind();
		}

		// Token: 0x06000054 RID: 84 RVA: 0x0000AFD8 File Offset: 0x000091D8
		public void BindProject()
		{
			DataTable dataTable = this.bll_EnrolItem.GetList("ColumnId='" + base.modelAreaUser.ColumnID + "'").Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				this.ddlProject.DataValueField = "Id";
				this.ddlProject.DataTextField = "Name";
				this.ddlProject.DataSource = dataTable;
				this.ddlProject.DataBind();
			}
			this.ddlProject.Items.Insert(0, new ListItem("=所有项目=", "-1"));
		}

		// Token: 0x06000055 RID: 85 RVA: 0x0000B090 File Offset: 0x00009290
		private string GetStrWhere()
		{
			return " ColumnId='" + base.modelAreaUser.ColumnID + "'";
		}

		// Token: 0x06000056 RID: 86 RVA: 0x0000B0C4 File Offset: 0x000092C4
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (this.txt_Name.Text.Trim() != "" && this.ddlProject.SelectedValue != "-1")
			{
				this.model_TestItem = new TCSBM.Model.TCSBM_TestItem();
				this.model_TestItem.Name = this.txt_Name.Text.Trim();
				this.model_TestItem.EnrolItemId = new int?(Convert.ToInt32(this.ddlProject.SelectedValue));
				this.model_TestItem.ColumnId = new int?(Convert.ToInt32(base.modelAreaUser.ColumnID.ToString()));
				this.model_TestItem.ColumnPath = base.modelAreaUser.ColumnPath;
				if (this.bll_TestItem.Add(this.model_TestItem))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "mgs", "<script> alert('添加成功!'); </script>");
					this.BindgvData();
				}
				else
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "mgs", "<script> alert('添加失败!请稍后重试'); </script>");
				}
			}
		}

		// Token: 0x06000057 RID: 87 RVA: 0x0000B200 File Offset: 0x00009400
		protected void gvData_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
		{
			this.gvData.EditIndex = -1;
			this.BindgvData();
		}

		// Token: 0x06000058 RID: 88 RVA: 0x0000B217 File Offset: 0x00009417
		protected void gvData_RowEditing(object sender, GridViewEditEventArgs e)
		{
			this.gvData.EditIndex = e.NewEditIndex;
			this.BindgvData();
		}

		// Token: 0x06000059 RID: 89 RVA: 0x0000B234 File Offset: 0x00009434
		protected void gvData_RowUpdating(object sender, GridViewUpdateEventArgs e)
		{
			int id = Convert.ToInt32(this.gvData.DataKeys[e.RowIndex].Values[0]);
			string text = ((TextBox)this.gvData.Rows[e.RowIndex].FindControl("txtName")).Text;
			this.model_TestItem = this.bll_TestItem.GetModel(id);
			this.model_TestItem.Name = text;
			this.bll_TestItem.Update(this.model_TestItem);
			this.gvData.EditIndex = -1;
			this.BindgvData();
		}

		// Token: 0x0600005A RID: 90 RVA: 0x0000B2DC File Offset: 0x000094DC
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvData.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null)
				{
					if (checkBox.Checked)
					{
						int id = Convert.ToInt32(this.gvData.DataKeys[gridViewRow.RowIndex][0].ToString());
						this.bll_TestItem.Delete(id);
					}
				}
			}
			this.BindgvData();
		}

		// Token: 0x0600005B RID: 91 RVA: 0x0000B3B0 File Offset: 0x000095B0
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindgvData();
		}

		// Token: 0x0600005C RID: 92 RVA: 0x0000B3BC File Offset: 0x000095BC
		protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				if (!string.IsNullOrEmpty(this.gvData.DataKeys[e.Row.RowIndex][0].ToString()))
				{
					int id = Convert.ToInt32(this.gvData.DataKeys[e.Row.RowIndex][0].ToString());
					this.model_TestItem = this.bll_TestItem.GetModel(id);
					if (this.model_EnrolItem != null)
					{
						this.model_EnrolItem = this.bll_EnrolItem.GetModel(Convert.ToInt32(this.model_TestItem.EnrolItemId));
						if (this.model_EnrolItem != null)
						{
							Label label = (Label)e.Row.FindControl("lbl_ProjectName");
							label.Text = this.model_EnrolItem.Name;
						}
					}
				}
			}
		}

		// Token: 0x040000AC RID: 172
		private TCSBM.BLL.TCSBM_EnrolItem bll_EnrolItem = new TCSBM.BLL.TCSBM_EnrolItem();

		// Token: 0x040000AD RID: 173
		private TCSBM.Model.TCSBM_EnrolItem model_EnrolItem = new TCSBM.Model.TCSBM_EnrolItem();

		// Token: 0x040000AE RID: 174
		private TCSBM.BLL.TCSBM_TestItem bll_TestItem = new TCSBM.BLL.TCSBM_TestItem();

		// Token: 0x040000AF RID: 175
		private TCSBM.Model.TCSBM_TestItem model_TestItem = new TCSBM.Model.TCSBM_TestItem();

		// Token: 0x040000B0 RID: 176
		protected HtmlForm form1;

		// Token: 0x040000B1 RID: 177
		protected Panel pnlAdminTop;

		// Token: 0x040000B2 RID: 178
		protected DropDownList ddlProject;

		// Token: 0x040000B3 RID: 179
		protected TextBox txt_Name;

		// Token: 0x040000B4 RID: 180
		protected Button btnAdd;

		// Token: 0x040000B5 RID: 181
		protected Button btnDel;

		// Token: 0x040000B6 RID: 182
		protected Panel PnlList;

		// Token: 0x040000B7 RID: 183
		protected GridView gvData;

		// Token: 0x040000B8 RID: 184
		protected AspNetPager AspNetPager1;
	}
}
