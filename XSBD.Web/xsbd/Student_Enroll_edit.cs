using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using XSBD.BLL;
using XSBD.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace XSBD.Web.xsbd
{
	// Token: 0x0200000F RID: 15
	public class Student_Enroll_edit : AdminCommonJC
	{
		// Token: 0x0600006F RID: 111 RVA: 0x000091F0 File Offset: 0x000073F0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["ID"]))
			{
				Guid.TryParse(base.Request.QueryString["ID"], out this.ID);
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["ID"]))
			{
				Guid.TryParse(base.Request.QueryString["ID"], out this.StudentId);
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["status"]))
			{
				this.status = base.Request.QueryString["status"];
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["RegistrationId"]))
			{
				Guid.TryParse(base.Request.QueryString["RegistrationId"], out this.RegistrationId);
			}
			if (!base.IsPostBack)
			{
				if (this.ID != Guid.Empty)
				{
					this.container.Visible = false;
					this.BindClass();
					this.BindNation();
					this.Bindpolitics();
					this.BindRelation();
					this.BindSize();
					this.show();
					if (!string.IsNullOrEmpty(this.status) && this.status != "")
					{
						this.Search.Style.Add("display", "none");
						this.ajax_add.Style.Add("display", "none");
						this.uploadify.Visible = false;
						this.pnltable.Enabled = false;
					}
				}
				else
				{
					this.pnltable.Visible = false;
				}
			}
		}

		// Token: 0x06000070 RID: 112 RVA: 0x000093E4 File Offset: 0x000075E4
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (this.bll_BD_StudentInfo.GetRecordCount("IdCardNo='" + this.txtIdCardNo.Text.Trim() + "'") > 0)
			{
				MessageBox.Show(this, "保存失败：该身份证号已存在！");
			}
			else
			{
				this.model_BD_StudentInfo.RegistrationId = this.RegistrationId;
				XSBD.Model.BD_Registration model = new XSBD.BLL.BD_Registration().GetModel(this.RegistrationId);
				DataTable dataTable = new YunEdu.BLL.JC_GradeInfos().GetList(string.Concat(new object[]
				{
					"SchoolColumnId=",
					model.ColumnId,
					" AND SchoolYear='",
					model.SchoolYear,
					"' AND GradeCode='",
					model.GradeCode,
					"'"
				})).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					this.model_BD_StudentInfo.GradeId = new Guid(dataTable.Rows[0]["id"].ToString());
				}
				this.model_BD_StudentInfo.SchoolYear = model.SchoolYear;
				this.model_BD_StudentInfo.ColumnId = new int?(base.modelAreaUser.ColumnID);
				this.model_BD_StudentInfo.ColumnPath = base.modelAreaUser.ColumnPath;
				this.model_BD_StudentInfo.RegisterNo = this.txtRegisterNo.Text.Trim();
				this.model_BD_StudentInfo.StudentName = this.txtStudentName.Text.Trim();
				if (this.rbSex.SelectedValue == "true")
				{
					this.model_BD_StudentInfo.Sex = "1";
				}
				else
				{
					this.model_BD_StudentInfo.Sex = "2";
				}
				this.model_BD_StudentInfo.EnrollWay = this.txtEnrollWay.Text.Trim();
				this.model_BD_StudentInfo.TelPhone = this.txtTelPhone.Text.Trim();
				this.model_BD_StudentInfo.GraduateSchool = this.txtGraduateSchool.Text.Trim();
				this.model_BD_StudentInfo.CastResult = Convert.ToInt32(this.txtCastResult.Text.Trim());
				this.model_BD_StudentInfo.AdmissionTicket = this.txtAdmissionTicket.Text.Trim();
				if (this.bll_BD_StudentInfo.GetRecordCount(" IdCardNo ='" + this.txtIdCardNo.Text.Trim() + "'") == 0)
				{
					this.model_BD_StudentInfo.IdCardNo = this.txtIdCardNo.Text.Trim();
				}
				else
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('该身份证号已存在！');CloseBox(1);</script>");
				}
				this.model_BD_StudentInfo.StudentCode = this.txtStudentCode.Text.Trim();
				this.model_BD_StudentInfo.Creator = base.modelAreaUser.UserId;
				this.model_BD_StudentInfo.CreateTime = new DateTime?(DateTime.Now);
				this.model_BD_StudentInfo.Id = Guid.NewGuid();
				if (this.bll_BD_StudentInfo.Add(this.model_BD_StudentInfo))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('添加成功！');CloseBox(1);</script>");
				}
			}
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00009760 File Offset: 0x00007960
		public void show()
		{
			base.CheckIsHistory(false);
			DataTable dataTable = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId in (1,2,26)").Tables[0];
			this.model_BD_StudentInfo = this.bll_BD_StudentInfo.GetModel(new Guid(base.Request.QueryString["ID"]));
			this.txtStuName.Text = this.model_BD_StudentInfo.StudentName;
			if (this.model_BD_StudentInfo.Sex == "1")
			{
				this.rbnMan.Checked = true;
			}
			else
			{
				this.rbnWoMan.Checked = true;
			}
			this.txtBirthday.Text = string.Format("{0:yyyy-MM-dd}", this.model_BD_StudentInfo.BirthDay);
			this.person.ImageUrl = this.model_BD_StudentInfo.Photo;
			this.hidUploadFile.Value = this.model_BD_StudentInfo.Photo;
			this.ddlPolitics.SelectedValue = this.model_BD_StudentInfo.PoliticsCode;
			this.txtCardNo.Text = this.model_BD_StudentInfo.IdCardNo;
			if (this.model_BD_StudentInfo.ClassId != Guid.Empty && !string.IsNullOrEmpty(this.model_BD_StudentInfo.ClassId.ToString()))
			{
				this.ddlClassId.SelectedValue = this.model_BD_StudentInfo.ClassId.ToString();
			}
			this.txtClassNo.Text = this.model_BD_StudentInfo.ClassNo;
			this.txtSchoolNo.Text = this.model_BD_StudentInfo.SchoolNo;
			if (this.model_BD_StudentInfo.GradeId != Guid.Empty && !string.IsNullOrEmpty(this.model_BD_StudentInfo.GradeId.ToString()))
			{
				this.txtGradeName.Text = new YunEdu.BLL.JC_GradeInfos().GetModel(this.model_BD_StudentInfo.GradeId).GradeName;
			}
			this.ddlNation.SelectedValue = this.model_BD_StudentInfo.NationCode;
			this.txtStuCode.Text = this.model_BD_StudentInfo.StudentCode;
			this.txtToSchoolYear.Text = string.Format("{0:yyyy-MM}", this.model_BD_StudentInfo.ToSchoolYear);
			this.txtHomeAddress.Text = this.model_BD_StudentInfo.HomeAddress;
			this.txtPhone.Text = this.model_BD_StudentInfo.Phone;
			this.txtSchool.Text = this.model_BD_StudentInfo.GraduateSchool;
			this.txtHeadTeacher.Text = this.model_BD_StudentInfo.HeadTeacher;
			this.txtApplyNo.Text = this.model_BD_StudentInfo.RegisterNo;
			this.txtPersonalDetailr.Text = this.model_BD_StudentInfo.PersonalDetail;
			this.txtSpecialty.Text = this.model_BD_StudentInfo.Specialty;
			this.hidColumnId.Value = this.model_BD_StudentInfo.ColumnId.ToString();
			this.hidRegistrationName.Value = new XSBD.BLL.BD_Registration().GetModel(this.model_BD_StudentInfo.RegistrationId).Name;
			DataTable dataTable2 = this.bllFamilyInfos.GetList("StudentId='" + this.model_BD_StudentInfo.Id + "'  ORDER BY RelationCode ").Tables[0];
			int num = 0;
			this.Number = dataTable2.Rows.Count;
			foreach (object obj in dataTable2.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				num++;
				if (num == 1)
				{
					this.ddlRelationCode1.SelectedValue = dataRow["RelationCode"].ToString();
					this.txtFamilyName1.Text = dataRow["Name"].ToString();
					this.txtWorkUnit1.Text = dataRow["WorkUnit"].ToString();
					this.txtDuty1.Text = dataRow["Duty"].ToString();
					this.txtTel1.Text = dataRow["TelPhone"].ToString();
				}
				if (num >= 2)
				{
				}
			}
			if (this.bllStudentScore.GetRecordCount("StudentId='" + this.model_BD_StudentInfo.Id + "' and SubjectCode=1") > 0)
			{
				this.txtChina.Text = this.bllStudentScore.GetModel(this.model_BD_StudentInfo.Id, 1).Score.ToString();
			}
			if (this.bllStudentScore.GetRecordCount("StudentId='" + this.model_BD_StudentInfo.Id + "' and SubjectCode=2") > 0)
			{
				this.txtMath.Text = this.bllStudentScore.GetModel(this.model_BD_StudentInfo.Id, 2).Score.ToString();
			}
			if (this.bllStudentScore.GetRecordCount("StudentId='" + this.model_BD_StudentInfo.Id + "' and SubjectCode=3") > 0)
			{
				this.txtEnglish.Text = this.bllStudentScore.GetModel(this.model_BD_StudentInfo.Id, 3).Score.ToString();
			}
			if (this.bllStudentScore.GetRecordCount("StudentId='" + this.model_BD_StudentInfo.Id + "' and SubjectCode=4") > 0)
			{
				this.txtPhysics.Text = this.bllStudentScore.GetModel(this.model_BD_StudentInfo.Id, 4).Score.ToString();
			}
			if (this.bllStudentScore.GetRecordCount("StudentId='" + this.model_BD_StudentInfo.Id + "' and SubjectCode=5") > 0)
			{
				this.txtChemistry.Text = this.bllStudentScore.GetModel(this.model_BD_StudentInfo.Id, 5).Score.ToString();
			}
			if (this.bllStudentScore.GetRecordCount("StudentId='" + this.model_BD_StudentInfo.Id + "' and SubjectCode=99") > 0)
			{
				this.txtOthers.Text = this.bllStudentScore.GetModel(this.model_BD_StudentInfo.Id, 99).Score.ToString();
			}
			this.txtAllSorces.Text = this.model_BD_StudentInfo.CastResult.ToString();
			if (this.model_BD_StudentInfo.IsStay)
			{
				this.rbtnzs.Items[0].Selected = true;
			}
			else
			{
				this.rbtnzs.Items[1].Selected = true;
			}
			this.ddlqz.SelectedValue = this.model_BD_StudentInfo.AutumnSize;
			this.ddlxz.SelectedValue = this.model_BD_StudentInfo.SummerSize;
			this.txtqz.Text = this.model_BD_StudentInfo.AutumnNum.ToString();
			this.txtxz.Text = this.model_BD_StudentInfo.SummerNum.ToString();
			if (this.bllSpecialSize.Exists(this.model_BD_StudentInfo.Id))
			{
				this.modelSpecialSize = this.bllSpecialSize.GetModel(this.model_BD_StudentInfo.Id);
				this.txtsg.Text = this.modelSpecialSize.ShenGao;
				this.txtyw.Text = this.modelSpecialSize.YaoWei;
			}
		}

		// Token: 0x06000072 RID: 114 RVA: 0x0000A018 File Offset: 0x00008218
		public void Edit()
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["ID"]))
			{
				try
				{
					this.model_BD_StudentInfo = this.bll_BD_StudentInfo.GetModel(this.ID);
					this.model_BD_StudentInfo.StudentName = this.txtStuName.Text;
					if (this.rbnMan.Checked)
					{
						string str = "男";
						string strWhere = " DictTypeId=27 and DictText='" + str + "'";
						DataSet list = new YunEdu.BLL.Site_Dictionary().GetList(strWhere);
						foreach (object obj in list.Tables[0].Rows)
						{
							DataRow dataRow = (DataRow)obj;
							this.model_BD_StudentInfo.Sex = dataRow["DictValue"].ToString();
						}
					}
					if (this.rbnWoMan.Checked)
					{
						string str = "女";
						string strWhere = " DictTypeId=27 and DictText='" + str + "'";
						DataSet list = new YunEdu.BLL.Site_Dictionary().GetList(strWhere);
						foreach (object obj2 in list.Tables[0].Rows)
						{
							DataRow dataRow = (DataRow)obj2;
							this.model_BD_StudentInfo.Sex = dataRow["DictValue"].ToString();
						}
					}
					this.model_BD_StudentInfo.BirthDay = new DateTime?(Convert.ToDateTime(this.txtBirthday.Text));
					this.model_BD_StudentInfo.PoliticsCode = this.ddlPolitics.SelectedValue;
					this.model_BD_StudentInfo.IdCardNo = this.txtCardNo.Text;
					if (new Guid(this.ddlClassId.SelectedValue) != Guid.Empty && this.ddlClassId.SelectedValue != "")
					{
						this.model_BD_StudentInfo.ClassId = new Guid(this.ddlClassId.SelectedValue);
					}
					if (this.txtClassNo.Text.Trim() != "")
					{
						this.model_BD_StudentInfo.ClassNo = this.txtClassNo.Text;
					}
					if (this.txtSchoolNo.Text.Trim() != "")
					{
						this.model_BD_StudentInfo.SchoolNo = this.txtSchoolNo.Text;
					}
					this.model_BD_StudentInfo.NationCode = this.ddlNation.SelectedValue;
					if (this.txtStuCode.Text.Trim() != "")
					{
						this.model_BD_StudentInfo.StudentCode = this.txtStuCode.Text;
					}
					this.model_BD_StudentInfo.ToSchoolYear = new DateTime?(Convert.ToDateTime(this.txtToSchoolYear.Text));
					this.model_BD_StudentInfo.HomeAddress = this.txtHomeAddress.Text;
					this.model_BD_StudentInfo.Phone = this.txtPhone.Text;
					this.model_BD_StudentInfo.GraduateSchool = this.txtSchool.Text;
					this.model_BD_StudentInfo.HeadTeacher = this.txtHeadTeacher.Text;
					this.model_BD_StudentInfo.RegisterNo = this.txtApplyNo.Text;
					this.model_BD_StudentInfo.PersonalDetail = this.txtPersonalDetailr.Text;
					this.model_BD_StudentInfo.Specialty = this.txtSpecialty.Text;
					this.model_BD_StudentInfo.Photo = this.hidUploadFile.Value;
					if (this.rbtnzs.Items[0].Selected)
					{
						this.model_BD_StudentInfo.IsStay = true;
					}
					else
					{
						this.model_BD_StudentInfo.IsStay = false;
					}
					this.model_BD_StudentInfo.AutumnSize = this.ddlqz.SelectedValue;
					this.model_BD_StudentInfo.AutumnNum = new int?(int.Parse(this.txtqz.Text));
					this.model_BD_StudentInfo.SummerSize = this.ddlxz.SelectedValue;
					this.model_BD_StudentInfo.SummerNum = new int?(int.Parse(this.txtxz.Text));
					if (this.ddlxz.SelectedValue == "特体" || this.ddlqz.SelectedValue == "特体")
					{
						if (this.bllSpecialSize.Exists(this.model_BD_StudentInfo.Id))
						{
							this.modelSpecialSize = this.bllSpecialSize.GetModel(this.model_BD_StudentInfo.Id);
							this.modelSpecialSize.ShenGao = this.txtsg.Text.Trim();
							this.modelSpecialSize.YaoWei = this.txtyw.Text.Trim();
							this.bllSpecialSize.Update(this.modelSpecialSize);
						}
						else
						{
							this.modelSpecialSize = new XSBD.Model.BD_SpecialSize();
							this.modelSpecialSize.BD_Id = this.model_BD_StudentInfo.Id;
							this.modelSpecialSize.ShenGao = this.txtsg.Text.Trim();
							this.modelSpecialSize.YaoWei = this.txtyw.Text.Trim();
							this.bllSpecialSize.Add(this.modelSpecialSize);
						}
					}
					decimal value = Convert.ToDecimal(this.txtChina.Text) + Convert.ToDecimal(this.txtMath.Text) + Convert.ToDecimal(this.txtEnglish.Text) + Convert.ToDecimal(this.txtPhysics.Text) + Convert.ToDecimal(this.txtChemistry.Text) + Convert.ToDecimal(this.txtOthers.Text);
					this.model_BD_StudentInfo.CastResult = Convert.ToInt32(value);
					if (this.bll_BD_StudentInfo.Update(this.model_BD_StudentInfo))
					{
						if (this.Add_StudentFamily())
						{
							this.Add_StudentScore();
							base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('修改成功');CloseBox();</script>");
						}
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x06000073 RID: 115 RVA: 0x0000A738 File Offset: 0x00008938
		private void BindClass()
		{
			this.model_BD_StudentInfo = this.bll_BD_StudentInfo.GetModel(this.ID);
			Guid gradeId = this.model_BD_StudentInfo.GradeId;
			string strWhere = " GradeId='" + gradeId + "'";
			DataSet list = new YunEdu.BLL.JC_ClassInfos().GetList(strWhere, "*", "OrderId");
			DataRow dataRow = list.Tables[0].NewRow();
			if (list.Tables[0].Rows.Count <= 0)
			{
				dataRow["ID"] = default(Guid);
				dataRow["ClassName"] = "该年级未分配班级";
			}
			else
			{
				dataRow["ID"] = default(Guid);
				dataRow["ClassName"] = "==班级==";
			}
			list.Tables[0].Rows.InsertAt(dataRow, 0);
			this.ddlClassId.DataSource = list;
			this.ddlClassId.DataValueField = "ID";
			this.ddlClassId.DataTextField = "ClassName";
			this.ddlClassId.DataBind();
		}

		// Token: 0x06000074 RID: 116 RVA: 0x0000A878 File Offset: 0x00008A78
		private void BindNation()
		{
			DataSet dataSet = this.bll_BD_StudentInfo.Get_Site_list(" DictTypeId=29");
			DataRow dataRow = dataSet.Tables[0].NewRow();
			dataRow["DictValue"] = "-1";
			dataRow["DictText"] = "==民族==";
			dataSet.Tables[0].Rows.InsertAt(dataRow, 0);
			this.ddlNation.DataSource = dataSet;
			this.ddlNation.DataValueField = "DictValue";
			this.ddlNation.DataTextField = "DictText";
			this.ddlNation.DataBind();
		}

		// Token: 0x06000075 RID: 117 RVA: 0x0000A920 File Offset: 0x00008B20
		private void Bindpolitics()
		{
			DataSet dataSet = this.bll_BD_StudentInfo.Get_Site_list(" DictTypeId=33");
			DataRow dataRow = dataSet.Tables[0].NewRow();
			dataRow["DictValue"] = "-1";
			dataRow["DictText"] = "==政治面貌==";
			dataSet.Tables[0].Rows.InsertAt(dataRow, 0);
			this.ddlPolitics.DataSource = dataSet;
			this.ddlPolitics.DataValueField = "DictValue";
			this.ddlPolitics.DataTextField = "DictText";
			this.ddlPolitics.DataBind();
		}

		// Token: 0x06000076 RID: 118 RVA: 0x0000A9C8 File Offset: 0x00008BC8
		private void BindRelation()
		{
			DataSet dataSet = this.bll_BD_StudentInfo.Get_Site_list(" DictTypeId=26");
			DataRow dataRow = dataSet.Tables[0].NewRow();
			dataRow["DictValue"] = "-1";
			dataRow["DictText"] = "==称呼==";
			dataSet.Tables[0].Rows.InsertAt(dataRow, 0);
			this.ddlRelationCode1.DataSource = dataSet;
			this.ddlRelationCode1.DataValueField = "DictValue";
			this.ddlRelationCode1.DataTextField = "DictText";
			this.ddlRelationCode1.DataBind();
		}

		// Token: 0x06000077 RID: 119 RVA: 0x0000AA70 File Offset: 0x00008C70
		private void BindSize()
		{
			DataTable dataTable = this.bllSizeDict.GetList("ColumnId='" + base.modelAreaUser.ColumnID + "' ORDER BY OrderId").Tables[0];
			DataRow dataRow = dataTable.NewRow();
			dataRow["Value"] = "-1";
			dataRow["Text"] = "==请选择==";
			dataTable.Rows.InsertAt(dataRow, 0);
			this.ddlxz.DataSource = dataTable;
			this.ddlxz.DataValueField = "Value";
			this.ddlxz.DataTextField = "Text";
			this.ddlxz.DataBind();
			this.ddlqz.DataSource = dataTable;
			this.ddlqz.DataValueField = "Value";
			this.ddlqz.DataTextField = "Text";
			this.ddlqz.DataBind();
		}

		// Token: 0x06000078 RID: 120 RVA: 0x0000AB64 File Offset: 0x00008D64
		public bool Add_StudentFamily()
		{
			bool result = false;
			if (!string.IsNullOrEmpty(this.inrwid.Value))
			{
				try
				{
					List<XSBD.Model.BD_FamilyInfos> list = JsonConvert.DeserializeObject<List<XSBD.Model.BD_FamilyInfos>>(this.inrwid.Value);
					if (list != null && list.Count > 0)
					{
						this.bllFamilyInfos.Delete_Student(this.ID);
						foreach (XSBD.Model.BD_FamilyInfos bd_FamilyInfos in list)
						{
							this.model_BD_StudentInfo = this.bll_BD_StudentInfo.GetModel(this.ID);
							this.modelFamilyInfos.StudentId = this.ID;
							this.modelFamilyInfos.ColumnId = new int?(base.modelAreaUser.ColumnID);
							this.modelFamilyInfos.ColumnPath = base.modelAreaUser.ColumnPath;
							this.modelFamilyInfos.SchoolYear = this.model_BD_StudentInfo.SchoolYear;
							this.modelFamilyInfos.Name = bd_FamilyInfos.Name;
							this.modelFamilyInfos.RelationCode = bd_FamilyInfos.RelationCode;
							this.modelFamilyInfos.WorkUnit = bd_FamilyInfos.WorkUnit;
							this.modelFamilyInfos.Duty = bd_FamilyInfos.Duty;
							if (PageValidate.IsMobilePhone(bd_FamilyInfos.TelPhone))
							{
								this.modelFamilyInfos.TelPhone = bd_FamilyInfos.TelPhone;
							}
							if (this.bllFamilyInfos.Add(this.modelFamilyInfos))
							{
								result = true;
							}
						}
					}
					return result;
				}
				catch (Exception)
				{
					return result;
				}
			}
			return false;
		}

		// Token: 0x06000079 RID: 121 RVA: 0x0000AD50 File Offset: 0x00008F50
		public void Add_StudentScore()
		{
			bool flag = true;
			XSBD.Model.BD_StudentInfo model = this.bll_BD_StudentInfo.GetModel(this.ID);
			DataSet list = this.bllStudentScore.GetList(" StudentId='" + model.Id + "'");
			if (list.Tables[0] != null && list.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (!this.bllStudentScore.Delete(new Guid(dataRow["Id"].ToString())))
					{
						flag = false;
					}
				}
			}
			if (flag)
			{
				this.modelStudentScore = new XSBD.Model.BD_StudentScore();
				this.modelStudentScore.ColumnId = new int?(base.modelAreaUser.ColumnID);
				this.modelStudentScore.ColumnPath = base.modelAreaUser.ColumnPath;
				this.modelStudentScore.StudentId = this.ID;
				Guid id = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID;
				YunEdu.Model.JC_TermInfos model2 = new YunEdu.BLL.JC_TermInfos().GetModel(id);
				this.modelStudentScore.SchoolYear = model2.SchoolYear;
				this.Add_ChinaScore();
				this.Add_MathScore();
				this.Add_EnglishScore();
				this.Add_PhysicsScore();
				this.Add_ChemistryScore();
				this.Add_OthersScore();
			}
		}

		// Token: 0x0600007A RID: 122 RVA: 0x0000AF30 File Offset: 0x00009130
		private void Add_ChinaScore()
		{
			this.modelStudentScore.Score = new decimal?(Convert.ToDecimal(this.txtChina.Text));
			this.modelStudentScore.SubjectCode = "1";
			this.bllStudentScore.Add(this.modelStudentScore);
		}

		// Token: 0x0600007B RID: 123 RVA: 0x0000AF84 File Offset: 0x00009184
		private void Add_MathScore()
		{
			this.modelStudentScore.Score = new decimal?(Convert.ToDecimal(this.txtMath.Text));
			this.modelStudentScore.SubjectCode = "2";
			this.bllStudentScore.Add(this.modelStudentScore);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x0000AFD8 File Offset: 0x000091D8
		private void Add_EnglishScore()
		{
			this.modelStudentScore.Score = new decimal?(Convert.ToDecimal(this.txtEnglish.Text));
			this.modelStudentScore.SubjectCode = "3";
			this.bllStudentScore.Add(this.modelStudentScore);
		}

		// Token: 0x0600007D RID: 125 RVA: 0x0000B02C File Offset: 0x0000922C
		private void Add_PhysicsScore()
		{
			this.modelStudentScore.Score = new decimal?(Convert.ToDecimal(this.txtPhysics.Text));
			this.modelStudentScore.SubjectCode = "4";
			this.bllStudentScore.Add(this.modelStudentScore);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x0000B080 File Offset: 0x00009280
		private void Add_ChemistryScore()
		{
			this.modelStudentScore.Score = new decimal?(Convert.ToDecimal(this.txtChemistry.Text));
			this.modelStudentScore.SubjectCode = "5";
			this.bllStudentScore.Add(this.modelStudentScore);
		}

		// Token: 0x0600007F RID: 127 RVA: 0x0000B0D4 File Offset: 0x000092D4
		private void Add_OthersScore()
		{
			this.modelStudentScore.Score = new decimal?(Convert.ToDecimal(this.txtOthers.Text));
			this.modelStudentScore.SubjectCode = "99";
			this.bllStudentScore.Add(this.modelStudentScore);
		}

		// Token: 0x06000080 RID: 128 RVA: 0x0000B126 File Offset: 0x00009326
		protected void btnSave_Click(object sender, EventArgs e)
		{
			this.Edit();
		}

		// Token: 0x0400006D RID: 109
		private new Guid ID = Guid.Empty;

		// Token: 0x0400006E RID: 110
		public new Guid StudentId = Guid.Empty;

		// Token: 0x0400006F RID: 111
		public string status = string.Empty;

		// Token: 0x04000070 RID: 112
		private Guid RegistrationId = Guid.Empty;

		// Token: 0x04000071 RID: 113
		public int Number = 0;

		// Token: 0x04000072 RID: 114
		private XSBD.BLL.BD_StudentInfo bll_BD_StudentInfo = new XSBD.BLL.BD_StudentInfo();

		// Token: 0x04000073 RID: 115
		private XSBD.Model.BD_StudentInfo model_BD_StudentInfo = new XSBD.Model.BD_StudentInfo();

		// Token: 0x04000074 RID: 116
		private XSBD.BLL.BD_FamilyInfos bllFamilyInfos = new XSBD.BLL.BD_FamilyInfos();

		// Token: 0x04000075 RID: 117
		private XSBD.Model.BD_FamilyInfos modelFamilyInfos = new XSBD.Model.BD_FamilyInfos();

		// Token: 0x04000076 RID: 118
		private XSBD.BLL.BD_StudentScore bllStudentScore = new XSBD.BLL.BD_StudentScore();

		// Token: 0x04000077 RID: 119
		private XSBD.Model.BD_StudentScore modelStudentScore = new XSBD.Model.BD_StudentScore();

		// Token: 0x04000078 RID: 120
		private XSBD.Model.BD_SpecialSize modelSpecialSize = new XSBD.Model.BD_SpecialSize();

		// Token: 0x04000079 RID: 121
		private XSBD.BLL.BD_SpecialSize bllSpecialSize = new XSBD.BLL.BD_SpecialSize();

		// Token: 0x0400007A RID: 122
		private XSBD.BLL.BD_SizeDict bllSizeDict = new XSBD.BLL.BD_SizeDict();

		// Token: 0x0400007B RID: 123
		protected HtmlForm form1;

		// Token: 0x0400007C RID: 124
		protected HtmlGenericControl container;

		// Token: 0x0400007D RID: 125
		protected TextBox txtRegisterNo;

		// Token: 0x0400007E RID: 126
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x0400007F RID: 127
		protected TextBox txtStudentName;

		// Token: 0x04000080 RID: 128
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x04000081 RID: 129
		protected RadioButtonList rbSex;

		// Token: 0x04000082 RID: 130
		protected TextBox txtEnrollWay;

		// Token: 0x04000083 RID: 131
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x04000084 RID: 132
		protected TextBox txtTelPhone;

		// Token: 0x04000085 RID: 133
		protected TextBox txtGraduateSchool;

		// Token: 0x04000086 RID: 134
		protected RequiredFieldValidator RequiredFieldValidator6;

		// Token: 0x04000087 RID: 135
		protected TextBox txtCastResult;

		// Token: 0x04000088 RID: 136
		protected TextBox txtAdmissionTicket;

		// Token: 0x04000089 RID: 137
		protected RequiredFieldValidator RequiredFieldValidator8;

		// Token: 0x0400008A RID: 138
		protected TextBox txtIdCardNo;

		// Token: 0x0400008B RID: 139
		protected TextBox txtStudentCode;

		// Token: 0x0400008C RID: 140
		protected RequiredFieldValidator RequiredFieldValidator10;

		// Token: 0x0400008D RID: 141
		protected Button btnSubmit;

		// Token: 0x0400008E RID: 142
		protected HtmlInputHidden inrwid;

		// Token: 0x0400008F RID: 143
		protected HtmlInputHidden trueorflase;

		// Token: 0x04000090 RID: 144
		protected Panel pnltable;

		// Token: 0x04000091 RID: 145
		protected TextBox txtStuName;

		// Token: 0x04000092 RID: 146
		protected RadioButton rbnMan;

		// Token: 0x04000093 RID: 147
		protected RadioButton rbnWoMan;

		// Token: 0x04000094 RID: 148
		protected TextBox txtBirthday;

		// Token: 0x04000095 RID: 149
		protected Image person;

		// Token: 0x04000096 RID: 150
		protected HtmlInputFile uploadify;

		// Token: 0x04000097 RID: 151
		protected HiddenField hidUploadFile;

		// Token: 0x04000098 RID: 152
		protected DropDownList ddlPolitics;

		// Token: 0x04000099 RID: 153
		protected DropDownList ddlClassId;

		// Token: 0x0400009A RID: 154
		protected TextBox txtCardNo;

		// Token: 0x0400009B RID: 155
		protected TextBox txtClassNo;

		// Token: 0x0400009C RID: 156
		protected TextBox txtSchoolNo;

		// Token: 0x0400009D RID: 157
		protected TextBox txtGradeName;

		// Token: 0x0400009E RID: 158
		protected HiddenField hidColumnId;

		// Token: 0x0400009F RID: 159
		protected DropDownList ddlNation;

		// Token: 0x040000A0 RID: 160
		protected TextBox txtStuCode;

		// Token: 0x040000A1 RID: 161
		protected TextBox txtToSchoolYear;

		// Token: 0x040000A2 RID: 162
		protected HiddenField hidRegistrationName;

		// Token: 0x040000A3 RID: 163
		protected TextBox txtHomeAddress;

		// Token: 0x040000A4 RID: 164
		protected TextBox txtPhone;

		// Token: 0x040000A5 RID: 165
		protected RadioButtonList rbtnzs;

		// Token: 0x040000A6 RID: 166
		protected TextBox txtSchool;

		// Token: 0x040000A7 RID: 167
		protected TextBox txtHeadTeacher;

		// Token: 0x040000A8 RID: 168
		protected TextBox txtApplyNo;

		// Token: 0x040000A9 RID: 169
		protected DropDownList ddlqz;

		// Token: 0x040000AA RID: 170
		protected TextBox txtqz;

		// Token: 0x040000AB RID: 171
		protected DropDownList ddlxz;

		// Token: 0x040000AC RID: 172
		protected TextBox txtxz;

		// Token: 0x040000AD RID: 173
		protected TextBox txtsg;

		// Token: 0x040000AE RID: 174
		protected TextBox txtyw;

		// Token: 0x040000AF RID: 175
		protected TextBox txtPersonalDetailr;

		// Token: 0x040000B0 RID: 176
		protected TextBox txtSpecialty;

		// Token: 0x040000B1 RID: 177
		protected HtmlGenericControl ajax_add;

		// Token: 0x040000B2 RID: 178
		protected DropDownList ddlRelationCode1;

		// Token: 0x040000B3 RID: 179
		protected TextBox txtFamilyName1;

		// Token: 0x040000B4 RID: 180
		protected TextBox txtWorkUnit1;

		// Token: 0x040000B5 RID: 181
		protected TextBox txtDuty1;

		// Token: 0x040000B6 RID: 182
		protected TextBox txtTel1;

		// Token: 0x040000B7 RID: 183
		protected TextBox txtChina;

		// Token: 0x040000B8 RID: 184
		protected TextBox txtMath;

		// Token: 0x040000B9 RID: 185
		protected TextBox txtEnglish;

		// Token: 0x040000BA RID: 186
		protected TextBox txtPhysics;

		// Token: 0x040000BB RID: 187
		protected TextBox txtChemistry;

		// Token: 0x040000BC RID: 188
		protected TextBox txtOthers;

		// Token: 0x040000BD RID: 189
		protected TextBox txtAllSorces;

		// Token: 0x040000BE RID: 190
		protected HtmlTableRow Search;

		// Token: 0x040000BF RID: 191
		protected Button btnSave;
	}
}
