using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using DataToExcel;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin
{
	// Token: 0x020000B6 RID: 182
	public class admin_userinfo_show : AdminCommon
	{
		// Token: 0x060004CD RID: 1229 RVA: 0x000619CC File Offset: 0x0005FBCC
		protected void Page_Load(object sender, EventArgs e)
		{
			try
			{
				if (base.Request.QueryString["url"] != null && base.Request.QueryString["url"] != "")
				{
					this.hlNav.NavigateUrl = base.Request.QueryString["url"];
					this.HURL.Value = base.Request.RawUrl;
				}
				else
				{
					this.hlNav.Visible = false;
				}
				if (base.Request.QueryString["returnurl"] != null && base.Request.QueryString["returnurl"] != "")
				{
					this.hlNav2.NavigateUrl = base.Request.QueryString["returnurl"];
					this.HURL.Value = base.Request.RawUrl;
					this.hlNav2.Visible = true;
				}
				else
				{
					this.hlNav2.Visible = false;
				}
				if (base.Request.QueryString["isSH"] != null && base.Request.QueryString["isSH"] == "true")
				{
					this.btnSH.Visible = true;
				}
				else
				{
					this.btnSH.Visible = false;
				}
				if (base.Request.QueryString["id"] != null && base.Request.QueryString["id"].Trim() != "")
				{
					this.strid = base.Request.QueryString["id"];
					this._userid = new Guid(this.strid);
					if (base.UserId == this.strid)
					{
						this.btnLvli.Visible = true;
					}
					this.HID.Value = this.strid;
					this.model = this.bll.GetModelList("UserId='" + this._userid + "'")[0];
					if (!this.Page.IsPostBack)
					{
						this.Button1.Visible = false;
						this.btnNext.Visible = false;
						this.ShowInfo();
						if (base.Request.QueryString["id"] == base.MyUser.ProviderUserKey.ToString())
						{
							this.Button1.Visible = true;
						}
						if (this.strid == base.UserId || this.ac.RoleLevel.Contains(1.ToString()) || this.ac.RoleLevel.Contains(2.ToString()) || this.ac.RoleLevel.Contains(3.ToString()) || this.ac.RoleLevel.Contains(4.ToString()))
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
				if (base.Request.QueryString["ajax"] != null && base.Request.QueryString["ajax"] == "1" && base.Request.QueryString["action"] == "btnSH")
				{
					this.SH();
				}
				if (!base.User.IsInRole("schooladmin"))
				{
					this.btnDownWord.Visible = false;
					this.btnNext.Visible = false;
				}
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x00061E0C File Offset: 0x0006000C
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
				catch (Exception)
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
				this.lblStudyQualificationID.Text = this.GetDict(10, this.model.StudyQualificationID.ToString());
				this.lblDegreeID.Text = this.GetDict(7, this.model.DegreeID.ToString());
				this.lblStudyDegreeID.Text = this.GetDict(11, this.model.StudyDegreeID.ToString());
				this.lblJobTitleID.Text = this.GetDict(9, userInfos_Teacher.JobTitleID.ToString());
				this.lblUserTypeName.Text = ((this.model.UserTypeName == "") ? "" : this.model.UserTypeName);
				this.lblCurrentTeachingPeriod.Text = ((userInfos_Teacher.CurrentTeachingPeriod == "") ? "" : userInfos_Teacher.CurrentTeachingPeriod);
				this.lblIsHeadteacher.Text = (userInfos_Teacher.IsHeadteacher ? "是" : "否");
				this.lblTeachingSubject.Text = ((this.model.TeachingSubject == "") ? "未选" : this.model.TeachingSubject);
				DataSet classByTeacherNo = new YunEdu.BLL.JC_ClassInfos().GetClassByTeacherNo(this.model.UserNo);
				foreach (object obj in classByTeacherNo.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					Label label = this.lblClass;
					label.Text = label.Text + dataRow["Name"].ToString() + ",";
				}
				if (this.lblClass.Text.Length > 0)
				{
					this.lblClass.Text = this.lblClass.Text.Remove(this.lblClass.Text.Length - 1);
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
						Label label2 = this.lblSubjectHeader;
						label2.Text += ((text == "0") ? "非学科带头人" : this.GetDict(12, text));
						Label label3 = this.lblSubjectHeader;
						label3.Text += "&nbsp;";
					}
				}
				if (this.model.EliteTeacher != null)
				{
					foreach (string text2 in this.model.EliteTeacher.Split(new char[]
					{
						','
					}))
					{
						if (text2 != null && text2 != "")
						{
							Label label4 = this.lblEliteTeacher;
							label4.Text += ((text2 == "0") ? "非骨干教师" : this.GetDict(13, text2));
							Label label5 = this.lblEliteTeacher;
							label5.Text += "&nbsp;";
						}
					}
				}
				else
				{
					Label label6 = this.lblEliteTeacher;
					label6.Text += "非骨干教师";
				}
				int valueOrDefault = this.model.UserStatus.GetValueOrDefault();
				int? num;
				if (num != null)
				{
					switch (valueOrDefault)
					{
					case 0:
						this.lblUserStatus.Text = "在职";
						break;
					case 1:
					{
						Label label7 = this.lblUserStatus;
						string str = "离职 ";
						DateTime value = this.model.StatusTime.Value;
						label7.Text = str + this.model.StatusTime.Value.ToString("yyyy-MM-dd");
						break;
					}
					case 2:
					{
						Label label8 = this.lblUserStatus;
						string str2 = "退休 ";
						DateTime value2 = this.model.StatusTime.Value;
						label8.Text = str2 + this.model.StatusTime.Value.ToString("yyyy-MM-dd");
						break;
					}
					case 3:
					{
						Label label9 = this.lblUserStatus;
						string str3 = "死亡 ";
						DateTime value3 = this.model.StatusTime.Value;
						label9.Text = str3 + this.model.StatusTime.Value.ToString("yyyy-MM-dd");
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
				if (this.model.IsPassSchool)
				{
					if (this.model.SchoolPassTime != null)
					{
						this.lblSchoolPassTime.Text = ((this.model.SchoolPassTime.Value.ToString("yyyy-MM-dd") == "1753-01-01") ? "" : this.model.SchoolPassTime.Value.ToString("yyyy-MM-dd"));
					}
					this.lblSchoolPassComments.Text = this.model.SchoolPassComments.ToString();
					this.lblSchoolAdminTName.Text = new YunEdu.BLL.aspnet_Users().GetCName(this.model.SchoolPassBy);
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
				this.lblPinJobTtileId.Text = this.GetDict(9, userInfos_Teacher.PinJobTtileId.ToString());
				string text3 = "";
				try
				{
					text3 = DESEncrypt.Decrypt(this.model.Email);
				}
				catch (Exception)
				{
					text3 = this.model.Email;
				}
				this.lblEmail.Text = text3;
				this.lblFirstDegreeId.Text = this.GetDict(4, this.model.FirstDegreeID.ToString());
				if (this.model.ZGZType != null)
				{
					foreach (string s in this.model.ZGZType.Split(new char[]
					{
						','
					}, StringSplitOptions.RemoveEmptyEntries))
					{
						int num2 = 0;
						if (int.TryParse(s, out num2))
						{
							Label label10 = this.lblZGZType;
							label10.Text += this.GetDict(14, num2.ToString());
							Label label11 = this.lblZGZType;
							label11.Text += ",<br>";
						}
					}
				}
				if (base.Request.QueryString["usertype"] != null && base.Request.QueryString["usertype"] != "")
				{
					string text4 = DESEncrypt.Decrypt(base.Request.Cookies["RolesName"].Value);
					if (text4.Contains("SchoolAdmin"))
					{
						if (this.model.IsPassSchool)
						{
							this.Button1.Visible = false;
							this.btnSH.Visible = false;
						}
						else
						{
							this.Button1.Visible = true;
							this.btnSH.Visible = true;
						}
					}
					if (text4.Contains("CountyAdmin"))
					{
						if (this.model.IsPassCounty)
						{
							this.btnSH.Visible = false;
						}
						else
						{
							this.btnSH.Visible = true;
						}
					}
					if (text4.Contains("CityAdmin"))
					{
						if (this.model.IsPassCity)
						{
							this.btnSH.Visible = false;
						}
						else
						{
							this.btnSH.Visible = true;
						}
					}
					if (text4.Contains("ProvinceAdmin"))
					{
						if (this.model.IsPassProvince)
						{
							this.btnSH.Visible = false;
						}
						else
						{
							this.btnSH.Visible = true;
						}
					}
					if (this.model.IsEnabledEdit.Value)
					{
						this.btnSH.Visible = false;
					}
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x00062E5C File Offset: 0x0006105C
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

		// Token: 0x060004D0 RID: 1232 RVA: 0x00062ECC File Offset: 0x000610CC
		protected void Button2_Click(object sender, EventArgs e)
		{
			bool flag = false;
			DateTime now = DateTime.Now;
			this.EditorLog(this.model.IsEnabledEdit, flag, "IsEnabledEdit");
			this.model.IsEnabledEdit = new bool?(false);
			this.model.LastEditBy = (Guid)base.MyUser.ProviderUserKey;
			this.model.LastEditDate = now;
			this.bll.Update(this.model);
			if (this.modifyField != "")
			{
				this.logs.ModifyFields = this.modifyField;
				this.logs.BeforeValue = this.Beforevalue;
				this.logs.ModifiedValue = this.Lastvalue;
				this.logs.Module = "提交个人信息";
				this.logs.TbName = "UserInfos";
				this.logs.UserIP = base.Request.UserHostAddress;
				this.logs.time = now;
				this.logs.PrimaryKeyValue = this._userid.ToString();
				this.logs.OtherKeyValue = "";
				this.logs.UserID = (Guid)base.MyUser.ProviderUserKey;
				this.blllogs.Add(this.logs);
			}
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x00063030 File Offset: 0x00061230
		protected void EditorLog(object beforevalue, object lastvalue, string fieldname)
		{
			if (beforevalue.ToString() != lastvalue.ToString())
			{
				this.modifyField = this.modifyField + fieldname + ";";
				this.Beforevalue = this.Beforevalue + beforevalue + ";";
				this.Lastvalue = this.Lastvalue + lastvalue + ";";
			}
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x00063098 File Offset: 0x00061298
		protected void Button1_Click(object sender, EventArgs e)
		{
			string text = string.Format("/Admin/teacher_infos/admin_userinfo_show.aspx?id={0}", base.Request.QueryString["id"]);
			YunEdu.Model.UserInfos modelByUserId = new YunEdu.BLL.UserInfos().GetModelByUserId(new Guid(base.Request.QueryString["id"]));
			if (modelByUserId != null && modelByUserId.IsPassSchool)
			{
				base.Response.Redirect("admin_userinfos.aspx?tp=bg&id=" + base.Request.QueryString["id"] + "&returnurl=" + DESEncrypt.Encrypt(text));
				return;
			}
			base.Response.Redirect("admin_userinfos.aspx?id=" + base.Request.QueryString["id"] + "&returnurl=" + DESEncrypt.Encrypt(text));
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x00063160 File Offset: 0x00061360
		protected void SH()
		{
			try
			{
				string text = base.Request.Form["txtPassComments"];
				string text2 = base.Request.Form["rdlIsPass"];
				string text3 = DESEncrypt.Decrypt(base.Request.Cookies["UserId"].Value);
				DateTime now = DateTime.Now;
				string strWhere = " userid='" + base.Request.Form["HID"] + "'";
				string text4 = "";
				string modifyFields = "";
				string text5 = DESEncrypt.Decrypt(base.Request.Cookies["RoleLevel"].Value);
				if (text5.Contains("4"))
				{
					if (text2 == "1")
					{
						modifyFields = "IsPassSchool;SchoolPassBy;SchoolPassTime;SchoolPassComments;LastEditDate;LastEditBy";
						text4 = string.Concat(new object[]
						{
							" IsPassSchool=",
							text2,
							",SchoolPassBy='",
							text3,
							"',SchoolPassTime='",
							now,
							"',SchoolPassComments='",
							text,
							"', LastEditBy='",
							text3,
							"',LastEditDate='",
							now,
							"' "
						});
					}
					else
					{
						modifyFields = "IsEnabledEdit;IsPassSchool;SchoolPassBy;SchoolPassTime;SchoolPassComments;LastEditDate;LastEditBy";
						text4 = string.Concat(new object[]
						{
							" IsEnabledEdit=1,IsPassSchool=",
							text2,
							",SchoolPassBy='",
							text3,
							"',SchoolPassTime='",
							now,
							"',SchoolPassComments='",
							text,
							"', LastEditBy='",
							text3,
							"',LastEditDate='",
							now,
							"' "
						});
					}
				}
				if (text5.Contains("3"))
				{
					if (text2 == "1")
					{
						modifyFields = "IsPassCounty;CountyPassBy;CountyPassTime;CountyPassComments;LastEditBy;LastEditDate";
						text4 = string.Concat(new object[]
						{
							" IsPassCounty=",
							text2,
							",CountyPassBy='",
							text3,
							"',CountyPassTime='",
							now,
							"',CountyPassComments='",
							text,
							"', LastEditBy='",
							text3,
							"',LastEditDate='",
							now,
							"' "
						});
					}
					else
					{
						modifyFields = "IsPassSchool;SchoolPassBy;SchoolPassTime;SchoolPassComments;LastEditDate;LastEditBy";
						text4 = string.Concat(new object[]
						{
							" IsPassSchool=",
							text2,
							",SchoolPassBy='",
							text3,
							"',SchoolPassTime='",
							now,
							"',SchoolPassComments='",
							text,
							"', LastEditBy='",
							text3,
							"',LastEditDate='",
							now,
							"' "
						});
					}
				}
				if (text5.Contains("2"))
				{
					if (text2 == "1")
					{
						modifyFields = "IsPassCity;CityPassBy;CitylPassTime;CityPassComments;LastEditBy;LastEditDate";
						text4 = string.Concat(new object[]
						{
							" IsPassCity=",
							text2,
							",CityPassBy='",
							text3,
							"',CitylPassTime='",
							now,
							"',CityPassComments='",
							text,
							"', LastEditBy='",
							text3,
							"',LastEditDate='",
							now,
							"' "
						});
					}
					else
					{
						modifyFields = "IsPassCounty;CountyPassBy;CountyPassTime;CountyPassComments;LastEditBy;LastEditDate";
						text4 = string.Concat(new object[]
						{
							" IsPassCounty=",
							text2,
							",CountyPassBy='",
							text3,
							"',CountyPassTime='",
							now,
							"',CountyPassComments='",
							text,
							"', LastEditBy='",
							text3,
							"',LastEditDate='",
							now,
							"' "
						});
					}
				}
				if (text5.Contains("1"))
				{
					if (text2 == "1")
					{
						modifyFields = "IsPassProvince;ProvincePassBy;ProvincePassTime;ProvincePassComments;LastEditBy;LastEditDate";
						text4 = string.Concat(new object[]
						{
							" IsPassProvince=",
							text2,
							",ProvincePassBy='",
							text3,
							"',ProvincePassTime='",
							now,
							"',ProvincePassComments='",
							text,
							"', LastEditBy='",
							text3,
							"',LastEditDate='",
							now,
							"' "
						});
					}
					else
					{
						modifyFields = "IsPassCity;CityPassBy;CitylPassTime;CityPassComments;LastEditBy;LastEditDate";
						text4 = string.Concat(new object[]
						{
							" IsPassCity=",
							text2,
							",CityPassBy='",
							text3,
							"',CitylPassTime='",
							now,
							"',CityPassComments='",
							text,
							"', LastEditBy='",
							text3,
							"',LastEditDate='",
							now,
							"' "
						});
					}
				}
				GetRecordByPageOrder.Update("UserInfos", text4, strWhere, null);
				YunEdu.BLL.Site_Logs site_Logs = new YunEdu.BLL.Site_Logs();
				site_Logs.Add(new YunEdu.Model.Site_Logs
				{
					TbName = "UserInfos",
					PrimaryKeyValue = "单个",
					OtherKeyValue = "",
					ModifyFields = modifyFields,
					BeforeValue = "无",
					ModifiedValue = text4,
					UserID = new Guid(text3),
					Module = "信息审核（单个）",
					UserIP = base.Request.UserHostAddress
				});
				base.Response.Write(1);
			}
			catch (Exception)
			{
				throw;
			}
			base.Response.End();
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x000637A0 File Offset: 0x000619A0
		protected void btnDownWord_Click(object sender, EventArgs e)
		{
			this.dicts = this.bllDictionary.GetModelList("DictTypeId in(1,2,3,4,5,6,7,8,9,10,11,12,13,14)");
			global::DataToExcel.DataToExcel dataToExcel = new global::DataToExcel.DataToExcel();
			string strWhere = " IsDelete=0 and UserId='" + this._userid + "' ";
			int count = GetRecordByPageOrder.GetCount("userinfos", strWhere, null);
			int num = count / 50;
			if (count % 50 > 0)
			{
				num++;
			}
			string text = "";
			string text2 = base.Server.MapPath("~/userfiles/" + base.User.Identity.Name);
			if (!Directory.Exists(text2))
			{
				Directory.CreateDirectory(text2);
			}
			for (int i = 1; i <= num; i++)
			{
				string docPath = string.Concat(new object[]
				{
					text2,
					"\\",
					base.User.Identity.Name,
					"_",
					i,
					".doc"
				});
				DataTable dt = GetRecordByPageOrder.GetList("userinfos", "UserId", 50, i, "*", strWhere, "", null).Tables[0];
				dataToExcel.DataToWord(dt, base.Server.MapPath("template/examcard.xml"), base.Server.MapPath("template/examcard1.xml"), docPath, this.dicts);
				object obj = text;
				text = string.Concat(new object[]
				{
					obj,
					",/userfiles/",
					base.User.Identity.Name,
					"/",
					base.User.Identity.Name,
					"_",
					i,
					".doc"
				});
			}
			text = text.Substring(1);
			HttpCookie httpCookie = new HttpCookie("docpath");
			httpCookie.Value = text;
			httpCookie.Expires = DateTime.Now.AddHours(3.0);
			base.Response.Cookies.Add(httpCookie);
			base.Response.Redirect("DownTeacherMessageList.aspx?tag=0&returnurl=" + DESEncrypt.Encrypt("admin_userinfo_show.aspx?id=" + this.model.UserID));
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x00063A00 File Offset: 0x00061C00
		private void DownLoadFile(string customerFileName, string filePath, string fileType)
		{
			base.Response.Clear();
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + base.Server.UrlEncode(customerFileName));
			base.Response.TransmitFile(filePath);
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x00063A5C File Offset: 0x00061C5C
		protected void btnNext_Click(object sender, EventArgs e)
		{
			string text = DESEncrypt.Decrypt(base.Request.Cookies["UserName"].Value);
			if (text.Length < 18)
			{
				string[] array = DESEncrypt.Decrypt(base.Request.Cookies["ColumnPath"].Value).Split(new char[]
				{
					'|'
				});
				string text2 = string.Concat(new string[]
				{
					" userNo<",
					this.model.UserNo,
					" and columnPath like '%",
					array[array.Length - 1],
					"%' and IsOrg=0 "
				});
				if (base.Request.Params["strwhere"] != null && base.Request.Params["strwhere"] != "")
				{
					text2 = text2 + " and " + DESEncrypt.Decrypt(base.Request.Params["strwhere"]);
				}
				DataSet list = this.bll.GetList(1, text2, "userno desc");
				if (list.Tables[0].Rows.Count > 0)
				{
					base.Response.Redirect(string.Concat(new object[]
					{
						"admin_userinfo_show.aspx?id=",
						list.Tables[0].Rows[0]["UserId"],
						"&usertype=",
						base.Request.QueryString["usertype"],
						"&isSH=",
						base.Request.QueryString["isSH"],
						"&returnurl=",
						base.Request.Params["returnurl"],
						"&strwhere=",
						base.Request.Params["strwhere"]
					}));
					return;
				}
				MessageBox.Show(this.Page, "已经是最后一个人了");
			}
		}

		// Token: 0x04000A1D RID: 2589
		public string strid = "";

		// Token: 0x04000A1E RID: 2590
		private YunEdu.BLL.UserInfos_Teacher blluserinfos_teacher = new YunEdu.BLL.UserInfos_Teacher();

		// Token: 0x04000A1F RID: 2591
		private YunEdu.Model.UserInfos_Teacher userinfos_teacher = new YunEdu.Model.UserInfos_Teacher();

		// Token: 0x04000A20 RID: 2592
		private Guid _userid = default(Guid);

		// Token: 0x04000A21 RID: 2593
		private YunEdu.BLL.UserInfos bll = new YunEdu.BLL.UserInfos();

		// Token: 0x04000A22 RID: 2594
		private YunEdu.Model.UserInfos model = new YunEdu.Model.UserInfos();

		// Token: 0x04000A23 RID: 2595
		private YunEdu.BLL.Site_Logs blllogs = new YunEdu.BLL.Site_Logs();

		// Token: 0x04000A24 RID: 2596
		private YunEdu.Model.Site_Logs logs = new YunEdu.Model.Site_Logs();

		// Token: 0x04000A25 RID: 2597
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x04000A26 RID: 2598
		private string modifyField = "";

		// Token: 0x04000A27 RID: 2599
		private string Beforevalue = "";

		// Token: 0x04000A28 RID: 2600
		private string Lastvalue = "";

		// Token: 0x04000A29 RID: 2601
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04000A2A RID: 2602
		private IList<YunEdu.Model.Site_Dictionary> dicts;

		// Token: 0x04000A2B RID: 2603
		protected HtmlForm form1;

		// Token: 0x04000A2C RID: 2604
		protected HyperLink hlNav;

		// Token: 0x04000A2D RID: 2605
		protected HyperLink hlNav2;

		// Token: 0x04000A2E RID: 2606
		protected Label lblUserNo;

		// Token: 0x04000A2F RID: 2607
		protected Label lblTName;

		// Token: 0x04000A30 RID: 2608
		protected Label lblCengYongMing;

		// Token: 0x04000A31 RID: 2609
		protected Label lblNameQuanPin;

		// Token: 0x04000A32 RID: 2610
		protected System.Web.UI.WebControls.Image imgPhotoPath;

		// Token: 0x04000A33 RID: 2611
		protected Label lblSex;

		// Token: 0x04000A34 RID: 2612
		protected Label lblBirthday;

		// Token: 0x04000A35 RID: 2613
		protected Label lblPoliticalID;

		// Token: 0x04000A36 RID: 2614
		protected Label lblNativeID;

		// Token: 0x04000A37 RID: 2615
		protected Label lblNationalID;

		// Token: 0x04000A38 RID: 2616
		protected Label lblIdCard;

		// Token: 0x04000A39 RID: 2617
		protected Label lblMobilePhone0;

		// Token: 0x04000A3A RID: 2618
		protected Label lblWorkingTime;

		// Token: 0x04000A3B RID: 2619
		protected Label lblJobEmployTime;

		// Token: 0x04000A3C RID: 2620
		protected Label lblTelephone;

		// Token: 0x04000A3D RID: 2621
		protected Label lblIsGetZGZ;

		// Token: 0x04000A3E RID: 2622
		protected Label lblZGZType;

		// Token: 0x04000A3F RID: 2623
		protected Label lblGetZGZTime;

		// Token: 0x04000A40 RID: 2624
		protected Label lblZGZNo;

		// Token: 0x04000A41 RID: 2625
		protected Label lblFirstDegreeId;

		// Token: 0x04000A42 RID: 2626
		protected Label lblGraduateSchool;

		// Token: 0x04000A43 RID: 2627
		protected Label lblMajorName;

		// Token: 0x04000A44 RID: 2628
		protected Label lblGraduateTime;

		// Token: 0x04000A45 RID: 2629
		protected Label lblQualificationID;

		// Token: 0x04000A46 RID: 2630
		protected Label lblLastGraduateSchool;

		// Token: 0x04000A47 RID: 2631
		protected Label lblLastMajorName;

		// Token: 0x04000A48 RID: 2632
		protected Label lblLastGraduateTime;

		// Token: 0x04000A49 RID: 2633
		protected Label lblStudyQualificationID;

		// Token: 0x04000A4A RID: 2634
		protected Label lblEmail;

		// Token: 0x04000A4B RID: 2635
		protected Label lblDegreeID;

		// Token: 0x04000A4C RID: 2636
		protected Label lblStudyDegreeID;

		// Token: 0x04000A4D RID: 2637
		protected Label lblPinJobTtileId;

		// Token: 0x04000A4E RID: 2638
		protected Label lblPinJobTitleTime;

		// Token: 0x04000A4F RID: 2639
		protected Label lblJobTitleID;

		// Token: 0x04000A50 RID: 2640
		protected Label lblJobTitleTime;

		// Token: 0x04000A51 RID: 2641
		protected Label lblUserTypeName;

		// Token: 0x04000A52 RID: 2642
		protected Label lblUserStatus;

		// Token: 0x04000A53 RID: 2643
		protected Label lblCurrentTeachingPeriod;

		// Token: 0x04000A54 RID: 2644
		protected Label lblIsHeadteacher;

		// Token: 0x04000A55 RID: 2645
		protected Label lblTeachingSubject;

		// Token: 0x04000A56 RID: 2646
		protected Label lblClass;

		// Token: 0x04000A57 RID: 2647
		protected Label lblIsSuperTeacher;

		// Token: 0x04000A58 RID: 2648
		protected Label lblSubjectHeader;

		// Token: 0x04000A59 RID: 2649
		protected Label lblEliteTeacher;

		// Token: 0x04000A5A RID: 2650
		protected Label lblGPNC;

		// Token: 0x04000A5B RID: 2651
		protected Label lblmbzz;

		// Token: 0x04000A5C RID: 2652
		protected Label lbltgjs;

		// Token: 0x04000A5D RID: 2653
		protected Label lblSchoolAdminTName;

		// Token: 0x04000A5E RID: 2654
		protected Label lblSchoolPassTime;

		// Token: 0x04000A5F RID: 2655
		protected Label lblIsPassSchool;

		// Token: 0x04000A60 RID: 2656
		protected Label lblSchoolPassComments;

		// Token: 0x04000A61 RID: 2657
		protected Button btnLvli;

		// Token: 0x04000A62 RID: 2658
		protected Button Button1;

		// Token: 0x04000A63 RID: 2659
		protected Button btnSH;

		// Token: 0x04000A64 RID: 2660
		protected Button btnDownWord;

		// Token: 0x04000A65 RID: 2661
		protected Button btnNext;

		// Token: 0x04000A66 RID: 2662
		protected RadioButtonList rdlIsPass;

		// Token: 0x04000A67 RID: 2663
		protected TextBox txtPassComments;

		// Token: 0x04000A68 RID: 2664
		protected Button btnPost;

		// Token: 0x04000A69 RID: 2665
		protected HiddenField HID;

		// Token: 0x04000A6A RID: 2666
		protected HiddenField HURL;

		// Token: 0x04000A6B RID: 2667
		protected Button btnCancel;
	}
}
