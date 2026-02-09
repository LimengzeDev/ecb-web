using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web.Admin.Analysis
{
	// Token: 0x02000046 RID: 70
	public class A_student_score_sanlv : AdminCommonJC
	{
		// Token: 0x06000197 RID: 407 RVA: 0x00019ADC File Offset: 0x00017CDC
		protected void Page_Load(object sender, EventArgs e)
		{
			string classId = "";
			string empty = string.Empty;
			Guid testId;
			if (!Guid.TryParse(base.Request.QueryString["testId"], out testId))
			{
				return;
			}
			if (base.Request.QueryString["classId"] != null)
			{
				classId = base.Request.QueryString["classId"];
			}
			this.BindData(testId, classId);
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00019B4C File Offset: 0x00017D4C
		private void BindData(Guid testId, string classId)
		{
			this.modelTest = this.bllTest.GetModel(testId);
			if (this.modelTest != null)
			{
				if (base.RoleLevel.Contains(4.ToString()))
				{
					this.lblTitle.Text = this.modelTest.TestName + "各班三率表（全年级）";
				}
				else
				{
					this.lblTitle.Text = this.modelTest.TestName + "各班三率表";
				}
			}
			DataTable dataTable = new DataTable();
			DataTable dataTable2 = new DataTable();
			DataTable dataTable3 = new DataTable();
			try
			{
				if (base.RoleLevel.Contains(4.ToString()))
				{
					dataTable = this.bllTestScores.GetTotleAvg(this.modelTest.ID, null).Tables[0];
					dataTable2 = this.bllTestScores.GetSLB(this.modelTest.GradeID, this.modelTest.ID.ToString(), null).Tables[0];
				}
				else if (base.RoleLevel.Contains(6.ToString()))
				{
					YunEdu.BLL.JC_Subjects jc_Subjects = new YunEdu.BLL.JC_Subjects();
					DataTable dataTable4 = jc_Subjects.GetTeachClass(this.modelTest.SchoolColumnId.Value, base.UserName, "").Tables[0];
					List<Guid> list = new List<Guid>();
					foreach (object obj in dataTable4.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						Guid item;
						if (Guid.TryParse(dataRow["ClassId"].ToString(), out item))
						{
							list.Add(item);
						}
					}
					dataTable = this.bllTestScores.GetTotleAvg(this.modelTest.ID, list).Tables[0];
					dataTable2 = this.bllTestScores.GetSLB(this.modelTest.GradeID, this.modelTest.ID.ToString(), list).Tables[0];
				}
			}
			catch (Exception ex)
			{
				this.lblSanLv.Text = ex.ToString() + ex.StackTrace;
			}
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			StringBuilder stringBuilder3 = new StringBuilder();
			StringBuilder stringBuilder4 = new StringBuilder();
			StringBuilder stringBuilder5 = new StringBuilder();
			if (dataTable.Rows.Count > 0)
			{
				stringBuilder.Append("<table>");
			}
			string text = "";
			stringBuilder2.Append("<tr>");
			stringBuilder3.Append("<tr><td>班主任</td>");
			stringBuilder4.Append("<tr><td>人数</td>");
			stringBuilder5.Append("<tr><td>总平均分</td>");
			int num = 1;
			int num2 = 0;
			decimal d = 0m;
			foreach (object obj2 in dataTable.Rows)
			{
				DataRow dataRow2 = (DataRow)obj2;
				if (num == 1 || text != dataRow2["ClassPro"].ToString())
				{
					text = dataRow2["ClassPro"].ToString();
					if (num == 1)
					{
						stringBuilder2.Append("<td rowspan='4'>" + text + "</td><td>班级</td>");
					}
					else
					{
						stringBuilder2.Append("<td rowspan='4'>" + text + "</td>");
					}
				}
				stringBuilder2.Append("<td class='classname'>" + dataRow2["ClassName"].ToString() + "</td>");
				stringBuilder3.Append("<td>" + dataRow2["HeadTeacherName"].ToString() + "</td>");
				stringBuilder4.Append("<td>" + dataRow2["StuNum"].ToString() + "</td>");
				stringBuilder5.Append("<td>" + dataRow2["TotalAvg"].ToString() + "</td>");
				int num3 = 0;
				if (int.TryParse(dataRow2["StuNum"].ToString(), out num3))
				{
					num2 += num3;
				}
				decimal d2 = 0m;
				if (decimal.TryParse(dataRow2["TotalAvg"].ToString(), out d2))
				{
					d += d2 * num3;
				}
				if (num == dataTable.Rows.Count || dataRow2["ClassPro"].ToString() != dataTable.Rows[num]["ClassPro"].ToString())
				{
					stringBuilder2.Append("<td rowspan='2' class='red'>全（" + text.Substring(0, 1) + "）</td>");
					stringBuilder4.Append("<td  class='red'>" + num2 + "</td>");
					stringBuilder5.Append("<td  class='red','score'>" + Math.Round(d / num2, 2) + "</td>");
				}
				num++;
			}
			stringBuilder.Append(stringBuilder2).Append("</tr>").Append(stringBuilder3).Append("</tr>").Append(stringBuilder4).Append("</tr>").Append(stringBuilder5).Append("</tr>");
			DataTable testSubject = new YunEdu.BLL.JC_TestSubject().GetTestSubject(this.modelTest.ID);
			DataRow[] array = testSubject.Select("PropertyCode IN (1,3)");
			DataRow[] array2 = testSubject.Select("PropertyCode IN (2,3)");
			int num4 = (array.Length > array2.Length) ? array.Length : array2.Length;
			for (int i = 0; i < num4; i++)
			{
				num = 1;
				text = "";
				List<Guid> list2 = new List<Guid>();
				StringBuilder stringBuilder6 = new StringBuilder();
				StringBuilder stringBuilder7 = new StringBuilder();
				StringBuilder stringBuilder8 = new StringBuilder();
				StringBuilder stringBuilder9 = new StringBuilder();
				foreach (object obj3 in dataTable.Rows)
				{
					DataRow dataRow3 = (DataRow)obj3;
					DataRow[] array3 = testSubject.Select("PropertyCode IN(" + dataRow3["ClassPropertyCode"].ToString() + ",3)", "PropertyCode desc");
					if (num == 1)
					{
						if (i < array3.Length)
						{
							stringBuilder6.Append("<tr><td rowspan=4>" + array3[i]["SubjectName"].ToString() + "</td><td>平均分</td>");
						}
						else
						{
							stringBuilder6.Append("<tr><td rowspan=4></td><td>平均分</td>");
						}
						stringBuilder7.Append("<tr><td>优秀率</td>");
						stringBuilder8.Append("<tr><td>及格率</td>");
						stringBuilder9.Append("<tr><td>任课教师</td>");
					}
					if (text != dataRow3["ClassPro"].ToString() && num != 1)
					{
						list2.Clear();
						if (i < array3.Length)
						{
							stringBuilder6.Append("<td rowspan=4>" + array3[i]["SubjectName"].ToString() + "</td>");
						}
						else
						{
							stringBuilder6.Append("<td rowspan=4></td>");
						}
					}
					text = dataRow3["ClassPro"].ToString();
					if (i < array3.Length)
					{
						DataRow[] array4 = dataTable2.Select(string.Format("ClassID='{0}' and SubjectCode='{1}'", dataRow3["ClassID"], array3[i]["SubjectCode"]));
						if (array4.Length > 0)
						{
							list2.Add(new Guid(dataRow3["ClassID"].ToString()));
							stringBuilder6.Append("<td class='score'>" + array4[0]["平均分"].ToString() + "</td>");
							stringBuilder7.Append("<td class='score'>" + array4[0]["优秀"].ToString() + "%</td>");
							stringBuilder8.Append("<td class='score'>" + array4[0]["及格"].ToString() + "%</td>");
							stringBuilder9.Append("<td>" + array4[0]["TName"].ToString() + "</td>");
						}
						else
						{
							stringBuilder6.Append("<td></td>");
							stringBuilder7.Append("<td></td>");
							stringBuilder8.Append("<td></td>");
							stringBuilder9.Append("<td></td>");
						}
					}
					else
					{
						stringBuilder6.Append("<td></td>");
						stringBuilder7.Append("<td></td>");
						stringBuilder8.Append("<td></td>");
						stringBuilder9.Append("<td></td>");
					}
					if (num == dataTable.Rows.Count || dataRow3["ClassPro"].ToString() != dataTable.Rows[num]["ClassPro"].ToString())
					{
						if (i < array3.Length)
						{
							if (list2.Count == 0)
							{
								list2.Add(Guid.Empty);
							}
							dataTable3 = this.bllTestScores.GetTotleSLB(this.modelTest.ID.ToString(), array3[i]["SubjectCode"].ToString(), list2).Tables[0];
							if (dataTable3.Rows.Count > 0)
							{
								stringBuilder6.Append("<td class='red','score'>" + dataTable3.Rows[0]["平均分"].ToString() + "</td>");
								stringBuilder7.Append("<td class='red','score'>" + dataTable3.Rows[0]["优秀"].ToString() + "%</td>");
								stringBuilder8.Append("<td class='red','score'>" + dataTable3.Rows[0]["及格"].ToString() + "%</td>");
								stringBuilder9.Append("<td class='red'></td>");
							}
							else
							{
								stringBuilder6.Append("<td class='red','score'></td>");
								stringBuilder7.Append("<td class='red','score'></td>");
								stringBuilder8.Append("<td class='red','score'></td>");
								stringBuilder9.Append("<td class='red'></td>");
							}
						}
						else
						{
							stringBuilder6.Append("<td class='red','score'></td>");
							stringBuilder7.Append("<td class='red','score'></td>");
							stringBuilder8.Append("<td class='red','score'></td>");
							stringBuilder9.Append("<td class='red'></td>");
						}
					}
					num++;
				}
				stringBuilder.Append(stringBuilder6).Append("</tr>").Append(stringBuilder7).Append("</tr>").Append(stringBuilder8).Append("</tr>").Append(stringBuilder9).Append("</tr>");
			}
			if (dataTable.Rows.Count > 0)
			{
				stringBuilder.Append("</table>");
			}
			this.lblSanLv.Text = stringBuilder.ToString();
			base.ClientScript.RegisterClientScriptBlock(base.GetType(), "loading", "<script>parent.$('#loading').hide();</script>");
		}

		// Token: 0x040002CA RID: 714
		private YunEdu.BLL.JC_Tests bllTest = new YunEdu.BLL.JC_Tests();

		// Token: 0x040002CB RID: 715
		private YunEdu.Model.JC_Tests modelTest = new YunEdu.Model.JC_Tests();

		// Token: 0x040002CC RID: 716
		private YunEdu.BLL.JC_TestScores bllTestScores = new YunEdu.BLL.JC_TestScores();

		// Token: 0x040002CD RID: 717
		protected HtmlForm form1;

		// Token: 0x040002CE RID: 718
		protected Literal lblTitle;

		// Token: 0x040002CF RID: 719
		protected Literal lblSanLv;
	}
}
