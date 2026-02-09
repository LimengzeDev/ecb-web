using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using TCSBM.BLL;
using TCSBM.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;

namespace TCSBM.Web.tcsbm
{
	// Token: 0x02000008 RID: 8
	public class TCSBM_EnrolItem_list : AdminCommonJC
	{
		// Token: 0x0600002F RID: 47 RVA: 0x00008C24 File Offset: 0x00006E24
		protected void Page_Load(object sender, EventArgs e)
		{
			try
			{
				if (!base.IsPostBack)
				{
					this.BindgvData();
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00008C60 File Offset: 0x00006E60
		private string SetRecordCount()
		{
			string strWhere = this.GetStrWhere();
			this.AspNetPager1.RecordCount = this.bll_EnrolItem.GetRecordCount(strWhere);
			return strWhere;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00008C94 File Offset: 0x00006E94
		public void BindgvData()
		{
			this.SetRecordCount();
			this.gvData.DataSource = this.bll_EnrolItem.GetListByPage(this.GetStrWhere(), " Id", (this.AspNetPager1.CurrentPageIndex - 1) * this.AspNetPager1.PageSize + 1, this.AspNetPager1.CurrentPageIndex * this.AspNetPager1.PageSize);
			this.gvData.DataBind();
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00008D0C File Offset: 0x00006F0C
		private string GetStrWhere()
		{
			return " ColumnId='" + base.modelAreaUser.ColumnID + "'";
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00008D40 File Offset: 0x00006F40
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (this.txt_Name.Text.Trim() != "" && this.txt_Code.Text.Trim() != "")
			{
				this.model_EnrolItem.Name = this.txt_Name.Text.Trim();
				this.model_EnrolItem.Code = this.txt_Code.Text.Trim();
				this.model_EnrolItem.ColumnId = base.modelAreaUser.ColumnID.ToString();
				this.model_EnrolItem.ColumnPath = base.modelAreaUser.ColumnPath;
				if (!this.bll_EnrolItem.Exists(base.modelAreaUser.ColumnID, this.txt_Code.Text.Trim()))
				{
					if (this.bll_EnrolItem.Add(this.model_EnrolItem))
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "mgs", "<script> alert('添加成功!'); </script>");
						this.BindgvData();
					}
					else
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "mgs", "<script> alert('添加失败!请稍后重试'); </script>");
					}
				}
				else
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "mgs", "<script> alert('项目编号已存在'); </script>");
				}
			}
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00008EB3 File Offset: 0x000070B3
		protected void gvData_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
		{
			this.gvData.EditIndex = -1;
			this.BindgvData();
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00008ECA File Offset: 0x000070CA
		protected void gvData_RowEditing(object sender, GridViewEditEventArgs e)
		{
			this.gvData.EditIndex = e.NewEditIndex;
			this.BindgvData();
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00008EE8 File Offset: 0x000070E8
		protected void gvData_RowUpdating(object sender, GridViewUpdateEventArgs e)
		{
			int id = Convert.ToInt32(this.gvData.DataKeys[e.RowIndex].Values[0]);
			string text = ((TextBox)this.gvData.Rows[e.RowIndex].FindControl("txtName")).Text;
			string text2 = ((TextBox)this.gvData.Rows[e.RowIndex].FindControl("txtCode")).Text;
			this.model_EnrolItem = this.bll_EnrolItem.GetModel(id);
			this.model_EnrolItem.Name = text;
			this.model_EnrolItem.Code = text2;
			if (!this.bll_EnrolItem.Exists(base.modelAreaUser.ColumnID, text2))
			{
				this.bll_EnrolItem.Update(this.model_EnrolItem);
			}
			else
			{
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "mgs", "<script> alert('项目编号已存在'); </script>");
			}
			this.gvData.EditIndex = -1;
			this.BindgvData();
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00009002 File Offset: 0x00007202
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindgvData();
		}

		// Token: 0x06000038 RID: 56 RVA: 0x0000900C File Offset: 0x0000720C
		protected void btnDel_Click(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			foreach (object obj in this.gvData.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null)
				{
					if (checkBox.Checked)
					{
						int num = Convert.ToInt32(this.gvData.DataKeys[gridViewRow.RowIndex][0].ToString());
						Label label = gridViewRow.FindControl("lbl_Name") as Label;
						string text = label.Text;
						if (this.bll_EnrolItem.ExistsInTestItem(num))
						{
							base.ClientScript.RegisterClientScriptBlock(base.GetType(), "mgs", "<script> alert('" + text + "存在考试项目，请先清空子项！'); </script>");
							break;
						}
						this.bll_EnrolItem.Delete(num);
					}
				}
			}
			this.BindgvData();
		}

		// Token: 0x04000068 RID: 104
		private TCSBM.BLL.TCSBM_EnrolItem bll_EnrolItem = new TCSBM.BLL.TCSBM_EnrolItem();

		// Token: 0x04000069 RID: 105
		private TCSBM.Model.TCSBM_EnrolItem model_EnrolItem = new TCSBM.Model.TCSBM_EnrolItem();

		// Token: 0x0400006A RID: 106
		protected HtmlForm form1;

		// Token: 0x0400006B RID: 107
		protected Panel pnlAdminTop;

		// Token: 0x0400006C RID: 108
		protected TextBox txt_Name;

		// Token: 0x0400006D RID: 109
		protected TextBox txt_Code;

		// Token: 0x0400006E RID: 110
		protected Button btnAdd;

		// Token: 0x0400006F RID: 111
		protected Button btnDel;

		// Token: 0x04000070 RID: 112
		protected Panel PnlList;

		// Token: 0x04000071 RID: 113
		protected GridView gvData;

		// Token: 0x04000072 RID: 114
		protected AspNetPager AspNetPager1;
	}
}
