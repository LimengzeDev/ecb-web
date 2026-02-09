using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace OA.Web.oa.FlowManager
{
	// Token: 0x020000F4 RID: 244
	public class Receive_list : AdminCommonJC
	{
		// Token: 0x060005B1 RID: 1457 RVA: 0x00071805 File Offset: 0x0006FA05
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.BindDdl();
				this.Bind();
			}
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x0007181C File Offset: 0x0006FA1C
		public void BindDdl()
		{
			DataTable dataSource = this.bll_category.GetList(" 1=1 ").Tables[0];
			this.ddlCategory.DataSource = dataSource;
			this.ddlCategory.DataValueField = "Id";
			this.ddlCategory.DataTextField = "value";
			this.ddlCategory.DataBind();
			this.ddlCategory.Items.Insert(0, new ListItem("==请选择==", "0"));
			DataTable dataSource2 = this.bll_approveFlow.GetList("1=1").Tables[0];
			this.ddlFlow.DataSource = dataSource2;
			this.ddlFlow.DataValueField = "Id";
			this.ddlFlow.DataTextField = "FlowName";
			this.ddlFlow.DataBind();
			this.ddlFlow.Items.Insert(0, new ListItem("==请选择==", "0"));
			foreach (object obj in Enum.GetValues(typeof(CommonEnum.ApplyStatus)))
			{
				CommonEnum.ApplyStatus applyStatus = (CommonEnum.ApplyStatus)obj;
				ListItemCollection items = this.ddlSuatus.Items;
				string description = EnumDescription.GetDescription(applyStatus);
				int num = (int)applyStatus;
				items.Add(new ListItem(description, num.ToString()));
			}
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x0007198C File Offset: 0x0006FB8C
		public void Bind()
		{
			string text = "OA_Flow_ApplyInfo a ";
			string showField = "*";
			string orderField = "Applilertime DESC";
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = YunEdu.Common.GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = YunEdu.Common.GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x000719FC File Offset: 0x0006FBFC
		public string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder(string.Concat(new object[]
			{
				" a.Status<>6 and a.ColumnId<>",
				base.modelAreaUser.ColumnID,
				"  and (exists(select * from OA_Flow_InApproval  where  OA_Flow_InApproval.FlowCode = a.FlowCode  and a.FlowGroupId  = OA_Flow_InApproval.FlowGroupId and  OA_Flow_InApproval.applyId = a.Id  and  CHARINDEX('",
				base.UserId,
				"',OA_Flow_InApproval.CheckUser)>0 ) or exists( select * from OA_Flow_ApprovalRecord d where  d.CheckId  =a.Id  and d.Lasteditor  = '",
				base.UserId,
				"' ))"
			}));
			if (this.ddlCategory.SelectedValue != "0")
			{
				this.model_category = this.bll_category.GetModel(int.Parse(this.ddlCategory.SelectedValue));
				if (this.model_category != null)
				{
					stringBuilder.Append(" and a.Applytype ='" + this.model_category.code + "'");
				}
			}
			if (this.ddlFlow.SelectedValue != "0")
			{
				stringBuilder.Append(" and a.FlowGroupId ='" + new Guid(this.ddlFlow.SelectedValue) + "'");
			}
			if (this.ddlSuatus.SelectedValue != "0")
			{
				stringBuilder.Append(" and a.Status ='" + this.ddlSuatus.SelectedValue + "'");
			}
			if (!string.IsNullOrEmpty(this.txtStart.Text.Trim()))
			{
				stringBuilder.Append(" and a.Applilertime >='" + this.txtStart.Text.Trim() + "'");
			}
			if (!string.IsNullOrEmpty(this.txtEnd.Text.Trim()))
			{
				stringBuilder.Append(" and a.Applilertime <'" + Convert.ToDateTime(this.txtEnd.Text.Trim()).AddDays(1.0) + "'");
			}
			if (this.txtKeywords.Text.Trim() != "")
			{
				stringBuilder.AppendFormat(" and CHARINDEX('{0}',a.ApplyNo)>0 ", OA.Common.DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x00071C14 File Offset: 0x0006FE14
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x00071C1C File Offset: 0x0006FE1C
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.modelApplyInfo = this.bllApplyInfo.GetModel(new Guid(dataRowView["Id"].ToString()));
				if (this.modelApplyInfo != null)
				{
					Label label = (Label)e.Row.FindControl("lblTitle");
					this.model_user = this.bll_user.GetModel(this.modelApplyInfo.Appliler);
					if (this.model_user != null)
					{
						DataTable dataTable = this.bll_category.GetList(" code =" + this.modelApplyInfo.Applytype).Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							label.Text = string.Concat(new object[]
							{
								this.model_user.CName,
								"的",
								dataTable.Rows[0]["value"],
								"申请"
							});
						}
					}
					Label label2 = (Label)e.Row.FindControl("lblStatus");
					label2.Text = CommonEnum.GetApplyStatusDescription(this.modelApplyInfo.Status);
					if (this.modelApplyInfo.Status == Convert.ToString(4))
					{
						label2.Text = "流程结束";
					}
					string[] array = this.bll_checkusing.getcheckUser(this.modelApplyInfo.FlowGroupId, this.modelApplyInfo.FlowCode, this.modelApplyInfo.Id);
					Label label3 = (Label)e.Row.FindControl("lblNode");
					label3.Text = array[0];
					HyperLink hyperLink = (HyperLink)e.Row.FindControl("btncheck");
					if (this.modelApplyInfo.Status == Convert.ToString(2))
					{
						hyperLink.Visible = true;
					}
					if (this.modelApplyInfo.Status == Convert.ToString(3) && new OA.BLL.OA_Flow_ApprovalRecord().GetRecordCount(string.Concat(new object[]
					{
						"CheckId='",
						this.modelApplyInfo.Id,
						"' AND  Lasteditor='",
						base.UserId,
						"' AND Flowcode='",
						this.modelApplyInfo.FlowCode,
						"'"
					})) <= 0 && this.bll_checkusing.GetRecordCount(string.Concat(new object[]
					{
						"CHARINDEX('",
						base.UserId,
						"',CheckUser)>0 AND FlowGroupId='",
						this.modelApplyInfo.FlowGroupId,
						"' AND FlowCode='",
						this.modelApplyInfo.FlowCode,
						"'"
					})) > 0)
					{
						hyperLink.Visible = true;
					}
				}
			}
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x00071F17 File Offset: 0x00070117
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x04000AEB RID: 2795
		private OA.BLL.OA_Flow_ApplyInfo bllApplyInfo = new OA.BLL.OA_Flow_ApplyInfo();

		// Token: 0x04000AEC RID: 2796
		private OA.Model.OA_Flow_ApplyInfo modelApplyInfo = new OA.Model.OA_Flow_ApplyInfo();

		// Token: 0x04000AED RID: 2797
		private YunEdu.Model.aspnet_Membership model_user = new YunEdu.Model.aspnet_Membership();

		// Token: 0x04000AEE RID: 2798
		private YunEdu.BLL.aspnet_Membership bll_user = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04000AEF RID: 2799
		private OA.Model.OA_Flow_Category model_category = new OA.Model.OA_Flow_Category();

		// Token: 0x04000AF0 RID: 2800
		private OA.BLL.OA_Flow_Category bll_category = new OA.BLL.OA_Flow_Category();

		// Token: 0x04000AF1 RID: 2801
		private OA.BLL.OA_Flow_InApproval bll_checkusing = new OA.BLL.OA_Flow_InApproval();

		// Token: 0x04000AF2 RID: 2802
		private OA.BLL.OA_Flow bll_approveFlow = new OA.BLL.OA_Flow();

		// Token: 0x04000AF3 RID: 2803
		protected HtmlForm form1;

		// Token: 0x04000AF4 RID: 2804
		protected Panel Panel1;

		// Token: 0x04000AF5 RID: 2805
		protected Label lblCategory;

		// Token: 0x04000AF6 RID: 2806
		protected DropDownList ddlCategory;

		// Token: 0x04000AF7 RID: 2807
		protected Label lblFlow;

		// Token: 0x04000AF8 RID: 2808
		protected DropDownList ddlFlow;

		// Token: 0x04000AF9 RID: 2809
		protected Label lblSuatus;

		// Token: 0x04000AFA RID: 2810
		protected DropDownList ddlSuatus;

		// Token: 0x04000AFB RID: 2811
		protected TextBox txtStart;

		// Token: 0x04000AFC RID: 2812
		protected TextBox txtEnd;

		// Token: 0x04000AFD RID: 2813
		protected TextBox txtKeywords;

		// Token: 0x04000AFE RID: 2814
		protected Button btnSearch;

		// Token: 0x04000AFF RID: 2815
		protected GridView gvInfo;

		// Token: 0x04000B00 RID: 2816
		protected AspNetPager AspNetPager1;
	}
}
