using System;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000179 RID: 377
	public class JC_SelectTeacherByDept_main : Page
	{
		// Token: 0x06000AB0 RID: 2736 RVA: 0x000E8944 File Offset: 0x000E6B44
		protected void Page_Load(object sender, EventArgs e)
		{
			this._deptId = base.Request.QueryString["deptId"];
			this._schoolId = base.Request.QueryString["SchoolId"];
			if (!base.IsPostBack)
			{
				this.BindData();
			}
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x000E8998 File Offset: 0x000E6B98
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("1=1");
			if (!string.IsNullOrEmpty(this.txtKeyword.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and  (b.TName like '{0}%' or b.UserNo='{0}')", this.txtKeyword.Text.Trim());
			}
			if (!string.IsNullOrEmpty(this._deptId))
			{
				YunEdu.Model.JC_Department model = this.bllDept.GetModel(Convert.ToInt32(this._deptId));
				if (model != null)
				{
					stringBuilder.Append(string.Concat(new string[]
					{
						" and (a.DeptPath like '",
						model.DeptPath,
						"|%' or a.DeptPath='",
						model.DeptPath,
						"')"
					}));
				}
			}
			if (!string.IsNullOrEmpty(this._schoolId))
			{
				this.modelArea = this.bllArea.GetModel(int.Parse(this._schoolId));
				if (this.modelArea != null)
				{
					stringBuilder.Append("  and c.Columnpath like '" + this.modelArea.ColumnPath + "%'");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x000E8AA0 File Offset: 0x000E6CA0
		private void BindData()
		{
			string where = this.GetWhere();
			DataSet dataSource = new DataSet();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_TeacherDept a LEFT JOIN UserInfos b ON a.TeacherNo=b.UserNo left join  JC_Department c on a.DeptId=c.ID", where, null);
			dataSource = GetRecordByPageOrder.GetList("JC_TeacherDept a LEFT JOIN UserInfos b ON a.TeacherNo=b.UserNo left join  JC_Department c on a.DeptId=c.ID", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.DeptId,b.UserID,b.TName,b.Sex,b.TeachingSubject,b.MobilePhone,b.UserTypeName,b.UserNo,b.IdCard,c.DeptName", where, "b.TName", null);
			this.gvTeachers.DataSource = dataSource;
			this.gvTeachers.DataBind();
		}

		// Token: 0x06000AB3 RID: 2739 RVA: 0x000E8B15 File Offset: 0x000E6D15
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x000E8B1D File Offset: 0x000E6D1D
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x040015EF RID: 5615
		private AdminCommon ac = new AdminCommon();

		// Token: 0x040015F0 RID: 5616
		private string _deptId = string.Empty;

		// Token: 0x040015F1 RID: 5617
		private string _schoolId = string.Empty;

		// Token: 0x040015F2 RID: 5618
		private YunEdu.BLL.JC_TeacherDept bllTeacherDept = new YunEdu.BLL.JC_TeacherDept();

		// Token: 0x040015F3 RID: 5619
		private YunEdu.Model.JC_TeacherDept modelTeacherDept = new YunEdu.Model.JC_TeacherDept();

		// Token: 0x040015F4 RID: 5620
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040015F5 RID: 5621
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040015F6 RID: 5622
		private YunEdu.BLL.JC_Department bllDept = new YunEdu.BLL.JC_Department();

		// Token: 0x040015F7 RID: 5623
		public string _purl = string.Empty;

		// Token: 0x040015F8 RID: 5624
		protected HtmlForm form1;

		// Token: 0x040015F9 RID: 5625
		protected Panel pnlAdminTop;

		// Token: 0x040015FA RID: 5626
		protected TextBox txtKeyword;

		// Token: 0x040015FB RID: 5627
		protected Button btnSearch;

		// Token: 0x040015FC RID: 5628
		protected GridView gvTeachers;

		// Token: 0x040015FD RID: 5629
		protected AspNetPager AspNetPager1;

		// Token: 0x040015FE RID: 5630
		protected HiddenField hidSchool;
	}
}
