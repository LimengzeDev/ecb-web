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
	// Token: 0x0200016B RID: 363
	public class JC_SchoolInfos_edit : AdminCommonJC
	{
		// Token: 0x06000A4C RID: 2636 RVA: 0x000E1BC8 File Offset: 0x000DFDC8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["id"] != null && base.Request.QueryString["columnPath"] != null)
			{
				this._id = int.Parse(base.Request.QueryString["id"]);
				this._columnPath = base.Request.QueryString["columnPath"];
			}
			if (!base.IsPostBack)
			{
				this.GetDicts();
				if (this._id > 0)
				{
					this.ShowInfo(this._id);
				}
			}
		}

		// Token: 0x06000A4D RID: 2637 RVA: 0x000E1C64 File Offset: 0x000DFE64
		private void GetDicts()
		{
			YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
			DataTable dt = site_Dictionary.GetList("DictTypeId in(30,32,34,53,54,55,56,57,58,59,92)").Tables[0];
			GetRecordByPageOrder.BindDropDownList(this.ddlStationTypeCode, dt, 30, "请选择", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlEduTypeCode, dt, 32, "请选择", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlSponsorTypeCode, dt, 34, "请选择", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlSchoolLandRights, dt, 57, "请选择", "");
			GetRecordByPageOrder.BindDropDownList(this.ddllodgeTypeCode, dt, 53, "请选择", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlLocationEconomicCode, dt, 54, "请选择", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlLocationNationCode, dt, 55, "请选择", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlLocationAreaCode, dt, 56, "请选择", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlFirstTeachingLanguage, dt, 59, "请选择", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlSecondTeachingLanguage, dt, 59, "请选择", "");
			GetRecordByPageOrder.BindCheckBoxList(this.cklSetClassTypeCode, dt, "DictTypeId=58", "DictText", "DictValue", "请选择", "");
			GetRecordByPageOrder.BindCheckBoxList(this.cklSetSchoolStage, dt, "DictTypeId=39", "DictText", "DictValue", "请选择", "");
			DataSet list = this.bllArea.GetList("IsSchool ='0' and IsDelete='0' and ColumnDepth=1");
			GetRecordByPageOrder.BindDropDownList(this.ddlProvince1, list.Tables[0], "", "AreaName", "ColumnID", "请选择", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlProvince2, list.Tables[0], "", "AreaName", "ColumnID", "请选择", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlCity1, null, "", "AreaName", "ColumnID", "请选择", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlCity2, null, "", "AreaName", "ColumnID", "请选择", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlCounty1, null, "", "AreaName", "AreaId", "请选择", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlCounty2, null, "", "AreaName", "AreaId", "请选择", "");
		}

		// Token: 0x06000A4E RID: 2638 RVA: 0x000E1ED0 File Offset: 0x000E00D0
		private void ShowInfo(int ID)
		{
			string strWhere = string.Format("a.ColumnID={0}", this._id);
			DataSet dataSet = GetRecordByPageOrder.GetModel("BM_Areas a left join JC_SchoolInfos b on a.ColumnID=b.ColumnID ", "a.AreaId,a.AreaName SchoolName,a.StageTypeCode, b.*", strWhere, null);
			if (dataSet != null && dataSet.Tables[0].Rows.Count > 0)
			{
				DataRow dataRow = dataSet.Tables[0].Rows[0];
				this.lblSchoolName.Text = dataRow["SchoolName"].ToString();
				this.hidSchoolName.Value = dataRow["SchoolName"].ToString();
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
				this.txtAreaCode.Text = dataRow["AreaId"].ToString();
				if (!string.IsNullOrEmpty(dataRow["ColumnID"].ToString()))
				{
					this.txtSchoolCode.Text = dataRow["SchoolCode"].ToString();
					this.hidColumnID.Value = dataRow["ColumnID"].ToString();
					this.txtSchoolNameEN.Text = dataRow["SchoolNameEN"].ToString();
					this.txtAddress.Text = dataRow["Address"].ToString();
					this.ddlStationTypeCode.SelectedValue = dataRow["StationTypeCode"].ToString();
					this.txtEduAdminName.Text = dataRow["EduAdminName"].ToString();
					this.ddlCounty1.SelectedValue = dataRow["EduAdminCode"].ToString();
					this.txtBelongEduAdminName.Text = dataRow["BelongEduAdminName"].ToString();
					this.ddlCounty2.SelectedValue = dataRow["BelongEduAdminCode"].ToString();
					this.ddlEduTypeCode.SelectedValue = dataRow["EduTypeCode"].ToString();
					this.ddlSponsorTypeCode.SelectedValue = dataRow["SponsorTypeCode"].ToString();
					this.txtHeadmasterName.Text = dataRow["HeadmasterName"].ToString();
					this.txtHeadmasterPhone.Text = dataRow["HeadmasterPhone"].ToString();
					this.txtOfficePhone.Text = dataRow["OfficePhone"].ToString();
					this.txtFaxPhone.Text = dataRow["FaxPhone"].ToString();
					this.txtPostalCode.Text = dataRow["PostalCode"].ToString();
					this.txtHomePage.Text = dataRow["HomePage"].ToString();
					this.txtSchoolEmail.Text = dataRow["SchoolEmail"].ToString();
					this.txtPreparerEmail.Text = dataRow["PreparerEmail"].ToString();
					string[] array3 = dataRow["SetClassTypeCode"].ToString().Split(new char[]
					{
						'|'
					});
					foreach (string a2 in array3)
					{
						for (int l = 0; l < this.cklSetClassTypeCode.Items.Count; l++)
						{
							if (a2 == this.cklSetClassTypeCode.Items[l].Value)
							{
								this.cklSetClassTypeCode.Items[l].Selected = true;
							}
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
					this.ddlSchoolLandRights.SelectedValue = dataRow["SchoolLandRights"].ToString();
					this.txtLandCardNo.Text = dataRow["LandCardNo"].ToString();
					this.ddllodgeTypeCode.SelectedValue = dataRow["lodgeTypeCode"].ToString();
					this.txtAltitude.Text = dataRow["Altitude"].ToString();
					this.txtLongitude.Text = dataRow["Longitude"].ToString();
					this.txtLatitude.Text = dataRow["Latitude"].ToString();
					this.ddlLocationEconomicCode.SelectedValue = dataRow["LocationEconomicCode"].ToString();
					this.ddlLocationNationCode.SelectedValue = dataRow["LocationNationCode"].ToString();
					this.ddlLocationAreaCode.SelectedValue = dataRow["LocationAreaCode"].ToString();
					this.txtRecruitRadius.Text = dataRow["RecruitRadius"].ToString();
					this.ddlFirstTeachingLanguage.SelectedValue = dataRow["FirstTeachingLanguage"].ToString();
					this.ddlSecondTeachingLanguage.SelectedValue = dataRow["SecondTeachingLanguage"].ToString();
					if (dataRow["IsIndependentMinoritySchool"].ToString() == "True")
					{
						this.rblIsIndependentMinoritySchool1.Checked = true;
					}
					else
					{
						this.rblIsIndependentMinoritySchool2.Checked = true;
					}
					this.txtHistoricalDevelopment.Text = dataRow["HistoricalDevelopment"].ToString();
					DataTable dataTable = this.bllArea.GetList(string.Format("AreaId='{0}'", dataRow["EduAdminCode"].ToString())).Tables[0];
					if (dataTable != null && dataTable.Rows.Count > 0)
					{
						string[] array5 = dataTable.Rows[0]["ColumnPath"].ToString().Split(new char[]
						{
							'|'
						});
						DataSet list = this.bllArea.GetList("IsSchool ='0' and IsDelete='0' and ColumnDepth<=3");
						GetRecordByPageOrder.BindDropDownList(this.ddlCity1, list.Tables[0], "ColumnDepth=2", "AreaName", "ColumnID", "请选择", "");
						GetRecordByPageOrder.BindDropDownList(this.ddlCounty1, list.Tables[0], "ColumnDepth=3", "AreaName", "AreaId", "请选择", "");
						this.ddlProvince1.SelectedValue = array5[0];
						this.ddlCity1.SelectedValue = array5[1];
						this.ddlCounty1.SelectedValue = array5[2];
					}
					dataTable = this.bllArea.GetList(string.Format("AreaId='{0}'", dataRow["BelongEduAdminCode"].ToString())).Tables[0];
					if (dataTable != null && dataTable.Rows.Count > 0)
					{
						string[] array6 = dataTable.Rows[0]["ColumnPath"].ToString().Split(new char[]
						{
							'|'
						});
						DataSet list2 = this.bllArea.GetList("IsSchool ='0' and IsDelete='0' and ColumnDepth<=3");
						GetRecordByPageOrder.BindDropDownList(this.ddlCity2, list2.Tables[0], "ColumnDepth=2", "AreaName", "ColumnID", "请选择", "");
						GetRecordByPageOrder.BindDropDownList(this.ddlCounty2, list2.Tables[0], "ColumnDepth=3", "AreaName", "AreaId", "请选择", "");
						this.ddlProvince2.SelectedValue = array6[0];
						this.ddlCity2.SelectedValue = array6[1];
						this.ddlCounty2.SelectedValue = array6[2];
					}
				}
			}
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x000E2768 File Offset: 0x000E0968
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			try
			{
				int id = this._id;
				string columnPath = this._columnPath;
				string text = this.txtSchoolCode.Text;
				string value = this.hidSchoolName.Value;
				string text2 = this.txtSchoolNameEN.Text;
				string text3 = this.txtAreaCode.Text;
				string text4 = this.txtAddress.Text;
				string selectedValue = this.ddlStationTypeCode.SelectedValue;
				string text5 = this.txtEduAdminName.Text;
				string selectedValue2 = this.ddlCounty1.SelectedValue;
				string text6 = this.txtBelongEduAdminName.Text;
				string selectedValue3 = this.ddlCounty2.SelectedValue;
				string selectedValue4 = this.ddlEduTypeCode.SelectedValue;
				string selectedValue5 = this.ddlSponsorTypeCode.SelectedValue;
				string text7 = this.txtHeadmasterName.Text;
				string text8 = this.txtHeadmasterPhone.Text;
				string text9 = this.txtOfficePhone.Text;
				string text10 = this.txtFaxPhone.Text;
				string text11 = this.txtPostalCode.Text;
				string text12 = this.txtHomePage.Text;
				string text13 = this.txtSchoolEmail.Text;
				string text14 = this.txtPreparerEmail.Text;
				string text15 = "";
				for (int i = 0; i < this.cklSetSchoolStage.Items.Count; i++)
				{
					if (this.cklSetSchoolStage.Items[i].Selected)
					{
						text15 = text15 + this.cklSetSchoolStage.Items[i].Value + "|";
					}
				}
				string text16 = "";
				for (int j = 0; j < this.cklSetClassTypeCode.Items.Count; j++)
				{
					if (this.cklSetClassTypeCode.Items[j].Selected)
					{
						text16 = text16 + this.cklSetClassTypeCode.Items[j].Value + "|";
					}
				}
				if (!string.IsNullOrEmpty(text16))
				{
					text16 = "|" + text16;
				}
				string text17 = this.txtSchoolingLength.Text;
				string text18 = this.txtOrgCode.Text;
				string text19 = this.txtLegalPersonCode.Text;
				int? schoolYear = null;
				if (!string.IsNullOrEmpty(this.txtSchoolYear.Text.Trim()))
				{
					schoolYear = new int?(int.Parse(this.txtSchoolYear.Text));
				}
				DateTime? schoolDay = null;
				if (!string.IsNullOrEmpty(this.txtSchoolDay.Text.Trim()))
				{
					schoolDay = new DateTime?(DateTime.Parse(this.txtSchoolDay.Text));
				}
				string selectedValue6 = this.ddlSchoolLandRights.SelectedValue;
				string text20 = this.txtLandCardNo.Text;
				string selectedValue7 = this.ddllodgeTypeCode.SelectedValue;
				decimal? altitude = new decimal?((this.txtAltitude.Text.Trim() == "") ? 0m : decimal.Parse(this.txtAltitude.Text.Trim()));
				decimal? longitude = new decimal?((this.txtLongitude.Text.Trim() == "") ? 0m : decimal.Parse(this.txtLongitude.Text.Trim()));
				decimal? latitude = new decimal?((this.txtLatitude.Text.Trim() == "") ? 0m : decimal.Parse(this.txtLatitude.Text.Trim()));
				string selectedValue8 = this.ddlLocationEconomicCode.SelectedValue;
				string selectedValue9 = this.ddlLocationNationCode.SelectedValue;
				string selectedValue10 = this.ddlLocationAreaCode.SelectedValue;
				string text21 = this.txtRecruitRadius.Text;
				string selectedValue11 = this.ddlFirstTeachingLanguage.SelectedValue;
				string selectedValue12 = this.ddlSecondTeachingLanguage.SelectedValue;
				bool isIndependentMinoritySchool = false;
				if (this.rblIsIndependentMinoritySchool2.Checked)
				{
					isIndependentMinoritySchool = true;
				}
				string text22 = this.txtHistoricalDevelopment.Text;
				this.model.ColumnID = id;
				this.model.ColumnPath = columnPath;
				this.model.SchoolCode = text;
				this.model.SchoolName = value;
				this.model.SchoolNameEN = text2;
				this.model.AreaCode = text3;
				this.model.Address = text4;
				this.model.StationTypeCode = selectedValue;
				this.model.EduAdminName = text5;
				this.model.EduAdminCode = selectedValue2;
				this.model.BelongEduAdminName = text6;
				this.model.BelongEduAdminCode = selectedValue3;
				this.model.EduTypeCode = selectedValue4;
				this.model.SponsorTypeCode = selectedValue5;
				this.model.HeadmasterName = text7;
				this.model.HeadmasterPhone = text8;
				this.model.OfficePhone = text9;
				this.model.FaxPhone = text10;
				this.model.PostalCode = text11;
				this.model.HomePage = text12;
				this.model.SchoolEmail = text13;
				this.model.PreparerEmail = text14;
				this.model.SetClassTypeCode = text16;
				this.model.SchoolingLength = text17;
				this.model.OrgCode = text18;
				this.model.LegalPersonCode = text19;
				this.model.SchoolYear = schoolYear;
				this.model.SchoolDay = schoolDay;
				this.model.SchoolLandRights = selectedValue6;
				this.model.LandCardNo = text20;
				this.model.lodgeTypeCode = selectedValue7;
				this.model.Altitude = altitude;
				this.model.Longitude = longitude;
				this.model.Latitude = latitude;
				this.model.LocationEconomicCode = selectedValue8;
				this.model.LocationNationCode = selectedValue9;
				this.model.LocationAreaCode = selectedValue10;
				this.model.RecruitRadius = text21;
				this.model.FirstTeachingLanguage = selectedValue11;
				this.model.SecondTeachingLanguage = selectedValue12;
				this.model.IsIndependentMinoritySchool = isIndependentMinoritySchool;
				this.model.HistoricalDevelopment = text22;
				if (!string.IsNullOrEmpty(this.hidColumnID.Value))
				{
					if (this.bll.Update(this.model))
					{
						YunEdu.Model.BM_Areas bm_Areas = this.bllArea.GetModel(this._id);
						bm_Areas.StageTypeCode = text15;
						this.bllArea.Update(bm_Areas);
						MessageBox.ShowAndRedirect(this, "保存成功！", "JC_SchoolInfos_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
					}
				}
				else if (this.bll.Add(this.model))
				{
					YunEdu.Model.BM_Areas bm_Areas2 = this.bllArea.GetModel(this._id);
					bm_Areas2.StageTypeCode = text15;
					this.bllArea.Update(bm_Areas2);
					MessageBox.ShowAndRedirect(this, "保存成功！", "JC_SchoolInfos_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, ex.Message);
			}
		}

		// Token: 0x06000A50 RID: 2640 RVA: 0x000E2E80 File Offset: 0x000E1080
		protected void ddlProvince1_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.ddlProvince1.SelectedValue))
			{
				string strWhere = string.Format("IsSchool ='0' and IsDelete='0' and ColumnDepth=2 and ParentID={0}", this.ddlProvince1.SelectedValue);
				DataSet list = this.bllArea.GetList(strWhere);
				GetRecordByPageOrder.BindDropDownList(this.ddlCity1, list.Tables[0], "", "AreaName", "ColumnID", "请选择", "");
				return;
			}
			GetRecordByPageOrder.BindDropDownList(this.ddlCity1, null, "", "AreaName", "ColumnID", "请选择", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlCounty1, null, "", "AreaName", "AreaId", "请选择", "");
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x000E2F40 File Offset: 0x000E1140
		protected void ddlCity1_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.ddlCity1.SelectedValue))
			{
				string strWhere = string.Format("IsSchool ='0' and IsDelete='0' and ColumnDepth=3 and ParentID={0}", this.ddlCity1.SelectedValue);
				DataSet list = this.bllArea.GetList(strWhere);
				GetRecordByPageOrder.BindDropDownList(this.ddlCounty1, list.Tables[0], "", "AreaName", "AreaId", "请选择", "");
				return;
			}
			GetRecordByPageOrder.BindDropDownList(this.ddlCounty1, null, "", "AreaName", "AreaId", "请选择", "");
		}

		// Token: 0x06000A52 RID: 2642 RVA: 0x000E2FD8 File Offset: 0x000E11D8
		protected void ddlProvince2_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.ddlProvince2.SelectedValue))
			{
				string strWhere = string.Format("IsSchool ='0' and IsDelete='0' and ColumnDepth=2 and ParentID={0}", this.ddlProvince2.SelectedValue);
				DataSet list = this.bllArea.GetList(strWhere);
				GetRecordByPageOrder.BindDropDownList(this.ddlCity2, list.Tables[0], "", "AreaName", "ColumnID", "请选择", "");
				return;
			}
			GetRecordByPageOrder.BindDropDownList(this.ddlCity2, null, "", "AreaName", "ColumnID", "请选择", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlCounty2, null, "", "AreaName", "AreaId", "请选择", "");
		}

		// Token: 0x06000A53 RID: 2643 RVA: 0x000E3098 File Offset: 0x000E1298
		protected void ddlCity2_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.ddlCity2.SelectedValue))
			{
				string strWhere = string.Format("IsSchool ='0' and IsDelete='0' and ColumnDepth=3 and ParentID={0}", this.ddlCity2.SelectedValue);
				DataSet list = this.bllArea.GetList(strWhere);
				GetRecordByPageOrder.BindDropDownList(this.ddlCounty2, list.Tables[0], "", "AreaName", "AreaId", "请选择", "");
				return;
			}
			GetRecordByPageOrder.BindDropDownList(this.ddlCounty2, null, "", "AreaName", "AreaId", "请选择", "");
		}

		// Token: 0x040014D3 RID: 5331
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040014D4 RID: 5332
		private YunEdu.Model.JC_SchoolInfos model = new YunEdu.Model.JC_SchoolInfos();

		// Token: 0x040014D5 RID: 5333
		private YunEdu.BLL.JC_SchoolInfos bll = new YunEdu.BLL.JC_SchoolInfos();

		// Token: 0x040014D6 RID: 5334
		private int _id;

		// Token: 0x040014D7 RID: 5335
		private string _columnPath;

		// Token: 0x040014D8 RID: 5336
		protected HtmlForm form1;

		// Token: 0x040014D9 RID: 5337
		protected Label lblSchoolName;

		// Token: 0x040014DA RID: 5338
		protected HiddenField hidSchoolName;

		// Token: 0x040014DB RID: 5339
		protected TextBox txtSchoolNameEN;

		// Token: 0x040014DC RID: 5340
		protected TextBox txtSchoolCode;

		// Token: 0x040014DD RID: 5341
		protected HiddenField hidColumnID;

		// Token: 0x040014DE RID: 5342
		protected TextBox txtAreaCode;

		// Token: 0x040014DF RID: 5343
		protected TextBox txtSchoolingLength;

		// Token: 0x040014E0 RID: 5344
		protected TextBox txtAddress;

		// Token: 0x040014E1 RID: 5345
		protected DropDownList ddlStationTypeCode;

		// Token: 0x040014E2 RID: 5346
		protected TextBox txtEduAdminName;

		// Token: 0x040014E3 RID: 5347
		protected DropDownList ddlProvince1;

		// Token: 0x040014E4 RID: 5348
		protected DropDownList ddlCity1;

		// Token: 0x040014E5 RID: 5349
		protected DropDownList ddlCounty1;

		// Token: 0x040014E6 RID: 5350
		protected TextBox txtBelongEduAdminName;

		// Token: 0x040014E7 RID: 5351
		protected DropDownList ddlProvince2;

		// Token: 0x040014E8 RID: 5352
		protected DropDownList ddlCity2;

		// Token: 0x040014E9 RID: 5353
		protected DropDownList ddlCounty2;

		// Token: 0x040014EA RID: 5354
		protected DropDownList ddlEduTypeCode;

		// Token: 0x040014EB RID: 5355
		protected DropDownList ddlSponsorTypeCode;

		// Token: 0x040014EC RID: 5356
		protected TextBox txtHeadmasterName;

		// Token: 0x040014ED RID: 5357
		protected TextBox txtHeadmasterPhone;

		// Token: 0x040014EE RID: 5358
		protected TextBox txtOfficePhone;

		// Token: 0x040014EF RID: 5359
		protected TextBox txtFaxPhone;

		// Token: 0x040014F0 RID: 5360
		protected TextBox txtPostalCode;

		// Token: 0x040014F1 RID: 5361
		protected TextBox txtHomePage;

		// Token: 0x040014F2 RID: 5362
		protected TextBox txtSchoolEmail;

		// Token: 0x040014F3 RID: 5363
		protected TextBox txtPreparerEmail;

		// Token: 0x040014F4 RID: 5364
		protected CheckBoxList cklSetSchoolStage;

		// Token: 0x040014F5 RID: 5365
		protected CheckBoxList cklSetClassTypeCode;

		// Token: 0x040014F6 RID: 5366
		protected TextBox txtOrgCode;

		// Token: 0x040014F7 RID: 5367
		protected TextBox txtSchoolYear;

		// Token: 0x040014F8 RID: 5368
		protected TextBox txtLegalPersonCode;

		// Token: 0x040014F9 RID: 5369
		protected TextBox txtSchoolDay;

		// Token: 0x040014FA RID: 5370
		protected DropDownList ddlSchoolLandRights;

		// Token: 0x040014FB RID: 5371
		protected TextBox txtLandCardNo;

		// Token: 0x040014FC RID: 5372
		protected DropDownList ddllodgeTypeCode;

		// Token: 0x040014FD RID: 5373
		protected TextBox txtAltitude;

		// Token: 0x040014FE RID: 5374
		protected TextBox txtLongitude;

		// Token: 0x040014FF RID: 5375
		protected TextBox txtLatitude;

		// Token: 0x04001500 RID: 5376
		protected DropDownList ddlLocationEconomicCode;

		// Token: 0x04001501 RID: 5377
		protected DropDownList ddlLocationNationCode;

		// Token: 0x04001502 RID: 5378
		protected DropDownList ddlLocationAreaCode;

		// Token: 0x04001503 RID: 5379
		protected TextBox txtRecruitRadius;

		// Token: 0x04001504 RID: 5380
		protected DropDownList ddlFirstTeachingLanguage;

		// Token: 0x04001505 RID: 5381
		protected DropDownList ddlSecondTeachingLanguage;

		// Token: 0x04001506 RID: 5382
		protected RadioButton rblIsIndependentMinoritySchool1;

		// Token: 0x04001507 RID: 5383
		protected RadioButton rblIsIndependentMinoritySchool2;

		// Token: 0x04001508 RID: 5384
		protected TextBox txtHistoricalDevelopment;

		// Token: 0x04001509 RID: 5385
		protected Button btnSubmit;
	}
}
