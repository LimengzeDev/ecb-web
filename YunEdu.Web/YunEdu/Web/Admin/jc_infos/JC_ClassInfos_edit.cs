using System;
using System.Data;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XYArea.Grade;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000138 RID: 312
	public class JC_ClassInfos_edit : AdminCommonJC
	{
		// Token: 0x0600088C RID: 2188 RVA: 0x000BC0B0 File Offset: 0x000BA2B0
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Grade1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			this.Area_Grade1.RoleLevel = base.RoleLevel;
			this.Area_Grade1.UserId = base.UserId;
			this.Area_Grade1.UserName = base.UserName;
			if (base.Request.QueryString["ID"] != null)
			{
				this.id = base.Request.QueryString["ID"].ToString();
			}
			if (!base.IsPostBack)
			{
				this.DropClassType();
				DataTable dt = this.bll_ecb_place.GetClassPlaceList(base.modelAreaUser.ColumnID).Tables[0];
				GetRecordByPageOrder.BindDropDownList(this.ddlPlace, dt, "", "Name", "Id", "请选择", "");
				CodeTable.BindDropDownList(this.ddlRule, typeof(CodeTable.Namerule));
				if (!string.IsNullOrWhiteSpace(this.id))
				{
					this.Show();
				}
			}
		}

		// Token: 0x0600088D RID: 2189 RVA: 0x000BC1BC File Offset: 0x000BA3BC
		private void DropClassType()
		{
			DataTable dataTable = new YunEdu.BLL.Site_DictType().GetList("DictTypeNo='C2' OR DictTypeNo='ClassProperty'").Tables[0];
			DataTable dt = new YunEdu.BLL.Site_Dictionary().GetAllList().Tables[0];
			dataTable.DefaultView.RowFilter = "DictTypeNo='C2'";
			if (dataTable.DefaultView.Count > 0)
			{
				GetRecordByPageOrder.BindDropDownList(this.dropType, dt, "DictTypeId=" + (int)dataTable.DefaultView.ToTable().Rows[0]["DictTypeId"] + " and DictValue<>'4'", "DictText", "DictValue", "请选择类型", "");
			}
			dataTable.DefaultView.RowFilter = "DictTypeNo='ClassProperty'";
			if (dataTable.DefaultView.Count > 0)
			{
				GetRecordByPageOrder.BindDropDownList(this.dropProperty, dt, (int)dataTable.DefaultView.ToTable().Rows[0]["DictTypeId"], "请选择性质", "");
			}
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x000BC2CC File Offset: 0x000BA4CC
		private void Add()
		{
			string text = this.spanClassHeadName.InnerText.Trim() + "（" + this.txtName.Text.Trim() + "）班";
			if (this.bllClass.GetRecordCount(string.Format("GradeId='{0}' AND ClassName='{1}'", this.Area_Grade1.GradeId, text)) > 0)
			{
				MessageBox.Show(this, string.Concat(new string[]
				{
					"添加失败：",
					this.spanClassHeadName.InnerText.Trim(),
					"（",
					this.txtName.Text.Trim(),
					"）班 已存在！"
				}));
				return;
			}
			YunEdu.Model.JC_ClassInfos jc_ClassInfos = new YunEdu.Model.JC_ClassInfos();
			jc_ClassInfos.ClassName = text;
			jc_ClassInfos.ClassTypeCode = this.dropType.SelectedValue;
			jc_ClassInfos.ClassPropertyCode = this.dropProperty.SelectedValue;
			jc_ClassInfos.SchoolId = this.Area_Grade1.CurrentColumnId.Value.ToString();
			jc_ClassInfos.SchoolColumnPath = this.Area_Grade1.CurrentColumnPath;
			jc_ClassInfos.GradeId = new Guid(this.Area_Grade1.GradeId);
			jc_ClassInfos.ClassDesc = StringHelper.ToText(this.txtSummary.Text);
			if (!string.IsNullOrEmpty(this.hidTeacherNo.Value))
			{
				jc_ClassInfos.HeadTeacherName = new YunEdu.BLL.UserInfos().GetModelByUserNo(this.hidTeacherNo.Value).TName;
			}
			if (this.chkIsCreatePlace.Checked)
			{
				YunEdu.Model.ecb_place ecb_place = new YunEdu.Model.ecb_place();
				ecb_place.ColumnId = new int?(this.Area_Grade1.CurrentColumnId.Value);
				ecb_place.ColumnPath = this.Area_Grade1.CurrentColumnPath;
				ecb_place.Name = jc_ClassInfos.ClassName;
				ecb_place.CategoryCode = "01";
				this.bll_ecb_place.Add(ecb_place);
				jc_ClassInfos.PlaceId = ecb_place.Id;
			}
			else if (!string.IsNullOrEmpty(this.ddlPlace.SelectedValue))
			{
				Guid guid = new Guid(this.ddlPlace.SelectedValue);
				if (this.bllClass.GetRecordCount("PlaceId='" + guid + "'") > 0)
				{
					MessageBox.Show(this, "当前场地已被其他班级绑定，请重新选择！");
					return;
				}
				jc_ClassInfos.PlaceId = guid;
			}
			jc_ClassInfos.TeacherNo = this.hidTeacherNo.Value;
			jc_ClassInfos.ClassroomAddress = this.txtAddress.Text;
			YunEdu.Model.JC_GradeInfos model = this.bllGrade.GetModel(jc_ClassInfos.GradeId);
			jc_ClassInfos.SchoolYear = model.SchoolYear;
			if (this.trRule.Visible)
			{
				jc_ClassInfos.Namerule = this.ddlRule.SelectedValue;
			}
			jc_ClassInfos.OrderId = new int?(int.Parse(this.txtSort.Text));
			jc_ClassInfos.ID = Guid.NewGuid();
			if (new YunEdu.BLL.JC_ClassInfos().Add(jc_ClassInfos))
			{
				if (model != null)
				{
					model.ClassNum++;
					this.bllGrade.Update(model);
				}
				MessageBox.ResponseScript(this, "alert('添加成功!');closeEdit('refresh');");
				return;
			}
			MessageBox.Show(this, "添加失败");
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x000BC604 File Offset: 0x000BA804
		private void Show()
		{
			YunEdu.Model.JC_ClassInfos jc_ClassInfos = new YunEdu.Model.JC_ClassInfos();
			jc_ClassInfos = new YunEdu.BLL.JC_ClassInfos().GetModel(new Guid(this.id));
			if (jc_ClassInfos != null)
			{
				this.txtBzrName.Text = jc_ClassInfos.HeadTeacherName;
				this.hidTeacherNo.Value = jc_ClassInfos.TeacherNo;
				this.txtSort.Text = jc_ClassInfos.OrderId.ToString();
				this.txtSummary.Text = StringHelper.ToHtml(jc_ClassInfos.ClassDesc);
				this.txtAddress.Text = jc_ClassInfos.ClassroomAddress;
				this.dropType.SelectedValue = jc_ClassInfos.ClassTypeCode;
				this.dropProperty.SelectedValue = jc_ClassInfos.ClassPropertyCode;
				DataTable dataTable = this.bllGrade.GetGradeBySchoolId(jc_ClassInfos.SchoolId).Tables[0];
				if (base.RoleLevel.Contains(6.ToString()) && !base.RoleLevel.Contains(4.ToString()))
				{
					DataTable dataTable2 = new YunEdu.BLL.JC_Subjects().GetTeachGrade(int.Parse(jc_ClassInfos.SchoolId), base.UserName).Tables[0];
				}
				this.Area_Grade1.CurrentColumnPath = jc_ClassInfos.SchoolColumnPath;
				this.Area_Grade1.GradeId = jc_ClassInfos.GradeId.ToString();
				this.ClassHeadName();
				this.txtName.Text = jc_ClassInfos.ClassName;
				if (jc_ClassInfos.ClassName.IndexOf("（") > -1 && jc_ClassInfos.ClassName.IndexOf("）") > -1)
				{
					this.txtName.Text = jc_ClassInfos.ClassName.Substring(jc_ClassInfos.ClassName.IndexOf("（") + 1, jc_ClassInfos.ClassName.IndexOf("）") - jc_ClassInfos.ClassName.IndexOf("（") - 1);
				}
				if (!string.IsNullOrEmpty(jc_ClassInfos.Namerule))
				{
					this.ddlRule.SelectedValue = jc_ClassInfos.Namerule;
					this.trRule.Visible = true;
				}
				if (jc_ClassInfos.PlaceId != Guid.Empty)
				{
					this.ddlPlace.SelectedValue = jc_ClassInfos.PlaceId.ToString();
				}
				this.trIsCreatePlace.Visible = false;
			}
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x000BC850 File Offset: 0x000BAA50
		private void Edit()
		{
			YunEdu.Model.JC_ClassInfos model = new YunEdu.BLL.JC_ClassInfos().GetModel(new Guid(this.id));
			if (model == null)
			{
				MessageBox.Show(this, "修改失败：数据不存在或被删除");
				return;
			}
			string text = this.spanClassHeadName.InnerText.Trim() + "（" + this.txtName.Text.Trim() + "）班";
			if (model.ClassName != text && this.bllClass.GetRecordCount(string.Format("GradeId='{0}' AND ClassName='{1}'", this.Area_Grade1.GradeId, text)) > 0)
			{
				MessageBox.Show(this, string.Concat(new string[]
				{
					"修改失败：",
					this.spanClassHeadName.InnerText.Trim(),
					"（",
					this.txtName.Text.Trim(),
					"）班 已存在！"
				}));
				return;
			}
			YunEdu.Model.JC_ClassInfos jc_ClassInfos = new YunEdu.Model.JC_ClassInfos();
			jc_ClassInfos.ID = model.ID;
			jc_ClassInfos.ClassName = text;
			jc_ClassInfos.ClassTypeCode = this.dropType.SelectedValue;
			jc_ClassInfos.ClassPropertyCode = this.dropProperty.SelectedValue;
			jc_ClassInfos.SchoolId = this.Area_Grade1.CurrentColumnId.Value.ToString();
			jc_ClassInfos.SchoolColumnPath = this.Area_Grade1.CurrentColumnPath;
			jc_ClassInfos.GradeId = new Guid(this.Area_Grade1.GradeId);
			jc_ClassInfos.ClassDesc = StringHelper.ToText(this.txtSummary.Text);
			if (!string.IsNullOrEmpty(this.hidTeacherNo.Value))
			{
				jc_ClassInfos.HeadTeacherName = new YunEdu.BLL.UserInfos().GetModelByUserNo(this.hidTeacherNo.Value).TName;
			}
			if (!string.IsNullOrEmpty(this.ddlPlace.SelectedValue))
			{
				Guid guid = new Guid(this.ddlPlace.SelectedValue);
				if (jc_ClassInfos.PlaceId != guid)
				{
					if (this.bllClass.GetRecordCount(string.Concat(new object[]
					{
						"PlaceId='",
						guid,
						"' and ID<>'",
						jc_ClassInfos.ID,
						"'"
					})) > 0)
					{
						MessageBox.Show(this, "当前场地已被其他班级绑定，请重新选择！");
						return;
					}
					jc_ClassInfos.PlaceId = guid;
				}
			}
			jc_ClassInfos.TeacherNo = this.hidTeacherNo.Value;
			jc_ClassInfos.ClassroomAddress = this.txtAddress.Text;
			jc_ClassInfos.SchoolYear = model.SchoolYear;
			if (this.trRule.Visible)
			{
				jc_ClassInfos.Namerule = this.ddlRule.SelectedValue;
			}
			int value = 0;
			int.TryParse(this.txtSort.Text, out value);
			jc_ClassInfos.OrderId = new int?(value);
			bool flag = new YunEdu.BLL.JC_ClassInfos().Update(jc_ClassInfos);
			if (flag)
			{
				MessageBox.ResponseScript(this, "alert('修改成功!');closeEdit('refresh');");
				return;
			}
			MessageBox.Show(this, "修改失败");
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x000BCB3D File Offset: 0x000BAD3D
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (this.id == string.Empty)
			{
				this.Add();
				return;
			}
			this.Edit();
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x000BCB60 File Offset: 0x000BAD60
		private void ClassHeadName()
		{
			YunEdu.Model.JC_GradeInfos model = this.bllGrade.GetModel(new Guid(this.Area_Grade1.GradeId));
			DataSet list = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId = 40");
			if (model != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
			{
				list.Tables[0].DefaultView.RowFilter = "DictValue > 20 AND DictValue < 30 AND DictValue = '" + model.GradeCode + "'";
				if (list.Tables[0].DefaultView.Count > 0)
				{
					this.trRule.Visible = true;
					if (this.ddlRule.SelectedValue == 1.ToString())
					{
						this.spanClassHeadName.InnerText = list.Tables[0].DefaultView.ToTable().Rows[0]["DictText"].ToString();
						return;
					}
					string gradeCode;
					if (this.ddlRule.SelectedValue == 2.ToString() && (gradeCode = model.GradeCode) != null)
					{
						if (gradeCode == "21")
						{
							this.spanClassHeadName.InnerText = "七";
							return;
						}
						if (gradeCode == "22")
						{
							this.spanClassHeadName.InnerText = "八";
							return;
						}
						if (!(gradeCode == "23"))
						{
							return;
						}
						this.spanClassHeadName.InnerText = "九";
						return;
					}
				}
				else
				{
					this.trRule.Visible = false;
					list.Tables[0].DefaultView.RowFilter = "DictValue > 30 AND DictValue = '" + model.GradeCode + "'";
					if (list.Tables[0].DefaultView.Count > 0)
					{
						this.spanClassHeadName.InnerText = list.Tables[0].DefaultView.ToTable().Rows[0]["DictText"].ToString();
						return;
					}
					list.Tables[0].DefaultView.RowFilter = "DictValue < 20 AND DictValue = '" + model.GradeCode + "'";
					if (list.Tables[0].DefaultView.Count > 0)
					{
						this.spanClassHeadName.InnerText = list.Tables[0].DefaultView.ToTable().Rows[0]["DictText"].ToString().Substring(0, 1);
						return;
					}
				}
			}
			else
			{
				this.trRule.Visible = false;
			}
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x000BCE1F File Offset: 0x000BB01F
		protected void ddlRule_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.ClassHeadName();
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x000BCE27 File Offset: 0x000BB027
		protected void Area_Grade1_GradeSelectChanged(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.Area_Grade1.GradeId))
			{
				this.ClassHeadName();
				return;
			}
			this.spanClassHeadName.InnerText = string.Empty;
		}

		// Token: 0x04001010 RID: 4112
		private DataSet ds = new DataSet();

		// Token: 0x04001011 RID: 4113
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04001012 RID: 4114
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04001013 RID: 4115
		private YunEdu.BLL.ecb_place bll_ecb_place = new YunEdu.BLL.ecb_place();

		// Token: 0x04001014 RID: 4116
		private AdminCommon ac = new AdminCommon();

		// Token: 0x04001015 RID: 4117
		private string id = string.Empty;

		// Token: 0x04001016 RID: 4118
		protected HtmlForm form1;

		// Token: 0x04001017 RID: 4119
		protected Area_Grade Area_Grade1;

		// Token: 0x04001018 RID: 4120
		protected CustomValidator CustomValidator1;

		// Token: 0x04001019 RID: 4121
		protected HtmlTableRow trRule;

		// Token: 0x0400101A RID: 4122
		protected DropDownList ddlRule;

		// Token: 0x0400101B RID: 4123
		protected HtmlGenericControl spanClassHeadName;

		// Token: 0x0400101C RID: 4124
		protected TextBox txtName;

		// Token: 0x0400101D RID: 4125
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x0400101E RID: 4126
		protected RegularExpressionValidator RegularExpressionValidator1;

		// Token: 0x0400101F RID: 4127
		protected DropDownList dropType;

		// Token: 0x04001020 RID: 4128
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x04001021 RID: 4129
		protected DropDownList dropProperty;

		// Token: 0x04001022 RID: 4130
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x04001023 RID: 4131
		protected HtmlTableRow trIsCreatePlace;

		// Token: 0x04001024 RID: 4132
		protected CheckBox chkIsCreatePlace;

		// Token: 0x04001025 RID: 4133
		protected DropDownList ddlPlace;

		// Token: 0x04001026 RID: 4134
		protected TextBox txtBzrName;

		// Token: 0x04001027 RID: 4135
		protected HiddenField hidTeacherNo;

		// Token: 0x04001028 RID: 4136
		protected TextBox txtAddress;

		// Token: 0x04001029 RID: 4137
		protected TextBox txtSummary;

		// Token: 0x0400102A RID: 4138
		protected TextBox txtSort;

		// Token: 0x0400102B RID: 4139
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x0400102C RID: 4140
		protected RegularExpressionValidator RegularExpressionValidator2;

		// Token: 0x0400102D RID: 4141
		protected Button btnSubmit;
	}
}
