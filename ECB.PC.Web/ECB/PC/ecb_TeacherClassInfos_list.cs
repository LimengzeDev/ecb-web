using System;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000067 RID: 103
	public class ecb_TeacherClassInfos_list : AdminCommonJC
	{
		// Token: 0x0600028D RID: 653 RVA: 0x00030448 File Offset: 0x0002E648
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.Bind();
			}
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0003046C File Offset: 0x0002E66C
		public void Bind()
		{
			this.strWhere = this.GetStrWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_ClassInfos", this.strWhere, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList("JC_ClassInfos", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", this.strWhere, "OrderId,ClassName", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x0600028F RID: 655 RVA: 0x000304EC File Offset: 0x0002E6EC
		public string GetGrade(object obj)
		{
			string result = string.Empty;
			bool flag = obj != null;
			if (flag)
			{
				YunEdu.Model.JC_GradeInfos jc_GradeInfos = new YunEdu.Model.JC_GradeInfos();
				jc_GradeInfos = new YunEdu.BLL.JC_GradeInfos().GetModel(new Guid(obj.ToString()));
				bool flag2 = jc_GradeInfos != null;
				if (flag2)
				{
					result = jc_GradeInfos.GradeName;
				}
			}
			return result;
		}

		// Token: 0x06000290 RID: 656 RVA: 0x0003053C File Offset: 0x0002E73C
		private string GetStrWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" 1=1 ");
			YunEdu.Model.JC_TermInfos curTerm = new YunEdu.BLL.JC_TermInfos().GetCurTerm(base.modelAreaUser.ColumnID);
			bool flag = curTerm != null;
			if (flag)
			{
				stringBuilder.Append(string.Concat(new string[]
				{
					" AND  GradeId in (select ID from JC_GradeInfos where SchoolYear='",
					curTerm.SchoolYear,
					"' and SchoolColumnId='",
					base.modelAreaUser.ColumnID.ToString(),
					"')"
				}));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000291 RID: 657 RVA: 0x000305D1 File Offset: 0x0002E7D1
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000292 RID: 658 RVA: 0x000305D1 File Offset: 0x0002E7D1
		protected void btnOpen_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0400055B RID: 1371
		private string strWhere = string.Empty;

		// Token: 0x0400055C RID: 1372
		protected HtmlForm form1;

		// Token: 0x0400055D RID: 1373
		protected Button btnSearch;

		// Token: 0x0400055E RID: 1374
		protected GridView gvInfo;

		// Token: 0x0400055F RID: 1375
		protected HiddenField hidSchoolId;

		// Token: 0x04000560 RID: 1376
		protected Panel pnlPage;

		// Token: 0x04000561 RID: 1377
		protected AspNetPager AspNetPager1;

		// Token: 0x04000562 RID: 1378
		protected HiddenField hidNewsId;
	}
}
