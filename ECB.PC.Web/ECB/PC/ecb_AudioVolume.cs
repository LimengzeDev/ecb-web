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
	// Token: 0x02000005 RID: 5
	public class ecb_AudioVolume : AdminCommonJC
	{
		// Token: 0x0600000F RID: 15 RVA: 0x00002A58 File Offset: 0x00000C58
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.Bind();
			}
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002A7C File Offset: 0x00000C7C
		public void Bind()
		{
			string where = this.GetWhere();
			string text = "ecb_AudioVolume ";
			string showField = " Id,ColumnId,ColumnPath,case when ConfigType=1 then '上课时间' when ConfigType=2 then '下课时间' when ConfigType=3 then '自定义' end as ConfigName,CONVERT(CHAR(5),BootTime,24) BootTime, CONVERT(CHAR(5), OffTime, 24) OffTime,Volume ";
			string orderField = " ConfigType,BootTime DESC ";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002AF0 File Offset: 0x00000CF0
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("ColumnId =" + base.modelAreaUser.ColumnID.ToString());
			bool flag = this.ddlConfigType.SelectedValue != "-1";
			if (flag)
			{
				stringBuilder.Append(" and ConfigType='" + this.ddlConfigType.SelectedValue + "'");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002B67 File Offset: 0x00000D67
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002B67 File Offset: 0x00000D67
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002B74 File Offset: 0x00000D74
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			bool flag = e.CommandName == "Del";
			if (flag)
			{
				int index = Convert.ToInt32(e.CommandArgument);
				string g = this.gvInfo.DataKeys[index][0].ToString();
				new ECB.PC.BLL.ecb_reboot_time().DeletebyRule(new Guid(g));
				this.bllAudioVolume.Delete(new Guid(g));
				new ECB.PC.BLL.ecb_reboot_once().Delete(new Guid(g));
				this.Bind();
			}
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002BFC File Offset: 0x00000DFC
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			bool flag = e.Row.RowType == DataControlRowType.DataRow;
			if (flag)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				LinkButton linkButton = (LinkButton)e.Row.FindControl("btnDel");
				linkButton.CommandArgument = e.Row.RowIndex.ToString();
				linkButton.Attributes.Add("onclick", "return _confirm()");
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002B67 File Offset: 0x00000D67
		protected void ddlConfigType_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002B67 File Offset: 0x00000D67
		protected void btnSearch_Click1(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x04000021 RID: 33
		private ECB.PC.Model.ecb_AudioVolume modelAudioVolume = new ECB.PC.Model.ecb_AudioVolume();

		// Token: 0x04000022 RID: 34
		private ECB.PC.BLL.ecb_AudioVolume bllAudioVolume = new ECB.PC.BLL.ecb_AudioVolume();

		// Token: 0x04000023 RID: 35
		protected HtmlForm form1;

		// Token: 0x04000024 RID: 36
		protected Panel pnlAdminMB;

		// Token: 0x04000025 RID: 37
		protected Panel pnlMb;

		// Token: 0x04000026 RID: 38
		protected DropDownList ddlConfigType;

		// Token: 0x04000027 RID: 39
		protected Button btnSearch;

		// Token: 0x04000028 RID: 40
		protected HtmlInputButton btnAdd;

		// Token: 0x04000029 RID: 41
		protected GridView gvInfo;

		// Token: 0x0400002A RID: 42
		protected Panel pnlPage;

		// Token: 0x0400002B RID: 43
		protected AspNetPager AspNetPager1;
	}
}
