using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace DataAnalysis.Web.Analysis.SchoolQuery
{
	// Token: 0x02000010 RID: 16
	public class School_Info : AdminCommonJC
	{
		// Token: 0x06000061 RID: 97 RVA: 0x0000A30C File Offset: 0x0000850C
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

		// Token: 0x06000062 RID: 98 RVA: 0x0000A35C File Offset: 0x0000855C
		private void GetColumnId()
		{
			if (!int.TryParse(base.Request.QueryString["id"], out this._id))
			{
				throw new Exception("参数错误!");
			}
			if (!this.bllArea.Exists(this._id))
			{
				throw new Exception("参数错误!");
			}
		}

		// Token: 0x06000063 RID: 99 RVA: 0x0000A3C4 File Offset: 0x000085C4
		private void ShowInfo(int ID)
		{
			string strWhere = string.Format("a.ColumnID={0}", this._id);
			DataSet model = GetRecordByPageOrder.GetModel("BM_Areas a left join JC_SchoolInfos b on a.ColumnID=b.ColumnID ", "a.AreaId,a.AreaName SchoolName,a.StageTypeCode, b.*", strWhere, null);
			if (model != null && model.Tables[0].Rows.Count > 0)
			{
				DataRow dataRow = model.Tables[0].Rows[0];
				Site_Dictionary site_Dictionary = new Site_Dictionary();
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
					foreach (string text in array)
					{
						for (int j = 0; j < this.cklSetSchoolStage.Items.Count; j++)
						{
							if (text == this.cklSetSchoolStage.Items[j].Value)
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
						string[] array4 = dataTable2.Rows[0]["ColumnPath"].ToString().Split(new char[]
						{
							'|'
						});
						DataSet list = this.bllArea.GetList("IsSchool ='0' and IsDelete='0' and ColumnDepth<=3");
						this.ddlProvince1.Text = list.Tables[0].Select(string.Format("ColumnId={0}", array4[0]))[0]["AreaName"].ToString();
						this.ddlCity1.Text = list.Tables[0].Select(string.Format("ColumnId={0}", array4[1]))[0]["AreaName"].ToString();
						this.ddlCounty1.Text = list.Tables[0].Select(string.Format("ColumnId={0}", array4[2]))[0]["AreaName"].ToString();
					}
					dataTable2 = this.bllArea.GetList(string.Format("AreaId='{0}'", dataRow["BelongEduAdminCode"].ToString())).Tables[0];
					if (dataTable2 != null && dataTable2.Rows.Count > 0)
					{
						string[] array5 = dataTable2.Rows[0]["ColumnPath"].ToString().Split(new char[]
						{
							'|'
						});
						DataSet list = this.bllArea.GetList("IsSchool ='0' and IsDelete='0' and ColumnDepth<=3");
						this.ddlProvince2.Text = list.Tables[0].Select(string.Format("ColumnId={0}", array5[0]))[0]["AreaName"].ToString();
						this.ddlCity2.Text = list.Tables[0].Select(string.Format("ColumnId={0}", array5[1]))[0]["AreaName"].ToString();
						this.ddlCounty2.Text = list.Tables[0].Select(string.Format("ColumnId={0}", array5[2]))[0]["AreaName"].ToString();
					}
				}
			}
		}

		// Token: 0x04000058 RID: 88
		private BM_Areas bllArea = new BM_Areas();

		// Token: 0x04000059 RID: 89
		private int _id = 0;

		// Token: 0x0400005A RID: 90
		protected HtmlForm form1;

		// Token: 0x0400005B RID: 91
		protected Label lblSchoolName;

		// Token: 0x0400005C RID: 92
		protected Label txtSchoolNameEN;

		// Token: 0x0400005D RID: 93
		protected Label txtSchoolCode;

		// Token: 0x0400005E RID: 94
		protected Label txtAreaCode;

		// Token: 0x0400005F RID: 95
		protected Label txtSchoolingLength;

		// Token: 0x04000060 RID: 96
		protected Label txtAddress;

		// Token: 0x04000061 RID: 97
		protected Label ddlStationTypeCode;

		// Token: 0x04000062 RID: 98
		protected Label txtEduAdminName;

		// Token: 0x04000063 RID: 99
		protected Label ddlProvince1;

		// Token: 0x04000064 RID: 100
		protected Label ddlCity1;

		// Token: 0x04000065 RID: 101
		protected Label ddlCounty1;

		// Token: 0x04000066 RID: 102
		protected Label txtBelongEduAdminName;

		// Token: 0x04000067 RID: 103
		protected Label ddlProvince2;

		// Token: 0x04000068 RID: 104
		protected Label ddlCity2;

		// Token: 0x04000069 RID: 105
		protected Label ddlCounty2;

		// Token: 0x0400006A RID: 106
		protected Label ddlEduTypeCode;

		// Token: 0x0400006B RID: 107
		protected Label ddlSponsorTypeCode;

		// Token: 0x0400006C RID: 108
		protected Label txtHeadmasterName;

		// Token: 0x0400006D RID: 109
		protected Label txtHeadmasterPhone;

		// Token: 0x0400006E RID: 110
		protected Label txtOfficePhone;

		// Token: 0x0400006F RID: 111
		protected Label txtFaxPhone;

		// Token: 0x04000070 RID: 112
		protected Label txtPostalCode;

		// Token: 0x04000071 RID: 113
		protected Label txtHomePage;

		// Token: 0x04000072 RID: 114
		protected Label txtSchoolEmail;

		// Token: 0x04000073 RID: 115
		protected Label txtPreparerEmail;

		// Token: 0x04000074 RID: 116
		protected CheckBoxList cklSetSchoolStage;

		// Token: 0x04000075 RID: 117
		protected Label cklSetClassTypeCode;

		// Token: 0x04000076 RID: 118
		protected Label txtOrgCode;

		// Token: 0x04000077 RID: 119
		protected Label txtSchoolYear;

		// Token: 0x04000078 RID: 120
		protected Label txtLegalPersonCode;

		// Token: 0x04000079 RID: 121
		protected Label txtSchoolDay;

		// Token: 0x0400007A RID: 122
		protected Label ddlSchoolLandRights;

		// Token: 0x0400007B RID: 123
		protected Label txtLandCardNo;

		// Token: 0x0400007C RID: 124
		protected Label ddllodgeTypeCode;

		// Token: 0x0400007D RID: 125
		protected Label txtAltitude;

		// Token: 0x0400007E RID: 126
		protected Label txtLongitude;

		// Token: 0x0400007F RID: 127
		protected Label txtLatitude;

		// Token: 0x04000080 RID: 128
		protected Label ddlLocationEconomicCode;

		// Token: 0x04000081 RID: 129
		protected Label ddlLocationNationCode;

		// Token: 0x04000082 RID: 130
		protected Label ddlLocationAreaCode;

		// Token: 0x04000083 RID: 131
		protected Label txtRecruitRadius;

		// Token: 0x04000084 RID: 132
		protected Label ddlFirstTeachingLanguage;

		// Token: 0x04000085 RID: 133
		protected Label ddlSecondTeachingLanguage;

		// Token: 0x04000086 RID: 134
		protected Label lblIsIndependentMinoritySchool;

		// Token: 0x04000087 RID: 135
		protected Label txtHistoricalDevelopment;
	}
}
