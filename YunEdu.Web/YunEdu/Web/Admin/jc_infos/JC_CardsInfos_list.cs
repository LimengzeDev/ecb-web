using System;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200012E RID: 302
	public class JC_CardsInfos_list : AdminCommonJC
	{
		// Token: 0x06000827 RID: 2087 RVA: 0x000B537C File Offset: 0x000B357C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				if (base.modelAreaUser.ColumnDepth > 3 && !base.RoleLevel.Contains(4.ToString()))
				{
					this.txtName.Text = this.bllAspUser.GetCName(new Guid(base.UserId));
				}
				this.InitData();
			}
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x000B53DC File Offset: 0x000B35DC
		private void InitData()
		{
			string where = this.GetWhere();
			this.AspNetPager1.PageSize = int.Parse(this.ddlPageSize.SelectedValue);
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("Cards_Deal a left join Cards_Personnel b on a.SalaryNo=b.SalaryNo", where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList("Cards_Deal a left join Cards_Personnel b on a.SalaryNo=b.SalaryNo", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.Status,b.DeptName", where, "DealDatetime desc", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000829 RID: 2089 RVA: 0x000B5464 File Offset: 0x000B3664
		private string GetWhere()
		{
			string text = "1=1 ";
			if (this.txtName.Text.Trim() != "")
			{
				text = text + " and a.PersonName='" + this.txtName.Text.Trim() + "'";
			}
			int num = 0;
			if (int.TryParse(this.txtCardId.Text.Trim(), out num))
			{
				text = text + " and a.CardId=" + this.txtCardId.Text.Trim();
			}
			if (!string.IsNullOrEmpty(this.txtDept.Text.Trim()))
			{
				text = text + " and SUBSTRING(b.DeptName,charindex('',b.DeptName)+1,LEN(b.DeptName))like'%" + this.txtDept.Text.Trim() + "%'";
			}
			if (this.txtBegin.Text != "")
			{
				text += string.Format(" and datediff(s,'{0}',a.DealDatetime)>0", Convert.ToDateTime(this.txtBegin.Text).ToString());
			}
			if (this.txtEnd.Text != "")
			{
				text += string.Format(" and datediff(s,a.DealDatetime,'{0}')>0", Convert.ToDateTime(this.txtEnd.Text).AddDays(1.0).ToString());
			}
			if (!base.RoleLevel.Contains(4.ToString()))
			{
				text += string.Format(" and a.SalaryNo in (SELECT SalaryNo\r\n                    FROM    Cards_Personnel where TeacherNo='{0}' or UserId='{1}')", base.UserName, base.UserId);
			}
			return text;
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x000B55F6 File Offset: 0x000B37F6
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x0600082B RID: 2091 RVA: 0x000B55FE File Offset: 0x000B37FE
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x0600082C RID: 2092 RVA: 0x000B5606 File Offset: 0x000B3806
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x04000F6B RID: 3947
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000F6C RID: 3948
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000F6D RID: 3949
		private YunEdu.BLL.aspnet_Users bllAspUser = new YunEdu.BLL.aspnet_Users();

		// Token: 0x04000F6E RID: 3950
		protected HtmlForm form1;

		// Token: 0x04000F6F RID: 3951
		protected Panel pnlAdminTop;

		// Token: 0x04000F70 RID: 3952
		protected DropDownList ddlPageSize;

		// Token: 0x04000F71 RID: 3953
		protected TextBox txtBegin;

		// Token: 0x04000F72 RID: 3954
		protected TextBox txtEnd;

		// Token: 0x04000F73 RID: 3955
		protected TextBox txtCardId;

		// Token: 0x04000F74 RID: 3956
		protected TextBox txtName;

		// Token: 0x04000F75 RID: 3957
		protected TextBox txtDept;

		// Token: 0x04000F76 RID: 3958
		protected Button btnSearch;

		// Token: 0x04000F77 RID: 3959
		protected HiddenField hidSchoolId;

		// Token: 0x04000F78 RID: 3960
		protected GridView gvInfo;

		// Token: 0x04000F79 RID: 3961
		protected Panel pnlPage;

		// Token: 0x04000F7A RID: 3962
		protected AspNetPager AspNetPager1;
	}
}
