using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NXWRZ.BLL;
using NXWRZ.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace NXWRZ.Web.nxwrz
{
	// Token: 0x0200000F RID: 15
	public class nxwrz_bracket : AdminCommonJC
	{
		// Token: 0x06000056 RID: 86 RVA: 0x0000BDBD File Offset: 0x00009FBD
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.BindgvData();
			}
			this.BindItem();
		}

		// Token: 0x06000057 RID: 87 RVA: 0x0000BDD4 File Offset: 0x00009FD4
		public void BindgvData()
		{
			string strWhere = this.GetStrWhere();
			this.AspNetPager1.RecordCount = this.bll_Bracket.GetRecordCount(strWhere);
			this.gvData.DataSource = this.bll_Bracket.GetListByPage(this.GetStrWhere(), " CreateTime", (this.AspNetPager1.CurrentPageIndex - 1) * this.AspNetPager1.PageSize + 1, this.AspNetPager1.CurrentPageIndex * this.AspNetPager1.PageSize);
			this.gvData.DataBind();
		}

		// Token: 0x06000058 RID: 88 RVA: 0x0000BE60 File Offset: 0x0000A060
		private string GetStrWhere()
		{
			return " ColumnId='" + base.modelAreaUser.ColumnID + "'";
		}

		// Token: 0x06000059 RID: 89 RVA: 0x0000BE90 File Offset: 0x0000A090
		public void BindItem()
		{
			DataTable dataTable = this.bll_Bracket.GetList(" ColumnId='" + base.modelAreaUser.ColumnID + "'  ORDER BY  CreateTime").Tables[0];
			if (dataTable.Rows.Count > 0 && dataTable != null)
			{
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					this.ddlBreacket.Items.Add(new ListItem(string.Concat(dataRow["Name"]), string.Concat(dataRow["Id"])));
					this.ddlBreackets.Items.Add(new ListItem(string.Concat(dataRow["Name"]), string.Concat(dataRow["Id"])));
				}
			}
		}

		// Token: 0x0600005A RID: 90 RVA: 0x0000BF9C File Offset: 0x0000A19C
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			if (this.txt_Name.Text.Trim() != "")
			{
				if (this.bll_Bracket.ExistsByName(this.txt_Name.Text.Trim(), base.modelAreaUser.ColumnID, Guid.Empty))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "mgs", "<script> alert('规则名 已存在!请修改'); </script>");
					return;
				}
				this.model_Bracket = new NXWRZ.Model.nxwrz_bracket();
				this.model_Bracket.Name = this.txt_Name.Text.Trim();
				this.model_Bracket.ColumnId = new int?(Convert.ToInt32(base.modelAreaUser.ColumnID.ToString()));
				this.model_Bracket.ColumnPath = base.modelAreaUser.ColumnPath;
				this.model_Bracket.Creator = new Guid(base.UserId.ToString());
				this.model_Bracket.CreateTime = new DateTime?(DateTime.Now);
				if (this.bll_Bracket.Add(this.model_Bracket))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "mgs", "<script> alert('添加成功!'); </script>");
					this.BindgvData();
					return;
				}
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "mgs", "<script> alert('添加失败!请稍后重试'); </script>");
			}
		}

		// Token: 0x0600005B RID: 91 RVA: 0x0000C0F8 File Offset: 0x0000A2F8
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvData.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					Guid id = new Guid(this.gvData.DataKeys[gridViewRow.RowIndex][0].ToString());
					this.bll_Bracket.Delete(id);
				}
			}
			this.BindgvData();
		}

		// Token: 0x0600005C RID: 92 RVA: 0x0000C1AC File Offset: 0x0000A3AC
		protected void gvData_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
		{
			this.gvData.EditIndex = -1;
			this.BindgvData();
		}

		// Token: 0x0600005D RID: 93 RVA: 0x0000C1C0 File Offset: 0x0000A3C0
		protected void gvData_RowEditing(object sender, GridViewEditEventArgs e)
		{
			this.gvData.EditIndex = e.NewEditIndex;
			this.BindgvData();
		}

		// Token: 0x0600005E RID: 94 RVA: 0x0000C1DC File Offset: 0x0000A3DC
		protected void gvData_RowUpdating(object sender, GridViewUpdateEventArgs e)
		{
			Guid id = new Guid(this.gvData.DataKeys[e.RowIndex].Values[0].ToString());
			string name = ((TextBox)this.gvData.Rows[e.RowIndex].FindControl("txtName")).Text.Trim();
			if (this.bll_Bracket.ExistsByName(name, base.modelAreaUser.ColumnID, id))
			{
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "mgs", "<script> alert('规则名 已存在!请修改'); </script>");
			}
			else
			{
				this.model_Bracket = this.bll_Bracket.GetModel(id);
				this.model_Bracket.Name = name;
				this.bll_Bracket.Update(this.model_Bracket);
			}
			this.gvData.EditIndex = -1;
			this.BindgvData();
		}

		// Token: 0x0600005F RID: 95 RVA: 0x0000C2BF File Offset: 0x0000A4BF
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindgvData();
		}

		// Token: 0x06000060 RID: 96 RVA: 0x0000C2C8 File Offset: 0x0000A4C8
		protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow && !string.IsNullOrEmpty(this.gvData.DataKeys[e.Row.RowIndex][0].ToString()))
			{
				Guid id = new Guid(this.gvData.DataKeys[e.Row.RowIndex][0].ToString());
				this.model_Bracket = this.bll_Bracket.GetModel(id);
				if (this.model_Bracket != null)
				{
					this.model_Member = this.bll_Member.GetModel(this.model_Bracket.Creator);
					if (this.model_Member != null)
					{
						Label label = (Label)e.Row.FindControl("lbl_Creator");
						label.Text = this.model_Member.CName;
					}
					Label label2 = (Label)e.Row.FindControl("lbl_DateTime");
					label2.Text = string.Format("{0:yyyy-MM-dd}", this.model_Bracket.CreateTime);
				}
			}
		}

		// Token: 0x06000061 RID: 97 RVA: 0x0000C3E4 File Offset: 0x0000A5E4
		protected void btnConfirm_Click(object sender, EventArgs e)
		{
			DataTable dataTable = this.bll_Breack_Item.GetList(" BracketId='" + this.ddlBreacket.Value + "'").Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				Guid bracketId = new Guid(this.ddlBreackets.Value);
				this.bll_Breack_Item.DeleteByBrackEd(bracketId);
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					this.model_Breack_Item = new NXWRZ.Model.nxwrz_bracket_item();
					this.model_Breack_Item.ItemId = new Guid(dataRow["ItemId"].ToString());
					this.model_Breack_Item.ColumnId = new int?(base.modelAreaUser.ColumnID);
					this.model_Breack_Item.ColumnPath = base.modelAreaUser.ColumnPath;
					this.model_Breack_Item.BracketId = bracketId;
					this.model_Breack_Item.Rate = new int?(Convert.ToInt32(dataRow["Rate"]));
					this.model_Breack_Item.Score = new int?(Convert.ToInt32(dataRow["Score"]));
					this.model_Breack_Item.Creator = new Guid(base.UserId);
					this.model_Breack_Item.CreateTime = new DateTime?(DateTime.Now);
					this.bll_Breack_Item.Add(this.model_Breack_Item);
				}
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "mgs", "<script> alert('复制成功'); </script>");
				return;
			}
			base.ClientScript.RegisterClientScriptBlock(base.GetType(), "mgs", "<script> alert('当前规则没有分档，不可复制'); </script>");
		}

		// Token: 0x04000081 RID: 129
		private NXWRZ.Model.nxwrz_bracket model_Bracket = new NXWRZ.Model.nxwrz_bracket();

		// Token: 0x04000082 RID: 130
		private NXWRZ.BLL.nxwrz_bracket bll_Bracket = new NXWRZ.BLL.nxwrz_bracket();

		// Token: 0x04000083 RID: 131
		private NXWRZ.Model.nxwrz_bracket_item model_Breack_Item = new NXWRZ.Model.nxwrz_bracket_item();

		// Token: 0x04000084 RID: 132
		private NXWRZ.BLL.nxwrz_bracket_item bll_Breack_Item = new NXWRZ.BLL.nxwrz_bracket_item();

		// Token: 0x04000085 RID: 133
		private YunEdu.Model.aspnet_Membership model_Member = new YunEdu.Model.aspnet_Membership();

		// Token: 0x04000086 RID: 134
		private YunEdu.BLL.aspnet_Membership bll_Member = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04000087 RID: 135
		protected HtmlForm form1;

		// Token: 0x04000088 RID: 136
		protected Panel pnlAdminTop;

		// Token: 0x04000089 RID: 137
		protected TextBox txt_Name;

		// Token: 0x0400008A RID: 138
		protected Button btnAdd;

		// Token: 0x0400008B RID: 139
		protected Button btnDel;

		// Token: 0x0400008C RID: 140
		protected HtmlSelect ddlBreacket;

		// Token: 0x0400008D RID: 141
		protected HtmlSelect ddlBreackets;

		// Token: 0x0400008E RID: 142
		protected Button btnConfirm;

		// Token: 0x0400008F RID: 143
		protected Panel PnlList;

		// Token: 0x04000090 RID: 144
		protected GridView gvData;

		// Token: 0x04000091 RID: 145
		protected AspNetPager AspNetPager1;
	}
}
