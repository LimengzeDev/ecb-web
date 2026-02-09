using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace DataAnalysis.Web.Analysis.StudentQuery
{
	// Token: 0x02000018 RID: 24
	public class Student_Info : AdminCommonJC
	{
		// Token: 0x0600008E RID: 142 RVA: 0x0000D2E0 File Offset: 0x0000B4E0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				string text = base.Request.QueryString["id"];
				if (string.IsNullOrEmpty(text))
				{
					throw new Exception("当前用户没有信息!");
				}
				Guid id = new Guid(text);
				this.ShowInfo(id);
			}
		}

		// Token: 0x0600008F RID: 143 RVA: 0x0000D33A File Offset: 0x0000B53A
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000090 RID: 144 RVA: 0x0000D348 File Offset: 0x0000B548
		private string TranslateCode(DataTable dict, string typeId, string code)
		{
			dict.DefaultView.RowFilter = string.Format("DictTypeId={0} and DictValue='{1}'", typeId, code);
			string result = string.Empty;
			if (dict.DefaultView.Count > 0)
			{
				result = dict.DefaultView.ToTable().Rows[0]["DictText"].ToString();
			}
			return result;
		}

		// Token: 0x06000091 RID: 145 RVA: 0x0000D3B8 File Offset: 0x0000B5B8
		private void ShowInfo(Guid ID)
		{
			YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
			DataTable dict = site_Dictionary.GetAllList().Tables[0];
			YunEdu.Model.JC_StudentInfos model = this.bllStudent.GetModel(ID);
			if (model == null)
			{
				throw new Exception("没有找到相关信息!");
			}
			this.hidStudentId.Value = model.ID.ToString();
			this.lblStudentName.Text = model.StudentName;
			this.lblCardType.Text = this.TranslateCode(dict, "31", model.CardTypeCode);
			this.lblSex.Text = this.TranslateCode(dict, "27", model.Sex);
			this.lblIdCardNo.Text = model.IdCardNo;
			if (model.BirthDay != null)
			{
				this.lblBirthDay.Text = model.BirthDay.Value.ToString("yyyy-MM-dd");
			}
			this.lblGATQW.Text = this.TranslateCode(dict, "49", model.GATQW);
			this.lblAreaCode.Text = this.TranslateCode(dict, "50", model.AreaCode);
			this.lblPoliticsCode.Text = this.TranslateCode(dict, "33", model.PoliticsCode);
			this.lblNative.Text = model.Native;
			this.lblHealthStatusCode.Text = this.TranslateCode(dict, "35", model.HealthStatusCode);
			this.lblNationCode.Text = this.TranslateCode(dict, "29", model.NationCode);
			this.lblBloodTypeCode.Text = this.TranslateCode(dict, "36", model.BloodTypeCode);
			this.lblNationalityCode.Text = this.TranslateCode(dict, "45", model.NationalityCode);
			this.imgPhoto.ImageUrl = model.Photo;
			this.lblNamePY.Text = model.NamePY;
			this.lblRegisteredPlace.Text = model.RegisteredPlace;
			this.lblUsedName.Text = model.UsedName;
			this.lblRegisteredTypeCode.Text = this.TranslateCode(dict, "38", model.RegisteredTypeCode);
			this.lblIdCardIndate.Text = model.IdCardIndate;
			this.lblSpecialty.Text = model.Specialty;
			this.lblStuAssistNo.Text = model.StuAssistNo;
			if (model.ToSchoolYear != null)
			{
				this.lblToSchoolYear.Text = model.ToSchoolYear.Value.ToString("yyyy-MM-dd");
			}
			this.lblStuInSchoolNo.Text = model.StuInSchoolNo;
			this.lblStuInClassNo.Text = model.StuInClassNo;
			this.lblToSchoolCode.Text = this.TranslateCode(dict, "42", model.ToSchoolCode);
			YunEdu.BLL.JC_GradeInfos jc_GradeInfos = new YunEdu.BLL.JC_GradeInfos();
			YunEdu.Model.JC_GradeInfos model2 = jc_GradeInfos.GetModel(model.GradeID);
			string text = string.Empty;
			if (model2 != null)
			{
				text = model2.GradeName;
			}
			this.lblGradeCode.Text = text;
			this.lblAttendSchoolCode.Text = this.TranslateCode(dict, "62", model.AttendSchoolCode);
			YunEdu.BLL.JC_ClassInfos jc_ClassInfos = new YunEdu.BLL.JC_ClassInfos();
			YunEdu.Model.JC_ClassInfos model3 = jc_ClassInfos.GetModel(model.ClassID);
			string text2 = string.Empty;
			if (model3 != null)
			{
				text2 = model3.ClassName;
			}
			this.lblClassCode.Text = text2;
			this.lblStudentSourceCode.Text = this.TranslateCode(dict, "43", model.StudentSourceCode);
			this.lblCurrentAddress.Text = model.CurrentAddress;
			this.lblPostalCode.Text = model.PostalCode;
			this.lblCommunicateAddress.Text = model.CommunicateAddress;
			this.lblEmail.Text = model.Email;
			this.lblHomeAddress.Text = model.HomeAddress;
			this.lblHomePage.Text = model.HomePage;
			this.lblTelPhone.Text = model.TelPhone;
			this.lblIsOnlyChild.Text = (model.IsOnlyChild ? "是" : "否");
			this.lblWithClassCode.Text = this.TranslateCode(dict, "19", model.WithClassCode);
			this.lblIsPreschoolEdu.Text = (model.IsPreschoolEdu ? "是" : "否");
			this.lblDisabilityTypeCode.Text = this.TranslateCode(dict, "21", model.DisabilityTypeCode);
			this.lblIsLeftChildrenCode.Text = this.TranslateCode(dict, "44", model.IsLeftChildrenCode);
			this.lblIsGovBuyDegree.Text = (model.IsGovBuyDegree ? "是" : "否");
			this.lblIsAccompanyingChildren.Text = (model.IsAccompanyingChildren ? "是" : "否");
			this.lblIsApplySupport.Text = (model.IsApplySupport ? "是" : "否");
			this.lblIsOrphan.Text = (model.IsOrphan ? "是" : "否");
			this.lblIsHaveSubsidy.Text = (model.IsHaveSubsidy ? "是" : "否");
			this.lblIsMartyr.Text = (model.IsMartyr ? "是" : "否");
			this.lblSchoolDistance.Text = model.SchoolDistance;
			this.lblIsBySchoolBus.Text = (model.IsBySchoolBus ? "是" : "否");
			this.lblTrafficModesCode.Text = this.TranslateCode(dict, "24", model.TrafficModesCode);
			try
			{
				DataSet list = this.bllFamily.GetList(2, string.Format("StudentId='{0}'", model.ID), "UserId desc");
				if (list != null && list.Tables.Count > 0)
				{
					DataTable dataTable = list.Tables[0];
					dataTable.Columns.Add("index", typeof(int));
					dataTable.Columns.Add("Guardian", typeof(string));
					dataTable.Columns.Add("num", typeof(string));
					for (int i = 0; i < dataTable.Rows.Count; i++)
					{
						dataTable.Rows[i]["index"] = i;
						dataTable.Rows[i]["num"] = ((i + 1 == 1) ? "一" : "二");
						dataTable.Rows[i]["RelationCode"] = this.TranslateCode(dict, "26", dataTable.Rows[i]["RelationCode"].ToString());
						dataTable.Rows[i]["NationCode"] = this.TranslateCode(dict, "29", dataTable.Rows[i]["NationCode"].ToString());
						dataTable.Rows[i]["CardTypeCode"] = this.TranslateCode(dict, "31", dataTable.Rows[i]["CardTypeCode"].ToString());
						dataTable.Rows[i]["Guardian"] = (((bool)dataTable.Rows[i]["IsGuardian"]) ? "是" : "否");
					}
					this.rptParent.DataSource = dataTable;
					this.rptParent.DataBind();
				}
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x040000E9 RID: 233
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x040000EA RID: 234
		private YunEdu.BLL.JC_FamilyInfos bllFamily = new YunEdu.BLL.JC_FamilyInfos();

		// Token: 0x040000EB RID: 235
		private YunEdu.Model.JC_FamilyInfos modelFamily = new YunEdu.Model.JC_FamilyInfos();

		// Token: 0x040000EC RID: 236
		private YunEdu.Model.JC_StudentInfos modelStudent = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x040000ED RID: 237
		public string _tableClass = "show";

		// Token: 0x040000EE RID: 238
		protected HtmlForm form1;

		// Token: 0x040000EF RID: 239
		protected Label lblMessage;

		// Token: 0x040000F0 RID: 240
		protected Label lblStudentName;

		// Token: 0x040000F1 RID: 241
		protected Label lblCardType;

		// Token: 0x040000F2 RID: 242
		protected Label lblSex;

		// Token: 0x040000F3 RID: 243
		protected Label lblIdCardNo;

		// Token: 0x040000F4 RID: 244
		protected Label lblBirthDay;

		// Token: 0x040000F5 RID: 245
		protected Label lblGATQW;

		// Token: 0x040000F6 RID: 246
		protected Label lblAreaCode;

		// Token: 0x040000F7 RID: 247
		protected Label lblPoliticsCode;

		// Token: 0x040000F8 RID: 248
		protected Label lblNative;

		// Token: 0x040000F9 RID: 249
		protected Label lblHealthStatusCode;

		// Token: 0x040000FA RID: 250
		protected Label lblNationCode;

		// Token: 0x040000FB RID: 251
		protected Label lblBloodTypeCode;

		// Token: 0x040000FC RID: 252
		protected Label lblNationalityCode;

		// Token: 0x040000FD RID: 253
		protected Image imgPhoto;

		// Token: 0x040000FE RID: 254
		protected Label lblNamePY;

		// Token: 0x040000FF RID: 255
		protected Label lblRegisteredPlace;

		// Token: 0x04000100 RID: 256
		protected Label lblUsedName;

		// Token: 0x04000101 RID: 257
		protected Label lblRegisteredTypeCode;

		// Token: 0x04000102 RID: 258
		protected Label lblIdCardIndate;

		// Token: 0x04000103 RID: 259
		protected Label lblSpecialty;

		// Token: 0x04000104 RID: 260
		protected Label lblStuAssistNo;

		// Token: 0x04000105 RID: 261
		protected Label lblToSchoolYear;

		// Token: 0x04000106 RID: 262
		protected Label lblStuInSchoolNo;

		// Token: 0x04000107 RID: 263
		protected Label lblToSchoolCode;

		// Token: 0x04000108 RID: 264
		protected Label lblStuInClassNo;

		// Token: 0x04000109 RID: 265
		protected Label lblAttendSchoolCode;

		// Token: 0x0400010A RID: 266
		protected Label lblGradeCode;

		// Token: 0x0400010B RID: 267
		protected Label lblStudentSourceCode;

		// Token: 0x0400010C RID: 268
		protected Label lblClassCode;

		// Token: 0x0400010D RID: 269
		protected Label lblCurrentAddress;

		// Token: 0x0400010E RID: 270
		protected Label lblPostalCode;

		// Token: 0x0400010F RID: 271
		protected Label lblCommunicateAddress;

		// Token: 0x04000110 RID: 272
		protected Label lblEmail;

		// Token: 0x04000111 RID: 273
		protected Label lblHomeAddress;

		// Token: 0x04000112 RID: 274
		protected Label lblHomePage;

		// Token: 0x04000113 RID: 275
		protected Label lblTelPhone;

		// Token: 0x04000114 RID: 276
		protected Label lblIsOnlyChild;

		// Token: 0x04000115 RID: 277
		protected Label lblWithClassCode;

		// Token: 0x04000116 RID: 278
		protected Label lblIsPreschoolEdu;

		// Token: 0x04000117 RID: 279
		protected Label lblDisabilityTypeCode;

		// Token: 0x04000118 RID: 280
		protected Label lblIsLeftChildrenCode;

		// Token: 0x04000119 RID: 281
		protected Label lblIsGovBuyDegree;

		// Token: 0x0400011A RID: 282
		protected Label lblIsAccompanyingChildren;

		// Token: 0x0400011B RID: 283
		protected Label lblIsApplySupport;

		// Token: 0x0400011C RID: 284
		protected Label lblIsOrphan;

		// Token: 0x0400011D RID: 285
		protected Label lblIsHaveSubsidy;

		// Token: 0x0400011E RID: 286
		protected Label lblIsMartyr;

		// Token: 0x0400011F RID: 287
		protected Label lblSchoolDistance;

		// Token: 0x04000120 RID: 288
		protected Label lblIsBySchoolBus;

		// Token: 0x04000121 RID: 289
		protected Label lblTrafficModesCode;

		// Token: 0x04000122 RID: 290
		protected Repeater rptParent;

		// Token: 0x04000123 RID: 291
		protected HiddenField hidStudentId;
	}
}
