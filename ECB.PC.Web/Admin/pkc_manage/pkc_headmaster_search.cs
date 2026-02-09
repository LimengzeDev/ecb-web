using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.Admin.pkc_manage
{
	// Token: 0x020000B3 RID: 179
	public class pkc_headmaster_search : AdminCommonJC
	{
		// Token: 0x060004D5 RID: 1237 RVA: 0x0006D344 File Offset: 0x0006B544
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = base.RoleLevel.Contains(6.ToString());
			if (!flag)
			{
				throw new Exception("无权查看，当前用户不是教师！");
			}
			int count = GetRecordByPageOrder.GetCount("JC_ClassInfos", string.Concat(new string[]
			{
				"SchoolId='",
				base.modelAreaUser.ColumnID.ToString(),
				"'and TeacherNo='",
				base.UserName,
				"'"
			}), null);
			bool flag2 = count > 0;
			if (flag2)
			{
				this.GetArea();
				bool flag3 = !base.IsPostBack;
				if (flag3)
				{
					this.BindData();
				}
				return;
			}
			throw new Exception("无权查看，当前用户不是班主任！");
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x00007CA4 File Offset: 0x00005EA4
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x0006D404 File Offset: 0x0006B604
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			string modelField = GetRecordByPageOrder.GetModelField("JC_ClassInfos", "GradeId", string.Concat(new string[]
			{
				"SchoolId='",
				base.modelAreaUser.ColumnID.ToString(),
				"'and TeacherNo='",
				base.UserName,
				"'"
			}));
			string text = string.Empty;
			string text2 = string.Empty;
			bool flag = !base.IsPostBack;
			if (flag)
			{
				text = base.modelAreaUser.ColumnID.ToString();
				text2 = base.modelAreaUser.ColumnPath;
			}
			else
			{
				bool flag2 = !string.IsNullOrEmpty(this.hidChildSchool.Value);
				if (flag2)
				{
					this.modelArea = this.bllArea.GetModel(int.Parse(this.hidChildSchool.Value));
				}
				else
				{
					bool flag3 = !string.IsNullOrEmpty(this.hidSchoolId.Value);
					if (flag3)
					{
						this.modelArea = this.bllArea.GetModel(int.Parse(this.hidSchoolId.Value));
					}
				}
				bool flag4 = this.modelArea != null && this.modelArea.ColumnID != 0;
				if (flag4)
				{
					text = this.modelArea.ColumnID.ToString();
					text2 = this.modelArea.ColumnPath;
				}
			}
			stringBuilder.Append(string.Concat(new string[]
			{
				"(ColumnId=",
				text,
				" or ColumnPath like '",
				text2,
				"|%')"
			}));
			bool flag5 = !string.IsNullOrEmpty(modelField);
			if (flag5)
			{
				bool flag6 = stringBuilder.Length > 0;
				if (flag6)
				{
					stringBuilder.Append(" and ");
				}
				stringBuilder.Append("GradeId='" + modelField + "'");
			}
			bool flag7 = !string.IsNullOrEmpty(this.hidClassId.Value);
			if (flag7)
			{
				bool flag8 = stringBuilder.Length > 0;
				if (flag8)
				{
					stringBuilder.Append(" and ");
				}
				stringBuilder.Append("ClassId='" + this.hidClassId.Value + "'");
			}
			bool flag9 = !string.IsNullOrEmpty(this.dorpShowSize.SelectedValue) && !this.dorpShowSize.SelectedValue.ToString().Equals("0");
			if (flag9)
			{
				this.AspNetPager1.PageSize = int.Parse(this.dorpShowSize.SelectedValue);
			}
			bool flag10 = !string.IsNullOrEmpty(this.dropType.SelectedValue) && !this.dropType.SelectedValue.ToString().Equals("0");
			if (flag10)
			{
				bool flag11 = stringBuilder.Length > 0;
				if (flag11)
				{
					stringBuilder.Append(" and ");
				}
				string text3 = StringPlus.Filter(this.inputName.Text, "html");
				string selectedValue = this.dropType.SelectedValue;
				string a = selectedValue;
				if (a == "1")
				{
					stringBuilder.Append("TestTitle like '%" + this.inputName.Text + "%'");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x0006D754 File Offset: 0x0006B954
		private void BindData()
		{
			DataTable dataTable = new DataTable();
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("PKC_Tests", where, null);
			dataTable.Columns.Add("TestId");
			dataTable.Columns.Add("TestTitle");
			dataTable.Columns.Add("TestObject");
			dataTable.Columns.Add("TestStartDate");
			dataTable.Columns.Add("TestEndDate");
			dataTable.Columns.Add("TestInstruction");
			dataTable.Columns.Add("TestAddDate");
			dataTable.Columns.Add("IsEnabled");
			dataTable.Columns.Add("PropertyName");
			foreach (object obj in GetRecordByPageOrder.GetList("PKC_Tests", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", where, " TestAddDate desc ", null).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				DataRow dataRow2 = dataTable.NewRow();
				dataRow2["TestId"] = dataRow["TestId"].ToString();
				bool flag = !string.IsNullOrEmpty(dataRow["PropertyCode"].ToString());
				if (flag)
				{
					dataRow2["PropertyName"] = GetRecordByPageOrder.GetModelField("Site_Dictionary", "DictText", "DictTypeId=48 and DictValue=" + dataRow["PropertyCode"].ToString());
				}
				else
				{
					dataRow2["PropertyName"] = "";
				}
				this.modeltests = this.blltests.GetModel(new Guid(dataRow["TestId"].ToString()));
				dataRow2["TestTitle"] = this.modeltests.TestTitle;
				dataRow2["TestStartDate"] = this.modeltests.TestStartDate;
				dataRow2["TestEndDate"] = this.modeltests.TestEndDate;
				dataRow2["TestInstruction"] = this.modeltests.TestInstruction;
				dataRow2["TestAddDate"] = this.modeltests.TestAddDate;
				dataRow2["IsEnabled"] = this.modeltests.IsEnabled;
				this.modelArea = this.bllArea.GetModel(int.Parse(dataRow["ColumnId"].ToString()));
				dataRow2["TestObject"] = this.modelArea.AreaName;
				bool flag2 = !dataRow["TermId"].ToString().Equals("00000000-0000-0000-0000-000000000000");
				if (flag2)
				{
					this.modelJC_TermInfos = this.bllJC_TermInfos.GetModel(new Guid(dataRow["TermId"].ToString()));
					DataRow dataRow3 = dataRow2;
					DataRow dataRow4 = dataRow3;
					string columnName = "TestObject";
					object obj2 = dataRow3["TestObject"];
					dataRow4[columnName] = ((obj2 != null) ? obj2.ToString() : null) + this.modelJC_TermInfos.TermName;
				}
				bool flag3 = !dataRow["GradeId"].ToString().Equals("00000000-0000-0000-0000-000000000000");
				if (flag3)
				{
					this.modelJC_GradeInfos = this.bllJC_GradeInfos.GetModel(new Guid(dataRow["GradeId"].ToString()));
					DataRow dataRow3 = dataRow2;
					DataRow dataRow5 = dataRow3;
					string columnName2 = "TestObject";
					object obj3 = dataRow3["TestObject"];
					dataRow5[columnName2] = ((obj3 != null) ? obj3.ToString() : null) + this.modelJC_GradeInfos.GradeName;
				}
				bool flag4 = !dataRow["ClassId"].ToString().Equals("00000000-0000-0000-0000-000000000000");
				if (flag4)
				{
					this.modelJC_ClassInfos = this.bllJC_ClassInfos.GetModel(new Guid(dataRow["ClassId"].ToString()));
					DataRow dataRow3 = dataRow2;
					DataRow dataRow6 = dataRow3;
					string columnName3 = "TestObject";
					object obj4 = dataRow3["TestObject"];
					dataRow6[columnName3] = ((obj4 != null) ? obj4.ToString() : null) + this.modelJC_ClassInfos.ClassName;
				}
				dataTable.Rows.Add(dataRow2);
			}
			this.gvTestList.DataSource = dataTable;
			this.gvTestList.DataBind();
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x0006DC00 File Offset: 0x0006BE00
		private void BindGradeInfos(string schoolid, string selectedValue = "")
		{
			YunEdu.BLL.JC_GradeInfos jc_GradeInfos = new YunEdu.BLL.JC_GradeInfos();
			DataSet dataSet = new DataSet();
			bool flag = base.RoleLevel.Contains(4.ToString()) || base.RoleLevel.Contains(3.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(1.ToString());
			if (flag)
			{
				dataSet = jc_GradeInfos.GetGradeBySchoolYear(schoolid, base.ModelTermInfos(schoolid).SchoolYear);
			}
			else
			{
				bool flag2 = base.RoleLevel.Contains(6.ToString());
				if (flag2)
				{
					dataSet = new YunEdu.BLL.JC_Subjects().GetTeachGrade(int.Parse(schoolid), base.UserName);
				}
				else
				{
					bool flag3 = base.RoleLevel.Contains(8.ToString());
					if (flag3)
					{
						string text = base.UserName;
						text = text.Substring(0, text.Length - 1);
						YunEdu.Model.JC_StudentInfos modelByUserName = new YunEdu.BLL.JC_StudentInfos().GetModelByUserName(text);
						bool flag4 = modelByUserName != null;
						if (flag4)
						{
							selectedValue = modelByUserName.GradeID.ToString();
							dataSet = jc_GradeInfos.GetList("ID='" + modelByUserName.GradeID.ToString() + "'");
						}
					}
					else
					{
						bool flag5 = base.RoleLevel.Contains(7.ToString());
						if (flag5)
						{
							YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel(new Guid(base.UserId));
							bool flag6 = model != null;
							if (flag6)
							{
								selectedValue = model.GradeID.ToString();
								dataSet = jc_GradeInfos.GetList("ID='" + model.GradeID.ToString() + "'");
							}
						}
						else
						{
							dataSet = jc_GradeInfos.GetGradeBySchoolYear(schoolid, base.ModelTermInfos(schoolid).SchoolYear);
						}
					}
				}
			}
			bool flag7 = dataSet != null && dataSet.Tables.Count > 0;
			if (flag7)
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlGrade, dataSet.Tables[0], "", "GradeName", "ID", "请选择", "");
				bool flag8 = !string.IsNullOrEmpty(selectedValue);
				if (flag8)
				{
					this.ddlGrade.SelectedValue = selectedValue;
					this.hidGradeId.Value = selectedValue;
					this.BindClassInfos(new Guid(selectedValue), this.hidClassId.Value);
				}
			}
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x0006DE94 File Offset: 0x0006C094
		private void BindClassInfos(Guid gradeId, string selectedValue = "")
		{
			YunEdu.BLL.JC_ClassInfos jc_ClassInfos = new YunEdu.BLL.JC_ClassInfos();
			DataSet dataSet = new DataSet();
			bool flag = base.RoleLevel.Contains(1.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(3.ToString()) || base.RoleLevel.Contains(4.ToString());
			if (flag)
			{
				dataSet = jc_ClassInfos.GetList(0, string.Format("GradeId='{0}'", gradeId.ToString()), "OrderId");
			}
			else
			{
				bool flag2 = base.RoleLevel.Contains(6.ToString());
				if (flag2)
				{
					dataSet = new YunEdu.BLL.JC_Subjects().GetTeachClass(base.modelAreaUser.ColumnID, base.UserName, gradeId.ToString());
				}
				else
				{
					bool flag3 = base.RoleLevel.Contains(8.ToString());
					if (flag3)
					{
						string text = base.UserName;
						text = text.Substring(0, text.Length - 1);
						YunEdu.Model.JC_StudentInfos modelByUserName = new YunEdu.BLL.JC_StudentInfos().GetModelByUserName(text);
						bool flag4 = modelByUserName != null;
						if (flag4)
						{
							selectedValue = modelByUserName.ClassID.ToString();
							dataSet = jc_ClassInfos.GetList("ID='" + modelByUserName.ClassID.ToString() + "'", "*", "OrderId");
						}
					}
					else
					{
						bool flag5 = base.RoleLevel.Contains(7.ToString());
						if (flag5)
						{
							YunEdu.Model.JC_StudentInfos modelByUserName2 = new YunEdu.BLL.JC_StudentInfos().GetModelByUserName(base.UserName);
							bool flag6 = modelByUserName2 != null;
							if (flag6)
							{
								selectedValue = modelByUserName2.ClassID.ToString();
								dataSet = jc_ClassInfos.GetList("ID='" + modelByUserName2.ClassID.ToString() + "'", "*", "OrderId");
							}
						}
						else
						{
							dataSet = jc_ClassInfos.GetList(0, string.Format("GradeId='{0}'", gradeId.ToString()), "OrderId");
						}
					}
				}
			}
			bool flag7 = dataSet != null && dataSet.Tables.Count > 0;
			if (flag7)
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlClass, dataSet.Tables[0], "", "ClassName", "ID", "请选择", "");
				bool flag8 = !string.IsNullOrEmpty(selectedValue);
				if (flag8)
				{
					this.hidClassId.Value = selectedValue;
					this.ddlClass.SelectedValue = selectedValue;
				}
			}
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x0006E154 File Offset: 0x0006C354
		private void GetArea()
		{
			bool flag = !base.IsPostBack;
			string columnPath;
			if (flag)
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hidSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
			}
			else
			{
				bool flag2 = string.IsNullOrEmpty(this.hidSchoolId.Value);
				if (flag2)
				{
					columnPath = base.modelAreaUser.ColumnPath;
					this.hidSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
				}
				else
				{
					this.modelArea = this.bllArea.GetModel(int.Parse(this.hidSchoolId.Value));
					bool flag3 = this.modelArea == null;
					if (flag3)
					{
						return;
					}
					columnPath = this.modelArea.ColumnPath;
				}
			}
			bool flag4 = string.IsNullOrEmpty(columnPath);
			if (!flag4)
			{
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
				{
					this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
					this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
					this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
					bool flag5 = !base.IsPostBack;
					if (flag5)
					{
						this.pnlSchool.Visible = false;
					}
					this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, "", "请选择学校", "", false);
					bool flag6 = this.ddlChildSchool.Items.Count > 1;
					if (flag6)
					{
						this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
						bool flag7 = !string.IsNullOrEmpty(this.hidChildSchool.Value);
						if (flag7)
						{
							this.ddlChildSchool.SelectedValue = this.hidChildSchool.Value;
						}
					}
					this.BindGradeInfos(array[3], this.hidGradeId.Value);
					break;
				}
				case 5:
				{
					this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
					this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
					this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
					this.pnlSchool.Visible = false;
					this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, array[4], "请选择附属学校", "", false);
					this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
					this.BindGradeInfos(array[4], this.hidGradeId.Value);
					bool flag8 = !base.IsPostBack;
					if (flag8)
					{
						this.pnlSchool.Visible = false;
					}
					break;
				}
				}
			}
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x0006E6F5 File Offset: 0x0006C8F5
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x0006E6F5 File Offset: 0x0006C8F5
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x040009A2 RID: 2466
		private YunEdu.BLL.PKC_Tests blltests = new YunEdu.BLL.PKC_Tests();

		// Token: 0x040009A3 RID: 2467
		private YunEdu.Model.PKC_Tests modeltests = new YunEdu.Model.PKC_Tests();

		// Token: 0x040009A4 RID: 2468
		private YunEdu.BLL.PKC_Rooms bllrooms = new YunEdu.BLL.PKC_Rooms();

		// Token: 0x040009A5 RID: 2469
		private YunEdu.Model.PKC_Rooms modelrooms = new YunEdu.Model.PKC_Rooms();

		// Token: 0x040009A6 RID: 2470
		private YunEdu.BLL.PKC_TestUsers blltestusers = new YunEdu.BLL.PKC_TestUsers();

		// Token: 0x040009A7 RID: 2471
		private YunEdu.Model.PKC_TestUsers modeltestusers = new YunEdu.Model.PKC_TestUsers();

		// Token: 0x040009A8 RID: 2472
		private YunEdu.BLL.JC_TermInfos bllJC_TermInfos = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x040009A9 RID: 2473
		private YunEdu.Model.JC_TermInfos modelJC_TermInfos = new YunEdu.Model.JC_TermInfos();

		// Token: 0x040009AA RID: 2474
		private YunEdu.BLL.JC_GradeInfos bllJC_GradeInfos = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x040009AB RID: 2475
		private YunEdu.Model.JC_GradeInfos modelJC_GradeInfos = new YunEdu.Model.JC_GradeInfos();

		// Token: 0x040009AC RID: 2476
		private YunEdu.BLL.JC_ClassInfos bllJC_ClassInfos = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x040009AD RID: 2477
		private YunEdu.Model.JC_ClassInfos modelJC_ClassInfos = new YunEdu.Model.JC_ClassInfos();

		// Token: 0x040009AE RID: 2478
		private YunEdu.BLL.JC_Tests bllTest = new YunEdu.BLL.JC_Tests();

		// Token: 0x040009AF RID: 2479
		private YunEdu.Model.JC_Tests modelTests = new YunEdu.Model.JC_Tests();

		// Token: 0x040009B0 RID: 2480
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040009B1 RID: 2481
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040009B2 RID: 2482
		protected HtmlForm form1;

		// Token: 0x040009B3 RID: 2483
		protected Panel pnlButtons;

		// Token: 0x040009B4 RID: 2484
		protected Button btnOpen;

		// Token: 0x040009B5 RID: 2485
		protected Panel pnlSearch;

		// Token: 0x040009B6 RID: 2486
		protected Panel pnlArea;

		// Token: 0x040009B7 RID: 2487
		protected Panel pnlSchool;

		// Token: 0x040009B8 RID: 2488
		protected DropDownList S1;

		// Token: 0x040009B9 RID: 2489
		protected DropDownList S2;

		// Token: 0x040009BA RID: 2490
		protected DropDownList S3;

		// Token: 0x040009BB RID: 2491
		protected DropDownList ddlChildSchool;

		// Token: 0x040009BC RID: 2492
		protected Panel pnlclass;

		// Token: 0x040009BD RID: 2493
		protected DropDownList ddlGrade;

		// Token: 0x040009BE RID: 2494
		protected DropDownList ddlClass;

		// Token: 0x040009BF RID: 2495
		protected DropDownList dorpShowSize;

		// Token: 0x040009C0 RID: 2496
		protected DropDownList dropType;

		// Token: 0x040009C1 RID: 2497
		protected TextBox inputName;

		// Token: 0x040009C2 RID: 2498
		protected Button btnSearch;

		// Token: 0x040009C3 RID: 2499
		protected GridView gvTestList;

		// Token: 0x040009C4 RID: 2500
		protected AspNetPager AspNetPager1;

		// Token: 0x040009C5 RID: 2501
		protected HiddenField hidSchoolId;

		// Token: 0x040009C6 RID: 2502
		protected HiddenField hidChildSchool;

		// Token: 0x040009C7 RID: 2503
		protected HiddenField hidGradeId;

		// Token: 0x040009C8 RID: 2504
		protected HiddenField hidClassId;

		// Token: 0x040009C9 RID: 2505
		protected HiddenField hidContentCode;
	}
}
