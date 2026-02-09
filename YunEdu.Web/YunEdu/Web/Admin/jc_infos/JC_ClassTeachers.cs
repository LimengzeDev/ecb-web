using System;
using System.Data;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000140 RID: 320
	public class JC_ClassTeachers : AdminCommonJC
	{
		// Token: 0x060008D7 RID: 2263 RVA: 0x000C0F64 File Offset: 0x000BF164
		protected void Page_Load(object sender, EventArgs e)
		{
			this.GetArea();
			if (!base.IsPostBack && (base.RoleLevel.Contains(7.ToString()) || base.RoleLevel.Contains(8.ToString())))
			{
				this.BindData();
			}
		}

		// Token: 0x060008D8 RID: 2264 RVA: 0x000C0FB1 File Offset: 0x000BF1B1
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x060008D9 RID: 2265 RVA: 0x000C0FBC File Offset: 0x000BF1BC
		private void BindData()
		{
			if (!string.IsNullOrEmpty(this.hidClassId.Value))
			{
				YunEdu.Model.JC_ClassInfos model = this.bllClass.GetModel(new Guid(this.hidClassId.Value));
				if (model != null)
				{
					DataSet model2 = GetRecordByPageOrder.GetModel("JC_Subjects a LEFT JOIN UserInfos b ON a.TeacherNo=b.UserNo INNER JOIN Site_Dictionary c ON c.DictTypeId=28 and a.SubjectCode=c.DictValue", "c.DictText AS 'SubjectName',b.TName", "a.ClassID='" + this.hidClassId.Value + "'", null);
					if (model2 != null && model2.Tables.Count > 0 && model2.Tables[0].Rows.Count > 0)
					{
						if (!string.IsNullOrEmpty(model.TeacherNo))
						{
							DataRow dataRow = model2.Tables[0].NewRow();
							dataRow["SubjectName"] = "班主任";
							dataRow["TName"] = model.HeadTeacherName;
							model2.Tables[0].Rows.InsertAt(dataRow, 0);
						}
						this.rptClssTeachers.Visible = true;
						this.rptClssTeachers.DataSource = model2.Tables[0];
						this.rptClssTeachers.DataBind();
						this.empty_msg.Visible = false;
						return;
					}
					this.rptClssTeachers.DataSource = null;
					this.rptClssTeachers.DataBind();
					this.rptClssTeachers.Visible = false;
					this.empty_msg.Visible = true;
				}
			}
		}

		// Token: 0x060008DA RID: 2266 RVA: 0x000C1120 File Offset: 0x000BF320
		private void BindGradeInfos(string schoolId, string selectedValue = "")
		{
			YunEdu.BLL.JC_GradeInfos jc_GradeInfos = new YunEdu.BLL.JC_GradeInfos();
			DataSet dataSet = new DataSet();
			if (base.RoleLevel.Contains(4.ToString()) || base.RoleLevel.Contains(3.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(1.ToString()))
			{
				dataSet = jc_GradeInfos.GetGradeBySchoolId(schoolId);
			}
			else if (base.RoleLevel.Contains(6.ToString()))
			{
				dataSet = new YunEdu.BLL.JC_Subjects().GetTeachGrade(int.Parse(schoolId), base.UserName);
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
				dataSet = jc_GradeInfos.GetGradeBySchoolId(schoolId);
			}
			if (dataSet != null && dataSet.Tables.Count > 0)
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlGrade, dataSet.Tables[0], "", "GradeName", "ID", "请选择", "");
				if (!string.IsNullOrEmpty(selectedValue))
				{
					this.ddlGrade.SelectedValue = selectedValue;
					this.hidGradeId.Value = selectedValue;
					this.BindClassInfos(new Guid(selectedValue), this.hidClassId.Value);
				}
			}
		}

		// Token: 0x060008DB RID: 2267 RVA: 0x000C1354 File Offset: 0x000BF554
		private void BindClassInfos(Guid gradeId, string selectedValue = "")
		{
			YunEdu.BLL.JC_ClassInfos jc_ClassInfos = new YunEdu.BLL.JC_ClassInfos();
			DataSet dataSet = new DataSet();
			if (base.RoleLevel.Contains(4.ToString()) || base.RoleLevel.Contains(3.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains("ProvinceAdmin"))
			{
				dataSet = jc_ClassInfos.GetList(0, string.Format("GradeId='{0}'", gradeId.ToString()), "OrderId");
			}
			else if (base.RoleLevel.Contains(6.ToString()))
			{
				dataSet = new YunEdu.BLL.JC_Subjects().GetTeachClass(base.modelAreaUser.ColumnID, base.UserName, gradeId.ToString());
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

		// Token: 0x060008DC RID: 2268 RVA: 0x000C15B4 File Offset: 0x000BF7B4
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
			GetRecordByPageOrder.BindDropDownList(this.ddlGrade, null, "", "GradeName", "ID", "请选择", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlClass, null, "", "ClassName", "ID", "请选择", "");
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
				else if (!base.IsPostBack)
				{
					this.pnlSchool.Visible = false;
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

		// Token: 0x060008DD RID: 2269 RVA: 0x000C1AE7 File Offset: 0x000BFCE7
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x040010A4 RID: 4260
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x040010A5 RID: 4261
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x040010A6 RID: 4262
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040010A7 RID: 4263
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040010A8 RID: 4264
		protected HtmlForm form1;

		// Token: 0x040010A9 RID: 4265
		protected Panel pnlAdminTop;

		// Token: 0x040010AA RID: 4266
		protected Panel pnlArea;

		// Token: 0x040010AB RID: 4267
		protected Panel pnlSchool;

		// Token: 0x040010AC RID: 4268
		protected DropDownList S1;

		// Token: 0x040010AD RID: 4269
		protected DropDownList S2;

		// Token: 0x040010AE RID: 4270
		protected DropDownList S3;

		// Token: 0x040010AF RID: 4271
		protected DropDownList ddlChildSchool;

		// Token: 0x040010B0 RID: 4272
		protected DropDownList ddlGrade;

		// Token: 0x040010B1 RID: 4273
		protected DropDownList ddlClass;

		// Token: 0x040010B2 RID: 4274
		protected Button btnSearch;

		// Token: 0x040010B3 RID: 4275
		protected HtmlGenericControl empty_msg;

		// Token: 0x040010B4 RID: 4276
		protected Repeater rptClssTeachers;

		// Token: 0x040010B5 RID: 4277
		protected HiddenField hidSchoolId;

		// Token: 0x040010B6 RID: 4278
		protected HiddenField hidChildSchool;

		// Token: 0x040010B7 RID: 4279
		protected HiddenField hidGradeId;

		// Token: 0x040010B8 RID: 4280
		protected HiddenField hidClassId;
	}
}
