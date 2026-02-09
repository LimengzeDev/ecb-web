using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace DataAnalysis.Web.Analysis.TeacherQuery
{
	// Token: 0x02000039 RID: 57
	public class Teacher_Info : AdminCommonJC
	{
		// Token: 0x06000117 RID: 279 RVA: 0x000136D4 File Offset: 0x000118D4
		protected void Page_Load(object sender, EventArgs e)
		{
			try
			{
				if (base.Request.QueryString["id"] != null && base.Request.QueryString["id"].Trim() != "")
				{
					this.strid = base.Request.QueryString["id"];
					this._userid = new Guid(this.strid);
					this.model = this.bll.GetModelList("UserId='" + this._userid + "'")[0];
					if (!this.Page.IsPostBack)
					{
						this.ShowInfo();
						if (this.strid == base.UserId || base.RoleLevel.Contains(1.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(3.ToString()) || base.RoleLevel.Contains(4.ToString()))
						{
							this.lblIdCard.Text = ((this.model.IdCard == "") ? "" : DESEncrypt.Decrypt(this.model.IdCard));
						}
						else
						{
							this.lblIdCard.ForeColor = Color.Red;
							this.lblIdCard.Text = "保密";
							this.lblBirthday.ForeColor = Color.Red;
							this.lblBirthday.Text = "保密";
						}
					}
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000118 RID: 280 RVA: 0x000138C4 File Offset: 0x00011AC4
		private void ShowInfo()
		{
			try
			{
				this.dicts = this.bllDictionary.GetModelList("DictTypeId in(1,2,3,4,5,6,7,8,9,10,11,12,13,14)");
				this.lblUserNo.Text = this.model.UserNo;
				this.lblTName.Text = this.model.TName;
				this.Page.Title = this.model.TName;
				this.lblCengYongMing.Text = ((this.model.CengYongMing == "") ? "" : this.model.CengYongMing);
				this.lblNameQuanPin.Text = ((this.model.NameQuanPin == "") ? "" : this.model.NameQuanPin);
				this.lblSex.Text = ((this.model.Sex == "") ? "" : this.model.Sex);
				try
				{
					this.lblBirthday.Text = ((this.model.Birthday == "") ? "" : DateTime.Parse(this.model.Birthday).ToString("yyyy-MM-dd"));
				}
				catch (Exception ex)
				{
					this.lblBirthday.Text = this.model.Birthday + "<font color=\"red\">出生时间格式错误，请校级管理员修改！</font>";
				}
				this.lblNationalID.Text = this.GetDict(1, this.model.NationalID.ToString());
				this.lblPoliticalID.Text = this.GetDict(2, this.model.PoliticalID.ToString());
				this.lblNativeID.Text = ((this.model.NativeID == "") ? "" : this.model.NativeID);
				this.lblTelephone.Text = ((this.model.Telephone == "") ? "" : DESEncrypt.Decrypt(this.model.Telephone));
				this.lblGraduateSchool.Text = ((this.model.GraduateSchool == "") ? "" : this.model.GraduateSchool);
				if (this.model.GraduateTime != null)
				{
					this.lblGraduateTime.Text = ((this.model.GraduateTime.Value.ToString("yyyy-MM-dd") == "1753-01-01") ? "" : this.model.GraduateTime.Value.ToString("yyyy-MM-dd"));
				}
				this.lblMajorName.Text = ((this.model.MajorName == "") ? "" : this.model.MajorName);
				if (!string.IsNullOrEmpty(this.model.UserPhoto))
				{
					this.imgPhotoPath.ImageUrl = this.model.UserPhoto;
				}
				IList<YunEdu.Model.UserInfos_Teacher> modelList = this.blluserinfos_teacher.GetModelList("UserId='" + this.model.UserID + "'");
				YunEdu.Model.UserInfos_Teacher userInfos_Teacher = new YunEdu.Model.UserInfos_Teacher();
				if (modelList.Count == 0)
				{
					userInfos_Teacher.UserID = this.model.UserID;
					userInfos_Teacher.GetZGZTime = "1753-01-01";
					userInfos_Teacher.JobTitleTime = new DateTime?(DateTime.Parse("1753-1-1 0:00:00"));
					userInfos_Teacher.PinJobTitleTime = new DateTime?(DateTime.Parse("1753-1-1 0:00:00"));
					userInfos_Teacher.PinJobTtileId = new int?(0);
				}
				else
				{
					userInfos_Teacher = modelList[0];
				}
				this.lblIsGetZGZ.Text = (userInfos_Teacher.IsGetZGZ ? "是" : "否");
				if (userInfos_Teacher.GetZGZTime != null)
				{
					this.lblGetZGZTime.Text = ((userInfos_Teacher.GetZGZTime == "1753-01-01") ? "" : userInfos_Teacher.GetZGZTime.Replace(",", ",<br>"));
				}
				this.lblZGZNo.Text = ((userInfos_Teacher.ZGZNo == "") ? "" : userInfos_Teacher.ZGZNo.Replace(",", ",<br>"));
				if (userInfos_Teacher.JobEmployTime != null)
				{
					this.lblJobEmployTime.Text = ((userInfos_Teacher.JobEmployTime.Value.ToString("yyyy-MM-dd") == "1753-01-01") ? "" : userInfos_Teacher.JobEmployTime.Value.ToString("yyyy-MM-dd"));
				}
				this.lblQualificationID.Text = this.GetDict(4, this.model.QualificationID.ToString());
				Label label = this.lblStudyQualificationID;
				int typeid = 10;
				int? num = this.model.StudyQualificationID;
				label.Text = this.GetDict(typeid, num.ToString());
				this.lblDegreeID.Text = this.GetDict(7, this.model.DegreeID.ToString());
				Label label2 = this.lblStudyDegreeID;
				int typeid2 = 11;
				num = this.model.StudyDegreeID;
				label2.Text = this.GetDict(typeid2, num.ToString());
				this.lblJobTitleID.Text = this.GetDict(9, userInfos_Teacher.JobTitleID.ToString());
				this.lblUserTypeName.Text = ((this.model.UserTypeName == "") ? "" : this.model.UserTypeName);
				this.lblCurrentTeachingPeriod.Text = ((userInfos_Teacher.CurrentTeachingPeriod == "") ? "" : userInfos_Teacher.CurrentTeachingPeriod);
				this.lblIsHeadteacher.Text = (userInfos_Teacher.IsHeadteacher ? "是" : "否");
				this.lblTeachingSubject.Text = ((this.model.TeachingSubject == "") ? "未选" : this.model.TeachingSubject);
				DataSet currentTerm = new YunEdu.BLL.JC_TermInfos().GetCurrentTerm(this.model.ColumnId.ToString());
				if (currentTerm.Tables[0].Rows.Count > 0)
				{
					DataSet list = new YunEdu.BLL.JC_Subjects().GetList(string.Concat(new object[]
					{
						"ColumnId=",
						this.model.ColumnId,
						" AND SchoolYear='",
						currentTerm.Tables[0].Rows[0]["SchoolYear"],
						"' AND TeacherNo='",
						this.model.UserNo,
						"'"
					}));
					foreach (object obj in list.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						YunEdu.Model.JC_ClassInfos jc_ClassInfos = new YunEdu.BLL.JC_ClassInfos().GetModel(new Guid(dataRow["ClassId"].ToString()));
						if (jc_ClassInfos != null)
						{
							Label label3 = this.lblClass;
							label3.Text = label3.Text + jc_ClassInfos.ClassName + ",";
						}
					}
					if (this.lblClass.Text.Length > 0)
					{
						this.lblClass.Text = this.lblClass.Text.Remove(this.lblClass.Text.Length - 1);
					}
				}
				if (!string.IsNullOrEmpty(this.model.MobilePhone))
				{
					this.lblMobilePhone0.Text = DESEncrypt.Decrypt(this.model.MobilePhone);
				}
				this.lblIsSuperTeacher.Text = (userInfos_Teacher.IsSuperTeacher ? "是" : "否");
				if (this.model.SubjectHeader != null && this.model.SubjectHeader != "")
				{
					foreach (string text in this.model.SubjectHeader.Split(new char[]
					{
						','
					}))
					{
						Label label4 = this.lblSubjectHeader;
						label4.Text += ((text == "0") ? "非学科带头人" : this.GetDict(12, text));
						Label label5 = this.lblSubjectHeader;
						label5.Text += "&nbsp;";
					}
				}
				if (this.model.EliteTeacher != null)
				{
					foreach (string text in this.model.EliteTeacher.Split(new char[]
					{
						','
					}))
					{
						if (text != null && text != "")
						{
							Label label6 = this.lblEliteTeacher;
							label6.Text += ((text == "0") ? "非骨干教师" : this.GetDict(13, text));
							Label label7 = this.lblEliteTeacher;
							label7.Text += "&nbsp;";
						}
					}
				}
				else
				{
					Label label8 = this.lblEliteTeacher;
					label8.Text += "非骨干教师";
				}
				num = this.model.UserStatus;
				int valueOrDefault = num.GetValueOrDefault();
				if (num != null)
				{
					switch (valueOrDefault)
					{
					case 0:
						this.lblUserStatus.Text = "在职";
						break;
					case 1:
					{
						Label label9 = this.lblUserStatus;
						string str = "离职 ";
						DateTime value = this.model.StatusTime.Value;
						label9.Text = str + this.model.StatusTime.Value.ToString("yyyy-MM-dd");
						break;
					}
					case 2:
					{
						Label label10 = this.lblUserStatus;
						string str2 = "退休 ";
						DateTime value2 = this.model.StatusTime.Value;
						label10.Text = str2 + this.model.StatusTime.Value.ToString("yyyy-MM-dd");
						break;
					}
					case 3:
					{
						Label label11 = this.lblUserStatus;
						string str3 = "死亡 ";
						DateTime value3 = this.model.StatusTime.Value;
						label11.Text = str3 + this.model.StatusTime.Value.ToString("yyyy-MM-dd");
						break;
					}
					}
				}
				this.lblGPNC.Text = (this.model.GPNCTeacher ? "是" : "否");
				this.lblmbzz.Text = (this.model.MBZZTeacher ? "是" : "否");
				this.lbltgjs.Text = (this.model.TGTeacher ? "是" : "否");
				if (this.model.WorkingTime != null)
				{
					this.lblWorkingTime.Text = ((this.model.WorkingTime.Value.ToString("yyyy-MM-dd") == "1753-01-01") ? "" : this.model.WorkingTime.Value.ToString("yyyy-MM-dd"));
				}
				this.lblIsPassSchool.Text = (this.model.IsPassSchool ? "是" : "否");
				this.lblIsPassCounty.Text = (this.model.IsPassCounty ? "是" : "否");
				this.lblIsPassCity.Text = (this.model.IsPassCity ? "是" : "否");
				this.lblIsPassProvince.Text = (this.model.IsPassProvince ? "是" : "否");
				if (this.model.IsPassSchool)
				{
					if (this.model.SchoolPassTime != null)
					{
						this.lblSchoolPassTime.Text = ((this.model.SchoolPassTime.Value.ToString("yyyy-MM-dd") == "1753-01-01") ? "" : this.model.SchoolPassTime.Value.ToString("yyyy-MM-dd"));
					}
					this.lblSchoolPassComments.Text = this.model.SchoolPassComments.ToString();
					this.lblSchoolAdminTName.Text = new YunEdu.BLL.aspnet_Users().GetCName(this.model.SchoolPassBy);
				}
				if (this.model.IsPassCounty)
				{
					if (this.model.CountyPassTime != null)
					{
						this.lblCountyPassTime.Text = ((this.model.CountyPassTime.Value.ToString("yyyy-MM-dd") == "1753-01-01") ? "" : this.model.CountyPassTime.Value.ToString("yyyy-MM-dd"));
					}
					this.lblCountyPassComments.Text = this.model.CountyPassComments.ToString();
					this.lblCountryAdminTName.Text = new YunEdu.BLL.aspnet_Users().GetCName(this.model.CountyPassBy);
				}
				if (this.model.IsPassCity)
				{
					if (this.model.CitylPassTime != null)
					{
						this.lblCitylPassTime.Text = ((this.model.CitylPassTime.Value.ToString("yyyy-MM-dd") == "1753-01-01") ? "" : this.model.CitylPassTime.Value.ToString("yyyy-MM-dd"));
					}
					this.lblCityPassComments.Text = this.model.CityPassComments;
					this.lblCityAdminTName.Text = new YunEdu.BLL.aspnet_Users().GetCName(this.model.CityPassBy);
				}
				if (this.model.IsPassProvince)
				{
					if (this.model.ProvincePassTime != null)
					{
						this.lblProvincePassTime.Text = ((this.model.ProvincePassTime.Value.ToString("yyyy-MM-dd") == "1753-01-01") ? "" : this.model.ProvincePassTime.Value.ToString("yyyy-MM-dd"));
					}
					this.lblProvincePassComments.Text = this.model.ProvincePassComments.ToString();
					this.lblProvinceAdminTName.Text = new YunEdu.BLL.aspnet_Users().GetCName(this.model.ProvincePassBy);
				}
				this.lblLastGraduateSchool.Text = this.model.LastGraduateSchool;
				this.lblLastMajorName.Text = this.model.LastMajorName;
				if (this.model.LastGraduateTime != null)
				{
					this.lblLastGraduateTime.Text = ((this.model.LastGraduateTime.Value.ToString("yyyy-MM-dd") == "1753-01-01") ? "" : this.model.LastGraduateTime.Value.ToString("yyyy-MM-dd"));
				}
				if (userInfos_Teacher.JobTitleTime != null)
				{
					this.lblJobTitleTime.Text = ((userInfos_Teacher.JobTitleTime.Value.ToString("yyyy-MM-dd") == "1753-01-01") ? "" : userInfos_Teacher.JobTitleTime.Value.ToString("yyyy-MM-dd"));
				}
				if (userInfos_Teacher.PinJobTitleTime != null)
				{
					this.lblPinJobTitleTime.Text = ((userInfos_Teacher.PinJobTitleTime.Value.ToString("yyyy-MM-dd") == "1753-01-01") ? "" : userInfos_Teacher.PinJobTitleTime.Value.ToString("yyyy-MM-dd"));
				}
				Label label12 = this.lblPinJobTtileId;
				int typeid3 = 9;
				num = userInfos_Teacher.PinJobTtileId;
				label12.Text = this.GetDict(typeid3, num.ToString());
				string text2 = "";
				try
				{
					text2 = DESEncrypt.Decrypt(this.model.Email);
				}
				catch (Exception)
				{
					text2 = this.model.Email;
				}
				this.lblEmail.Text = text2;
				Label label13 = this.lblFirstDegreeId;
				int typeid4 = 4;
				num = this.model.FirstDegreeID;
				label13.Text = this.GetDict(typeid4, num.ToString());
				if (this.model.ZGZType != null)
				{
					foreach (string text in this.model.ZGZType.Split(new char[]
					{
						','
					}, StringSplitOptions.RemoveEmptyEntries))
					{
						int num2 = 0;
						if (int.TryParse(text, out num2))
						{
							Label label14 = this.lblZGZType;
							label14.Text += this.GetDict(14, num2.ToString());
							Label label15 = this.lblZGZType;
							label15.Text += ",<br>";
						}
					}
				}
				if (base.Request.QueryString["usertype"] != null && base.Request.QueryString["usertype"] != "")
				{
					string text3 = DESEncrypt.Decrypt(base.Request.Cookies["RolesName"].Value);
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00014D2C File Offset: 0x00012F2C
		private string GetDict(int typeid, string value)
		{
			foreach (YunEdu.Model.Site_Dictionary site_Dictionary in this.dicts)
			{
				if (site_Dictionary.DictTypeId == typeid && site_Dictionary.DictValue == value)
				{
					return site_Dictionary.DictText;
				}
			}
			return "";
		}

		// Token: 0x04000246 RID: 582
		public string strid = "";

		// Token: 0x04000247 RID: 583
		private YunEdu.BLL.UserInfos_Teacher blluserinfos_teacher = new YunEdu.BLL.UserInfos_Teacher();

		// Token: 0x04000248 RID: 584
		private YunEdu.Model.UserInfos_Teacher userinfos_teacher = new YunEdu.Model.UserInfos_Teacher();

		// Token: 0x04000249 RID: 585
		private Guid _userid = default(Guid);

		// Token: 0x0400024A RID: 586
		private YunEdu.BLL.UserInfos bll = new YunEdu.BLL.UserInfos();

		// Token: 0x0400024B RID: 587
		private YunEdu.Model.UserInfos model = new YunEdu.Model.UserInfos();

		// Token: 0x0400024C RID: 588
		private YunEdu.BLL.Site_Logs blllogs = new YunEdu.BLL.Site_Logs();

		// Token: 0x0400024D RID: 589
		private YunEdu.Model.Site_Logs logs = new YunEdu.Model.Site_Logs();

		// Token: 0x0400024E RID: 590
		private string modifyField = "";

		// Token: 0x0400024F RID: 591
		private string Beforevalue = "";

		// Token: 0x04000250 RID: 592
		private string Lastvalue = "";

		// Token: 0x04000251 RID: 593
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04000252 RID: 594
		private IList<YunEdu.Model.Site_Dictionary> dicts = null;

		// Token: 0x04000253 RID: 595
		protected HtmlForm form1;

		// Token: 0x04000254 RID: 596
		protected Label lblUserNo;

		// Token: 0x04000255 RID: 597
		protected Label lblTName;

		// Token: 0x04000256 RID: 598
		protected Label lblCengYongMing;

		// Token: 0x04000257 RID: 599
		protected Label lblNameQuanPin;

		// Token: 0x04000258 RID: 600
		protected System.Web.UI.WebControls.Image imgPhotoPath;

		// Token: 0x04000259 RID: 601
		protected Label lblSex;

		// Token: 0x0400025A RID: 602
		protected Label lblBirthday;

		// Token: 0x0400025B RID: 603
		protected Label lblPoliticalID;

		// Token: 0x0400025C RID: 604
		protected Label lblNativeID;

		// Token: 0x0400025D RID: 605
		protected Label lblNationalID;

		// Token: 0x0400025E RID: 606
		protected Label lblIdCard;

		// Token: 0x0400025F RID: 607
		protected Label lblMobilePhone0;

		// Token: 0x04000260 RID: 608
		protected Label lblWorkingTime;

		// Token: 0x04000261 RID: 609
		protected Label lblJobEmployTime;

		// Token: 0x04000262 RID: 610
		protected Label lblTelephone;

		// Token: 0x04000263 RID: 611
		protected Label lblIsGetZGZ;

		// Token: 0x04000264 RID: 612
		protected Label lblZGZType;

		// Token: 0x04000265 RID: 613
		protected Label lblGetZGZTime;

		// Token: 0x04000266 RID: 614
		protected Label lblZGZNo;

		// Token: 0x04000267 RID: 615
		protected Label lblFirstDegreeId;

		// Token: 0x04000268 RID: 616
		protected Label lblGraduateSchool;

		// Token: 0x04000269 RID: 617
		protected Label lblMajorName;

		// Token: 0x0400026A RID: 618
		protected Label lblGraduateTime;

		// Token: 0x0400026B RID: 619
		protected Label lblQualificationID;

		// Token: 0x0400026C RID: 620
		protected Label lblLastGraduateSchool;

		// Token: 0x0400026D RID: 621
		protected Label lblLastMajorName;

		// Token: 0x0400026E RID: 622
		protected Label lblLastGraduateTime;

		// Token: 0x0400026F RID: 623
		protected Label lblStudyQualificationID;

		// Token: 0x04000270 RID: 624
		protected Label lblEmail;

		// Token: 0x04000271 RID: 625
		protected Label lblDegreeID;

		// Token: 0x04000272 RID: 626
		protected Label lblStudyDegreeID;

		// Token: 0x04000273 RID: 627
		protected Label lblPinJobTtileId;

		// Token: 0x04000274 RID: 628
		protected Label lblPinJobTitleTime;

		// Token: 0x04000275 RID: 629
		protected Label lblJobTitleID;

		// Token: 0x04000276 RID: 630
		protected Label lblJobTitleTime;

		// Token: 0x04000277 RID: 631
		protected Label lblUserTypeName;

		// Token: 0x04000278 RID: 632
		protected Label lblUserStatus;

		// Token: 0x04000279 RID: 633
		protected Label lblCurrentTeachingPeriod;

		// Token: 0x0400027A RID: 634
		protected Label lblIsHeadteacher;

		// Token: 0x0400027B RID: 635
		protected Label lblTeachingSubject;

		// Token: 0x0400027C RID: 636
		protected Label lblClass;

		// Token: 0x0400027D RID: 637
		protected Label lblIsSuperTeacher;

		// Token: 0x0400027E RID: 638
		protected Label lblSubjectHeader;

		// Token: 0x0400027F RID: 639
		protected Label lblEliteTeacher;

		// Token: 0x04000280 RID: 640
		protected Label lblGPNC;

		// Token: 0x04000281 RID: 641
		protected Label lblmbzz;

		// Token: 0x04000282 RID: 642
		protected Label lbltgjs;

		// Token: 0x04000283 RID: 643
		protected Label lblSchoolAdminTName;

		// Token: 0x04000284 RID: 644
		protected Label lblSchoolPassTime;

		// Token: 0x04000285 RID: 645
		protected Label lblIsPassSchool;

		// Token: 0x04000286 RID: 646
		protected Label lblSchoolPassComments;

		// Token: 0x04000287 RID: 647
		protected Label lblCountryAdminTName;

		// Token: 0x04000288 RID: 648
		protected Label lblCountyPassTime;

		// Token: 0x04000289 RID: 649
		protected Label lblIsPassCounty;

		// Token: 0x0400028A RID: 650
		protected Label lblCountyPassComments;

		// Token: 0x0400028B RID: 651
		protected Label lblCityAdminTName;

		// Token: 0x0400028C RID: 652
		protected Label lblCitylPassTime;

		// Token: 0x0400028D RID: 653
		protected Label lblIsPassCity;

		// Token: 0x0400028E RID: 654
		protected Label lblCityPassComments;

		// Token: 0x0400028F RID: 655
		protected Label lblProvinceAdminTName;

		// Token: 0x04000290 RID: 656
		protected Label lblProvincePassTime;

		// Token: 0x04000291 RID: 657
		protected Label lblIsPassProvince;

		// Token: 0x04000292 RID: 658
		protected Label lblProvincePassComments;
	}
}
