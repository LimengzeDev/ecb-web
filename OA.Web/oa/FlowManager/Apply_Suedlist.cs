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
	// Token: 0x020000F0 RID: 240
	public class Apply_Suedlist : AdminCommonJC
	{
		// Token: 0x06000594 RID: 1428 RVA: 0x00070610 File Offset: 0x0006E810
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.BindDropDowns();
				this.BindData();
			}
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x00070626 File Offset: 0x0006E826
		private void BindDropDowns()
		{
			this.GetFlows();
			CommonEnum.DropDownList(this.ddlStatus, typeof(CommonEnum.ApplyStatus));
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x00070644 File Offset: 0x0006E844
		private void GetFlows()
		{
			string strWhere = "CategoryId IN (SELECT Id FROM dbo.OA_Flow_Category WHERE code=6)";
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

		// Token: 0x06000597 RID: 1431 RVA: 0x000708CC File Offset: 0x0006EACC
		private void BindData()
		{
			string text = "OA_Flow_ApplyInfo a left join aspnet_Membership b on a.Appliler=b.UserId left join OA_Flow c on a.FlowGroupId=c.Id left join OA_Flow_Category d on a.Applytype=d.code";
			string showField = "a.Id,a.ApplyNo,a.ColumnId,a.ColumnPath,a.Appliler,b.CName,a.Applilertime,c.FlowName,d.value CategoryName,a.FlowGroupId,a.FlowCode,a.Status";
			string orderField = "a.Applilertime desc";
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = YunEdu.Common.GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = YunEdu.Common.GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x0007093C File Offset: 0x0006EB3C
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("a.ColumnId={0}", base.modelAreaUser.ColumnID);
			stringBuilder.AppendFormat(" AND FlowGroupId IN (SELECT Id FROM dbo.OA_Flow WHERE CategoryId IN (SELECT ID FROM dbo.OA_Flow_Category WHERE code=6))", new object[0]);
			stringBuilder.AppendFormat(" and a.Appliler='{0}'", base.UserId);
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

		// Token: 0x06000599 RID: 1433 RVA: 0x00070B03 File Offset: 0x0006ED03
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x00070B0B File Offset: 0x0006ED0B
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x00070B14 File Offset: 0x0006ED14
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				Label label = (Label)e.Row.FindControl("lblTitle");
				Label label2 = (Label)e.Row.FindControl("lblCheckUser");
				Label label3 = (Label)e.Row.FindControl("lblStatus");
				string text = dataRowView["Status"].ToString();
				label.Text = dataRowView["CName"].ToString() + "的" + dataRowView["CategoryName"].ToString() + "申请";
				string[] array = this.bll_flow_inApproval.getcheckUser(new Guid(dataRowView["FlowGroupId"].ToString()), dataRowView["FlowCode"].ToString(), new Guid(dataRowView["Id"].ToString()));
				label2.Text = array[0];
				label3.Text = CommonEnum.GetApplyStatusDescription(text);
				if (text == Convert.ToString(4))
				{
					label3.Text = "流程结束";
				}
			}
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x00070C44 File Offset: 0x0006EE44
		protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.GetFlows();
			this.BindData();
		}

		// Token: 0x04000ABB RID: 2747
		private OA.BLL.OA_Flow_Category bll_category = new OA.BLL.OA_Flow_Category();

		// Token: 0x04000ABC RID: 2748
		private OA.BLL.OA_Flow bll_flow = new OA.BLL.OA_Flow();

		// Token: 0x04000ABD RID: 2749
		private OA.BLL.OA_Flow_ApplyInfo bll_flow_applyInfo = new OA.BLL.OA_Flow_ApplyInfo();

		// Token: 0x04000ABE RID: 2750
		private OA.BLL.OA_Flow_InApproval bll_flow_inApproval = new OA.BLL.OA_Flow_InApproval();

		// Token: 0x04000ABF RID: 2751
		protected HtmlForm form1;

		// Token: 0x04000AC0 RID: 2752
		protected DropDownList ddlFlow;

		// Token: 0x04000AC1 RID: 2753
		protected DropDownList ddlStatus;

		// Token: 0x04000AC2 RID: 2754
		protected TextBox txtStart;

		// Token: 0x04000AC3 RID: 2755
		protected TextBox txtEnd;

		// Token: 0x04000AC4 RID: 2756
		protected TextBox txtNo;

		// Token: 0x04000AC5 RID: 2757
		protected Button btnSearch;

		// Token: 0x04000AC6 RID: 2758
		protected GridView gvInfo;

		// Token: 0x04000AC7 RID: 2759
		protected AspNetPager AspNetPager1;
	}
}
