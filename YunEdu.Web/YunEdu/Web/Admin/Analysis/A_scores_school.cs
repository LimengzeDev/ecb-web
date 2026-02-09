using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.Web.Admin.Analysis
{
	// Token: 0x02000110 RID: 272
	public class A_scores_school : AdminCommonJC
	{
		// Token: 0x06000740 RID: 1856 RVA: 0x0009D3B8 File Offset: 0x0009B5B8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (ConfigurationManager.AppSettings["OpenWebFileServer"].ToString().Equals("1"))
			{
				this._openWebFileServerUrl = ConfigurationManager.AppSettings["OpenWebFileServerUrl"].ToString();
			}
			if (!this.Page.IsPostBack)
			{
				this.BindGridview(this.GetStrWhere());
			}
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x0009D418 File Offset: 0x0009B618
		private void BindGridview(string strWhere)
		{
			this.userInfo = new YunEdu.BLL.UserInfos().GetModelByUserId(new Guid(base.UserId));
			if (this.userInfo == null)
			{
				return;
			}
			string text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.images) + "学校成绩分析结果" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
			base.Server.MapPath(text);
			DataTable dataTable = new YunEdu.BLL.JC_ClassInfos().GetList("SchoolId = " + this.userInfo.ColumnId, "*", "OrderId").Tables[0];
			DataTable dataTable2 = new YunEdu.BLL.JC_TermInfos().GetList("IsCurrentTerm='True' and SchoolColumnId = " + this.userInfo.ColumnId).Tables[0];
			DataTable dataTable3 = new DataTable();
			dataTable3.Columns.Add("班级\\分数");
			new ArrayList();
			ArrayList arrayList = new ArrayList();
			ArrayList arrayList2 = new ArrayList();
			ArrayList arrayList3 = new ArrayList();
			ArrayList arrayList4 = new ArrayList();
			ArrayList arrayList5 = new ArrayList();
			ArrayList arrayList6 = new ArrayList();
			ArrayList arrayList7 = new ArrayList();
			ArrayList arrayList8 = new ArrayList();
			ArrayList arrayList9 = new ArrayList();
			ArrayList arrayList10 = new ArrayList();
			ArrayList arrayList11 = new ArrayList();
			dataTable3.Columns.Add("90分以上");
			arrayList.Add(0);
			arrayList2.Add(0);
			dataTable3.Columns.Add("80~89");
			arrayList.Add(0);
			arrayList2.Add(0);
			dataTable3.Columns.Add("70~79");
			arrayList.Add(0);
			arrayList2.Add(0);
			dataTable3.Columns.Add("60~69");
			arrayList.Add(0);
			arrayList2.Add(0);
			dataTable3.Columns.Add("50~59");
			arrayList.Add(0);
			arrayList2.Add(0);
			dataTable3.Columns.Add("40~49");
			arrayList.Add(0);
			arrayList2.Add(0);
			dataTable3.Columns.Add("30~39");
			arrayList.Add(0);
			arrayList2.Add(0);
			dataTable3.Columns.Add("30分以下");
			arrayList.Add(0);
			arrayList2.Add(0);
			dataTable3.Columns.Add("小计");
			arrayList.Add(0);
			arrayList2.Add(0);
			for (int i = 0; i < 9; i++)
			{
				arrayList3.Add(0);
				arrayList4.Add(0);
				arrayList5.Add(0);
				arrayList6.Add(0);
				arrayList7.Add(0);
				arrayList8.Add(0);
				arrayList9.Add(0);
				arrayList10.Add(0);
				arrayList11.Add(0);
			}
			int num = 0;
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				DataRow dataRow2 = dataTable3.NewRow();
				dataRow2["小计"] = 0;
				dataRow2[0] = dataRow["ClassName"].ToString();
				arrayList10[num] = (dataRow2["30分以下"] = DbHelperSQL.GetSingle("SELECT COUNT(*) FROM JC_TestScores jts LEFT JOIN JC_Tests jt  ON jt.ID = jts.TestID WHERE jts.ScoreTotal < 30 and jt.ClassID='" + dataRow["ID"] + "'", null));
				arrayList9[num] = (dataRow2["30~39"] = DbHelperSQL.GetSingle("SELECT COUNT(*) FROM JC_TestScores jts LEFT JOIN JC_Tests jt  ON jt.ID = jts.TestID WHERE (jts.ScoreTotal >= 30 and jts.ScoreTotal < 39) and jt.ClassID='" + dataRow["ID"] + "'", null));
				arrayList8[num] = (dataRow2["40~49"] = DbHelperSQL.GetSingle("SELECT COUNT(*) FROM JC_TestScores jts LEFT JOIN JC_Tests jt  ON jt.ID = jts.TestID WHERE (jts.ScoreTotal >= 40 and jts.ScoreTotal < 49) and jt.ClassID='" + dataRow["ID"] + "'", null));
				arrayList7[num] = (dataRow2["50~59"] = DbHelperSQL.GetSingle("SELECT COUNT(*) FROM JC_TestScores jts LEFT JOIN JC_Tests jt  ON jt.ID = jts.TestID WHERE (jts.ScoreTotal >= 50 and jts.ScoreTotal < 59) and jt.ClassID='" + dataRow["ID"] + "'", null));
				arrayList6[num] = (dataRow2["60~69"] = DbHelperSQL.GetSingle("SELECT COUNT(*) FROM JC_TestScores jts LEFT JOIN JC_Tests jt  ON jt.ID = jts.TestID WHERE (jts.ScoreTotal >= 60 and jts.ScoreTotal < 69) and jt.ClassID='" + dataRow["ID"] + "'", null));
				arrayList5[num] = (dataRow2["70~79"] = DbHelperSQL.GetSingle("SELECT COUNT(*) FROM JC_TestScores jts LEFT JOIN JC_Tests jt  ON jt.ID = jts.TestID WHERE (jts.ScoreTotal >= 70 and jts.ScoreTotal < 79)and jt.ClassID='" + dataRow["ID"] + "'", null));
				arrayList4[num] = (dataRow2["80~89"] = DbHelperSQL.GetSingle("SELECT COUNT(*) FROM JC_TestScores jts LEFT JOIN JC_Tests jt  ON jt.ID = jts.TestID WHERE (jts.ScoreTotal >= 80 and jts.ScoreTotal < 89) and jt.ClassID='" + dataRow["ID"] + "'", null));
				arrayList3[num] = (dataRow2["90分以上"] = DbHelperSQL.GetSingle("SELECT COUNT(*) FROM JC_TestScores jts LEFT JOIN JC_Tests jt  ON jt.ID = jts.TestID WHERE jts.ScoreTotal >= 90 and jt.ClassID='" + dataRow["ID"] + "'", null));
				arrayList11[num] = (dataRow2["小计"] = int.Parse(dataRow2["30分以下"].ToString()) + int.Parse(dataRow2["30~39"].ToString()) + int.Parse(dataRow2["40~49"].ToString()) + int.Parse(dataRow2["50~59"].ToString()) + int.Parse(dataRow2["60~69"].ToString()) + int.Parse(dataRow2["70~79"].ToString()) + int.Parse(dataRow2["80~89"].ToString()) + int.Parse(dataRow2["90分以上"].ToString()));
				num++;
				dataTable3.Rows.Add(dataRow2);
			}
			DataRow dataRow3 = dataTable3.NewRow();
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			int num7 = 0;
			int num8 = 0;
			int num9 = 0;
			int num10 = 0;
			dataRow3[0] = "合计";
			for (int j = 0; j < dataTable.Rows.Count; j++)
			{
				num2 += int.Parse(arrayList3[j].ToString());
				num3 += int.Parse(arrayList4[j].ToString());
				num4 += int.Parse(arrayList5[j].ToString());
				num5 += int.Parse(arrayList6[j].ToString());
				num6 += int.Parse(arrayList7[j].ToString());
				num7 += int.Parse(arrayList8[j].ToString());
				num8 += int.Parse(arrayList9[j].ToString());
				num9 += int.Parse(arrayList10[j].ToString());
				num10 += int.Parse(arrayList11[j].ToString());
			}
			dataRow3["90分以上"] = num2;
			dataRow3["80~89"] = num3;
			dataRow3["70~79"] = num4;
			dataRow3["60~69"] = num5;
			dataRow3["50~59"] = num6;
			dataRow3["40~49"] = num7;
			dataRow3["30~39"] = num8;
			dataRow3["30分以下"] = num9;
			dataRow3["小计"] = num10;
			dataTable3.Rows.Add(dataRow3);
			this.GridView1.DataSource = dataTable3;
			this.GridView1.DataBind();
			if (dataTable3.Rows.Count > 0)
			{
				if (!strWhere.Equals("") && this.userInfo.ColumnId != this.ac.modelAreaUser.ColumnID)
				{
					text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.images) + "学校成绩分析结果" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
				}
				dataTable3 = dataTable3.DefaultView.ToTable();
				string rootPath = base.Server.MapPath("/");
				DataToExcel.ExportEasy(dataTable3, "", text, rootPath);
				this.hlDownload.Text = "成绩分析结果下载地址，请点击链接地址或点击鼠标右键后选择<目标另存为>下载";
				this.hlDownload.NavigateUrl = text;
			}
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x0009DD90 File Offset: 0x0009BF90
		private string GetStrWhere()
		{
			return this.strWhere;
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x0009DD98 File Offset: 0x0009BF98
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x04000D99 RID: 3481
		private AdminCommon ac = new AdminCommon();

		// Token: 0x04000D9A RID: 3482
		private YunEdu.Model.UserInfos userInfo;

		// Token: 0x04000D9B RID: 3483
		private string _openWebFileServerUrl = "";

		// Token: 0x04000D9C RID: 3484
		private string strWhere = "";

		// Token: 0x04000D9D RID: 3485
		protected HtmlForm form1;

		// Token: 0x04000D9E RID: 3486
		protected Panel pnlTips;

		// Token: 0x04000D9F RID: 3487
		protected GridView GridView1;

		// Token: 0x04000DA0 RID: 3488
		protected HyperLink hlDownload;

		// Token: 0x04000DA1 RID: 3489
		protected Label lblMessage;
	}
}
