using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Text;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NPOI.HSSF.UserModel;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web
{
	// Token: 0x020001F3 RID: 499
	public class Encryption : Page
	{
		// Token: 0x06000E8F RID: 3727 RVA: 0x00132B1B File Offset: 0x00130D1B
		protected void Page_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x06000E90 RID: 3728 RVA: 0x00132B20 File Offset: 0x00130D20
		protected void Button1_Click(object sender, EventArgs e)
		{
			IList<YunEdu.Model.UserInfos> modelList = this.blluifo.GetModelList("");
			for (int i = 0; i < modelList.Count; i++)
			{
				this.modeluifo = modelList[i];
				this.modeluifo.Telephone = DESEncrypt.Encrypt(this.modeluifo.Telephone);
				this.modeluifo.IdCard = DESEncrypt.Encrypt(this.modeluifo.IdCard);
				this.modeluifo.MobilePhone = DESEncrypt.Encrypt(this.modeluifo.MobilePhone);
				this.modeluifo.Email = DESEncrypt.Encrypt(this.modeluifo.Email);
				this.blluifo.Update(this.modeluifo);
			}
		}

		// Token: 0x06000E91 RID: 3729 RVA: 0x00132BE0 File Offset: 0x00130DE0
		protected void Button2_Click(object sender, EventArgs e)
		{
			IList<YunEdu.Model.UserInfos> modelList = this.blluifo.GetModelList("");
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<ul>");
			for (int i = 0; i < modelList.Count; i++)
			{
				try
				{
					this.modeluifo = modelList[i];
					this.modeluifo.Telephone = DESEncrypt.Decrypt(this.modeluifo.Telephone);
					this.modeluifo.IdCard = DESEncrypt.Decrypt(this.modeluifo.IdCard);
					this.modeluifo.MobilePhone = DESEncrypt.Decrypt(this.modeluifo.MobilePhone);
					this.modeluifo.Email = DESEncrypt.Decrypt(this.modeluifo.Email);
					this.modeluifo.UserPwd = DESEncrypt.Decrypt(this.modeluifo.UserPwd);
					this.blluifo.Update(this.modeluifo);
				}
				catch (Exception ex)
				{
					stringBuilder.Append("<li>" + ex.Message + "</li>");
				}
			}
			stringBuilder.Append("</ul>");
			this.ltlMessage.Text = stringBuilder.ToString();
		}

		// Token: 0x06000E92 RID: 3730 RVA: 0x00132D1C File Offset: 0x00130F1C
		protected void Button3_Click(object sender, EventArgs e)
		{
			if (this.TextBox1.Text != "")
			{
				string text = this.TextBox1.Text;
				this.modeluifo = this.blluifo.GetModelList(" UserNo='" + text + "'")[0];
				string selectedValue;
				switch (selectedValue = this.DropDownList1.SelectedValue)
				{
				case "0":
					this.modeluifo.Telephone = DESEncrypt.Encrypt(this.modeluifo.Telephone);
					this.modeluifo.IdCard = DESEncrypt.Encrypt(this.modeluifo.IdCard);
					this.modeluifo.MobilePhone = DESEncrypt.Encrypt(this.modeluifo.MobilePhone);
					this.modeluifo.Email = DESEncrypt.Encrypt(this.modeluifo.Email);
					break;
				case "1":
					this.modeluifo.MobilePhone = DESEncrypt.Encrypt(this.modeluifo.MobilePhone);
					break;
				case "2":
					this.modeluifo.Telephone = DESEncrypt.Encrypt(this.modeluifo.Telephone);
					break;
				case "3":
					this.modeluifo.MobilePhone = DESEncrypt.Encrypt(this.modeluifo.MobilePhone);
					break;
				case "4":
					this.modeluifo.Email = DESEncrypt.Encrypt(this.modeluifo.Email);
					break;
				}
				this.blluifo.Update(this.modeluifo);
			}
		}

		// Token: 0x06000E93 RID: 3731 RVA: 0x00132F10 File Offset: 0x00131110
		protected void Button4_Click(object sender, EventArgs e)
		{
			if (this.TextBox1.Text != "")
			{
				string text = this.TextBox1.Text;
				this.modeluifo = this.blluifo.GetModelList(" UserNo='" + text + "'")[0];
				string selectedValue;
				switch (selectedValue = this.DropDownList1.SelectedValue)
				{
				case "0":
					this.modeluifo.Birthday = DESEncrypt.Decrypt(this.modeluifo.Birthday);
					this.modeluifo.Telephone = DESEncrypt.Decrypt(this.modeluifo.Telephone);
					this.modeluifo.IdCard = DESEncrypt.Decrypt(this.modeluifo.IdCard);
					this.modeluifo.MobilePhone = DESEncrypt.Decrypt(this.modeluifo.MobilePhone);
					this.modeluifo.Email = DESEncrypt.Decrypt(this.modeluifo.Email);
					break;
				case "1":
					this.modeluifo.MobilePhone = DESEncrypt.Decrypt(this.modeluifo.MobilePhone);
					break;
				case "2":
					this.modeluifo.Telephone = DESEncrypt.Decrypt(this.modeluifo.Telephone);
					break;
				case "3":
					this.modeluifo.MobilePhone = DESEncrypt.Decrypt(this.modeluifo.MobilePhone);
					break;
				case "4":
					this.modeluifo.Email = DESEncrypt.Decrypt(this.modeluifo.Email);
					break;
				}
				this.blluifo.Update(this.modeluifo);
			}
		}

		// Token: 0x06000E94 RID: 3732 RVA: 0x00133120 File Offset: 0x00131320
		protected void Button5_Click(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<ul>");
			int num = 0;
			foreach (object obj in GetRecordByPageOrder.GetListByVW("userinfos", 0, "UserInfoID,IdCard", "", "userno asc", null).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					string text = DESEncrypt.Decrypt(dataRow["IdCard"].ToString());
					string text2 = text.Substring(6, 4);
					string text3 = text.Substring(10, 2);
					string text4 = text.Substring(12, 2);
					string text5 = string.Concat(new string[]
					{
						text2,
						"-",
						text3,
						"-",
						text4
					});
					GetRecordByPageOrder.ExeSql(string.Concat(new string[]
					{
						"update userinfos set Birthday='",
						text5,
						"' where UserInfoID='",
						dataRow["UserInfoID"].ToString(),
						"'"
					}), null);
				}
				catch (Exception ex)
				{
					stringBuilder.Append("<li>" + ex.Message + "</li>");
				}
				num++;
			}
			stringBuilder.Append("</ul>");
			this.ltlMessage.Text = stringBuilder.ToString() + "<li>共计" + (num + 1).ToString() + "条记录处理</li>";
		}

		// Token: 0x06000E95 RID: 3733 RVA: 0x001332DC File Offset: 0x001314DC
		protected void Button6_Click(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<ul>");
			int num = 0;
			foreach (object obj in GetRecordByPageOrder.GetListByVW("userinfos", 0, "UserInfoID,IdCard", "", "userno asc", null).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					GetRecordByPageOrder.ExeSql(string.Concat(new string[]
					{
						"update userinfos set newcardid='",
						DESEncrypt.Decrypt(dataRow["IdCard"].ToString()),
						"' where UserInfoID='",
						dataRow["UserInfoID"].ToString(),
						"'"
					}), null);
				}
				catch (Exception ex)
				{
					stringBuilder.Append("<li>" + ex.Message + "</li>");
				}
				num++;
			}
			stringBuilder.Append("</ul>");
			this.ltlMessage.Text = stringBuilder.ToString() + "<li>共计" + (num + 1).ToString() + "条记录处理</li>";
		}

		// Token: 0x06000E96 RID: 3734 RVA: 0x0013343C File Offset: 0x0013163C
		protected void btnImport_Click(object sender, EventArgs e)
		{
			foreach (object obj in GetRecordByPageOrder.GetListByVW("UserInfos", 0, "*", " ColumnPath like '1|52|%' and UserNo not in (select UserNo from TIMS20120615.dbo.UserInfos where ColumnPath like '1|52|%') and IsPassSchool=1", "UserNo asc", ConfigurationManager.AppSettings["Else_Database"].ToString()).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				this.modelUserInfo.UserInfoID = Guid.NewGuid();
				this.modelUserInfo.UserNo = dataRow["UserNO"].ToString();
				MembershipUser membershipUser = Membership.GetUser(this.modelUserInfo.UserNo);
				if (membershipUser == null)
				{
					membershipUser = Membership.CreateUser(this.modelUserInfo.UserNo, DESEncrypt.Decrypt(dataRow["UserPwd"].ToString()));
					Roles.AddUserToRole(this.modelUserInfo.UserNo, "Teacher");
				}
				this.modelUserInfo.UserID = new Guid(membershipUser.ProviderUserKey.ToString());
				this.modelUserInfo.ColumnPath = dataRow["columnPath"].ToString();
				this.modelUserInfo.TName = dataRow["TName"].ToString();
				this.modelUserInfo.CengYongMing = dataRow["CengYongMing"].ToString();
				this.modelUserInfo.NameQuanPin = dataRow["NameQuanPin"].ToString();
				this.modelUserInfo.Sex = dataRow["Sex"].ToString();
				this.modelUserInfo.Birthday = dataRow["Birthday"].ToString();
				this.modelUserInfo.NationalID = int.Parse(dataRow["NationalID"].ToString());
				this.modelUserInfo.PoliticalID = int.Parse(dataRow["PoliticalID"].ToString());
				this.modelUserInfo.NativeID = dataRow["NativeID"].ToString();
				this.modelUserInfo.UserPhoto = dataRow["UserPhoto"].ToString();
				this.modelUserInfo.IdCard = dataRow["IdCard"].ToString();
				this.modelUserInfo.Telephone = dataRow["Telephone"].ToString();
				this.modelUserInfo.Email = dataRow["Email"].ToString();
				this.modelUserInfo.WorkingTime = new DateTime?(DateTime.Parse(dataRow["WorkingTime"].ToString()));
				this.modelUserInfo.QualificationID = int.Parse(dataRow["QualificationID"].ToString());
				this.modelUserInfo.GraduateSchool = dataRow["GraduateSchool"].ToString();
				this.modelUserInfo.GraduateTime = new DateTime?(DateTime.Parse(dataRow["GraduateTime"].ToString()));
				this.modelUserInfo.MajorName = dataRow["MajorName"].ToString();
				this.modelUserInfo.OtherQualificationID = new int?(int.Parse(dataRow["OtherQualificationID"].ToString()));
				this.modelUserInfo.OtherQualificationGetWay = new int?(int.Parse(dataRow["OtherQualificationGetWay"].ToString()));
				this.modelUserInfo.DegreeID = int.Parse(dataRow["DegreeID"].ToString());
				this.modelUserInfo.UserTypeID = int.Parse(dataRow["UserTypeID"].ToString());
				this.modelUserInfo.UserTypeName = dataRow["UserTypeName"].ToString();
				this.modelUserInfo.AsCurrentJobTime = new DateTime?(DateTime.Parse(dataRow["AsCurrentJobTime"].ToString()));
				this.modelUserInfo.IsGetHeadmasterZGZ = new bool?(bool.Parse(dataRow["IsGetHeadmasterZGZ"].ToString()));
				this.modelUserInfo.GetHeadmasterZGZTime = new DateTime?(DateTime.Parse(dataRow["GetHeadmasterZGZTime"].ToString()));
				this.modelUserInfo.HeadmasterCultivateCollege = dataRow["HeadmasterCultivateCollege"].ToString();
				this.modelUserInfo.IsGetHeadmasterAdvanceCultivateHGZ = new bool?(bool.Parse(dataRow["IsGetHeadmasterAdvanceCultivateHGZ"].ToString()));
				this.modelUserInfo.GetHeadmasterAdvanceCultivateHGZTime = new DateTime?(DateTime.Parse(dataRow["GetHeadmasterAdvanceCultivateHGZTime"].ToString()));
				this.modelUserInfo.HeadmasterAdvanceCultivateCollege = dataRow["HeadmasterAdvanceCultivateCollege"].ToString();
				this.modelUserInfo.IsPassSchool = bool.Parse(dataRow["IsPassSchool"].ToString());
				this.modelUserInfo.SchoolPassBy = new Guid(dataRow["SchoolPassBy"].ToString());
				this.modelUserInfo.SchoolPassTime = new DateTime?(DateTime.Parse(dataRow["SchoolPassTime"].ToString()));
				this.modelUserInfo.SchoolPassComments = dataRow["SchoolPassComments"].ToString();
				this.modelUserInfo.IsPassCounty = bool.Parse(dataRow["IsPassCounty"].ToString());
				this.modelUserInfo.CountyPassBy = new Guid(dataRow["CountyPassBy"].ToString());
				this.modelUserInfo.CountyPassTime = new DateTime?(DateTime.Parse(dataRow["CountyPassTime"].ToString()));
				this.modelUserInfo.CountyPassComments = dataRow["CountyPassComments"].ToString();
				this.modelUserInfo.IsPassCity = bool.Parse(dataRow["IsPassCity"].ToString());
				this.modelUserInfo.CitylPassTime = new DateTime?(DateTime.Parse(dataRow["CitylPassTime"].ToString()));
				this.modelUserInfo.CityPassBy = new Guid(dataRow["CityPassBy"].ToString());
				this.modelUserInfo.CityPassComments = dataRow["CityPassComments"].ToString();
				this.modelUserInfo.IsPassProvince = bool.Parse(dataRow["IsPassProvince"].ToString());
				this.modelUserInfo.ProvincePassBy = new Guid(dataRow["ProvincePassBy"].ToString());
				this.modelUserInfo.ProvincePassTime = new DateTime?(DateTime.Parse(dataRow["ProvincePassTime"].ToString()));
				this.modelUserInfo.ProvincePassComments = dataRow["ProvincePassComments"].ToString();
				this.modelUserInfo.IsDelete = bool.Parse(dataRow["IsDelete"].ToString());
				this.modelUserInfo.LastEditBy = new Guid(dataRow["LastEditBy"].ToString());
				this.modelUserInfo.LastEditDate = DateTime.Parse(dataRow["LastEditDate"].ToString());
				this.modelUserInfo.UserPwd = dataRow["UserPwd"].ToString();
				this.modelUserInfo.MobilePhone = dataRow["MobilePhone"].ToString();
				this.modelUserInfo.StudyDegreeID = new int?(int.Parse(dataRow["StudyDegreeID"].ToString()));
				this.modelUserInfo.StudyQualificationID = new int?(int.Parse(dataRow["StudyQualificationID"].ToString()));
				this.modelUserInfo.TeachingSubject = dataRow["TeachingSubject"].ToString();
				this.modelUserInfo.SubjectHeader = dataRow["SubjectHeader"].ToString();
				this.modelUserInfo.EliteTeacher = dataRow["EliteTeacher"].ToString();
				this.modelUserInfo.GPNCTeacher = bool.Parse(dataRow["GPNCTeacher"].ToString());
				this.modelUserInfo.MBZZTeacher = bool.Parse(dataRow["MBZZTeacher"].ToString());
				this.modelUserInfo.TGTeacher = bool.Parse(dataRow["TGTeacher"].ToString());
				this.modelUserInfo.IsEnabledEdit = new bool?(bool.Parse(dataRow["IsEnabledEdit"].ToString()));
				this.modelUserInfo.LastGraduateSchool = dataRow["LastGraduateSchool"].ToString();
				this.modelUserInfo.LastGraduateTime = new DateTime?(DateTime.Parse(dataRow["LastGraduateTime"].ToString()));
				this.modelUserInfo.LastMajorName = dataRow["LastMajorName"].ToString();
				this.modelUserInfo.ZGZType = dataRow["ZGZType"].ToString();
				this.modelUserInfo.FirstDegreeID = new int?(int.Parse(dataRow["FirstDegreeID"].ToString()));
				this.modelUserInfo.ColumnId = int.Parse(dataRow["ColumnId"].ToString());
				this.modelUserInfo.UserStatus = new int?(int.Parse(dataRow["UserStatus"].ToString()));
				this.modelUserInfo.UserInfoID = Guid.NewGuid();
				this.bllUserInfo.Add(this.modelUserInfo);
				foreach (object obj2 in GetRecordByPageOrder.GetListByVW("UserInfos_Teacher", 0, "*", "UserId='" + dataRow["userId"].ToString() + "'", "UserId asc", ConfigurationManager.AppSettings["Else_Database"].ToString()).Tables[0].Rows)
				{
					DataRow dataRow2 = (DataRow)obj2;
					this.modelUserInfoTeacher.UserID = new Guid(membershipUser.ProviderUserKey.ToString());
					this.modelUserInfoTeacher.IsGetZGZ = bool.Parse(dataRow2["IsGetZGZ"].ToString());
					this.modelUserInfoTeacher.GetZGZTime = dataRow2["GetZGZTime"].ToString();
					this.modelUserInfoTeacher.ZGZNo = dataRow2["ZGZNo"].ToString();
					this.modelUserInfoTeacher.IsHeadteacher = bool.Parse(dataRow2["IsHeadteacher"].ToString());
					this.modelUserInfoTeacher.AsHeadteacherTime = new DateTime?(DateTime.Parse(dataRow2["AsHeadteacherTime"].ToString()));
					this.modelUserInfoTeacher.IsSuperTeacher = bool.Parse(dataRow2["IsSuperTeacher"].ToString());
					this.modelUserInfoTeacher.AsSuperTeacherTime = new DateTime?(DateTime.Parse(dataRow2["AsSuperTeacherTime"].ToString()));
					this.modelUserInfoTeacher.CurrentTeachingPeriod = dataRow2["CurrentTeachingPeriod"].ToString();
					this.modelUserInfoTeacher.MainTeachingSubject = dataRow2["MainTeachingSubject"].ToString();
					this.modelUserInfoTeacher.OtherTeachingSubject = dataRow2["OtherTeachingSubject"].ToString();
					this.modelUserInfoTeacher.JobTitleID = int.Parse(dataRow2["JobTitleID"].ToString());
					this.modelUserInfoTeacher.JobEmployTime = new DateTime?(DateTime.Parse(dataRow2["JobEmployTime"].ToString()));
					this.modelUserInfoTeacher.ComputerRank = dataRow2["ComputerRank"].ToString();
					this.modelUserInfoTeacher.IsDelete = bool.Parse(dataRow2["IsDelete"].ToString());
					this.modelUserInfoTeacher.LastEditBy = new Guid(dataRow2["LastEditBy"].ToString());
					this.modelUserInfoTeacher.LastEditDate = DateTime.Parse(dataRow2["LastEditDate"].ToString());
					this.modelUserInfoTeacher.PinJobTtileId = new int?(int.Parse(dataRow2["PinJobTtileId"].ToString()));
					this.modelUserInfoTeacher.PinJobTitleTime = new DateTime?(DateTime.Parse(dataRow2["PinJobTitleTime"].ToString()));
					this.modelUserInfoTeacher.JobTitleTime = new DateTime?(DateTime.Parse(dataRow2["JobTitleTime"].ToString()));
					this.bllUserInfoTeacher.Add(this.modelUserInfoTeacher);
				}
			}
		}

		// Token: 0x06000E97 RID: 3735 RVA: 0x001340FC File Offset: 0x001322FC
		protected void Button7_Click(object sender, EventArgs e)
		{
			IList<YunEdu.Model.UserInfos> modelList = this.blluifo.GetModelList("newcardid like '%x%'");
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<ul>");
			for (int i = 0; i < modelList.Count; i++)
			{
				try
				{
					this.modeluifo = modelList[i];
					string text = DESEncrypt.Decrypt(this.modeluifo.IdCard);
					GetRecordByPageOrder.ExeSql(string.Concat(new string[]
					{
						"update userinfos set newcardid='",
						text.ToUpper(),
						"',idcard='",
						DESEncrypt.Encrypt(text.ToUpper()),
						"' where userid='",
						this.modeluifo.UserID.ToString(),
						"'"
					}), null);
				}
				catch (Exception ex)
				{
					stringBuilder.Append("<li>" + ex.Message + "</li>");
				}
			}
			stringBuilder.Append("</ul>");
			this.ltlMessage.Text = stringBuilder.ToString();
		}

		// Token: 0x06000E98 RID: 3736 RVA: 0x00134224 File Offset: 0x00132424
		protected void Button8_Click(object sender, EventArgs e)
		{
			foreach (object obj in GetRecordByPageOrder.GetListByVW(this.txtTmpTable.Text.Trim(), 0, "*", "", "", null).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				GetRecordByPageOrder.ExeSql(string.Concat(new string[]
				{
					"update ",
					this.txtTmpTable.Text.Trim(),
					" set 电话='",
					DESEncrypt.Decrypt(dataRow["电话"].ToString()),
					"',手机='",
					DESEncrypt.Decrypt(dataRow["手机"].ToString()),
					"' where 教师编号='",
					dataRow["教师编号"].ToString(),
					"'"
				}), null);
			}
		}

		// Token: 0x06000E99 RID: 3737 RVA: 0x00134340 File Offset: 0x00132540
		protected void Button9_Click(object sender, EventArgs e)
		{
			IList<YunEdu.Model.UserInfos> modelList = this.blluifo.GetModelList("userid not in (select userid from aspnet_Users where LEN(username)=18) and LEN(userno)=18");
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<ul>");
			for (int i = 0; i < modelList.Count; i++)
			{
				try
				{
					this.modeluifo = modelList[i];
					if (Membership.GetUser(this.modeluifo.UserNo) == null)
					{
						MembershipUser membershipUser = Membership.CreateUser(this.modeluifo.UserNo, DESEncrypt.Decrypt(this.modeluifo.UserPwd));
						if (membershipUser != null)
						{
							GetRecordByPageOrder.ExeSql(string.Concat(new string[]
							{
								"update userinfos set userid='",
								membershipUser.ProviderUserKey.ToString(),
								"' where userno='",
								this.modeluifo.UserNo,
								"'"
							}), null);
							stringBuilder.Append(string.Concat(new string[]
							{
								"<li>用户:",
								this.modeluifo.UserNo,
								"密码：",
								DESEncrypt.Decrypt(this.modeluifo.UserPwd),
								"成功创建!</li>"
							}));
							Roles.AddUserToRole(this.modeluifo.UserNo, "Teacher");
						}
					}
				}
				catch (Exception ex)
				{
					stringBuilder.Append("<li>" + ex.Message + "</li>");
				}
			}
			stringBuilder.Append("</ul>");
			this.ltlMessage.Text = stringBuilder.ToString();
		}

		// Token: 0x06000E9A RID: 3738 RVA: 0x001344E8 File Offset: 0x001326E8
		protected void Button10_Click(object sender, EventArgs e)
		{
			YunEdu.BLL.BM_Areas bm_Areas = new YunEdu.BLL.BM_Areas();
			YunEdu.Model.BM_Areas bm_Areas2 = new YunEdu.Model.BM_Areas();
			IList<YunEdu.Model.BM_Areas> modelList = bm_Areas.GetModelList("");
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<ul>");
			for (int i = 0; i < modelList.Count; i++)
			{
				try
				{
					bm_Areas2 = modelList[i];
					if (Membership.GetUser(bm_Areas2.UserName) == null)
					{
						MembershipUser membershipUser = Membership.CreateUser(bm_Areas2.UserName, bm_Areas2.AreaPwd);
						if (membershipUser != null)
						{
							stringBuilder.Append(string.Concat(new string[]
							{
								"<li>用户:",
								bm_Areas2.UserName,
								"密码：",
								bm_Areas2.AreaPwd,
								"成功创建!</li>"
							}));
							if (bm_Areas2.ColumnDepth == 3)
							{
								Roles.AddUserToRole(bm_Areas2.UserName, "CountyAdmin");
							}
							if (bm_Areas2.ColumnDepth == 4)
							{
								Roles.AddUserToRole(bm_Areas2.UserName, "SchoolAdmin");
							}
							if (bm_Areas2.ColumnDepth == 2)
							{
								Roles.AddUserToRole(bm_Areas2.UserName, "CityAdmin");
							}
						}
					}
				}
				catch (Exception ex)
				{
					stringBuilder.Append("<li>" + ex.Message + "</li>");
				}
			}
			stringBuilder.Append("</ul>");
			this.ltlMessage.Text = stringBuilder.ToString();
		}

		// Token: 0x06000E9B RID: 3739 RVA: 0x00134654 File Offset: 0x00132854
		protected void Button11_Click(object sender, EventArgs e)
		{
			IList<YunEdu.Model.UserInfos> modelList = this.blluifo.GetModelList(" userid not  in (select userid from UserInfos_Teacher)");
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<ul>");
			for (int i = 0; i < modelList.Count; i++)
			{
				try
				{
					this.modeluifo = modelList[i];
					YunEdu.BLL.UserInfos_Teacher userInfos_Teacher = new YunEdu.BLL.UserInfos_Teacher();
					userInfos_Teacher.Add(new YunEdu.Model.UserInfos_Teacher
					{
						UserID = this.modeluifo.UserID,
						IsGetZGZ = false,
						IsGetZGZ = false,
						GetZGZTime = "1990-01-01 00:00:00.000",
						ZGZNo = "",
						IsHeadteacher = false,
						AsHeadteacherTime = new DateTime?(DateTime.Parse("1990-01-01 00:00:00.000")),
						IsSuperTeacher = false,
						AsSuperTeacherTime = new DateTime?(DateTime.Parse("1990-01-01 00:00:00.000")),
						CurrentTeachingPeriod = "",
						MainTeachingSubject = "",
						OtherTeachingSubject = "",
						JobTitleID = 0,
						JobEmployTime = new DateTime?(DateTime.Parse("1990-01-01 00:00:00.000")),
						ComputerRank = "",
						IsDelete = false,
						LastEditDate = DateTime.Now,
						PinJobTitleTime = new DateTime?(DateTime.Parse("1990-01-01 00:00:00.000")),
						PinJobTtileId = new int?(0),
						JobTitleTime = new DateTime?(DateTime.Parse("1990-01-01 00:00:00.000"))
					});
				}
				catch (Exception ex)
				{
					stringBuilder.Append("<li>" + ex.Message + "</li>");
				}
			}
			stringBuilder.Append("</ul>");
			this.ltlMessage.Text = stringBuilder.ToString();
		}

		// Token: 0x06000E9C RID: 3740 RVA: 0x0013482C File Offset: 0x00132A2C
		protected void Button12_Click(object sender, EventArgs e)
		{
			DataTable dataTable = new DataTable();
			YunEdu.Model.BM_Areas bm_Areas = new YunEdu.Model.BM_Areas();
			YunEdu.Model.BM_Areas bm_Areas2 = new YunEdu.Model.BM_Areas();
			YunEdu.BLL.BM_Areas bm_Areas3 = new YunEdu.BLL.BM_Areas();
			dataTable.Columns.Add("地市");
			dataTable.Columns.Add("县区");
			dataTable.Columns.Add("学校");
			dataTable.Columns.Add("姓名");
			dataTable.Columns.Add("电话");
			dataTable.Columns.Add("邮件");
			foreach (object obj in GetRecordByPageOrder.GetListByVW("bm_areas", 0, "columnId,areaName,parentId", "ismb=0 and columndepth=4", "columnOrder asc", null).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					DataRow dataRow2 = dataTable.NewRow();
					dataRow2[2] = dataRow["areaName"].ToString();
					bm_Areas2 = bm_Areas3.GetModel(int.Parse(dataRow["parentId"].ToString()));
					if (bm_Areas2 != null)
					{
						dataRow2[1] = bm_Areas2.AreaName;
					}
					bm_Areas = bm_Areas3.GetModel(int.Parse(bm_Areas2.ParentID.ToString()));
					if (bm_Areas != null)
					{
						dataRow2[0] = bm_Areas.AreaName;
					}
					foreach (object obj2 in GetRecordByPageOrder.GetListByVW("userinfos", 0, "tname,mobilephone,columnId,email", "mobilephone<>'D46E8A4711DFAF65' and usertypeId=2 and usertypename='校长' and UserStatus=0  and birthday>'1960-1-1' and columnId=" + dataRow["columnId"].ToString(), "userno desc", null).Tables[0].Rows)
					{
						DataRow dataRow3 = (DataRow)obj2;
						dataRow2[3] = dataRow3["TName"].ToString();
						dataRow2[4] = DESEncrypt.Decrypt(dataRow3["mobilephone"].ToString());
						dataRow2[5] = DESEncrypt.Decrypt(dataRow3["email"].ToString());
					}
					dataTable.Rows.Add(dataRow2);
				}
				catch (Exception ex)
				{
					this.sb.Append("<li>" + ex.Message + dataRow["columnId"].ToString() + "</li>");
				}
			}
			if (dataTable.Rows.Count > 0)
			{
				string str = DESEncrypt.Decrypt(base.Request.Cookies["UserName"].Value);
				string text = ConfigHelper.GetConfigString("FileFolder") + DESEncrypt.Encrypt(str + "初始信息") + ".xls";
				string strFileName = base.Server.MapPath(text);
				Encryption.ExportEasy(dataTable, strFileName);
				this.excelUrl.Text = "下载地址，请点击链接地址或点击鼠标右键后选择<目标另存为>下载";
				this.excelUrl.NavigateUrl = text;
				MessageBox.Show(this, "生成成功，请点击按钮下的链接地址下载！");
				return;
			}
			MessageBox.Show(this, "还没教师信息！");
		}

		// Token: 0x06000E9D RID: 3741 RVA: 0x00134BA4 File Offset: 0x00132DA4
		public static void ExportEasy(DataTable dtSource, string strFileName)
		{
			HSSFWorkbook hssfworkbook = new HSSFWorkbook();
			HSSFSheet hssfsheet = (HSSFSheet)hssfworkbook.CreateSheet();
			HSSFRow hssfrow = (HSSFRow)hssfsheet.CreateRow(0);
			foreach (object obj in dtSource.Columns)
			{
				DataColumn dataColumn = (DataColumn)obj;
				hssfrow.CreateCell(dataColumn.Ordinal).SetCellValue(dataColumn.ColumnName);
			}
			for (int i = 0; i < dtSource.Rows.Count; i++)
			{
				hssfrow = (HSSFRow)hssfsheet.CreateRow(i + 1);
				for (int j = 0; j < dtSource.Columns.Count; j++)
				{
					hssfrow.CreateCell(j).SetCellValue(dtSource.Rows[i][j].ToString());
				}
			}
			using (new MemoryStream())
			{
				using (FileStream fileStream = new FileStream(strFileName, FileMode.Create, FileAccess.Write))
				{
					hssfworkbook.Write(fileStream);
				}
			}
		}

		// Token: 0x06000E9E RID: 3742 RVA: 0x00134CEC File Offset: 0x00132EEC
		protected void Button13_Click(object sender, EventArgs e)
		{
			DataTable dataTable = new DataTable();
			YunEdu.Model.BM_Areas bm_Areas = new YunEdu.Model.BM_Areas();
			YunEdu.Model.BM_Areas bm_Areas2 = new YunEdu.Model.BM_Areas();
			YunEdu.BLL.BM_Areas bm_Areas3 = new YunEdu.BLL.BM_Areas();
			dataTable.Columns.Add("地市");
			dataTable.Columns.Add("县区");
			dataTable.Columns.Add("学校");
			dataTable.Columns.Add("姓名");
			dataTable.Columns.Add("电话");
			dataTable.Columns.Add("邮件");
			foreach (object obj in GetRecordByPageOrder.GetListByVW("bm_areas", 0, "columnId,areaName,parentId", "ismb=0 and columndepth=4", "columnOrder asc", null).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					DataRow dataRow2 = dataTable.NewRow();
					dataRow2[2] = dataRow["areaName"].ToString();
					bm_Areas2 = bm_Areas3.GetModel(int.Parse(dataRow["parentId"].ToString()));
					if (bm_Areas2 != null)
					{
						dataRow2[1] = bm_Areas2.AreaName;
					}
					bm_Areas = bm_Areas3.GetModel(int.Parse(bm_Areas2.ParentID.ToString()));
					if (bm_Areas != null)
					{
						dataRow2[0] = bm_Areas.AreaName;
					}
					foreach (object obj2 in GetRecordByPageOrder.GetListByVW("userinfos", 0, "tname,mobilephone,columnId,email", "mobilephone<>'D46E8A4711DFAF65' and (EliteTeacher like '%2%' or EliteTeacher like '%3%' or EliteTeacher like '%4%' or  EliteTeacher like '%5%') and UserStatus=0   and columnId=" + dataRow["columnId"].ToString(), "userno desc", null).Tables[0].Rows)
					{
						DataRow dataRow3 = (DataRow)obj2;
						dataRow2[3] = dataRow3["TName"].ToString();
						dataRow2[4] = DESEncrypt.Decrypt(dataRow3["mobilephone"].ToString());
						dataRow2[5] = DESEncrypt.Decrypt(dataRow3["email"].ToString());
						dataTable.Rows.Add(dataRow2);
					}
				}
				catch (Exception ex)
				{
					this.sb.Append("<li>" + ex.Message + dataRow["columnId"].ToString() + "</li>");
				}
			}
			if (dataTable.Rows.Count > 0)
			{
				string str = DESEncrypt.Decrypt(base.Request.Cookies["UserName"].Value);
				string text = ConfigHelper.GetConfigString("FileFolder") + DESEncrypt.Encrypt(str + "初始信息") + ".xls";
				string strFileName = base.Server.MapPath(text);
				Encryption.ExportEasy(dataTable, strFileName);
				this.excelUrl.Text = "下载地址，请点击链接地址或点击鼠标右键后选择<目标另存为>下载";
				this.excelUrl.NavigateUrl = text;
				MessageBox.Show(this, "生成成功，请点击按钮下的链接地址下载！");
				return;
			}
			MessageBox.Show(this, "还没教师信息！");
		}

		// Token: 0x06000E9F RID: 3743 RVA: 0x00135064 File Offset: 0x00133264
		protected void Button14_Click(object sender, EventArgs e)
		{
			DataTable dataTable = new DataTable();
			YunEdu.Model.BM_Areas bm_Areas = new YunEdu.Model.BM_Areas();
			new YunEdu.Model.BM_Areas();
			YunEdu.BLL.BM_Areas bm_Areas2 = new YunEdu.BLL.BM_Areas();
			dataTable.Columns.Add("地市");
			dataTable.Columns.Add("县区");
			dataTable.Columns.Add("人数");
			foreach (object obj in GetRecordByPageOrder.GetListByVW("bm_areas", 0, "columnId,areaName,parentId,columnPath", "columndepth<=3", "columnOrder asc", null).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					DataRow dataRow2 = dataTable.NewRow();
					dataRow2[1] = dataRow["areaName"].ToString();
					bm_Areas = bm_Areas2.GetModel(int.Parse(dataRow["parentId"].ToString()));
					if (bm_Areas != null)
					{
						dataRow2[0] = bm_Areas.AreaName;
					}
					dataRow2[2] = GetRecordByPageOrder.GetCount("userinfos", string.Concat(new string[]
					{
						"UserStatus=0 and IsMinBan=0 and IsDelete=0 and (columnId=",
						dataRow["columnid"].ToString(),
						" or columnpath like '",
						dataRow["columnpath"].ToString(),
						"|%')"
					}), null).ToString();
					dataTable.Rows.Add(dataRow2);
				}
				catch (Exception ex)
				{
					this.sb.Append("<li>" + ex.Message + dataRow["columnId"].ToString() + "</li>");
				}
			}
			if (dataTable.Rows.Count > 0)
			{
				string text = "/userfiles/temp/分县区统计教师数.xls";
				string strFileName = base.Server.MapPath(text);
				Encryption.ExportEasy(dataTable, strFileName);
				this.excelUrl.Text = "分县区统计教师数下载地址，请点击链接地址或点击鼠标右键后选择<目标另存为>下载";
				this.excelUrl.NavigateUrl = text;
				MessageBox.Show(this, "分县区统计教师数生成成功，请点击按钮下的链接地址下载！");
				return;
			}
			MessageBox.Show(this, "还没教师信息！");
		}

		// Token: 0x06000EA0 RID: 3744 RVA: 0x001352B8 File Offset: 0x001334B8
		protected void Button15_Click(object sender, EventArgs e)
		{
			DataTable dataTable = new DataTable();
			YunEdu.Model.BM_Areas bm_Areas = new YunEdu.Model.BM_Areas();
			YunEdu.Model.BM_Areas bm_Areas2 = new YunEdu.Model.BM_Areas();
			YunEdu.Model.BM_Areas bm_Areas3 = new YunEdu.Model.BM_Areas();
			YunEdu.BLL.BM_Areas bm_Areas4 = new YunEdu.BLL.BM_Areas();
			dataTable.Columns.Add("地市");
			dataTable.Columns.Add("县区");
			dataTable.Columns.Add("学校");
			dataTable.Columns.Add("姓名");
			dataTable.Columns.Add("身份证号");
			dataTable.Columns.Add("教师编号");
			foreach (object obj in GetRecordByPageOrder.GetListByVW("userinfos", 0, "tname,mobilephone,columnId,email,userno,newcardId", "userid in (select userid from  Train_Users where ProjectId='9e51227b-2a8a-4a69-adff-ddaa2d158065' and Achievement='优秀')", "userno desc", null).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				DataRow dataRow2 = dataTable.NewRow();
				bm_Areas3 = bm_Areas4.GetModel(int.Parse(dataRow["columnId"].ToString()));
				if (bm_Areas3 != null)
				{
					dataRow2[2] = bm_Areas3.AreaName;
				}
				bm_Areas2 = bm_Areas4.GetModel(int.Parse(bm_Areas3.ParentID.ToString()));
				if (bm_Areas2 != null)
				{
					dataRow2[1] = bm_Areas2.AreaName;
				}
				bm_Areas = bm_Areas4.GetModel(int.Parse(bm_Areas2.ParentID.ToString()));
				if (bm_Areas != null)
				{
					dataRow2[0] = bm_Areas.AreaName;
				}
				dataRow2[3] = dataRow["TName"].ToString();
				dataRow2[4] = dataRow["NewCardId"].ToString();
				dataRow2[5] = dataRow["UserNo"].ToString();
				dataTable.Rows.Add(dataRow2);
			}
			if (dataTable.Rows.Count > 0)
			{
				string str = DESEncrypt.Decrypt(base.Request.Cookies["UserName"].Value);
				string text = ConfigHelper.GetConfigString("FileFolder") + DESEncrypt.Encrypt(str + "初始信息") + ".xls";
				string strFileName = base.Server.MapPath(text);
				Encryption.ExportEasy(dataTable, strFileName);
				this.excelUrl.Text = "下载地址，请点击链接地址或点击鼠标右键后选择<目标另存为>下载";
				this.excelUrl.NavigateUrl = text;
				MessageBox.Show(this, "生成成功，请点击按钮下的链接地址下载！");
				return;
			}
			MessageBox.Show(this, "还没教师信息！");
		}

		// Token: 0x06000EA1 RID: 3745 RVA: 0x00135568 File Offset: 0x00133768
		protected void Button16_Click(object sender, EventArgs e)
		{
			DataTable dataTable = new DataTable();
			YunEdu.Model.BM_Areas bm_Areas = new YunEdu.Model.BM_Areas();
			YunEdu.Model.BM_Areas bm_Areas2 = new YunEdu.Model.BM_Areas();
			YunEdu.Model.UserInfos_Teacher userInfos_Teacher = new YunEdu.Model.UserInfos_Teacher();
			YunEdu.BLL.UserInfos_Teacher userInfos_Teacher2 = new YunEdu.BLL.UserInfos_Teacher();
			YunEdu.BLL.BM_Areas bm_Areas3 = new YunEdu.BLL.BM_Areas();
			dataTable.Columns.Add("地市");
			dataTable.Columns.Add("县区");
			dataTable.Columns.Add("学校");
			dataTable.Columns.Add("姓名");
			dataTable.Columns.Add("编号");
			dataTable.Columns.Add("任教层次");
			dataTable.Columns.Add("性别");
			dataTable.Columns.Add("出生年月");
			dataTable.Columns.Add("第一学历");
			dataTable.Columns.Add("第一学历专业");
			dataTable.Columns.Add("最高学历");
			dataTable.Columns.Add("最高学历专业");
			dataTable.Columns.Add("学位");
			dataTable.Columns.Add("民办否");
			dataTable.Columns.Add("骨干教师");
			dataTable.Columns.Add("学科带头人");
			dataTable.Columns.Add("评的职称");
			dataTable.Columns.Add("聘的职称");
			foreach (object obj in GetRecordByPageOrder.GetListByVW("bm_areas", 0, "columnId,areaName,parentId", "columndepth=4 and ColumnPath like '1|127|133|%'", "columnOrder asc", null).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					foreach (object obj2 in GetRecordByPageOrder.GetListByVW("userinfos", 0, "userid,tname,userno,mobilephone,columnId,email,IsMinBan,sex,Birthday,FirstDegreeID,MajorName,QualificationID,LastMajorName,DegreeID,EliteTeacher,SubjectHeader", "UserStatus=0  and columnId=" + dataRow["columnId"].ToString(), "userno desc", null).Tables[0].Rows)
					{
						DataRow dataRow2 = (DataRow)obj2;
						DataRow dataRow3 = dataTable.NewRow();
						dataRow3[2] = dataRow["areaName"].ToString();
						bm_Areas2 = bm_Areas3.GetModel(int.Parse(dataRow["parentId"].ToString()));
						if (bm_Areas2 != null)
						{
							dataRow3[1] = bm_Areas2.AreaName;
						}
						bm_Areas = bm_Areas3.GetModel(int.Parse(bm_Areas2.ParentID.ToString()));
						if (bm_Areas != null)
						{
							dataRow3[0] = bm_Areas.AreaName;
						}
						dataRow3[3] = dataRow2["TName"].ToString();
						dataRow3[4] = dataRow2["userno"].ToString();
						dataRow3[6] = dataRow2["sex"].ToString();
						dataRow3[7] = dataRow2["Birthday"].ToString();
						dataRow3[8] = dataRow2["FirstDegreeID"].ToString();
						dataRow3[9] = dataRow2["MajorName"].ToString();
						dataRow3[10] = dataRow2["QualificationID"].ToString();
						dataRow3[11] = dataRow2["LastMajorName"].ToString();
						dataRow3[12] = dataRow2["DegreeID"].ToString();
						dataRow3[13] = dataRow2["IsMinBan"].ToString();
						dataRow3[14] = dataRow2["EliteTeacher"].ToString();
						dataRow3[15] = dataRow2["SubjectHeader"].ToString();
						userInfos_Teacher = userInfos_Teacher2.GetModel(new Guid(dataRow2["UserId"].ToString()));
						if (userInfos_Teacher != null)
						{
							dataRow3[5] = userInfos_Teacher.CurrentTeachingPeriod;
							dataRow3[16] = userInfos_Teacher.PinJobTtileId.ToString();
							dataRow3[17] = userInfos_Teacher.JobTitleID.ToString();
						}
						dataTable.Rows.Add(dataRow3);
					}
				}
				catch (Exception)
				{
					throw;
				}
			}
			if (dataTable.Rows.Count > 0)
			{
				string str = DESEncrypt.Decrypt(base.Request.Cookies["UserName"].Value);
				string text = ConfigHelper.GetConfigString("FileFolder") + DESEncrypt.Encrypt(str + "初始信息") + ".xls";
				string strFileName = base.Server.MapPath(text);
				Encryption.ExportEasy(dataTable, strFileName);
				this.excelUrl.Text = "下载地址，请点击链接地址或点击鼠标右键后选择<目标另存为>下载";
				this.excelUrl.NavigateUrl = text;
				MessageBox.Show(this, "生成成功，请点击按钮下的链接地址下载！");
				return;
			}
			MessageBox.Show(this, "还没教师信息！");
		}

		// Token: 0x06000EA2 RID: 3746 RVA: 0x00135AD0 File Offset: 0x00133CD0
		protected void Button17_Click(object sender, EventArgs e)
		{
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("姓名");
			dataTable.Columns.Add("电话");
			dataTable.Columns.Add("邮件");
			foreach (object obj in GetRecordByPageOrder.GetListByVW("userinfos", 0, "tname,mobilephone,email", "TGTeacher=1 and UserStatus=0 and WorkingTime<'2011-09-01 00:00:00.000'", "userno desc", null).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					DataRow dataRow2 = dataTable.NewRow();
					dataRow2[0] = dataRow["TName"].ToString();
					dataRow2[1] = DESEncrypt.Decrypt(dataRow["mobilephone"].ToString(), "taozhi");
					dataRow2[2] = DESEncrypt.Decrypt(dataRow["email"].ToString(), "taozhi");
					dataTable.Rows.Add(dataRow2);
				}
				catch (Exception)
				{
				}
			}
			if (dataTable.Rows.Count > 0)
			{
				string text = ConfigHelper.GetConfigString("FileFolder") + DESEncrypt.Encrypt("初始信息") + ".xls";
				string strFileName = base.Server.MapPath(text);
				Encryption.ExportEasy(dataTable, strFileName);
				this.excelUrl.Text = "下载地址，请点击链接地址或点击鼠标右键后选择<目标另存为>下载";
				this.excelUrl.NavigateUrl = text;
				MessageBox.Show(this, "生成成功，请点击按钮下的链接地址下载！");
				return;
			}
			MessageBox.Show(this, "还没教师信息！");
		}

		// Token: 0x06000EA3 RID: 3747 RVA: 0x00135C80 File Offset: 0x00133E80
		protected void Button18_Click(object sender, EventArgs e)
		{
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("姓名");
			dataTable.Columns.Add("电话");
			dataTable.Columns.Add("邮件");
			foreach (object obj in GetRecordByPageOrder.GetListByVW("Cms_Sites_Users", 0, "cnname,telephone,email", "CreateDate>'2012-12-23 00:00:00' and telephone<>'D46E8A4711DFAF65' and UserId in (select top 1000 UserId from dbo.Res_Resources where UserId<>'00000000-0000-0000-0000-000000000000' order by ClickNum desc)", "username desc", "Server=117.41.251.248;Database=jxteacher2012;User ID=jxteacherTest;Password=jxteacher13970935585#;").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					DataRow dataRow2 = dataTable.NewRow();
					dataRow2[0] = dataRow["cnname"].ToString();
					dataRow2[1] = DESEncrypt.Decrypt(dataRow["telephone"].ToString(), "taozhi");
					if (!dataRow["email"].ToString().Equals(""))
					{
						dataRow2[2] = DESEncrypt.Decrypt(dataRow["email"].ToString(), "taozhi");
					}
					else
					{
						dataRow2[2] = "";
					}
					dataTable.Rows.Add(dataRow2);
				}
				catch (Exception)
				{
				}
			}
			if (dataTable.Rows.Count > 0)
			{
				string text = ConfigHelper.GetConfigString("FileFolder") + DESEncrypt.Encrypt("初始信息") + ".xls";
				string strFileName = base.Server.MapPath(text);
				Encryption.ExportEasy(dataTable, strFileName);
				this.excelUrl.Text = "下载地址，请点击链接地址或点击鼠标右键后选择<目标另存为>下载";
				this.excelUrl.NavigateUrl = text;
				MessageBox.Show(this, "生成成功，请点击按钮下的链接地址下载！");
				return;
			}
			MessageBox.Show(this, "还没教师信息！");
		}

		// Token: 0x06000EA4 RID: 3748 RVA: 0x00135E60 File Offset: 0x00134060
		protected void Button19_Click(object sender, EventArgs e)
		{
			DataTable dataTable = new DataTable();
			YunEdu.Model.BM_Areas bm_Areas = new YunEdu.Model.BM_Areas();
			YunEdu.Model.BM_Areas bm_Areas2 = new YunEdu.Model.BM_Areas();
			YunEdu.BLL.BM_Areas bm_Areas3 = new YunEdu.BLL.BM_Areas();
			dataTable.Columns.Add("地市");
			dataTable.Columns.Add("县区");
			dataTable.Columns.Add("学校");
			dataTable.Columns.Add("姓名");
			dataTable.Columns.Add("电话");
			dataTable.Columns.Add("邮件");
			dataTable.Columns.Add("是否特级");
			dataTable.Columns.Add("是否省学科带头人");
			dataTable.Columns.Add("是否省骨干老师");
			dataTable.Columns.Add("类型");
			dataTable.Columns.Add("第一学历");
			dataTable.Columns.Add("第一学历学校");
			dataTable.Columns.Add("第一学历专业");
			dataTable.Columns.Add("最高学历");
			dataTable.Columns.Add("最高学历学校");
			dataTable.Columns.Add("最高学历专业");
			dataTable.Columns.Add("教师编号");
			foreach (object obj in GetRecordByPageOrder.GetListByVW("vw_teacherInfo_Areas", 0, "*", "(IsSuperTeacher=1 or SubjectHeader like '%2%' or EliteTeacher  like '%2%' or SubjectHeader like '%3%' or EliteTeacher  like '%3%' or SubjectHeader like '%4%' or EliteTeacher  like '%4%') and  (GraduateSchool='江西师大' or GraduateSchool='江西师范大学' or LastGraduateSchool='江西师大' or LastGraduateSchool='江西师范大学') and (GraduateTime>='2005-1-1 00:01' or LastGraduateTime>='2005-1-1 00:01')", "userno asc", null).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					DataRow dataRow2 = dataTable.NewRow();
					dataRow2[2] = dataRow["areaName"].ToString();
					bm_Areas2 = bm_Areas3.GetModel(int.Parse(dataRow["parentId"].ToString()));
					if (bm_Areas2 != null)
					{
						dataRow2[1] = bm_Areas2.AreaName;
					}
					bm_Areas = bm_Areas3.GetModel(int.Parse(bm_Areas2.ParentID.ToString()));
					if (bm_Areas != null)
					{
						dataRow2[0] = bm_Areas.AreaName;
					}
					dataRow2[3] = dataRow["TName"].ToString();
					dataRow2[4] = DESEncrypt.Decrypt(dataRow["mobilephone"].ToString());
					dataRow2[5] = DESEncrypt.Decrypt(dataRow["email"].ToString());
					if (bool.Parse(dataRow["IsSuperTeacher"].ToString()))
					{
						dataRow2[6] = "是";
					}
					else
					{
						dataRow2[6] = "否";
					}
					if (dataRow["SubjectHeader"].ToString().Contains("2"))
					{
						dataRow2[7] = "是";
					}
					else
					{
						dataRow2[7] = "否";
					}
					if (dataRow["EliteTeacher"].ToString().Contains("2"))
					{
						dataRow2[8] = "是";
					}
					else
					{
						dataRow2[8] = "否";
					}
					dataRow2[9] = dataRow["UserTypeName"].ToString();
					if (!string.IsNullOrEmpty(dataRow["FirstDegreeID"].ToString()))
					{
						string a;
						if ((a = dataRow["FirstDegreeID"].ToString()) != null)
						{
							if (a == "4")
							{
								dataRow2[10] = "大专";
								goto IL_3DD;
							}
							if (a == "5")
							{
								dataRow2[10] = "本科";
								goto IL_3DD;
							}
							if (a == "6")
							{
								dataRow2[10] = "研究生";
								goto IL_3DD;
							}
							if (a == "7")
							{
								dataRow2[10] = "博士";
								goto IL_3DD;
							}
						}
						dataRow2[10] = "大专以下";
					}
					else
					{
						dataRow2[10] = "";
					}
					IL_3DD:
					dataRow2[11] = dataRow["GraduateSchool"].ToString();
					dataRow2[12] = dataRow["MajorName"].ToString();
					if (!string.IsNullOrEmpty(dataRow["QualificationID"].ToString()))
					{
						string a2;
						if ((a2 = dataRow["QualificationID"].ToString()) != null)
						{
							if (a2 == "4")
							{
								dataRow2[13] = "大专";
								goto IL_4DA;
							}
							if (a2 == "5")
							{
								dataRow2[13] = "本科";
								goto IL_4DA;
							}
							if (a2 == "6")
							{
								dataRow2[13] = "研究生";
								goto IL_4DA;
							}
							if (a2 == "7")
							{
								dataRow2[13] = "博士";
								goto IL_4DA;
							}
						}
						dataRow2[13] = "大专以下";
					}
					else
					{
						dataRow2[13] = "";
					}
					IL_4DA:
					dataRow2[14] = dataRow["LastGraduateSchool"].ToString();
					dataRow2[15] = dataRow["LastMajorName"].ToString();
					dataRow2[16] = dataRow["UserNo"].ToString();
					dataTable.Rows.Add(dataRow2);
				}
				catch (Exception ex)
				{
					this.sb.Append("<li>" + ex.Message + "</li>");
				}
			}
			if (dataTable.Rows.Count > 0)
			{
				string text = base.Server.MapPath("/userfiles/temp/特级学科带头人骨干老师.xls");
				string strFileName = text;
				Encryption.ExportEasy(dataTable, strFileName);
				this.excelUrl.Text = "下载地址，请点击链接地址或点击鼠标右键后选择<目标另存为>下载";
				this.excelUrl.NavigateUrl = text;
				MessageBox.Show(this, "生成成功，请点击按钮下的链接地址下载！");
				return;
			}
			MessageBox.Show(this, "还没教师信息！");
		}

		// Token: 0x06000EA5 RID: 3749 RVA: 0x00136484 File Offset: 0x00134684
		protected void Button20_Click(object sender, EventArgs e)
		{
			DataTable dataTable = new DataTable();
			YunEdu.Model.BM_Areas bm_Areas = new YunEdu.Model.BM_Areas();
			YunEdu.Model.BM_Areas bm_Areas2 = new YunEdu.Model.BM_Areas();
			new YunEdu.Model.UserInfos_Teacher();
			new YunEdu.BLL.UserInfos_Teacher();
			YunEdu.BLL.BM_Areas bm_Areas3 = new YunEdu.BLL.BM_Areas();
			dataTable.Columns.Add("地市");
			dataTable.Columns.Add("县区");
			dataTable.Columns.Add("学校");
			dataTable.Columns.Add("学科");
			dataTable.Columns.Add("姓名");
			dataTable.Columns.Add("性别");
			dataTable.Columns.Add("年龄");
			dataTable.Columns.Add("民族");
			dataTable.Columns.Add("职务");
			dataTable.Columns.Add("职称");
			dataTable.Columns.Add("学历");
			dataTable.Columns.Add("教龄");
			dataTable.Columns.Add("专业");
			dataTable.Columns.Add("手机");
			dataTable.Columns.Add("邮箱");
			dataTable.Columns.Add("主要奖励");
			dataTable.Columns.Add("承担培训任务经历");
			dataTable.Columns.Add("身份证号");
			foreach (object obj in GetRecordByPageOrder.GetListByVW("bm_areas", 0, "columnId,areaName,parentId,columnpath", "columndepth=3", "columnOrder asc", null).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					foreach (object obj2 in GetRecordByPageOrder.GetListByVW("vw_userinfos", 20, "*", "(EliteTeacher like '%4%') and teachingSubject like '%小学英语%' and userstatus=0 and  columnpath like '" + dataRow["columnpath"].ToString() + "|%'", " newid() desc", null).Tables[0].Rows)
					{
						DataRow dataRow2 = (DataRow)obj2;
						DataRow dataRow3 = dataTable.NewRow();
						dataRow3[1] = dataRow["areaName"].ToString();
						bm_Areas2 = bm_Areas3.GetModel(int.Parse(dataRow["parentId"].ToString()));
						if (bm_Areas2 != null)
						{
							dataRow3[0] = bm_Areas2.AreaName;
						}
						bm_Areas = bm_Areas3.GetModel(int.Parse(dataRow2["columnId"].ToString()));
						if (bm_Areas != null)
						{
							dataRow3[2] = bm_Areas.AreaName;
						}
						dataRow3[3] = "小学英语";
						dataRow3[4] = dataRow2["TName"].ToString();
						dataRow3[5] = dataRow2["sex"].ToString();
						try
						{
							dataRow3[6] = DateTime.Now.Year - DateTime.Parse(dataRow2["Birthday"].ToString()).Year;
						}
						catch (Exception)
						{
						}
						dataRow3[7] = dataRow2["NationalId"];
						dataRow3[8] = dataRow2["usertypeName"].ToString();
						dataRow3[9] = dataRow2["JobTitleID"].ToString();
						dataRow3[10] = dataRow2["QualificationID"].ToString();
						try
						{
							dataRow3[11] = DateTime.Now.Year - DateTime.Parse(dataRow2["WorkingTime"].ToString()).Year;
						}
						catch (Exception)
						{
						}
						dataRow3[12] = dataRow2["LastMajorName"].ToString();
						try
						{
							dataRow3[13] = DESEncrypt.Decrypt(dataRow2["mobilephone"].ToString());
							dataRow3[14] = DESEncrypt.Decrypt(dataRow2["email"].ToString());
						}
						catch (Exception)
						{
							dataRow3[13] = "";
							dataRow3[14] = "";
						}
						try
						{
							dataRow3["身份证号"] = DESEncrypt.Decrypt(dataRow2["IdCard"].ToString());
						}
						catch (Exception)
						{
							dataRow3["身份证号"] = "";
						}
						dataTable.Rows.Add(dataRow3);
					}
				}
				catch (Exception)
				{
					throw;
				}
			}
			if (dataTable.Rows.Count > 0)
			{
				string text = ConfigHelper.GetConfigString("FileFolder") + "tmp_" + DateTime.Now.ToString().Replace(":", "_").Replace(" ", "") + ".xls";
				string strFileName = base.Server.MapPath(text);
				Encryption.ExportEasy(dataTable, strFileName);
				this.excelUrl.Text = "下载地址，请点击链接地址或点击鼠标右键后选择<目标另存为>下载";
				this.excelUrl.NavigateUrl = text;
				MessageBox.Show(this, "生成成功，请点击按钮下的链接地址下载！");
				return;
			}
			MessageBox.Show(this, "还没教师信息！");
		}

		// Token: 0x06000EA6 RID: 3750 RVA: 0x00136A8C File Offset: 0x00134C8C
		protected void Button21_Click(object sender, EventArgs e)
		{
			foreach (object obj in GetRecordByPageOrder.GetListByVW("userinfos", 0, "userid,userno,userpwd", "UserPwd='CA4624552BD2F717'", "userid asc", null).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				Random random = new Random();
				string text = random.Next(100000, 999999).ToString();
				string text2 = DESEncrypt.Encrypt(text, "taozhi");
				YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
				aspnet_Users.ResetPassword(dataRow["userno"].ToString(), text);
				GetRecordByPageOrder.ExeSql(string.Concat(new string[]
				{
					"update userinfos set userpwd='",
					text2,
					"' where userid='",
					dataRow["userid"].ToString(),
					"'"
				}), null);
			}
		}

		// Token: 0x04001EED RID: 7917
		private YunEdu.BLL.UserInfos blluifo = new YunEdu.BLL.UserInfos();

		// Token: 0x04001EEE RID: 7918
		private YunEdu.Model.UserInfos modeluifo = new YunEdu.Model.UserInfos();

		// Token: 0x04001EEF RID: 7919
		private YunEdu.BLL.UserInfos bllUserInfo = new YunEdu.BLL.UserInfos();

		// Token: 0x04001EF0 RID: 7920
		private YunEdu.Model.UserInfos modelUserInfo = new YunEdu.Model.UserInfos();

		// Token: 0x04001EF1 RID: 7921
		private YunEdu.BLL.UserInfos_Teacher bllUserInfoTeacher = new YunEdu.BLL.UserInfos_Teacher();

		// Token: 0x04001EF2 RID: 7922
		private YunEdu.Model.UserInfos_Teacher modelUserInfoTeacher = new YunEdu.Model.UserInfos_Teacher();

		// Token: 0x04001EF3 RID: 7923
		private StringBuilder sb = new StringBuilder();

		// Token: 0x04001EF4 RID: 7924
		protected HtmlForm form1;

		// Token: 0x04001EF5 RID: 7925
		protected Button Button1;

		// Token: 0x04001EF6 RID: 7926
		protected Button Button2;

		// Token: 0x04001EF7 RID: 7927
		protected TextBox TextBox1;

		// Token: 0x04001EF8 RID: 7928
		protected DropDownList DropDownList1;

		// Token: 0x04001EF9 RID: 7929
		protected Button Button3;

		// Token: 0x04001EFA RID: 7930
		protected Button Button4;

		// Token: 0x04001EFB RID: 7931
		protected Button Button5;

		// Token: 0x04001EFC RID: 7932
		protected Button Button6;

		// Token: 0x04001EFD RID: 7933
		protected Button btnImport;

		// Token: 0x04001EFE RID: 7934
		protected Button Button7;

		// Token: 0x04001EFF RID: 7935
		protected TextBox txtTmpTable;

		// Token: 0x04001F00 RID: 7936
		protected Button Button8;

		// Token: 0x04001F01 RID: 7937
		protected Button Button9;

		// Token: 0x04001F02 RID: 7938
		protected Button Button10;

		// Token: 0x04001F03 RID: 7939
		protected Button Button11;

		// Token: 0x04001F04 RID: 7940
		protected Button Button12;

		// Token: 0x04001F05 RID: 7941
		protected Button Button13;

		// Token: 0x04001F06 RID: 7942
		protected Button Button16;

		// Token: 0x04001F07 RID: 7943
		protected Button Button17;

		// Token: 0x04001F08 RID: 7944
		protected Button Button18;

		// Token: 0x04001F09 RID: 7945
		protected Button Button14;

		// Token: 0x04001F0A RID: 7946
		protected Button Button15;

		// Token: 0x04001F0B RID: 7947
		protected Button Button19;

		// Token: 0x04001F0C RID: 7948
		protected Button Button20;

		// Token: 0x04001F0D RID: 7949
		protected Button Button21;

		// Token: 0x04001F0E RID: 7950
		protected Literal ltlMessage;

		// Token: 0x04001F0F RID: 7951
		protected HyperLink excelUrl;
	}
}
