using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.Admin.pkc_manage
{
	// Token: 0x020000BD RID: 189
	public class pkc_tests_edit : AdminCommonJC
	{
		// Token: 0x06000546 RID: 1350 RVA: 0x0007F56C File Offset: 0x0007D76C
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = base.Request.QueryString["id"] != null;
			if (flag)
			{
				this.id = base.Request.QueryString["id"].ToString();
			}
			bool flag2 = !this.Page.IsPostBack;
			if (flag2)
			{
				this.DefaultDataBound();
			}
			this.GetArea();
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x00007CA4 File Offset: 0x00005EA4
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x000707E6 File Offset: 0x0006E9E6
		protected void btnBack_Click(object sender, EventArgs e)
		{
			base.Response.Redirect("pkc_tests_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x0007F5DC File Offset: 0x0007D7DC
		private void DefaultDataBound()
		{
			bool flag = this.id != "" && this.id != null;
			if (flag)
			{
				this.modeltests = this.blltests.GetModel(new Guid(this.id));
				bool flag2 = this.modeltests != null;
				if (flag2)
				{
					this.pnlAdd.Enabled = false;
					this.pnlSyncTest.Visible = false;
					this.pnlImport.Visible = false;
					this.txtTestTitle.Value = this.modeltests.TestTitle;
					this.txtRemark.Text = this.modeltests.TestInstruction;
					this.txtBeginDate.Text = this.modeltests.TestStartDate.Value.ToString("yyyy-MM-dd HH:mm");
					this.txtEndDate.Text = this.modeltests.TestEndDate.Value.ToString("yyyy-MM-dd HH:mm");
					this.ckbIsEnabled.Checked = this.modeltests.IsEnabled;
					this.hidGradeId.Value = this.modeltests.GradeId.ToString();
					this.hidClassId.Value = this.modeltests.ClassId.ToString();
					string columnPath = this.modeltests.ColumnPath;
					string[] array = columnPath.Split(new char[]
					{
						'|'
					});
					switch (array.Length)
					{
					case 2:
						this.S1.SelectedValue = array[1];
						break;
					case 3:
						this.S1.SelectedValue = array[1];
						this.S2.SelectedValue = array[1] + "|" + array[2];
						break;
					case 4:
						this.S1.SelectedValue = array[1];
						this.S2.SelectedValue = array[1] + "|" + array[2];
						this.S3.SelectedValue = string.Concat(new string[]
						{
							array[1],
							"|",
							array[2],
							"|",
							array[3]
						});
						break;
					case 5:
						this.S1.SelectedValue = array[1];
						this.S2.SelectedValue = array[1] + "|" + array[2];
						this.S3.SelectedValue = string.Concat(new string[]
						{
							array[1],
							"|",
							array[2],
							"|",
							array[3]
						});
						this.ddlChildSchool.SelectedValue = array[4];
						break;
					}
					bool flag3 = !string.IsNullOrEmpty(this.modeltests.PropertyCode);
					if (flag3)
					{
						bool flag4 = true;
						DataTable dataTable = this.bllDictionary.GetList("DictTypeId=48 and DictValue in (select  distinct ClassPropertyCode from dbo.JC_ClassInfos where GradeId='" + this.hidGradeId.Value + "')").Tables[0];
						DataTable dataTable2 = new DataTable();
						dataTable2.Columns.Add("DictText");
						dataTable2.Columns.Add("DictValue");
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							DataRow dataRow2 = dataTable2.NewRow();
							bool flag5 = dataRow["DictValue"].ToString() == "3";
							if (flag5)
							{
								flag4 = false;
								dataRow2["DictText"] = "全年级";
								dataRow2["DictValue"] = "3";
							}
							else
							{
								dataRow2["DictText"] = dataRow["DictText"];
								dataRow2["DictValue"] = dataRow["DictValue"];
							}
							dataTable2.Rows.Add(dataRow2);
						}
						bool flag6 = flag4;
						if (flag6)
						{
							DataRow dataRow3 = dataTable2.NewRow();
							dataRow3["DictText"] = "全年级";
							dataRow3["DictValue"] = "3";
							dataTable2.Rows.Add(dataRow3);
						}
						GetRecordByPageOrder.BindDropDownList(this.ddlPropertyCode, dataTable2, "", "DictText", "DictValue", "请选择", "");
						try
						{
							this.ddlPropertyCode.SelectedValue = this.modeltests.PropertyCode;
						}
						catch
						{
						}
					}
					bool flag7 = this.hidGradeId.Value != "";
					if (flag7)
					{
						this.chklSubject.DataTextField = "DictText";
						this.chklSubject.DataValueField = "SubjectCode";
						string selectedValue = this.ddlPropertyCode.SelectedValue;
						string a = selectedValue;
						if (!(a == "1"))
						{
							if (!(a == "2"))
							{
								if (a == "3")
								{
									DataTable dataSource = GetRecordByPageOrder.GetModel(string.Format("dbo.Site_Dictionary a inner join dbo.JC_GradeSubjectConfig b on a.DictValue=b.SubjectCode \r\n inner join dbo.JC_GradeInfos c on b.GradeCode=c.GradeCode and b.ColumnId=c.SchoolColumnId and c.ID='{0}' and c.SchoolColumnId={1}", this.hidGradeId.Value, base.modelAreaUser.ColumnID), "SubjectCode,DictText", "a.DictTypeId=28 ", null).Tables[0];
									this.chklSubject.DataSource = dataSource;
									this.chklSubject.DataBind();
								}
							}
							else
							{
								DataTable dataSource2 = GetRecordByPageOrder.GetModel(string.Format("dbo.Site_Dictionary a inner join dbo.JC_GradeSubjectConfig b on a.DictValue=b.SubjectCode and (b.PropertyCode='2' or b.PropertyCode='3')\r\n inner join dbo.JC_GradeInfos c on b.GradeCode=c.GradeCode and b.ColumnId=c.SchoolColumnId and c.ID='{0}' and c.SchoolColumnId={1}", this.hidGradeId.Value, base.modelAreaUser.ColumnID), "SubjectCode,DictText", "a.DictTypeId=28 ", null).Tables[0];
								this.chklSubject.DataSource = dataSource2;
								this.chklSubject.DataBind();
							}
						}
						else
						{
							DataTable dataSource3 = GetRecordByPageOrder.GetModel(string.Format("dbo.Site_Dictionary a inner join dbo.JC_GradeSubjectConfig b on a.DictValue=b.SubjectCode and (b.PropertyCode='1' or b.PropertyCode='3')\r\n inner join dbo.JC_GradeInfos c on b.GradeCode=c.GradeCode and b.ColumnId=c.SchoolColumnId and c.ID='{0}' and c.SchoolColumnId={1}", this.hidGradeId.Value, base.modelAreaUser.ColumnID), "SubjectCode,DictText", "a.DictTypeId=28 ", null).Tables[0];
							this.chklSubject.DataSource = dataSource3;
							this.chklSubject.DataBind();
						}
						for (int i = 0; i < this.chklSubject.Items.Count; i++)
						{
							bool flag8 = this.modeltests.TestSubjectCode.Contains(this.chklSubject.Items[i].Value);
							if (flag8)
							{
								this.chklSubject.Items[i].Selected = true;
							}
						}
					}
				}
			}
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x0007FCD0 File Offset: 0x0007DED0
		protected void btnAddTest_Click(object sender, EventArgs e)
		{
			string text = "add";
			bool flag = this.id != "" && this.id != null;
			if (flag)
			{
				text = "edit";
				this.modeltests = this.blltests.GetModel(new Guid(this.id));
			}
			else
			{
				this.modeltests = new YunEdu.Model.PKC_Tests();
				this.modeltests.TestId = Guid.NewGuid();
			}
			string text2 = StringHelper.FilterIllegalWords(this.txtTestTitle.Value);
			string text3 = StringHelper.FilterIllegalWords(this.txtRemark.Text);
			string text4 = this.txtBeginDate.Text;
			string text5 = this.txtEndDate.Text;
			string selectedValue = this.ddlPropertyCode.SelectedValue;
			this.modeltests.TestTitle = text2;
			this.modeltests.TestInstruction = text3;
			this.modeltests.TestStartDate = new DateTime?(DateTime.Parse(text4));
			this.modeltests.TestEndDate = new DateTime?(DateTime.Parse(text5));
			this.modeltests.IsEnabled = this.ckbIsEnabled.Checked;
			bool flag2 = text.Equals("add");
			if (flag2)
			{
				bool flag3 = !string.IsNullOrEmpty(this.hidChildSchool.Value);
				if (flag3)
				{
					this.modeltests.ColumnId = new int?(int.Parse(this.hidChildSchool.Value));
					this.modelArea = this.bllArea.GetModel(int.Parse(this.hidSchoolId.Value));
					this.modeltests.ColumnPath = this.modelArea.ColumnPath;
				}
				else
				{
					bool flag4 = !string.IsNullOrEmpty(this.hidSchoolId.Value);
					if (flag4)
					{
						this.modeltests.ColumnId = new int?(int.Parse(this.hidSchoolId.Value));
						this.modelArea = this.bllArea.GetModel(int.Parse(this.hidSchoolId.Value));
						this.modeltests.ColumnPath = this.modelArea.ColumnPath;
					}
				}
				this.modeltests.TermId = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID;
				bool flag5 = !string.IsNullOrEmpty(this.hidGradeId.Value);
				if (flag5)
				{
					this.modeltests.GradeId = new Guid(this.hidGradeId.Value);
				}
				bool flag6 = !string.IsNullOrEmpty(this.hidClassId.Value);
				if (flag6)
				{
					this.modeltests.ClassId = new Guid(this.hidClassId.Value);
				}
				this.modeltests.PropertyCode = selectedValue;
				string text6 = string.Empty;
				for (int i = 0; i < this.chklSubject.Items.Count; i++)
				{
					bool selected = this.chklSubject.Items[i].Selected;
					if (selected)
					{
						this.modelSubjects = new YunEdu.Model.PKC_Subjects();
						this.modelSubjects.TestId = this.modeltests.TestId;
						this.modelSubjects.SubjectCode = this.chklSubject.Items[i].Value;
						this.modelSubjects.SubjectName = this.chklSubject.Items[i].Text;
						this.modelSubjects.CreateTime = new DateTime?(DateTime.Now);
						this.modelSubjects.SchoolYear = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear;
						string modelField = GetRecordByPageOrder.GetModelField("JC_GradeInfos", "GradeCode", "ID='" + this.modeltests.GradeId.ToString() + "'");
						string modelField2 = GetRecordByPageOrder.GetModelField("JC_GradeSubjectConfig", "PropertyCode", string.Concat(new string[]
						{
							"ColumnId='",
							this.modeltests.ColumnId.ToString(),
							"' and GradeCode='",
							modelField,
							"' and SubjectCode='",
							this.modelSubjects.SubjectCode,
							"'"
						}));
						this.modelSubjects.PropertyCode = modelField2;
						this.bllSubjects.Add(this.modelSubjects);
						text6 = text6 + this.chklSubject.Items[i].Value + ",";
					}
				}
				bool flag7 = string.IsNullOrEmpty(text6);
				if (flag7)
				{
					MessageBox.Show(this, "请选择考试科目！");
				}
				else
				{
					text6 = text6.Substring(0, text6.LastIndexOf(','));
					this.modeltests.TestSubjectCode = text6;
					bool @checked = this.ckbSyncTest.Checked;
					if (@checked)
					{
						Guid guid = Guid.NewGuid();
						Guid classID = Guid.Empty;
						this.modelTests = new YunEdu.Model.JC_Tests();
						this.modelTests.PkcTestId = this.modeltests.TestId;
						this.modelTests.SchoolColumnId = this.modeltests.ColumnId;
						this.modelTests.SchoolColumnPath = this.modeltests.ColumnPath;
						this.modelTests.SchoolYear = base.ModelTermInfos(this.modeltests.ColumnId.ToString()).SchoolYear;
						this.modelTests.GradeID = this.modeltests.GradeId;
						this.modelTests.TermID = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID;
						this.modelTests.PropertyCode = selectedValue;
						this.modelTests.TestName = text2;
						this.modelTests.BeginDate = this.modeltests.TestStartDate;
						this.modelTests.EndDate = this.modeltests.TestEndDate;
						this.modelTests.Remark = text3;
						this.modelTests.TestSubjectCode = text6;
						int num = 0;
						this.modelTests.ID = guid;
						bool flag8 = !string.IsNullOrEmpty(this.hidClassId.Value);
						if (flag8)
						{
							classID = new Guid(this.hidClassId.Value);
							this.modelTests.ClassID = classID;
							int recordCount = new YunEdu.BLL.JC_Tests().GetRecordCount(string.Concat(new string[]
							{
								"TestName='",
								this.modelTests.TestName,
								"' AND ClassID='",
								this.modelTests.ClassID.ToString(),
								"'"
							}));
							bool flag9 = recordCount == 0;
							if (flag9)
							{
								bool flag10 = !this.bllTest.Add(this.modelTests);
								if (flag10)
								{
									num++;
								}
							}
						}
						else
						{
							DataSet list = this.bllClass.GetList(string.Concat(new string[]
							{
								"SchoolId=",
								this.modelTests.SchoolColumnId.ToString(),
								" and GradeId='",
								this.modeltests.GradeId.ToString(),
								"'"
							}), "*", "OrderId");
							bool flag11 = list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0;
							if (!flag11)
							{
								MessageBox.Show(this, "保存失败,当前年级没有班级！");
								return;
							}
							foreach (object obj in list.Tables[0].Rows)
							{
								DataRow dataRow = (DataRow)obj;
								classID = new Guid(dataRow["ID"].ToString());
								this.modelTests.ClassID = classID;
								int recordCount2 = new YunEdu.BLL.JC_Tests().GetRecordCount(string.Concat(new string[]
								{
									"TestName='",
									this.modelTests.TestName,
									"' AND ClassID='",
									this.modelTests.ClassID.ToString(),
									"'"
								}));
								bool flag12 = recordCount2 == 0;
								if (flag12)
								{
									bool flag13 = !this.bllTest.Add(this.modelTests);
									if (flag13)
									{
										num++;
									}
								}
							}
						}
					}
					bool checked2 = this.ckbImport.Checked;
					if (checked2)
					{
						string whereStudent = this.GetWhereStudent();
						foreach (object obj2 in GetRecordByPageOrder.GetListByVW("JC_ClassInfos", 0, "*", whereStudent, "ClassPropertyCode asc", null).Tables[0].Rows)
						{
							DataRow dataRow2 = (DataRow)obj2;
							try
							{
								foreach (object obj3 in GetRecordByPageOrder.GetListByVW("JC_StudentInfos", 0, "*", "ClassID='" + dataRow2["ID"].ToString() + "'", "CreateDate desc", null).Tables[0].Rows)
								{
									DataRow dataRow3 = (DataRow)obj3;
									this.modelstudentinfos = this.bllstudentinfos.GetModel(new Guid(dataRow3["ID"].ToString()));
									bool flag14 = this.modelstudentinfos != null;
									if (flag14)
									{
										this.modeltestusers = new YunEdu.Model.PKC_TestUsers();
										this.modeltestusers.TestId = this.modeltests.TestId;
										this.modeltestusers.UserId = this.modelstudentinfos.ID;
										this.modeltestusers.MyClassId = this.modelstudentinfos.ClassID;
										this.modeltestusers.PropertyCode = dataRow2["ClassPropertyCode"].ToString();
										int value = 0;
										this.modeltestusers.AbilityValue = new decimal?(value);
										this.modeltestusers.SchoolYear = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear;
										this.blltestusers.Add(this.modeltestusers);
									}
								}
							}
							catch (Exception)
							{
							}
						}
					}
					this.modeltests.TestAddDate = new DateTime?(DateTime.Now);
					this.modeltests.SchoolYear = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear;
					bool flag15 = this.blltests.Add(this.modeltests);
					if (flag15)
					{
						MessageBox.Show(this, "添加成功!请进入第2步：科目管理");
						this.Page.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg1", "<script>Reload();</script>");
					}
				}
			}
			else
			{
				this.modeltests.ColumnId = new int?(0);
				this.modeltests.ColumnPath = "";
				this.modeltests.TermId = new Guid("00000000-0000-0000-0000-000000000000");
				this.modeltests.GradeId = new Guid("00000000-0000-0000-0000-000000000000");
				this.modeltests.ClassId = new Guid("00000000-0000-0000-0000-000000000000");
				bool flag16 = !string.IsNullOrEmpty(this.hidChildSchool.Value);
				if (flag16)
				{
					this.modeltests.ColumnId = new int?(int.Parse(this.hidChildSchool.Value));
					this.modelArea = this.bllArea.GetModel(int.Parse(this.hidSchoolId.Value));
					this.modeltests.ColumnPath = this.modelArea.ColumnPath;
				}
				else
				{
					bool flag17 = !string.IsNullOrEmpty(this.hidSchoolId.Value);
					if (flag17)
					{
						this.modeltests.ColumnId = new int?(int.Parse(this.hidSchoolId.Value));
						this.modelArea = this.bllArea.GetModel(int.Parse(this.hidSchoolId.Value));
						this.modeltests.ColumnPath = this.modelArea.ColumnPath;
					}
				}
				this.modeltests.TermId = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID;
				bool flag18 = !string.IsNullOrEmpty(this.hidGradeId.Value);
				if (flag18)
				{
					this.modeltests.GradeId = new Guid(this.hidGradeId.Value);
				}
				bool flag19 = !string.IsNullOrEmpty(this.hidClassId.Value);
				if (flag19)
				{
					this.modeltests.ClassId = new Guid(this.hidClassId.Value);
				}
				bool flag20 = this.blltests.Update(this.modeltests);
				if (flag20)
				{
					MessageBox.Show(this, "编辑成功!");
					this.Page.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>Reload();</script>");
				}
			}
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x00080AEC File Offset: 0x0007ECEC
		private string GetWhereStudent()
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = !string.IsNullOrEmpty(this.hidGradeId.Value);
			if (flag)
			{
				bool flag2 = stringBuilder.Length > 0;
				if (flag2)
				{
					stringBuilder.Append(" and ");
				}
				stringBuilder.Append("GradeId='" + this.hidGradeId.Value + "'");
			}
			bool flag3 = this.ddlPropertyCode.SelectedValue == "1" || this.ddlPropertyCode.SelectedValue == "2";
			if (flag3)
			{
				bool flag4 = stringBuilder.Length > 0;
				if (flag4)
				{
					stringBuilder.Append(" and ");
				}
				stringBuilder.Append("ClassPropertyCode='" + this.ddlPropertyCode.SelectedValue + "'");
			}
			bool flag5 = string.IsNullOrEmpty(stringBuilder.ToString());
			if (flag5)
			{
				stringBuilder.Append("1<>1");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x00080BF4 File Offset: 0x0007EDF4
		private void BindGradeInfos(string schoolid, string selectedValue = "")
		{
			YunEdu.BLL.JC_GradeInfos jc_GradeInfos = new YunEdu.BLL.JC_GradeInfos();
			DataSet dataSet = new DataSet();
			bool flag = base.RoleLevel.Contains(4.ToString()) || base.RoleLevel.Contains(3.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(1.ToString());
			if (flag)
			{
				dataSet = new YunEdu.BLL.JC_GradeInfos().GetGradeBySchoolYear(schoolid, base.ModelTermInfos(schoolid).SchoolYear);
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
							dataSet = new YunEdu.BLL.JC_GradeInfos().GetGradeBySchoolYear(schoolid, base.ModelTermInfos(schoolid).SchoolYear);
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
				}
			}
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x00080E78 File Offset: 0x0007F078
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
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x000810C0 File Offset: 0x0007F2C0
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
				GetRecordByPageOrder.BindDropDownList(this.ddlPropertyCode, null, "", "DictText", "DictValue", "请选择", "");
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
				bool flag9 = !string.IsNullOrEmpty(this.hidGradeId.Value);
				if (flag9)
				{
					bool flag10 = true;
					DataTable dataTable = this.bllDictionary.GetList("DictTypeId=48 and DictValue in (select  distinct ClassPropertyCode from dbo.JC_ClassInfos where GradeId='" + this.hidGradeId.Value + "')").Tables[0];
					DataTable dataTable2 = new DataTable();
					dataTable2.Columns.Add("DictText");
					dataTable2.Columns.Add("DictValue");
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						DataRow dataRow2 = dataTable2.NewRow();
						bool flag11 = dataRow["DictValue"].ToString() == "3";
						if (flag11)
						{
							flag10 = false;
							dataRow2["DictText"] = "全年级";
							dataRow2["DictValue"] = "3";
						}
						else
						{
							dataRow2["DictText"] = dataRow["DictText"];
							dataRow2["DictValue"] = dataRow["DictValue"];
						}
						dataTable2.Rows.Add(dataRow2);
					}
					bool flag12 = flag10;
					if (flag12)
					{
						DataRow dataRow3 = dataTable2.NewRow();
						dataRow3["DictText"] = "全年级";
						dataRow3["DictValue"] = "3";
						dataTable2.Rows.Add(dataRow3);
					}
					try
					{
						GetRecordByPageOrder.BindDropDownList(this.ddlPropertyCode, dataTable2, "", "DictText", "DictValue", "请选择", "");
					}
					catch
					{
					}
					bool flag13 = !string.IsNullOrEmpty(this.hidPropertyCode.Value);
					if (flag13)
					{
						bool flag14 = !flag10;
						if (flag14)
						{
							this.ddlPropertyCode.SelectedValue = this.hidPropertyCode.Value;
						}
						else
						{
							this.ddlPropertyCode.SelectedValue = "3";
						}
					}
				}
			}
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x000818A8 File Offset: 0x0007FAA8
		protected void DDLPropertyCode_SelectedIndexChanged(object sender, EventArgs e)
		{
			bool flag = this.hidGradeId.Value != "";
			if (flag)
			{
				this.chklSubject.DataTextField = "DictText";
				this.chklSubject.DataValueField = "SubjectCode";
				string selectedValue = this.ddlPropertyCode.SelectedValue;
				string a = selectedValue;
				if (!(a == "1"))
				{
					if (!(a == "2"))
					{
						if (a == "3")
						{
							DataTable dataSource = GetRecordByPageOrder.GetModel(string.Format("dbo.Site_Dictionary a inner join dbo.JC_GradeSubjectConfig b on a.DictValue=b.SubjectCode \r\n inner join dbo.JC_GradeInfos c on b.GradeCode=c.GradeCode and b.ColumnId=c.SchoolColumnId and c.ID='{0}' and c.SchoolColumnId={1}", this.hidGradeId.Value, base.modelAreaUser.ColumnID), "SubjectCode,DictText", "a.DictTypeId=28 ", null).Tables[0];
							this.chklSubject.DataSource = dataSource;
							this.chklSubject.DataBind();
						}
					}
					else
					{
						DataTable dataSource2 = GetRecordByPageOrder.GetModel(string.Format("dbo.Site_Dictionary a inner join dbo.JC_GradeSubjectConfig b on a.DictValue=b.SubjectCode and (b.PropertyCode='2' or b.PropertyCode='3')\r\n inner join dbo.JC_GradeInfos c on b.GradeCode=c.GradeCode and b.ColumnId=c.SchoolColumnId and c.ID='{0}' and c.SchoolColumnId={1}", this.hidGradeId.Value, base.modelAreaUser.ColumnID), "SubjectCode,DictText", "a.DictTypeId=28 ", null).Tables[0];
						this.chklSubject.DataSource = dataSource2;
						this.chklSubject.DataBind();
					}
				}
				else
				{
					DataTable dataSource3 = GetRecordByPageOrder.GetModel(string.Format("dbo.Site_Dictionary a inner join dbo.JC_GradeSubjectConfig b on a.DictValue=b.SubjectCode and (b.PropertyCode='1' or b.PropertyCode='3')\r\n inner join dbo.JC_GradeInfos c on b.GradeCode=c.GradeCode and b.ColumnId=c.SchoolColumnId and c.ID='{0}' and c.SchoolColumnId={1}", this.hidGradeId.Value, base.modelAreaUser.ColumnID), "SubjectCode,DictText", "a.DictTypeId=28 ", null).Tables[0];
					this.chklSubject.DataSource = dataSource3;
					this.chklSubject.DataBind();
				}
			}
			else
			{
				this.hidPropertyCode = null;
				this.ddlPropertyCode.SelectedValue = null;
				this.chklSubject.DataSource = null;
				this.chklSubject.DataBind();
				this.chklSubject.Items.Clear();
			}
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x00081A92 File Offset: 0x0007FC92
		protected void DDLGrade_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.hidPropertyCode = null;
			this.ddlPropertyCode.SelectedValue = null;
			this.chklSubject.Items.Clear();
		}

		// Token: 0x04000ABD RID: 2749
		private YunEdu.BLL.PKC_Tests blltests = new YunEdu.BLL.PKC_Tests();

		// Token: 0x04000ABE RID: 2750
		private YunEdu.Model.PKC_Tests modeltests = new YunEdu.Model.PKC_Tests();

		// Token: 0x04000ABF RID: 2751
		private YunEdu.BLL.JC_StudentInfos bllstudentinfos = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000AC0 RID: 2752
		private YunEdu.Model.JC_StudentInfos modelstudentinfos = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x04000AC1 RID: 2753
		private YunEdu.BLL.PKC_TestUsers blltestusers = new YunEdu.BLL.PKC_TestUsers();

		// Token: 0x04000AC2 RID: 2754
		private YunEdu.Model.PKC_TestUsers modeltestusers = new YunEdu.Model.PKC_TestUsers();

		// Token: 0x04000AC3 RID: 2755
		private YunEdu.BLL.PKC_Subjects bllSubjects = new YunEdu.BLL.PKC_Subjects();

		// Token: 0x04000AC4 RID: 2756
		private YunEdu.Model.PKC_Subjects modelSubjects = new YunEdu.Model.PKC_Subjects();

		// Token: 0x04000AC5 RID: 2757
		private YunEdu.BLL.JC_TermInfos bllTermInfos = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x04000AC6 RID: 2758
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04000AC7 RID: 2759
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04000AC8 RID: 2760
		private YunEdu.BLL.JC_Tests bllTest = new YunEdu.BLL.JC_Tests();

		// Token: 0x04000AC9 RID: 2761
		private YunEdu.Model.JC_Tests modelTests = new YunEdu.Model.JC_Tests();

		// Token: 0x04000ACA RID: 2762
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04000ACB RID: 2763
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000ACC RID: 2764
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000ACD RID: 2765
		private string id;

		// Token: 0x04000ACE RID: 2766
		protected HtmlForm form1;

		// Token: 0x04000ACF RID: 2767
		protected HtmlInputText txtTestTitle;

		// Token: 0x04000AD0 RID: 2768
		protected Panel pnlAdd;

		// Token: 0x04000AD1 RID: 2769
		protected Panel pnlArea;

		// Token: 0x04000AD2 RID: 2770
		protected Panel pnlSchool;

		// Token: 0x04000AD3 RID: 2771
		protected DropDownList S1;

		// Token: 0x04000AD4 RID: 2772
		protected DropDownList S2;

		// Token: 0x04000AD5 RID: 2773
		protected DropDownList S3;

		// Token: 0x04000AD6 RID: 2774
		protected DropDownList ddlChildSchool;

		// Token: 0x04000AD7 RID: 2775
		protected DropDownList ddlGrade;

		// Token: 0x04000AD8 RID: 2776
		protected DropDownList ddlPropertyCode;

		// Token: 0x04000AD9 RID: 2777
		protected CheckBoxList chklSubject;

		// Token: 0x04000ADA RID: 2778
		protected Panel pnlSyncTest;

		// Token: 0x04000ADB RID: 2779
		protected HtmlInputCheckBox ckbSyncTest;

		// Token: 0x04000ADC RID: 2780
		protected TextBox txtBeginDate;

		// Token: 0x04000ADD RID: 2781
		protected TextBox txtEndDate;

		// Token: 0x04000ADE RID: 2782
		protected HtmlInputCheckBox ckbIsEnabled;

		// Token: 0x04000ADF RID: 2783
		protected TextBox txtRemark;

		// Token: 0x04000AE0 RID: 2784
		protected Panel pnlImport;

		// Token: 0x04000AE1 RID: 2785
		protected HtmlInputCheckBox ckbImport;

		// Token: 0x04000AE2 RID: 2786
		protected Button btnSubmit;

		// Token: 0x04000AE3 RID: 2787
		protected HiddenField hidSchoolId;

		// Token: 0x04000AE4 RID: 2788
		protected HiddenField hidChildSchool;

		// Token: 0x04000AE5 RID: 2789
		protected HiddenField hidGradeId;

		// Token: 0x04000AE6 RID: 2790
		protected HiddenField hidClassId;

		// Token: 0x04000AE7 RID: 2791
		protected HiddenField hidContentCode;

		// Token: 0x04000AE8 RID: 2792
		protected HiddenField hidPropertyCode;

		// Token: 0x04000AE9 RID: 2793
		protected HiddenField hidSubjectId;
	}
}
