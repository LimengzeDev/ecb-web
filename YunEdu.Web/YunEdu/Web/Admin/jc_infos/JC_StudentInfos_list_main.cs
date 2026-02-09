using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Security;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200018D RID: 397
	public class JC_StudentInfos_list_main : AdminCommonJC
	{
		// Token: 0x06000B50 RID: 2896 RVA: 0x000F4198 File Offset: 0x000F2398
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			this._selectType = base.Request.QueryString["selectType"];
			this._id = base.Request.QueryString["selectId"];
			this._schoolId = base.Request.QueryString["schoolId"];
			this._gradeId = base.Request.QueryString["gradeId"];
			this._classId = base.Request.QueryString["classId"];
			this._purl = base.Request.QueryString["purl"];
			this._menuId = base.Request.QueryString["MenuId"];
			this._module = base.Request.QueryString["module"];
			if (string.IsNullOrEmpty(this._schoolId))
			{
				this._schoolId = "1";
			}
			this.hidSchool.Value = this._schoolId;
			if (!base.IsPostBack)
			{
				this._isFristLoad = !string.IsNullOrEmpty(base.Request.QueryString["firstLoad"]);
				this.BindData(this._isFristLoad);
				DataSet list = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId IN (72)");
				if (list != null && list.Tables.Count > 0)
				{
					GetRecordByPageOrder.BindDropDownList(this.ddlStatusCode, list.Tables[0], 72, "全部", "");
				}
			}
		}

		// Token: 0x06000B51 RID: 2897 RVA: 0x000F4328 File Offset: 0x000F2528
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000B52 RID: 2898 RVA: 0x000F4334 File Offset: 0x000F2534
		private void BindData(bool firstLoad = false)
		{
			string where = this.GetWhere(firstLoad);
			DataSet dataSource = new DataSet();
			int num = 0;
			int.TryParse(this.hidPageCount.Value.Trim(), out num);
			if (num < 10)
			{
				num = 10;
			}
			this.AspNetPager1.PageSize = num;
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_StudentInfos a", where, null);
			dataSource = GetRecordByPageOrder.GetList("JC_StudentInfos a left join Site_Dictionary b on b.DictTypeId=27 and a.Sex=b.DictValue\r\n                 left join Site_Dictionary d on d.DictTypeId=29 and a.NationCode=d.DictValue\r\n                 left join Site_Dictionary e on e.DictTypeId=45 and a.NationalityCode=e.DictValue\r\n                 left join Site_Dictionary f on f.DictTypeId=31 and a.CardTypeCode=f.DictValue\r\n                 left join Site_Dictionary g on g.DictTypeId=72 and a.StatusCode=g.DictValue\r\n                 left join Site_Dictionary h on h.DictTypeId=62 and a.AttendSchoolCode=h.DictValue", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.ID,a.ColumnId,a.GradeID,a.ClassID,a.StudentCode,a.StudentName,b.DictText Sex,a.BirthDay,a.TelPhone,a.Native,h.DictText AttendSchoolCode,a.UserName,\r\n                 d.DictText NationCode,e.DictText NationalityCode,f.DictText CardTypeCode,a.IdCardNo,g.DictText StatusCode,a.RegisteredPlace,a.ToSchoolYear,CASE WHEN a.RegisterDate IS NOT NULL THEN 'true' ELSE 'false' END AS 'pass',a.StuInClassNo,a.StuInSchoolNo", where, "ID desc", null);
			this.gvStudents.DataSource = dataSource;
			this.gvStudents.DataBind();
		}

		// Token: 0x06000B53 RID: 2899 RVA: 0x000F43D8 File Offset: 0x000F25D8
		private string GetWhere(bool firstLoad)
		{
			StringBuilder stringBuilder = new StringBuilder("a.IsGraduation=0");
			string text = string.Empty;
			try
			{
				text = this.GetClassByRoles();
			}
			catch (Exception)
			{
			}
			stringBuilder.AppendFormat(" and a.ColumnPath+'|' like '{0}|%'", base.modelAreaUser.ColumnPath);
			if (firstLoad)
			{
				if (!string.IsNullOrEmpty(text))
				{
					stringBuilder.Append(" and a.ClassID in (" + text + ")");
				}
			}
			else
			{
				string text2 = string.Empty;
				string selectType;
				if ((selectType = this._selectType) != null)
				{
					if (!(selectType == "School"))
					{
						if (!(selectType == "Grade"))
						{
							if (selectType == "Class")
							{
								text2 = "ClassID";
							}
						}
						else
						{
							text2 = "GradeID";
						}
					}
					else
					{
						text2 = "ColumnId";
					}
				}
				if (!string.IsNullOrEmpty(this.hidName.Value.Trim()))
				{
					stringBuilder.AppendFormat(" and StudentName like '{0}%'", DataSecurity.FilteSQLStr(this.hidName.Value.Trim()));
				}
				if (!string.IsNullOrEmpty(this.hidStudentCode.Value.Trim()))
				{
					stringBuilder.AppendFormat(" and StudentCode='{0}'", DataSecurity.FilteSQLStr(this.hidStudentCode.Value.Trim()));
				}
				if (!string.IsNullOrEmpty(this.hidIdCardNo.Value.Trim()))
				{
					stringBuilder.AppendFormat(" and IdCardNo='{0}'", DataSecurity.FilteSQLStr(this.hidIdCardNo.Value.Trim()));
				}
				if (!string.IsNullOrEmpty(this.hidAttentSchoolCode.Value.Trim()))
				{
					stringBuilder.AppendFormat(" and AttendSchoolCode='{0}'", DataSecurity.FilteSQLStr(this.hidAttentSchoolCode.Value.Trim()));
				}
				if (!string.IsNullOrEmpty(this.hidPoliticsCode.Value.Trim()))
				{
					stringBuilder.AppendFormat(" and PoliticsCode='{0}'", DataSecurity.FilteSQLStr(this.hidPoliticsCode.Value.Trim()));
				}
				if (!string.IsNullOrEmpty(this.hidSex.Value.Trim()))
				{
					stringBuilder.AppendFormat(" and Sex='{0}'", DataSecurity.FilteSQLStr(this.hidSex.Value.Trim()));
				}
				if (!string.IsNullOrEmpty(this.hidToSchoolCode.Value.Trim()))
				{
					stringBuilder.AppendFormat(" and ToSchoolCode='{0}'", DataSecurity.FilteSQLStr(this.hidToSchoolCode.Value.Trim()));
				}
				if (!string.IsNullOrEmpty(this.hidIsOnlyChild.Value.Trim()))
				{
					stringBuilder.AppendFormat(" and IsOnlyChild={0}", DataSecurity.FilteSQLStr(this.hidIsOnlyChild.Value.Trim()));
				}
				if (!string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(this._id))
				{
					stringBuilder.Append(string.Concat(new string[]
					{
						" and a.",
						text2,
						"='",
						this._id,
						"'"
					}));
				}
				if (!string.IsNullOrEmpty(text))
				{
					stringBuilder.Append(" and ClassID in (" + text + ")");
				}
				if (!string.IsNullOrEmpty(this.hidStatusCode.Value.Trim()))
				{
					stringBuilder.Append(" and StatusCode ='" + this.hidStatusCode.Value.Trim() + "'");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000B54 RID: 2900 RVA: 0x000F471C File Offset: 0x000F291C
		private string GetClassByRoles()
		{
			string text = string.Empty;
			if (base.RoleLevel.Contains(7.ToString()))
			{
				this.modelStudent = this.bll_student.GetModel(new Guid(base.UserId));
				if (this.modelStudent != null)
				{
					text = "'" + this.modelStudent.ClassID.ToString() + "'";
				}
			}
			else if (!base.RoleLevel.Contains(4.ToString()))
			{
				if (base.RoleLevel.Contains(6.ToString()))
				{
					if (this._module.ToLower().Equals("teacher"))
					{
						DataSet teachClass = this.bllSubjects.GetTeachClass(int.Parse(this._schoolId), base.UserName, "");
						if (teachClass != null && teachClass.Tables.Count > 0 && teachClass.Tables[0].Rows.Count > 0)
						{
							foreach (object obj in teachClass.Tables[0].Rows)
							{
								DataRow dataRow = (DataRow)obj;
								text = text + "'" + dataRow["ID"].ToString() + "',";
							}
							if (!string.IsNullOrEmpty(text))
							{
								text = text.Substring(0, text.LastIndexOf(","));
							}
						}
						else
						{
							text = "'" + Guid.Empty.ToString() + "'";
						}
					}
					else if (!base.RoleLevel.Contains(4.ToString()))
					{
						text = "'" + Guid.Empty.ToString() + "'";
					}
				}
				else if (base.RoleLevel.Contains(8.ToString()))
				{
					this.modelStudent = this.bll_student.GetModel(base.StudentId);
					if (this.modelStudent != null)
					{
						text = "'" + this.modelStudent.ClassID.ToString() + "'";
					}
					else
					{
						text = "'" + Guid.Empty.ToString() + "'";
					}
				}
			}
			return text;
		}

		// Token: 0x06000B55 RID: 2901 RVA: 0x000F49CC File Offset: 0x000F2BCC
		private string ImportData(DataTable dt, bool importNew = false)
		{
			Regex regex = new Regex("(^\\d{15}$)|(^\\d{17}([0-9]|X|x)$)");
			YunEdu.Model.BM_Areas model = this.bllArea.GetModel(int.Parse(this._schoolId));
			YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
			YunEdu.Model.aspnet_Membership aspnet_Membership2 = new YunEdu.Model.aspnet_Membership();
			YunEdu.BLL.aspnet_UsersInRoles aspnet_UsersInRoles = new YunEdu.BLL.aspnet_UsersInRoles();
			DataTable dict = new YunEdu.BLL.Site_Dictionary().GetAllList().Tables[0];
			YunEdu.BLL.aspnet_UsersInRoles aspnet_UsersInRoles2 = new YunEdu.BLL.aspnet_UsersInRoles();
			YunEdu.BLL.aspnet_Roles aspnet_Roles = new YunEdu.BLL.aspnet_Roles();
			YunEdu.BLL.JC_SchoolConfig jc_SchoolConfig = new YunEdu.BLL.JC_SchoolConfig();
			Random random = new Random();
			StringBuilder stringBuilder = new StringBuilder();
			YunEdu.Model.aspnet_Roles model2 = aspnet_Roles.GetModel(AdminCommonJC.ApplicationId, "Students", model.ColumnID);
			if (model2 == null)
			{
				stringBuilder.Append("<li>当前学校未创建学生角色！</li>");
				return stringBuilder.ToString();
			}
			new Random();
			new DataSet();
			DESEncrypt.Decrypt(base.Request.Cookies["UserName"].Value);
			string g = DESEncrypt.Decrypt(base.Request.Cookies["UserId"].Value);
			for (int i = 0; i < dt.Rows.Count; i++)
			{
				string text = string.Empty;
				string text2 = dt.Rows[i]["学生姓名"].ToString().Trim();
				string text3 = dt.Rows[i]["学籍号"].ToString().Trim();
				string text4 = dt.Rows[i]["身份证件号"].ToString().Trim();
				DateTime dateTime = DateTime.MinValue;
				if (importNew)
				{
					dateTime = DateTime.Now;
				}
				else
				{
					string text5 = dt.Rows[i]["入学年月"].ToString().Trim();
					if (!string.IsNullOrEmpty(text5))
					{
						DateTime minValue = DateTime.MinValue;
						if (DateTime.TryParse(text5, out minValue))
						{
							dateTime = minValue;
						}
						else if (text5.Length == 6)
						{
							string str = text5.Substring(0, 4);
							string str2 = text5.Substring(4, 2);
							dateTime = Convert.ToDateTime(str + "-" + str2);
						}
					}
				}
				if (string.IsNullOrEmpty(text2))
				{
					stringBuilder.Append("<li>第" + (i + 2) + "行学生姓名不能为空！</li>");
				}
				else
				{
					if (string.IsNullOrEmpty(text3))
					{
						if (!string.IsNullOrEmpty(text4) && regex.Match(text4).Success)
						{
							text3 = "G" + text4;
						}
					}
					else if (((!text3.StartsWith("G") && !text3.StartsWith("L")) || text3.Length != 19) && !string.IsNullOrEmpty(text4) && regex.Match(text4).Success)
					{
						text3 = "G" + text4;
					}
					if (dateTime == DateTime.MinValue)
					{
						stringBuilder.Append("<li>第" + (i + 2) + "行学生入学年月数据不正确！</li>");
					}
					else
					{
						string sex = JC_StudentInfos_list_main.TranslateText(dict, "27", dt.Rows[i]["性别"].ToString().Trim());
						string native = dt.Rows[i]["籍贯"].ToString().Trim();
						string nationCode = JC_StudentInfos_list_main.TranslateText(dict, "29", dt.Rows[i]["民族"].ToString().Trim());
						string homeAddress = dt.Rows[i]["家庭地址"].ToString().Trim();
						string telPhone = "";
						string text6 = dt.Rows[i]["出生日期"].ToString().Trim();
						string areaCode = JC_StudentInfos_list_main.TranslateText(dict, "50", dt.Rows[i]["出生地"].ToString().Trim());
						string cardTypeCode = JC_StudentInfos_list_main.TranslateText(dict, "31", dt.Rows[i]["身份证件类型"].ToString().Trim());
						string nationalityCode = JC_StudentInfos_list_main.TranslateText(dict, "45", dt.Rows[i]["国籍地区"].ToString().Trim());
						string gatqw = JC_StudentInfos_list_main.TranslateText(dict, "49", dt.Rows[i]["港澳台侨外"].ToString().Trim());
						string text7 = dt.Rows[i]["班级"].ToString().Trim();
						YunEdu.Model.JC_ClassInfos jc_ClassInfos = new YunEdu.Model.JC_ClassInfos();
						if (string.IsNullOrEmpty(text7))
						{
							stringBuilder.Append("<li>姓名：" + text2 + ",班级不能为空！</li>");
						}
						else
						{
							jc_ClassInfos = this.bllClass.GetModel(text7, this._schoolId);
							if (jc_ClassInfos == null)
							{
								stringBuilder.Append("<li>姓名：" + text2 + ",所在班级不存在！</li>");
							}
							else
							{
								string politicsCode = JC_StudentInfos_list_main.TranslateText(dict, "33", dt.Rows[i]["政治面貌"].ToString().Trim());
								string healthStatusCode = JC_StudentInfos_list_main.TranslateText(dict, "35", dt.Rows[i]["健康状况"].ToString().Trim());
								string registeredPlace = dt.Rows[i]["户口所在地"].ToString().Trim();
								string registeredTypeCode = JC_StudentInfos_list_main.TranslateText(dict, "38", dt.Rows[i]["户口性质"].ToString().Trim());
								string toSchoolCode = JC_StudentInfos_list_main.TranslateText(dict, "42", dt.Rows[i]["入学方式"].ToString().Trim());
								string attendSchoolCode = JC_StudentInfos_list_main.TranslateText(dict, "62", dt.Rows[i]["就读方式"].ToString().Trim());
								string currentAddress = dt.Rows[i]["现住址"].ToString().Trim();
								string communicateAddress = dt.Rows[i]["通讯地址"].ToString().Trim();
								string postalCode = dt.Rows[i]["邮政编码"].ToString().Trim();
								dt.Rows[i]["是否进城务工人员子女"].ToString().Trim();
								string a = dt.Rows[i]["是否独生子女"].ToString().Trim();
								string a2 = dt.Rows[i]["是否受过学前教育"].ToString().Trim();
								string isLeftChildrenCode = JC_StudentInfos_list_main.TranslateText(dict, "44", dt.Rows[i]["是否留守儿童"].ToString().Trim());
								string a3 = dt.Rows[i]["是否孤儿"].ToString().Trim();
								string a4 = dt.Rows[i]["是否烈士优抚子女"].ToString().Trim();
								string a5 = dt.Rows[i]["是否需要申请资助"].ToString().Trim();
								string a6 = dt.Rows[i]["是否享受一补"].ToString().Trim();
								string stuAssistNo = dt.Rows[i]["学籍辅号"].ToString().Trim();
								string stuInClassNo = dt.Rows[i]["班内学号"].ToString().Trim();
								string studentSourceCode = JC_StudentInfos_list_main.TranslateText(dict, "43", dt.Rows[i]["学生来源"].ToString().Trim());
								string withClassCode = JC_StudentInfos_list_main.TranslateText(dict, "19", dt.Rows[i]["随班就读"].ToString().Trim());
								string disabilityTypeCode = JC_StudentInfos_list_main.TranslateText(dict, "21", dt.Rows[i]["残疾类型"].ToString().Trim());
								string statusCode = JC_StudentInfos_list_main.TranslateText(dict, "72", dt.Rows[i]["学籍状态"].ToString().Trim());
								string text8 = dt.Rows[i]["家庭成员姓名"].ToString().Trim();
								string text9 = JC_StudentInfos_list_main.TranslateText(dict, "26", dt.Rows[i]["家庭成员关系"].ToString().Trim());
								string text10 = dt.Rows[i]["家庭成员工作单位"].ToString().Trim();
								string text11 = dt.Rows[i]["家庭成员现住址"].ToString().Trim();
								string text12 = dt.Rows[i]["家庭成员户口所在地"].ToString().Trim();
								string text13 = dt.Rows[i]["家庭成员联系电话"].ToString().Trim();
								string[] array = text8.Split(new char[]
								{
									','
								});
								string[] array2 = text9.Split(new char[]
								{
									','
								});
								string[] array3 = text10.Split(new char[]
								{
									','
								});
								string[] array4 = text11.Split(new char[]
								{
									','
								});
								string[] array5 = text12.Split(new char[]
								{
									','
								});
								string[] array6 = text13.Split(new char[]
								{
									','
								});
								string text14 = (array.Length > 0) ? array[0] : "";
								string relationCode = (array2.Length > 0) ? array2[0] : "";
								string workUnit = (array3.Length > 0) ? array3[0] : "";
								string currentAddress2 = (array4.Length > 0) ? array4[0] : "";
								string registerPlace = (array5.Length > 0) ? array5[0] : "";
								string text15 = (array6.Length > 0) ? array6[0] : "";
								string text16 = (array.Length > 1) ? array[1] : "";
								string relationCode2 = (array2.Length > 1) ? array2[1] : "";
								string workUnit2 = (array3.Length > 1) ? array3[1] : "";
								string currentAddress3 = (array4.Length > 1) ? array4[1] : "";
								string registerPlace2 = (array5.Length > 1) ? array5[1] : "";
								string text17 = (array6.Length > 1) ? array6[1] : "";
								if (text4 != "")
								{
									DataTable dataTable = new YunEdu.BLL.aspnet_Membership().GetList("IDCardNo='" + text4.ToUpper() + "'").Tables[0];
									if (dataTable != null && dataTable.Rows.Count > 0)
									{
										stringBuilder.Append(string.Concat(new string[]
										{
											"<li>学生：",
											text2,
											" 学籍号：",
											text3,
											"身份证号已存在！</li>"
										}));
										goto IL_18D8;
									}
								}
								MembershipUser membershipUser = null;
								MembershipUser membershipUser2 = null;
								MembershipUser membershipUser3 = null;
								string text18 = random.Next(111111, 999999).ToString();
								this.modelStudent = new YunEdu.Model.JC_StudentInfos();
								this.modelStudent.ColumnId = new int?(model.ColumnID);
								this.modelStudent.ColumnPath = model.ColumnPath;
								this.modelStudent.StudentName = text2;
								this.modelStudent.Sex = sex;
								if (!string.IsNullOrEmpty(text6))
								{
									DateTime minValue2 = DateTime.MinValue;
									if (DateTime.TryParse(text6, out minValue2))
									{
										this.modelStudent.BirthDay = new DateTime?(minValue2);
									}
									else if (text6.Length == 8)
									{
										string text19 = text6.Substring(0, 4);
										string text20 = text6.Substring(4, 2);
										string text21 = text6.Substring(6, 2);
										this.modelStudent.BirthDay = new DateTime?(Convert.ToDateTime(string.Concat(new string[]
										{
											text19,
											"-",
											text20,
											"-",
											text21
										})));
									}
								}
								this.modelStudent.AreaCode = areaCode;
								this.modelStudent.Native = native;
								this.modelStudent.NationCode = nationCode;
								this.modelStudent.NationalityCode = nationalityCode;
								this.modelStudent.CardTypeCode = cardTypeCode;
								this.modelStudent.GATQW = gatqw;
								this.modelStudent.HealthStatusCode = healthStatusCode;
								this.modelStudent.PoliticsCode = politicsCode;
								this.modelStudent.IdCardNo = text4;
								this.modelStudent.RegisteredTypeCode = registeredTypeCode;
								this.modelStudent.RegisteredPlace = registeredPlace;
								this.modelStudent.ToSchoolYear = new DateTime?(dateTime);
								this.modelStudent.ToSchoolCode = toSchoolCode;
								this.modelStudent.AttendSchoolCode = attendSchoolCode;
								this.modelStudent.CurrentAddress = currentAddress;
								this.modelStudent.CommunicateAddress = communicateAddress;
								this.modelStudent.HomeAddress = homeAddress;
								this.modelStudent.TelPhone = telPhone;
								this.modelStudent.PostalCode = postalCode;
								this.modelStudent.IsOnlyChild = (a == "是");
								this.modelStudent.IsPreschoolEdu = (a2 == "是");
								this.modelStudent.IsLeftChildrenCode = isLeftChildrenCode;
								this.modelStudent.IsApplySupport = (a5 == "是");
								this.modelStudent.IsHaveSubsidy = (a6 == "是");
								this.modelStudent.IsOrphan = (a3 == "是");
								this.modelStudent.IsMartyr = (a4 == "是");
								this.modelStudent.StuAssistNo = stuAssistNo;
								this.modelStudent.StuInClassNo = stuInClassNo;
								this.modelStudent.StudentSourceCode = studentSourceCode;
								this.modelStudent.DisabilityTypeCode = disabilityTypeCode;
								this.modelStudent.WithClassCode = withClassCode;
								this.modelStudent.GradeID = jc_ClassInfos.GradeId;
								this.modelStudent.ClassID = jc_ClassInfos.ID;
								this.modelStudent.StudentCode = text3;
								this.modelStudent.IsGraduation = false;
								this.modelStudent.CreateUserId = new Guid(g);
								this.modelStudent.CreateDate = new DateTime?(DateTime.Now);
								this.modelStudent.SchoolYear = jc_ClassInfos.SchoolYear;
								this.modelStudent.StatusCode = statusCode;
								try
								{
									text = this.bll_student.GetUserName(model.ColumnID.ToString(), dateTime.Year.ToString());
									membershipUser = Membership.CreateUser(text, text18);
								}
								catch (Exception)
								{
									stringBuilder.Append(string.Concat(new string[]
									{
										"<li>该证件号已经存在，学生姓名：",
										text2,
										" 学籍号：",
										text3,
										"</li>"
									}));
									goto IL_18D8;
								}
								try
								{
									this.modelStudent.ID = new Guid(membershipUser.ProviderUserKey.ToString());
									this.modelStudent.UserName = text;
									this.bll_student.Add(this.modelStudent);
									YunEdu.Model.JC_SchoolConfig model3 = jc_SchoolConfig.GetModel(model.ColumnID.ToString(), dateTime.Year.ToString());
									if (model3 == null)
									{
										jc_SchoolConfig.Add(new YunEdu.Model.JC_SchoolConfig
										{
											ColumnID = model.ColumnID.ToString(),
											EnterSchoolYear = dateTime.Year.ToString(),
											MaxStudentNum = new int?(1)
										});
									}
									else
									{
										if (model3.MaxStudentNum == null)
										{
											model3.MaxStudentNum = new int?(1);
										}
										else
										{
											model3.MaxStudentNum = new int?(model3.MaxStudentNum.Value + 1);
										}
										jc_SchoolConfig.Update(model3);
									}
									aspnet_UsersInRoles2.Add(new YunEdu.Model.aspnet_UsersInRoles
									{
										RoleId = model2.RoleId,
										UserId = new Guid(membershipUser.ProviderUserKey.ToString()),
										ColumnID = model.ColumnID,
										ColumnDepth = model2.ColumnDepth,
										ColumnPath = model2.ColumnPath
									});
									aspnet_Membership2 = aspnet_Membership.GetModel(new Guid(membershipUser.ProviderUserKey.ToString()));
									aspnet_Membership2.ColumnID = this.modelStudent.ColumnId.Value;
									aspnet_Membership2.ColumnPath = this.modelStudent.ColumnPath;
									aspnet_Membership2.DPassword = DESEncrypt.Encrypt(text18, "t@oZh1#888~");
									Regex regex2 = new Regex("(^\\d{15}$)|(^\\d{17}([0-9]|X|x)$)");
									if (regex2.IsMatch(text4) && PageValidate.CheckIDCard(text4))
									{
										aspnet_Membership2.IDCardNo = text4;
									}
									aspnet_Membership2.CName = this.modelStudent.StudentName;
									aspnet_Membership2.StudentCode = this.modelStudent.StudentCode;
									aspnet_Membership2.UserName = text;
									aspnet_Membership.Update(aspnet_Membership2);
									this.bll_student.CreateTimetable(base.ModelTermInfos(model.ColumnID.ToString()).ID, this.modelStudent.ID);
								}
								catch (Exception)
								{
									this.DeleteStudent(this.modelStudent.ID);
									aspnet_UsersInRoles.Delete(new Guid(membershipUser.ProviderUserKey.ToString()), model2.RoleId, model.ColumnID);
									this.bllUsers.Delete(AdminCommonJC.ApplicationName, new Guid(membershipUser.ProviderUserKey.ToString()));
									aspnet_Membership.Delete(new Guid(membershipUser.ProviderUserKey.ToString()));
									stringBuilder.Append(string.Concat(new string[]
									{
										"<li>学生：",
										text2,
										" 学籍号：",
										text3,
										"格式不正确,请按照模板进行填写！</li>"
									}));
									goto IL_18D8;
								}
								stringBuilder.Append(string.Concat(new string[]
								{
									"<li><span style=\"color:green;\">学生姓名：",
									this.modelStudent.StudentName,
									" 学籍号：",
									text3,
									"，成功导入！</span></li>"
								}));
								YunEdu.Model.JC_FamilyInfos jc_FamilyInfos = new YunEdu.Model.JC_FamilyInfos();
								YunEdu.Model.JC_FamilyInfos jc_FamilyInfos2 = new YunEdu.Model.JC_FamilyInfos();
								bool flag = false;
								try
								{
									if (string.IsNullOrEmpty(text14))
									{
										goto IL_18D8;
									}
									if (!PageValidate.IsMobilePhone(text15))
									{
										stringBuilder.Append(string.Concat(new string[]
										{
											"<li>学生",
											text2,
											"家庭成员：",
											text14,
											"手机号有误!</li>"
										}));
										goto IL_18D8;
									}
									DataTable dataTable2 = new YunEdu.BLL.aspnet_Membership().GetList("MobilePhone='" + DESEncrypt.Encrypt(text15) + "'").Tables[0];
									if (dataTable2.Rows.Count == 0)
									{
										string userNameByTelPhone = this.bllFamily.GetUserNameByTelPhone(text15);
										try
										{
											membershipUser2 = Membership.CreateUser(userNameByTelPhone, "123456");
											goto IL_13AB;
										}
										catch (Exception)
										{
											flag = true;
											goto IL_13AB;
										}
									}
									membershipUser2 = Membership.GetUser(dataTable2.Rows[0]["UserId"]);
									IL_13AB:
									if (!flag)
									{
										jc_FamilyInfos.ColumnID = new int?(model.ColumnID);
										jc_FamilyInfos.ColumnPath = model.ColumnPath;
										jc_FamilyInfos.StudentCode = text3;
										jc_FamilyInfos.UserId = new Guid(membershipUser2.ProviderUserKey.ToString());
										jc_FamilyInfos.UserName = membershipUser2.UserName;
										jc_FamilyInfos.Name = text14;
										jc_FamilyInfos.RelationCode = relationCode;
										jc_FamilyInfos.CurrentAddress = currentAddress2;
										jc_FamilyInfos.RegisterPlace = registerPlace;
										jc_FamilyInfos.TelPhone = text15;
										jc_FamilyInfos.IsGuardian = true;
										jc_FamilyInfos.WorkUnit = workUnit;
										jc_FamilyInfos.ID = Guid.NewGuid();
										YunEdu.Model.JC_FamilyInfos model4 = this.bllFamily.GetModel(jc_FamilyInfos.Name, jc_FamilyInfos.TelPhone);
										if (model4 == null)
										{
											this.bllFamily.Add(jc_FamilyInfos);
										}
										else
										{
											jc_FamilyInfos.ID = model4.ID;
											this.bllFamily.Update(jc_FamilyInfos);
										}
										this.bllUserRole.AddUserToRole("Parents", model.ColumnID, new Guid(membershipUser2.ProviderUserKey.ToString()));
										aspnet_Membership2 = aspnet_Membership.GetModel(new Guid(membershipUser2.ProviderUserKey.ToString()));
										aspnet_Membership2.ColumnID = jc_FamilyInfos.ColumnID.Value;
										aspnet_Membership2.ColumnPath = jc_FamilyInfos.ColumnPath;
										aspnet_Membership2.DPassword = DESEncrypt.Encrypt(text18, "t@oZh1#888~");
										aspnet_Membership2.CName = jc_FamilyInfos.Name;
										aspnet_Membership2.UserName = membershipUser2.UserName;
										aspnet_Membership2.MobilePhone = DESEncrypt.Encrypt(text15);
										aspnet_Membership.Update(aspnet_Membership2);
									}
									if (this.bllFamily.GetRecordCount(string.Format("StudentId='{0}' AND FamilyId='{1}'", this.modelStudent.ID, jc_FamilyInfos.ID)) == 0)
									{
										this.bllFamily.AddStuFamily(this.modelStudent.ID, jc_FamilyInfos.ID, jc_FamilyInfos.RelationCode);
									}
								}
								catch (Exception)
								{
									stringBuilder.Append(string.Concat(new string[]
									{
										"<li>学生",
										text2,
										"家庭成员：",
										text14,
										"创建失败!</li>"
									}));
								}
								flag = false;
								try
								{
									if (!string.IsNullOrEmpty(text16))
									{
										if (!PageValidate.IsMobilePhone(text17))
										{
											stringBuilder.Append(string.Concat(new string[]
											{
												"<li>学生",
												text2,
												"家庭成员：",
												text17,
												"手机号有误!</li>"
											}));
										}
										else
										{
											DataTable dataTable3 = new YunEdu.BLL.aspnet_Membership().GetList("MobilePhone='" + DESEncrypt.Encrypt(text17) + "'").Tables[0];
											if (dataTable3.Rows.Count == 0)
											{
												string userNameByTelPhone2 = this.bllFamily.GetUserNameByTelPhone(text17);
												try
												{
													membershipUser3 = Membership.CreateUser(userNameByTelPhone2, "123456");
													goto IL_16AF;
												}
												catch (Exception)
												{
													flag = true;
													goto IL_16AF;
												}
											}
											membershipUser3 = Membership.GetUser(dataTable3.Rows[0]["UserId"]);
											IL_16AF:
											if (!flag)
											{
												jc_FamilyInfos2.ColumnID = new int?(model.ColumnID);
												jc_FamilyInfos2.ColumnPath = model.ColumnPath;
												jc_FamilyInfos2.StudentCode = text3;
												jc_FamilyInfos2.UserId = new Guid(membershipUser3.ProviderUserKey.ToString());
												jc_FamilyInfos2.UserName = membershipUser3.UserName;
												jc_FamilyInfos2.Name = text16;
												jc_FamilyInfos2.RelationCode = relationCode2;
												jc_FamilyInfos2.CurrentAddress = currentAddress3;
												jc_FamilyInfos2.RegisterPlace = registerPlace2;
												jc_FamilyInfos2.TelPhone = text17;
												jc_FamilyInfos2.IsGuardian = true;
												jc_FamilyInfos2.WorkUnit = workUnit2;
												jc_FamilyInfos2.ID = Guid.NewGuid();
												YunEdu.Model.JC_FamilyInfos model5 = this.bllFamily.GetModel(jc_FamilyInfos2.Name, jc_FamilyInfos2.TelPhone);
												if (model5 == null)
												{
													this.bllFamily.Add(jc_FamilyInfos2);
												}
												else
												{
													jc_FamilyInfos2.ID = model5.ID;
													this.bllFamily.Update(jc_FamilyInfos2);
												}
												this.bllUserRole.AddUserToRole("Parents", model.ColumnID, new Guid(membershipUser3.ProviderUserKey.ToString()));
												aspnet_Membership2 = aspnet_Membership.GetModel(new Guid(membershipUser3.ProviderUserKey.ToString()));
												aspnet_Membership2.ColumnID = jc_FamilyInfos2.ColumnID.Value;
												aspnet_Membership2.ColumnPath = jc_FamilyInfos2.ColumnPath;
												aspnet_Membership2.DPassword = DESEncrypt.Encrypt(text18, "t@oZh1#888~");
												aspnet_Membership2.CName = jc_FamilyInfos2.Name;
												aspnet_Membership2.UserName = membershipUser3.UserName;
												aspnet_Membership2.MobilePhone = DESEncrypt.Encrypt(text15);
												aspnet_Membership.Update(aspnet_Membership2);
											}
											if (this.bllFamily.GetRecordCount(string.Format("StudentId='{0}' AND FamilyId='{1}'", this.modelStudent.ID, jc_FamilyInfos2.ID)) == 0)
											{
												this.bllFamily.AddStuFamily(this.modelStudent.ID, jc_FamilyInfos2.ID, jc_FamilyInfos2.RelationCode);
											}
										}
									}
								}
								catch (Exception)
								{
									stringBuilder.Append(string.Concat(new string[]
									{
										"<li>学生",
										text2,
										"家庭成员：",
										text16,
										"创建失败!</li>"
									}));
								}
							}
						}
					}
				}
				IL_18D8:;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000B56 RID: 2902 RVA: 0x000F6364 File Offset: 0x000F4564
		private static void CreateCellCustom(HSSFRow dr, HSSFCellStyle titleStyle, HSSFCellStyle cellStyle, bool isTitle = false, bool isExeclTitle = false)
		{
			for (int i = 0; i < 8; i++)
			{
				HSSFCell hssfcell = (HSSFCell)dr.CreateCell(i);
				if (!isExeclTitle)
				{
					if (isTitle)
					{
						hssfcell.CellStyle = titleStyle;
					}
					else if (i == 0 || i == 2 || i == 4 || i == 6)
					{
						hssfcell.CellStyle = titleStyle;
					}
					else
					{
						hssfcell.CellStyle = cellStyle;
					}
				}
			}
		}

		// Token: 0x06000B57 RID: 2903 RVA: 0x000F63BC File Offset: 0x000F45BC
		public static void ExportEasy(DataTable dtSource, string strFileName, string rootPath, DataTable dict)
		{
			YunEdu.BLL.JC_GradeInfos jc_GradeInfos = new YunEdu.BLL.JC_GradeInfos();
			YunEdu.Model.JC_GradeInfos jc_GradeInfos2 = new YunEdu.Model.JC_GradeInfos();
			YunEdu.BLL.JC_ClassInfos jc_ClassInfos = new YunEdu.BLL.JC_ClassInfos();
			YunEdu.Model.JC_ClassInfos jc_ClassInfos2 = new YunEdu.Model.JC_ClassInfos();
			HSSFWorkbook hssfworkbook = new HSSFWorkbook();
			HSSFCellStyle hssfcellStyle = (HSSFCellStyle)hssfworkbook.CreateCellStyle();
			hssfcellStyle.BorderBottom = NPOI.SS.UserModel.BorderStyle.THIN;
			hssfcellStyle.BorderLeft = NPOI.SS.UserModel.BorderStyle.THIN;
			hssfcellStyle.BorderRight = NPOI.SS.UserModel.BorderStyle.THIN;
			hssfcellStyle.BorderTop = NPOI.SS.UserModel.BorderStyle.THIN;
			hssfcellStyle.VerticalAlignment = VerticalAlignment.CENTER;
			hssfcellStyle.Alignment = HorizontalAlignment.CENTER;
			HSSFCellStyle hssfcellStyle2 = (HSSFCellStyle)hssfworkbook.CreateCellStyle();
			hssfcellStyle2.BorderBottom = NPOI.SS.UserModel.BorderStyle.THIN;
			hssfcellStyle2.BorderLeft = NPOI.SS.UserModel.BorderStyle.THIN;
			hssfcellStyle2.BorderRight = NPOI.SS.UserModel.BorderStyle.THIN;
			hssfcellStyle2.BorderTop = NPOI.SS.UserModel.BorderStyle.THIN;
			hssfcellStyle2.VerticalAlignment = VerticalAlignment.CENTER;
			hssfcellStyle2.Alignment = HorizontalAlignment.LEFT;
			for (int i = 0; i < dtSource.Rows.Count; i++)
			{
				HSSFSheet hssfsheet = (HSSFSheet)hssfworkbook.CreateSheet(dtSource.Rows[i]["StudentName"].ToString());
				hssfsheet.SetColumnWidth(0, 2048);
				hssfsheet.SetColumnWidth(1, 7424);
				hssfsheet.SetColumnWidth(2, 2048);
				hssfsheet.SetColumnWidth(3, 6912);
				hssfsheet.SetColumnWidth(4, 2048);
				hssfsheet.SetColumnWidth(5, 7424);
				hssfsheet.SetColumnWidth(6, 2048);
				hssfsheet.SetColumnWidth(7, 6912);
				HSSFRow hssfrow = (HSSFRow)hssfsheet.CreateRow(0);
				HSSFRow hssfrow2 = (HSSFRow)hssfsheet.CreateRow(1);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow, hssfcellStyle, hssfcellStyle2, true, true);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow2, hssfcellStyle, hssfcellStyle2, true, true);
				hssfrow.GetCell(0).SetCellValue("学生信息表");
				hssfrow.Height = 440;
				hssfsheet.AddMergedRegion(new CellRangeAddress(0, 0, 0, 7));
				hssfrow2.GetCell(0).SetCellValue("学校名称：");
				hssfsheet.AddMergedRegion(new CellRangeAddress(1, 1, 0, 7));
				HSSFCellStyle hssfcellStyle3 = (HSSFCellStyle)hssfworkbook.CreateCellStyle();
				hssfcellStyle3.VerticalAlignment = VerticalAlignment.CENTER;
				hssfcellStyle3.Alignment = HorizontalAlignment.CENTER;
				HSSFFont hssffont = (HSSFFont)hssfworkbook.CreateFont();
				hssffont.FontHeight = 400.0;
				hssffont.Boldweight = 700;
				hssfcellStyle3.SetFont(hssffont);
				hssfrow.GetCell(0).CellStyle = hssfcellStyle3;
				HSSFCellStyle hssfcellStyle4 = (HSSFCellStyle)hssfworkbook.CreateCellStyle();
				hssfcellStyle4.VerticalAlignment = VerticalAlignment.CENTER;
				hssfcellStyle4.Alignment = HorizontalAlignment.CENTER;
				hssfcellStyle4.Alignment = HorizontalAlignment.LEFT;
				hssfrow2.GetCell(0).CellStyle = hssfcellStyle4;
				HSSFRow hssfrow3 = (HSSFRow)hssfsheet.CreateRow(2);
				HSSFCell hssfcell = (HSSFCell)hssfrow3.CreateCell(0);
				hssfcell.SetCellValue("编号");
				HSSFCell hssfcell2 = (HSSFCell)hssfrow3.CreateCell(1);
				hssfcell2.SetCellValue("项目名称");
				HSSFCell hssfcell3 = (HSSFCell)hssfrow3.CreateCell(2);
				hssfcell3.SetCellValue("单位");
				HSSFCell hssfcell4 = (HSSFCell)hssfrow3.CreateCell(3);
				hssfcell4.SetCellValue("基础数据");
				HSSFCell hssfcell5 = (HSSFCell)hssfrow3.CreateCell(4);
				hssfcell5.SetCellValue("编号");
				HSSFCell hssfcell6 = (HSSFCell)hssfrow3.CreateCell(5);
				hssfcell6.SetCellValue("项目名称");
				HSSFCell hssfcell7 = (HSSFCell)hssfrow3.CreateCell(6);
				hssfcell7.SetCellValue("单位");
				HSSFCell hssfcell8 = (HSSFCell)hssfrow3.CreateCell(7);
				hssfcell8.SetCellValue("基础数据");
				hssfcell.CellStyle = (hssfcell2.CellStyle = (hssfcell3.CellStyle = (hssfcell4.CellStyle = (hssfcell5.CellStyle = (hssfcell6.CellStyle = (hssfcell7.CellStyle = (hssfcell8.CellStyle = hssfcellStyle)))))));
				HSSFRow hssfrow4 = (HSSFRow)hssfsheet.CreateRow(3);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow4, hssfcellStyle, hssfcellStyle2, false, false);
				hssfsheet.AddMergedRegion(new CellRangeAddress(3, 3, 0, 7));
				hssfrow4.GetCell(0).SetCellValue("学生个人基础信息");
				HSSFRow hssfrow5 = (HSSFRow)hssfsheet.CreateRow(4);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow5, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow5.GetCell(0).SetCellValue("1");
				hssfrow5.GetCell(1).SetCellValue("姓名★");
				hssfrow5.GetCell(3).SetCellValue(dtSource.Rows[i]["StudentName"].ToString());
				hssfrow5.GetCell(4).SetCellValue("8");
				hssfrow5.GetCell(5).SetCellValue("身份证件类型★");
				if (dtSource.Rows[i]["CardTypeCode"] != null)
				{
					hssfrow5.GetCell(7).SetCellValue(JC_StudentInfos_list_main.TranslateCode(dict, "31", dtSource.Rows[i]["CardTypeCode"].ToString()));
				}
				HSSFRow hssfrow6 = (HSSFRow)hssfsheet.CreateRow(5);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow6, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow6.GetCell(0).SetCellValue("2");
				hssfrow6.GetCell(1).SetCellValue("性别★");
				if (dtSource.Rows[i]["Sex"] != null)
				{
					hssfrow6.GetCell(3).SetCellValue(JC_StudentInfos_list_main.TranslateCode(dict, "27", dtSource.Rows[i]["Sex"].ToString()));
				}
				hssfrow6.GetCell(4).SetCellValue("9");
				hssfrow6.GetCell(5).SetCellValue("身份证件号");
				if (dtSource.Rows[i]["IdCardNo"] != null)
				{
					hssfrow6.GetCell(7).SetCellValue(dtSource.Rows[i]["IdCardNo"].ToString());
				}
				HSSFRow hssfrow7 = (HSSFRow)hssfsheet.CreateRow(6);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow7, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow7.GetCell(0).SetCellValue("3");
				hssfrow7.GetCell(1).SetCellValue("出生日期★");
				if (dtSource.Rows[i]["BirthDay"] != null && !string.IsNullOrEmpty(dtSource.Rows[i]["BirthDay"].ToString()))
				{
					hssfrow7.GetCell(3).SetCellValue(Convert.ToDateTime(dtSource.Rows[i]["BirthDay"].ToString()).ToString("yyyy-MM-dd"));
				}
				hssfrow7.GetCell(4).SetCellValue("10");
				hssfrow7.GetCell(5).SetCellValue("港澳台侨外★");
				if (dtSource.Rows[i]["GATQW"] != null)
				{
					hssfrow7.GetCell(7).SetCellValue(JC_StudentInfos_list_main.TranslateCode(dict, "49", dtSource.Rows[i]["GATQW"].ToString()));
				}
				HSSFRow hssfrow8 = (HSSFRow)hssfsheet.CreateRow(7);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow8, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow8.GetCell(0).SetCellValue("4");
				hssfrow8.GetCell(1).SetCellValue("出生地★");
				if (dtSource.Rows[i]["AreaCode"] != null)
				{
					hssfrow8.GetCell(3).SetCellValue(JC_StudentInfos_list_main.TranslateCode(dict, "50", dtSource.Rows[i]["AreaCode"].ToString()));
				}
				hssfrow8.GetCell(4).SetCellValue("11");
				hssfrow8.GetCell(5).SetCellValue("政治面貌");
				if (dtSource.Rows[i]["PoliticsCode"] != null)
				{
					hssfrow8.GetCell(7).SetCellValue(JC_StudentInfos_list_main.TranslateCode(dict, "33", dtSource.Rows[i]["PoliticsCode"].ToString()));
				}
				HSSFRow hssfrow9 = (HSSFRow)hssfsheet.CreateRow(8);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow9, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow9.GetCell(0).SetCellValue("5");
				hssfrow9.GetCell(1).SetCellValue("籍贯★");
				if (dtSource.Rows[i]["Native"] != null)
				{
					hssfrow9.GetCell(3).SetCellValue(dtSource.Rows[i]["Native"].ToString());
				}
				hssfrow9.GetCell(4).SetCellValue("12");
				hssfrow9.GetCell(5).SetCellValue("健康状况★");
				if (dtSource.Rows[i]["HealthStatusCode"] != null)
				{
					hssfrow9.GetCell(7).SetCellValue(JC_StudentInfos_list_main.TranslateCode(dict, "35", dtSource.Rows[i]["HealthStatusCode"].ToString()));
				}
				HSSFRow hssfrow10 = (HSSFRow)hssfsheet.CreateRow(9);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow10, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow10.GetCell(0).SetCellValue("6");
				hssfrow10.GetCell(1).SetCellValue("民族★");
				if (dtSource.Rows[i]["NationCode"] != null)
				{
					hssfrow10.GetCell(3).SetCellValue(JC_StudentInfos_list_main.TranslateCode(dict, "29", dtSource.Rows[i]["NationCode"].ToString()));
				}
				hssfrow10.GetCell(4).SetCellValue("13");
				hssfrow10.GetCell(5).SetCellValue("血型");
				if (dtSource.Rows[i]["BloodTypeCode"] != null)
				{
					hssfrow10.GetCell(7).SetCellValue(JC_StudentInfos_list_main.TranslateCode(dict, "36", dtSource.Rows[i]["BloodTypeCode"].ToString()));
				}
				HSSFRow hssfrow11 = (HSSFRow)hssfsheet.CreateRow(10);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow11, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow11.GetCell(0).SetCellValue("7");
				hssfrow11.GetCell(1).SetCellValue("国籍/地区★");
				if (dtSource.Rows[i]["NationalityCode"] != null)
				{
					hssfrow11.GetCell(3).SetCellValue(JC_StudentInfos_list_main.TranslateCode(dict, "45", dtSource.Rows[i]["NationalityCode"].ToString()));
				}
				hssfrow11.GetCell(4).SetCellValue("14");
				hssfrow11.GetCell(5).SetCellValue("照片★");
				HSSFRow hssfrow12 = (HSSFRow)hssfsheet.CreateRow(11);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow12, hssfcellStyle, hssfcellStyle2, false, false);
				hssfsheet.AddMergedRegion(new CellRangeAddress(11, 11, 0, 7));
				hssfrow12.GetCell(0).SetCellValue("学生个人辅助信息");
				HSSFRow hssfrow13 = (HSSFRow)hssfsheet.CreateRow(12);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow13, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow13.GetCell(0).SetCellValue("15");
				hssfrow13.GetCell(1).SetCellValue("姓名拼音");
				if (dtSource.Rows[i]["NamePY"] != null)
				{
					hssfrow13.GetCell(3).SetCellValue(dtSource.Rows[i]["NamePY"].ToString());
				}
				hssfrow13.GetCell(4).SetCellValue("18");
				hssfrow13.GetCell(5).SetCellValue("户口所在地★");
				if (dtSource.Rows[i]["RegisteredPlace"] != null)
				{
					hssfrow13.GetCell(7).SetCellValue(dtSource.Rows[i]["RegisteredPlace"].ToString());
				}
				HSSFRow hssfrow14 = (HSSFRow)hssfsheet.CreateRow(13);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow14, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow14.GetCell(0).SetCellValue("16");
				hssfrow14.GetCell(1).SetCellValue("曾用名");
				if (dtSource.Rows[i]["UsedName"] != null)
				{
					hssfrow14.GetCell(3).SetCellValue(dtSource.Rows[i]["UsedName"].ToString());
				}
				hssfrow14.GetCell(4).SetCellValue("19");
				hssfrow14.GetCell(5).SetCellValue("户口性质★");
				if (dtSource.Rows[i]["RegisteredTypeCode"] != null)
				{
					hssfrow14.GetCell(7).SetCellValue(JC_StudentInfos_list_main.TranslateCode(dict, "38", dtSource.Rows[i]["RegisteredTypeCode"].ToString()));
				}
				HSSFRow hssfrow15 = (HSSFRow)hssfsheet.CreateRow(14);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow15, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow15.GetCell(0).SetCellValue("17");
				hssfrow15.GetCell(1).SetCellValue("身份证件有效期");
				if (dtSource.Rows[i]["IdCardIndate"] != null)
				{
					hssfrow15.GetCell(3).SetCellValue(dtSource.Rows[i]["IdCardIndate"].ToString());
				}
				hssfrow15.GetCell(4).SetCellValue("20");
				hssfrow15.GetCell(5).SetCellValue("特长");
				if (dtSource.Rows[i]["Specialty"] != null)
				{
					hssfrow15.GetCell(7).SetCellValue(dtSource.Rows[i]["Specialty"].ToString());
				}
				HSSFRow hssfrow16 = (HSSFRow)hssfsheet.CreateRow(15);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow16, hssfcellStyle, hssfcellStyle2, false, false);
				hssfsheet.AddMergedRegion(new CellRangeAddress(15, 15, 0, 7));
				hssfrow16.GetCell(0).SetCellValue("学生学籍基本信息");
				HSSFRow hssfrow17 = (HSSFRow)hssfsheet.CreateRow(16);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow17, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow17.GetCell(0).SetCellValue("21");
				hssfrow17.GetCell(1).SetCellValue("学籍辅号");
				if (dtSource.Rows[i]["StuAssistNo"] != null)
				{
					hssfrow17.GetCell(3).SetCellValue(dtSource.Rows[i]["StuAssistNo"].ToString());
				}
				hssfrow17.GetCell(4).SetCellValue("26");
				hssfrow17.GetCell(5).SetCellValue("入学年月★");
				hssfrow17.GetCell(6).SetCellValue("年/月");
				if (dtSource.Rows[i]["ToSchoolYear"] != null && !string.IsNullOrEmpty(dtSource.Rows[i]["ToSchoolYear"].ToString()))
				{
					hssfrow17.GetCell(7).SetCellValue(Convert.ToDateTime(dtSource.Rows[i]["ToSchoolYear"].ToString()).ToString("yyyy/MM"));
				}
				HSSFRow hssfrow18 = (HSSFRow)hssfsheet.CreateRow(17);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow18, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow18.GetCell(0).SetCellValue("22");
				hssfrow18.GetCell(1).SetCellValue("校号");
				if (dtSource.Rows[i]["StuInSchoolNo"] != null)
				{
					hssfrow18.GetCell(3).SetCellValue(dtSource.Rows[i]["StuInSchoolNo"].ToString());
				}
				hssfrow18.GetCell(4).SetCellValue("27");
				hssfrow18.GetCell(5).SetCellValue("入学方式★");
				if (dtSource.Rows[i]["ToSchoolCode"] != null)
				{
					hssfrow18.GetCell(7).SetCellValue(JC_StudentInfos_list_main.TranslateCode(dict, "42", dtSource.Rows[i]["ToSchoolCode"].ToString()));
				}
				HSSFRow hssfrow19 = (HSSFRow)hssfsheet.CreateRow(18);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow19, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow19.GetCell(0).SetCellValue("23");
				hssfrow19.GetCell(1).SetCellValue("班号");
				if (dtSource.Rows[i]["StuInClassNo"] != null)
				{
					hssfrow19.GetCell(3).SetCellValue(dtSource.Rows[i]["StuInClassNo"].ToString());
				}
				hssfrow19.GetCell(4).SetCellValue("28");
				hssfrow19.GetCell(5).SetCellValue("就读方式★");
				if (dtSource.Rows[i]["AttendSchoolCode"] != null)
				{
					hssfrow19.GetCell(7).SetCellValue(JC_StudentInfos_list_main.TranslateCode(dict, "62", dtSource.Rows[i]["AttendSchoolCode"].ToString()));
				}
				HSSFRow hssfrow20 = (HSSFRow)hssfsheet.CreateRow(19);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow20, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow20.GetCell(0).SetCellValue("24");
				hssfrow20.GetCell(1).SetCellValue("年级");
				if (dtSource.Rows[i]["GradeID"] != null && !string.IsNullOrEmpty(dtSource.Rows[i]["GradeID"].ToString()))
				{
					jc_GradeInfos2 = jc_GradeInfos.GetModel(new Guid(dtSource.Rows[i]["GradeID"].ToString()));
					if (jc_GradeInfos2 != null)
					{
						hssfrow20.GetCell(3).SetCellValue(jc_GradeInfos2.GradeName);
					}
				}
				hssfrow20.GetCell(4).SetCellValue("29");
				hssfrow20.GetCell(5).SetCellValue("学生来源");
				if (dtSource.Rows[i]["StudentSourceCode"] != null)
				{
					hssfrow20.GetCell(7).SetCellValue(JC_StudentInfos_list_main.TranslateCode(dict, "43", dtSource.Rows[i]["StudentSourceCode"].ToString()));
				}
				HSSFRow hssfrow21 = (HSSFRow)hssfsheet.CreateRow(20);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow21, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow21.GetCell(0).SetCellValue("25");
				hssfrow21.GetCell(1).SetCellValue("班级");
				if (dtSource.Rows[i]["ClassID"] != null && !string.IsNullOrEmpty(dtSource.Rows[i]["ClassID"].ToString()))
				{
					jc_ClassInfos2 = jc_ClassInfos.GetModel(new Guid(dtSource.Rows[i]["ClassID"].ToString()));
					if (jc_ClassInfos2 != null)
					{
						hssfrow21.GetCell(3).SetCellValue(jc_ClassInfos2.ClassName);
					}
				}
				HSSFRow hssfrow22 = (HSSFRow)hssfsheet.CreateRow(21);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow22, hssfcellStyle, hssfcellStyle2, false, false);
				hssfsheet.AddMergedRegion(new CellRangeAddress(20, 20, 0, 7));
				hssfrow22.GetCell(0).SetCellValue("学生个人联系信息");
				HSSFRow hssfrow23 = (HSSFRow)hssfsheet.CreateRow(22);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow23, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow23.GetCell(0).SetCellValue("30");
				hssfrow23.GetCell(1).SetCellValue("现住址★");
				if (dtSource.Rows[i]["CurrentAddress"] != null)
				{
					hssfrow23.GetCell(3).SetCellValue(dtSource.Rows[i]["CurrentAddress"].ToString());
				}
				hssfrow23.GetCell(4).SetCellValue("34");
				hssfrow23.GetCell(5).SetCellValue("邮政编码★");
				if (dtSource.Rows[i]["PostalCode"] != null)
				{
					hssfrow23.GetCell(7).SetCellValue(dtSource.Rows[i]["PostalCode"].ToString());
				}
				HSSFRow hssfrow24 = (HSSFRow)hssfsheet.CreateRow(23);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow24, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow24.GetCell(0).SetCellValue("31");
				hssfrow24.GetCell(1).SetCellValue("通信地址★");
				if (dtSource.Rows[i]["CommunicateAddress"] != null)
				{
					hssfrow24.GetCell(3).SetCellValue(dtSource.Rows[i]["CommunicateAddress"].ToString());
				}
				hssfrow24.GetCell(4).SetCellValue("35");
				hssfrow24.GetCell(5).SetCellValue("电子信箱");
				if (dtSource.Rows[i]["Email"] != null)
				{
					hssfrow24.GetCell(7).SetCellValue(dtSource.Rows[i]["Email"].ToString());
				}
				HSSFRow hssfrow25 = (HSSFRow)hssfsheet.CreateRow(24);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow25, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow25.GetCell(0).SetCellValue("32");
				hssfrow25.GetCell(1).SetCellValue("家庭地址★");
				if (dtSource.Rows[i]["HomeAddress"] != null)
				{
					hssfrow25.GetCell(3).SetCellValue(dtSource.Rows[i]["HomeAddress"].ToString());
				}
				hssfrow25.GetCell(4).SetCellValue("36");
				hssfrow25.GetCell(5).SetCellValue("主页地址");
				if (dtSource.Rows[i]["HomePage"] != null)
				{
					hssfrow25.GetCell(7).SetCellValue(dtSource.Rows[i]["HomePage"].ToString());
				}
				HSSFRow hssfrow26 = (HSSFRow)hssfsheet.CreateRow(25);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow26, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow26.GetCell(0).SetCellValue("33");
				hssfrow26.GetCell(1).SetCellValue("联系电话★");
				if (dtSource.Rows[i]["TelPhone"] != null)
				{
					hssfrow26.GetCell(3).SetCellValue(dtSource.Rows[i]["TelPhone"].ToString());
				}
				HSSFRow hssfrow27 = (HSSFRow)hssfsheet.CreateRow(26);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow27, hssfcellStyle, hssfcellStyle2, false, false);
				hssfsheet.AddMergedRegion(new CellRangeAddress(25, 25, 0, 7));
				hssfrow27.GetCell(0).SetCellValue("学生个人扩展信息");
				HSSFRow hssfrow28 = (HSSFRow)hssfsheet.CreateRow(27);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow28, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow28.GetCell(0).SetCellValue("37");
				hssfrow28.GetCell(1).SetCellValue("是否独生子女★");
				if (dtSource.Rows[i]["IsOnlyChild"] != null)
				{
					hssfrow28.GetCell(3).SetCellValue(((bool)dtSource.Rows[i]["IsOnlyChild"]) ? "是" : "否");
				}
				hssfrow28.GetCell(4).SetCellValue("43");
				hssfrow28.GetCell(5).SetCellValue("随班就读");
				if (dtSource.Rows[i]["WithClassCode"] != null)
				{
					hssfrow28.GetCell(7).SetCellValue(JC_StudentInfos_list_main.TranslateCode(dict, "19", dtSource.Rows[i]["WithClassCode"].ToString()));
				}
				HSSFRow hssfrow29 = (HSSFRow)hssfsheet.CreateRow(28);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow29, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow29.GetCell(0).SetCellValue("38");
				hssfrow29.GetCell(1).SetCellValue("是否受过学前教育★");
				if (dtSource.Rows[i]["IsPreschoolEdu"] != null)
				{
					hssfrow29.GetCell(3).SetCellValue(((bool)dtSource.Rows[i]["IsPreschoolEdu"]) ? "是" : "否");
				}
				hssfrow29.GetCell(4).SetCellValue("44");
				hssfrow29.GetCell(5).SetCellValue("残疾人类型");
				if (dtSource.Rows[i]["DisabilityTypeCode"] != null)
				{
					hssfrow29.GetCell(7).SetCellValue(JC_StudentInfos_list_main.TranslateCode(dict, "21", dtSource.Rows[i]["DisabilityTypeCode"].ToString()));
				}
				HSSFRow hssfrow30 = (HSSFRow)hssfsheet.CreateRow(29);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow30, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow30.GetCell(0).SetCellValue("39");
				hssfrow30.GetCell(1).SetCellValue("是否留守儿童★");
				if (dtSource.Rows[i]["IsLeftChildrenCode"] != null)
				{
					hssfrow30.GetCell(3).SetCellValue(JC_StudentInfos_list_main.TranslateCode(dict, "44", dtSource.Rows[i]["IsLeftChildrenCode"].ToString()));
				}
				hssfrow30.GetCell(4).SetCellValue("45");
				hssfrow30.GetCell(5).SetCellValue("是否由政府购买学位");
				if (dtSource.Rows[i]["IsGovBuyDegree"] != null)
				{
					hssfrow30.GetCell(7).SetCellValue(((bool)dtSource.Rows[i]["IsGovBuyDegree"]) ? "是" : "否");
				}
				HSSFRow hssfrow31 = (HSSFRow)hssfsheet.CreateRow(30);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow31, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow31.GetCell(0).SetCellValue("40");
				hssfrow31.GetCell(1).SetCellValue("是否进城务工人员随迁子女★");
				if (dtSource.Rows[i]["IsAccompanyingChildren"] != null)
				{
					hssfrow31.GetCell(3).SetCellValue(((bool)dtSource.Rows[i]["IsAccompanyingChildren"]) ? "是" : "否");
				}
				hssfrow31.GetCell(4).SetCellValue("46");
				hssfrow31.GetCell(5).SetCellValue("是否需要申请资助★");
				if (dtSource.Rows[i]["IsApplySupport"] != null)
				{
					hssfrow31.GetCell(7).SetCellValue(((bool)dtSource.Rows[i]["IsApplySupport"]) ? "是" : "否");
				}
				HSSFRow hssfrow32 = (HSSFRow)hssfsheet.CreateRow(31);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow32, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow32.GetCell(0).SetCellValue("41");
				hssfrow32.GetCell(1).SetCellValue("是否孤儿★");
				if (dtSource.Rows[i]["IsOrphan"] != null)
				{
					hssfrow32.GetCell(3).SetCellValue(((bool)dtSource.Rows[i]["IsOrphan"]) ? "是" : "否");
				}
				hssfrow32.GetCell(4).SetCellValue("47");
				hssfrow32.GetCell(5).SetCellValue("是否享受一补★");
				if (dtSource.Rows[i]["IsHaveSubsidy"] != null)
				{
					hssfrow32.GetCell(7).SetCellValue(((bool)dtSource.Rows[i]["IsHaveSubsidy"]) ? "是" : "否");
				}
				HSSFRow hssfrow33 = (HSSFRow)hssfsheet.CreateRow(32);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow33, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow33.GetCell(0).SetCellValue("42");
				hssfrow33.GetCell(1).SetCellValue("是否烈士或优抚子女★");
				if (dtSource.Rows[i]["IsMartyr"] != null)
				{
					hssfrow33.GetCell(3).SetCellValue(((bool)dtSource.Rows[i]["IsMartyr"]) ? "是" : "否");
				}
				HSSFRow hssfrow34 = (HSSFRow)hssfsheet.CreateRow(33);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow34, hssfcellStyle, hssfcellStyle2, false, false);
				hssfsheet.AddMergedRegion(new CellRangeAddress(32, 32, 0, 7));
				hssfrow34.GetCell(0).SetCellValue("学生上下学交通方式");
				HSSFRow hssfrow35 = (HSSFRow)hssfsheet.CreateRow(34);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow35, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow35.GetCell(0).SetCellValue("48");
				hssfrow35.GetCell(1).SetCellValue("上下学距离");
				hssfrow35.GetCell(2).SetCellValue("公里");
				if (dtSource.Rows[i]["SchoolDistance"] != null)
				{
					hssfrow35.GetCell(3).SetCellValue(dtSource.Rows[i]["SchoolDistance"].ToString());
				}
				hssfrow35.GetCell(4).SetCellValue("50");
				hssfrow35.GetCell(5).SetCellValue("是否需要乘坐校车");
				if (dtSource.Rows[i]["IsBySchoolBus"] != null)
				{
					hssfrow35.GetCell(7).SetCellValue(((bool)dtSource.Rows[i]["IsBySchoolBus"]) ? "是" : "否");
				}
				HSSFRow hssfrow36 = (HSSFRow)hssfsheet.CreateRow(35);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow36, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow36.GetCell(0).SetCellValue("49");
				hssfrow36.GetCell(1).SetCellValue("上下学交通方式");
				if (dtSource.Rows[i]["TrafficModesCode"] != null)
				{
					hssfrow36.GetCell(3).SetCellValue(JC_StudentInfos_list_main.TranslateCode(dict, "24", dtSource.Rows[i]["TrafficModesCode"].ToString()));
				}
				HSSFRow hssfrow37 = (HSSFRow)hssfsheet.CreateRow(36);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow37, hssfcellStyle, hssfcellStyle2, false, false);
				hssfsheet.AddMergedRegion(new CellRangeAddress(35, 35, 0, 7));
				hssfrow37.GetCell(0).SetCellValue("学生家庭成员或监护人信息一");
				HSSFRow hssfrow38 = (HSSFRow)hssfsheet.CreateRow(37);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow38, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow38.GetCell(0).SetCellValue("51");
				hssfrow38.GetCell(1).SetCellValue("家庭成员或监护人姓名★");
				hssfrow38.GetCell(4).SetCellValue("57");
				hssfrow38.GetCell(5).SetCellValue("户口所在地★");
				HSSFRow hssfrow39 = (HSSFRow)hssfsheet.CreateRow(38);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow39, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow39.GetCell(0).SetCellValue("52");
				hssfrow39.GetCell(1).SetCellValue("关系★");
				hssfrow39.GetCell(4).SetCellValue("58");
				hssfrow39.GetCell(5).SetCellValue("联系电话★");
				HSSFRow hssfrow40 = (HSSFRow)hssfsheet.CreateRow(39);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow40, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow40.GetCell(0).SetCellValue("53");
				hssfrow40.GetCell(1).SetCellValue("关系说明");
				hssfrow40.GetCell(4).SetCellValue("59");
				hssfrow40.GetCell(5).SetCellValue("是否监护人★");
				HSSFRow hssfrow41 = (HSSFRow)hssfsheet.CreateRow(40);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow41, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow41.GetCell(0).SetCellValue("54");
				hssfrow41.GetCell(1).SetCellValue("民族");
				hssfrow41.GetCell(4).SetCellValue("60");
				hssfrow41.GetCell(5).SetCellValue("身份证件类型");
				HSSFRow hssfrow42 = (HSSFRow)hssfsheet.CreateRow(41);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow42, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow42.GetCell(0).SetCellValue("55");
				hssfrow42.GetCell(1).SetCellValue("工作单位");
				hssfrow42.GetCell(4).SetCellValue("61");
				hssfrow42.GetCell(5).SetCellValue("身份证件号");
				HSSFRow hssfrow43 = (HSSFRow)hssfsheet.CreateRow(42);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow43, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow43.GetCell(0).SetCellValue("56");
				hssfrow43.GetCell(1).SetCellValue("现住址★");
				hssfrow43.GetCell(4).SetCellValue("62");
				hssfrow43.GetCell(5).SetCellValue("职务");
				HSSFRow hssfrow44 = (HSSFRow)hssfsheet.CreateRow(43);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow44, hssfcellStyle, hssfcellStyle2, false, false);
				hssfsheet.AddMergedRegion(new CellRangeAddress(42, 42, 0, 7));
				hssfrow44.GetCell(0).SetCellValue("学生家庭成员或监护人信息二");
				HSSFRow hssfrow45 = (HSSFRow)hssfsheet.CreateRow(44);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow45, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow45.GetCell(0).SetCellValue("63");
				hssfrow45.GetCell(1).SetCellValue("家庭成员或监护人姓名★");
				hssfrow45.GetCell(4).SetCellValue("69");
				hssfrow45.GetCell(5).SetCellValue("户口所在地★");
				HSSFRow hssfrow46 = (HSSFRow)hssfsheet.CreateRow(45);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow46, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow46.GetCell(0).SetCellValue("64");
				hssfrow46.GetCell(1).SetCellValue("关系★");
				hssfrow46.GetCell(4).SetCellValue("70");
				hssfrow46.GetCell(5).SetCellValue("联系电话★");
				HSSFRow hssfrow47 = (HSSFRow)hssfsheet.CreateRow(46);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow47, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow47.GetCell(0).SetCellValue("65");
				hssfrow47.GetCell(1).SetCellValue("关系说明");
				hssfrow47.GetCell(4).SetCellValue("71");
				hssfrow47.GetCell(5).SetCellValue("是否监护人★");
				HSSFRow hssfrow48 = (HSSFRow)hssfsheet.CreateRow(47);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow48, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow48.GetCell(0).SetCellValue("66");
				hssfrow48.GetCell(1).SetCellValue("民族");
				hssfrow48.GetCell(4).SetCellValue("72");
				hssfrow48.GetCell(5).SetCellValue("身份证件类型");
				HSSFRow hssfrow49 = (HSSFRow)hssfsheet.CreateRow(48);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow49, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow49.GetCell(0).SetCellValue("67");
				hssfrow49.GetCell(1).SetCellValue("工作单位");
				hssfrow49.GetCell(4).SetCellValue("73");
				hssfrow49.GetCell(5).SetCellValue("身份证件号");
				HSSFRow hssfrow50 = (HSSFRow)hssfsheet.CreateRow(49);
				JC_StudentInfos_list_main.CreateCellCustom(hssfrow50, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow50.GetCell(0).SetCellValue("68");
				hssfrow50.GetCell(1).SetCellValue("现住址★");
				hssfrow50.GetCell(4).SetCellValue("74");
				hssfrow50.GetCell(5).SetCellValue("职务");
			}
			string text = rootPath;
			foreach (string text2 in strFileName.Split(new char[]
			{
				'/'
			}))
			{
				if (!text2.Equals("") && !text2.Contains(".") && !text2.Contains(":"))
				{
					text = text + "\\" + text2;
					if (!Directory.Exists(text.Replace("\\\\", "\\")))
					{
						Directory.CreateDirectory(text);
					}
				}
			}
			using (new MemoryStream())
			{
				using (FileStream fileStream = new FileStream((rootPath + strFileName.Replace("/", "\\")).Replace("\\\\", "\\"), FileMode.Create, FileAccess.Write))
				{
					hssfworkbook.Write(fileStream);
				}
			}
		}

		// Token: 0x06000B58 RID: 2904 RVA: 0x000F881C File Offset: 0x000F6A1C
		private static string TranslateCode(DataTable dict, string typeId, string code)
		{
			string result = string.Empty;
			try
			{
				dict.DefaultView.RowFilter = string.Format("DictTypeId={0} and DictValue='{1}'", typeId, code);
				if (dict.DefaultView.Count > 0)
				{
					result = dict.DefaultView.ToTable().Rows[0]["DictText"].ToString();
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
		}

		// Token: 0x06000B59 RID: 2905 RVA: 0x000F8890 File Offset: 0x000F6A90
		private static string TranslateText(DataTable dict, string typeId, string text)
		{
			dict.DefaultView.RowFilter = string.Format("DictTypeId={0} and DictText='{1}'", typeId, text);
			string result = string.Empty;
			if (dict.DefaultView.Count > 0)
			{
				result = dict.DefaultView.ToTable().Rows[0]["DictValue"].ToString();
			}
			return result;
		}

		// Token: 0x06000B5A RID: 2906 RVA: 0x000F88EF File Offset: 0x000F6AEF
		private void DeleteStudent(Guid studentId)
		{
			this.bllUsers.DeleteStudent(studentId);
		}

		// Token: 0x06000B5B RID: 2907 RVA: 0x000F8900 File Offset: 0x000F6B00
		private string GetViewStr(DataRowView data, string ColumnName)
		{
			string result = string.Empty;
			if (base.RoleLevel.Contains(7.ToString()))
			{
				if (data["ID"].ToString().ToLower().Equals(base.UserId.ToString().ToLower()))
				{
					result = ((data[ColumnName] == null) ? "" : data[ColumnName].ToString());
				}
				else
				{
					result = "保密";
				}
			}
			else if (base.RoleLevel.Contains(6.ToString()))
			{
				if (this._module.ToLower().Equals("teacher"))
				{
					if (data["ClassID"] != null && !string.IsNullOrEmpty(data["ClassID"].ToString()))
					{
						YunEdu.Model.JC_ClassInfos model = this.bllClass.GetModel(new Guid(data["ClassID"].ToString()));
						if (model != null && model.TeacherNo.Equals(base.UserName))
						{
							result = ((data[ColumnName] == null) ? "" : data[ColumnName].ToString());
						}
						else
						{
							result = "保密";
						}
					}
					else
					{
						result = ((data[ColumnName] == null) ? "" : data[ColumnName].ToString());
					}
				}
				else if (base.RoleLevel.Contains(4.ToString()))
				{
					result = ((data[ColumnName] == null) ? "" : data[ColumnName].ToString());
				}
				else
				{
					result = "保密";
				}
			}
			else if (base.RoleLevel.Contains(8.ToString()))
			{
				YunEdu.Model.JC_FamilyInfos model2 = this.bllFamily.GetModel(new Guid(base.UserId));
				if (model2 != null && model2.StudentId.Equals(new Guid(data["ID"].ToString())))
				{
					result = ((data[ColumnName] == null) ? "" : data[ColumnName].ToString());
				}
				else
				{
					result = "保密";
				}
			}
			else if (this._module.ToLower().Equals("school"))
			{
				result = ((data[ColumnName] == null) ? "" : data[ColumnName].ToString());
			}
			else
			{
				result = "保密";
			}
			return result;
		}

		// Token: 0x06000B5C RID: 2908 RVA: 0x000F8B60 File Offset: 0x000F6D60
		private void ExportPhoto(DataTable dtStu)
		{
			string text = base.Server.MapPath("/") + CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files) + "/相片导出/";
			if (Directory.Exists(text))
			{
				Directory.Delete(text, true);
			}
			Directory.CreateDirectory(text);
			foreach (object obj in dtStu.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (dataRow["MyPhoto"].ToString() != "" && File.Exists(base.Server.MapPath("/") + dataRow["MyPhoto"].ToString().Trim()))
				{
					string text2 = dataRow["IdCardNo"].ToString();
					if (string.IsNullOrEmpty(text2))
					{
						text2 = dataRow["StudentName"].ToString();
					}
					File.Copy(base.Server.MapPath("/") + dataRow["MyPhoto"].ToString().Trim(), text + text2 + Path.GetExtension(dataRow["MyPhoto"].ToString().Trim()), true);
				}
			}
			if (Directory.GetFiles(text).Length > 0)
			{
				string text3 = base.Server.MapPath("/") + CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
				if (!Directory.Exists(text3))
				{
					DirectoryInfo directoryInfo = new DirectoryInfo(text3);
					directoryInfo.Create();
				}
				string text4 = "学生照片信息" + DateTime.Now.ToString("HHmmss") + ".zip";
				ZipHelper.CreateZip(text, text3 + text4);
				DirectoryInfo directoryInfo2 = new DirectoryInfo(text);
				directoryInfo2.Delete(true);
				base.Response.Clear();
				base.Response.ContentType = "application/x-zip-compressed";
				base.Response.AddHeader("Content-Disposition", "attachment;filename=" + base.Server.UrlEncode(text4));
				base.Response.TransmitFile(text3 + text4);
				return;
			}
			MessageBox.Show(this, "没有有效的照片信息需要导出！");
		}

		// Token: 0x06000B5D RID: 2909 RVA: 0x000F8DC8 File Offset: 0x000F6FC8
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.AspNetPager1.CurrentPageIndex = 1;
			this.BindData(false);
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x000F8DE0 File Offset: 0x000F6FE0
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			string text = "";
			if (!string.IsNullOrEmpty(this._schoolId))
			{
				YunEdu.Model.BM_Areas model = this.bllArea.GetModel(int.Parse(this._schoolId));
				if (model != null)
				{
					text = model.AreaCode;
				}
			}
			base.Response.Redirect(string.Concat(new object[]
			{
				"JC_StudentInfos_edit.aspx?t=",
				DESEncrypt.Decrypt(this._menuId),
				"&purl=",
				this._purl,
				"&action=",
				CodeTable.ActionType.Add,
				"&&schoolId=",
				this._schoolId,
				"&&GradeId=",
				this._gradeId,
				"&&ClassId=",
				this._classId,
				"&&areaCode=",
				text,
				"&&MenuId=",
				base.Request.QueryString["MenuId"]
			}));
		}

		// Token: 0x06000B5F RID: 2911 RVA: 0x000F8ED8 File Offset: 0x000F70D8
		protected void btnDel_Click(object sender, EventArgs e)
		{
			int num = 0;
			this.lblMessage.Text = "";
			foreach (object obj in this.gvStudents.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					Guid studentId = new Guid(this.gvStudents.DataKeys[gridViewRow.RowIndex][0].ToString());
					this.DeleteStudent(studentId);
				}
			}
			if (num == 0)
			{
				Type type = base.GetType();
				base.ClientScript.RegisterStartupScript(type, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
			}
			this.lblMessage.Text = "<li>成功删除" + num.ToString() + "位学生！</li>";
			this.BindData(false);
			base.ClientScript.RegisterStartupScript(base.GetType(), "refresh", "<script language=JavaScript>refreshTree('" + this.hidSchool.Value + "');</script>");
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x000F9014 File Offset: 0x000F7214
		protected void btnDeleteAll_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(this.hidSchool.Value))
			{
				MessageBox.Show(this, "请选择学校！");
				return;
			}
			string where = this.GetWhere(false);
			DataSet list = this.bll_student.GetList(where);
			if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					this.DeleteStudent(new Guid(dataRow["ID"].ToString()));
				}
			}
			MessageBox.Show(this, "删除成功！");
			this.BindData(false);
			base.ClientScript.RegisterStartupScript(base.GetType(), "refresh", "<script language=JavaScript>refreshTree('" + this.hidSchool.Value + "');</script>");
		}

		// Token: 0x06000B61 RID: 2913 RVA: 0x000F9134 File Offset: 0x000F7334
		protected void btnImport_Click(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				if (this.fuStudent.PostedFile != null && this.fuStudent.PostedFile.FileName.Length > 0)
				{
					if (string.IsNullOrEmpty(base.UserName))
					{
						MessageBox.Show(this, "登录超时请重新！");
						return;
					}
					if (Path.GetExtension(this.fuStudent.PostedFile.FileName) != ".xls")
					{
						MessageBox.Show(this, "请选择Excel文件!");
						return;
					}
					UpLoad upLoad = new UpLoad();
					UpLoad.UploadFileInfo uploadFileInfo = upLoad.UpLoadFileTemp(this.fuStudent, base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
					DataTable excelData = DataToExcel.GetExcelData(uploadFileInfo.AbsolutePath);
					stringBuilder.Append(this.ImportData(excelData, false));
					this.BindData(false);
				}
				else
				{
					MessageBox.Show(this, "请选择Excel文件!");
				}
			}
			catch (Exception ex)
			{
				stringBuilder.Append("<li>文件内容格式不正确，请按照模板进行填写！" + ex.ToString() + "</li>");
			}
			this.lblMessage.Text = stringBuilder.ToString();
			base.ClientScript.RegisterStartupScript(base.GetType(), "refresh", "<script language=JavaScript>refreshTree('" + this.hidSchool.Value + "');</script>");
		}

		// Token: 0x06000B62 RID: 2914 RVA: 0x000F9288 File Offset: 0x000F7488
		protected void btnExport_Click(object sender, EventArgs e)
		{
			try
			{
				YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
				DataTable dict = site_Dictionary.GetList("DictTypeId in (31,27,49,33,35,29,36,45,38,42,62,43,50,44)").Tables[0];
				string text = string.Empty;
				foreach (object obj in this.gvStudents.Rows)
				{
					GridViewRow gridViewRow = (GridViewRow)obj;
					CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
					if (checkBox != null && checkBox.Checked)
					{
						text = text + "'" + this.gvStudents.DataKeys[gridViewRow.RowIndex][0].ToString() + "',";
					}
				}
				if (!string.IsNullOrEmpty(text))
				{
					text = text.Substring(0, text.LastIndexOf(","));
					string strWhere = "ID in (" + text + ")";
					DataSet list = this.bll_student.GetList(strWhere);
					string text2 = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files) + "学生信息.xls";
					if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
					{
						JC_StudentInfos_list_main.ExportEasy(list.Tables[0], text2, base.Server.MapPath("/"), dict);
						base.Response.ContentType = "application/x-zip-compressed";
						base.Response.AddHeader("Content-Disposition", "attachment;filename=" + base.Server.UrlEncode("学生信息.xls"));
						string filename = base.Server.MapPath(text2);
						base.Response.TransmitFile(filename);
					}
				}
				else
				{
					MessageBox.Show(this, "请勾选要到导出的学生！");
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		// Token: 0x06000B63 RID: 2915 RVA: 0x000F94A4 File Offset: 0x000F76A4
		protected void btnDownload_Click(object sender, EventArgs e)
		{
			base.Response.Clear();
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("学生模板.xls", Encoding.UTF8));
			string filename = base.Server.MapPath("/Admin/jc_infos/templates/学生模板.xls");
			base.Response.TransmitFile(filename);
		}

		// Token: 0x06000B64 RID: 2916 RVA: 0x000F9512 File Offset: 0x000F7712
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData(false);
		}

		// Token: 0x06000B65 RID: 2917 RVA: 0x000F951C File Offset: 0x000F771C
		protected void btnNewStudentImport_Click(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				if (this.fuStudent.PostedFile != null && this.fuStudent.PostedFile.FileName.Length > 0)
				{
					if (string.IsNullOrEmpty(base.UserName))
					{
						MessageBox.Show(this, "登录超时请重新！");
						return;
					}
					if (Path.GetExtension(this.fuStudent.PostedFile.FileName) != ".xls")
					{
						MessageBox.Show(this, "请选择Excel文件!");
						return;
					}
					UpLoad upLoad = new UpLoad();
					UpLoad.UploadFileInfo uploadFileInfo = upLoad.UpLoadFileTemp(this.fuStudent, base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
					string relativePath = uploadFileInfo.RelativePath;
					DataTable excelData = DataToExcel.GetExcelData(uploadFileInfo.AbsolutePath);
					stringBuilder.Append(this.ImportData(excelData, true));
					this.BindData(false);
				}
				else
				{
					MessageBox.Show(this, "请选择Excel文件!");
				}
			}
			catch (Exception)
			{
				stringBuilder.Append("<li>文件内容格式不正确，请按照模板进行填写！</li>");
			}
			this.lblMessage.Text = stringBuilder.ToString();
			base.ClientScript.RegisterStartupScript(base.GetType(), "refresh", "<script language=JavaScript>refreshTree('" + this.hidSchool.Value + "');</script>");
		}

		// Token: 0x06000B66 RID: 2918 RVA: 0x000F9668 File Offset: 0x000F7868
		protected void btnExportUserName_Click(object sender, EventArgs e)
		{
			YunEdu.Model.BM_Areas model = this.bllArea.GetModel(int.Parse(this._schoolId));
			if (model.ColumnDepth < 4)
			{
				MessageBox.Show(this, "请选择一个学校进行导出！");
				return;
			}
			string where = this.GetWhere(this._isFristLoad);
			DataSet accountList = this.bll_student.GetAccountList(0, where, "");
			if (accountList != null && accountList.Tables.Count > 0 && accountList.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in accountList.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					YunEdu.Model.aspnet_Membership model2 = this.bll_membership.GetModel(new Guid(dataRow["ID"].ToString()));
					if (model2 != null && !string.IsNullOrEmpty(model2.DPassword))
					{
						try
						{
							dataRow["Pwd"] = DESEncrypt.Decrypt(model2.DPassword, "t@oZh1#888~");
						}
						catch (Exception)
						{
							dataRow["Pwd"] = "";
						}
					}
				}
				string text = accountList.Tables[0].Rows[0]["AreaName"].ToString();
				accountList.Tables[0].Columns.Remove("ID");
				accountList.Tables[0].Columns.Remove("AreaName");
				string text2 = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files) + text + "学生账号信息列表.xls";
				DataToExcel.ExportEasy(accountList.Tables[0], "学生姓名,年级,班级,用户名,密码", text2, base.Server.MapPath("/"));
				base.Response.ContentType = "application/x-zip-compressed";
				base.Response.AddHeader("Content-Disposition", "attachment;filename=" + base.Server.UrlEncode(text + "学生账号信息列表.xls"));
				string filename = base.Server.MapPath(text2);
				base.Response.TransmitFile(filename);
				return;
			}
			MessageBox.Show(this, "未找到学生信息！");
		}

		// Token: 0x06000B67 RID: 2919 RVA: 0x000F98D0 File Offset: 0x000F7AD0
		protected void btnExportAll_Click(object sender, EventArgs e)
		{
			try
			{
				YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
				DataTable dataTable = site_Dictionary.GetList("DictTypeId in (31,27,49,33,35,29,36,45,38,42,62,43,50,44)").Tables[0];
				string where = this.GetWhere(this._isFristLoad);
				DataSet model = GetRecordByPageOrder.GetModel("jc_StudentInfos a left join JC_ClassInfos b on a.ClassID=b.ID left join JC_GradeInfos c on a.GradeID=c.ID", "c.GradeName 年级名,b.ClassName 班级名,a.StudentName 学生名,a.IdCardNo 身份证,a.StudentCode 学生编号,a.StuInSchoolNo 校号,a.StuInClassNo 班号", where, null);
				string text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files) + "全部学生信息.xls";
				if (model != null && model.Tables.Count > 0 && model.Tables[0].Rows.Count > 0)
				{
					DataToExcel.ExportEasy(model.Tables[0], "", text, base.Server.MapPath("/"));
					base.Response.ContentType = "application/x-zip-compressed";
					base.Response.AddHeader("Content-Disposition", "attachment;filename=" + base.Server.UrlEncode("全部学生信息.xls"));
					string filename = base.Server.MapPath(text);
					base.Response.TransmitFile(filename);
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		// Token: 0x06000B68 RID: 2920 RVA: 0x000F9A0C File Offset: 0x000F7C0C
		protected void btnExportZD_Click(object sender, EventArgs e)
		{
			List<string> list = new List<string>();
			foreach (object obj in this.gvStudents.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					list.Add("'" + this.gvStudents.DataKeys[gridViewRow.RowIndex][0].ToString() + "'");
				}
			}
			if (list.Count > 0)
			{
				string strWhere = string.Format("id in ({0})", string.Join(",", list));
				DataSet list2 = this.bll_student.GetList(strWhere);
				if (list2 != null && list2.Tables.Count > 0 && list2.Tables[0].Rows.Count > 0)
				{
					string xmlPath = base.Server.MapPath("~/Admin/jc_infos/templates/在读证明.xml");
					string text = string.Concat(new string[]
					{
						base.Server.MapPath("/"),
						CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files),
						"/zdzm/temp/",
						DateTime.Now.ToString("MMddHHmmssss"),
						"/"
					});
					WordMLHelper wordMLHelper = new WordMLHelper();
					if (!Directory.Exists(text))
					{
						Directory.CreateDirectory(text);
					}
					foreach (object obj2 in list2.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj2;
						Dictionary<string, string> dictionary = new Dictionary<string, string>();
						dictionary.Add("$StudentName", dataRow["StudentName"].ToString());
						dictionary.Add("$IdCardNo", dataRow["IdCardNo"].ToString());
						DateTime minValue = DateTime.MinValue;
						if (dataRow["ToSchoolYear"] != null && DateTime.TryParse(dataRow["ToSchoolYear"].ToString(), out minValue))
						{
							dictionary.Add("$EnterYear", minValue.Year.ToString());
							dictionary.Add("$EnterMonth", minValue.Month.ToString());
						}
						else
						{
							dictionary.Add("$EnterYear", "");
							dictionary.Add("$EnterMonth", "");
						}
						YunEdu.Model.JC_ClassInfos model = this.bllClass.GetModel(new Guid(dataRow["ClassId"].ToString()));
						if (model != null)
						{
							dictionary.Add("$ClassName", model.ClassName);
						}
						else
						{
							dictionary.Add("$ClassName", "");
						}
						YunEdu.Model.BM_Areas model2 = this.bllArea.GetModel(int.Parse(dataRow["ColumnId"].ToString()));
						if (model2 != null)
						{
							dictionary.Add("$SchoolName", model2.AreaName);
						}
						else
						{
							dictionary.Add("$SchoolName", "");
						}
						dictionary.Add("$CurDate", DateTime.Now.ToString("yyyy年MM月dd日"));
						wordMLHelper.CreateXmlDom(xmlPath);
						wordMLHelper.ReplaceNodeText(dictionary);
						wordMLHelper.Save(text + dataRow["StudentName"].ToString() + dataRow["IdCardNo"].ToString() + ".doc");
					}
					string text2 = base.Server.MapPath("/") + CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
					if (!Directory.Exists(text2))
					{
						Directory.CreateDirectory(text2);
					}
					string str = "学生在读证明" + DateTime.Now.ToString("HHmmss") + ".zip";
					ZipHelper.CreateZip(text, text2 + str);
					DirectoryInfo directoryInfo = new DirectoryInfo(text);
					directoryInfo.Delete(true);
					base.Response.Clear();
					base.Response.ContentType = "application/x-zip-compressed";
					base.Response.AddHeader("Content-Disposition", "attachment;filename=" + base.Server.UrlEncode("学生在读证明.zip"));
					base.Response.TransmitFile(text2 + str);
					return;
				}
			}
			else
			{
				MessageBox.Show(this, "请选择要导出的学生！");
			}
		}

		// Token: 0x06000B69 RID: 2921 RVA: 0x000F9EE4 File Offset: 0x000F80E4
		protected void btnExportPhoto_Click(object sender, EventArgs e)
		{
			string empty = string.Empty;
			string selectType;
			if ((selectType = this._selectType) != null && !(selectType == "School") && !(selectType == "Grade"))
			{
				selectType == "Class";
			}
			string strWhere = this.GetWhere(false) + "and MyPhoto<>'' and MyPhoto is not NULL";
			DataTable dtStu = GetRecordByPageOrder.GetListByVW("JC_StudentInfos a ", 0, "IdCardNo,MyPhoto", strWhere, "ID desc", null).Tables[0];
			this.ExportPhoto(dtStu);
		}

		// Token: 0x06000B6A RID: 2922 RVA: 0x000F9F64 File Offset: 0x000F8164
		protected void gvStudents_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView data = (DataRowView)e.Row.DataItem;
				Label label = e.Row.FindControl("lblStudentCode") as Label;
				Label label2 = e.Row.FindControl("lblIdCardNo") as Label;
				label.Text = this.GetViewStr(data, "StudentCode");
				label2.Text = this.GetViewStr(data, "IdCardNo");
			}
		}

		// Token: 0x06000B6B RID: 2923 RVA: 0x000F9FE0 File Offset: 0x000F81E0
		protected void btnUpdate_Click(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				if (this.fuStudent.PostedFile != null && this.fuStudent.PostedFile.FileName.Length > 0)
				{
					if (string.IsNullOrEmpty(base.UserName))
					{
						MessageBox.Show(this, "登录超时请重新！");
						return;
					}
					if (Path.GetExtension(this.fuStudent.PostedFile.FileName) != ".xls")
					{
						MessageBox.Show(this, "请选择Excel文件!");
						return;
					}
					UpLoad upLoad = new UpLoad();
					UpLoad.UploadFileInfo uploadFileInfo = upLoad.UpLoadFileTemp(this.fuStudent, base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
					string relativePath = uploadFileInfo.RelativePath;
					DataTable excelData = DataToExcel.GetExcelData(uploadFileInfo.AbsolutePath);
					stringBuilder.Append(this.UpdateData(excelData));
					this.BindData(false);
				}
				else
				{
					MessageBox.Show(this, "请选择Excel文件!");
				}
			}
			catch (Exception)
			{
				stringBuilder.Append("<li>文件内容格式不正确，请按照模板进行填写！</li>");
			}
			this.lblMessage.Text = stringBuilder.ToString();
			base.ClientScript.RegisterStartupScript(base.GetType(), "refresh", "<script language=JavaScript>refreshTree('" + this.hidSchool.Value + "');</script>");
		}

		// Token: 0x06000B6C RID: 2924 RVA: 0x000FA128 File Offset: 0x000F8328
		private string UpdateData(DataTable dt)
		{
			Regex regex = new Regex("(^\\d{15}$)|(^\\d{17}([0-9]|X|x)$)");
			this.bllArea.GetModel(int.Parse(this._schoolId));
			YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
			YunEdu.Model.aspnet_Membership aspnet_Membership2 = new YunEdu.Model.aspnet_Membership();
			DataTable dict = new YunEdu.BLL.Site_Dictionary().GetAllList().Tables[0];
			StringBuilder stringBuilder = new StringBuilder();
			new DataSet();
			DESEncrypt.Decrypt(base.Request.Cookies["UserName"].Value);
			string g = DESEncrypt.Decrypt(base.Request.Cookies["UserId"].Value);
			for (int i = 0; i < dt.Rows.Count; i++)
			{
				string text = dt.Rows[i]["身份证件号"].ToString().Trim();
				if (!regex.IsMatch(text) || !PageValidate.CheckIDCard(text))
				{
					stringBuilder.Append("<li>第" + (i + 2) + "行身份证件号无效！</li>");
				}
				else
				{
					string text2 = dt.Rows[i]["班级"].ToString().Trim();
					YunEdu.Model.JC_ClassInfos jc_ClassInfos = new YunEdu.Model.JC_ClassInfos();
					if (string.IsNullOrEmpty(text2))
					{
						stringBuilder.Append("<li>第" + (i + 2) + "行班级不能为空！</li>");
					}
					else
					{
						jc_ClassInfos = this.bllClass.GetModel(text2, this._schoolId);
						if (jc_ClassInfos == null)
						{
							stringBuilder.Append("<li>第" + (i + 2) + "行所在班级不存在！</li>");
						}
						else
						{
							this.modelStudent = this.bll_student.GetModelByIdCard(text);
							if (this.modelStudent == null)
							{
								stringBuilder.Append("<li>第" + (i + 2) + "行学生信息不存在！</li>");
							}
							else if (this.modelStudent.ClassID != jc_ClassInfos.ID)
							{
								stringBuilder.Append("<li>第" + (i + 2) + "行班级信息不匹配！</li>");
							}
							else
							{
								string text3 = dt.Rows[i]["学生姓名"].ToString().Trim();
								string text4 = dt.Rows[i]["学籍号"].ToString().Trim();
								DateTime dateTime = DateTime.MinValue;
								string text5 = dt.Rows[i]["入学年月"].ToString().Trim();
								if (!string.IsNullOrEmpty(text5))
								{
									DateTime minValue = DateTime.MinValue;
									if (DateTime.TryParse(text5, out minValue))
									{
										dateTime = minValue;
									}
									else if (text5.Length == 6)
									{
										string str = text5.Substring(0, 4);
										string str2 = text5.Substring(4, 2);
										dateTime = Convert.ToDateTime(str + "-" + str2);
									}
								}
								string text6 = JC_StudentInfos_list_main.TranslateText(dict, "27", dt.Rows[i]["性别"].ToString().Trim());
								string text7 = dt.Rows[i]["籍贯"].ToString().Trim();
								string text8 = JC_StudentInfos_list_main.TranslateText(dict, "29", dt.Rows[i]["民族"].ToString().Trim());
								string text9 = dt.Rows[i]["家庭地址"].ToString().Trim();
								string text10 = dt.Rows[i]["出生日期"].ToString().Trim();
								string text11 = JC_StudentInfos_list_main.TranslateText(dict, "50", dt.Rows[i]["出生地"].ToString().Trim());
								string text12 = JC_StudentInfos_list_main.TranslateText(dict, "31", dt.Rows[i]["身份证件类型"].ToString().Trim());
								string text13 = JC_StudentInfos_list_main.TranslateText(dict, "45", dt.Rows[i]["国籍地区"].ToString().Trim());
								string text14 = JC_StudentInfos_list_main.TranslateText(dict, "49", dt.Rows[i]["港澳台侨外"].ToString().Trim());
								string text15 = JC_StudentInfos_list_main.TranslateText(dict, "33", dt.Rows[i]["政治面貌"].ToString().Trim());
								string text16 = JC_StudentInfos_list_main.TranslateText(dict, "35", dt.Rows[i]["健康状况"].ToString().Trim());
								string text17 = dt.Rows[i]["户口所在地"].ToString().Trim();
								string text18 = JC_StudentInfos_list_main.TranslateText(dict, "38", dt.Rows[i]["户口性质"].ToString().Trim());
								string text19 = JC_StudentInfos_list_main.TranslateText(dict, "42", dt.Rows[i]["入学方式"].ToString().Trim());
								string text20 = JC_StudentInfos_list_main.TranslateText(dict, "62", dt.Rows[i]["就读方式"].ToString().Trim());
								string text21 = dt.Rows[i]["现住址"].ToString().Trim();
								string text22 = dt.Rows[i]["通讯地址"].ToString().Trim();
								string text23 = dt.Rows[i]["邮政编码"].ToString().Trim();
								dt.Rows[i]["是否进城务工人员子女"].ToString().Trim();
								string text24 = dt.Rows[i]["是否独生子女"].ToString().Trim();
								string text25 = dt.Rows[i]["是否受过学前教育"].ToString().Trim();
								string text26 = JC_StudentInfos_list_main.TranslateText(dict, "44", dt.Rows[i]["是否留守儿童"].ToString().Trim());
								string text27 = dt.Rows[i]["是否孤儿"].ToString().Trim();
								string text28 = dt.Rows[i]["是否烈士优抚子女"].ToString().Trim();
								string text29 = dt.Rows[i]["是否需要申请资助"].ToString().Trim();
								string text30 = dt.Rows[i]["是否享受一补"].ToString().Trim();
								string text31 = dt.Rows[i]["学籍辅号"].ToString().Trim();
								string text32 = dt.Rows[i]["班内学号"].ToString().Trim();
								string text33 = JC_StudentInfos_list_main.TranslateText(dict, "43", dt.Rows[i]["学生来源"].ToString().Trim());
								string text34 = JC_StudentInfos_list_main.TranslateText(dict, "19", dt.Rows[i]["随班就读"].ToString().Trim());
								string text35 = JC_StudentInfos_list_main.TranslateText(dict, "21", dt.Rows[i]["残疾类型"].ToString().Trim());
								string text36 = JC_StudentInfos_list_main.TranslateText(dict, "72", dt.Rows[i]["学籍状态"].ToString().Trim());
								if (!string.IsNullOrEmpty(text3))
								{
									this.modelStudent.StudentName = text3;
								}
								if (!string.IsNullOrEmpty(text6))
								{
									this.modelStudent.Sex = text6;
								}
								if (!string.IsNullOrEmpty(text10))
								{
									DateTime minValue2 = DateTime.MinValue;
									if (DateTime.TryParse(text10, out minValue2))
									{
										this.modelStudent.BirthDay = new DateTime?(minValue2);
									}
									else if (text10.Length == 8)
									{
										string text37 = text10.Substring(0, 4);
										string text38 = text10.Substring(4, 2);
										string text39 = text10.Substring(6, 2);
										this.modelStudent.BirthDay = new DateTime?(Convert.ToDateTime(string.Concat(new string[]
										{
											text37,
											"-",
											text38,
											"-",
											text39
										})));
									}
								}
								if (!string.IsNullOrEmpty(text11))
								{
									this.modelStudent.AreaCode = text11;
								}
								if (!string.IsNullOrEmpty(text7))
								{
									this.modelStudent.Native = text7;
								}
								if (!string.IsNullOrEmpty(text8))
								{
									this.modelStudent.NationCode = text8;
								}
								if (!string.IsNullOrEmpty(text13))
								{
									this.modelStudent.NationalityCode = text13;
								}
								if (!string.IsNullOrEmpty(text12))
								{
									this.modelStudent.CardTypeCode = text12;
								}
								if (!string.IsNullOrEmpty(text14))
								{
									this.modelStudent.GATQW = text14;
								}
								if (!string.IsNullOrEmpty(text16))
								{
									this.modelStudent.HealthStatusCode = text16;
								}
								if (!string.IsNullOrEmpty(text15))
								{
									this.modelStudent.PoliticsCode = text15;
								}
								if (!string.IsNullOrEmpty(text18))
								{
									this.modelStudent.RegisteredTypeCode = text18;
								}
								if (!string.IsNullOrEmpty(text17))
								{
									this.modelStudent.RegisteredPlace = text17;
								}
								if (dateTime != DateTime.MinValue)
								{
									this.modelStudent.ToSchoolYear = new DateTime?(dateTime);
								}
								if (!string.IsNullOrEmpty(text19))
								{
									this.modelStudent.ToSchoolCode = text19;
								}
								if (!string.IsNullOrEmpty(text20))
								{
									this.modelStudent.AttendSchoolCode = text20;
								}
								if (!string.IsNullOrEmpty(text21))
								{
									this.modelStudent.CurrentAddress = text21;
								}
								if (!string.IsNullOrEmpty(text22))
								{
									this.modelStudent.CommunicateAddress = text22;
								}
								if (!string.IsNullOrEmpty(text9))
								{
									this.modelStudent.HomeAddress = text9;
								}
								if (!string.IsNullOrEmpty(text23))
								{
									this.modelStudent.PostalCode = text23;
								}
								if (!string.IsNullOrEmpty(text24))
								{
									this.modelStudent.IsOnlyChild = (text24 == "是");
								}
								if (!string.IsNullOrEmpty(text25))
								{
									this.modelStudent.IsPreschoolEdu = (text25 == "是");
								}
								if (!string.IsNullOrEmpty(text26))
								{
									this.modelStudent.IsLeftChildrenCode = text26;
								}
								if (!string.IsNullOrEmpty(text29))
								{
									this.modelStudent.IsApplySupport = (text29 == "是");
								}
								if (!string.IsNullOrEmpty(text30))
								{
									this.modelStudent.IsHaveSubsidy = (text30 == "是");
								}
								if (!string.IsNullOrEmpty(text27))
								{
									this.modelStudent.IsOrphan = (text27 == "是");
								}
								if (!string.IsNullOrEmpty(text28))
								{
									this.modelStudent.IsMartyr = (text28 == "是");
								}
								if (!string.IsNullOrEmpty(text31))
								{
									this.modelStudent.StuAssistNo = text31;
								}
								if (!string.IsNullOrEmpty(text32))
								{
									this.modelStudent.StuInClassNo = text32;
								}
								if (!string.IsNullOrEmpty(text33))
								{
									this.modelStudent.StudentSourceCode = text33;
								}
								if (!string.IsNullOrEmpty(text35))
								{
									this.modelStudent.DisabilityTypeCode = text35;
								}
								if (!string.IsNullOrEmpty(text34))
								{
									this.modelStudent.WithClassCode = text34;
								}
								if (!string.IsNullOrEmpty(text36))
								{
									this.modelStudent.StatusCode = text36;
								}
								if (!string.IsNullOrEmpty(text4))
								{
									this.modelStudent.StudentCode = text4;
								}
								this.modelStudent.CreateUserId = new Guid(g);
								this.modelStudent.CreateDate = new DateTime?(DateTime.Now);
								this.bll_student.Update(this.modelStudent);
								aspnet_Membership2 = aspnet_Membership.GetModel(this.modelStudent.ID);
								if (aspnet_Membership2 != null)
								{
									aspnet_Membership2.CName = this.modelStudent.StudentName;
									aspnet_Membership2.StudentCode = this.modelStudent.StudentCode;
									aspnet_Membership.Update(aspnet_Membership2);
								}
								stringBuilder.Append(string.Concat(new string[]
								{
									"<li><span style=\"color:green;\">学生姓名：",
									this.modelStudent.StudentName,
									" 学籍号：",
									text4,
									"，成功导入！</span></li>"
								}));
							}
						}
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000B6D RID: 2925 RVA: 0x000FADD8 File Offset: 0x000F8FD8
		protected void btnSetStatus_Click(object sender, EventArgs e)
		{
			if (this.ddlStatusCode.SelectedValue != "")
			{
				int num = 0;
				foreach (object obj in this.gvStudents.Rows)
				{
					GridViewRow gridViewRow = (GridViewRow)obj;
					CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
					if (checkBox != null && checkBox.Checked)
					{
						Guid id = new Guid(this.gvStudents.DataKeys[gridViewRow.RowIndex][0].ToString());
						this.modelStudent = this.bll_student.GetModel(id);
						if (this.modelStudent != null)
						{
							this.modelStudent.StatusCode = this.ddlStatusCode.SelectedValue.Trim();
							if (this.bll_student.Update(this.modelStudent))
							{
								num++;
							}
						}
					}
				}
				if (num > 0)
				{
					MessageBox.Show(this, "修改成功！");
					this.BindData(false);
				}
			}
		}

		// Token: 0x06000B6E RID: 2926 RVA: 0x000FAF00 File Offset: 0x000F9100
		protected void btnIcCard_Click(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				if (this.fuStudent.PostedFile != null && this.fuStudent.PostedFile.FileName.Length > 0)
				{
					UpLoad upLoad = new UpLoad();
					UpLoad.UploadFileInfo uploadFileInfo = upLoad.UpLoadFileTemp(this.fuStudent, base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
					int num = 0;
					DataTable excelData = DataToExcel.getExcelData(uploadFileInfo.AbsolutePath, out num);
					if (excelData.Columns.IndexOf("班级") < 0)
					{
						stringBuilder.Append("表格中不包含列标题【班级】!");
					}
					if (excelData.Columns.IndexOf("姓名") < 0)
					{
						stringBuilder.Append("表格中不包含列标题【姓名】!");
					}
					if (excelData.Columns.IndexOf("卡号") < 0)
					{
						stringBuilder.Append("表格中不包含列标题【卡号】!");
					}
					if (stringBuilder.Length > 0)
					{
						this.lblMessage.Text = stringBuilder.ToString();
					}
					else
					{
						DataTable dtClass = new YunEdu.BLL.JC_ClassInfos().GetList(string.Concat(new object[]
						{
							"SchoolId='",
							base.modelAreaUser.ColumnID,
							"' and SchoolYear='",
							base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear,
							"'"
						}), "*", "OrderId").Tables[0];
						this.AdminImportData(excelData, dtClass);
					}
				}
				else
				{
					MessageBox.Show(this, "请选择xls格式的Excel文件!");
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, ex.Message);
			}
		}

		// Token: 0x06000B6F RID: 2927 RVA: 0x000FB0BC File Offset: 0x000F92BC
		private void AdminImportData(DataTable dt, DataTable dtClass)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			for (int i = dt.Rows.Count - 1; i >= 0; i--)
			{
				DataRow dataRow = dt.Rows[i];
				Guid empty = Guid.Empty;
				Guid empty2 = Guid.Empty;
				if (dataRow["班级"].ToString().Length != 0 && dataRow["姓名"].ToString().Length != 0 && dataRow["卡号"].ToString().Length != 0)
				{
					DataRow[] array = dtClass.Select("ClassName='" + dataRow["班级"].ToString() + "'");
					if (array.Length > 0)
					{
						empty2 = new Guid(array[0]["ID"].ToString());
						DataTable dataTable = new YunEdu.BLL.JC_StudentInfos().GetList(string.Concat(new object[]
						{
							"ClassId='",
							empty2,
							"' AND StudentName='",
							dataRow["姓名"].ToString(),
							"'"
						})).Tables[0];
						if (dataTable.Rows.Count == 1)
						{
							empty = new Guid(dataTable.Rows[0]["ID"].ToString());
							if (!Regex.IsMatch(dataRow["卡号"].ToString().Trim(), "^[0-9]*$"))
							{
								stringBuilder.Append(string.Concat(new string[]
								{
									"班级【",
									dataRow["班级"].ToString(),
									"】中【",
									dataRow["姓名"].ToString(),
									"】卡号有误"
								}));
							}
							else
							{
								long icCardNo = Convert.ToInt64(dataRow["卡号"].ToString().Trim());
								if (this.bll_membership.UpdateIcCard(empty, icCardNo))
								{
									num++;
								}
							}
						}
						else if (dataTable.Rows.Count > 1)
						{
							stringBuilder.Append(string.Concat(new string[]
							{
								"班级【",
								dataRow["班级"].ToString(),
								"】中存在多个学生【",
								dataRow["姓名"].ToString(),
								"】"
							}));
						}
						else
						{
							stringBuilder.Append(string.Concat(new string[]
							{
								"班级【",
								dataRow["班级"].ToString(),
								"】中不存在学生【",
								dataRow["姓名"].ToString(),
								"】"
							}));
						}
					}
					else
					{
						stringBuilder.Append(dataRow["班级"].ToString() + "班级有误不存在");
					}
				}
			}
			if (num > 0)
			{
				this.lblMessage.Text = string.Concat(new object[]
				{
					"导入成功",
					num,
					"条",
					stringBuilder.ToString()
				});
			}
			else
			{
				this.lblMessage.Text = "导入失败" + stringBuilder.ToString();
			}
			this.BindData(false);
		}

		// Token: 0x040017AF RID: 6063
		private YunEdu.BLL.JC_Subjects bllSubjects = new YunEdu.BLL.JC_Subjects();

		// Token: 0x040017B0 RID: 6064
		private YunEdu.BLL.JC_StudentInfos bll_student = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x040017B1 RID: 6065
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x040017B2 RID: 6066
		private YunEdu.BLL.JC_FamilyInfos bllFamily = new YunEdu.BLL.JC_FamilyInfos();

		// Token: 0x040017B3 RID: 6067
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040017B4 RID: 6068
		private YunEdu.Model.JC_StudentInfos modelStudent = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x040017B5 RID: 6069
		private YunEdu.BLL.aspnet_UsersInRoles bllUserRole = new YunEdu.BLL.aspnet_UsersInRoles();

		// Token: 0x040017B6 RID: 6070
		private YunEdu.BLL.aspnet_Membership bll_membership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x040017B7 RID: 6071
		private YunEdu.BLL.JC_TermInfos bllTerm = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x040017B8 RID: 6072
		private YunEdu.BLL.aspnet_Users bllUsers = new YunEdu.BLL.aspnet_Users();

		// Token: 0x040017B9 RID: 6073
		private YunEdu.BLL.JC_TestScores bllTestScore = new YunEdu.BLL.JC_TestScores();

		// Token: 0x040017BA RID: 6074
		private YunEdu.BLL.JC_StudentComment bllStudentComment = new YunEdu.BLL.JC_StudentComment();

		// Token: 0x040017BB RID: 6075
		private YunEdu.BLL.JC_StudentEvaluate bllStudentEvalute = new YunEdu.BLL.JC_StudentEvaluate();

		// Token: 0x040017BC RID: 6076
		private YunEdu.BLL.JC_StudentGrowRecord bllStuGrowRecord = new YunEdu.BLL.JC_StudentGrowRecord();

		// Token: 0x040017BD RID: 6077
		private YunEdu.BLL.JC_StudentHonors bllStudentHonors = new YunEdu.BLL.JC_StudentHonors();

		// Token: 0x040017BE RID: 6078
		public string _selectType = string.Empty;

		// Token: 0x040017BF RID: 6079
		public string _id = string.Empty;

		// Token: 0x040017C0 RID: 6080
		private string _schoolId = string.Empty;

		// Token: 0x040017C1 RID: 6081
		private string _gradeId = string.Empty;

		// Token: 0x040017C2 RID: 6082
		private string _classId = string.Empty;

		// Token: 0x040017C3 RID: 6083
		public string _purl = string.Empty;

		// Token: 0x040017C4 RID: 6084
		public string _menuId = string.Empty;

		// Token: 0x040017C5 RID: 6085
		public string _module = string.Empty;

		// Token: 0x040017C6 RID: 6086
		private bool _isFristLoad;

		// Token: 0x040017C7 RID: 6087
		protected HtmlForm form1;

		// Token: 0x040017C8 RID: 6088
		protected Panel pnlButtons;

		// Token: 0x040017C9 RID: 6089
		protected Button btnOpen;

		// Token: 0x040017CA RID: 6090
		protected Button btnDel;

		// Token: 0x040017CB RID: 6091
		protected Button btnDeleteAll;

		// Token: 0x040017CC RID: 6092
		protected Button btnAdd;

		// Token: 0x040017CD RID: 6093
		protected Button btnExport;

		// Token: 0x040017CE RID: 6094
		protected Button btnExportAll;

		// Token: 0x040017CF RID: 6095
		protected Button btnExportUserName;

		// Token: 0x040017D0 RID: 6096
		protected Button btnExportPhoto;

		// Token: 0x040017D1 RID: 6097
		protected Button btnExportZD;

		// Token: 0x040017D2 RID: 6098
		protected Panel pnlImportStudent;

		// Token: 0x040017D3 RID: 6099
		protected Button btnDownload;

		// Token: 0x040017D4 RID: 6100
		protected FileUpload fuStudent;

		// Token: 0x040017D5 RID: 6101
		protected Button btnImport;

		// Token: 0x040017D6 RID: 6102
		protected Button btnNewStudentImport;

		// Token: 0x040017D7 RID: 6103
		protected Button btnUpdate;

		// Token: 0x040017D8 RID: 6104
		protected Panel pnlSetStatus;

		// Token: 0x040017D9 RID: 6105
		protected DropDownList ddlStatusCode;

		// Token: 0x040017DA RID: 6106
		protected Button btnSetStatus;

		// Token: 0x040017DB RID: 6107
		protected Button btnSearch;

		// Token: 0x040017DC RID: 6108
		protected GridView gvStudents;

		// Token: 0x040017DD RID: 6109
		protected AspNetPager AspNetPager1;

		// Token: 0x040017DE RID: 6110
		protected Label lblMessage;

		// Token: 0x040017DF RID: 6111
		protected HiddenField hidSchool;

		// Token: 0x040017E0 RID: 6112
		protected HiddenField hidName;

		// Token: 0x040017E1 RID: 6113
		protected HiddenField hidStudentCode;

		// Token: 0x040017E2 RID: 6114
		protected HiddenField hidIdCardNo;

		// Token: 0x040017E3 RID: 6115
		protected HiddenField hidAttentSchoolCode;

		// Token: 0x040017E4 RID: 6116
		protected HiddenField hidPoliticsCode;

		// Token: 0x040017E5 RID: 6117
		protected HiddenField hidSex;

		// Token: 0x040017E6 RID: 6118
		protected HiddenField hidToSchoolCode;

		// Token: 0x040017E7 RID: 6119
		protected HiddenField hidIsOnlyChild;

		// Token: 0x040017E8 RID: 6120
		protected HiddenField hidPageCount;

		// Token: 0x040017E9 RID: 6121
		protected HiddenField hidStatusCode;
	}
}
