using System;
using System.Data;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200012F RID: 303
	public class JC_CardsTimeing_list : AdminCommonJC
	{
		// Token: 0x0600082E RID: 2094 RVA: 0x000B5638 File Offset: 0x000B3838
		protected void Page_Load(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x0600082F RID: 2095 RVA: 0x000B5640 File Offset: 0x000B3840
		private void InitData()
		{
			string where = this.GetWhere();
			this.AspNetPager1.PageSize = int.Parse(this.ddlPageSize.SelectedValue);
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("Cards_Timeing a left join Cards_Personnel b on a.SalaryNo=b.SalaryNo left join Cards_Info c on a.SalaryNo=c.SalaryNo", where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList("Cards_Timeing a left join Cards_Personnel b on a.SalaryNo=b.SalaryNo\r\n                                                                 join Cards_Info c on a.SalaryNo=c.SalaryNo and c.EndCode=0", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.Status,b.DeptName,b.Name,b.IdCardNo,c.Cardid", where, "DealDatetime desc", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000830 RID: 2096 RVA: 0x000B56C8 File Offset: 0x000B38C8
		private string GetWhere()
		{
			string text = "1=1 ";
			if (this.txtName.Text.Trim() != "")
			{
				text = text + " and b.Name like'%" + this.txtName.Text.Trim() + "%'";
			}
			int num = 0;
			if (int.TryParse(this.txtCardId.Text.Trim(), out num))
			{
				text = text + " and c.CardId like'%" + this.txtCardId.Text.Trim() + "%'";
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
			if (this.ddlKQType.SelectedValue == "1")
			{
				text += " and (LOCATIONNAME like '%东门%' or LOCATIONNAME like '%北门%')";
			}
			else if (this.ddlKQType.SelectedValue == "2")
			{
				text += " and LOCATIONNAME NOT LIKE '%东门%' and LOCATIONNAME NOT LIKE '%北门%'";
			}
			return text;
		}

		// Token: 0x06000831 RID: 2097 RVA: 0x000B58A7 File Offset: 0x000B3AA7
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000832 RID: 2098 RVA: 0x000B58AF File Offset: 0x000B3AAF
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x000B58B7 File Offset: 0x000B3AB7
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000834 RID: 2100 RVA: 0x000B58C0 File Offset: 0x000B3AC0
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow && this.gvInfo.DataKeys[e.Row.RowIndex][0] != null && this.gvInfo.DataKeys[e.Row.RowIndex][0].ToString() != "")
			{
				string arg = this.gvInfo.DataKeys[e.Row.RowIndex][0].ToString();
				Label label = (Label)e.Row.FindControl("lblClass");
				DataSet model = GetRecordByPageOrder.GetModel(string.Format("JC_StudentInfos a join JC_ClassInfos b on a.ClassID=b.ID and a.IdCardNo='{0}'", arg), "b.ClassName", "", null);
				if (model.Tables[0].Rows.Count > 0)
				{
					label.Text = ((model.Tables[0].Rows[0]["ClassName"] == DBNull.Value) ? "" : model.Tables[0].Rows[0]["ClassName"].ToString());
				}
			}
		}

		// Token: 0x04000F7B RID: 3963
		private aspnet_Users bllAspUser = new aspnet_Users();

		// Token: 0x04000F7C RID: 3964
		protected HtmlForm form1;

		// Token: 0x04000F7D RID: 3965
		protected Panel pnlAdminTop;

		// Token: 0x04000F7E RID: 3966
		protected DropDownList ddlPageSize;

		// Token: 0x04000F7F RID: 3967
		protected DropDownList ddlKQType;

		// Token: 0x04000F80 RID: 3968
		protected TextBox txtBegin;

		// Token: 0x04000F81 RID: 3969
		protected TextBox txtEnd;

		// Token: 0x04000F82 RID: 3970
		protected TextBox txtCardId;

		// Token: 0x04000F83 RID: 3971
		protected TextBox txtName;

		// Token: 0x04000F84 RID: 3972
		protected TextBox txtDept;

		// Token: 0x04000F85 RID: 3973
		protected Button btnSearch;

		// Token: 0x04000F86 RID: 3974
		protected HiddenField hidSchoolId;

		// Token: 0x04000F87 RID: 3975
		protected GridView gvInfo;

		// Token: 0x04000F88 RID: 3976
		protected Panel pnlPage;

		// Token: 0x04000F89 RID: 3977
		protected AspNetPager AspNetPager1;
	}
}
