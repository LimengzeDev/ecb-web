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
	// Token: 0x0200018B RID: 395
	public class JC_StudentInfos_edit : AdminCommonJC
	{
		// Token: 0x06000B42 RID: 2882 RVA: 0x000F20D4 File Offset: 0x000F02D4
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
			this._isShow = base.Request.QueryString["IsShow"];
			this._module = base.Request.QueryString["module"];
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

		// Token: 0x06000B43 RID: 2883 RVA: 0x000F232F File Offset: 0x000F052F
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000B44 RID: 2884 RVA: 0x000F2338 File Offset: 0x000F0538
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
					if (this.modelStudent.AreaCode.Length >= 6)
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
				this.ddlGradeCode.Enabled = false;
				this.rbtnAttendSchoolCode.SelectedValue = this.modelStudent.AttendSchoolCode;
				this._classId = this.modelStudent.ClassID.ToString();
				this.ddlClassCode.SelectedValue = this.modelStudent.ClassID.ToString();
				this.ddlClassCode.Enabled = false;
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

		// Token: 0x06000B45 RID: 2885 RVA: 0x000F29E4 File Offset: 0x000F0BE4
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

		// Token: 0x06000B46 RID: 2886 RVA: 0x000F2B60 File Offset: 0x000F0D60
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

		// Token: 0x06000B47 RID: 2887 RVA: 0x000F2D04 File Offset: 0x000F0F04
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

		// Token: 0x06000B48 RID: 2888 RVA: 0x000F306C File Offset: 0x000F126C
		private void Save()
		{
			YunEdu.Model.BM_Areas model = this.bllArea.GetModel(Convert.ToInt32(this.hidSchoolId.Value));
			string text = this.txtStudentName.Text;
			string selectedValue = this.ddlCardTypeCode.SelectedValue;
			string selectedValue2 = this.rbtnSex.SelectedValue;
			string text2 = this.txtIdCardNo.Text;
			DateTime? birthDay = null;
			if (!string.IsNullOrEmpty(this.txtBirthDay.Text))
			{
				DateTime.Parse(this.txtBirthDay.Text);
			}
			string selectedValue3 = this.ddlGATQW.SelectedValue;
			string value = this.hidCountry.Value;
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
			DateTime? toSchoolYear = null;
			if (!string.IsNullOrEmpty(this.txtToSchoolYear.Text))
			{
				toSchoolYear = new DateTime?(DateTime.Parse(this.txtToSchoolYear.Text));
			}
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
					if (JC_StudentInfos_edit.UploadMoveFile(base.Server.MapPath("/"), text20, "/avatl/" + model.ColumnPath.Replace('|', '/') + "/", this.modelStudent.UserName + text21))
					{
						text20 = string.Concat(new string[]
						{
							"/avatl/",
							model.ColumnPath.Replace('|', '/'),
							"/",
							this.modelStudent.UserName,
							text21
						});
					}
				}
			}
			else if (!string.IsNullOrEmpty(text20))
			{
				string text22 = text20.Substring(text20.LastIndexOf("."));
				if (JC_StudentInfos_edit.UploadMoveFile(base.Server.MapPath("/"), text20, "/avatl/" + model.ColumnPath.Replace('|', '/') + "/", userName + text22))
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
			this.modelStudent.BirthDay = birthDay;
			this.modelStudent.AreaCode = value;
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
			this.modelStudent.GradeID = empty;
			this.modelStudent.ClassID = empty2;
			this.modelStudent.ToSchoolYear = toSchoolYear;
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
			this.modelStudent.SchoolYear = schoolYear;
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
					this.modelStudent.UserName = userName;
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
					model3.Photo = text20;
					model3.UserName = userName;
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
					this.bllStudent.CreateTimetable(base.ModelTermInfos(model3.ColumnID.ToString()).ID, this.modelStudent.ID);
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
			if (flag)
			{
				string url = string.Empty;
				if (this._isShow != null && this._isShow.Equals("1"))
				{
					url = string.Format("/admin/jc_infos/JC_StudentInfos_edit.aspx?purl={0}&MenuId={1}&action=" + CodeTable.ActionType.Edit + "&&id={2}&schoolId={3}&GradeId={4}&ClassId={5}&IsShow=1&module={6}", new object[]
					{
						this._purl,
						this._menuId,
						this.hidStudentId.Value,
						model.ColumnID,
						empty,
						empty2,
						this._module
					});
				}
				else
				{
					url = string.Format("JC_StudentInfos_list_main.aspx?purl={0}&MenuId={1}&schoolId={2}&gradeId={3}&classId={4}&selectType={5}&selectId={6}&module={7}", new object[]
					{
						this._purl,
						this._menuId,
						model.ColumnID,
						empty,
						empty2,
						this._selectType,
						this._id,
						this._module
					});
				}
				MessageBox.ShowAndRedirect(this, "保存成功！", url);
				return;
			}
			MessageBox.Show(this, "保存失败！");
		}

		// Token: 0x06000B49 RID: 2889 RVA: 0x000F3F12 File Offset: 0x000F2112
		protected void btnSave_Click(object sender, EventArgs e)
		{
			this.Save();
		}

		// Token: 0x06000B4A RID: 2890 RVA: 0x000F3F1A File Offset: 0x000F211A
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			this.Save();
		}

		// Token: 0x06000B4B RID: 2891 RVA: 0x000F3F24 File Offset: 0x000F2124
		protected void btnCancel_Click(object sender, EventArgs e)
		{
			base.Response.Redirect(string.Concat(new string[]
			{
				"/admin/jc_infos/JC_StudentInfos_list_main.aspx?purl=",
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
				this._id,
				"&module=",
				this._module
			}));
		}

		// Token: 0x06000B4C RID: 2892 RVA: 0x000F3FDC File Offset: 0x000F21DC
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

		// Token: 0x04001742 RID: 5954
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04001743 RID: 5955
		private YunEdu.BLL.Site_Dictionary bllDict = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04001744 RID: 5956
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04001745 RID: 5957
		private YunEdu.Model.JC_StudentInfos modelStudent = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x04001746 RID: 5958
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04001747 RID: 5959
		private YunEdu.BLL.JC_SchoolInfos bllSchool = new YunEdu.BLL.JC_SchoolInfos();

		// Token: 0x04001748 RID: 5960
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04001749 RID: 5961
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400174A RID: 5962
		private YunEdu.Model.JC_GradeInfos modelGrade = new YunEdu.Model.JC_GradeInfos();

		// Token: 0x0400174B RID: 5963
		private string _action = "Add";

		// Token: 0x0400174C RID: 5964
		public string _menuId = string.Empty;

		// Token: 0x0400174D RID: 5965
		public string _schoolId = string.Empty;

		// Token: 0x0400174E RID: 5966
		public string _schoolPath = string.Empty;

		// Token: 0x0400174F RID: 5967
		public string _gradeId = string.Empty;

		// Token: 0x04001750 RID: 5968
		public string _classId = string.Empty;

		// Token: 0x04001751 RID: 5969
		public string _areaCode = string.Empty;

		// Token: 0x04001752 RID: 5970
		public string _schoolAreaCode = string.Empty;

		// Token: 0x04001753 RID: 5971
		public string _selectType = string.Empty;

		// Token: 0x04001754 RID: 5972
		public string _id = string.Empty;

		// Token: 0x04001755 RID: 5973
		public string _purl = string.Empty;

		// Token: 0x04001756 RID: 5974
		private string _isShow = string.Empty;

		// Token: 0x04001757 RID: 5975
		private string _module = string.Empty;

		// Token: 0x04001758 RID: 5976
		protected HtmlForm form1;

		// Token: 0x04001759 RID: 5977
		protected HiddenField hidSchoolId;

		// Token: 0x0400175A RID: 5978
		protected HiddenField hidClassId;

		// Token: 0x0400175B RID: 5979
		protected HiddenField hidStudentId;

		// Token: 0x0400175C RID: 5980
		protected HiddenField hidProvince;

		// Token: 0x0400175D RID: 5981
		protected HiddenField hidCity;

		// Token: 0x0400175E RID: 5982
		protected HiddenField hidCountry;

		// Token: 0x0400175F RID: 5983
		protected HiddenField hidStudentCode;

		// Token: 0x04001760 RID: 5984
		protected TextBox txtStudentName;

		// Token: 0x04001761 RID: 5985
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04001762 RID: 5986
		protected DropDownList ddlCardTypeCode;

		// Token: 0x04001763 RID: 5987
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x04001764 RID: 5988
		protected RadioButtonList rbtnSex;

		// Token: 0x04001765 RID: 5989
		protected TextBox txtIdCardNo;

		// Token: 0x04001766 RID: 5990
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x04001767 RID: 5991
		protected TextBox txtBirthDay;

		// Token: 0x04001768 RID: 5992
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x04001769 RID: 5993
		protected DropDownList ddlGATQW;

		// Token: 0x0400176A RID: 5994
		protected RequiredFieldValidator RequiredFieldValidator5;

		// Token: 0x0400176B RID: 5995
		protected DropDownList ddlProvince;

		// Token: 0x0400176C RID: 5996
		protected DropDownList ddlCity;

		// Token: 0x0400176D RID: 5997
		protected DropDownList ddlCountry;

		// Token: 0x0400176E RID: 5998
		protected RequiredFieldValidator RequiredFieldValidator21;

		// Token: 0x0400176F RID: 5999
		protected DropDownList ddlPoliticsCode;

		// Token: 0x04001770 RID: 6000
		protected TextBox txtNative;

		// Token: 0x04001771 RID: 6001
		protected RequiredFieldValidator RequiredFieldValidator7;

		// Token: 0x04001772 RID: 6002
		protected DropDownList ddlHealthStatusCode;

		// Token: 0x04001773 RID: 6003
		protected RequiredFieldValidator RequiredFieldValidator6;

		// Token: 0x04001774 RID: 6004
		protected DropDownList ddlNationCode;

		// Token: 0x04001775 RID: 6005
		protected RequiredFieldValidator RequiredFieldValidator8;

		// Token: 0x04001776 RID: 6006
		protected DropDownList ddlBloodTypeCode;

		// Token: 0x04001777 RID: 6007
		protected DropDownList ddlNationalityCode;

		// Token: 0x04001778 RID: 6008
		protected RequiredFieldValidator RequiredFieldValidator9;

		// Token: 0x04001779 RID: 6009
		protected HiddenField txtPhotoPath;

		// Token: 0x0400177A RID: 6010
		protected TextBox txtNamePY;

		// Token: 0x0400177B RID: 6011
		protected TextBox txtRegisteredPlace;

		// Token: 0x0400177C RID: 6012
		protected RequiredFieldValidator RequiredFieldValidator10;

		// Token: 0x0400177D RID: 6013
		protected TextBox txtUsedName;

		// Token: 0x0400177E RID: 6014
		protected RadioButtonList rbtnRegisteredTypeCode;

		// Token: 0x0400177F RID: 6015
		protected TextBox txtIdCardIndate;

		// Token: 0x04001780 RID: 6016
		protected TextBox txtSpecialty;

		// Token: 0x04001781 RID: 6017
		protected TextBox txtStuAssistNo;

		// Token: 0x04001782 RID: 6018
		protected TextBox txtToSchoolYear;

		// Token: 0x04001783 RID: 6019
		protected RequiredFieldValidator RequiredFieldValidator11;

		// Token: 0x04001784 RID: 6020
		protected TextBox txtStuInClassNo;

		// Token: 0x04001785 RID: 6021
		protected DropDownList ddlToSchoolCode;

		// Token: 0x04001786 RID: 6022
		protected RequiredFieldValidator RequiredFieldValidator12;

		// Token: 0x04001787 RID: 6023
		protected DropDownList ddlGradeCode;

		// Token: 0x04001788 RID: 6024
		protected RequiredFieldValidator RequiredFieldValidator13;

		// Token: 0x04001789 RID: 6025
		protected RadioButtonList rbtnAttendSchoolCode;

		// Token: 0x0400178A RID: 6026
		protected DropDownList ddlClassCode;

		// Token: 0x0400178B RID: 6027
		protected RequiredFieldValidator RequiredFieldValidator14;

		// Token: 0x0400178C RID: 6028
		protected DropDownList ddlStudentSourceCode;

		// Token: 0x0400178D RID: 6029
		protected TextBox txtCurrentAddress;

		// Token: 0x0400178E RID: 6030
		protected RequiredFieldValidator RequiredFieldValidator15;

		// Token: 0x0400178F RID: 6031
		protected TextBox txtPostalCode;

		// Token: 0x04001790 RID: 6032
		protected RequiredFieldValidator RequiredFieldValidator19;

		// Token: 0x04001791 RID: 6033
		protected TextBox txtCommunicateAddress;

		// Token: 0x04001792 RID: 6034
		protected RequiredFieldValidator RequiredFieldValidator16;

		// Token: 0x04001793 RID: 6035
		protected TextBox txtEmail;

		// Token: 0x04001794 RID: 6036
		protected TextBox txtHomeAddress;

		// Token: 0x04001795 RID: 6037
		protected RequiredFieldValidator RequiredFieldValidator17;

		// Token: 0x04001796 RID: 6038
		protected TextBox txtHomePage;

		// Token: 0x04001797 RID: 6039
		protected HtmlTableRow telphone;

		// Token: 0x04001798 RID: 6040
		protected TextBox txtTelPhone;

		// Token: 0x04001799 RID: 6041
		protected RadioButtonList rbtnIsOnlyChild;

		// Token: 0x0400179A RID: 6042
		protected DropDownList ddlWithClassCode;

		// Token: 0x0400179B RID: 6043
		protected RadioButtonList rbtnIsPreschoolEdu;

		// Token: 0x0400179C RID: 6044
		protected DropDownList ddlDisabilityTypeCode;

		// Token: 0x0400179D RID: 6045
		protected DropDownList ddlIsLeftChildrenCode;

		// Token: 0x0400179E RID: 6046
		protected RequiredFieldValidator RequiredFieldValidator20;

		// Token: 0x0400179F RID: 6047
		protected RadioButtonList rbtnIsGovBuyDegree;

		// Token: 0x040017A0 RID: 6048
		protected RadioButtonList rbtIsAccompanyingChildren;

		// Token: 0x040017A1 RID: 6049
		protected RadioButtonList rbtnIsApplySupport;

		// Token: 0x040017A2 RID: 6050
		protected RadioButtonList rbtnIsOrphan;

		// Token: 0x040017A3 RID: 6051
		protected RadioButtonList rbtnIsHaveSubsidy;

		// Token: 0x040017A4 RID: 6052
		protected RadioButtonList rbtnIsMartyr;

		// Token: 0x040017A5 RID: 6053
		protected TextBox txtSchoolDistance;

		// Token: 0x040017A6 RID: 6054
		protected RadioButtonList rbtnIsBySchoolBus;

		// Token: 0x040017A7 RID: 6055
		protected DropDownList ddlTrafficModesCode;

		// Token: 0x040017A8 RID: 6056
		protected Button btnSubmit;

		// Token: 0x040017A9 RID: 6057
		protected Button btnSave;

		// Token: 0x040017AA RID: 6058
		protected Button btnCancel;
	}
}
