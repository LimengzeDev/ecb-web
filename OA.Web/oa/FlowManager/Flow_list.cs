using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using OA.BLL;
using OA.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace OA.Web.oa.FlowManager
{
	// Token: 0x020000F2 RID: 242
	public class Flow_list : AdminCommonJC
	{
		// Token: 0x060005A6 RID: 1446 RVA: 0x000713E7 File Offset: 0x0006F5E7
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.BindDropDowns();
				this.BindData();
			}
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x00071400 File Offset: 0x0006F600
		private void BindDropDowns()
		{
			DataTable dt = this.bll_category.GetList("1=1").Tables[0];
			GetRecordByPageOrder.BindDropDownList(this.ddlCategory, dt, "", "value", "Id", "请选择", "");
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x00071450 File Offset: 0x0006F650
		private void BindData()
		{
			string text = "OA_Flow a left join OA_Flow_Category b on a.CategoryId=b.Id";
			string showField = "a.*,b.value CategoryName";
			string orderField = "a.Id";
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x000714C0 File Offset: 0x0006F6C0
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("a.ColumnId={0}", base.modelAreaUser.ColumnID);
			if (!string.IsNullOrEmpty(this.ddlCategory.SelectedValue))
			{
				stringBuilder.AppendFormat(" and a.CategoryId='{0}'", this.ddlCategory.SelectedValue);
			}
			if (!string.IsNullOrEmpty(this.ddlMode.SelectedValue))
			{
				stringBuilder.AppendFormat(" and a.Mode='{0}'", this.ddlMode.SelectedValue);
			}
			if (!string.IsNullOrEmpty(this.txtKeyword.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and a.FlowName like '%{0}%'", DataSecurity.FilteSQLStrAll(this.txtKeyword.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060005AA RID: 1450 RVA: 0x0007157F File Offset: 0x0006F77F
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x00071587 File Offset: 0x0006F787
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x00071590 File Offset: 0x0006F790
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				LinkButton linkButton = (LinkButton)e.Row.FindControl("btnDel");
				Label label = (Label)e.Row.FindControl("lblRange");
				Label label2 = (Label)e.Row.FindControl("lblMode");
				linkButton.CommandArgument = e.Row.RowIndex.ToString();
				if (this.bll_applyInfo.GetRecordCount("FlowGroupId='" + dataRowView["ID"].ToString() + "'") == 0)
				{
					linkButton.Visible = true;
				}
				string text = dataRowView["Range"].ToString();
				string text2 = string.Empty;
				if (text != "")
				{
					List<OA_Flow_Range> list = JsonConvert.DeserializeObject<List<OA_Flow_Range>>(text);
					foreach (OA_Flow_Range oa_Flow_Range in list)
					{
						text2 = text2 + oa_Flow_Range.name + ",";
					}
					if (text2.Length > 0)
					{
						text2 = text2.Substring(0, text2.Length - 1);
					}
				}
				label.Text = text2;
				label.Attributes["title"] = text2;
				if (dataRowView["Mode"].ToString() == "0")
				{
					label2.Text = "自由流程";
					return;
				}
				label2.Text = "固定流程";
			}
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x0007173C File Offset: 0x0006F93C
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			int index = int.Parse(e.CommandArgument.ToString());
			Guid id = new Guid(this.gvInfo.DataKeys[index].Value.ToString());
			if (e.CommandName == "Del")
			{
				bool flag = this.bll_flow.DeleteFlow(id);
				if (flag)
				{
					MessageBox.ResponseScript(this, "showTips('true','删除成功！',1);");
				}
				else
				{
					MessageBox.ResponseScript(this, "showTips('false','删除失败！',2);");
				}
				this.BindData();
			}
		}

		// Token: 0x04000ADE RID: 2782
		private OA.BLL.OA_Flow_Category bll_category = new OA.BLL.OA_Flow_Category();

		// Token: 0x04000ADF RID: 2783
		private OA.BLL.OA_Flow_ApplyInfo bll_applyInfo = new OA.BLL.OA_Flow_ApplyInfo();

		// Token: 0x04000AE0 RID: 2784
		private OA.BLL.OA_Flow bll_flow = new OA.BLL.OA_Flow();

		// Token: 0x04000AE1 RID: 2785
		private YunEdu.BLL.JC_Department bll_dept = new YunEdu.BLL.JC_Department();

		// Token: 0x04000AE2 RID: 2786
		private YunEdu.BLL.aspnet_Membership bll_membership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04000AE3 RID: 2787
		protected HtmlForm form1;

		// Token: 0x04000AE4 RID: 2788
		protected DropDownList ddlCategory;

		// Token: 0x04000AE5 RID: 2789
		protected DropDownList ddlMode;

		// Token: 0x04000AE6 RID: 2790
		protected TextBox txtKeyword;

		// Token: 0x04000AE7 RID: 2791
		protected Button btnSearch;

		// Token: 0x04000AE8 RID: 2792
		protected HtmlInputButton btnAdd;

		// Token: 0x04000AE9 RID: 2793
		protected GridView gvInfo;

		// Token: 0x04000AEA RID: 2794
		protected AspNetPager AspNetPager1;
	}
}
