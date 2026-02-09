using System;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x020001A5 RID: 421
	public class JC_TermInfos_list : AdminCommonJC
	{
		// Token: 0x06000C27 RID: 3111 RVA: 0x00109758 File Offset: 0x00107958
		protected void Page_Load(object sender, EventArgs e)
		{
			if (int.Parse(base.RoleLevel.Max<string>()) > 3)
			{
				throw new Exception("当前帐号级别没有权限!");
			}
			this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			if (!base.IsPostBack)
			{
				this.BindgvData();
			}
		}

		// Token: 0x06000C28 RID: 3112 RVA: 0x001097A7 File Offset: 0x001079A7
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000C29 RID: 3113 RVA: 0x001097B0 File Offset: 0x001079B0
		private void BindgvData()
		{
			string strWhere = this.GetStrWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_TermInfos", strWhere, null);
			this.AspNetPager1.PageSize = 10;
			this.gvData.DataSource = GetRecordByPageOrder.GetList(" JC_TermInfos a left join BM_Areas b on a.SchoolColumnId=b.ColumnID", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.AreaName", strWhere, " a.SchoolColumnId,a.SchoolYear desc, a.TypeCode", null);
			this.gvData.DataBind();
		}

		// Token: 0x06000C2A RID: 3114 RVA: 0x0010982A File Offset: 0x00107A2A
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindgvData();
		}

		// Token: 0x06000C2B RID: 3115 RVA: 0x00109834 File Offset: 0x00107A34
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			base.Response.Redirect(string.Concat(new object[]
			{
				"JC_TermInfos_edit.aspx?t=",
				DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
				"&CtlId=btnAdd&MenuId=",
				base.Request.QueryString["MenuId"],
				"&act=",
				CodeTable.ActionType.Add
			}));
		}

		// Token: 0x06000C2C RID: 3116 RVA: 0x001098B0 File Offset: 0x00107AB0
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvData.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					this.bll.Delete(new Guid(this.gvData.DataKeys[gridViewRow.RowIndex][0].ToString()));
				}
			}
			this.BindgvData();
		}

		// Token: 0x06000C2D RID: 3117 RVA: 0x0010995C File Offset: 0x00107B5C
		private string GetStrWhere()
		{
			string result;
			if (this.Area_Basic1.CurrentLevel > 3)
			{
				result = string.Format("SchoolColumnPath like '{0}|%' OR SchoolColumnId={1}", this.Area_Basic1.CurrentColumnPath, this.Area_Basic1.CurrentColumnId);
			}
			else
			{
				result = string.Format("SchoolColumnPath like '{0}|%' ", this.Area_Basic1.CurrentColumnPath);
			}
			return result;
		}

		// Token: 0x06000C2E RID: 3118 RVA: 0x001099D0 File Offset: 0x00107BD0
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindgvData();
		}

		// Token: 0x040019F2 RID: 6642
		private YunEdu.BLL.JC_TermInfos bll = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x040019F3 RID: 6643
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040019F4 RID: 6644
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040019F5 RID: 6645
		private AdminCommon ac = new AdminCommon();

		// Token: 0x040019F6 RID: 6646
		protected HtmlForm form1;

		// Token: 0x040019F7 RID: 6647
		protected Panel pnlAdminTop;

		// Token: 0x040019F8 RID: 6648
		protected Panel pnlSchool;

		// Token: 0x040019F9 RID: 6649
		protected Area_Basic Area_Basic1;

		// Token: 0x040019FA RID: 6650
		protected Button btnSearch;

		// Token: 0x040019FB RID: 6651
		protected Button btnDel;

		// Token: 0x040019FC RID: 6652
		protected Button btnAdd;

		// Token: 0x040019FD RID: 6653
		protected GridView gvData;

		// Token: 0x040019FE RID: 6654
		protected Panel pnlPage;

		// Token: 0x040019FF RID: 6655
		protected AspNetPager AspNetPager1;
	}
}
