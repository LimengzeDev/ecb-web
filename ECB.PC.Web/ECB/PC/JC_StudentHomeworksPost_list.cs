using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200008F RID: 143
	public class JC_StudentHomeworksPost_list : AdminCommonJC
	{
		// Token: 0x0600039F RID: 927 RVA: 0x0004670C File Offset: 0x0004490C
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !string.IsNullOrEmpty(base.Request.QueryString["Id"]);
			if (flag)
			{
				Guid.TryParse(base.Request.QueryString["Id"], out this.userId);
			}
			bool flag2 = !string.IsNullOrEmpty(base.Request.QueryString["ClassId"]);
			if (flag2)
			{
				Guid.TryParse(base.Request.QueryString["ClassId"], out this.classId);
			}
			bool flag3 = !base.IsPostBack;
			if (flag3)
			{
				this.InitData();
			}
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x000467B4 File Offset: 0x000449B4
		private void InitData()
		{
			string fileName = "e.StudentCode,e.StudentName,c.DictText,b.Contents,b.NoteDate";
			string text = "dbo.JC_Homework_NoPost a LEFT JOIN dbo.JC_Homeworks b ON a.HomeworkID=b.ID  LEFT JOIN dbo.Site_Dictionary c ON b.SubjectCode=c.DictValue LEFT JOIN dbo.JC_Subjects d ON b.SubjectCode=d.SubjectCode AND b.ClassID=d.ClassID LEFT JOIN dbo.JC_StudentInfos e ON a.UserID=e.ID";
			string str = "GROUP BY e.StudentCode,c.DictText,e.StudentName,b.Contents,b.NoteDate";
			this.AspNetPager1.RecordCount = this.bllHomework_NoPost.GetRecordCount(text, this.GetWhere().ToString());
			DataSet listByPage = this.bllHomework_NoPost.GetListByPage(fileName, text, this.GetWhere().ToString() + str, "StudentName", Convert.ToInt32(Convert.ToInt32(this.AspNetPager1.CurrentPageIndex) - 1) * this.AspNetPager1.PageSize + 1, Convert.ToInt32(Convert.ToInt32(this.AspNetPager1.CurrentPageIndex)) * this.AspNetPager1.PageSize);
			this.gvInfo.DataSource = listByPage;
			this.gvInfo.DataBind();
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x0004687C File Offset: 0x00044A7C
		private string GetWhere()
		{
			string text = " c.DictTypeId=28 and d.StatusCode=1 ";
			bool flag = this.classId != Guid.Empty;
			if (flag)
			{
				this.modelClass = new YunEdu.BLL.JC_ClassInfos().GetModel(this.classId);
				text = text + " and a.ClassID='" + this.modelClass.ID.ToString() + "'";
			}
			bool flag2 = this.modelClass.TeacherNo == base.UserName;
			if (flag2)
			{
				text = text + " and d.TeacherNo='" + base.UserName + "'";
			}
			bool flag3 = this.userId != Guid.Empty;
			if (flag3)
			{
				string str = text;
				string str2 = " AND a.UserId='";
				Guid guid = this.userId;
				text = str + str2 + guid.ToString() + "'";
			}
			bool flag4 = !string.IsNullOrEmpty(base.Request.QueryString["BeginDate"]);
			if (flag4)
			{
				text = text + " and a.CreateTime>='" + Convert.ToDateTime(base.Request.QueryString["BeginDate"]).ToString("yyyy-MM-dd 00:00") + "'";
			}
			bool flag5 = !string.IsNullOrEmpty(base.Request.QueryString["EndDate"]);
			if (flag5)
			{
				text = text + " and a.CreateTime<='" + Convert.ToDateTime(base.Request.QueryString["EndDate"]).ToString("yyyy-MM-dd 23:59") + "'";
			}
			bool flag6 = this.txtBeginDate.Text != "";
			if (flag6)
			{
				text = string.Concat(new string[]
				{
					text,
					" and b.NoteDate>='",
					Convert.ToDateTime(this.txtBeginDate.Text).ToString("yyyy-MM-dd 00:00"),
					"' and b.NoteDate<='",
					Convert.ToDateTime(this.txtBeginDate.Text).ToString("yyyy-MM-dd 23:59"),
					"'"
				});
			}
			bool flag7 = this.txtDes.Text != "";
			if (flag7)
			{
				text = text + " and CHARINDEX('" + this.txtDes.Text + "',b.Contents)>0 ";
			}
			return text;
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x00046AD9 File Offset: 0x00044CD9
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x00046AD9 File Offset: 0x00044CD9
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x04000813 RID: 2067
		private Guid userId = Guid.Empty;

		// Token: 0x04000814 RID: 2068
		private Guid classId = Guid.Empty;

		// Token: 0x04000815 RID: 2069
		private JC_Homework_NoPost bllHomework_NoPost = new JC_Homework_NoPost();

		// Token: 0x04000816 RID: 2070
		private YunEdu.Model.JC_ClassInfos modelClass = new YunEdu.Model.JC_ClassInfos();

		// Token: 0x04000817 RID: 2071
		protected HtmlForm form1;

		// Token: 0x04000818 RID: 2072
		protected Panel pnlButtons;

		// Token: 0x04000819 RID: 2073
		protected TextBox txtBeginDate;

		// Token: 0x0400081A RID: 2074
		protected TextBox txtDes;

		// Token: 0x0400081B RID: 2075
		protected Button btnSearch;

		// Token: 0x0400081C RID: 2076
		protected GridView gvInfo;

		// Token: 0x0400081D RID: 2077
		protected Panel pnlPage;

		// Token: 0x0400081E RID: 2078
		protected AspNetPager AspNetPager1;
	}
}
