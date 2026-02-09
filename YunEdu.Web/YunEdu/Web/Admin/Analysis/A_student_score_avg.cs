using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;

namespace YunEdu.Web.Admin.Analysis
{
	// Token: 0x0200011A RID: 282
	public class A_student_score_avg : AdminCommonJC
	{
		// Token: 0x06000784 RID: 1924 RVA: 0x000A3E60 File Offset: 0x000A2060
		protected void Page_Load(object sender, EventArgs e)
		{
			string testId = "";
			string gradeId = "";
			string classId = "";
			string classProp = "";
			string schoolid = string.Empty;
			if (base.Request.QueryString["testId"] != null)
			{
				testId = base.Request.QueryString["testId"];
			}
			if (base.Request.QueryString["gradeId"] != null)
			{
				gradeId = base.Request.QueryString["gradeId"];
			}
			if (base.Request.QueryString["classId"] != null)
			{
				classId = base.Request.QueryString["classId"];
			}
			if (base.Request.QueryString["classProp"] != null)
			{
				classProp = base.Request.QueryString["classProp"];
			}
			if (base.Request.QueryString["testId"] != null)
			{
				testId = base.Request.QueryString["testId"];
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["schoolid"]))
			{
				schoolid = base.Request.QueryString["schoolid"];
			}
			this.BindData(testId, gradeId, classId, classProp, schoolid);
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x000A3FAC File Offset: 0x000A21AC
		private void BindData(string testId, string gradeId, string classId, string classProp, string schoolid)
		{
			DataSet dataSet = null;
			if (base.RoleLevel.Contains(7.ToString()))
			{
				dataSet = this.bllTestScore.GetAvg(new Guid(base.UserId), testId);
			}
			else if (base.Request.QueryString["url"] != null && base.Request.QueryString["url"] == "AdministrativeRegionTest")
			{
				dataSet = this.bllTestScore.GetAvg(testId, schoolid);
			}
			else
			{
				dataSet = this.bllTestScore.GetAvg(new Guid(gradeId), classId, testId, classProp);
			}
			if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
			{
				if (this.gvScoreAvg.Columns.Count <= 0)
				{
					foreach (object obj in dataSet.Tables[0].Columns)
					{
						DataColumn dataColumn = (DataColumn)obj;
						BoundField boundField = new BoundField();
						boundField.DataField = dataColumn.ColumnName;
						boundField.HeaderText = dataColumn.ColumnName;
						this.gvScoreAvg.Columns.Add(boundField);
					}
				}
				this.gvScoreAvg.DataSource = dataSet;
				this.gvScoreAvg.DataBind();
			}
			else
			{
				this.litMsg.Text = "<div style=\"text-align:left;border:1px solid #666;line-height:21px;\">&nbsp;未找到信息</div>";
			}
			base.ClientScript.RegisterClientScriptBlock(base.GetType(), "loading", "<script>parent.$('#loading').hide();</script>");
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x000A415C File Offset: 0x000A235C
		protected override void OnLoadComplete(EventArgs e)
		{
		}

		// Token: 0x06000787 RID: 1927 RVA: 0x000A4160 File Offset: 0x000A2360
		protected void btnExport_Click(object sender, EventArgs e)
		{
			A_student_score_avg.GridViewToExcel(this.gvScoreAvg, "application/ms-excel", DateTime.Now.ToString("yyyyMMddhhmmss") + "班级平均分.xls");
		}

		// Token: 0x06000788 RID: 1928 RVA: 0x000A419C File Offset: 0x000A239C
		public static void GridViewToExcel(Control ctrl, string FileType, string FileName)
		{
			HttpContext.Current.Response.Charset = "gb2312";
			HttpContext.Current.Response.ContentEncoding = Encoding.GetEncoding("GB2312");
			HttpContext.Current.Response.AppendHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode(FileName, Encoding.UTF8).ToString());
			HttpContext.Current.Response.ContentType = FileType;
			ctrl.Page.EnableViewState = false;
			StringWriter stringWriter = new StringWriter();
			HtmlTextWriter writer = new HtmlTextWriter(stringWriter);
			ctrl.RenderControl(writer);
			HttpContext.Current.Response.Write(stringWriter.ToString());
			HttpContext.Current.Response.End();
		}

		// Token: 0x06000789 RID: 1929 RVA: 0x000A4258 File Offset: 0x000A2458
		public override void VerifyRenderingInServerForm(Control control)
		{
		}

		// Token: 0x04000E3C RID: 3644
		private JC_TestScores bllTestScore = new JC_TestScores();

		// Token: 0x04000E3D RID: 3645
		protected HtmlForm form1;

		// Token: 0x04000E3E RID: 3646
		protected Button btnExport;

		// Token: 0x04000E3F RID: 3647
		protected GridView gvScoreAvg;

		// Token: 0x04000E40 RID: 3648
		protected Literal litMsg;
	}
}
