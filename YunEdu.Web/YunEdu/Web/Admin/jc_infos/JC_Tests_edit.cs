using System;
using System.Collections;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;
using YunEdu.Web.Admin.UserControls;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x020001AA RID: 426
	public class JC_Tests_edit : AdminCommonJC
	{
		// Token: 0x06000C4F RID: 3151 RVA: 0x0010C64C File Offset: 0x0010A84C
		protected void Page_Load(object sender, EventArgs e)
		{
			this._action = base.Request.QueryString["act"];
			if (!base.IsPostBack)
			{
				this.BindData();
				if (!string.IsNullOrEmpty(this._action) && this._action == CodeTable.ActionType.Edit.ToString())
				{
					string id = base.Request.QueryString["id"];
					string classid = base.Request.QueryString["classid"];
					this.InitData(id, classid);
				}
			}
		}

		// Token: 0x06000C50 RID: 3152 RVA: 0x0010C6DC File Offset: 0x0010A8DC
		private void InitData(string id, string classid)
		{
			this.modelTests = this.bllTest.GetModel(new Guid(id), new Guid(classid));
			if (this.modelTests != null)
			{
				this.hidTestId.Value = id;
				this.UC_GetAreaList.ClassValue = this.modelTests.ClassID.ToString();
				this.UC_GetAreaList.TermValue = this.modelTests.TermID.ToString();
				this.ddlPropertyCode.SelectedValue = this.modelTests.PropertyCode;
				this.txtTestName.Text = this.modelTests.TestName;
				this.txtBeginDate.Text = Convert.ToDateTime(this.modelTests.BeginDate).ToString("yyyy-MM-dd");
				this.txtEndDate.Text = Convert.ToDateTime(this.modelTests.EndDate).ToString("yyyy-MM-dd");
				this.txtRemark.Text = this.modelTests.Remark;
				this.chkJEnrollment.Checked = this.modelTests.IsJoinEnrollment;
				if (this.chkJEnrollment.Checked)
				{
					this.rbtnlistType.Style["display"] = "";
				}
				this.rbtnlistType.SelectedValue = this.modelTests.TypeCode;
				this.chklSubject.DataSource = new YunEdu.BLL.JC_GradeSubjectConfig().GetSubjectByClassID(this.modelTests.ClassID.ToString(), "DictText,DictValue", true);
				this.chklSubject.DataTextField = "DictText";
				this.chklSubject.DataValueField = "DictValue";
				this.chklSubject.DataBind();
				for (int i = 0; i < this.chklSubject.Items.Count; i++)
				{
					if (this.modelTests.TestSubjectCode.Split(new char[]
					{
						','
					}).Contains(this.chklSubject.Items[i].Value))
					{
						this.chklSubject.Items[i].Selected = true;
					}
					this.chklSubject.Items[i].Attributes.Add("onclick", "add(this);");
					this.chklSubject.Items[i].Attributes.Add("alt", this.chklSubject.Items[i].Value);
				}
				DataTable dataTable = new YunEdu.BLL.JC_TestSubject().GetList(string.Concat(new object[]
				{
					"TestID='",
					this.modelTests.ID,
					"' and ClassID='",
					this.modelTests.ClassID,
					"'"
				})).Tables[0];
				for (int j = 0; j < dataTable.Rows.Count; j++)
				{
					HiddenField hiddenField = this.hidSubject;
					object value = hiddenField.Value;
					hiddenField.Value = string.Concat(new object[]
					{
						value,
						dataTable.Rows[j]["SubjectCode"],
						"|",
						dataTable.Rows[j]["MaxScore"],
						"|",
						dataTable.Rows[j]["ExcellentRate"],
						"|",
						dataTable.Rows[j]["QualifiedRate"],
						","
					});
				}
				if (!string.IsNullOrEmpty(this.hidSubject.Value))
				{
					this.hidSubject.Value = this.hidSubject.Value.Remove(this.hidSubject.Value.LastIndexOf(','), 1);
				}
			}
		}

		// Token: 0x06000C51 RID: 3153 RVA: 0x0010CB00 File Offset: 0x0010AD00
		private void BindData()
		{
			DataTable dataTable = this.bllDictionary.GetList("DictTypeId=48 or DictTypeId=73").Tables[0];
			GetRecordByPageOrder.BindDropDownList(this.ddlPropertyCode, dataTable, 48, "请选择", "");
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				dataTable.DefaultView.RowFilter = string.Format("DictTypeId={0}", 73);
				DataTable dataSource = dataTable.DefaultView.ToTable();
				this.rbtnlistType.DataSource = dataSource;
				this.rbtnlistType.DataTextField = "DictText";
				this.rbtnlistType.DataValueField = "DictValue";
				this.rbtnlistType.DataBind();
				this.rbtnlistType.ForeColor = Color.Red;
				this.rbtnlistType.Items[0].Selected = true;
			}
		}

		// Token: 0x06000C52 RID: 3154 RVA: 0x0010CBE0 File Offset: 0x0010ADE0
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(this.UC_GetAreaList.GradeValue))
			{
				MessageBox.Show(this, "请选择年级！");
				return;
			}
			if (string.IsNullOrEmpty(this.chklSubject.SelectedValue))
			{
				MessageBox.Show(this, "请选择考试科目！");
				return;
			}
			int num = int.Parse(this.UC_GetAreaList.SchoolValue);
			YunEdu.Model.BM_Areas model = this.bllArea.GetModel(num);
			string text = string.Empty;
			if (model != null)
			{
				text = model.ColumnPath;
			}
			Guid guid = new Guid(this.UC_GetAreaList.GradeValue);
			Guid classID = Guid.Empty;
			Guid termID = new Guid(this.UC_GetAreaList.TermValue);
			string selectedValue = this.ddlPropertyCode.SelectedValue;
			string text2 = this.txtTestName.Text.Trim();
			DateTime value = DateTime.Parse(this.txtBeginDate.Text);
			DateTime value2 = DateTime.Parse(this.txtEndDate.Text);
			string text3 = this.txtRemark.Text;
			Guid id = Guid.NewGuid();
			this.modelTests.SchoolColumnId = new int?(num);
			this.modelTests.SchoolColumnPath = text;
			this.modelTests.SchoolYear = base.ModelTermInfos(num.ToString()).SchoolYear;
			this.modelTests.GradeID = guid;
			this.modelTests.TermID = termID;
			this.modelTests.PropertyCode = selectedValue;
			this.modelTests.TestName = text2;
			this.modelTests.BeginDate = new DateTime?(value);
			this.modelTests.EndDate = new DateTime?(value2);
			this.modelTests.Remark = text3;
			string text4 = string.Empty;
			for (int i = 0; i < this.chklSubject.Items.Count; i++)
			{
				if (this.chklSubject.Items[i].Selected)
				{
					text4 = text4 + this.chklSubject.Items[i].Value + ",";
				}
			}
			if (text4 != string.Empty)
			{
				text4 = text4.Remove(text4.LastIndexOf(','), 1);
			}
			this.modelTests.TestSubjectCode = text4;
			this.modelTests.IsJoinEnrollment = this.chkJEnrollment.Checked;
			if (this.modelTests.IsJoinEnrollment)
			{
				this.modelTests.TypeCode = this.rbtnlistType.SelectedValue;
			}
			int num2 = 0;
			if (this._action == CodeTable.ActionType.Add.ToString())
			{
				this.modelTests.ID = id;
				if (string.IsNullOrEmpty(this.UC_GetAreaList.ClassValue))
				{
					Guid guid2 = Guid.NewGuid();
					this.modeltests.TestId = guid2;
					this.modeltests.TestTitle = text2;
					this.modeltests.TestInstruction = text3;
					this.modeltests.PropertyCode = selectedValue;
					this.modeltests.TestStartDate = new DateTime?(value);
					this.modeltests.TestEndDate = new DateTime?(value2);
					this.modeltests.IsEnabled = false;
					this.modeltests.TestAddDate = new DateTime?(DateTime.Now);
					this.modeltests.ColumnId = new int?(num);
					this.modeltests.ColumnPath = text;
					this.modeltests.TermId = this.modelTests.TermID;
					this.modeltests.GradeId = this.modelTests.GradeID;
					if (!string.IsNullOrEmpty(this.UC_GetAreaList.ClassValue))
					{
						this.modeltests.ClassId = new Guid(this.UC_GetAreaList.ClassValue);
					}
					this.modeltests.TestSubjectCode = text4;
					this.blltests.Add(this.modeltests);
					this.modelTests.PkcTestId = guid2;
					for (int j = 0; j < this.chklSubject.Items.Count; j++)
					{
						if (this.chklSubject.Items[j].Selected)
						{
							this.modelSubjects = new YunEdu.Model.PKC_Subjects();
							this.modelSubjects.TestId = guid2;
							this.modelSubjects.SubjectCode = this.chklSubject.Items[j].Value;
							this.modelSubjects.SubjectName = this.chklSubject.Items[j].Text;
							this.modelSubjects.CreateTime = new DateTime?(DateTime.Now);
							string modelField = GetRecordByPageOrder.GetModelField("JC_GradeInfos", "GradeCode", "ID='" + guid + "'");
							string modelField2 = GetRecordByPageOrder.GetModelField("JC_GradeSubjectConfig", "PropertyCode", string.Concat(new object[]
							{
								"ColumnId='",
								num,
								"' and GradeCode='",
								modelField,
								"' and SubjectCode='",
								this.modelSubjects.SubjectCode,
								"'"
							}));
							this.modelSubjects.PropertyCode = modelField2;
							this.bllSubjects.Add(this.modelSubjects);
						}
					}
					DataSet list = this.bllClass.GetList(string.Concat(new object[]
					{
						"SchoolId=",
						num,
						" and GradeId='",
						guid.ToString(),
						"'"
					}), "*", "OrderId");
					if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
					{
						using (IEnumerator enumerator = list.Tables[0].Rows.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								object obj = enumerator.Current;
								DataRow dataRow = (DataRow)obj;
								classID = new Guid(dataRow["ID"].ToString());
								this.modelTests.ClassID = classID;
								if (new YunEdu.BLL.JC_Tests().GetRecordCount(string.Concat(new object[]
								{
									"TestName='",
									this.modelTests.TestName,
									"' AND ClassID='",
									this.modelTests.ClassID,
									"'"
								})) != 0)
								{
									MessageBox.Show(this, dataRow["ClassName"].ToString() + " 保存失败," + dataRow["ClassName"].ToString() + "已存在该名称的考试！");
									return;
								}
								if (!this.bllTest.Add(this.modelTests))
								{
									num2++;
								}
								else
								{
									this.AddSubject(this.modelTests);
								}
							}
							goto IL_8B9;
						}
					}
					MessageBox.Show(this, "保存失败,当前年级没有班级！");
					return;
				}
				classID = new Guid(this.UC_GetAreaList.ClassValue);
				this.modelTests.ClassID = classID;
				if (new YunEdu.BLL.JC_Tests().GetRecordCount(string.Concat(new object[]
				{
					"TestName='",
					this.modelTests.TestName,
					"' AND ClassID='",
					this.modelTests.ClassID,
					"'"
				})) != 0)
				{
					MessageBox.Show(this, "保存失败,当前班级已存在该名称的考试！");
					return;
				}
				if (!this.bllTest.Add(this.modelTests))
				{
					num2++;
				}
				else
				{
					this.AddSubject(this.modelTests);
				}
			}
			else if (this._action == CodeTable.ActionType.Edit.ToString() && !string.IsNullOrEmpty(this.hidTestId.Value))
			{
				if (!string.IsNullOrEmpty(this.UC_GetAreaList.ClassValue))
				{
					classID = new Guid(this.UC_GetAreaList.ClassValue);
					this.modelTests.ClassID = classID;
				}
				this.modelTests.ID = new Guid(this.hidTestId.Value);
				if (new YunEdu.BLL.JC_Tests().GetRecordCount(string.Concat(new object[]
				{
					"TestName='",
					this.modelTests.TestName,
					"' and ClassID='",
					this.modelTests.ClassID,
					"' AND id != '",
					this.modelTests.ID,
					"'"
				})) == 0)
				{
					if (!this.bllTest.Update(this.modelTests))
					{
						num2++;
					}
					else
					{
						this.AddSubject(this.modelTests);
					}
				}
			}
			IL_8B9:
			if (num2 == 0)
			{
				MessageBox.ShowAndRedirect(this, "保存成功！", "JC_Tests_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
				return;
			}
			MessageBox.Show(this, "保存失败！");
		}

		// Token: 0x06000C53 RID: 3155 RVA: 0x0010D4FC File Offset: 0x0010B6FC
		private void AddSubject(YunEdu.Model.JC_Tests modelTests)
		{
			if (modelTests.TypeCode == "2")
			{
				GetRecordByPageOrder.Update("JC_Tests", "TypeCode='1'", string.Concat(new object[]
				{
					"SchoolColumnId=",
					modelTests.SchoolColumnId,
					" AND TermID='",
					modelTests.TermID,
					"'AND TypeCode='2'AND ID!='",
					modelTests.ID,
					"'"
				}), null);
			}
			new YunEdu.BLL.JC_TestSubject().Delete(modelTests.ID, modelTests.ClassID);
			YunEdu.Model.JC_TestSubject jc_TestSubject = new YunEdu.Model.JC_TestSubject();
			jc_TestSubject.TestID = modelTests.ID;
			jc_TestSubject.ColumnID = modelTests.SchoolColumnId;
			jc_TestSubject.ColumnPath = modelTests.SchoolColumnPath;
			jc_TestSubject.ClassID = modelTests.ClassID;
			jc_TestSubject.SchoolYear = modelTests.SchoolYear;
			for (int i = 0; i < this.hidSubject.Value.Split(new char[]
			{
				','
			}).Length; i++)
			{
				jc_TestSubject.SubjectCode = this.hidSubject.Value.Split(new char[]
				{
					','
				})[i].Split(new char[]
				{
					'|'
				})[0];
				jc_TestSubject.MaxScore = new int?(int.Parse(this.hidSubject.Value.Split(new char[]
				{
					','
				})[i].Split(new char[]
				{
					'|'
				})[1]));
				jc_TestSubject.ExcellentRate = new decimal?(decimal.Parse(this.hidSubject.Value.Split(new char[]
				{
					','
				})[i].Split(new char[]
				{
					'|'
				})[2]));
				jc_TestSubject.QualifiedRate = new decimal?(decimal.Parse(this.hidSubject.Value.Split(new char[]
				{
					','
				})[i].Split(new char[]
				{
					'|'
				})[3]));
				new YunEdu.BLL.JC_TestSubject().Add(jc_TestSubject);
			}
		}

		// Token: 0x06000C54 RID: 3156 RVA: 0x0010D734 File Offset: 0x0010B934
		protected void Subject_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.UC_GetAreaList.ClassValue))
			{
				this.chklSubject.DataSource = new YunEdu.BLL.JC_GradeSubjectConfig().GetSubjectByClassID(this.UC_GetAreaList.ClassValue, "DictText,DictValue", true);
				this.chklSubject.DataTextField = "DictText";
				this.chklSubject.DataValueField = "DictValue";
				this.chklSubject.DataBind();
			}
			else if (!string.IsNullOrEmpty(this.UC_GetAreaList.GradeValue))
			{
				this.chklSubject.DataSource = new YunEdu.BLL.JC_GradeSubjectConfig().GetSubjectByGradeID(this.UC_GetAreaList.GradeValue, "DictText,DictValue", true);
				this.chklSubject.DataTextField = "DictText";
				this.chklSubject.DataValueField = "DictValue";
				this.chklSubject.DataBind();
			}
			else
			{
				this.chklSubject.Items.Clear();
			}
			for (int i = 0; i < this.chklSubject.Items.Count; i++)
			{
				this.chklSubject.Items[i].Attributes.Add("onclick", "add(this);");
				this.chklSubject.Items[i].Attributes.Add("alt", this.chklSubject.Items[i].Value);
			}
		}

		// Token: 0x04001A35 RID: 6709
		private YunEdu.BLL.JC_Tests bllTest = new YunEdu.BLL.JC_Tests();

		// Token: 0x04001A36 RID: 6710
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04001A37 RID: 6711
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04001A38 RID: 6712
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04001A39 RID: 6713
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04001A3A RID: 6714
		private YunEdu.Model.JC_Tests modelTests = new YunEdu.Model.JC_Tests();

		// Token: 0x04001A3B RID: 6715
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04001A3C RID: 6716
		private YunEdu.BLL.PKC_Tests blltests = new YunEdu.BLL.PKC_Tests();

		// Token: 0x04001A3D RID: 6717
		private YunEdu.Model.PKC_Tests modeltests = new YunEdu.Model.PKC_Tests();

		// Token: 0x04001A3E RID: 6718
		private YunEdu.BLL.PKC_Subjects bllSubjects = new YunEdu.BLL.PKC_Subjects();

		// Token: 0x04001A3F RID: 6719
		private YunEdu.Model.PKC_Subjects modelSubjects = new YunEdu.Model.PKC_Subjects();

		// Token: 0x04001A40 RID: 6720
		private AdminCommon ac = new AdminCommon();

		// Token: 0x04001A41 RID: 6721
		private string _action = "Add";

		// Token: 0x04001A42 RID: 6722
		protected HtmlForm form1;

		// Token: 0x04001A43 RID: 6723
		protected UC_GetAreaList UC_GetAreaList;

		// Token: 0x04001A44 RID: 6724
		protected HiddenField hidTestId;

		// Token: 0x04001A45 RID: 6725
		protected DropDownList ddlPropertyCode;

		// Token: 0x04001A46 RID: 6726
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x04001A47 RID: 6727
		protected TextBox txtTestName;

		// Token: 0x04001A48 RID: 6728
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04001A49 RID: 6729
		protected TextBox txtBeginDate;

		// Token: 0x04001A4A RID: 6730
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x04001A4B RID: 6731
		protected TextBox txtEndDate;

		// Token: 0x04001A4C RID: 6732
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x04001A4D RID: 6733
		protected CheckBoxList chklSubject;

		// Token: 0x04001A4E RID: 6734
		protected HtmlTable tableSubject;

		// Token: 0x04001A4F RID: 6735
		protected HiddenField hidSubject;

		// Token: 0x04001A50 RID: 6736
		protected TextBox txtRemark;

		// Token: 0x04001A51 RID: 6737
		protected CheckBox chkJEnrollment;

		// Token: 0x04001A52 RID: 6738
		protected RadioButtonList rbtnlistType;

		// Token: 0x04001A53 RID: 6739
		protected Button btnSubmit;
	}
}
