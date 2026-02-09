using System;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using Wuqi.Webdiyer;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000033 RID: 51
	public class ecb_LoginRecord : AdminCommonJC
	{
		// Token: 0x06000122 RID: 290 RVA: 0x000170C8 File Offset: 0x000152C8
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Class.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			this.Area_Class.UserId = base.UserId;
			this.Area_Class.RoleLevel = base.RoleLevel;
			this.Area_Class.IsTermEnable = false;
			base.CheckIsHistory(this.Area_Class.IsHistory);
			this.Bind();
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00017138 File Offset: 0x00015338
		private void Bind()
		{
			string where = this.GetWhere();
			string tblName = " ecb_LoginRecord  a left join JC_StudentInfos b on a.UserId=b.ID left join JC_ClassInfos c on b.ClassID=c.ID";
			string showField = " a.Id,a.Photo,a.LoginTime,b.StudentName,c.ClassName ";
			string orderField = " a.LoginTime desc ";
			this.AspNetPager1.RecordCount = new ecb_Duty().GetRecordCountByTab(" ecb_LoginRecord  a left join JC_StudentInfos b on a.UserId=b.ID left join JC_ClassInfos c on b.ClassID=c.ID", where);
			this.gvData.DataSource = new ecb_Duty().GetList(tblName, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvData.DataBind();
		}

		// Token: 0x06000124 RID: 292 RVA: 0x000171B8 File Offset: 0x000153B8
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder(" UserType='1' ");
			YunEdu.Model.JC_TermInfos curTerm = new YunEdu.BLL.JC_TermInfos().GetCurTerm(base.modelAreaUser.ColumnID);
			bool flag = curTerm != null;
			if (flag)
			{
				stringBuilder.AppendFormat(" AND a.LoginTime>= '{0}'", curTerm.BeginDate);
			}
			bool flag2 = !string.IsNullOrEmpty(this.Area_Class.ClassId);
			if (flag2)
			{
				stringBuilder.AppendFormat(" and b.ClassId='{0}'", this.Area_Class.ClassId);
			}
			else
			{
				bool flag3 = !string.IsNullOrEmpty(this.Area_Class.GradeId);
				if (flag3)
				{
					stringBuilder.AppendFormat(" and b.GradeId='{0}'", this.Area_Class.GradeId);
				}
				else
				{
					bool flag4 = !string.IsNullOrEmpty(this.Area_Class.CurrentColumnPath);
					if (flag4)
					{
						stringBuilder.AppendFormat(" and b.ColumnId={0}", this.Area_Class.CurrentColumnId);
					}
					else
					{
						stringBuilder.AppendFormat(" and b.ColumnId={0}", base.modelAreaUser.ColumnID);
					}
				}
			}
			bool flag5 = !string.IsNullOrEmpty(this.txtStart.Text.Trim());
			if (flag5)
			{
				stringBuilder.AppendFormat(" AND a.LoginTime>= '{0}'", DataSecurity.FilteSQLStrAll(this.txtStart.Text.Trim()));
			}
			bool flag6 = !string.IsNullOrEmpty(this.txtEnd.Text.Trim());
			if (flag6)
			{
				stringBuilder.AppendFormat(" AND a.LoginTime <= '{0}'", DataSecurity.FilteSQLStrAll(this.txtEnd.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00017356 File Offset: 0x00015556
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00017356 File Offset: 0x00015556
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x040002C5 RID: 709
		protected HtmlForm form1;

		// Token: 0x040002C6 RID: 710
		protected Panel pnlAdminMB;

		// Token: 0x040002C7 RID: 711
		protected Panel pnlMb;

		// Token: 0x040002C8 RID: 712
		protected Area_Class Area_Class;

		// Token: 0x040002C9 RID: 713
		protected TextBox txtStart;

		// Token: 0x040002CA RID: 714
		protected TextBox txtEnd;

		// Token: 0x040002CB RID: 715
		protected Button btnSearch;

		// Token: 0x040002CC RID: 716
		protected GridView gvData;

		// Token: 0x040002CD RID: 717
		protected Panel pnlPage;

		// Token: 0x040002CE RID: 718
		protected AspNetPager AspNetPager1;
	}
}
