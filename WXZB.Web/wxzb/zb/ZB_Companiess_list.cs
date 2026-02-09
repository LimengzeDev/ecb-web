using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace WXZB.Web.wxzb.zb
{
	// Token: 0x02000065 RID: 101
	public class ZB_Companiess_list : AdminCommonJC
	{
		// Token: 0x0600025C RID: 604 RVA: 0x0002D1BC File Offset: 0x0002B3BC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.RoleLevel.Contains(3.ToString()))
			{
				throw new Exception("您没有县级管理员权限！");
			}
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0002D20C File Offset: 0x0002B40C
		private void Bind()
		{
			this.gvInfo.Columns[0].Visible = this.btnDel.Visible;
			this.AspNetPager1.RecordCount = this.bllCompaniess.GetRecordCount(this.GetWhere());
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList("ZB_Companiess", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", this.GetWhere(), "IsChecked,IsPassed,CreateTime desc", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0002D2A4 File Offset: 0x0002B4A4
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("ColumnId=" + base.modelAreaUser.ColumnID);
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				stringBuilder.AppendFormat(" AND(charindex('{0}',Name)>0 OR charindex('{0}',UserName)>0 OR charindex('{0}',OrgCode)>0)", this.txtKeywords.Text.Trim());
			}
			if (!string.IsNullOrEmpty(this.txtPhone.Text.Trim()))
			{
				stringBuilder.AppendFormat(" AND(charindex('{0}',ContactPhone)>0 OR charindex('{0}',MobilePhone)>0)", this.txtPhone.Text.Trim());
			}
			if (!string.IsNullOrEmpty(this.ddlCheck.SelectedValue))
			{
				stringBuilder.AppendFormat(" AND IsChecked='{0}'", this.ddlCheck.SelectedValue);
			}
			if (!string.IsNullOrEmpty(this.ddlPass.SelectedValue))
			{
				stringBuilder.AppendFormat(" AND IsPassed='{0}'", this.ddlPass.SelectedValue);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0002D3A4 File Offset: 0x0002B5A4
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0002D3AE File Offset: 0x0002B5AE
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0002D3B8 File Offset: 0x0002B5B8
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				RadioButton radioButton = (RadioButton)gridViewRow.FindControl("chkItem1");
				if (radioButton != null && radioButton.Checked)
				{
					this.modelCompaniess = this.bllCompaniess.GetModel(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
					if (this.modelCompaniess != null && this.bllCompaniess.Delete(this.modelCompaniess.Id))
					{
						if (!string.IsNullOrEmpty(this.modelCompaniess.OrgCodeImg) && File.Exists(base.Server.MapPath(this.modelCompaniess.OrgCodeImg)))
						{
							File.Delete(base.Server.MapPath(this.modelCompaniess.OrgCodeImg));
						}
						if (!string.IsNullOrEmpty(this.modelCompaniess.BusinessLicenceImg) && File.Exists(base.Server.MapPath(this.modelCompaniess.BusinessLicenceImg)))
						{
							File.Delete(base.Server.MapPath(this.modelCompaniess.BusinessLicenceImg));
						}
						new YunEdu.BLL.aspnet_Users().Delete(AdminCommonJC.ApplicationName, this.modelCompaniess.UserId);
					}
					this.Bind();
					break;
				}
			}
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0002D590 File Offset: 0x0002B790
		protected void btnStopAccount_Command(object sender, CommandEventArgs e)
		{
			if (!string.IsNullOrEmpty(e.CommandArgument.ToString()))
			{
				this.modelCompaniess = this.bllCompaniess.GetModel(new Guid(e.CommandArgument.ToString()));
				if (this.modelCompaniess != null)
				{
					this.modelCompaniess.IsPassed = false;
					this.bllCompaniess.Update(this.modelCompaniess);
					YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(this.modelCompaniess.UserId);
					if (model != null)
					{
						model.IsLockedOut = true;
						new YunEdu.BLL.aspnet_Membership().Update(model);
					}
					this.Bind();
					MessageBox.ResponseScript(this, "layer.msg(\"停用成功.\",{ icon: 6 });");
				}
			}
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0002D650 File Offset: 0x0002B850
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				Control control = e.Row.FindControl("btnCheck");
				LinkButton linkButton = e.Row.FindControl("btnStopAccount") as LinkButton;
				if (control != null && !(bool)dataRowView["IsPassed"])
				{
					control.Visible = true;
				}
				else if (linkButton != null && (bool)dataRowView["IsPassed"])
				{
					linkButton.Visible = true;
					linkButton.CommandArgument = dataRowView["Id"].ToString();
				}
				e.Row.Cells[0].Visible = this.gvInfo.Columns[0].Visible;
			}
		}

		// Token: 0x0400052C RID: 1324
		private WXZB.Model.ZB_Companiess modelCompaniess = new WXZB.Model.ZB_Companiess();

		// Token: 0x0400052D RID: 1325
		private WXZB.BLL.ZB_Companiess bllCompaniess = new WXZB.BLL.ZB_Companiess();

		// Token: 0x0400052E RID: 1326
		protected HtmlForm form1;

		// Token: 0x0400052F RID: 1327
		protected Panel PnlAdminTop;

		// Token: 0x04000530 RID: 1328
		protected DropDownList ddlCheck;

		// Token: 0x04000531 RID: 1329
		protected DropDownList ddlPass;

		// Token: 0x04000532 RID: 1330
		protected TextBox txtKeywords;

		// Token: 0x04000533 RID: 1331
		protected TextBox txtPhone;

		// Token: 0x04000534 RID: 1332
		protected Button btnSearch;

		// Token: 0x04000535 RID: 1333
		protected GridView gvInfo;

		// Token: 0x04000536 RID: 1334
		protected Panel pnlButtons;

		// Token: 0x04000537 RID: 1335
		protected AspNetPager AspNetPager1;

		// Token: 0x04000538 RID: 1336
		protected Button btnDel;
	}
}
