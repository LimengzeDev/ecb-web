using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ClassBrand.BLL;
using ClassBrand.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.Common;

namespace ClassBrand.Web.ClassBrand
{
	// Token: 0x02000020 RID: 32
	public class ecb_reboot_config_list : AdminCommonJC
	{
		// Token: 0x060000CF RID: 207 RVA: 0x0000C804 File Offset: 0x0000AA04
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				CommonEnum.DropDownList(this.ddlWeekDay, typeof(CommonEnum.WeekDay));
				this.ddlGradeBind();
				this.Bind();
			}
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x0000C844 File Offset: 0x0000AA44
		public string getImage(int Value)
		{
			string result = "false";
			if (Value == 1)
			{
				result = "true";
			}
			return result;
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x0000C870 File Offset: 0x0000AA70
		public string getImageUrl(int Value)
		{
			string result = "false";
			if (Value == 1)
			{
				result = "true";
			}
			return result;
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x0000C89C File Offset: 0x0000AA9C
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

		// Token: 0x060000D3 RID: 211 RVA: 0x0000C910 File Offset: 0x0000AB10
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("1=1");
			if (this.ddlWeekDay.SelectedValue != "")
			{
				stringBuilder.AppendFormat(" and a.WeekId={0}", this.ddlWeekDay.SelectedValue.Trim());
			}
			if (this.ddlGrade.SelectedValue != "-1")
			{
				stringBuilder.AppendFormat(" and a.GradeId='{0}'", this.ddlGrade.SelectedValue.Trim());
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x0000C9A8 File Offset: 0x0000ABA8
		private void ddlGradeBind()
		{
			DataTable dataSource = this.bll_classbrands.GetGradeList(base.modelAreaUser.ColumnPath).Tables[0];
			this.ddlGrade.DataSource = dataSource;
			this.ddlGrade.DataValueField = "ID";
			this.ddlGrade.DataTextField = "GradeName";
			this.ddlGrade.DataBind();
			this.ddlGrade.Items.Insert(0, new ListItem("==请选择==", "-1"));
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x0000CA34 File Offset: 0x0000AC34
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x0000CA3E File Offset: 0x0000AC3E
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x0000CA48 File Offset: 0x0000AC48
		protected void btnDelSelect_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvData.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					Guid id = Guid.Parse(this.gvData.DataKeys[gridViewRow.RowIndex][0].ToString());
					this.model_reboot = this.bll_reboot.GetModel(id);
					if (this.model_reboot != null)
					{
						if (this.bll_reboot.Delete(id))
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

		// Token: 0x060000D8 RID: 216 RVA: 0x0000CB68 File Offset: 0x0000AD68
		protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				this.model_reboot = this.bll_reboot.GetModel(Guid.Parse(dataRowView["Id"].ToString()));
				if (this.model_reboot.BootTime != null)
				{
					Label label = (Label)e.Row.FindControl("lblBootTime");
					label.Text = this.model_reboot.BootTime.Value.ToString("HH:mm");
				}
				if (this.model_reboot.OffTime != null)
				{
					Label label2 = (Label)e.Row.FindControl("lblOffTime");
					label2.Text = this.model_reboot.OffTime.Value.ToString("HH:mm");
				}
			}
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x0000CC7F File Offset: 0x0000AE7F
		protected void ddlGrade_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x04000171 RID: 369
		private ClassBrand.BLL.ecb_reboot_config bll_reboot = new ClassBrand.BLL.ecb_reboot_config();

		// Token: 0x04000172 RID: 370
		private ClassBrand.Model.ecb_reboot_config model_reboot = new ClassBrand.Model.ecb_reboot_config();

		// Token: 0x04000173 RID: 371
		private ClassBrand.BLL.ecb_classbrands bll_classbrands = new ClassBrand.BLL.ecb_classbrands();

		// Token: 0x04000174 RID: 372
		protected HtmlForm form1;

		// Token: 0x04000175 RID: 373
		protected HtmlGenericControl container;

		// Token: 0x04000176 RID: 374
		protected Panel PnlList1;

		// Token: 0x04000177 RID: 375
		protected Panel pnlAdminMB;

		// Token: 0x04000178 RID: 376
		protected Panel pnlMb;

		// Token: 0x04000179 RID: 377
		protected DropDownList ddlGrade;

		// Token: 0x0400017A RID: 378
		protected DropDownList ddlWeekDay;

		// Token: 0x0400017B RID: 379
		protected Button btnSearch;

		// Token: 0x0400017C RID: 380
		protected HtmlInputButton btnAdd;

		// Token: 0x0400017D RID: 381
		protected Button btnDelete;

		// Token: 0x0400017E RID: 382
		protected GridView gvData;

		// Token: 0x0400017F RID: 383
		protected Panel pnlPage;

		// Token: 0x04000180 RID: 384
		protected AspNetPager AspNetPager1;
	}
}
