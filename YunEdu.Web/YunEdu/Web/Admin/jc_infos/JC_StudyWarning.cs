using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000193 RID: 403
	public class JC_StudyWarning : AdminCommonJC
	{
		// Token: 0x06000B8C RID: 2956 RVA: 0x000FD668 File Offset: 0x000FB868
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Class1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			this.Area_Class1.RoleLevel = base.RoleLevel;
			this.Area_Class1.UserId = base.UserId;
			this.Area_Class1.UserName = base.UserName;
			this.Area_Class1.IsTermEnable = true;
		}

		// Token: 0x06000B8D RID: 2957 RVA: 0x000FD6CA File Offset: 0x000FB8CA
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000B8E RID: 2958 RVA: 0x000FD6D4 File Offset: 0x000FB8D4
		private void BindData(int top)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			DataTable dataTable = new DataTable();
			if (base.RoleLevel.Contains(7.ToString()) || base.RoleLevel.Contains(8.ToString()))
			{
				YunEdu.Model.JC_StudentInfos jc_StudentInfos;
				if (base.RoleLevel.Contains(8.ToString()))
				{
					string userName = base.UserName.Substring(0, base.UserName.Length - 1);
					jc_StudentInfos = this.bllStudent.GetModelByUserName(userName);
				}
				else
				{
					jc_StudentInfos = this.bllStudent.GetModel(new Guid(base.UserId));
				}
				if (jc_StudentInfos != null)
				{
					dataTable = this.bllTestRank.GetRank(top, jc_StudentInfos.GradeID.ToString(), jc_StudentInfos.ClassID.ToString(), this.hidTestList.Value, out dictionary);
					if (dataTable != null && dataTable.Rows.Count > 0)
					{
						YunEdu.Model.JC_GradeInfos model = this.bllGrade.GetModel(jc_StudentInfos.GradeID);
						YunEdu.Model.JC_ClassInfos model2 = this.bllCalss.GetModel(jc_StudentInfos.ClassID);
						if (model != null && model2 != null)
						{
							this.lblTestName.Text = string.Concat(new string[]
							{
								model.GradeName,
								" ",
								model2.ClassName,
								" ",
								dictionary["curTestName"],
								"成绩单 ",
								dictionary["curNum"],
								"人"
							});
						}
						this.lblTestList.Text = "当前对比考试：" + dictionary["testListName"];
						this._totalTestNum = dictionary["totalTestNum"];
						this.tips.Visible = true;
						this.lblTestList.Visible = true;
						this.lblTestName.Visible = true;
						this.btnTops.Visible = true;
					}
					else
					{
						this.tips.Visible = false;
						this.lblTestList.Visible = false;
						this.lblTestName.Visible = false;
						this.btnTops.Visible = false;
					}
				}
			}
			else
			{
				if (!string.IsNullOrEmpty(this.Area_Class1.ClassId))
				{
					dataTable = this.bllTestRank.GetRank(top, this.Area_Class1.GradeId, this.Area_Class1.ClassId, this.hidTestList.Value, out dictionary);
				}
				else if (!string.IsNullOrEmpty(this.Area_Class1.GradeId))
				{
					dataTable = this.bllTestRank.GetRank(top, this.Area_Class1.GradeId, "", this.hidTestList.Value, out dictionary);
				}
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					YunEdu.Model.JC_GradeInfos model3 = this.bllGrade.GetModel(new Guid(this.Area_Class1.GradeId));
					YunEdu.Model.JC_ClassInfos jc_ClassInfos = null;
					if (!string.IsNullOrEmpty(this.Area_Class1.ClassId))
					{
						jc_ClassInfos = this.bllCalss.GetModel(new Guid(this.Area_Class1.ClassId));
					}
					if (model3 != null)
					{
						if (jc_ClassInfos != null)
						{
							this.lblTestName.Text = string.Concat(new string[]
							{
								model3.GradeName,
								" ",
								jc_ClassInfos.ClassName,
								" ",
								dictionary["curTestName"],
								"成绩单 ",
								dictionary["curNum"],
								"人"
							});
						}
						else
						{
							this.lblTestName.Text = string.Concat(new string[]
							{
								model3.GradeName,
								dictionary["curTestName"],
								"成绩单 ",
								dictionary["curNum"],
								"人"
							});
						}
					}
					this.lblTestList.Text = "当前对比考试：" + dictionary["testListName"];
					this._totalTestNum = dictionary["totalTestNum"];
					this.tips.Visible = true;
					this.lblTestList.Visible = true;
					this.lblTestName.Visible = true;
					this.btnTops.Visible = true;
				}
				else
				{
					this.tips.Visible = false;
					this.lblTestList.Visible = false;
					this.lblTestName.Visible = false;
					this.btnTops.Visible = false;
				}
			}
			this.gvData.DataSource = dataTable;
			this.gvData.DataBind();
		}

		// Token: 0x06000B8F RID: 2959 RVA: 0x000FDB78 File Offset: 0x000FBD78
		protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				if (dataRowView != null)
				{
					DataTable table = dataRowView.DataView.Table;
					foreach (object obj in table.Columns)
					{
						DataColumn dataColumn = (DataColumn)obj;
						if (dataColumn.ColumnName.Contains("排") && dataColumn.ColumnName != "班级排名" && dataColumn.ColumnName != "年级排名")
						{
							string[] array = dataRowView[dataColumn.ColumnName].ToString().Split(new char[]
							{
								'/'
							});
							if (array.Length > 0 && !(array[0] == ""))
							{
								string[] array2 = this._totalTestNum.Split(new char[]
								{
									'/'
								});
								int num = 0;
								int num2 = 0;
								for (int i = 0; i < array.Length; i++)
								{
									int num3 = int.Parse(array[i]);
									if (num2 != 0)
									{
										float num4 = (float)(int.Parse(array2[i]) - num2) / (float)(int.Parse(array2[i]) - 1);
										float num5 = (float)(int.Parse(array2[i]) - num3) / (float)(int.Parse(array2[i]) - 1);
										if (num4 > num5 && (double)(num4 - num5) > 0.1)
										{
											num++;
										}
									}
									num2 = num3;
								}
								if (num == 1)
								{
									e.Row.Cells[table.Columns.IndexOf(dataColumn)].BackColor = Color.FromArgb(14282239);
								}
								else if (num == 2)
								{
									e.Row.Cells[table.Columns.IndexOf(dataColumn)].BackColor = Color.FromArgb(16768991);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000B90 RID: 2960 RVA: 0x000FDD9C File Offset: 0x000FBF9C
		protected void btnAll_Click(object sender, EventArgs e)
		{
			this.BindData(0);
		}

		// Token: 0x06000B91 RID: 2961 RVA: 0x000FDDA5 File Offset: 0x000FBFA5
		protected void btnTop10_Click(object sender, EventArgs e)
		{
			this.BindData(10);
		}

		// Token: 0x06000B92 RID: 2962 RVA: 0x000FDDAF File Offset: 0x000FBFAF
		protected void btnTop20_Click(object sender, EventArgs e)
		{
			this.BindData(20);
		}

		// Token: 0x06000B93 RID: 2963 RVA: 0x000FDDB9 File Offset: 0x000FBFB9
		protected void btnTop50_Click(object sender, EventArgs e)
		{
			this.BindData(50);
		}

		// Token: 0x06000B94 RID: 2964 RVA: 0x000FDDC3 File Offset: 0x000FBFC3
		protected void btnTop100_Click(object sender, EventArgs e)
		{
			this.BindData(100);
		}

		// Token: 0x06000B95 RID: 2965 RVA: 0x000FDDCD File Offset: 0x000FBFCD
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData(0);
		}

		// Token: 0x06000B96 RID: 2966 RVA: 0x000FDDD6 File Offset: 0x000FBFD6
		protected void btnComparison_Click(object sender, EventArgs e)
		{
			this.txtTestList.Text = base.Request.Form["txtTestList"].ToString();
			this.BindData(0);
		}

		// Token: 0x0400185F RID: 6239
		private YunEdu.BLL.JC_TestRank bllTestRank = new YunEdu.BLL.JC_TestRank();

		// Token: 0x04001860 RID: 6240
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04001861 RID: 6241
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04001862 RID: 6242
		private YunEdu.BLL.JC_ClassInfos bllCalss = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04001863 RID: 6243
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04001864 RID: 6244
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04001865 RID: 6245
		private string _totalTestNum = string.Empty;

		// Token: 0x04001866 RID: 6246
		protected HtmlForm form1;

		// Token: 0x04001867 RID: 6247
		protected Panel pnlAdminTop;

		// Token: 0x04001868 RID: 6248
		protected Area_Class Area_Class1;

		// Token: 0x04001869 RID: 6249
		protected Button btnSearch;

		// Token: 0x0400186A RID: 6250
		protected TextBox txtTestList;

		// Token: 0x0400186B RID: 6251
		protected Button btnComparison;

		// Token: 0x0400186C RID: 6252
		protected HiddenField hidTestList;

		// Token: 0x0400186D RID: 6253
		protected Label lblTestName;

		// Token: 0x0400186E RID: 6254
		protected Label lblTestList;

		// Token: 0x0400186F RID: 6255
		protected HtmlGenericControl tips;

		// Token: 0x04001870 RID: 6256
		protected HtmlGenericControl btnTops;

		// Token: 0x04001871 RID: 6257
		protected Button btnAll;

		// Token: 0x04001872 RID: 6258
		protected Button btnTop10;

		// Token: 0x04001873 RID: 6259
		protected Button btnTop20;

		// Token: 0x04001874 RID: 6260
		protected Button btnTop50;

		// Token: 0x04001875 RID: 6261
		protected Button btnTop100;

		// Token: 0x04001876 RID: 6262
		protected GridView gvData;
	}
}
