using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin
{
	// Token: 0x020000AA RID: 170
	public class admin_infomation_change_contrast : AdminCommon
	{
		// Token: 0x06000420 RID: 1056 RVA: 0x00049278 File Offset: 0x00047478
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["userId"] != null)
			{
				this.userId = base.Request.QueryString["userId"].ToString();
			}
			if (!base.IsPostBack)
			{
				string a;
				if (base.Request.QueryString["ajax"] == "1" && (a = base.Request.QueryString["action"]) != null && a == "GetContrast")
				{
					this.GetContrast();
				}
				this.GetContrast();
			}
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x00049318 File Offset: 0x00047518
		private void GetContrast()
		{
			StringBuilder stringBuilder = new StringBuilder();
			this.dicts = this.bllDictionary.GetModelList("DictTypeId in(1,2,3,4,5,6,7,8,9,10,11,12,13,14)");
			if (this.userId == "" || this.userId == null)
			{
				MessageBox.ShowAndRedirect(this, "参数不正确", "index.aspx");
				return;
			}
			this.modelUserinfo = this.bllUserinfo.GetModelByUserId(new Guid(this.userId));
			this.modelhistory = this.bllhistory.GetModelByUserId(new Guid(this.userId), false);
			this.modelteacher = this.bllteacher.GetModel(new Guid(this.userId));
			this.modeltea_history = this.blltea_history.GetModel(new Guid(this.userId));
			if (this.modelUserinfo != null && this.modelhistory != null)
			{
				this.Label1.Text = this.modelUserinfo.UserNo;
				stringBuilder.Append(this.checkModel(this.modelUserinfo.TName, this.modelhistory.TName, "姓名"));
				stringBuilder.Append(this.checkModel(this.modelUserinfo.CengYongMing, this.modelhistory.CengYongMing, "曾用名"));
				stringBuilder.Append(this.checkModel(this.modelUserinfo.Sex, this.modelhistory.Sex, "性别"));
				stringBuilder.Append(this.checkModel(this.modelUserinfo.Birthday, this.modelhistory.Birthday, "出生年月"));
				stringBuilder.Append(this.checkModel(this.GetDict(2, this.modelUserinfo.PoliticalID.ToString()), this.GetDict(2, this.modelhistory.PoliticalID.ToString()), "政治面貌"));
				stringBuilder.Append(this.checkModel(this.modelUserinfo.NativeID, this.modelhistory.NativeID, "籍贯"));
				stringBuilder.Append(this.checkModel(this.GetDict(1, this.modelUserinfo.NationalID.ToString()), this.GetDict(1, this.modelhistory.NationalID.ToString()), "民族"));
				stringBuilder.Append(this.checkModel(DESEncrypt.Decrypt(this.modelUserinfo.IdCard), DESEncrypt.Decrypt(this.modelhistory.IdCard), "身份证号码"));
				stringBuilder.Append(this.checkModel(DESEncrypt.Decrypt(this.modelUserinfo.MobilePhone), DESEncrypt.Decrypt(this.modelhistory.MobilePhone), "手机号码"));
				stringBuilder.Append(this.checkModel(this.modelUserinfo.WorkingTime, this.modelhistory.WorkingTime, "参加工作时间"));
				stringBuilder.Append(this.checkModel(this.modelteacher.JobEmployTime, this.modeltea_history.JobEmployTime, "任教时间"));
				stringBuilder.Append(this.checkModel(DESEncrypt.Decrypt(this.modelUserinfo.Telephone), DESEncrypt.Decrypt(this.modelhistory.Telephone), "联系电话"));
				stringBuilder.Append(this.checkModel(this.GetBoolean(this.modelteacher.IsGetZGZ), this.GetBoolean(this.modeltea_history.IsGetZGZ), "是否取得教师资格证书"));
				string text = "";
				string text2 = "";
				foreach (string s in this.modelUserinfo.ZGZType.Split(new char[]
				{
					','
				}, StringSplitOptions.RemoveEmptyEntries))
				{
					int num = 0;
					if (int.TryParse(s, out num))
					{
						text += this.GetDict(14, num.ToString());
						text += " ";
					}
				}
				foreach (string s2 in this.modelhistory.ZGZType.Split(new char[]
				{
					','
				}, StringSplitOptions.RemoveEmptyEntries))
				{
					int num2 = 0;
					if (int.TryParse(s2, out num2))
					{
						text2 += this.GetDict(14, num2.ToString());
						text2 += " ";
					}
				}
				stringBuilder.Append(this.checkModel(text, text2, "教师资格种类"));
				stringBuilder.Append(this.checkModel(this.modelteacher.GetZGZTime, this.modeltea_history.GetZGZTime, "取得教师资格证书时间"));
				stringBuilder.Append(this.checkModel(this.modelteacher.ZGZNo, this.modeltea_history.ZGZNo, "教师资格证书号"));
				stringBuilder.Append(this.checkModel(this.GetDict(4, this.modelUserinfo.FirstDegreeID.ToString()), this.GetDict(4, this.modelhistory.FirstDegreeID.ToString()), "第一学历"));
				stringBuilder.Append(this.checkModel(this.modelUserinfo.GraduateSchool, this.modelhistory.GraduateSchool, "毕业院校"));
				stringBuilder.Append(this.checkModel(this.modelUserinfo.MajorName, this.modelhistory.MajorName, "专业"));
				stringBuilder.Append(this.checkModel(this.modelUserinfo.GraduateTime, this.modelhistory.GraduateTime, "毕业时间"));
				stringBuilder.Append(this.checkModel(this.GetDict(4, this.modelUserinfo.QualificationID.ToString()), this.GetDict(4, this.modelhistory.QualificationID.ToString()), "最高学历"));
				stringBuilder.Append(this.checkModel(this.modelUserinfo.LastGraduateSchool, this.modelhistory.LastGraduateSchool, "毕业最高院校"));
				stringBuilder.Append(this.checkModel(this.modelUserinfo.LastMajorName, this.modelhistory.LastMajorName, "最高学历专业"));
				stringBuilder.Append(this.checkModel(this.modelUserinfo.LastGraduateTime, this.modelhistory.LastGraduateTime, "最高学历毕业时间"));
				stringBuilder.Append(this.checkModel(this.GetDict(10, this.modelUserinfo.StudyQualificationID.ToString()), this.GetDict(10, this.modelhistory.StudyQualificationID.ToString()), "在职修读学历"));
				string oldck = "";
				try
				{
					oldck = DESEncrypt.Decrypt(this.modelUserinfo.Email);
				}
				catch (Exception)
				{
					oldck = this.modelUserinfo.Email;
				}
				string newck = "";
				try
				{
					newck = DESEncrypt.Decrypt(this.modelhistory.Email);
				}
				catch (Exception)
				{
					newck = this.modelhistory.Email;
				}
				stringBuilder.Append(this.checkModel(oldck, newck, "电子邮件"));
				stringBuilder.Append(this.checkModel(this.GetDict(7, this.modelUserinfo.DegreeID.ToString()), this.GetDict(7, this.modelhistory.DegreeID.ToString()), "已获最高学位"));
				stringBuilder.Append(this.checkModel(this.GetDict(11, this.modelUserinfo.StudyDegreeID.ToString()), this.GetDict(11, this.modelhistory.StudyDegreeID.ToString()), "在职修读学位"));
				stringBuilder.Append(this.checkModel(this.GetDict(9, this.modelteacher.PinJobTtileId.ToString()), this.GetDict(9, this.modeltea_history.PinJobTtileId.ToString()), "(评)教师职称"));
				stringBuilder.Append(this.checkModel(this.modelteacher.PinJobTitleTime, this.modeltea_history.PinJobTitleTime, "(评)获取时间"));
				stringBuilder.Append(this.checkModel(this.GetDict(9, this.modelteacher.JobTitleID.ToString()), this.GetDict(9, this.modeltea_history.JobTitleID.ToString()), "(聘)教师职称"));
				stringBuilder.Append(this.checkModel(this.modelteacher.JobTitleTime, this.modeltea_history.JobTitleTime, "(聘)职称时间"));
				stringBuilder.Append(this.checkModel(this.modelUserinfo.UserTypeName, this.modelhistory.UserTypeName, "学校行政职务"));
				stringBuilder.Append(this.checkModel(this.modelteacher.CurrentTeachingPeriod, this.modeltea_history.CurrentTeachingPeriod, "个人当前任教学段"));
				stringBuilder.Append(this.checkModel(this.GetBoolean(this.modelteacher.IsHeadteacher), this.GetBoolean(this.modeltea_history.IsHeadteacher), "是否为班主任"));
				stringBuilder.Append(this.checkModel(this.modelUserinfo.TeachingSubject, this.modelhistory.TeachingSubject, "个人当前任教学科"));
				stringBuilder.Append(this.checkModel(this.GetBoolean(this.modelteacher.IsSuperTeacher), this.GetBoolean(this.modeltea_history.IsSuperTeacher), "是否为特级教师"));
				stringBuilder.Append(this.checkModel(this.GetLevel(this.modelUserinfo.SubjectHeader), this.GetLevel(this.modelhistory.SubjectHeader), "学科带头人"));
				stringBuilder.Append(this.checkModel(this.GetLevel(this.modelUserinfo.EliteTeacher), this.GetLevel(this.modelhistory.EliteTeacher), "骨干教师"));
				stringBuilder.Append(this.checkModel(this.GetBoolean(this.modelUserinfo.GPNCTeacher), this.GetBoolean(this.modelhistory.GPNCTeacher.Value), "国培计划农村骨干教师"));
				stringBuilder.Append(this.checkModel(this.GetBoolean(this.modelUserinfo.MBZZTeacher), this.GetBoolean(this.modelhistory.MBZZTeacher.Value), "民办学校专职教师"));
				stringBuilder.Append(this.checkModel(this.GetBoolean(this.modelUserinfo.TGTeacher), this.GetBoolean(this.modelhistory.TGTeacher.Value), "特岗教师"));
				stringBuilder.Append(this.checkModel(this.GetStatus(this.modelUserinfo.UserStatus.ToString()) + " " + ((this.modelUserinfo.StatusTime == null) ? "" : this.modelUserinfo.StatusTime.Value.ToString("yyyy-MM-dd")), this.GetStatus(this.modelhistory.UserStatus.ToString()) + " " + ((this.modelhistory.StatusTime == null) ? "" : this.modelhistory.StatusTime.Value.ToString("yyyy-MM-dd")), "用户状态"));
				this.litTD.Text = stringBuilder.ToString();
				return;
			}
			if (this.modelUserinfo != null)
			{
				MessageBox.Show(this.Page, "用户已经审核完成或历史数据出错！");
				base.ClientScript.RegisterStartupScript(this.Page.GetType(), "", "<script language=javascript>window.opener=null;window.close();</script>");
				return;
			}
			MessageBox.Show(this.Page, "当前用户已经删除！");
			base.ClientScript.RegisterStartupScript(this.Page.GetType(), "", "<script language=javascript>window.opener=null;window.close();</script>");
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x00049F68 File Offset: 0x00048168
		private string checkModel(object oldck, object newck, string desc)
		{
			if (oldck.ToString() == "1753/1/1 0:00:00")
			{
				oldck = "";
			}
			if (newck.ToString() == "1753/1/1 0:00:00")
			{
				newck = "";
			}
			string text = "<tr class=\"{2}\"><td>{3}</td><td>{0}</td><td>{1}</td></tr>";
			if (oldck.Equals(newck))
			{
				text = text.Replace("{2}", "black");
			}
			else
			{
				text = text.Replace("{2}", "red");
			}
			text = text.Replace("{0}", oldck.ToString());
			text = text.Replace("{1}", newck.ToString());
			return text.Replace("{3}", desc);
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x0004A00C File Offset: 0x0004820C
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

		// Token: 0x06000424 RID: 1060 RVA: 0x0004A07C File Offset: 0x0004827C
		private string GetBoolean(bool value)
		{
			if (value)
			{
				return "是";
			}
			return "否";
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x0004A08C File Offset: 0x0004828C
		private string GetLevel(string value)
		{
			string text = "";
			if (value != null && !value.Equals(""))
			{
				foreach (string text2 in value.Split(new char[]
				{
					','
				}))
				{
					if (text2 != null && text2 != "")
					{
						text += ((text2 == "0") ? "非骨干教师" : this.GetDict(12, text2));
						text += "&nbsp;";
					}
				}
			}
			return text;
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x0004A11C File Offset: 0x0004831C
		private string GetStatus(string value)
		{
			if (value != null)
			{
				if (value == "0")
				{
					return "在职";
				}
				if (value == "1")
				{
					return "离职";
				}
				if (value == "2")
				{
					return "退休";
				}
				if (value == "3")
				{
					return "死亡";
				}
			}
			return "";
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x0004A184 File Offset: 0x00048384
		protected void Button1_Click(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			this.modelhistory = this.bllhistory.GetModelList("userId='" + this.userId + "'")[0];
			if (!this.modelhistory.UpdateOver.Value)
			{
				this.ContrastInfomation(this.userId, out num, out num2, out num3);
				bool flag = false;
				if (this.ac.RoleLevel.Contains(4.ToString()))
				{
					this.modelhistory.IsPassSchool = new bool?(true);
					this.modelhistory.SchoolPassComments = "通过";
					this.modelhistory.SchoolPassTime = new DateTime?(DateTime.Now);
					this.modelhistory.SchoolPassBy = new Guid(base.MyUser.ProviderUserKey.ToString());
					flag = true;
					this.modelhistory.IsPassCounty = new bool?(true);
					this.modelhistory.IsPassCity = new bool?(true);
					this.modelhistory.IsPassProvince = new bool?(true);
					this.modelhistory.UpdateOver = new bool?(true);
					this.ChangeInfomation(this.userId);
					stringBuilder.Append(string.Concat(new string[]
					{
						"<li>学校级对教师编号：",
						this.modelhistory.UserNo,
						"姓名：",
						this.modelhistory.TName,
						" 新信息更新到原信息成功！</li>"
					}));
				}
				else if (this.ac.RoleLevel.Contains(3.ToString()))
				{
					this.modelhistory.IsPassSchool = new bool?(true);
					this.modelhistory.IsPassCounty = new bool?(true);
					flag = true;
					this.modelhistory.IsPassCity = new bool?(true);
					this.modelhistory.IsPassProvince = new bool?(true);
					this.modelhistory.UpdateOver = new bool?(true);
					this.ChangeInfomation(this.userId);
					this.modelhistory.CountyPassBy = new Guid(base.MyUser.ProviderUserKey.ToString());
					this.modelhistory.CountyPassComments = "通过";
					this.modelhistory.CountyPassTime = new DateTime?(DateTime.Now);
					stringBuilder.Append(string.Concat(new string[]
					{
						"<li>县级对教师编号：",
						this.modelhistory.UserNo,
						"姓名：",
						this.modelhistory.TName,
						" 新信息更新到原信息成功！</li>"
					}));
				}
				else if (this.ac.RoleLevel.Contains(2.ToString()))
				{
					this.modelhistory.IsPassSchool = new bool?(true);
					this.modelhistory.IsPassCounty = new bool?(true);
					this.modelhistory.IsPassCity = new bool?(true);
					flag = true;
					this.modelhistory.IsPassProvince = new bool?(true);
					this.modelhistory.UpdateOver = new bool?(true);
					this.ChangeInfomation(this.userId);
					this.modelhistory.CityPassBy = new Guid(base.MyUser.ProviderUserKey.ToString());
					this.modelhistory.CityPassComments = "通过";
					this.modelhistory.CitylPassTime = new DateTime?(DateTime.Now);
					stringBuilder.Append(string.Concat(new string[]
					{
						"<li>市级对教师编号：",
						this.modelhistory.UserNo,
						"姓名：",
						this.modelhistory.TName,
						" 新信息更新到原信息成功！</li>"
					}));
				}
				else if (this.ac.RoleLevel.Contains(1.ToString()))
				{
					this.modelhistory.IsPassSchool = new bool?(true);
					this.modelhistory.IsPassCounty = new bool?(true);
					this.modelhistory.IsPassCity = new bool?(true);
					this.modelhistory.IsPassProvince = new bool?(true);
					this.modelhistory.UpdateOver = new bool?(true);
					this.modelhistory.ProvincePassBy = new Guid(base.MyUser.ProviderUserKey.ToString());
					this.modelhistory.ProvincePassComments = "通过";
					this.modelhistory.ProvincePassTime = new DateTime?(DateTime.Now);
					flag = true;
					this.ChangeInfomation(this.userId);
					stringBuilder.Append(string.Concat(new string[]
					{
						"<li>省级对教师编号：",
						this.modelhistory.UserNo,
						"姓名：",
						this.modelhistory.TName,
						" 新信息更新到原信息成功！</li>"
					}));
				}
				if (flag)
				{
					this.bllhistory.Update(this.modelhistory);
					stringBuilder.Append(string.Concat(new string[]
					{
						"<li>对教师编号：",
						this.modelhistory.UserNo,
						"姓名：",
						this.modelhistory.TName,
						" 更新记录审核成功！</li>"
					}));
					MessageBox.ResponseScript(this, "if (confirm('操作成功')) {window.opener=null;window.open('','_self');window.close();}");
				}
			}
			else
			{
				MessageBox.ResponseScript(this, "if (confirm('该变更已结束')) {window.opener=null;window.open('','_self');window.close();}");
			}
			this.lblMessage.Text = "";
			this.lblMessage.Text = stringBuilder.ToString();
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x0004A700 File Offset: 0x00048900
		private void ChangeInfomation(string userId)
		{
			YunEdu.BLL.UserInfos userInfos = new YunEdu.BLL.UserInfos();
			YunEdu.BLL.UserInfos_History userInfos_History = new YunEdu.BLL.UserInfos_History();
			YunEdu.BLL.UserInfos_Teacher userInfos_Teacher = new YunEdu.BLL.UserInfos_Teacher();
			YunEdu.BLL.UserInfos_Teacher_History userInfos_Teacher_History = new YunEdu.BLL.UserInfos_Teacher_History();
			YunEdu.Model.UserInfos userInfos2 = new YunEdu.Model.UserInfos();
			YunEdu.Model.UserInfos_History userInfos_History2 = new YunEdu.Model.UserInfos_History();
			YunEdu.Model.UserInfos_Teacher userInfos_Teacher2 = new YunEdu.Model.UserInfos_Teacher();
			YunEdu.Model.UserInfos_Teacher_History userInfos_Teacher_History2 = new YunEdu.Model.UserInfos_Teacher_History();
			userInfos2 = userInfos.GetModelByUserId(new Guid(userId));
			userInfos_History2 = userInfos_History.GetModelByUserId(new Guid(userId), false);
			userInfos_Teacher2 = userInfos_Teacher.GetModel(new Guid(userId));
			userInfos_Teacher_History2 = userInfos_Teacher_History.GetModel(new Guid(userId));
			if (userInfos_History2 != null && userInfos_Teacher_History2 != null && userInfos2 != null && userInfos_Teacher2 != null)
			{
				YunEdu.Model.UserInfos_History userInfos_History3 = new YunEdu.Model.UserInfos_History();
				YunEdu.Model.UserInfos_Teacher_History userInfos_Teacher_History3 = new YunEdu.Model.UserInfos_Teacher_History();
				userInfos_History3.HistoryID = userInfos_History2.HistoryID;
				userInfos_History3.UserID = userInfos2.UserID;
				userInfos_History3.UserNo = userInfos2.UserNo;
				userInfos_History3.ColumnPath = userInfos2.ColumnPath;
				userInfos_History3.UserPhoto = userInfos2.UserPhoto;
				userInfos_History3.UserPwd = userInfos2.UserPwd;
				userInfos_History3.UserTypeID = new int?(userInfos2.UserTypeID);
				userInfos_History3.TName = userInfos2.TName;
				userInfos_History3.CengYongMing = userInfos2.CengYongMing;
				userInfos_History3.NameQuanPin = userInfos2.NameQuanPin;
				userInfos_History3.Sex = userInfos2.Sex;
				userInfos_History3.Birthday = userInfos2.Birthday;
				userInfos_History3.PoliticalID = new int?(userInfos2.PoliticalID);
				userInfos_History3.NativeID = userInfos2.NativeID;
				userInfos_History3.NationalID = new int?(userInfos2.NationalID);
				userInfos_History3.IdCard = userInfos2.IdCard;
				userInfos_History3.MobilePhone = userInfos2.MobilePhone;
				userInfos_History3.WorkingTime = new DateTime?(userInfos2.WorkingTime.Value);
				userInfos_History3.Telephone = userInfos2.Telephone;
				userInfos_History3.ZGZType = userInfos2.ZGZType;
				userInfos_History3.FirstDegreeID = userInfos2.FirstDegreeID;
				userInfos_History3.GraduateSchool = userInfos2.GraduateSchool;
				userInfos_History3.MajorName = userInfos2.MajorName;
				userInfos_History3.GraduateTime = userInfos2.GraduateTime;
				userInfos_History3.QualificationID = new int?(userInfos2.QualificationID);
				userInfos_History3.OtherQualificationID = userInfos2.OtherQualificationID;
				userInfos_History3.OtherQualificationGetWay = userInfos2.OtherQualificationGetWay;
				userInfos_History3.LastGraduateSchool = userInfos2.LastGraduateSchool;
				userInfos_History3.LastMajorName = userInfos2.LastMajorName;
				userInfos_History3.LastGraduateTime = userInfos2.LastGraduateTime;
				userInfos_History3.StudyQualificationID = userInfos2.StudyQualificationID;
				userInfos_History3.Email = userInfos2.Email;
				userInfos_History3.DegreeID = new int?(userInfos2.DegreeID);
				userInfos_History3.StudyDegreeID = userInfos2.StudyDegreeID;
				userInfos_History3.UserTypeName = userInfos2.UserTypeName;
				userInfos_History3.AsCurrentJobTime = userInfos2.AsCurrentJobTime;
				userInfos_History3.IsGetHeadmasterZGZ = userInfos2.IsGetHeadmasterZGZ;
				userInfos_History3.GetHeadmasterZGZTime = userInfos2.GetHeadmasterZGZTime;
				userInfos_History3.HeadmasterCultivateCollege = userInfos2.HeadmasterCultivateCollege;
				userInfos_History3.IsGetHeadmasterAdvanceCultivateHGZ = userInfos2.IsGetHeadmasterAdvanceCultivateHGZ;
				userInfos_History3.GetHeadmasterAdvanceCultivateHGZTime = userInfos2.GetHeadmasterAdvanceCultivateHGZTime;
				userInfos_History3.HeadmasterAdvanceCultivateCollege = userInfos2.HeadmasterAdvanceCultivateCollege;
				userInfos_History3.IsPassSchool = new bool?(userInfos2.IsPassSchool);
				userInfos_History3.SchoolPassBy = userInfos2.SchoolPassBy;
				userInfos_History3.SchoolPassComments = userInfos2.SchoolPassComments;
				userInfos_History3.SchoolPassTime = userInfos2.SchoolPassTime;
				userInfos_History3.IsPassCounty = new bool?(userInfos2.IsPassCounty);
				userInfos_History3.CountyPassBy = userInfos2.CountyPassBy;
				userInfos_History3.CountyPassComments = userInfos2.CountyPassComments;
				userInfos_History3.CountyPassTime = userInfos2.CountyPassTime;
				userInfos_History3.IsPassCity = new bool?(userInfos2.IsPassCity);
				userInfos_History3.CityPassBy = userInfos2.CityPassBy;
				userInfos_History3.CityPassComments = userInfos2.CityPassComments;
				userInfos_History3.CitylPassTime = userInfos2.CitylPassTime;
				userInfos_History3.IsPassProvince = new bool?(userInfos2.IsPassProvince);
				userInfos_History3.ProvincePassBy = userInfos2.ProvincePassBy;
				userInfos_History3.ProvincePassComments = userInfos2.ProvincePassComments;
				userInfos_History3.ProvincePassTime = userInfos2.ProvincePassTime;
				userInfos_History3.TeachingSubject = userInfos2.TeachingSubject;
				userInfos_History3.SubjectHeader = userInfos2.SubjectHeader;
				userInfos_History3.EliteTeacher = userInfos2.EliteTeacher;
				userInfos_History3.GPNCTeacher = new bool?(userInfos2.GPNCTeacher);
				userInfos_History3.MBZZTeacher = new bool?(userInfos2.MBZZTeacher);
				userInfos_History3.TGTeacher = new bool?(userInfos2.TGTeacher);
				userInfos_History3.IsEnabledEdit = userInfos2.IsEnabledEdit;
				userInfos_History3.UserStatus = userInfos2.UserStatus;
				userInfos_History3.UpdateType = "信息变更";
				userInfos_History3.UpdateTime = new DateTime?(DateTime.Now);
				userInfos_History3.UpdateOver = new bool?(true);
				userInfos_Teacher_History3.HistoryUserID = userInfos_Teacher2.UserID;
				userInfos_Teacher_History3.IsGetZGZ = userInfos_Teacher2.IsGetZGZ;
				userInfos_Teacher_History3.AsHeadteacherTime = userInfos_Teacher2.AsHeadteacherTime;
				if (userInfos_Teacher2.JobEmployTime != null)
				{
					userInfos_Teacher_History3.JobEmployTime = userInfos_Teacher2.JobEmployTime.Value;
				}
				userInfos_Teacher_History3.IsGetZGZ = userInfos_Teacher2.IsGetZGZ;
				userInfos_Teacher_History3.GetZGZTime = userInfos_Teacher2.GetZGZTime;
				userInfos_Teacher_History3.ZGZNo = userInfos_Teacher2.ZGZNo;
				userInfos_Teacher_History3.PinJobTtileId = userInfos_Teacher2.PinJobTtileId;
				userInfos_Teacher_History3.JobTitleID = userInfos_Teacher2.JobTitleID;
				userInfos_Teacher_History3.JobTitleTime = userInfos_Teacher2.JobTitleTime;
				userInfos_Teacher_History3.CurrentTeachingPeriod = userInfos_Teacher2.CurrentTeachingPeriod;
				userInfos_Teacher_History3.IsHeadteacher = userInfos_Teacher2.IsHeadteacher;
				userInfos_Teacher_History3.IsSuperTeacher = userInfos_Teacher2.IsSuperTeacher;
				userInfos_Teacher_History3.AsSuperTeacherTime = userInfos_Teacher2.AsSuperTeacherTime;
				userInfos_Teacher_History3.CurrentTeachingPeriod = userInfos_Teacher2.CurrentTeachingPeriod;
				userInfos_Teacher_History3.MainTeachingSubject = userInfos_Teacher2.MainTeachingSubject;
				userInfos_Teacher_History3.OtherTeachingSubject = userInfos_Teacher2.OtherTeachingSubject;
				userInfos_Teacher_History3.ComputerRank = userInfos_Teacher2.ComputerRank;
				userInfos_Teacher_History3.IsDelete = userInfos_Teacher2.IsDelete;
				userInfos_Teacher_History3.LastEditBy = userInfos_Teacher2.LastEditBy;
				userInfos_Teacher_History3.LastEditDate = userInfos_Teacher2.LastEditDate;
				userInfos_Teacher_History3.PinJobTitleTime = userInfos_Teacher2.PinJobTitleTime;
				userInfos2.TName = userInfos_History2.TName;
				userInfos2.CengYongMing = userInfos_History2.CengYongMing;
				userInfos2.NameQuanPin = userInfos_History2.NameQuanPin;
				userInfos2.Sex = userInfos_History2.Sex;
				userInfos2.Birthday = userInfos_History2.Birthday;
				userInfos2.PoliticalID = userInfos_History2.PoliticalID.Value;
				userInfos2.NativeID = userInfos_History2.NativeID;
				userInfos2.NationalID = userInfos_History2.NationalID.Value;
				userInfos2.UserPhoto = userInfos_History2.UserPhoto;
				userInfos2.IdCard = DESEncrypt.Encrypt(DESEncrypt.Decrypt(userInfos_History2.IdCard).ToUpper());
				userInfos2.NewCardId = DESEncrypt.Decrypt(userInfos_History2.IdCard).ToUpper();
				userInfos2.MobilePhone = userInfos_History2.MobilePhone;
				userInfos2.WorkingTime = new DateTime?(userInfos_History2.WorkingTime.Value);
				userInfos2.Telephone = userInfos_History2.Telephone;
				userInfos2.ZGZType = userInfos_History2.ZGZType;
				userInfos2.FirstDegreeID = userInfos_History2.FirstDegreeID;
				userInfos2.GraduateSchool = userInfos_History2.GraduateSchool;
				userInfos2.MajorName = userInfos_History2.MajorName;
				userInfos2.GraduateTime = userInfos_History2.GraduateTime;
				userInfos2.QualificationID = userInfos_History2.QualificationID.Value;
				userInfos2.LastGraduateSchool = userInfos_History2.LastGraduateSchool;
				userInfos2.LastMajorName = userInfos_History2.LastMajorName;
				userInfos2.LastGraduateTime = userInfos_History2.LastGraduateTime;
				userInfos2.StudyQualificationID = userInfos_History2.StudyQualificationID;
				userInfos2.Email = userInfos_History2.Email;
				userInfos2.DegreeID = userInfos_History2.DegreeID.Value;
				userInfos2.StudyDegreeID = userInfos_History2.StudyDegreeID;
				userInfos2.UserTypeName = userInfos_History2.UserTypeName;
				userInfos2.TeachingSubject = userInfos_History2.TeachingSubject;
				userInfos2.SubjectHeader = userInfos_History2.SubjectHeader;
				userInfos2.EliteTeacher = userInfos_History2.EliteTeacher;
				userInfos2.GPNCTeacher = userInfos_History2.GPNCTeacher.Value;
				userInfos2.MBZZTeacher = userInfos_History2.MBZZTeacher.Value;
				userInfos2.TGTeacher = userInfos_History2.TGTeacher.Value;
				userInfos2.UserStatus = userInfos_History2.UserStatus;
				userInfos2.StatusTime = userInfos_History2.StatusTime;
				userInfos_Teacher2.JobEmployTime = new DateTime?(userInfos_Teacher_History2.JobEmployTime);
				userInfos_Teacher2.IsGetZGZ = userInfos_Teacher_History2.IsGetZGZ;
				userInfos_Teacher2.GetZGZTime = userInfos_Teacher_History2.GetZGZTime;
				userInfos_Teacher2.ZGZNo = userInfos_Teacher_History2.ZGZNo;
				userInfos_Teacher2.PinJobTtileId = userInfos_Teacher_History2.PinJobTtileId;
				userInfos_Teacher2.JobTitleID = userInfos_Teacher_History2.JobTitleID;
				userInfos_Teacher2.JobTitleTime = userInfos_Teacher_History2.JobTitleTime;
				userInfos_Teacher2.CurrentTeachingPeriod = userInfos_Teacher_History2.CurrentTeachingPeriod;
				userInfos_Teacher2.IsHeadteacher = userInfos_Teacher_History2.IsHeadteacher;
				userInfos_Teacher2.IsSuperTeacher = userInfos_Teacher_History2.IsSuperTeacher;
				YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(userInfos_Teacher2.UserID);
				if (model != null)
				{
					model.IDCardNo = userInfos2.NewCardId;
					model.MobilePhone = DESEncrypt.Decrypt(userInfos2.MobilePhone);
					model.CName = userInfos2.TName;
					model.Photo = userInfos2.UserPhoto;
					new YunEdu.BLL.aspnet_Membership().Update(model);
				}
				userInfos.UpdateUnique(userInfos2);
				userInfos_Teacher.Update(userInfos_Teacher2);
				userInfos_History.Update(userInfos_History3);
				userInfos_Teacher_History.Update(userInfos_Teacher_History3);
				return;
			}
			userInfos_History2.UpdateOver = new bool?(true);
			userInfos_History2.UpdateType = "信息变更";
			userInfos_History2.UpdateTime = new DateTime?(DateTime.Now);
			userInfos_History.Update(userInfos_History2);
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x0004B0AC File Offset: 0x000492AC
		private void ContrastInfomation(string userId, out int val1, out int val2, out int val3)
		{
			this.modelhistory = this.bllhistory.GetModelList("UserId='" + userId + "'")[0];
			this.modeltea_history = this.blltea_history.GetModel(new Guid(userId));
			YunEdu.BLL.UserInfos userInfos = new YunEdu.BLL.UserInfos();
			YunEdu.Model.UserInfos modelByUserId = userInfos.GetModelByUserId(new Guid(userId));
			YunEdu.BLL.UserInfos_Teacher userInfos_Teacher = new YunEdu.BLL.UserInfos_Teacher();
			YunEdu.Model.UserInfos_Teacher model = userInfos_Teacher.GetModel(new Guid(userId));
			val1 = 0;
			val2 = 0;
			val3 = 0;
			if (!this.modelhistory.SubjectHeader.Equals(modelByUserId.SubjectHeader) && !this.modelhistory.SubjectHeader.Equals(modelByUserId.SubjectHeader + ",") && (!this.modelhistory.SubjectHeader.Equals("1,") || (modelByUserId.SubjectHeader != null && !modelByUserId.SubjectHeader.Equals(""))))
			{
				if (this.modelhistory.SubjectHeader.Contains("5"))
				{
					val1 = 1;
				}
				else if (this.modelhistory.SubjectHeader.Contains("4"))
				{
					val1 = 2;
				}
				else if (this.modelhistory.SubjectHeader.Contains("3"))
				{
					val1 = 3;
				}
				else if (this.modelhistory.SubjectHeader.Contains("2"))
				{
					val1 = 4;
				}
				else
				{
					val1 = 0;
				}
			}
			if (!this.modelhistory.EliteTeacher.Equals(modelByUserId.EliteTeacher) && !this.modelhistory.EliteTeacher.Equals(modelByUserId.EliteTeacher + ",") && (!this.modelhistory.EliteTeacher.Equals("1,") || (modelByUserId.EliteTeacher != null && !modelByUserId.EliteTeacher.Equals(""))))
			{
				if (this.modelhistory.EliteTeacher.Contains("5"))
				{
					val2 = 1;
				}
				else if (this.modelhistory.EliteTeacher.Contains("4"))
				{
					val2 = 2;
				}
				else if (this.modelhistory.EliteTeacher.Contains("3"))
				{
					val2 = 3;
				}
				else if (this.modelhistory.EliteTeacher.Contains("2"))
				{
					val2 = 4;
				}
				else
				{
					val2 = 0;
				}
			}
			if (this.modeltea_history.IsSuperTeacher == model.IsSuperTeacher)
			{
				return;
			}
			if (this.modeltea_history.IsSuperTeacher)
			{
				val3 = 4;
			}
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x0004B31C File Offset: 0x0004951C
		protected void Button2_Click(object sender, EventArgs e)
		{
			this.modelhistory = this.bllhistory.GetModelList("userId='" + this.userId + "'")[0];
			string text = "";
			if (!this.modelhistory.UpdateOver.Value)
			{
				if (this.ac.RoleLevel.Contains(4.ToString()))
				{
					if (!this.modelhistory.IsPassCounty.Value)
					{
						this.modelhistory.IsPassSchool = new bool?(false);
						this.modelhistory.SchoolPassBy = new Guid(base.MyUser.ProviderUserKey.ToString());
						this.modelhistory.SchoolPassComments = "不通过";
						this.modelhistory.SchoolPassTime = new DateTime?(DateTime.Now);
						this.modelhistory.UpdateOver = new bool?(true);
						this.bllhistory.Update(this.modelhistory);
					}
					else
					{
						text = "已通过上级审核,无法修改";
					}
				}
				else if (this.ac.RoleLevel.Contains(3.ToString()))
				{
					if (!this.modelhistory.IsPassCity.Value)
					{
						this.modelhistory.IsPassCounty = new bool?(false);
						this.modelhistory.CountyPassBy = new Guid(base.MyUser.ProviderUserKey.ToString());
						this.modelhistory.CountyPassComments = "不通过";
						this.modelhistory.CountyPassTime = new DateTime?(DateTime.Now);
						this.modelhistory.UpdateOver = new bool?(true);
						this.bllhistory.Update(this.modelhistory);
					}
					else
					{
						text = "已通过上级审核,无法修改";
					}
				}
				else if (this.ac.RoleLevel.Contains(2.ToString()))
				{
					if (!this.modelhistory.IsPassProvince.Value)
					{
						this.modelhistory.IsPassCity = new bool?(false);
						this.modelhistory.CityPassBy = new Guid(base.MyUser.ProviderUserKey.ToString());
						this.modelhistory.CityPassComments = "不通过";
						this.modelhistory.CitylPassTime = new DateTime?(DateTime.Now);
						this.modelhistory.UpdateOver = new bool?(true);
						this.bllhistory.Update(this.modelhistory);
					}
					else
					{
						text = "已通过上级审核,无法修改";
					}
				}
				else if (this.ac.RoleLevel.Contains(1.ToString()))
				{
					this.modelhistory.IsPassProvince = new bool?(false);
					this.modelhistory.ProvincePassBy = new Guid(base.MyUser.ProviderUserKey.ToString());
					this.modelhistory.ProvincePassComments = "不通过";
					this.modelhistory.ProvincePassTime = new DateTime?(DateTime.Now);
				}
				text = ((text == "") ? "操作成功" : text);
				MessageBox.ResponseScript(this, "if (confirm('" + text + "')) {window.opener=null;window.open('','_self');window.close();}");
				return;
			}
			MessageBox.ResponseScript(this, "if (confirm('该变更已结束')) {window.opener=null;window.open('','_self');window.close();}");
		}

		// Token: 0x0400083F RID: 2111
		private YunEdu.BLL.UserInfos bllUserinfo = new YunEdu.BLL.UserInfos();

		// Token: 0x04000840 RID: 2112
		private YunEdu.Model.UserInfos modelUserinfo = new YunEdu.Model.UserInfos();

		// Token: 0x04000841 RID: 2113
		private YunEdu.BLL.UserInfos_Teacher bllteacher = new YunEdu.BLL.UserInfos_Teacher();

		// Token: 0x04000842 RID: 2114
		private YunEdu.Model.UserInfos_Teacher modelteacher = new YunEdu.Model.UserInfos_Teacher();

		// Token: 0x04000843 RID: 2115
		private YunEdu.Model.UserInfos_History modelhistory = new YunEdu.Model.UserInfos_History();

		// Token: 0x04000844 RID: 2116
		private YunEdu.BLL.UserInfos_History bllhistory = new YunEdu.BLL.UserInfos_History();

		// Token: 0x04000845 RID: 2117
		private YunEdu.BLL.UserInfos_Teacher_History blltea_history = new YunEdu.BLL.UserInfos_Teacher_History();

		// Token: 0x04000846 RID: 2118
		private YunEdu.Model.UserInfos_Teacher_History modeltea_history = new YunEdu.Model.UserInfos_Teacher_History();

		// Token: 0x04000847 RID: 2119
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x04000848 RID: 2120
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04000849 RID: 2121
		private IList<YunEdu.Model.Site_Dictionary> dicts;

		// Token: 0x0400084A RID: 2122
		private string userId = "";

		// Token: 0x0400084B RID: 2123
		protected HtmlForm form1;

		// Token: 0x0400084C RID: 2124
		protected Label Label1;

		// Token: 0x0400084D RID: 2125
		protected Literal litTD;

		// Token: 0x0400084E RID: 2126
		protected Button Button1;

		// Token: 0x0400084F RID: 2127
		protected Button Button2;

		// Token: 0x04000850 RID: 2128
		protected Label lblMessage;
	}
}
