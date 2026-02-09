using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200016A RID: 362
	public class JC_SchoolInfo : AdminCommonJC
	{
		// Token: 0x06000A48 RID: 2632 RVA: 0x000E0FEC File Offset: 0x000DF1EC
		protected void Page_Load(object sender, EventArgs e)
		{
			this.GetColumnId();
			if (!base.IsPostBack)
			{
				try
				{
					this.ShowInfo(this._id);
				}
				catch (Exception)
				{
					throw new Exception("数据初始化失败!");
				}
			}
		}

		// Token: 0x06000A49 RID: 2633 RVA: 0x000E1034 File Offset: 0x000DF234
		private void GetColumnId()
		{
			if (base.modelAreaUser != null)
			{
				this._id = base.modelAreaUser.ColumnID;
				return;
			}
			throw new Exception("当前用户无学校信息!");
		}

		// Token: 0x06000A4A RID: 2634 RVA: 0x000E105C File Offset: 0x000DF25C
		private void ShowInfo(int ID)
		{
			string strWhere = string.Format("a.ColumnID={0}", this._id);
			DataSet dataSet = GetRecordByPageOrder.GetModel("BM_Areas a left join JC_SchoolInfos b on a.ColumnID=b.ColumnID ", "a.AreaId,a.AreaName SchoolName,a.StageTypeCode, b.*", strWhere, null);
			if (dataSet != null && dataSet.Tables[0].Rows.Count > 0)
			{
				DataRow dataRow = dataSet.Tables[0].Rows[0];
				YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
				DataTable dataTable = site_Dictionary.GetList("DictTypeId in(30,32,34,53,54,55,56,57,58,59,92)").Tables[0];
				this.lblSchoolName.Text = dataRow["SchoolName"].ToString();
				if (!string.IsNullOrEmpty(dataRow["ColumnID"].ToString()))
				{
					this.txtSchoolCode.Text = dataRow["SchoolCode"].ToString();
					this.txtSchoolNameEN.Text = dataRow["SchoolNameEN"].ToString();
					this.txtAreaCode.Text = dataRow["AreaId"].ToString();
					this.txtAddress.Text = dataRow["Address"].ToString();
					if (dataTable.Select(string.Format("DictTypeId=30 and DictValue='{0}'", dataRow["StationTypeCode"])).Length != 0)
					{
						this.ddlStationTypeCode.Text = dataTable.Select(string.Format("DictTypeId=30 and DictValue='{0}'", dataRow["StationTypeCode"]))[0]["DictText"].ToString();
					}
					this.txtEduAdminName.Text = dataRow["EduAdminName"].ToString();
					this.txtBelongEduAdminName.Text = dataRow["BelongEduAdminName"].ToString();
					if (dataTable.Select(string.Format("DictTypeId=32 and DictValue='{0}'", dataRow["EduTypeCode"])).Length != 0)
					{
						this.ddlEduTypeCode.Text = dataTable.Select(string.Format("DictTypeId=32 and DictValue='{0}'", dataRow["EduTypeCode"]))[0]["DictText"].ToString();
					}
					if (dataTable.Select(string.Format("DictTypeId=34 and DictValue='{0}'", dataRow["SponsorTypeCode"])).Length != 0)
					{
						this.ddlSponsorTypeCode.Text = dataTable.Select(string.Format("DictTypeId=34 and DictValue='{0}'", dataRow["SponsorTypeCode"]))[0]["DictText"].ToString();
					}
					this.txtHeadmasterName.Text = dataRow["HeadmasterName"].ToString();
					this.txtHeadmasterPhone.Text = dataRow["HeadmasterPhone"].ToString();
					this.txtOfficePhone.Text = dataRow["OfficePhone"].ToString();
					this.txtFaxPhone.Text = dataRow["FaxPhone"].ToString();
					this.txtPostalCode.Text = dataRow["PostalCode"].ToString();
					this.txtHomePage.Text = dataRow["HomePage"].ToString();
					this.txtSchoolEmail.Text = dataRow["SchoolEmail"].ToString();
					this.txtPreparerEmail.Text = dataRow["PreparerEmail"].ToString();
					GetRecordByPageOrder.BindCheckBoxList(this.cklSetSchoolStage, dataTable, "DictTypeId=92", "DictText", "DictValue", "请选择", "");
					string[] array = dataRow["StageTypeCode"].ToString().Split(new char[]
					{
						'|'
					});
					foreach (string a in array)
					{
						for (int j = 0; j < this.cklSetSchoolStage.Items.Count; j++)
						{
							if (a == this.cklSetSchoolStage.Items[j].Value)
							{
								this.cklSetSchoolStage.Items[j].Selected = true;
							}
						}
					}
					this.cklSetSchoolStage.Enabled = false;
					string[] array3 = dataRow["SetClassTypeCode"].ToString().Split(new char[]
					{
						'|'
					});
					foreach (string text in array3)
					{
						if (!(text == ""))
						{
							this.cklSetClassTypeCode.Text = this.cklSetClassTypeCode.Text + dataTable.Select(string.Format("DictTypeId=58 and DictValue='{0}'", text))[0]["DictText"].ToString() + " ";
						}
					}
					this.txtSchoolingLength.Text = dataRow["SchoolingLength"].ToString();
					this.txtOrgCode.Text = dataRow["OrgCode"].ToString();
					this.txtLegalPersonCode.Text = dataRow["LegalPersonCode"].ToString();
					this.txtSchoolYear.Text = dataRow["SchoolYear"].ToString();
					if (dataRow["SchoolDay"].ToString() != "")
					{
						this.txtSchoolDay.Text = ((DateTime)dataRow["SchoolDay"]).ToString("yyyy-MM-dd");
					}
					if (dataTable.Select(string.Format("DictTypeId=57 and DictValue='{0}'", dataRow["SchoolLandRights"])).Length != 0)
					{
						this.ddlSchoolLandRights.Text = dataTable.Select(string.Format("DictTypeId=57 and DictValue='{0}'", dataRow["SchoolLandRights"]))[0]["DictText"].ToString();
					}
					this.txtLandCardNo.Text = dataRow["LandCardNo"].ToString();
					if (dataTable.Select(string.Format("DictTypeId=53 and DictValue='{0}'", dataRow["lodgeTypeCode"])).Length != 0)
					{
						this.ddllodgeTypeCode.Text = dataTable.Select(string.Format("DictTypeId=53 and DictValue='{0}'", dataRow["lodgeTypeCode"]))[0]["DictText"].ToString();
					}
					this.txtAltitude.Text = dataRow["Altitude"].ToString();
					this.txtLongitude.Text = dataRow["Longitude"].ToString();
					this.txtLatitude.Text = dataRow["Latitude"].ToString();
					if (dataTable.Select(string.Format("DictTypeId=54 and DictValue='{0}'", dataRow["LocationEconomicCode"])).Length != 0)
					{
						this.ddlLocationEconomicCode.Text = dataTable.Select(string.Format("DictTypeId=54 and DictValue='{0}'", dataRow["LocationEconomicCode"]))[0]["DictText"].ToString();
					}
					if (dataTable.Select(string.Format("DictTypeId=55 and DictValue='{0}'", dataRow["LocationNationCode"])).Length != 0)
					{
						this.ddlLocationNationCode.Text = dataTable.Select(string.Format("DictTypeId=55 and DictValue='{0}'", dataRow["LocationNationCode"]))[0]["DictText"].ToString();
					}
					if (dataTable.Select(string.Format("DictTypeId=56 and DictValue='{0}'", dataRow["LocationAreaCode"])).Length != 0)
					{
						this.ddlLocationAreaCode.Text = dataTable.Select(string.Format("DictTypeId=56 and DictValue='{0}'", dataRow["LocationAreaCode"]))[0]["DictText"].ToString();
					}
					this.txtRecruitRadius.Text = dataRow["RecruitRadius"].ToString();
					if (dataTable.Select(string.Format("DictTypeId=59 and DictValue='{0}'", dataRow["FirstTeachingLanguage"])).Length != 0)
					{
						this.ddlFirstTeachingLanguage.Text = dataTable.Select(string.Format("DictTypeId=59 and DictValue='{0}'", dataRow["FirstTeachingLanguage"]))[0]["DictText"].ToString();
					}
					if (dataTable.Select(string.Format("DictTypeId=59 and DictValue='{0}'", dataRow["SecondTeachingLanguage"])).Length != 0)
					{
						this.ddlSecondTeachingLanguage.Text = dataTable.Select(string.Format("DictTypeId=59 and DictValue='{0}'", dataRow["SecondTeachingLanguage"]))[0]["DictText"].ToString();
					}
					if (dataRow["IsIndependentMinoritySchool"].ToString() == "True")
					{
						this.lblIsIndependentMinoritySchool.Text = "是";
					}
					else
					{
						this.lblIsIndependentMinoritySchool.Text = "否";
					}
					this.txtHistoricalDevelopment.Text = dataRow["HistoricalDevelopment"].ToString();
					DataTable dataTable2 = this.bllArea.GetList(string.Format("AreaId='{0}'", dataRow["EduAdminCode"].ToString())).Tables[0];
					if (dataTable2 != null && dataTable2.Rows.Count > 0)
					{
						string[] array5 = dataTable2.Rows[0]["ColumnPath"].ToString().Split(new char[]
						{
							'|'
						});
						DataSet list = this.bllArea.GetList("IsSchool ='0' and IsDelete='0' and ColumnDepth<=3");
						this.ddlProvince1.Text = list.Tables[0].Select(string.Format("ColumnId={0}", array5[0]))[0]["AreaName"].ToString();
						this.ddlCity1.Text = list.Tables[0].Select(string.Format("ColumnId={0}", array5[1]))[0]["AreaName"].ToString();
						this.ddlCounty1.Text = list.Tables[0].Select(string.Format("ColumnId={0}", array5[2]))[0]["AreaName"].ToString();
					}
					dataTable2 = this.bllArea.GetList(string.Format("AreaId='{0}'", dataRow["BelongEduAdminCode"].ToString())).Tables[0];
					if (dataTable2 != null && dataTable2.Rows.Count > 0)
					{
						string[] array6 = dataTable2.Rows[0]["ColumnPath"].ToString().Split(new char[]
						{
							'|'
						});
						DataSet list2 = this.bllArea.GetList("IsSchool ='0' and IsDelete='0' and ColumnDepth<=3");
						this.ddlProvince2.Text = list2.Tables[0].Select(string.Format("ColumnId={0}", array6[0]))[0]["AreaName"].ToString();
						this.ddlCity2.Text = list2.Tables[0].Select(string.Format("ColumnId={0}", array6[1]))[0]["AreaName"].ToString();
						this.ddlCounty2.Text = list2.Tables[0].Select(string.Format("ColumnId={0}", array6[2]))[0]["AreaName"].ToString();
					}
				}
			}
		}

		// Token: 0x0400149F RID: 5279
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040014A0 RID: 5280
		private YunEdu.Model.JC_SchoolInfos model = new YunEdu.Model.JC_SchoolInfos();

		// Token: 0x040014A1 RID: 5281
		private YunEdu.BLL.JC_SchoolInfos bll = new YunEdu.BLL.JC_SchoolInfos();

		// Token: 0x040014A2 RID: 5282
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x040014A3 RID: 5283
		private YunEdu.Model.JC_StudentInfos modeStudent = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x040014A4 RID: 5284
		private int _id;

		// Token: 0x040014A5 RID: 5285
		protected HtmlForm form1;

		// Token: 0x040014A6 RID: 5286
		protected Label lblSchoolName;

		// Token: 0x040014A7 RID: 5287
		protected Label txtSchoolNameEN;

		// Token: 0x040014A8 RID: 5288
		protected Label txtSchoolCode;

		// Token: 0x040014A9 RID: 5289
		protected Label txtAreaCode;

		// Token: 0x040014AA RID: 5290
		protected Label txtSchoolingLength;

		// Token: 0x040014AB RID: 5291
		protected Label txtAddress;

		// Token: 0x040014AC RID: 5292
		protected Label ddlStationTypeCode;

		// Token: 0x040014AD RID: 5293
		protected Label txtEduAdminName;

		// Token: 0x040014AE RID: 5294
		protected Label ddlProvince1;

		// Token: 0x040014AF RID: 5295
		protected Label ddlCity1;

		// Token: 0x040014B0 RID: 5296
		protected Label ddlCounty1;

		// Token: 0x040014B1 RID: 5297
		protected Label txtBelongEduAdminName;

		// Token: 0x040014B2 RID: 5298
		protected Label ddlProvince2;

		// Token: 0x040014B3 RID: 5299
		protected Label ddlCity2;

		// Token: 0x040014B4 RID: 5300
		protected Label ddlCounty2;

		// Token: 0x040014B5 RID: 5301
		protected Label ddlEduTypeCode;

		// Token: 0x040014B6 RID: 5302
		protected Label ddlSponsorTypeCode;

		// Token: 0x040014B7 RID: 5303
		protected Label txtHeadmasterName;

		// Token: 0x040014B8 RID: 5304
		protected Label txtHeadmasterPhone;

		// Token: 0x040014B9 RID: 5305
		protected Label txtOfficePhone;

		// Token: 0x040014BA RID: 5306
		protected Label txtFaxPhone;

		// Token: 0x040014BB RID: 5307
		protected Label txtPostalCode;

		// Token: 0x040014BC RID: 5308
		protected Label txtHomePage;

		// Token: 0x040014BD RID: 5309
		protected Label txtSchoolEmail;

		// Token: 0x040014BE RID: 5310
		protected Label txtPreparerEmail;

		// Token: 0x040014BF RID: 5311
		protected CheckBoxList cklSetSchoolStage;

		// Token: 0x040014C0 RID: 5312
		protected Label cklSetClassTypeCode;

		// Token: 0x040014C1 RID: 5313
		protected Label txtOrgCode;

		// Token: 0x040014C2 RID: 5314
		protected Label txtSchoolYear;

		// Token: 0x040014C3 RID: 5315
		protected Label txtLegalPersonCode;

		// Token: 0x040014C4 RID: 5316
		protected Label txtSchoolDay;

		// Token: 0x040014C5 RID: 5317
		protected Label ddlSchoolLandRights;

		// Token: 0x040014C6 RID: 5318
		protected Label txtLandCardNo;

		// Token: 0x040014C7 RID: 5319
		protected Label ddllodgeTypeCode;

		// Token: 0x040014C8 RID: 5320
		protected Label txtAltitude;

		// Token: 0x040014C9 RID: 5321
		protected Label txtLongitude;

		// Token: 0x040014CA RID: 5322
		protected Label txtLatitude;

		// Token: 0x040014CB RID: 5323
		protected Label ddlLocationEconomicCode;

		// Token: 0x040014CC RID: 5324
		protected Label ddlLocationNationCode;

		// Token: 0x040014CD RID: 5325
		protected Label ddlLocationAreaCode;

		// Token: 0x040014CE RID: 5326
		protected Label txtRecruitRadius;

		// Token: 0x040014CF RID: 5327
		protected Label ddlFirstTeachingLanguage;

		// Token: 0x040014D0 RID: 5328
		protected Label ddlSecondTeachingLanguage;

		// Token: 0x040014D1 RID: 5329
		protected Label lblIsIndependentMinoritySchool;

		// Token: 0x040014D2 RID: 5330
		protected Label txtHistoricalDevelopment;
	}
}
