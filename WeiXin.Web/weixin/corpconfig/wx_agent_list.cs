using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WeiXin.BLL;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.Common;

namespace WeiXin.Web.weixin.corpconfig
{
	// Token: 0x02000018 RID: 24
	public class wx_agent_list : AdminCommonJC
	{
		// Token: 0x06000079 RID: 121 RVA: 0x00006F68 File Offset: 0x00005168
		protected void Page_Load(object sender, EventArgs e)
		{
			Guid.TryParse(base.Request.QueryString["configId"], out this._configId);
			this.hidConfigId.Value = this._configId.ToString();
			if (!base.IsPostBack)
			{
				this.BindData();
			}
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00006FC0 File Offset: 0x000051C0
		private void BindData()
		{
			string strWhere = "a.ConfigId='" + this._configId + "'";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("wx_agent_config a", strWhere, null);
			DataSet list = GetRecordByPageOrder.GetList("wx_agent_config a", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*", strWhere, "a.AgentId", null);
			this.gvAgentList.DataSource = list;
			this.gvAgentList.DataBind();
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00007043 File Offset: 0x00005243
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0600007C RID: 124 RVA: 0x0000704C File Offset: 0x0000524C
		protected void btnDel_Click(object sender, EventArgs e)
		{
			int num = 0;
			int num2 = 0;
			foreach (object obj in this.gvAgentList.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num2++;
					if (!this.bll_wx_agent.Delete(new Guid(this.gvAgentList.DataKeys[gridViewRow.RowIndex][0].ToString())))
					{
						num++;
					}
				}
			}
			if (num2 == 0)
			{
				MessageBox.Show(this, "请选择要删除的记录！");
				return;
			}
			if (num == 0)
			{
				MessageBox.Show(this, "删除成功！");
			}
			else
			{
				MessageBox.Show(this, "删除失败！");
			}
			this.BindData();
			this.BindData();
		}

		// Token: 0x0600007D RID: 125 RVA: 0x0000713C File Offset: 0x0000533C
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x040000BB RID: 187
		private wx_agent_config bll_wx_agent = new wx_agent_config();

		// Token: 0x040000BC RID: 188
		private Guid _configId = Guid.Empty;

		// Token: 0x040000BD RID: 189
		protected HtmlForm form1;

		// Token: 0x040000BE RID: 190
		protected Button btnSearch;

		// Token: 0x040000BF RID: 191
		protected GridView gvAgentList;

		// Token: 0x040000C0 RID: 192
		protected Panel pnlPage;

		// Token: 0x040000C1 RID: 193
		protected AspNetPager AspNetPager1;

		// Token: 0x040000C2 RID: 194
		protected Panel pnlButtons;

		// Token: 0x040000C3 RID: 195
		protected Button btnDel;

		// Token: 0x040000C4 RID: 196
		protected HtmlInputButton btnAdd;

		// Token: 0x040000C5 RID: 197
		protected HiddenField hidConfigId;
	}
}
