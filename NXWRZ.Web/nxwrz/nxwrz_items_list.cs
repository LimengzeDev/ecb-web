using System;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NXWRZ.BLL;
using NXWRZ.Common;
using NXWRZ.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace NXWRZ.Web.nxwrz
{
	// Token: 0x02000015 RID: 21
	public class nxwrz_items_list : AdminCommonJC
	{
		// Token: 0x06000078 RID: 120 RVA: 0x0000DDCC File Offset: 0x0000BFCC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["BracketId"]))
			{
				Guid.TryParse(base.Request.QueryString["BracketId"], out this.BracketId);
			}
			if (!base.IsPostBack)
			{
				this.BindGrade();
				this.BindDropDownList();
				if (this.ddlGrade.Items.Count >= 2)
				{
					this.ddlGrade.Items[1].Selected = true;
				}
				this.Bind();
			}
			if (this.BracketId != Guid.Empty)
			{
				this.btnAdd.Visible = false;
			}
		}

		// Token: 0x06000079 RID: 121 RVA: 0x0000DE78 File Offset: 0x0000C078
		public void Bind()
		{
			string where = this.GetWhere();
			string text = "nxwrz_items  ";
			string showField = " *";
			string orderField = "GradeCode,Category, OrderId";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x0600007A RID: 122 RVA: 0x0000DEE8 File Offset: 0x0000C0E8
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("1=1 and ColumnId='" + base.modelAreaUser.ColumnID + "'");
			stringBuilder.AppendFormat(" and (GradeCode='{0}' or GradeCode='')", DataSecurity.FilteSQLStrAll(this.ddlGrade.SelectedValue));
			if (this.ddlItemType.SelectedValue.Trim() != "")
			{
				stringBuilder.AppendFormat(" and  ItemType='{0}' ", DataSecurity.FilteSQLStrAll(this.ddlItemType.SelectedValue.Trim()));
			}
			if (this.ddlCategory.SelectedValue.Trim() != "")
			{
				stringBuilder.AppendFormat(" and  Category='{0}' ", DataSecurity.FilteSQLStrAll(this.ddlCategory.SelectedValue.Trim()));
			}
			if (!string.IsNullOrEmpty(this.txtSearch.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and charindex('{0}',Description)>0 ", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600007B RID: 123 RVA: 0x0000DFF0 File Offset: 0x0000C1F0
		public void BindGrade()
		{
			YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
			if (jc_TermInfos != null)
			{
				string schoolYear = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear;
				if (!string.IsNullOrEmpty(schoolYear))
				{
					DataTable dataSource = new YunEdu.BLL.JC_GradeInfos().GetList(0, string.Concat(new object[]
					{
						" SchoolColumnId='",
						base.modelAreaUser.ColumnID,
						"' AND SchoolYear='",
						schoolYear,
						"'"
					}), "OrderId").Tables[0];
					this.ddlGrade.DataSource = dataSource;
					this.ddlGrade.DataValueField = "GradeCode";
					this.ddlGrade.DataTextField = "GradeName";
					this.ddlGrade.DataBind();
					this.ddlGrade.Items.Insert(0, new ListItem("全年级", ""));
				}
			}
		}

		// Token: 0x0600007C RID: 124 RVA: 0x0000E0FE File Offset: 0x0000C2FE
		public void BindDropDownList()
		{
			CommonEnum.DropDownList(this.ddlItemType, typeof(CommonEnum.ItemType), true);
			CommonEnum.DropDownList(this.ddlCategory, typeof(CommonEnum.Category), true);
		}

		// Token: 0x0600007D RID: 125 RVA: 0x0000E12C File Offset: 0x0000C32C
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600007E RID: 126 RVA: 0x0000E134 File Offset: 0x0000C334
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600007F RID: 127 RVA: 0x0000E13C File Offset: 0x0000C33C
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.model_items = this.bll_items.GetModel(new Guid(dataRowView["Id"].ToString()));
				if (this.model_items != null)
				{
					Label label = (Label)e.Row.FindControl("lblGrade");
					DataTable dataTable = this.bll_Dic.GetList("DictTypeId=40 AND DictValue='" + this.model_items.GradeCode + "'").Tables[0];
					if (dataTable.Rows.Count > 0 && dataTable != null)
					{
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							label.Text = dataRow["DictText"].ToString();
						}
					}
					if (this.model_items.GradeCode == "")
					{
						label.Text = "全年级";
					}
					if (!string.IsNullOrEmpty(this.model_items.ItemType.ToString()))
					{
						Label label2 = (Label)e.Row.FindControl("lblItemType");
						label2.Text = new CommonEnum().GetItemType_Description(this.model_items.ItemType.ToString());
					}
					if (!string.IsNullOrEmpty(this.model_items.Category.ToString()))
					{
						Label label3 = (Label)e.Row.FindControl("lblCategory");
						label3.Text = new CommonEnum().GetCategory_Value_Description(this.model_items.Category.ToString());
					}
				}
				LinkButton linkButton = (LinkButton)e.Row.FindControl("btnDelete");
				linkButton.CommandArgument = e.Row.RowIndex.ToString();
				if (this.bll_bracket_item.ExistsByItem(new Guid(dataRowView["Id"].ToString())))
				{
					linkButton.Attributes.Add("onclick", "return confirm('存在分档细则！是否连其一同删除?');");
				}
				else if (this.bllReports.ExistsByItem(new Guid(dataRowView["Id"].ToString())))
				{
					linkButton.CommandName = "NoDel";
					linkButton.Attributes.Add("onclick", "return confirm('该项目已经在使用！存在打分记录不可删除');");
				}
				else
				{
					linkButton.Attributes.Add("onclick", "return confirm('该操作不可恢复！是否删除?');");
				}
				bool flag = (bool)DataBinder.Eval(e.Row.DataItem, "IsSta");
				ImageButton imageButton = e.Row.FindControl("imgbtnEnable") as ImageButton;
				if (imageButton != null)
				{
					if (!flag)
					{
						imageButton.ToolTip = "点击添加到考核报表";
						imageButton.OnClientClick = "return confirm('确认添加 该项目？请慎重选择');";
					}
					else
					{
						imageButton.ToolTip = "点击取消添加到考核报表";
						imageButton.OnClientClick = "return confirm('确认取消 该项目？请慎重选择');";
					}
				}
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("btnTranche");
				HyperLink hyperLink2 = (HyperLink)e.Row.FindControl("btnEdit");
				if (this.BracketId == Guid.Empty)
				{
					hyperLink.Visible = false;
					return;
				}
				linkButton.Visible = false;
				hyperLink2.Visible = false;
			}
		}

		// Token: 0x06000080 RID: 128 RVA: 0x0000E4A4 File Offset: 0x0000C6A4
		protected void imgbtnEnable_Command(object sender, CommandEventArgs e)
		{
			if (!string.IsNullOrEmpty(e.CommandArgument.ToString()))
			{
				this.model_items = this.bll_items.GetModel(new Guid(e.CommandArgument.ToString()));
				if (this.model_items != null && !this.model_items.IsSta)
				{
					this.model_items.IsSta = true;
					this.bll_items.Update(this.model_items);
					this.Bind();
					return;
				}
				if (this.model_items != null && this.model_items.IsSta)
				{
					this.model_items.IsSta = false;
					this.bll_items.Update(this.model_items);
					this.Bind();
				}
			}
		}

		// Token: 0x06000081 RID: 129 RVA: 0x0000E55C File Offset: 0x0000C75C
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "btnDelete")
			{
				int index = Convert.ToInt32(e.CommandArgument);
				string g = this.gvInfo.DataKeys[index][0].ToString();
				if (this.bll_items.Delete(new Guid(g)))
				{
					this.Bind();
					return;
				}
				MessageBox.Show(this, "删除出错!");
			}
		}

		// Token: 0x040000D3 RID: 211
		private NXWRZ.Model.nxwrz_items model_items = new NXWRZ.Model.nxwrz_items();

		// Token: 0x040000D4 RID: 212
		private NXWRZ.BLL.nxwrz_items bll_items = new NXWRZ.BLL.nxwrz_items();

		// Token: 0x040000D5 RID: 213
		private NXWRZ.Model.nxwrz_bracket_item model_bracket_item = new NXWRZ.Model.nxwrz_bracket_item();

		// Token: 0x040000D6 RID: 214
		private NXWRZ.BLL.nxwrz_bracket_item bll_bracket_item = new NXWRZ.BLL.nxwrz_bracket_item();

		// Token: 0x040000D7 RID: 215
		private NXWRZ.BLL.nxwrz_records bllReports = new NXWRZ.BLL.nxwrz_records();

		// Token: 0x040000D8 RID: 216
		private YunEdu.Model.Site_Dictionary model_Dic = new YunEdu.Model.Site_Dictionary();

		// Token: 0x040000D9 RID: 217
		private YunEdu.BLL.Site_Dictionary bll_Dic = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x040000DA RID: 218
		public Guid BracketId = Guid.Empty;

		// Token: 0x040000DB RID: 219
		protected HtmlForm form1;

		// Token: 0x040000DC RID: 220
		protected Panel PnlButtons;

		// Token: 0x040000DD RID: 221
		protected DropDownList ddlGrade;

		// Token: 0x040000DE RID: 222
		protected DropDownList ddlItemType;

		// Token: 0x040000DF RID: 223
		protected DropDownList ddlCategory;

		// Token: 0x040000E0 RID: 224
		protected TextBox txtSearch;

		// Token: 0x040000E1 RID: 225
		protected Button btnSearch;

		// Token: 0x040000E2 RID: 226
		protected HtmlInputButton btnAdd;

		// Token: 0x040000E3 RID: 227
		protected GridView gvInfo;

		// Token: 0x040000E4 RID: 228
		protected AspNetPager AspNetPager1;
	}
}
