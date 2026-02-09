using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x020000CF RID: 207
	public class JC_AdministrativeRegionTest_edit : AdminCommonJC
	{
		// Token: 0x060005A5 RID: 1445 RVA: 0x0007CE50 File Offset: 0x0007B050
		protected void Page_Load(object sender, EventArgs e)
		{
			this._action = base.Request.QueryString["act"];
			this.GetArea();
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				this.id = base.Request.QueryString["id"];
			}
			if (!base.IsPostBack)
			{
				this.BindData();
				if (!string.IsNullOrEmpty(this._action) && this._action == CodeTable.ActionType.Edit.ToString())
				{
					string text = base.Request.QueryString["id"];
					string classid = base.Request.QueryString["classid"];
					this.InitData(text, classid);
				}
			}
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x0007CF1C File Offset: 0x0007B11C
		private void GetArea()
		{
			string columnPath;
			if (!base.IsPostBack)
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hidColumnlId.Value = base.modelAreaUser.ColumnID.ToString();
				this.divExplain.InnerHtml = "当前选择的考试为：" + DESEncrypt.Decrypt(base.Request.Cookies["UserCName"].Value);
			}
			else if (string.IsNullOrEmpty(this.hidColumnlId.Value))
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hidColumnlId.Value = base.modelAreaUser.ColumnID.ToString();
			}
			else
			{
				this.modelArea = this.bllArea.GetModel(int.Parse(this.hidColumnlId.Value));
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
			this.bllArea.BindAreaDropDown(this.S2, "", base.IsPostBack, "", "请选择县区", "", false);
			if (array.Length == 1)
			{
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, "", "请选择市", "", false);
				return;
			}
			if (array.Length == 2)
			{
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, "", "请选择县区", "", false);
				return;
			}
			if (array.Length > 2)
			{
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
			}
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x0007D16C File Offset: 0x0007B36C
		private void InitData(string id, string classid)
		{
			this.modelTests = this.bllTest.GetModel(new Guid(id));
			if (this.modelTests != null)
			{
				IEnumerable<char> schoolColumnPath = this.modelTests.SchoolColumnPath;
				switch (schoolColumnPath.Count((char s) => s == '|'))
				{
				case 0:
					this.S1.Visible = false;
					this.S2.Visible = false;
					break;
				case 1:
					this.S1.SelectedValue = this.modelTests.SchoolColumnPath.Split(new char[]
					{
						'|'
					})[1];
					this.divExplain.InnerHtml = "当前选择的考试为：" + this.S1.SelectedItem.Text;
					this.S1.Enabled = false;
					this.S2.Visible = false;
					break;
				case 2:
					this.bllArea.BindAreaDropDown(this.S2, this.modelTests.SchoolColumnPath.Split(new char[]
					{
						'|'
					})[1], base.IsPostBack, "", "请选择区县", "", false);
					this.S1.SelectedValue = this.modelTests.SchoolColumnPath.Split(new char[]
					{
						'|'
					})[1];
					this.S2.SelectedValue = this.modelTests.SchoolColumnPath.Split(new char[]
					{
						'|'
					})[2];
					this.divExplain.InnerHtml = "当前选择的考试为：" + this.S2.SelectedItem.Text;
					this.S1.Enabled = false;
					this.S2.Enabled = false;
					break;
				}
				this.hidColumnlId.Value = this.modelTests.SchoolColumnId.ToString();
				this.ddlPropertyCode.SelectedValue = this.modelTests.PropertyCode;
				this.txtTestName.Text = this.modelTests.TestName;
				this.txtBeginDate.Text = Convert.ToDateTime(this.modelTests.BeginDate).ToString("yyyy-MM-dd");
				this.txtEndDate.Text = Convert.ToDateTime(this.modelTests.EndDate).ToString("yyyy-MM-dd");
				this.txtRemark.Text = this.modelTests.Remark;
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
				DataTable dataTable = new YunEdu.BLL.JC_TestSubject().GetList("TestID='" + this.modelTests.ID + "'").Tables[0];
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

		// Token: 0x060005A8 RID: 1448 RVA: 0x0007D628 File Offset: 0x0007B828
		private void BindData()
		{
			DataTable dataTable = this.bllDictionary.GetList("DictTypeId=48 or DictTypeId=28").Tables[0];
			GetRecordByPageOrder.BindDropDownList(this.ddlPropertyCode, dataTable, 48, "请选择", "");
			dataTable.DefaultView.RowFilter = string.Format("DictTypeId={0}", 28);
			this.chklSubject.DataSource = dataTable.DefaultView.ToTable();
			this.chklSubject.DataTextField = "DictText";
			this.chklSubject.DataValueField = "DictValue";
			this.chklSubject.DataBind();
			for (int i = 0; i < this.chklSubject.Items.Count; i++)
			{
				this.chklSubject.Items[i].Attributes.Add("onclick", "add(this);");
				this.chklSubject.Items[i].Attributes.Add("alt", this.chklSubject.Items[i].Value);
			}
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x0007D740 File Offset: 0x0007B940
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(this.chklSubject.SelectedValue))
			{
				MessageBox.Show(this, "请选择考试科目！");
				return;
			}
			string str = string.Empty;
			if (!string.IsNullOrEmpty(this.hidColumnlId.Value))
			{
				YunEdu.Model.BM_Areas model = this.bllArea.GetModel(int.Parse(this.hidColumnlId.Value));
				if (model != null)
				{
					this.modelTests.SchoolColumnId = new int?(model.ColumnID);
					this.modelTests.SchoolColumnPath = model.ColumnPath;
					str = model.AreaName;
				}
			}
			else
			{
				this.modelTests.SchoolColumnId = new int?(base.modelAreaUser.ColumnID);
				this.modelTests.SchoolColumnPath = base.modelAreaUser.ColumnPath;
				str = base.modelAreaUser.AreaName;
			}
			this.modelTests.PropertyCode = this.ddlPropertyCode.SelectedValue;
			this.modelTests.TestName = this.txtTestName.Text.Trim();
			this.modelTests.BeginDate = new DateTime?(DateTime.Parse(this.txtBeginDate.Text));
			this.modelTests.EndDate = new DateTime?(DateTime.Parse(this.txtEndDate.Text));
			this.modelTests.Remark = this.txtRemark.Text;
			string text = string.Empty;
			for (int i = 0; i < this.chklSubject.Items.Count; i++)
			{
				if (this.chklSubject.Items[i].Selected)
				{
					text = text + this.chklSubject.Items[i].Value + ",";
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				text = text.Remove(text.LastIndexOf(','), 1);
			}
			this.modelTests.TestSubjectCode = text;
			int num = 0;
			if (this._action == CodeTable.ActionType.Edit.ToString() && !string.IsNullOrEmpty(this.id))
			{
				this.modelTests.ID = new Guid(this.id);
				if (new YunEdu.BLL.JC_Tests().GetRecordCount(string.Concat(new object[]
				{
					"TestName='",
					this.modelTests.TestName,
					"' and SchoolColumnId='",
					this.modelTests.SchoolColumnId,
					"' AND id != '",
					this.modelTests.ID,
					"'"
				})) != 0)
				{
					MessageBox.Show(this, "保存失败," + str + "已存在该考试名称！请重新输入考试名称！");
					return;
				}
				if (!this.bllTest.Update(this.modelTests))
				{
					num++;
				}
				else
				{
					this.AddSubject(this.modelTests);
				}
			}
			else if (this._action == CodeTable.ActionType.Add.ToString())
			{
				this.modelTests.ID = Guid.NewGuid();
				if (new YunEdu.BLL.JC_Tests().GetRecordCount(string.Concat(new object[]
				{
					"TestName='",
					this.modelTests.TestName,
					"' AND SchoolColumnId='",
					this.modelTests.SchoolColumnId,
					"'"
				})) != 0)
				{
					MessageBox.Show(this, "保存失败," + str + "已存在该考试名称！请重新输入考试名称！");
					return;
				}
				if (!this.bllTest.Add(this.modelTests))
				{
					num++;
				}
				else
				{
					this.AddSubject(this.modelTests);
				}
			}
			if (num == 0)
			{
				MessageBox.ShowAndRedirect(this, "保存成功！", "JC_AdministrativeRegionTest_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
				return;
			}
			MessageBox.Show(this, "保存失败！");
		}

		// Token: 0x060005AA RID: 1450 RVA: 0x0007DB1C File Offset: 0x0007BD1C
		private void AddSubject(YunEdu.Model.JC_Tests modelTests)
		{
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

		// Token: 0x04000B49 RID: 2889
		private YunEdu.BLL.JC_Tests bllTest = new YunEdu.BLL.JC_Tests();

		// Token: 0x04000B4A RID: 2890
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000B4B RID: 2891
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04000B4C RID: 2892
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04000B4D RID: 2893
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04000B4E RID: 2894
		private YunEdu.Model.JC_Tests modelTests = new YunEdu.Model.JC_Tests();

		// Token: 0x04000B4F RID: 2895
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000B50 RID: 2896
		private YunEdu.BLL.PKC_Tests blltests = new YunEdu.BLL.PKC_Tests();

		// Token: 0x04000B51 RID: 2897
		private YunEdu.Model.PKC_Tests modeltests = new YunEdu.Model.PKC_Tests();

		// Token: 0x04000B52 RID: 2898
		private YunEdu.BLL.PKC_Subjects bllSubjects = new YunEdu.BLL.PKC_Subjects();

		// Token: 0x04000B53 RID: 2899
		private YunEdu.Model.PKC_Subjects modelSubjects = new YunEdu.Model.PKC_Subjects();

		// Token: 0x04000B54 RID: 2900
		private AdminCommon ac = new AdminCommon();

		// Token: 0x04000B55 RID: 2901
		private string _action = "Add";

		// Token: 0x04000B56 RID: 2902
		private string id = string.Empty;

		// Token: 0x04000B57 RID: 2903
		protected HtmlForm form1;

		// Token: 0x04000B58 RID: 2904
		protected HiddenField hidColumnlId;

		// Token: 0x04000B59 RID: 2905
		protected DropDownList S1;

		// Token: 0x04000B5A RID: 2906
		protected DropDownList S2;

		// Token: 0x04000B5B RID: 2907
		protected HtmlGenericControl divExplain;

		// Token: 0x04000B5C RID: 2908
		protected DropDownList ddlPropertyCode;

		// Token: 0x04000B5D RID: 2909
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x04000B5E RID: 2910
		protected TextBox txtTestName;

		// Token: 0x04000B5F RID: 2911
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04000B60 RID: 2912
		protected TextBox txtBeginDate;

		// Token: 0x04000B61 RID: 2913
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x04000B62 RID: 2914
		protected TextBox txtEndDate;

		// Token: 0x04000B63 RID: 2915
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x04000B64 RID: 2916
		protected CheckBoxList chklSubject;

		// Token: 0x04000B65 RID: 2917
		protected HtmlTable gvSubject;

		// Token: 0x04000B66 RID: 2918
		protected HiddenField hidSubject;

		// Token: 0x04000B67 RID: 2919
		protected TextBox txtRemark;

		// Token: 0x04000B68 RID: 2920
		protected Button btnSubmit;
	}
}
