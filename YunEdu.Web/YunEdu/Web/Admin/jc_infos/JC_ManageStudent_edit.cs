using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Security;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200015A RID: 346
	public class JC_ManageStudent_edit : AdminCommonJC
	{
		// Token: 0x060009B3 RID: 2483 RVA: 0x000D1770 File Offset: 0x000CF970
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request["type"]))
			{
				string type = base.Request["type"];
				this.GetAreaCode(type, base.Request["areaCode"]);
				return;
			}
			this._selectType = base.Request.QueryString["selectType"];
			this._id = base.Request.QueryString["selectId"];
			this._menuId = base.Request.QueryString["MenuId"];
			this._schoolId = base.Request.QueryString["schoolId"];
			this._gradeId = base.Request.QueryString["GradeId"];
			this._classId = base.Request.QueryString["ClassId"];
			this._action = base.Request.QueryString["action"];
			this._areaCode = base.Request.QueryString["areaCode"];
			this._purl = base.Request.QueryString["purl"];
			if (base.IsPostBack)
			{
				this.BindDropDownData();
				return;
			}
			this.GetDicts();
			this.hidSchoolId.Value = this._schoolId;
			if (!string.IsNullOrEmpty(this._schoolId))
			{
				YunEdu.Model.BM_Areas model = this.bllArea.GetModel(int.Parse(this._schoolId));
				this._schoolAreaCode = model.AreaId;
				this._schoolPath = model.ColumnPath;
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				string text = base.Request.QueryString["id"];
				this.hidStudentId.Value = text;
				this.palNext.Visible = false;
				this.ShowInfo(text);
			}
			if (!base.RoleLevel.Contains(7.ToString()))
			{
				this.btnSave.Visible = false;
				return;
			}
			this.btnSubmit.Visible = false;
			this.btnCancel.Visible = false;
		}

		// Token: 0x060009B4 RID: 2484 RVA: 0x000D19A1 File Offset: 0x000CFBA1
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x060009B5 RID: 2485 RVA: 0x000D19AC File Offset: 0x000CFBAC
		private void ShowInfo(string id)
		{
			this.modelStudent = this.bllStudent.GetModel(new Guid(id));
			if (this.modelStudent != null)
			{
				this.txtStudentName.Text = this.modelStudent.StudentName;
				this.hidStudentCode.Value = this.modelStudent.StudentCode;
				this.ddlCardTypeCode.SelectedValue = this.modelStudent.CardTypeCode;
				this.rbtnSex.SelectedValue = this.modelStudent.Sex;
				this.txtIdCardNo.Text = this.modelStudent.IdCardNo;
				if (this.modelStudent.BirthDay != null)
				{
					this.txtBirthDay.Text = this.modelStudent.BirthDay.Value.ToString("yyyy-MM-dd");
				}
				this.ddlGATQW.SelectedValue = this.modelStudent.GATQW;
				if (!string.IsNullOrEmpty(this.modelStudent.AreaCode))
				{
					int num = 0;
					if (this.modelStudent.AreaCode.Length >= 6 && int.TryParse(this.modelStudent.AreaCode, out num))
					{
						this.ddlProvince.SelectedValue = this.modelStudent.AreaCode.Substring(0, 2);
						this.ddlCity.SelectedValue = this.modelStudent.AreaCode.Substring(0, 4);
						this.ddlCountry.SelectedValue = this.modelStudent.AreaCode;
						this.hidProvince.Value = this.modelStudent.AreaCode.Substring(0, 2);
						this.hidCity.Value = this.modelStudent.AreaCode.Substring(0, 4);
						this.hidCountry.Value = this.modelStudent.AreaCode;
					}
				}
				else
				{
					GetRecordByPageOrder.BindDropDownList(this.ddlCity, null, 50, "请选择", "");
					GetRecordByPageOrder.BindDropDownList(this.ddlCountry, null, 50, "请选择", "");
				}
				this.ddlPoliticsCode.SelectedValue = this.modelStudent.PoliticsCode;
				this.txtNative.Text = this.modelStudent.Native;
				this.ddlHealthStatusCode.SelectedValue = this.modelStudent.HealthStatusCode;
				this.ddlNationCode.SelectedValue = this.modelStudent.NationCode;
				this.ddlBloodTypeCode.SelectedValue = this.modelStudent.BloodTypeCode;
				this.ddlNationalityCode.SelectedValue = this.modelStudent.NationalityCode;
				this.txtPhotoPath.Value = this.modelStudent.Photo;
				this.txtNamePY.Text = this.modelStudent.NamePY;
				this.txtRegisteredPlace.Text = this.modelStudent.RegisteredPlace;
				this.txtUsedName.Text = this.modelStudent.UsedName;
				this.rbtnRegisteredTypeCode.SelectedValue = this.modelStudent.RegisteredTypeCode;
				this.txtIdCardIndate.Text = this.modelStudent.IdCardIndate;
				this.txtSpecialty.Text = this.modelStudent.Specialty;
				this.txtStuAssistNo.Text = this.modelStudent.StuAssistNo;
				if (this.modelStudent.ToSchoolYear != null)
				{
					this.txtToSchoolYear.Text = this.modelStudent.ToSchoolYear.Value.ToString("yyyy-MM-dd");
				}
				this.txtStuInClassNo.Text = this.modelStudent.StuInClassNo;
				this.ddlToSchoolCode.SelectedValue = this.modelStudent.ToSchoolCode;
				this._gradeId = this.modelStudent.GradeID.ToString();
				this.ddlGradeCode.SelectedValue = this.modelStudent.GradeID.ToString();
				this.rbtnAttendSchoolCode.SelectedValue = this.modelStudent.AttendSchoolCode;
				this._classId = this.modelStudent.ClassID.ToString();
				this.ddlClassCode.SelectedValue = this.modelStudent.ClassID.ToString();
				this.ddlStudentSourceCode.SelectedValue = this.modelStudent.StudentSourceCode;
				this.txtCurrentAddress.Text = this.modelStudent.CurrentAddress;
				this.txtPostalCode.Text = this.modelStudent.PostalCode;
				this.txtCommunicateAddress.Text = this.modelStudent.CommunicateAddress;
				this.txtEmail.Text = this.modelStudent.Email;
				this.txtHomeAddress.Text = this.modelStudent.HomeAddress;
				this.txtHomePage.Text = this.modelStudent.HomePage;
				this.txtTelPhone.Text = this.modelStudent.TelPhone;
				this.rbtnIsOnlyChild.SelectedValue = this.modelStudent.IsOnlyChild.ToString().ToLower();
				this.ddlWithClassCode.SelectedValue = this.modelStudent.WithClassCode;
				this.rbtnIsPreschoolEdu.SelectedValue = this.modelStudent.IsPreschoolEdu.ToString().ToLower();
				this.ddlDisabilityTypeCode.SelectedValue = this.modelStudent.DisabilityTypeCode;
				this.ddlIsLeftChildrenCode.SelectedValue = this.modelStudent.IsLeftChildrenCode;
				this.rbtnIsGovBuyDegree.SelectedValue = this.modelStudent.IsGovBuyDegree.ToString().ToLower();
				this.rbtIsAccompanyingChildren.SelectedValue = this.modelStudent.IsAccompanyingChildren.ToString().ToLower();
				this.rbtnIsApplySupport.SelectedValue = this.modelStudent.IsApplySupport.ToString().ToLower();
				this.rbtnIsOrphan.SelectedValue = this.modelStudent.IsOrphan.ToString().ToLower();
				this.rbtnIsHaveSubsidy.SelectedValue = this.modelStudent.IsHaveSubsidy.ToString().ToLower();
				this.rbtnIsMartyr.SelectedValue = this.modelStudent.IsMartyr.ToString().ToLower();
				this.txtSchoolDistance.Text = this.modelStudent.SchoolDistance;
				this.rbtnIsBySchoolBus.SelectedValue = this.modelStudent.IsBySchoolBus.ToString().ToLower();
				this.ddlTrafficModesCode.SelectedValue = this.modelStudent.TrafficModesCode;
			}
		}

		// Token: 0x060009B6 RID: 2486 RVA: 0x000D205C File Offset: 0x000D025C
		private void GetAreaCode(string type, string id)
		{
			string text = "DictTypeId=50 and ";
			if (type == "city")
			{
				text += "LEN(DictValue)=4 ";
			}
			else if (type == "country")
			{
				text += "LEN(DictValue)=6 ";
			}
			text = text + "and DictValue like '" + id + "%'";
			base.Response.Clear();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[");
			if (!string.IsNullOrEmpty(id))
			{
				DataTable dataTable = this.bllDict.GetList(text).Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append("{");
					stringBuilder.Append(string.Concat(new object[]
					{
						"\"DictValue\":\"",
						dataRow[3],
						"\",\"DictText\":\"",
						dataRow[2],
						"\""
					}));
					stringBuilder.Append("},");
				}
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
			}
			stringBuilder.Append("]");
			base.Response.Write(stringBuilder.ToString());
			base.Response.End();
		}

		// Token: 0x060009B7 RID: 2487 RVA: 0x000D21D8 File Offset: 0x000D03D8
		private void BindDropDownData()
		{
			DataTable dt = null;
			if (!string.IsNullOrEmpty(this.hidProvince.Value))
			{
				this.ddlProvince.SelectedValue = this.hidProvince.Value;
			}
			if (!string.IsNullOrEmpty(this.hidCity.Value))
			{
				dt = this.bllDict.GetList("DictTypeId=50").Tables[0];
			}
			if (!string.IsNullOrEmpty(this.hidCity.Value))
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlCity, dt, "DictTypeId=50 and LEN(DictValue)=4", "DictText", "DictValue", "请选择", "");
				this.ddlCity.SelectedValue = this.hidCity.Value;
			}
			if (!string.IsNullOrEmpty(this.hidCountry.Value))
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlCountry, dt, "DictTypeId=50 and LEN(DictValue)=6", "DictText", "DictValue", "请选择", "");
				this.ddlCountry.SelectedValue = this.hidCountry.Value;
			}
			if (!string.IsNullOrEmpty(this.hidClassId.Value))
			{
				YunEdu.Model.JC_ClassInfos model = this.bllClass.GetModel(new Guid(this.hidClassId.Value));
				dt = this.bllClass.GetList(string.Format("GradeId='{0}'", model.GradeId), "*", "OrderId").Tables[0];
				GetRecordByPageOrder.BindDropDownList(this.ddlClassCode, dt, "", "ClassName", "ID", "请选择", "");
				this.ddlClassCode.SelectedValue = this.hidClassId.Value;
			}
		}

		// Token: 0x060009B8 RID: 2488 RVA: 0x000D237C File Offset: 0x000D057C
		private void GetDicts()
		{
			DataTable dt = this.bllDict.GetAllList().Tables[0];
			GetRecordByPageOrder.BindDropDownList(this.ddlCardTypeCode, dt, 31, "请选择", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlGATQW, dt, 49, "请选择", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlPoliticsCode, dt, 33, "请选择", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlHealthStatusCode, dt, 35, "请选择", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlNationCode, dt, 29, "请选择", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlBloodTypeCode, dt, 36, "请选择", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlNationalityCode, dt, 45, "请选择", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlToSchoolCode, dt, 42, "请选择", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlStudentSourceCode, dt, 43, "请选择", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlWithClassCode, dt, 19, "请选择", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlDisabilityTypeCode, dt, 21, "请选择", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlIsLeftChildrenCode, dt, 44, "请选择", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlTrafficModesCode, dt, 24, "请选择", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlProvince, dt, "DictTypeId=50 and LEN(DictValue)=2", "DictText", "DictValue", "请选择", "");
			if (this._action == CodeTable.ActionType.Edit.ToString())
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlCity, dt, "DictTypeId=50 and LEN(DictValue)=4", "DictText", "DictValue", "请选择", "");
				GetRecordByPageOrder.BindDropDownList(this.ddlCountry, dt, "DictTypeId=50 and LEN(DictValue)=6", "DictText", "DictValue", "请选择", "");
			}
			if (!string.IsNullOrEmpty(this._schoolId))
			{
				DataTable dataTable = this.bllGrade.GetGradeBySchoolId(this._schoolId).Tables[0];
				if (dataTable == null || dataTable.Rows.Count == 0)
				{
					return;
				}
				this.ddlGradeCode.DataSource = dataTable;
				this.ddlGradeCode.DataTextField = "GradeName";
				this.ddlGradeCode.DataValueField = "ID";
				this.ddlGradeCode.DataBind();
				this.ddlGradeCode.Items.Insert(0, new ListItem("==请选择年级==", ""));
				if (!string.IsNullOrEmpty(this._gradeId))
				{
					this.ddlGradeCode.SelectedValue = this._gradeId;
					dataTable = this.bllClass.GetList("GradeId='" + this._gradeId + "'", "*", "OrderId").Tables[0];
					if (dataTable == null || dataTable.Rows.Count == 0)
					{
						return;
					}
					this.ddlClassCode.DataSource = dataTable;
					this.ddlClassCode.DataTextField = "ClassName";
					this.ddlClassCode.DataValueField = "ID";
					this.ddlClassCode.DataBind();
					this.ddlClassCode.Items.Insert(0, new ListItem("==请选择班级==", ""));
					if (!string.IsNullOrEmpty(this._classId))
					{
						this.ddlClassCode.SelectedValue = this._classId;
						this.hidClassId.Value = this._classId;
					}
				}
			}
		}

		// Token: 0x060009B9 RID: 2489 RVA: 0x000D26E4 File Offset: 0x000D08E4
		private void Save()
		{
			if (this._action == CodeTable.ActionType.Add.ToString() && this.bllStudent.GetRecordCount(string.Format("IdCardNo='{0}'", this.txtIdCardNo.Text.Trim())) > 0)
			{
				MessageBox.Show(this, "该学生已经注册学籍!");
				return;
			}
			YunEdu.Model.BM_Areas model = this.bllArea.GetModel(Convert.ToInt32(this.hidSchoolId.Value));
			string text = this.txtStudentName.Text;
			string selectedValue = this.ddlCardTypeCode.SelectedValue;
			string selectedValue2 = this.rbtnSex.SelectedValue;
			string text2 = this.txtIdCardNo.Text;
			DateTime value = DateTime.Parse(this.txtBirthDay.Text);
			string selectedValue3 = this.ddlGATQW.SelectedValue;
			string value2 = this.hidCountry.Value;
			string selectedValue4 = this.ddlPoliticsCode.SelectedValue;
			string native = this.txtNative.Text.Trim();
			string selectedValue5 = this.ddlHealthStatusCode.SelectedValue;
			string selectedValue6 = this.ddlNationCode.SelectedValue;
			string selectedValue7 = this.ddlBloodTypeCode.SelectedValue;
			string selectedValue8 = this.ddlNationalityCode.SelectedValue;
			string text3 = this.txtNamePY.Text;
			string text4 = this.txtRegisteredPlace.Text;
			string text5 = this.txtUsedName.Text;
			string selectedValue9 = this.rbtnRegisteredTypeCode.SelectedValue;
			string text6 = this.txtIdCardIndate.Text;
			string text7 = this.txtSpecialty.Text;
			string text8 = this.txtStuAssistNo.Text;
			DateTime value3 = DateTime.Parse(this.txtToSchoolYear.Text);
			string text9 = this.txtStuInClassNo.Text;
			string selectedValue10 = this.ddlToSchoolCode.SelectedValue;
			Guid empty = Guid.Empty;
			if (!string.IsNullOrEmpty(this.ddlGradeCode.SelectedValue) && this.ddlGradeCode.SelectedValue != "0")
			{
				empty = new Guid(this.ddlGradeCode.SelectedValue);
			}
			string selectedValue11 = this.rbtnAttendSchoolCode.SelectedValue;
			Guid empty2 = Guid.Empty;
			if (!string.IsNullOrEmpty(this.hidClassId.Value) && this.hidClassId.Value != "0")
			{
				empty2 = new Guid(this.hidClassId.Value);
			}
			string selectedValue12 = this.ddlStudentSourceCode.SelectedValue;
			string text10 = this.txtCurrentAddress.Text;
			string text11 = this.txtPostalCode.Text;
			string text12 = this.txtCommunicateAddress.Text;
			string text13 = this.txtEmail.Text;
			string text14 = this.txtHomeAddress.Text;
			string text15 = this.txtHomePage.Text;
			string text16 = this.txtTelPhone.Text;
			bool isOnlyChild = this.rbtnIsOnlyChild.SelectedValue == "true";
			string selectedValue13 = this.ddlWithClassCode.SelectedValue;
			bool isPreschoolEdu = this.rbtnIsPreschoolEdu.SelectedValue == "true";
			string selectedValue14 = this.ddlDisabilityTypeCode.SelectedValue;
			string selectedValue15 = this.ddlIsLeftChildrenCode.SelectedValue;
			bool isGovBuyDegree = this.rbtnIsGovBuyDegree.SelectedValue == "true";
			bool isAccompanyingChildren = this.rbtIsAccompanyingChildren.SelectedValue == "true";
			bool isApplySupport = this.rbtnIsApplySupport.SelectedValue == "true";
			bool isOrphan = this.rbtnIsOrphan.SelectedValue == "true";
			bool isHaveSubsidy = this.rbtnIsHaveSubsidy.SelectedValue == "true";
			bool isMartyr = this.rbtnIsMartyr.SelectedValue == "true";
			string text17 = this.txtSchoolDistance.Text;
			bool isBySchoolBus = this.rbtnIsBySchoolBus.SelectedValue == "true";
			string selectedValue16 = this.ddlTrafficModesCode.SelectedValue;
			string text18 = string.Empty;
			if (this._action == CodeTable.ActionType.Edit.ToString())
			{
				text18 = this.hidStudentCode.Value;
			}
			else if (this.ddlCardTypeCode.SelectedValue == "1")
			{
				text18 = "G" + this.txtIdCardNo.Text.Trim();
			}
			else
			{
				if (string.IsNullOrEmpty(this._areaCode))
				{
					MessageBox.Show(this, "学校所在地行政区划代码为空，保存失败！");
					return;
				}
				text18 = "J" + this._areaCode + this.txtBirthDay.Text.Replace("-", "");
				int recordCount = this.bllStudent.GetRecordCount("StudentCode like '" + text18 + "%'");
				string text19 = (recordCount + 1).ToString();
				switch (text19.Length)
				{
				case 1:
					text19 = "00" + text19;
					break;
				case 2:
					text19 = "0" + text19;
					break;
				}
				text18 = text18 + text19 + new Random().Next(0, 9);
			}
			this.modelGrade = this.bllGrade.GetModel(empty);
			string schoolYear = base.ModelTermInfos(model.ColumnID.ToString()).SchoolYear;
			string userName = this.bllStudent.GetUserName(model.ColumnID.ToString(), this.modelGrade.EnterSchoolYear.ToString());
			string text20 = this.txtPhotoPath.Value;
			if (this._action == CodeTable.ActionType.Edit.ToString())
			{
				this.modelStudent = this.bllStudent.GetModel(new Guid(this.hidStudentId.Value));
				if (!this.txtPhotoPath.Value.Equals(this.modelStudent.Photo) && !string.IsNullOrEmpty(text20))
				{
					string text21 = text20.Substring(text20.LastIndexOf("."));
					if (JC_ManageStudent_edit.UploadMoveFile(base.Server.MapPath("/"), text20, "/avatl/" + model.ColumnPath.Replace('|', '/') + "/", userName + text21))
					{
						text20 = string.Concat(new string[]
						{
							"/avatl/",
							model.ColumnPath.Replace('|', '/'),
							"/",
							userName,
							text21
						});
					}
				}
			}
			else if (!string.IsNullOrEmpty(text20))
			{
				string text22 = text20.Substring(text20.LastIndexOf("."));
				if (JC_ManageStudent_edit.UploadMoveFile(base.Server.MapPath("/"), text20, "/avatl/" + model.ColumnPath.Replace('|', '/') + "/", userName + text22))
				{
					text20 = string.Concat(new string[]
					{
						"/avatl/",
						model.ColumnPath.Replace('|', '/'),
						"/",
						userName,
						text22
					});
				}
			}
			this.modelStudent.StudentCode = text18;
			this.modelStudent.ColumnId = new int?(model.ColumnID);
			this.modelStudent.ColumnPath = model.ColumnPath;
			this.modelStudent.StudentName = text;
			this.modelStudent.Sex = selectedValue2;
			this.modelStudent.BirthDay = new DateTime?(value);
			this.modelStudent.AreaCode = value2;
			this.modelStudent.Native = native;
			this.modelStudent.NationCode = selectedValue6;
			this.modelStudent.NationalityCode = selectedValue8;
			this.modelStudent.CardTypeCode = selectedValue;
			this.modelStudent.IdCardNo = text2;
			this.modelStudent.GATQW = selectedValue3;
			this.modelStudent.PoliticsCode = selectedValue4;
			this.modelStudent.HealthStatusCode = selectedValue5;
			this.modelStudent.BloodTypeCode = selectedValue7;
			this.modelStudent.Photo = text20;
			this.modelStudent.NamePY = text3;
			this.modelStudent.UsedName = text5;
			this.modelStudent.IdCardIndate = text6;
			this.modelStudent.RegisteredPlace = text4;
			this.modelStudent.RegisteredTypeCode = selectedValue9;
			this.modelStudent.Specialty = text7;
			this.modelStudent.StuAssistNo = text8;
			this.modelStudent.StuInClassNo = text9;
			if (!(this.modelStudent.GradeID != empty))
			{
				this.modelStudent.ClassID != empty2;
			}
			this.modelStudent.GradeID = empty;
			this.modelStudent.ClassID = empty2;
			this.modelStudent.ToSchoolYear = new DateTime?(value3);
			this.modelStudent.ToSchoolCode = selectedValue10;
			this.modelStudent.AttendSchoolCode = selectedValue11;
			this.modelStudent.StudentSourceCode = selectedValue12;
			this.modelStudent.CurrentAddress = text10;
			this.modelStudent.CommunicateAddress = text12;
			this.modelStudent.HomeAddress = text14;
			this.modelStudent.TelPhone = text16;
			this.modelStudent.PostalCode = text11;
			this.modelStudent.Email = text13;
			this.modelStudent.HomePage = text15;
			this.modelStudent.IsOnlyChild = isOnlyChild;
			this.modelStudent.IsPreschoolEdu = isPreschoolEdu;
			this.modelStudent.IsLeftChildrenCode = selectedValue15;
			this.modelStudent.IsAccompanyingChildren = isAccompanyingChildren;
			this.modelStudent.IsOrphan = isOrphan;
			this.modelStudent.IsMartyr = isMartyr;
			this.modelStudent.WithClassCode = selectedValue13;
			this.modelStudent.DisabilityTypeCode = selectedValue14;
			this.modelStudent.IsGovBuyDegree = isGovBuyDegree;
			this.modelStudent.IsApplySupport = isApplySupport;
			this.modelStudent.IsHaveSubsidy = isHaveSubsidy;
			this.modelStudent.SchoolDistance = text17;
			this.modelStudent.TrafficModesCode = selectedValue16;
			this.modelStudent.IsBySchoolBus = isBySchoolBus;
			this.modelStudent.IsGraduation = false;
			this.modelStudent.GraduationDesc = "";
			this.modelStudent.CreateUserId = new Guid(base.UserId);
			this.modelStudent.CreateDate = new DateTime?(DateTime.Now);
			bool flag = true;
			if (this._action == CodeTable.ActionType.Add.ToString())
			{
				Random random = new Random();
				string text23 = random.Next(111111, 999999).ToString();
				MembershipUser membershipUser = Membership.CreateUser(userName, text23);
				if (membershipUser != null)
				{
					YunEdu.BLL.aspnet_UsersInRoles aspnet_UsersInRoles = new YunEdu.BLL.aspnet_UsersInRoles();
					YunEdu.BLL.aspnet_Roles aspnet_Roles = new YunEdu.BLL.aspnet_Roles();
					YunEdu.Model.aspnet_Roles model2 = aspnet_Roles.GetModel(AdminCommonJC.ApplicationId, "Students", model.ColumnID);
					aspnet_UsersInRoles.Add(new YunEdu.Model.aspnet_UsersInRoles
					{
						RoleId = model2.RoleId,
						UserId = new Guid(membershipUser.ProviderUserKey.ToString()),
						ColumnID = model.ColumnID,
						ColumnDepth = model2.ColumnDepth,
						ColumnPath = model2.ColumnPath
					});
					this.modelStudent.ID = new Guid(membershipUser.ProviderUserKey.ToString());
					flag = this.bllStudent.Add(this.modelStudent);
					YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
					YunEdu.Model.aspnet_Membership model3 = aspnet_Membership.GetModel(new Guid(membershipUser.ProviderUserKey.ToString()));
					model3.ColumnID = this.modelStudent.ColumnId.Value;
					model3.ColumnPath = this.modelStudent.ColumnPath;
					model3.DPassword = DESEncrypt.Encrypt(text23, "t@oZh1#888~");
					model3.CName = this.modelStudent.StudentName;
					model3.IDCardNo = this.modelStudent.IdCardNo;
					model3.Email = this.modelStudent.Email;
					model3.StudentCode = this.modelStudent.StudentCode;
					aspnet_Membership.Update(model3);
					YunEdu.BLL.JC_SchoolConfig jc_SchoolConfig = new YunEdu.BLL.JC_SchoolConfig();
					YunEdu.Model.JC_SchoolConfig model4 = jc_SchoolConfig.GetModel(model.ColumnID.ToString(), this.modelGrade.EnterSchoolYear.ToString());
					if (model4 == null)
					{
						jc_SchoolConfig.Add(new YunEdu.Model.JC_SchoolConfig
						{
							ColumnID = model.ColumnID.ToString(),
							EnterSchoolYear = this.modelGrade.EnterSchoolYear.ToString(),
							MaxStudentNum = new int?(1)
						});
					}
					else
					{
						if (model4.MaxStudentNum == null)
						{
							model4.MaxStudentNum = new int?(1);
						}
						else
						{
							model4.MaxStudentNum = new int?(model4.MaxStudentNum.Value + 1);
						}
						jc_SchoolConfig.Update(model4);
					}
				}
			}
			else if (this._action == CodeTable.ActionType.Edit.ToString())
			{
				flag = this.bllStudent.Update(this.modelStudent);
				if (flag)
				{
					YunEdu.BLL.aspnet_Membership aspnet_Membership2 = new YunEdu.BLL.aspnet_Membership();
					YunEdu.Model.aspnet_Membership model5 = aspnet_Membership2.GetModel(this.modelStudent.ID);
					model5.CName = this.modelStudent.StudentName;
					model5.IDCardNo = this.modelStudent.IdCardNo;
					model5.Email = this.modelStudent.Email;
					model5.Photo = text20;
					model5.StudentCode = this.modelStudent.StudentCode;
					aspnet_Membership2.Update(model5);
				}
			}
			if (!flag)
			{
				MessageBox.Show(this, "保存失败！");
				return;
			}
			MessageBox.Show(this, "保存成功！");
			if (this._action == CodeTable.ActionType.Add.ToString() && this.cbNext.Checked)
			{
				base.ClientScript.RegisterStartupScript(base.GetType(), "relead01", "<script language=JavaScript>ReloadPage('" + base.Request.Url.AbsoluteUri + "');</script>");
				return;
			}
			this.txtPhotoPath.Value = this.modelStudent.Photo;
		}

		// Token: 0x060009BA RID: 2490 RVA: 0x000D34C3 File Offset: 0x000D16C3
		protected void btnSave_Click(object sender, EventArgs e)
		{
			this.Save();
		}

		// Token: 0x060009BB RID: 2491 RVA: 0x000D34CB File Offset: 0x000D16CB
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			this.Save();
		}

		// Token: 0x060009BC RID: 2492 RVA: 0x000D34D4 File Offset: 0x000D16D4
		protected void btnCancel_Click(object sender, EventArgs e)
		{
			base.Response.Redirect(string.Concat(new string[]
			{
				"/admin/jc_infos/JC_ManageStudent_list_main.aspx?purl=",
				this._purl,
				"&MenuId=",
				this._menuId,
				"&schoolId=",
				this._schoolId,
				"&gradeId=",
				this._gradeId,
				"&classId=",
				this._classId,
				"&selectType=",
				this._selectType,
				"&selectId=",
				this._id
			}));
		}

		// Token: 0x060009BD RID: 2493 RVA: 0x000D3578 File Offset: 0x000D1778
		public static bool UploadMoveFile(string RootPath, string SourcePath, string DesFilePath, string FileName)
		{
			bool result;
			try
			{
				if (File.Exists(RootPath + DesFilePath))
				{
					File.Delete(RootPath + DesFilePath);
				}
				if (File.Exists(RootPath + SourcePath))
				{
					if (!Directory.Exists(RootPath + DesFilePath))
					{
						Directory.CreateDirectory(RootPath + DesFilePath);
					}
					File.Move(RootPath + SourcePath, RootPath + DesFilePath + FileName);
					result = true;
				}
				else
				{
					result = false;
				}
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x040012CA RID: 4810
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x040012CB RID: 4811
		private YunEdu.BLL.Site_Dictionary bllDict = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x040012CC RID: 4812
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x040012CD RID: 4813
		private YunEdu.Model.JC_StudentInfos modelStudent = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x040012CE RID: 4814
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040012CF RID: 4815
		private YunEdu.BLL.JC_SchoolInfos bllSchool = new YunEdu.BLL.JC_SchoolInfos();

		// Token: 0x040012D0 RID: 4816
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x040012D1 RID: 4817
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040012D2 RID: 4818
		private YunEdu.Model.JC_GradeInfos modelGrade = new YunEdu.Model.JC_GradeInfos();

		// Token: 0x040012D3 RID: 4819
		private YunEdu.BLL.aspnet_UsersInRoles bllUserRole = new YunEdu.BLL.aspnet_UsersInRoles();

		// Token: 0x040012D4 RID: 4820
		private string _action = "Add";

		// Token: 0x040012D5 RID: 4821
		public string _menuId = string.Empty;

		// Token: 0x040012D6 RID: 4822
		public string _schoolId = string.Empty;

		// Token: 0x040012D7 RID: 4823
		public string _gradeId = string.Empty;

		// Token: 0x040012D8 RID: 4824
		public string _classId = string.Empty;

		// Token: 0x040012D9 RID: 4825
		public string _areaCode = string.Empty;

		// Token: 0x040012DA RID: 4826
		public string _schoolAreaCode = string.Empty;

		// Token: 0x040012DB RID: 4827
		public string _schoolPath = string.Empty;

		// Token: 0x040012DC RID: 4828
		public string _selectType = string.Empty;

		// Token: 0x040012DD RID: 4829
		public string _id = string.Empty;

		// Token: 0x040012DE RID: 4830
		public string _purl = string.Empty;

		// Token: 0x040012DF RID: 4831
		protected HtmlForm form1;

		// Token: 0x040012E0 RID: 4832
		protected HiddenField hidSchoolId;

		// Token: 0x040012E1 RID: 4833
		protected HiddenField hidClassId;

		// Token: 0x040012E2 RID: 4834
		protected HiddenField hidStudentId;

		// Token: 0x040012E3 RID: 4835
		protected HiddenField hidProvince;

		// Token: 0x040012E4 RID: 4836
		protected HiddenField hidCity;

		// Token: 0x040012E5 RID: 4837
		protected HiddenField hidCountry;

		// Token: 0x040012E6 RID: 4838
		protected HiddenField hidStudentCode;

		// Token: 0x040012E7 RID: 4839
		protected TextBox txtStudentName;

		// Token: 0x040012E8 RID: 4840
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x040012E9 RID: 4841
		protected DropDownList ddlCardTypeCode;

		// Token: 0x040012EA RID: 4842
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x040012EB RID: 4843
		protected RadioButtonList rbtnSex;

		// Token: 0x040012EC RID: 4844
		protected TextBox txtIdCardNo;

		// Token: 0x040012ED RID: 4845
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x040012EE RID: 4846
		protected TextBox txtBirthDay;

		// Token: 0x040012EF RID: 4847
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x040012F0 RID: 4848
		protected DropDownList ddlGATQW;

		// Token: 0x040012F1 RID: 4849
		protected RequiredFieldValidator RequiredFieldValidator5;

		// Token: 0x040012F2 RID: 4850
		protected DropDownList ddlProvince;

		// Token: 0x040012F3 RID: 4851
		protected DropDownList ddlCity;

		// Token: 0x040012F4 RID: 4852
		protected DropDownList ddlCountry;

		// Token: 0x040012F5 RID: 4853
		protected RequiredFieldValidator RequiredFieldValidator21;

		// Token: 0x040012F6 RID: 4854
		protected DropDownList ddlPoliticsCode;

		// Token: 0x040012F7 RID: 4855
		protected TextBox txtNative;

		// Token: 0x040012F8 RID: 4856
		protected RequiredFieldValidator RequiredFieldValidator7;

		// Token: 0x040012F9 RID: 4857
		protected DropDownList ddlHealthStatusCode;

		// Token: 0x040012FA RID: 4858
		protected RequiredFieldValidator RequiredFieldValidator6;

		// Token: 0x040012FB RID: 4859
		protected DropDownList ddlNationCode;

		// Token: 0x040012FC RID: 4860
		protected RequiredFieldValidator RequiredFieldValidator8;

		// Token: 0x040012FD RID: 4861
		protected DropDownList ddlBloodTypeCode;

		// Token: 0x040012FE RID: 4862
		protected DropDownList ddlNationalityCode;

		// Token: 0x040012FF RID: 4863
		protected RequiredFieldValidator RequiredFieldValidator9;

		// Token: 0x04001300 RID: 4864
		protected HiddenField txtPhotoPath;

		// Token: 0x04001301 RID: 4865
		protected TextBox txtNamePY;

		// Token: 0x04001302 RID: 4866
		protected TextBox txtRegisteredPlace;

		// Token: 0x04001303 RID: 4867
		protected RequiredFieldValidator RequiredFieldValidator10;

		// Token: 0x04001304 RID: 4868
		protected TextBox txtUsedName;

		// Token: 0x04001305 RID: 4869
		protected RadioButtonList rbtnRegisteredTypeCode;

		// Token: 0x04001306 RID: 4870
		protected TextBox txtIdCardIndate;

		// Token: 0x04001307 RID: 4871
		protected TextBox txtSpecialty;

		// Token: 0x04001308 RID: 4872
		protected TextBox txtStuAssistNo;

		// Token: 0x04001309 RID: 4873
		protected TextBox txtToSchoolYear;

		// Token: 0x0400130A RID: 4874
		protected RequiredFieldValidator RequiredFieldValidator11;

		// Token: 0x0400130B RID: 4875
		protected TextBox txtStuInClassNo;

		// Token: 0x0400130C RID: 4876
		protected DropDownList ddlToSchoolCode;

		// Token: 0x0400130D RID: 4877
		protected RequiredFieldValidator RequiredFieldValidator12;

		// Token: 0x0400130E RID: 4878
		protected DropDownList ddlGradeCode;

		// Token: 0x0400130F RID: 4879
		protected RequiredFieldValidator RequiredFieldValidator13;

		// Token: 0x04001310 RID: 4880
		protected RadioButtonList rbtnAttendSchoolCode;

		// Token: 0x04001311 RID: 4881
		protected DropDownList ddlClassCode;

		// Token: 0x04001312 RID: 4882
		protected RequiredFieldValidator RequiredFieldValidator14;

		// Token: 0x04001313 RID: 4883
		protected DropDownList ddlStudentSourceCode;

		// Token: 0x04001314 RID: 4884
		protected TextBox txtCurrentAddress;

		// Token: 0x04001315 RID: 4885
		protected RequiredFieldValidator RequiredFieldValidator15;

		// Token: 0x04001316 RID: 4886
		protected TextBox txtPostalCode;

		// Token: 0x04001317 RID: 4887
		protected RequiredFieldValidator RequiredFieldValidator19;

		// Token: 0x04001318 RID: 4888
		protected TextBox txtCommunicateAddress;

		// Token: 0x04001319 RID: 4889
		protected RequiredFieldValidator RequiredFieldValidator16;

		// Token: 0x0400131A RID: 4890
		protected TextBox txtEmail;

		// Token: 0x0400131B RID: 4891
		protected TextBox txtHomeAddress;

		// Token: 0x0400131C RID: 4892
		protected RequiredFieldValidator RequiredFieldValidator17;

		// Token: 0x0400131D RID: 4893
		protected TextBox txtHomePage;

		// Token: 0x0400131E RID: 4894
		protected TextBox txtTelPhone;

		// Token: 0x0400131F RID: 4895
		protected RequiredFieldValidator RequiredFieldValidator18;

		// Token: 0x04001320 RID: 4896
		protected RadioButtonList rbtnIsOnlyChild;

		// Token: 0x04001321 RID: 4897
		protected DropDownList ddlWithClassCode;

		// Token: 0x04001322 RID: 4898
		protected RadioButtonList rbtnIsPreschoolEdu;

		// Token: 0x04001323 RID: 4899
		protected DropDownList ddlDisabilityTypeCode;

		// Token: 0x04001324 RID: 4900
		protected DropDownList ddlIsLeftChildrenCode;

		// Token: 0x04001325 RID: 4901
		protected RequiredFieldValidator RequiredFieldValidator20;

		// Token: 0x04001326 RID: 4902
		protected RadioButtonList rbtnIsGovBuyDegree;

		// Token: 0x04001327 RID: 4903
		protected RadioButtonList rbtIsAccompanyingChildren;

		// Token: 0x04001328 RID: 4904
		protected RadioButtonList rbtnIsApplySupport;

		// Token: 0x04001329 RID: 4905
		protected RadioButtonList rbtnIsOrphan;

		// Token: 0x0400132A RID: 4906
		protected RadioButtonList rbtnIsHaveSubsidy;

		// Token: 0x0400132B RID: 4907
		protected RadioButtonList rbtnIsMartyr;

		// Token: 0x0400132C RID: 4908
		protected TextBox txtSchoolDistance;

		// Token: 0x0400132D RID: 4909
		protected RadioButtonList rbtnIsBySchoolBus;

		// Token: 0x0400132E RID: 4910
		protected DropDownList ddlTrafficModesCode;

		// Token: 0x0400132F RID: 4911
		protected Panel palNext;

		// Token: 0x04001330 RID: 4912
		protected CheckBox cbNext;

		// Token: 0x04001331 RID: 4913
		protected Button btnSubmit;

		// Token: 0x04001332 RID: 4914
		protected Button btnSave;

		// Token: 0x04001333 RID: 4915
		protected Button btnCancel;
	}
}
