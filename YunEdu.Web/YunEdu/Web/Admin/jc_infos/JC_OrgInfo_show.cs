using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using DataToExcel;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000057 RID: 87
	public class JC_OrgInfo_show : Page
	{
		// Token: 0x06000214 RID: 532 RVA: 0x000275F8 File Offset: 0x000257F8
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
				if (base.Request.QueryString["ajax"] != null && base.Request.QueryString["ajax"] == "1" && base.Request.QueryString["action"] == "btnSH")
				{
					this.SH();
				}
				if (base.Request.QueryString["id"] != null && base.Request.QueryString["id"].Trim() != "")
				{
					this.strid = base.Request.QueryString["id"];
					this._userid = new Guid(this.strid);
				}
				else
				{
					this.strid = this.ac.UserId;
					this._userid = new Guid(this.ac.UserId);
				}
				this.HID.Value = this.strid;
				this.model = this.bll.GetModelByUserId(this._userid);
				if (!this.Page.IsPostBack)
				{
					if (this.model == null)
					{
						MessageBox.Show(this, "当前不是局机关人员");
						this.Button1.Visible = false;
						return;
					}
					this.Button1.Visible = false;
					this.ShowInfo();
					if (this.strid == this.ac.UserId)
					{
						this.Button1.Visible = true;
					}
					this.lblIdCard.Text = this.model.NewCardId;
				}
				if (this.model == null)
				{
					base.Response.Write("当前不是局机关人员");
				}
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x06000215 RID: 533 RVA: 0x00027928 File Offset: 0x00025B28
		private void ShowInfo()
		{
			try
			{
				this.dicts = this.bllDictionary.GetModelList("DictTypeId in(1,2,3,4,5,6,7,8,9,10,11,12,13,14)");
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
							Label label = this.lblClass;
							label.Text = label.Text + jc_ClassInfos.ClassName + ",";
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
				this.lblIsPassCounty.Text = (this.model.IsPassCounty ? "是" : "否");
				if (this.model.IsPassCounty)
				{
					if (this.model.CountyPassTime != null)
					{
						this.lblCountyPassTime.Text = ((this.model.CountyPassTime.Value.ToString("yyyy-MM-dd") == "1753-01-01") ? "" : this.model.CountyPassTime.Value.ToString("yyyy-MM-dd"));
					}
					this.lblCountyPassComments.Text = this.model.CountyPassComments.ToString();
					this.lblCountryAdminTName.Text = new YunEdu.BLL.aspnet_Users().GetCName(this.model.CountyPassBy);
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
					DESEncrypt.Decrypt(base.Request.Cookies["RolesName"].Value);
					if (this.ac.RoleLevel.Contains(3.ToString()))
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
					if (this.model.IsEnabledEdit.Value)
					{
						this.btnSH.Visible = false;
					}
				}
			}
			catch (Exception)
			{
				MessageBox.Show(this.Page, "教师信息中存在数据格式错误,点击“重置未审核”按钮后，即可修改。");
			}
		}

		// Token: 0x06000216 RID: 534 RVA: 0x00028990 File Offset: 0x00026B90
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

		// Token: 0x06000217 RID: 535 RVA: 0x00028A00 File Offset: 0x00026C00
		protected void Button2_Click(object sender, EventArgs e)
		{
			bool flag = false;
			DateTime now = DateTime.Now;
			this.EditorLog(this.model.IsEnabledEdit, flag, "IsEnabledEdit");
			this.model.IsEnabledEdit = new bool?(false);
			this.model.LastEditBy = new Guid(this.ac.UserId);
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
				this.logs.UserID = new Guid(this.ac.UserId);
				this.blllogs.Add(this.logs);
			}
		}

		// Token: 0x06000218 RID: 536 RVA: 0x00028B64 File Offset: 0x00026D64
		protected void EditorLog(object beforevalue, object lastvalue, string fieldname)
		{
			if (beforevalue.ToString() != lastvalue.ToString())
			{
				this.modifyField = this.modifyField + fieldname + ";";
				this.Beforevalue = this.Beforevalue + beforevalue + ";";
				this.Lastvalue = this.Lastvalue + lastvalue + ";";
			}
		}

		// Token: 0x06000219 RID: 537 RVA: 0x00028BCC File Offset: 0x00026DCC
		protected void Button1_Click(object sender, EventArgs e)
		{
			string text = string.Format("/Admin/jc_infos/JC_OrgInfo_show.aspx?id={0}", base.Request.QueryString["id"]);
			base.Response.Redirect("JC_OrgInfo_edit.aspx?id=" + base.Request.QueryString["id"] + "&returnurl=" + DESEncrypt.Encrypt(text));
		}

		// Token: 0x0600021A RID: 538 RVA: 0x00028C30 File Offset: 0x00026E30
		protected void SH()
		{
			try
			{
				string text = base.Request.Form["txtPassComments"];
				string text2 = base.Request.Form["rdlIsPass"];
				DateTime now = DateTime.Now;
				string strWhere = " userid='" + base.Request.Form["HID"] + "'";
				string fields = string.Concat(new object[]
				{
					" IsPassCounty=",
					text2,
					",CountyPassBy='",
					this.ac.UserId,
					"',CountyPassTime='",
					now,
					"',CountyPassComments='",
					text,
					"', LastEditBy='",
					this._userid,
					"',LastEditDate='",
					now,
					"' "
				});
				GetRecordByPageOrder.Update("UserInfos", fields, strWhere, null);
				base.Response.Write(1);
			}
			catch (Exception)
			{
				throw;
			}
			base.Response.End();
		}

		// Token: 0x0600021B RID: 539 RVA: 0x00028D78 File Offset: 0x00026F78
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

		// Token: 0x0600021C RID: 540 RVA: 0x00028FD8 File Offset: 0x000271D8
		private void DownLoadFile(string customerFileName, string filePath, string fileType)
		{
			base.Response.Clear();
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + base.Server.UrlEncode(customerFileName));
			base.Response.TransmitFile(filePath);
		}

		// Token: 0x04000402 RID: 1026
		public string strid = "";

		// Token: 0x04000403 RID: 1027
		private YunEdu.BLL.UserInfos_Teacher blluserinfos_teacher = new YunEdu.BLL.UserInfos_Teacher();

		// Token: 0x04000404 RID: 1028
		private YunEdu.Model.UserInfos_Teacher userinfos_teacher = new YunEdu.Model.UserInfos_Teacher();

		// Token: 0x04000405 RID: 1029
		private Guid _userid = default(Guid);

		// Token: 0x04000406 RID: 1030
		private YunEdu.BLL.UserInfos bll = new YunEdu.BLL.UserInfos();

		// Token: 0x04000407 RID: 1031
		private YunEdu.Model.UserInfos model = new YunEdu.Model.UserInfos();

		// Token: 0x04000408 RID: 1032
		private YunEdu.BLL.Site_Logs blllogs = new YunEdu.BLL.Site_Logs();

		// Token: 0x04000409 RID: 1033
		private YunEdu.Model.Site_Logs logs = new YunEdu.Model.Site_Logs();

		// Token: 0x0400040A RID: 1034
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x0400040B RID: 1035
		private string modifyField = "";

		// Token: 0x0400040C RID: 1036
		private string Beforevalue = "";

		// Token: 0x0400040D RID: 1037
		private string Lastvalue = "";

		// Token: 0x0400040E RID: 1038
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x0400040F RID: 1039
		private IList<YunEdu.Model.Site_Dictionary> dicts;

		// Token: 0x04000410 RID: 1040
		protected HtmlForm form1;

		// Token: 0x04000411 RID: 1041
		protected HyperLink hlNav;

		// Token: 0x04000412 RID: 1042
		protected HyperLink hlNav2;

		// Token: 0x04000413 RID: 1043
		protected Label lblTName;

		// Token: 0x04000414 RID: 1044
		protected Label lblCengYongMing;

		// Token: 0x04000415 RID: 1045
		protected Label lblNameQuanPin;

		// Token: 0x04000416 RID: 1046
		protected Image imgPhotoPath;

		// Token: 0x04000417 RID: 1047
		protected Label lblSex;

		// Token: 0x04000418 RID: 1048
		protected Label lblBirthday;

		// Token: 0x04000419 RID: 1049
		protected Label lblPoliticalID;

		// Token: 0x0400041A RID: 1050
		protected Label lblNativeID;

		// Token: 0x0400041B RID: 1051
		protected Label lblNationalID;

		// Token: 0x0400041C RID: 1052
		protected Label lblIdCard;

		// Token: 0x0400041D RID: 1053
		protected Label lblMobilePhone0;

		// Token: 0x0400041E RID: 1054
		protected Label lblWorkingTime;

		// Token: 0x0400041F RID: 1055
		protected Label lblJobEmployTime;

		// Token: 0x04000420 RID: 1056
		protected Label lblTelephone;

		// Token: 0x04000421 RID: 1057
		protected Label lblIsGetZGZ;

		// Token: 0x04000422 RID: 1058
		protected Label lblZGZType;

		// Token: 0x04000423 RID: 1059
		protected Label lblGetZGZTime;

		// Token: 0x04000424 RID: 1060
		protected Label lblZGZNo;

		// Token: 0x04000425 RID: 1061
		protected Label lblFirstDegreeId;

		// Token: 0x04000426 RID: 1062
		protected Label lblGraduateSchool;

		// Token: 0x04000427 RID: 1063
		protected Label lblMajorName;

		// Token: 0x04000428 RID: 1064
		protected Label lblGraduateTime;

		// Token: 0x04000429 RID: 1065
		protected Label lblQualificationID;

		// Token: 0x0400042A RID: 1066
		protected Label lblLastGraduateSchool;

		// Token: 0x0400042B RID: 1067
		protected Label lblLastMajorName;

		// Token: 0x0400042C RID: 1068
		protected Label lblLastGraduateTime;

		// Token: 0x0400042D RID: 1069
		protected Label lblStudyQualificationID;

		// Token: 0x0400042E RID: 1070
		protected Label lblEmail;

		// Token: 0x0400042F RID: 1071
		protected Label lblDegreeID;

		// Token: 0x04000430 RID: 1072
		protected Label lblStudyDegreeID;

		// Token: 0x04000431 RID: 1073
		protected Label lblPinJobTtileId;

		// Token: 0x04000432 RID: 1074
		protected Label lblPinJobTitleTime;

		// Token: 0x04000433 RID: 1075
		protected Label lblJobTitleID;

		// Token: 0x04000434 RID: 1076
		protected Label lblJobTitleTime;

		// Token: 0x04000435 RID: 1077
		protected Label lblUserTypeName;

		// Token: 0x04000436 RID: 1078
		protected Label lblUserStatus;

		// Token: 0x04000437 RID: 1079
		protected Label lblCurrentTeachingPeriod;

		// Token: 0x04000438 RID: 1080
		protected Label lblIsHeadteacher;

		// Token: 0x04000439 RID: 1081
		protected Label lblTeachingSubject;

		// Token: 0x0400043A RID: 1082
		protected Label lblClass;

		// Token: 0x0400043B RID: 1083
		protected Label lblIsSuperTeacher;

		// Token: 0x0400043C RID: 1084
		protected Label lblSubjectHeader;

		// Token: 0x0400043D RID: 1085
		protected Label lblEliteTeacher;

		// Token: 0x0400043E RID: 1086
		protected Label lblGPNC;

		// Token: 0x0400043F RID: 1087
		protected Label lblmbzz;

		// Token: 0x04000440 RID: 1088
		protected Label lbltgjs;

		// Token: 0x04000441 RID: 1089
		protected Label lblCountryAdminTName;

		// Token: 0x04000442 RID: 1090
		protected Label lblCountyPassTime;

		// Token: 0x04000443 RID: 1091
		protected Label lblIsPassCounty;

		// Token: 0x04000444 RID: 1092
		protected Label lblCountyPassComments;

		// Token: 0x04000445 RID: 1093
		protected Button Button1;

		// Token: 0x04000446 RID: 1094
		protected Button btnSH;

		// Token: 0x04000447 RID: 1095
		protected RadioButtonList rdlIsPass;

		// Token: 0x04000448 RID: 1096
		protected TextBox txtPassComments;

		// Token: 0x04000449 RID: 1097
		protected Button btnPost;

		// Token: 0x0400044A RID: 1098
		protected HiddenField HID;

		// Token: 0x0400044B RID: 1099
		protected HiddenField HURL;

		// Token: 0x0400044C RID: 1100
		protected Button btnCancel;
	}
}
