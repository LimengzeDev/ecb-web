using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.Analysis
{
	// Token: 0x020000C5 RID: 197
	public class A_StudentGrowRecord_list : AdminCommonJC
	{
		// Token: 0x06000562 RID: 1378 RVA: 0x00072F08 File Offset: 0x00071108
		private void Addll()
		{
			this.WordType.Add(1, "诚信意识");
			this.WordType.Add(1, "诚信意识");
			this.WordType.Add(1, "诚信意识");
			this.WordType.Add(1, "诚信意识");
			this.WordType.Add(1, "诚信意识");
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x00072F6C File Offset: 0x0007116C
		protected void Page_Load(object sender, EventArgs e)
		{
			this._studentId = base.Request.QueryString["studentId"];
			this._preUrl = base.Request.QueryString["preUrl"];
			this.GetArea();
			if ((base.RoleLevel.Contains(7.ToString()) || base.RoleLevel.Contains(8.ToString()) || !string.IsNullOrEmpty(this._studentId)) && !base.IsPostBack)
			{
				this.BindGridview(this.GetStrWhere());
			}
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x00073002 File Offset: 0x00071202
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x0007300C File Offset: 0x0007120C
		private string GetStrWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(this._studentId))
			{
				this.modelStudent = this.bllStudent.GetModel(new Guid(this._studentId));
				if (this.modelStudent != null)
				{
					stringBuilder.Append(string.Concat(new string[]
					{
						"SchoolColumnID=",
						this.modelStudent.ColumnId.ToString(),
						" and StudentId='",
						this.modelStudent.ID.ToString(),
						"'"
					}));
				}
				else
				{
					stringBuilder.Append("1=2");
				}
			}
			else if (base.RoleLevel.Contains(7.ToString()))
			{
				this.modelStudent = this.bllStudent.GetModelByUserName(base.UserName);
				if (this.modelStudent != null)
				{
					stringBuilder.Append(string.Concat(new string[]
					{
						"SchoolColumnID=",
						this.modelStudent.ColumnId.ToString(),
						" and StudentId='",
						this.modelStudent.ID.ToString(),
						"'"
					}));
				}
				else
				{
					stringBuilder.Append("1=2");
				}
			}
			else if (base.RoleLevel.Contains(8.ToString()))
			{
				this.modelStudent = this.bllStudent.GetModelByUserName(base.UserName.Substring(0, base.UserName.Length - 1));
				if (this.modelStudent != null)
				{
					stringBuilder.Append(string.Concat(new string[]
					{
						"SchoolColumnID=",
						this.modelStudent.ColumnId.ToString(),
						" and StudentId='",
						this.modelStudent.ID.ToString(),
						"'"
					}));
				}
				else
				{
					stringBuilder.Append("1=2");
				}
			}
			else
			{
				string text = "";
				if (!string.IsNullOrEmpty(this.hidChildSchool.Value))
				{
					text = this.hidChildSchool.Value;
				}
				else if (!string.IsNullOrEmpty(this.hidSchoolId.Value))
				{
					text = this.hidSchoolId.Value;
				}
				if (!string.IsNullOrEmpty(text))
				{
					stringBuilder.Append("SchoolColumnID=" + text);
				}
				if (!string.IsNullOrEmpty(this.hidGradeId.Value))
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(" and ");
					}
					stringBuilder.Append(" GradeId='" + this.hidGradeId.Value + "'");
				}
				if (!string.IsNullOrEmpty(this.hidClassId.Value))
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(" and ");
					}
					stringBuilder.Append(" ClassId='" + this.hidClassId.Value + "'");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x00073350 File Offset: 0x00071550
		private void BindGradeInfos(string schoolId, string selectedValue = "")
		{
			YunEdu.BLL.JC_GradeInfos jc_GradeInfos = new YunEdu.BLL.JC_GradeInfos();
			DataSet dataSet = new DataSet();
			if (base.RoleLevel.Contains(4.ToString()) || base.RoleLevel.Contains(3.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(1.ToString()))
			{
				dataSet = jc_GradeInfos.GetGradeBySchoolYear(schoolId, base.ModelTermInfos(schoolId).SchoolYear);
			}
			else if (base.RoleLevel.Contains(6.ToString()))
			{
				dataSet = new YunEdu.BLL.JC_Subjects().GetTeachGrade(this.modelArea.ColumnID, base.UserName);
			}
			else if (base.RoleLevel.Contains(8.ToString()))
			{
				string text = base.UserName;
				text = text.Substring(0, text.Length - 1);
				YunEdu.Model.JC_StudentInfos modelByUserName = new YunEdu.BLL.JC_StudentInfos().GetModelByUserName(text);
				if (modelByUserName != null)
				{
					selectedValue = modelByUserName.GradeID.ToString();
					dataSet = jc_GradeInfos.GetList("ID='" + modelByUserName.GradeID.ToString() + "'");
				}
			}
			else if (base.RoleLevel.Contains(7.ToString()))
			{
				YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel(new Guid(base.UserId));
				if (model != null)
				{
					selectedValue = model.GradeID.ToString();
					dataSet = jc_GradeInfos.GetList("ID='" + model.GradeID.ToString() + "'");
				}
			}
			else
			{
				dataSet = jc_GradeInfos.GetGradeBySchoolYear(schoolId, base.ModelTermInfos(schoolId).SchoolYear);
			}
			if (dataSet != null && dataSet.Tables.Count > 0)
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlGrade, dataSet.Tables[0], "", "GradeName", "ID", "请选择", "");
				if (!string.IsNullOrEmpty(selectedValue))
				{
					this.ddlGrade.SelectedValue = selectedValue;
					this.hidGradeId.Value = selectedValue;
					this.BindClassInfos(new Guid(selectedValue), this.hidClassId.Value);
					return;
				}
				if (base.RoleLevel.Contains(8.ToString()) || base.RoleLevel.Contains(7.ToString()))
				{
					this.BindClassInfos(Guid.Empty, "");
				}
			}
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x000735E8 File Offset: 0x000717E8
		private void BindClassInfos(Guid gradeId, string selectedValue = "")
		{
			YunEdu.BLL.JC_ClassInfos jc_ClassInfos = new YunEdu.BLL.JC_ClassInfos();
			DataSet dataSet = new DataSet();
			if (base.RoleLevel.Contains(4.ToString()) || base.RoleLevel.Contains(3.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(1.ToString()))
			{
				dataSet = jc_ClassInfos.GetList(0, string.Format("GradeId='{0}'", gradeId.ToString()), "OrderId");
			}
			else if (base.RoleLevel.Contains(6.ToString()))
			{
				dataSet = GetRecordByPageOrder.GetModel(string.Format("JC_Subjects a join JC_ClassInfos b on a.ClassID=b.ID and a.TeacherNo='{0}' and a.GradeID='{1}'", base.UserName, gradeId), "distinct b.ID,b.ClassName", "", null);
			}
			else if (base.RoleLevel.Contains(8.ToString()))
			{
				string text = base.UserName;
				text = text.Substring(0, text.Length - 1);
				YunEdu.Model.JC_StudentInfos modelByUserName = new YunEdu.BLL.JC_StudentInfos().GetModelByUserName(text);
				if (modelByUserName != null)
				{
					selectedValue = modelByUserName.ClassID.ToString();
					dataSet = jc_ClassInfos.GetList("ID='" + modelByUserName.ClassID + "'", "*", "OrderId");
				}
			}
			else if (base.RoleLevel.Contains(7.ToString()))
			{
				YunEdu.Model.JC_StudentInfos modelByUserName2 = new YunEdu.BLL.JC_StudentInfos().GetModelByUserName(base.UserName);
				if (modelByUserName2 != null)
				{
					selectedValue = modelByUserName2.ClassID.ToString();
					dataSet = jc_ClassInfos.GetList("ID='" + modelByUserName2.ClassID + "'", "*", "OrderId");
				}
			}
			else
			{
				dataSet = jc_ClassInfos.GetList(0, string.Format("GradeId='{0}'", gradeId.ToString()), "OrderId");
			}
			if (dataSet != null && dataSet.Tables.Count > 0)
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlClass, dataSet.Tables[0], "", "ClassName", "ID", "请选择", "");
				if (!string.IsNullOrEmpty(selectedValue))
				{
					this.hidClassId.Value = selectedValue;
					this.ddlClass.SelectedValue = selectedValue;
				}
			}
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x00073848 File Offset: 0x00071A48
		private void GetArea()
		{
			string columnPath;
			if (!base.IsPostBack)
			{
				if (!string.IsNullOrEmpty(this._studentId))
				{
					this.modelStudent = this.bllStudent.GetModel(new Guid(this._studentId));
					if (this.modelStudent != null && this.modelStudent.ColumnId != null)
					{
						columnPath = this.modelStudent.ColumnPath;
						this.hidSchoolId.Value = this.modelStudent.ColumnId.ToString();
					}
					else
					{
						columnPath = base.modelAreaUser.ColumnPath;
						this.hidSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
					}
				}
				else
				{
					columnPath = base.modelAreaUser.ColumnPath;
					this.hidSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
				}
			}
			else if (string.IsNullOrEmpty(this.hidSchoolId.Value))
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hidSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
			}
			else
			{
				this.modelArea = this.bllArea.GetModel(int.Parse(this.hidSchoolId.Value));
				if (this.modelArea == null)
				{
					return;
				}
				columnPath = this.modelArea.ColumnPath;
			}
			if (string.IsNullOrEmpty(columnPath))
			{
				return;
			}
			string[] array = columnPath.Split(new char[]
			{
				'|'
			});
			this.bllArea.BindAreaDropDown(this.S1, "", base.IsPostBack, "", "请选择市", "", false);
			this.bllArea.BindAreaDropDown(this.S2, "", base.IsPostBack, "", "请选择市", "", false);
			this.bllArea.BindAreaDropDown(this.S3, "", base.IsPostBack, "", "请选择市", "", false);
			this.bllArea.BindAreaDropDown(this.ddlChildSchool, "", base.IsPostBack, "", "请选择市", "", false);
			GetRecordByPageOrder.BindDropDownList(this.ddlGrade, null, "", "GradeName", "ID", "请选择年级", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlClass, null, "", "ClassName", "ID", "请选择班级", "");
			switch (array.Length)
			{
			case 1:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, "", "请选择市", "", false);
				return;
			case 2:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, "", "请选择县区", "", false);
				return;
			case 3:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, "", "请选择学校", "", false);
				return;
			case 4:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
				if (!base.IsPostBack)
				{
					this.pnlSchool.Visible = false;
				}
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, "", "请选择学校", "", false);
				if (this.ddlChildSchool.Items.Count > 1)
				{
					this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
					if (!string.IsNullOrEmpty(this.hidChildSchool.Value))
					{
						this.ddlChildSchool.SelectedValue = this.hidChildSchool.Value;
					}
				}
				this.BindGradeInfos(array[3], this.hidGradeId.Value);
				return;
			case 5:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
				this.pnlSchool.Visible = false;
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, array[4], "请选择附属学校", "", false);
				this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
				this.BindGradeInfos(array[4], this.hidGradeId.Value);
				if (!base.IsPostBack)
				{
					this.pnlSchool.Visible = false;
				}
				return;
			default:
				return;
			}
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x00073E18 File Offset: 0x00072018
		private void BindGridview(string strWhere)
		{
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("学生姓名");
			dataTable.Columns.Add("诚信意识");
			dataTable.Columns.Add("规则意识");
			dataTable.Columns.Add("集体意识");
			dataTable.Columns.Add("集体荣誉");
			dataTable.Columns.Add("高级荣誉");
			dataTable.Columns.Add("小计");
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			foreach (object obj in this.bllStudent.GetList("ClassID='" + this.hidClassId.Value + "'").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				DataRow dataRow2 = dataTable.NewRow();
				dataRow2[0] = dataRow["StudentName"].ToString();
				int count = GetRecordByPageOrder.GetCount("JC_StudentGrowRecord", string.Concat(new object[]
				{
					"TypeCode = 1 and StudentId='",
					dataRow["ID"],
					"' and ",
					strWhere
				}), null);
				dataRow2["诚信意识"] = count;
				num2 += count;
				int count2 = GetRecordByPageOrder.GetCount("JC_StudentGrowRecord", string.Concat(new object[]
				{
					"TypeCode = 2 and StudentId='",
					dataRow["ID"],
					"' and ",
					strWhere
				}), null);
				dataRow2["规则意识"] = count2;
				num3 += count2;
				int count3 = GetRecordByPageOrder.GetCount("JC_StudentGrowRecord", string.Concat(new object[]
				{
					"TypeCode = 3 and StudentId='",
					dataRow["ID"],
					"' and ",
					strWhere
				}), null);
				dataRow2["集体意识"] = count3;
				num4 += count3;
				int count4 = GetRecordByPageOrder.GetCount("JC_StudentGrowRecord", string.Concat(new object[]
				{
					"TypeCode = 4 and StudentId='",
					dataRow["ID"],
					"' and ",
					strWhere
				}), null);
				dataRow2["集体荣誉"] = count4;
				num5 += count4;
				int count5 = GetRecordByPageOrder.GetCount("JC_StudentGrowRecord", string.Concat(new object[]
				{
					"TypeCode = 5 and StudentId='",
					dataRow["ID"],
					"' and ",
					strWhere
				}), null);
				dataRow2["高级荣誉"] = count5;
				num6 += count5;
				dataRow2["小计"] = count + count2 + count3 + count4 + count5;
				dataTable.Rows.Add(dataRow2);
			}
			DataRow dataRow3 = dataTable.NewRow();
			num += num2 + num3 + num4 + num5 + num6;
			dataRow3[0] = "合计";
			dataRow3["诚信意识"] = num2;
			dataRow3["规则意识"] = num3;
			dataRow3["集体意识"] = num4;
			dataRow3["集体荣誉"] = num5;
			dataRow3["高级荣誉"] = num6;
			dataRow3["小计"] = num;
			dataTable.Rows.Add(dataRow3);
			this.GridView1.DataSource = dataTable;
			this.GridView1.DataBind();
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x00074220 File Offset: 0x00072420
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindGridview(this.GetStrWhere());
		}

		// Token: 0x04000ABD RID: 2749
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000ABE RID: 2750
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000ABF RID: 2751
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000AC0 RID: 2752
		private YunEdu.Model.JC_StudentInfos modelStudent = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x04000AC1 RID: 2753
		private YunEdu.BLL.aspnet_Users bllUser = new YunEdu.BLL.aspnet_Users();

		// Token: 0x04000AC2 RID: 2754
		private YunEdu.BLL.JC_StudentGrowRecord bllStuGrowRecord = new YunEdu.BLL.JC_StudentGrowRecord();

		// Token: 0x04000AC3 RID: 2755
		private YunEdu.Model.JC_StudentGrowRecord modelStuGrowRecord = new YunEdu.Model.JC_StudentGrowRecord();

		// Token: 0x04000AC4 RID: 2756
		private string _studentId = string.Empty;

		// Token: 0x04000AC5 RID: 2757
		private string _preUrl = string.Empty;

		// Token: 0x04000AC6 RID: 2758
		private Dictionary<int, string> WordType = new Dictionary<int, string>();

		// Token: 0x04000AC7 RID: 2759
		protected HtmlForm form1;

		// Token: 0x04000AC8 RID: 2760
		protected Panel pnlButtons;

		// Token: 0x04000AC9 RID: 2761
		protected Button btnOpen;

		// Token: 0x04000ACA RID: 2762
		protected Panel pnlSearch;

		// Token: 0x04000ACB RID: 2763
		protected Panel pnlArea;

		// Token: 0x04000ACC RID: 2764
		protected Panel pnlSchool;

		// Token: 0x04000ACD RID: 2765
		protected DropDownList S1;

		// Token: 0x04000ACE RID: 2766
		protected DropDownList S2;

		// Token: 0x04000ACF RID: 2767
		protected DropDownList S3;

		// Token: 0x04000AD0 RID: 2768
		protected DropDownList ddlChildSchool;

		// Token: 0x04000AD1 RID: 2769
		protected DropDownList ddlGrade;

		// Token: 0x04000AD2 RID: 2770
		protected DropDownList ddlClass;

		// Token: 0x04000AD3 RID: 2771
		protected Button btnSearch;

		// Token: 0x04000AD4 RID: 2772
		protected GridView GridView1;

		// Token: 0x04000AD5 RID: 2773
		protected HiddenField hidSchoolId;

		// Token: 0x04000AD6 RID: 2774
		protected HiddenField hidChildSchool;

		// Token: 0x04000AD7 RID: 2775
		protected HiddenField hidGradeId;

		// Token: 0x04000AD8 RID: 2776
		protected HiddenField hidClassId;
	}
}
