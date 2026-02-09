using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.Analysis
{
	// Token: 0x02000112 RID: 274
	public class A_students_health : AdminCommonJC
	{
		// Token: 0x06000747 RID: 1863 RVA: 0x0009DE39 File Offset: 0x0009C039
		protected void Page_Load(object sender, EventArgs e)
		{
			this.GetArea();
			if (!base.IsPostBack)
			{
				this.BindAge();
				this.BindGridview();
			}
		}

		// Token: 0x06000748 RID: 1864 RVA: 0x0009DE58 File Offset: 0x0009C058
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

		// Token: 0x06000749 RID: 1865 RVA: 0x0009E0F0 File Offset: 0x0009C2F0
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

		// Token: 0x0600074A RID: 1866 RVA: 0x0009E350 File Offset: 0x0009C550
		private void GetArea()
		{
			string columnPath;
			if (!base.IsPostBack)
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hidSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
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

		// Token: 0x0600074B RID: 1867 RVA: 0x0009E890 File Offset: 0x0009CA90
		private void BindAge()
		{
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			int num = 0;
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("项目");
			string value = string.Empty;
			string strWhere = string.Empty;
			if (!string.IsNullOrEmpty(this.hidClassId.Value))
			{
				strWhere = "ClassID='" + this.hidClassId.Value + "'";
				YunEdu.Model.JC_ClassInfos model = this.bllClass.GetModel(new Guid(this.hidClassId.Value));
				if (model != null)
				{
					value = model.ClassName;
				}
			}
			else if (!string.IsNullOrEmpty(this.hidGradeId.Value))
			{
				strWhere = "GradeID='" + this.hidGradeId.Value + "'";
				YunEdu.Model.JC_GradeInfos model2 = this.bllGrades.GetModel(new Guid(this.hidGradeId.Value));
				if (model2 != null)
				{
					value = model2.GradeName;
				}
			}
			else if (!string.IsNullOrEmpty(this.hidChildSchool.Value))
			{
				strWhere = "ColumnId=" + this.hidChildSchool.Value;
				YunEdu.Model.BM_Areas model3 = this.bllArea.GetModel(int.Parse(this.hidChildSchool.Value));
				if (model3 != null)
				{
					value = model3.AreaName;
				}
			}
			else if (!string.IsNullOrEmpty(this.hidSchoolId.Value))
			{
				strWhere = "ColumnId=" + this.hidSchoolId.Value;
				YunEdu.Model.BM_Areas model4 = this.bllArea.GetModel(int.Parse(this.hidSchoolId.Value));
				if (model4 != null)
				{
					value = model4.AreaName;
				}
			}
			DateTime now = DateTime.Now;
			DataSet listByVW = GetRecordByPageOrder.GetListByVW("JC_StudentInfos", 0, "FLOOR(datediff(DY,birthday,getdate())/365.25) age", strWhere, "", null);
			if (listByVW != null && listByVW.Tables.Count > 0 && listByVW.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in listByVW.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (!(dataRow["age"].ToString() == string.Empty))
					{
						if (dictionary.ContainsKey(dataRow["age"].ToString()))
						{
							if (dataRow["age"].ToString() == "0")
							{
								num++;
							}
							else
							{
								Dictionary<string, int> dictionary2;
								string key;
								(dictionary2 = dictionary)[key = dataRow["age"].ToString()] = dictionary2[key] + 1;
							}
						}
						else if (dataRow["age"].ToString() != "0")
						{
							dictionary.Add(dataRow["age"].ToString(), 1);
						}
					}
				}
			}
			dictionary = (from t in dictionary
			orderby int.Parse(t.Key)
			select t).ToDictionary((KeyValuePair<string, int> k) => k.Key, (KeyValuePair<string, int> v) => v.Value);
			foreach (KeyValuePair<string, int> keyValuePair in dictionary)
			{
				dataTable.Columns.Add(keyValuePair.Key + "岁");
			}
			if (num > 0)
			{
				dataTable.Columns.Add("1岁以下");
			}
			DataRow dataRow2 = dataTable.NewRow();
			foreach (KeyValuePair<string, int> keyValuePair2 in dictionary)
			{
				dataRow2[keyValuePair2.Key + "岁"] = keyValuePair2.Value;
			}
			if (num > 0)
			{
				dataRow2["1岁以下"] = num;
			}
			dataRow2["项目"] = value;
			dataTable.Rows.Add(dataRow2);
			this.container.Visible = true;
			this.gvAge.Style["display"] = "none";
			this.gvAge.DataSource = dataTable;
			this.gvAge.DataBind();
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x0009ED40 File Offset: 0x0009CF40
		private void BindGridview()
		{
			string value = this.hidSchoolId.Value;
			string value2 = this.hidGradeId.Value;
			string value3 = this.hidClassId.Value;
			string value4 = "";
			DataTable dataTable = this.bllDictionary.GetList("DictTypeId=35").Tables[0];
			DataTable dataTable2 = new DataTable();
			dataTable2.Columns.Add("项目");
			if (value != "")
			{
				this._strWhere = this._strWhere + " and columnId=" + value;
				if (value3 != "")
				{
					this._strAreaWhere = " ClassID ='" + value3 + "'";
					this._strWhere = this._strWhere + " and columnId=" + value;
					YunEdu.Model.JC_ClassInfos model = this.bllClass.GetModel(new Guid(value3));
					if (model != null)
					{
						value4 = model.ClassName;
					}
				}
				else if (value2 != "")
				{
					this._strAreaWhere = " GradeID ='" + value2 + "'";
					this._strWhere = this._strWhere + " and columnId=" + value;
					YunEdu.Model.JC_GradeInfos model2 = this.bllGrades.GetModel(new Guid(this.hidGradeId.Value));
					if (model2 != null)
					{
						value4 = model2.GradeName;
					}
				}
				else
				{
					foreach (object obj in GetRecordByPageOrder.GetListByVW("JC_GradeInfos", 0, "ID,GradeName", "", "", null).Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						object where = this._where;
						this._where = string.Concat(new object[]
						{
							where,
							"  GradeID ='",
							dataRow["ID"],
							"' or"
						});
					}
					this._where = this._where.Substring(0, this._where.Length - 2);
					this._strAreaWhere = " (" + this._where + ") ";
					this._strWhere = this._strWhere + " and columnId=" + value;
					YunEdu.Model.BM_Areas model3 = this.bllArea.GetModel(int.Parse(value));
					if (model3 != null)
					{
						value4 = model3.AreaName;
					}
				}
			}
			else
			{
				this._strAreaWhere = "columnId=0";
				this._strWhere += " and columnId=0";
			}
			new ArrayList();
			ArrayList arrayList = new ArrayList();
			ArrayList arrayList2 = new ArrayList();
			foreach (object obj2 in dataTable.Rows)
			{
				DataRow dataRow2 = (DataRow)obj2;
				dataTable2.Columns.Add(dataRow2["DictText"].ToString());
				arrayList.Add(0);
				arrayList2.Add(0);
			}
			DataRow dataRow3 = dataTable2.NewRow();
			int num = 0;
			if (this._strAreaWhere != "columnId=0")
			{
				foreach (object obj3 in this.bllArea.GetList(0, this._strWhere, "columnOrder asc").Tables[0].Rows)
				{
					DataRow dataRow4 = (DataRow)obj3;
					foreach (object obj4 in dataTable.Rows)
					{
						DataRow dataRow5 = (DataRow)obj4;
						arrayList[num] = GetRecordByPageOrder.GetCount("JC_StudentInfos", string.Concat(new string[]
						{
							" HealthStatusCode='",
							dataRow5["DictValue"].ToString(),
							"' and ",
							this._strAreaWhere,
							" and ",
							this._strWhere
						}), null);
						dataRow3[dataRow5["DictText"].ToString()] = arrayList[num];
						arrayList2[num] = int.Parse(arrayList2[num].ToString()) + int.Parse(arrayList[num].ToString());
						dataRow3[0] = dataRow4["AreaName"];
						num++;
					}
				}
			}
			dataRow3["项目"] = value4;
			dataTable2.Rows.Add(dataRow3);
			this.container.Visible = true;
			this.gvHealth.Style["display"] = "none";
			this.gvHealth.DataSource = dataTable2;
			this.gvHealth.DataBind();
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x0009F2C8 File Offset: 0x0009D4C8
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindAge();
			this.BindGridview();
		}

		// Token: 0x04000DA5 RID: 3493
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000DA6 RID: 3494
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000DA7 RID: 3495
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04000DA8 RID: 3496
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000DA9 RID: 3497
		private YunEdu.BLL.JC_GradeInfos bllGrades = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04000DAA RID: 3498
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000DAB RID: 3499
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04000DAC RID: 3500
		private YunEdu.BLL.JC_TermInfos bllTerm = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x04000DAD RID: 3501
		private string _where = " ";

		// Token: 0x04000DAE RID: 3502
		private string _strAreaWhere = " 1=1 ";

		// Token: 0x04000DAF RID: 3503
		private string _strWhere = " 1=1 ";

		// Token: 0x04000DB0 RID: 3504
		protected HtmlForm form1;

		// Token: 0x04000DB1 RID: 3505
		protected Panel pnlTips;

		// Token: 0x04000DB2 RID: 3506
		protected Panel pnlAdminTop;

		// Token: 0x04000DB3 RID: 3507
		protected Panel pnlArea;

		// Token: 0x04000DB4 RID: 3508
		protected Panel pnlSchool;

		// Token: 0x04000DB5 RID: 3509
		protected DropDownList S1;

		// Token: 0x04000DB6 RID: 3510
		protected DropDownList S2;

		// Token: 0x04000DB7 RID: 3511
		protected DropDownList S3;

		// Token: 0x04000DB8 RID: 3512
		protected DropDownList ddlChildSchool;

		// Token: 0x04000DB9 RID: 3513
		protected DropDownList ddlGrade;

		// Token: 0x04000DBA RID: 3514
		protected DropDownList ddlClass;

		// Token: 0x04000DBB RID: 3515
		protected Button btnSearch;

		// Token: 0x04000DBC RID: 3516
		protected GridView gvHealth;

		// Token: 0x04000DBD RID: 3517
		protected HtmlGenericControl container;

		// Token: 0x04000DBE RID: 3518
		protected GridView gvAge;

		// Token: 0x04000DBF RID: 3519
		protected HtmlGenericControl container1;

		// Token: 0x04000DC0 RID: 3520
		protected HyperLink hlDownload;

		// Token: 0x04000DC1 RID: 3521
		protected Label lblMessage;

		// Token: 0x04000DC2 RID: 3522
		protected HiddenField hidSchoolId;

		// Token: 0x04000DC3 RID: 3523
		protected HiddenField hidChildSchool;

		// Token: 0x04000DC4 RID: 3524
		protected HiddenField hidGradeId;

		// Token: 0x04000DC5 RID: 3525
		protected HiddenField hidClassId;
	}
}
