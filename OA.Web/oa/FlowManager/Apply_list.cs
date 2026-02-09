using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using OA.BLL;
using OA.Common;
using OA.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace OA.Web.oa.FlowManager
{
	// Token: 0x020000EF RID: 239
	public class Apply_list : AdminCommonJC
	{
		// Token: 0x06000589 RID: 1417 RVA: 0x0006FDC7 File Offset: 0x0006DFC7
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.BindDropDowns();
				this.BindData();
			}
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x0006FDE0 File Offset: 0x0006DFE0
		private void BindDropDowns()
		{
			DataTable dt = this.bll_category.GetList("1=1").Tables[0];
			YunEdu.Common.GetRecordByPageOrder.BindDropDownList(this.ddlCategory, dt, "code<>'6'", "value", "Id", "请选择", "");
			this.GetFlows();
			CommonEnum.DropDownList(this.ddlStatus, typeof(CommonEnum.ApplyStatus));
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x0006FE4C File Offset: 0x0006E04C
		private void GetFlows()
		{
			string strWhere = "1=1";
			if (!string.IsNullOrEmpty(this.ddlCategory.SelectedValue))
			{
				strWhere = "CategoryId='" + this.ddlCategory.SelectedValue + "'";
			}
			DataTable dataTable = this.bll_flow.GetList(strWhere).Tables[0];
			DataTable dataTable2 = dataTable.Clone();
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				YunEdu.BLL.JC_TeacherDept jc_TeacherDept = new YunEdu.BLL.JC_TeacherDept();
				DataSet teacherDepts = jc_TeacherDept.GetTeacherDepts(base.UserName);
				List<string> list = new List<string>();
				if (teacherDepts != null && teacherDepts.Tables[0].Rows.Count > 0)
				{
					foreach (object obj in teacherDepts.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						list.Add(dataRow["ID"].ToString());
					}
				}
				foreach (object obj2 in dataTable.Rows)
				{
					DataRow dataRow2 = (DataRow)obj2;
					bool flag = false;
					string value = dataRow2["Range"].ToString();
					if (!string.IsNullOrEmpty(value))
					{
						List<OA_Flow_Range> list2 = JsonConvert.DeserializeObject<List<OA_Flow_Range>>(value);
						foreach (OA_Flow_Range oa_Flow_Range in list2)
						{
							if (base.UserId.ToLower().Equals(oa_Flow_Range.userid.ToLower()))
							{
								flag = true;
								break;
							}
							if (list.Contains(oa_Flow_Range.deptId))
							{
								flag = true;
								break;
							}
							if (string.IsNullOrEmpty(oa_Flow_Range.deptId) && string.IsNullOrEmpty(oa_Flow_Range.userid) && oa_Flow_Range.columnid.Equals(base.modelAreaUser.ColumnID.ToString()))
							{
								flag = true;
								break;
							}
						}
					}
					if (flag)
					{
						dataTable2.Rows.Add(dataRow2.ItemArray);
					}
				}
			}
			YunEdu.Common.GetRecordByPageOrder.BindDropDownList(this.ddlFlow, dataTable2, "", "FlowName", "Id", "请选择", "");
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x00070100 File Offset: 0x0006E300
		private void BindData()
		{
			string text = "OA_Flow_ApplyInfo a left join aspnet_Membership b on a.Appliler=b.UserId left join OA_Flow c on a.FlowGroupId=c.Id left join OA_Flow_Category d on a.Applytype=d.code";
			string showField = "a.Id,a.ApplyNo,a.ColumnId,a.ColumnPath,a.Appliler,b.CName,a.Applilertime,c.FlowName,d.value CategoryName,a.FlowGroupId,a.FlowCode,a.Status,a.IsSued";
			string orderField = "a.Applilertime desc";
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = YunEdu.Common.GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = YunEdu.Common.GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x00070170 File Offset: 0x0006E370
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("a.ColumnId={0}", base.modelAreaUser.ColumnID);
			stringBuilder.AppendFormat(" and a.Appliler='{0}' and Applytype<>'{1}'", base.UserId, "6");
			if (!string.IsNullOrEmpty(this.ddlCategory.SelectedValue))
			{
				stringBuilder.Append(" and d.Id ='" + this.ddlCategory.SelectedValue + "'");
			}
			if (!string.IsNullOrEmpty(this.ddlFlow.SelectedValue))
			{
				stringBuilder.Append(" and a.FlowGroupId ='" + this.ddlFlow.SelectedValue + "'");
			}
			if (this.ddlStatus.SelectedValue != "-1")
			{
				stringBuilder.Append(" and a.Status ='" + this.ddlStatus.SelectedValue + "'");
			}
			if (!string.IsNullOrEmpty(this.txtStart.Text.Trim()))
			{
				DateTime minValue = DateTime.MinValue;
				if (DateTime.TryParse(this.txtStart.Text.Trim(), out minValue))
				{
					stringBuilder.Append(" and a.Applilertime>=cast('" + minValue.AddDays(-1.0).ToString("yyyy-MM-dd 23:59:59") + "' as DateTime)");
				}
			}
			if (!string.IsNullOrEmpty(this.txtEnd.Text.Trim()))
			{
				DateTime minValue2 = DateTime.MinValue;
				if (DateTime.TryParse(this.txtEnd.Text.Trim(), out minValue2))
				{
					stringBuilder.Append(" and a.Applilertime<=cast('" + minValue2.ToString("yyyy-MM-dd 23:59:59") + "' as DateTime)");
				}
			}
			if (!string.IsNullOrEmpty(this.txtNo.Text.Trim()))
			{
				stringBuilder.Append(" and CHARINDEX('" + OA.Common.DataSecurity.FilteSQLStr(this.txtNo.Text.Trim()) + "',ApplyNo)>0");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x0007035D File Offset: 0x0006E55D
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x00070365 File Offset: 0x0006E565
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x00070370 File Offset: 0x0006E570
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			int index = int.Parse(e.CommandArgument.ToString());
			Guid id = new Guid(this.gvInfo.DataKeys[index].Value.ToString());
			if (e.CommandName == "Del")
			{
				bool flag = this.bll_flow_applyInfo.DeleteApplyInfo(id);
				if (flag)
				{
					YunEdu.Common.MessageBox.ResponseScript(this, "showTips('true','删除成功！',1);");
				}
				else
				{
					YunEdu.Common.MessageBox.ResponseScript(this, "showTips('false','删除失败！',2);");
				}
				this.BindData();
			}
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x000703F0 File Offset: 0x0006E5F0
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				LinkButton linkButton = (LinkButton)e.Row.FindControl("btnDel");
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("btnEdit");
				HyperLink hyperLink2 = (HyperLink)e.Row.FindControl("btnIssued");
				Label label = (Label)e.Row.FindControl("lblTitle");
				Label label2 = (Label)e.Row.FindControl("lblCheckUser");
				Label label3 = (Label)e.Row.FindControl("lblStatus");
				linkButton.CommandArgument = e.Row.RowIndex.ToString();
				string text = dataRowView["Status"].ToString();
				if (text == 6.ToString())
				{
					hyperLink.Visible = true;
					linkButton.Visible = true;
				}
				else if (text == 4.ToString() && dataRowView["IsSued"] != null && dataRowView["IsSued"].ToString() == "0")
				{
					hyperLink2.Visible = true;
				}
				label.Text = dataRowView["CName"].ToString() + "的" + dataRowView["CategoryName"].ToString() + "申请";
				string[] array = this.bll_flow_inApproval.getcheckUser(new Guid(dataRowView["FlowGroupId"].ToString()), dataRowView["FlowCode"].ToString(), new Guid(dataRowView["Id"].ToString()));
				label2.Text = array[0];
				label3.Text = CommonEnum.GetApplyStatusDescription(text);
			}
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x000705CE File Offset: 0x0006E7CE
		protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.GetFlows();
			this.BindData();
		}

		// Token: 0x04000AAC RID: 2732
		private OA.BLL.OA_Flow_Category bll_category = new OA.BLL.OA_Flow_Category();

		// Token: 0x04000AAD RID: 2733
		private OA.BLL.OA_Flow bll_flow = new OA.BLL.OA_Flow();

		// Token: 0x04000AAE RID: 2734
		private OA.BLL.OA_Flow_ApplyInfo bll_flow_applyInfo = new OA.BLL.OA_Flow_ApplyInfo();

		// Token: 0x04000AAF RID: 2735
		private OA.BLL.OA_Flow_InApproval bll_flow_inApproval = new OA.BLL.OA_Flow_InApproval();

		// Token: 0x04000AB0 RID: 2736
		protected HtmlForm form1;

		// Token: 0x04000AB1 RID: 2737
		protected DropDownList ddlCategory;

		// Token: 0x04000AB2 RID: 2738
		protected DropDownList ddlFlow;

		// Token: 0x04000AB3 RID: 2739
		protected DropDownList ddlStatus;

		// Token: 0x04000AB4 RID: 2740
		protected TextBox txtStart;

		// Token: 0x04000AB5 RID: 2741
		protected TextBox txtEnd;

		// Token: 0x04000AB6 RID: 2742
		protected TextBox txtNo;

		// Token: 0x04000AB7 RID: 2743
		protected Button btnSearch;

		// Token: 0x04000AB8 RID: 2744
		protected HtmlInputButton btnAdd;

		// Token: 0x04000AB9 RID: 2745
		protected GridView gvInfo;

		// Token: 0x04000ABA RID: 2746
		protected AspNetPager AspNetPager1;
	}
}
