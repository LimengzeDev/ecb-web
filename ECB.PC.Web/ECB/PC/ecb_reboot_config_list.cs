using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000050 RID: 80
	public class ecb_reboot_config_list : AdminCommonJC
	{
		// Token: 0x060001FA RID: 506 RVA: 0x00026140 File Offset: 0x00024340
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				CommonEnum.DropDownList(this.ddlWeekDay, typeof(CommonEnum.WeekDay));
				this.ddlGradeBind();
				this.Bind();
			}
		}

		// Token: 0x060001FB RID: 507 RVA: 0x00026184 File Offset: 0x00024384
		public string getImage(int Value)
		{
			string result = "false";
			bool flag = Value == 1;
			if (flag)
			{
				result = "true";
			}
			return result;
		}

		// Token: 0x060001FC RID: 508 RVA: 0x000261B0 File Offset: 0x000243B0
		public string getImageUrl(int Value)
		{
			string result = "false";
			bool flag = Value == 1;
			if (flag)
			{
				result = "true";
			}
			return result;
		}

		// Token: 0x060001FD RID: 509 RVA: 0x000261DC File Offset: 0x000243DC
		private void Bind()
		{
			string where = this.GetWhere();
			string text = "ecb_reboot_config  a  LEFT JOIN dbo.JC_GradeInfos c ON a.GradeId=c.ID ";
			string showField = "a.*,c.GradeName Grade,(CASE WHEN WeekId=1 THEN '星期一' WHEN WeekId=2 THEN '星期二' WHEN WeekId=3 THEN '星期三' WHEN WeekId=4 THEN '星期四' WHEN WeekId=5 THEN '星期五' WHEN WeekId=6 THEN '星期六' WHEN WeekId=7 THEN '星期天' END)AS WeekDay";
			string orderField = " c.OrderId,WeekId";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvData.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvData.DataBind();
		}

		// Token: 0x060001FE RID: 510 RVA: 0x00026250 File Offset: 0x00024450
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("ClassId='00000000-0000-0000-0000-000000000000' ");
			bool flag = this.ddlWeekDay.SelectedValue != "";
			if (flag)
			{
				stringBuilder.AppendFormat(" and a.WeekId={0}", this.ddlWeekDay.SelectedValue.Trim());
			}
			bool flag2 = this.ddlGrade.SelectedValue != "-1";
			if (flag2)
			{
				stringBuilder.AppendFormat(" and a.GradeId='{0}'", this.ddlGrade.SelectedValue.Trim());
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060001FF RID: 511 RVA: 0x000262E4 File Offset: 0x000244E4
		private void ddlGradeBind()
		{
			DataTable dataSource = this.bll_ClassBrands.GetGradeList(base.modelAreaUser.ColumnPath).Tables[0];
			this.ddlGrade.DataSource = dataSource;
			this.ddlGrade.DataValueField = "ID";
			this.ddlGrade.DataTextField = "GradeName";
			this.ddlGrade.DataBind();
			this.ddlGrade.Items.Insert(0, new ListItem("==请选择==", "-1"));
		}

		// Token: 0x06000200 RID: 512 RVA: 0x00026370 File Offset: 0x00024570
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000201 RID: 513 RVA: 0x00026370 File Offset: 0x00024570
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000202 RID: 514 RVA: 0x0002637C File Offset: 0x0002457C
		protected void btnDelSelect_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvData.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				bool flag = checkBox != null && checkBox.Checked;
				if (flag)
				{
					Guid id = Guid.Parse(this.gvData.DataKeys[gridViewRow.RowIndex][0].ToString());
					this.model_reboot = this.bll_reboot.GetModel(id);
					bool flag2 = this.model_reboot != null;
					if (flag2)
					{
						bool flag3 = this.bll_reboot.Delete(id);
						if (flag3)
						{
							MessageBox.ResponseScript(this, "showMessage('true','删除成功！',1)");
						}
						else
						{
							MessageBox.ResponseScript(this, "showMessage('false','删除失败！',0)");
						}
					}
				}
			}
			this.Bind();
		}

		// Token: 0x06000203 RID: 515 RVA: 0x00026488 File Offset: 0x00024688
		protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			bool flag = e.Row.RowType == DataControlRowType.DataRow;
			if (flag)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				this.model_reboot = this.bll_reboot.GetModel(Guid.Parse(dataRowView["Id"].ToString()));
				bool flag2 = this.model_reboot.BootTime != null;
				if (flag2)
				{
					Label label = (Label)e.Row.FindControl("lblBootTime");
					label.Text = this.model_reboot.BootTime.Value.ToString("HH:mm");
				}
				bool flag3 = this.model_reboot.OffTime != null;
				if (flag3)
				{
					Label label2 = (Label)e.Row.FindControl("lblOffTime");
					label2.Text = this.model_reboot.OffTime.Value.ToString("HH:mm");
				}
			}
		}

		// Token: 0x06000204 RID: 516 RVA: 0x00026370 File Offset: 0x00024570
		protected void ddlGrade_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0400045E RID: 1118
		private ECB.PC.BLL.ecb_reboot_config bll_reboot = new ECB.PC.BLL.ecb_reboot_config();

		// Token: 0x0400045F RID: 1119
		private ECB.PC.Model.ecb_reboot_config model_reboot = new ECB.PC.Model.ecb_reboot_config();

		// Token: 0x04000460 RID: 1120
		private ECB.PC.BLL.ecb_ClassBrands bll_ClassBrands = new ECB.PC.BLL.ecb_ClassBrands();

		// Token: 0x04000461 RID: 1121
		protected HtmlForm form1;

		// Token: 0x04000462 RID: 1122
		protected HtmlGenericControl container;

		// Token: 0x04000463 RID: 1123
		protected Panel PnlList1;

		// Token: 0x04000464 RID: 1124
		protected Panel pnlAdminMB;

		// Token: 0x04000465 RID: 1125
		protected Panel pnlMb;

		// Token: 0x04000466 RID: 1126
		protected DropDownList ddlGrade;

		// Token: 0x04000467 RID: 1127
		protected DropDownList ddlWeekDay;

		// Token: 0x04000468 RID: 1128
		protected Button btnSearch;

		// Token: 0x04000469 RID: 1129
		protected HtmlInputButton btnAdd;

		// Token: 0x0400046A RID: 1130
		protected Button btnDelete;

		// Token: 0x0400046B RID: 1131
		protected GridView gvData;

		// Token: 0x0400046C RID: 1132
		protected Panel pnlPage;

		// Token: 0x0400046D RID: 1133
		protected AspNetPager AspNetPager1;
	}
}
