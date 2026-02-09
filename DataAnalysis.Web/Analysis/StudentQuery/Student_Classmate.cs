using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace DataAnalysis.Web.Analysis.StudentQuery
{
	// Token: 0x02000016 RID: 22
	public class Student_Classmate : AdminCommonJC
	{
		// Token: 0x0600007C RID: 124 RVA: 0x0000CB3C File Offset: 0x0000AD3C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				string text = base.Request.QueryString["id"];
				if (string.IsNullOrEmpty(text))
				{
					throw new Exception("参数错误!");
				}
				this.BindData(new Guid(text));
			}
		}

		// Token: 0x0600007D RID: 125 RVA: 0x0000CB92 File Offset: 0x0000AD92
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x0000CBA0 File Offset: 0x0000ADA0
		private void BindData(Guid studentId)
		{
			YunEdu.BLL.JC_StudentInfos jc_StudentInfos = new YunEdu.BLL.JC_StudentInfos();
			YunEdu.Model.JC_StudentInfos model = jc_StudentInfos.GetModel(studentId);
			if (model != null)
			{
				DataSet list = jc_StudentInfos.GetList("ClassID='" + model.ClassID + "'");
				if (list == null || list.Tables.Count <= 0 || list.Tables[0].Rows.Count <= 0)
				{
					throw new Exception("没有找到信息,请查看当前用户是否在班级中！");
				}
				this.rptStudents.DataSource = list;
				this.rptStudents.DataBind();
			}
			else
			{
				base.Response.Write("没有同学信息！");
			}
		}

		// Token: 0x040000DA RID: 218
		protected HtmlForm form1;

		// Token: 0x040000DB RID: 219
		protected Repeater rptStudents;
	}
}
