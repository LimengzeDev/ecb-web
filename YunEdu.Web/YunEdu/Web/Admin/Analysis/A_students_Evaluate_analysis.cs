using System;
using System.Configuration;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.Analysis
{
	// Token: 0x02000103 RID: 259
	public class A_students_Evaluate_analysis : AdminCommonJC
	{
		// Token: 0x060006E3 RID: 1763 RVA: 0x000946BC File Offset: 0x000928BC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["areaColumnId"] != null)
			{
				this._areaColumnId = base.Request.QueryString["areaColumnId"].ToString();
				this.hidSchoolId.Value = this._areaColumnId;
			}
			if (this.hidSchoolId.Value.Equals("0"))
			{
				this.hidSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
				this.modelAreaSelect = this.bllArea.GetModel(int.Parse(this.hidSchoolId.Value));
			}
			if (ConfigurationManager.AppSettings["OpenWebFileServer"].ToString().Equals("1"))
			{
				this._openWebFileServerUrl = ConfigurationManager.AppSettings["OpenWebFileServerUrl"].ToString();
			}
			this.GetArea();
			if (!this.Page.IsPostBack)
			{
				if (base.Request.QueryString["columnId"] != null)
				{
					YunEdu.Model.BM_Areas bm_Areas = new YunEdu.Model.BM_Areas();
					bm_Areas = this.bllArea.GetModel(int.Parse(base.Request.QueryString["columnId"].ToString()));
					if (bm_Areas != null)
					{
						if (bm_Areas.ColumnDepth >= 4)
						{
							this.S3.SelectedValue = base.Request.QueryString["columnId"].ToString();
						}
						else if (bm_Areas.ColumnDepth == 3)
						{
							this.S2.SelectedValue = base.Request.QueryString["columnId"].ToString();
							this.S1.SelectedValue = bm_Areas.ParentID.ToString();
							this.bllArea.BindColumnList("ColumnDepth=4 and parentId=" + this.S2.SelectedValue + " and IsDelete=0 ", 2, this.S3, "", true, "请选择学校");
						}
						else
						{
							this.S1.SelectedValue = base.Request.QueryString["columnId"].ToString();
							this.bllArea.BindColumnList("ColumnDepth=3 and parentId=" + this.S1.SelectedValue + " and IsDelete=0 ", 2, this.S2, "", true, "请选择县区");
						}
						this.hidSchoolId.Value = bm_Areas.ColumnID.ToString();
					}
				}
				this.BindGridview(this.GetStrWhere());
			}
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x00094944 File Offset: 0x00092B44
		private void GetArea()
		{
			string columnPath;
			if (!base.IsPostBack)
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hidSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
			}
			else
			{
				if (string.IsNullOrEmpty(this.hidSchoolId.Value))
				{
					return;
				}
				this.modeArea = this.bllArea.GetModel(int.Parse(this.hidSchoolId.Value));
				if (this.modeArea == null)
				{
					return;
				}
				columnPath = this.modeArea.ColumnPath;
			}
			if (string.IsNullOrEmpty(columnPath))
			{
				return;
			}
			string[] array = columnPath.Split(new char[]
			{
				'|'
			});
			switch (array.Length)
			{
			case 1:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, "", "请选择市", "", false);
				break;
			case 2:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, "", "请选择县区", "", false);
				break;
			case 3:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, "", "请选择学校", "", false);
				break;
			case 4:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, "", "请选择学校", "", false);
				if (this.ddlChildSchool.Items.Count > 1)
				{
					this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
					if (!string.IsNullOrEmpty(this.hidSchoolId.Value))
					{
						this.ddlChildSchool.SelectedValue = this.hidSchoolId.Value;
					}
				}
				break;
			case 5:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, array[4], "请选择附属学校", "", false);
				this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
				break;
			}
			DataTable dt = this.bllTermInfos.GetList("SchoolColumnId=" + this.hidSchoolId.Value).Tables[0];
			dt = this.bllGrade.GetGradeBySchoolYear(this.hidSchoolId.Value, base.ModelTermInfos(this.hidSchoolId.Value).SchoolYear).Tables[0];
			if (base.User.IsInRole("Teacher"))
			{
				dt = GetRecordByPageOrder.GetModel(string.Format("JC_Subjects a join JC_GradeInfos b on a.GradeID=b.ID and a.TeacherNo='{0}'", base.UserName), "distinct b.ID,b.GradeName", "a.ColumnId=" + this.hidSchoolId.Value, null).Tables[0];
			}
			GetRecordByPageOrder.BindDropDownList(this.ddlGrade, dt, "", "GradeName", "ID", "请选择年级", "");
			if (!string.IsNullOrEmpty(this.hidGradeId.Value))
			{
				this.ddlGrade.SelectedValue = this.hidGradeId.Value;
				dt = this.bllClass.GetList(string.Format("GradeId='{0}'", this.hidGradeId.Value), "*", "OrderId").Tables[0];
				if (base.User.IsInRole("Teacher"))
				{
					dt = GetRecordByPageOrder.GetModel(string.Format("JC_Subjects a join JC_ClassInfos b on a.ClassID=b.ID and a.TeacherNo='{0}' and a.GradeID='{1}'", base.UserName, this.hidGradeId.Value), "distinct b.ID,b.ClassName", "", null).Tables[0];
				}
				GetRecordByPageOrder.BindDropDownList(this.ddlClass, dt, "", "ClassName", "ID", "请选择班级", "");
				if (!string.IsNullOrEmpty(this.hidClassId.Value))
				{
					this.ddlClass.SelectedValue = this.hidClassId.Value;
					return;
				}
			}
			else
			{
				this.ddlClass.Items.Clear();
				this.ddlClass.Items.Insert(0, new ListItem("==请选择班级==", ""));
			}
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x00094EFC File Offset: 0x000930FC
		private void BindGridview(string strWhere)
		{
			if (string.IsNullOrEmpty(this.hidClassId.Value))
			{
				return;
			}
			string text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.images) + "评价统计结果" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
			base.Server.MapPath(text);
			DataTable dataTable = new DataTable();
			string areaStrWhere = this.GetAreaStrWhere();
			dataTable.Columns.Add("项目");
			dataTable.Columns.Add("表扬");
			dataTable.Columns.Add("批评");
			dataTable.Columns.Add("小计");
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			foreach (object obj in this.bllStudentInfos.GetList(areaStrWhere).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				DataRow dataRow2 = dataTable.NewRow();
				int count = GetRecordByPageOrder.GetCount("JC_StudentEvaluate", "TypeCode=1 and (StudentId='" + dataRow["ID"].ToString() + "')" + strWhere, null);
				int count2 = GetRecordByPageOrder.GetCount("JC_StudentEvaluate", "TypeCode=2 and (StudentId='" + dataRow["ID"].ToString() + "')" + strWhere, null);
				if (count != 0 || count2 != 0)
				{
					dataRow2[0] = dataRow["StudentName"].ToString();
					dataRow2["表扬"] = count;
					num2 += count;
					dataRow2["批评"] = count2;
					num3 += count2;
					dataRow2["小计"] = count + count2;
					dataTable.Rows.Add(dataRow2);
				}
			}
			DataRow dataRow3 = dataTable.NewRow();
			num += num2 + num3;
			dataRow3[0] = "合计";
			dataRow3["表扬"] = num2;
			dataRow3["批评"] = num3;
			dataRow3["小计"] = num;
			dataTable.Rows.Add(dataRow3);
			this.GridView1.DataSource = dataTable;
			this.GridView1.DataBind();
			if (this.chxIsGraphic.Checked)
			{
				if (dataTable.Columns.IndexOf("小计") > 0)
				{
					dataTable.Columns.Remove("小计");
				}
				if (dataTable.Rows[dataTable.Rows.Count - 1]["项目"].ToString() == "合计")
				{
					dataTable.Rows.RemoveAt(dataTable.Rows.Count - 1);
				}
				this.container.Visible = true;
				this.GridView1.Style["display"] = "none";
			}
			else
			{
				this.GridView1.Style["display"] = "table";
				this.container.Visible = false;
			}
			this.GridView1.DataSource = dataTable;
			this.GridView1.DataBind();
			if (dataTable.Rows.Count > 0)
			{
				if (!strWhere.Equals("") && this.modelAreaSelect.ColumnID != base.modelAreaUser.ColumnID)
				{
					text = CodeTable.GetDirectoryTemp(this.modelAreaSelect.ColumnPath, base.UserName, CodeTable.FileType.files) + "评价统计结果" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
				}
				dataTable = dataTable.DefaultView.ToTable();
				string rootPath = base.Server.MapPath("/");
				DataToExcel.ExportEasy(dataTable, "", text, rootPath);
				this.hlDownload.Text = "获奖级别统计结果下载地址，请点击链接地址或点击鼠标右键后选择<目标另存为>下载";
				this.hlDownload.NavigateUrl = text;
			}
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x0009531C File Offset: 0x0009351C
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x0009532C File Offset: 0x0009352C
		private string GetAreaStrWhere()
		{
			string text = "1=1 ";
			if (!string.IsNullOrEmpty(this.hidClassId.Value))
			{
				text = text + " and ClassID='" + this.hidClassId.Value + "'";
			}
			if (!string.IsNullOrEmpty(this.hidGradeId.Value))
			{
				text = text + " and GradeID='" + this.hidGradeId.Value + "'";
			}
			return text;
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x0009539C File Offset: 0x0009359C
		private string GetStrWhere()
		{
			return this.strWhere;
		}

		// Token: 0x04000D27 RID: 3367
		private string _strWhere = "";

		// Token: 0x04000D28 RID: 3368
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04000D29 RID: 3369
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04000D2A RID: 3370
		private YunEdu.BLL.JC_Homeworks bllHomeworks = new YunEdu.BLL.JC_Homeworks();

		// Token: 0x04000D2B RID: 3371
		private YunEdu.Model.JC_GradeInfos modeGradeInfos = new YunEdu.Model.JC_GradeInfos();

		// Token: 0x04000D2C RID: 3372
		private YunEdu.BLL.JC_TermInfos bllTermInfos = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x04000D2D RID: 3373
		private YunEdu.BLL.JC_StudentInfos bllStudentInfos = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000D2E RID: 3374
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000D2F RID: 3375
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000D30 RID: 3376
		private YunEdu.Model.BM_Areas modelAreaSelect = new YunEdu.Model.BM_Areas();

		// Token: 0x04000D31 RID: 3377
		private AdminCommon ac = new AdminCommon();

		// Token: 0x04000D32 RID: 3378
		private string _openWebFileServerUrl = "";

		// Token: 0x04000D33 RID: 3379
		private string _areaColumnId = "0";

		// Token: 0x04000D34 RID: 3380
		private string strWhere = "";

		// Token: 0x04000D35 RID: 3381
		protected HtmlForm form1;

		// Token: 0x04000D36 RID: 3382
		protected Panel pnlTips;

		// Token: 0x04000D37 RID: 3383
		protected HiddenField hidSchoolId;

		// Token: 0x04000D38 RID: 3384
		protected HiddenField hidGradeId;

		// Token: 0x04000D39 RID: 3385
		protected HiddenField hidClassId;

		// Token: 0x04000D3A RID: 3386
		protected DropDownList S1;

		// Token: 0x04000D3B RID: 3387
		protected DropDownList S2;

		// Token: 0x04000D3C RID: 3388
		protected DropDownList S3;

		// Token: 0x04000D3D RID: 3389
		protected DropDownList ddlChildSchool;

		// Token: 0x04000D3E RID: 3390
		protected DropDownList ddlGrade;

		// Token: 0x04000D3F RID: 3391
		protected DropDownList ddlClass;

		// Token: 0x04000D40 RID: 3392
		protected CheckBox chxIsGraphic;

		// Token: 0x04000D41 RID: 3393
		protected Button btnSearch;

		// Token: 0x04000D42 RID: 3394
		protected CustomValidator CustomValidator;

		// Token: 0x04000D43 RID: 3395
		protected RequiredFieldValidator ClassValidator;

		// Token: 0x04000D44 RID: 3396
		protected GridView GridView1;

		// Token: 0x04000D45 RID: 3397
		protected HtmlGenericControl container;

		// Token: 0x04000D46 RID: 3398
		protected HyperLink hlDownload;

		// Token: 0x04000D47 RID: 3399
		protected Label lblMessage;
	}
}
