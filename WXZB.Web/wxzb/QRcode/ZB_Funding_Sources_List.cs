using System;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace WXZB.Web.wxzb.QRcode
{
	// Token: 0x02000016 RID: 22
	public class ZB_Funding_Sources_List : AdminCommonJC
	{
		// Token: 0x0600005C RID: 92 RVA: 0x00007E24 File Offset: 0x00006024
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.RoleLevel.Contains(3.ToString()))
			{
				throw new Exception("只有县区级以上角色拥有权限！");
			}
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00007E74 File Offset: 0x00006074
		private void Bind()
		{
			string where = this.GetWhere();
			string text = "ZB_Funding_Sources  ";
			string showField = "*";
			string orderField = "CreateTime desc";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00007EE8 File Offset: 0x000060E8
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" ColumnPath Like '" + base.modelAreaUser.ColumnPath + "%'");
			if (!string.IsNullOrEmpty(this.txtKeywords.Text))
			{
				stringBuilder.Append(" AND DictText LIKE '%" + this.txtKeywords.Text + "%'");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00007F60 File Offset: 0x00006160
		public string GetCName(string userId)
		{
			string result;
			if (string.IsNullOrEmpty(userId))
			{
				result = "未知";
			}
			else
			{
				result = new aspnet_Users().GetCName(new Guid(userId));
			}
			return result;
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00007F99 File Offset: 0x00006199
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00007FA3 File Offset: 0x000061A3
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00007FB0 File Offset: 0x000061B0
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "btnDelete")
			{
				int id = Convert.ToInt32(e.CommandArgument.ToString());
				if (this.bllFunding.Delete(id))
				{
					MessageBox.Show(this, "删除成功!");
					this.Bind();
				}
				else
				{
					MessageBox.Show(this, "删除失败!");
				}
			}
		}

		// Token: 0x040000AC RID: 172
		private WXZB.BLL.ZB_Funding_Sources bllFunding = new WXZB.BLL.ZB_Funding_Sources();

		// Token: 0x040000AD RID: 173
		private WXZB.Model.ZB_Funding_Sources modelFunding = new WXZB.Model.ZB_Funding_Sources();

		// Token: 0x040000AE RID: 174
		protected HtmlForm form1;

		// Token: 0x040000AF RID: 175
		protected Panel PnlJSearch;

		// Token: 0x040000B0 RID: 176
		protected TextBox txtKeywords;

		// Token: 0x040000B1 RID: 177
		protected Button btnSearch;

		// Token: 0x040000B2 RID: 178
		protected Label btnAdd;

		// Token: 0x040000B3 RID: 179
		protected GridView gvInfo;

		// Token: 0x040000B4 RID: 180
		protected Panel pnlPage;

		// Token: 0x040000B5 RID: 181
		protected AspNetPager AspNetPager1;
	}
}
