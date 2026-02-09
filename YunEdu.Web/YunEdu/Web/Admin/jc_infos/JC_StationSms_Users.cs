using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000064 RID: 100
	public class JC_StationSms_Users : AdminCommonJC
	{
		// Token: 0x06000263 RID: 611 RVA: 0x0002CFB8 File Offset: 0x0002B1B8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]) && Guid.TryParse(base.Request.QueryString["id"], out this.StationId))
			{
				if (!base.IsPostBack)
				{
					this.InitData();
					return;
				}
			}
			else
			{
				MessageBox.Show(this, "参数错误");
			}
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0002D020 File Offset: 0x0002B220
		private void InitData()
		{
			this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_StationSMS_Users", this._strWhere, null);
			DataSet list = GetRecordByPageOrder.GetList("JC_StationSMS_Users", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", this._strWhere, "Cname", null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0002D098 File Offset: 0x0002B298
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000266 RID: 614 RVA: 0x0002D0A0 File Offset: 0x0002B2A0
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0002D0A8 File Offset: 0x0002B2A8
		private void GetWhere()
		{
			this._strWhere = "StationID='" + this.StationId.ToString() + "'";
			if (this.ddlIsRead.SelectedValue != "")
			{
				this._strWhere = this._strWhere + "and IsRead=" + this.ddlIsRead.SelectedValue;
			}
		}

		// Token: 0x06000268 RID: 616 RVA: 0x0002D114 File Offset: 0x0002B314
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				LinkButton linkButton = (LinkButton)e.Row.FindControl("lnbBack");
				linkButton.CommandArgument = e.Row.RowIndex.ToString();
				linkButton.Attributes.Add("onclick", "return confirm('是否确认撤回信息?');");
				Label label = (Label)e.Row.FindControl("lblRead");
				if (DataBinder.Eval(e.Row.DataItem, "IsRead").ToString().ToLower() == "true")
				{
					label.Text = "已阅";
					label.Attributes.Add("class", "read");
					return;
				}
				label.Text = "未读";
				label.Attributes.Add("class", "noread");
			}
		}

		// Token: 0x06000269 RID: 617 RVA: 0x0002D1F8 File Offset: 0x0002B3F8
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "Back")
			{
				int index = int.Parse(e.CommandArgument.ToString());
				string g = this.gvInfo.DataKeys[index][0].ToString();
				if (this.bllSmsUsers.Delete(new Guid(g)))
				{
					this.InitData();
					return;
				}
				MessageBox.Show(this, "撤回失败");
			}
		}

		// Token: 0x040004E5 RID: 1253
		private JC_StationSMS_Users bllSmsUsers = new JC_StationSMS_Users();

		// Token: 0x040004E6 RID: 1254
		private string _strWhere = string.Empty;

		// Token: 0x040004E7 RID: 1255
		private Guid StationId;

		// Token: 0x040004E8 RID: 1256
		protected HtmlForm form1;

		// Token: 0x040004E9 RID: 1257
		protected DropDownList ddlIsRead;

		// Token: 0x040004EA RID: 1258
		protected Button btnSearch;

		// Token: 0x040004EB RID: 1259
		protected GridView gvInfo;

		// Token: 0x040004EC RID: 1260
		protected HiddenField hidSchoolId;

		// Token: 0x040004ED RID: 1261
		protected Panel pnlPage;

		// Token: 0x040004EE RID: 1262
		protected AspNetPager AspNetPager1;
	}
}
