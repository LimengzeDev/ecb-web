using System;
using System.Collections;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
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
	// Token: 0x0200015C RID: 348
	public class JC_ManageStudent_list_main : AdminCommonJC
	{
		// Token: 0x060009C1 RID: 2497 RVA: 0x000D3728 File Offset: 0x000D1928
		protected void Page_Load(object sender, EventArgs e)
		{
			this._selectType = base.Request.QueryString["selectType"];
			this._id = base.Request.QueryString["selectId"];
			this._schoolId = base.Request.QueryString["schoolId"];
			this._gradeId = base.Request.QueryString["gradeId"];
			this._classId = base.Request.QueryString["classId"];
			this._purl = base.Request.QueryString["purl"];
			this._menuId = base.Request.QueryString["MenuId"];
			this.hidSchool.Value = this._schoolId;
			if (!base.IsPostBack)
			{
				if (!string.IsNullOrEmpty(this._schoolId))
				{
					this.modelArea = this.bllArea.GetModel(int.Parse(this._schoolId));
					this._schoolPath = this.modelArea.ColumnPath;
				}
				this.BindDropDownData();
				if (!string.IsNullOrEmpty(base.Request.QueryString["firstLoad"]))
				{
					this.BindData(true);
				}
				else
				{
					this.BindData(false);
				}
				if (base.RoleLevel.Contains(1.ToString()))
				{
					this.pnlUpdate.Visible = true;
				}
			}
		}

		// Token: 0x060009C2 RID: 2498 RVA: 0x000D389C File Offset: 0x000D1A9C
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x000D38A8 File Offset: 0x000D1AA8
		private void BindDropDownData()
		{
			this.bllArea.BindColumnList("(ColumnDepth=2 or ColumnDepth=3)  and IsDelete=0 and IsSub=0", 2, this.ddlAreaCountry, "", true, "请选择县区");
			DataSet list = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId IN (62,33,42,27,72)");
			if (list != null && list.Tables.Count > 0)
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlAttendSchoolCode, list.Tables[0], 62, "全部", "");
				GetRecordByPageOrder.BindDropDownList(this.ddlPoliticsCode, list.Tables[0], 33, "全部", "");
				GetRecordByPageOrder.BindDropDownList(this.ddlToSchoolCode, list.Tables[0], 42, "全部", "");
				GetRecordByPageOrder.BindDropDownList(this.ddlSex, list.Tables[0], 27, "全部", "");
				GetRecordByPageOrder.BindDropDownList(this.ddlStatusType, list.Tables[0], 72, "全部", "");
				list.Tables[0].DefaultView.RowFilter = string.Format("DictTypeId=72", new object[0]);
				DataTable dataSource = list.Tables[0].DefaultView.ToTable();
				this.ddlStatus.DataSource = dataSource;
				this.ddlStatus.DataTextField = "DictText";
				this.ddlStatus.DataValueField = "DictValue";
				this.ddlStatus.DataBind();
			}
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x000D3A24 File Offset: 0x000D1C24
		private void BindData(bool firstLoad = false)
		{
			string where = this.GetWhere(firstLoad);
			DataSet dataSource = new DataSet();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_StudentInfos", where, null);
			dataSource = GetRecordByPageOrder.GetList("JC_StudentInfos a left join Site_Dictionary b on b.DictTypeId=27 and a.Sex=b.DictValue\r\n                 left join Site_Dictionary d on d.DictTypeId=29 and a.NationCode=d.DictValue\r\n                 left join Site_Dictionary e on e.DictTypeId=45 and a.NationalityCode=e.DictValue\r\n                 left join Site_Dictionary f on f.DictTypeId=31 and a.CardTypeCode=f.DictValue\r\n                 left join Site_Dictionary g on g.DictTypeId=33 and a.PoliticsCode=g.DictValue\r\n                 left join Site_Dictionary h on h.DictTypeId=62 and a.AttendSchoolCode=h.DictValue\r\n                 left join Site_Dictionary i on i.DictTypeId=72 and a.StatusCode=i.DictValue", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.ID,a.ColumnId,a.GradeID,a.ClassID,a.StudentCode,a.StudentName,b.DictText Sex,a.BirthDay,a.Native,h.DictText AttendSchoolCode,a.StatusCode,\r\n                 d.DictText NationCode,e.DictText NationalityCode,f.DictText CardTypeCode,a.IdCardNo,g.DictText PoliticsCode,i.DictText Status,a.RegisteredPlace,a.ToSchoolYear,CASE WHEN a.RegisterDate IS NOT NULL THEN 'true' ELSE 'false' END AS 'pass'", where, "ID desc", null);
			this.gvStudents.DataSource = dataSource;
			this.gvStudents.DataBind();
		}

		// Token: 0x060009C5 RID: 2501 RVA: 0x000D3A9C File Offset: 0x000D1C9C
		private string GetWhere(bool firstLoad)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string classByRoles = this.GetClassByRoles();
			if (!firstLoad)
			{
				string text = string.Empty;
				string selectType;
				if ((selectType = this._selectType) != null)
				{
					if (!(selectType == "School"))
					{
						if (!(selectType == "Grade"))
						{
							if (selectType == "Class")
							{
								text = "ClassID";
							}
						}
						else
						{
							text = "GradeID";
						}
					}
					else
					{
						text = "ColumnId";
					}
				}
				if (!string.IsNullOrEmpty(this.txtName.Text.Trim()))
				{
					stringBuilder.AppendFormat("StudentName like '{0}%'", this.txtName.Text.Trim());
				}
				if (!string.IsNullOrEmpty(this.txtStudentCode.Text.Trim()))
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(" and ");
					}
					stringBuilder.AppendFormat(" StudentCode='{0}'", this.txtStudentCode.Text.Trim());
				}
				if (!string.IsNullOrEmpty(this.txtIdCardNo.Text.Trim()))
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(" and ");
					}
					stringBuilder.AppendFormat(" IdCardNo='{0}'", this.txtIdCardNo.Text.Trim());
				}
				if (!string.IsNullOrEmpty(this.ddlAttendSchoolCode.SelectedValue))
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(" and ");
					}
					stringBuilder.AppendFormat(" AttendSchoolCode='{0}'", this.ddlAttendSchoolCode.SelectedValue);
				}
				if (!string.IsNullOrEmpty(this.ddlPoliticsCode.SelectedValue))
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(" and ");
					}
					stringBuilder.AppendFormat(" PoliticsCode='{0}'", this.ddlPoliticsCode.SelectedValue);
				}
				if (!string.IsNullOrEmpty(this.ddlSex.SelectedValue))
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(" and ");
					}
					stringBuilder.AppendFormat(" Sex='{0}'", this.ddlSex.SelectedValue);
				}
				if (!string.IsNullOrEmpty(this.ddlToSchoolCode.SelectedValue))
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(" and ");
					}
					stringBuilder.AppendFormat(" ToSchoolCode='{0}'", this.ddlToSchoolCode.SelectedValue);
				}
				if (!string.IsNullOrEmpty(this.ddlIsOnlyChild.SelectedValue))
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(" and ");
					}
					stringBuilder.AppendFormat(" IsOnlyChild={0}", this.ddlIsOnlyChild.SelectedValue);
				}
				if (!string.IsNullOrEmpty(this.ddlStatusType.SelectedValue))
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(" and ");
					}
					stringBuilder.AppendFormat(" StatusCode={0}", this.ddlStatusType.SelectedValue);
				}
				if (stringBuilder.Length <= 0 && !string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(this._id))
				{
					stringBuilder.Append(text + "='" + this._id + "'");
				}
				if (!string.IsNullOrEmpty(classByRoles))
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(" and ");
					}
					stringBuilder.Append(" ClassID in (" + classByRoles + ")");
				}
				else
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(" and ");
					}
					stringBuilder.Append(string.Format(" ColumnPath like '{0}%'", base.modelAreaUser.ColumnPath));
				}
			}
			else if (!string.IsNullOrEmpty(classByRoles))
			{
				stringBuilder.Append("ClassID in (" + classByRoles + ")");
			}
			else
			{
				stringBuilder.Append(string.Format("ColumnPath like '{0}%'", base.modelAreaUser.ColumnPath));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060009C6 RID: 2502 RVA: 0x000D3E2C File Offset: 0x000D202C
		private string GetClassByRoles()
		{
			string text = string.Empty;
			if (base.RoleLevel.Contains(7.ToString()))
			{
				this.modelStudent = this.bllStudent.GetModel(new Guid(base.UserId));
				if (this.modelStudent != null)
				{
					text = "'" + this.modelStudent.ClassID.ToString() + "'";
				}
			}
			else if (base.RoleLevel.Contains(6.ToString()))
			{
				DataSet list = this.bllSubjects.GetList("TeacherNo='" + base.UserName + "'");
				if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
				{
					foreach (object obj in list.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						text = text + "'" + dataRow["ClassID"].ToString() + "',";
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
			else if (base.RoleLevel.Contains(8.ToString()))
			{
				string text2 = base.UserName;
				text2 = text2.Substring(0, text2.Length - 1);
				this.modelStudent = this.bllStudent.GetModelByUserName(text2);
				if (this.modelStudent != null)
				{
					text = "'" + this.modelStudent.ClassID.ToString() + "',";
				}
				else
				{
					text = "'" + Guid.Empty.ToString() + "'";
				}
			}
			return text;
		}

		// Token: 0x060009C7 RID: 2503 RVA: 0x000D407C File Offset: 0x000D227C
		private DataTable GetExcelData(string fileName)
		{
			string path = base.Server.MapPath(fileName);
			HSSFWorkbook hssfworkbook;
			using (FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read))
			{
				hssfworkbook = new HSSFWorkbook(fileStream);
			}
			HSSFSheet hssfsheet = (HSSFSheet)hssfworkbook.GetSheetAt(0);
			IEnumerator rowEnumerator = hssfsheet.GetRowEnumerator();
			DataTable dataTable = new DataTable();
			if (rowEnumerator.MoveNext())
			{
				HSSFRow hssfrow = (HSSFRow)rowEnumerator.Current;
				for (int i = 0; i < (int)hssfrow.LastCellNum; i++)
				{
					HSSFCell hssfcell = (HSSFCell)hssfrow.GetCell(i);
					if (hssfcell != null)
					{
						dataTable.Columns.Add(hssfcell.ToString().Trim());
					}
				}
				while (rowEnumerator.MoveNext())
				{
					object obj = rowEnumerator.Current;
					HSSFRow hssfrow2 = (HSSFRow)obj;
					DataRow dataRow = dataTable.NewRow();
					for (int j = 0; j < (int)hssfrow2.LastCellNum; j++)
					{
						HSSFCell hssfcell2 = (HSSFCell)hssfrow2.GetCell(j);
						if (hssfcell2 == null)
						{
							dataRow[j] = null;
						}
						else
						{
							dataRow[j] = hssfcell2.ToString().Trim();
						}
					}
					dataTable.Rows.Add(dataRow);
				}
				return dataTable;
			}
			throw new Exception("无效格式");
		}

		// Token: 0x060009C8 RID: 2504 RVA: 0x000D41C8 File Offset: 0x000D23C8
		public string GetLetter(Random rnd)
		{
			int num = rnd.Next(65, 123);
			char c = (char)num;
			if (char.IsLetter(c))
			{
				return c.ToString();
			}
			return this.GetLetter(rnd);
		}

		// Token: 0x060009C9 RID: 2505 RVA: 0x000D41FC File Offset: 0x000D23FC
		private string ImportData(DataTable dt)
		{
			YunEdu.Model.BM_Areas model = this.bllArea.GetModel(int.Parse(this._schoolId));
			YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
			YunEdu.Model.aspnet_Membership aspnet_Membership2 = new YunEdu.Model.aspnet_Membership();
			YunEdu.BLL.aspnet_Membership aspnet_Membership3 = new YunEdu.BLL.aspnet_Membership();
			YunEdu.Model.aspnet_Membership aspnet_Membership4 = new YunEdu.Model.aspnet_Membership();
			DataTable dict = new YunEdu.BLL.Site_Dictionary().GetAllList().Tables[0];
			StringBuilder stringBuilder = new StringBuilder();
			new Random();
			new DataSet();
			DESEncrypt.Decrypt(base.Request.Cookies["UserName"].Value);
			string g = DESEncrypt.Decrypt(base.Request.Cookies["UserId"].Value);
			for (int i = 0; i < dt.Rows.Count; i++)
			{
				string text = dt.Rows[i]["学生姓名"].ToString().Trim();
				string text2 = dt.Rows[i]["学籍号"].ToString().Trim();
				string text3 = dt.Rows[i]["身份证件号"].ToString().Trim();
				if (string.IsNullOrEmpty(text))
				{
					stringBuilder.Append("<li>第" + (i + 2) + "行学生姓名不能为空！</li>");
				}
				else if (string.IsNullOrEmpty(text2))
				{
					stringBuilder.Append("<li>第" + (i + 2) + "行学生学籍号不能为空！</li>");
				}
				else
				{
					string sex = JC_ManageStudent_list_main.TranslateText(dict, "27", dt.Rows[i]["性别"].ToString().Trim());
					string native = dt.Rows[i]["籍贯"].ToString().Trim();
					string nationCode = JC_ManageStudent_list_main.TranslateText(dict, "29", dt.Rows[i]["民族"].ToString().Trim());
					string homeAddress = dt.Rows[i]["家庭地址"].ToString().Trim();
					string text4 = dt.Rows[i]["联系电话"].ToString().Trim();
					string text5 = dt.Rows[i]["出生日期"].ToString().Trim();
					string areaCode = JC_ManageStudent_list_main.TranslateText(dict, "50", dt.Rows[i]["出生地"].ToString().Trim());
					string cardTypeCode = JC_ManageStudent_list_main.TranslateText(dict, "31", dt.Rows[i]["身份证件类型"].ToString().Trim());
					string nationalityCode = JC_ManageStudent_list_main.TranslateText(dict, "45", dt.Rows[i]["国籍地区"].ToString().Trim());
					string gatqw = JC_ManageStudent_list_main.TranslateText(dict, "49", dt.Rows[i]["港澳台侨外"].ToString().Trim());
					string text6 = dt.Rows[i]["班级"].ToString().Trim();
					YunEdu.Model.JC_ClassInfos jc_ClassInfos = new YunEdu.Model.JC_ClassInfos();
					if (string.IsNullOrEmpty(text6))
					{
						stringBuilder.Append("<li>姓名：" + text + ",班级不能为空！</li>");
					}
					else
					{
						jc_ClassInfos = this.bllClass.GetModel(text6, this._schoolId);
						if (jc_ClassInfos == null)
						{
							stringBuilder.Append("<li>姓名：" + text + ",所在班级不存在！</li>");
						}
						else
						{
							string politicsCode = JC_ManageStudent_list_main.TranslateText(dict, "33", dt.Rows[i]["政治面貌"].ToString().Trim());
							string healthStatusCode = JC_ManageStudent_list_main.TranslateText(dict, "35", dt.Rows[i]["健康状况"].ToString().Trim());
							string registeredPlace = dt.Rows[i]["户口所在地"].ToString().Trim();
							string registeredTypeCode = JC_ManageStudent_list_main.TranslateText(dict, "38", dt.Rows[i]["户口性质"].ToString().Trim());
							string text7 = dt.Rows[i]["入学年月"].ToString().Trim();
							string toSchoolCode = JC_ManageStudent_list_main.TranslateText(dict, "42", dt.Rows[i]["入学方式"].ToString().Trim());
							string attendSchoolCode = JC_ManageStudent_list_main.TranslateText(dict, "62", dt.Rows[i]["就读方式"].ToString().Trim());
							string currentAddress = dt.Rows[i]["现住址"].ToString().Trim();
							string communicateAddress = dt.Rows[i]["通讯地址"].ToString().Trim();
							string postalCode = dt.Rows[i]["邮政编码"].ToString().Trim();
							dt.Rows[i]["是否进城务工人员子女"].ToString().Trim();
							string a = dt.Rows[i]["是否独生子女"].ToString().Trim();
							string a2 = dt.Rows[i]["是否受过学前教育"].ToString().Trim();
							string isLeftChildrenCode = JC_ManageStudent_list_main.TranslateText(dict, "44", dt.Rows[i]["是否留守儿童"].ToString().Trim());
							string a3 = dt.Rows[i]["是否孤儿"].ToString().Trim();
							string a4 = dt.Rows[i]["是否烈士优抚子女"].ToString().Trim();
							string a5 = dt.Rows[i]["是否需要申请资助"].ToString().Trim();
							string a6 = dt.Rows[i]["是否享受一补"].ToString().Trim();
							string stuAssistNo = dt.Rows[i]["学籍辅号"].ToString().Trim();
							string stuInClassNo = dt.Rows[i]["班内学号"].ToString().Trim();
							string studentSourceCode = JC_ManageStudent_list_main.TranslateText(dict, "43", dt.Rows[i]["学生来源"].ToString().Trim());
							string withClassCode = JC_ManageStudent_list_main.TranslateText(dict, "19", dt.Rows[i]["随班就读"].ToString().Trim());
							string disabilityTypeCode = JC_ManageStudent_list_main.TranslateText(dict, "21", dt.Rows[i]["残疾类型"].ToString().Trim());
							string text8 = dt.Rows[i]["家庭成员姓名"].ToString().Trim();
							string text9 = JC_ManageStudent_list_main.TranslateText(dict, "26", dt.Rows[i]["家庭成员关系"].ToString().Trim());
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
							if (text3 != "")
							{
								DataTable dataTable = new YunEdu.BLL.aspnet_Membership().GetList("IDCardNo='" + text3.ToUpper() + "'").Tables[0];
								if (dataTable != null && dataTable.Rows.Count > 0)
								{
									stringBuilder.Append(string.Concat(new string[]
									{
										"<li>学生：",
										text,
										" 学籍号：",
										text2,
										"身份证号已存在！</li>"
									}));
									goto IL_1929;
								}
							}
							if (text4 != "")
							{
								if (!PageValidate.IsMobilePhone(text4))
								{
									stringBuilder.Append(string.Concat(new string[]
									{
										"<li>学生：",
										text,
										" 学籍号：",
										text2,
										" 联系电话：",
										text4,
										"手机号不符合规范！</li>"
									}));
									goto IL_1929;
								}
								DataTable dataTable2 = new YunEdu.BLL.aspnet_Membership().GetList("MobilePhone='" + DESEncrypt.Encrypt(text4) + "'").Tables[0];
								if (dataTable2.Rows.Count > 0)
								{
									stringBuilder.Append(string.Concat(new string[]
									{
										"<li>学生：",
										text,
										" 学籍号：",
										text2,
										"手机号已存在！</li>"
									}));
									goto IL_1929;
								}
							}
							if (text15 != "")
							{
								if (!PageValidate.IsMobilePhone(text15))
								{
									stringBuilder.Append(string.Concat(new string[]
									{
										"<li>学生：",
										text,
										" 学籍号：",
										text2,
										" 家长电话：",
										text15,
										"手机号不符合规范！</li>"
									}));
									goto IL_1929;
								}
								DataTable dataTable3 = new YunEdu.BLL.aspnet_Membership().GetList("MobilePhone='" + DESEncrypt.Encrypt(text15) + "'").Tables[0];
								if (dataTable3.Rows.Count > 0)
								{
									stringBuilder.Append(string.Concat(new string[]
									{
										"<li>学生：",
										text,
										" 学籍号：",
										text2,
										"手机号已存在！</li>"
									}));
									goto IL_1929;
								}
							}
							if (text17 != "")
							{
								if (!PageValidate.IsMobilePhone(text17))
								{
									stringBuilder.Append(string.Concat(new string[]
									{
										"<li>学生：",
										text,
										" 学籍号：",
										text2,
										" 家长电话：",
										text17,
										"手机号不符合规范！</li>"
									}));
									goto IL_1929;
								}
								DataTable dataTable4 = new YunEdu.BLL.aspnet_Membership().GetList("MobilePhone='" + DESEncrypt.Encrypt(text17) + "'").Tables[0];
								if (dataTable4.Rows.Count > 0)
								{
									stringBuilder.Append(string.Concat(new string[]
									{
										"<li>学生：",
										text,
										" 学籍号：",
										text2,
										"手机号已存在！</li>"
									}));
									goto IL_1929;
								}
							}
							MembershipUser membershipUser = null;
							MembershipUser membershipUser2 = null;
							MembershipUser membershipUser3 = null;
							string text18 = "123456";
							YunEdu.Model.BM_Areas model2 = this.bllArea.GetModel(int.Parse(this._schoolId));
							try
							{
								membershipUser = Membership.CreateUser(text2, text18);
							}
							catch (Exception)
							{
								stringBuilder.Append(string.Concat(new string[]
								{
									"<li>该证件号已经存在，学生姓名：",
									text,
									" 学籍号：",
									text2,
									"</li>"
								}));
								goto IL_1929;
							}
							try
							{
								Guid id = new Guid(membershipUser.ProviderUserKey.ToString());
								YunEdu.BLL.aspnet_UsersInRoles aspnet_UsersInRoles = new YunEdu.BLL.aspnet_UsersInRoles();
								YunEdu.BLL.aspnet_Roles aspnet_Roles = new YunEdu.BLL.aspnet_Roles();
								YunEdu.Model.aspnet_Roles model3 = aspnet_Roles.GetModel(AdminCommonJC.ApplicationId, "Students", model2.ColumnID);
								aspnet_UsersInRoles.Add(new YunEdu.Model.aspnet_UsersInRoles
								{
									RoleId = model3.RoleId,
									UserId = new Guid(membershipUser.ProviderUserKey.ToString()),
									ColumnID = model2.ColumnID,
									ColumnDepth = model3.ColumnDepth,
									ColumnPath = model3.ColumnPath
								});
								this.modelStudent = new YunEdu.Model.JC_StudentInfos();
								this.modelStudent.ID = id;
								this.modelStudent.ColumnId = new int?(model2.ColumnID);
								this.modelStudent.ColumnPath = model2.ColumnPath;
								this.modelStudent.StudentName = text;
								this.modelStudent.Sex = sex;
								if (!string.IsNullOrEmpty(text5))
								{
									DateTime minValue = DateTime.MinValue;
									if (DateTime.TryParse(text5, out minValue))
									{
										this.modelStudent.BirthDay = new DateTime?(minValue);
									}
									else if (text5.Length == 8)
									{
										string text19 = text5.Substring(0, 4);
										string text20 = text5.Substring(4, 2);
										string text21 = text5.Substring(6, 2);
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
								this.modelStudent.IdCardNo = text3;
								this.modelStudent.RegisteredTypeCode = registeredTypeCode;
								this.modelStudent.RegisteredPlace = registeredPlace;
								if (!string.IsNullOrEmpty(text7))
								{
									DateTime minValue2 = DateTime.MinValue;
									if (DateTime.TryParse(text5, out minValue2))
									{
										this.modelStudent.ToSchoolYear = new DateTime?(minValue2);
									}
									else if (text7.Length == 6)
									{
										string str = text7.Substring(0, 4);
										string str2 = text7.Substring(4, 2);
										this.modelStudent.ToSchoolYear = new DateTime?(Convert.ToDateTime(str + "-" + str2));
									}
								}
								this.modelStudent.ToSchoolCode = toSchoolCode;
								this.modelStudent.AttendSchoolCode = attendSchoolCode;
								this.modelStudent.CurrentAddress = currentAddress;
								this.modelStudent.CommunicateAddress = communicateAddress;
								this.modelStudent.HomeAddress = homeAddress;
								this.modelStudent.TelPhone = text4;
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
								this.modelStudent.StudentCode = text2;
								this.modelStudent.IsGraduation = false;
								this.modelStudent.CreateUserId = new Guid(g);
								this.modelStudent.CreateDate = new DateTime?(DateTime.Now);
								this.bllStudent.Add(this.modelStudent);
								aspnet_Membership4 = aspnet_Membership3.GetModel(new Guid(membershipUser.ProviderUserKey.ToString()));
								aspnet_Membership4.ColumnID = this.modelStudent.ColumnId.Value;
								aspnet_Membership4.ColumnPath = this.modelStudent.ColumnPath;
								aspnet_Membership4.DPassword = DESEncrypt.Encrypt(text18, "t@oZh1#888~");
								aspnet_Membership4.StudentCode = this.modelStudent.StudentCode;
								aspnet_Membership4.CName = this.modelStudent.StudentName;
								aspnet_Membership3.Update(aspnet_Membership4);
							}
							catch (Exception)
							{
								this.bllUsers.Delete(AdminCommonJC.ApplicationName, new Guid(membershipUser.ProviderUserKey.ToString()));
								stringBuilder.Append(string.Concat(new string[]
								{
									"<li>学生：",
									text,
									" 学籍号：",
									text2,
									"格式不正确,请按照模板进行填写！</li>"
								}));
								goto IL_1929;
							}
							stringBuilder.Append(string.Concat(new string[]
							{
								"<li><span style=\"color:green;\">学生姓名：",
								this.modelStudent.StudentName,
								" 学籍号：",
								text2,
								"，成功导入！</span></li>"
							}));
							YunEdu.Model.JC_FamilyInfos jc_FamilyInfos = new YunEdu.Model.JC_FamilyInfos();
							YunEdu.Model.JC_FamilyInfos jc_FamilyInfos2 = new YunEdu.Model.JC_FamilyInfos();
							bool flag = false;
							try
							{
								if (string.IsNullOrEmpty(text14))
								{
									goto IL_1929;
								}
								if (!PageValidate.IsMobilePhone(text15))
								{
									stringBuilder.Append(string.Concat(new string[]
									{
										"<li>学生",
										text,
										"家庭成员：",
										text14,
										"手机号有误!</li>"
									}));
									goto IL_1929;
								}
								DataTable dataTable5 = new YunEdu.BLL.aspnet_Membership().GetList("MobilePhone='" + DESEncrypt.Encrypt(text17) + "'").Tables[0];
								if (dataTable5.Rows.Count == 0)
								{
									string userNameByTelPhone = this.bllFamily.GetUserNameByTelPhone(text15);
									jc_FamilyInfos.ColumnID = new int?(model.ColumnID);
									jc_FamilyInfos.ColumnPath = model.ColumnPath;
									jc_FamilyInfos.StudentCode = text2;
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
									try
									{
										membershipUser2 = Membership.CreateUser(userNameByTelPhone, "123456");
									}
									catch (Exception)
									{
										flag = true;
									}
									if (!flag)
									{
										this.bllUserRole.AddUserToRole("Parents", model.ColumnID, new Guid(membershipUser2.ProviderUserKey.ToString()));
										aspnet_Membership2 = aspnet_Membership.GetModel(new Guid(membershipUser2.ProviderUserKey.ToString()));
										aspnet_Membership2.ColumnID = jc_FamilyInfos.ColumnID.Value;
										aspnet_Membership2.ColumnPath = jc_FamilyInfos.ColumnPath;
										aspnet_Membership2.DPassword = DESEncrypt.Encrypt(text18, "t@oZh1#888~");
										aspnet_Membership2.CName = jc_FamilyInfos.Name;
										aspnet_Membership.Update(aspnet_Membership2);
									}
									if (this.bllFamily.GetRecordCount(string.Format("StudentId='{0}' AND FamilyId='{1}'", this.modelStudent.ID, jc_FamilyInfos.ID)) == 0)
									{
										this.bllFamily.AddStuFamily(this.modelStudent.ID, jc_FamilyInfos.ID, jc_FamilyInfos.RelationCode);
									}
								}
								else
								{
									stringBuilder.Append(string.Concat(new string[]
									{
										"<li>学生",
										text,
										"家庭成员：",
										text15,
										"手机号已存在!</li>"
									}));
								}
							}
							catch (Exception)
							{
								if (membershipUser2 != null)
								{
									this.bllUsers.Delete(AdminCommonJC.ApplicationName, new Guid(membershipUser2.ProviderUserKey.ToString()));
								}
								stringBuilder.Append(string.Concat(new string[]
								{
									"<li>学生",
									text,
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
											text,
											"家庭成员：",
											text17,
											"手机号有误!</li>"
										}));
									}
									else
									{
										DataTable dataTable6 = new YunEdu.BLL.aspnet_Membership().GetList("MobilePhone='" + DESEncrypt.Encrypt(text17) + "'").Tables[0];
										if (dataTable6.Rows.Count == 0)
										{
											string userNameByTelPhone2 = this.bllFamily.GetUserNameByTelPhone(text15);
											jc_FamilyInfos2.ColumnID = new int?(model.ColumnID);
											jc_FamilyInfos2.ColumnPath = model.ColumnPath;
											jc_FamilyInfos2.StudentCode = text2;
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
											try
											{
												membershipUser3 = Membership.CreateUser(userNameByTelPhone2, "123456");
											}
											catch (Exception)
											{
												flag = true;
											}
											if (!flag)
											{
												this.bllUserRole.AddUserToRole("Parents", model.ColumnID, new Guid(membershipUser3.ProviderUserKey.ToString()));
												aspnet_Membership2 = aspnet_Membership.GetModel(new Guid(membershipUser3.ProviderUserKey.ToString()));
												aspnet_Membership2.ColumnID = jc_FamilyInfos2.ColumnID.Value;
												aspnet_Membership2.ColumnPath = jc_FamilyInfos2.ColumnPath;
												aspnet_Membership2.DPassword = DESEncrypt.Encrypt(text18, "t@oZh1#888~");
												aspnet_Membership2.CName = jc_FamilyInfos2.Name;
												aspnet_Membership.Update(aspnet_Membership2);
											}
										}
										else
										{
											stringBuilder.Append(string.Concat(new string[]
											{
												"<li>学生",
												text,
												"家庭成员：",
												text17,
												"手机号已存在!</li>"
											}));
										}
									}
								}
							}
							catch (Exception)
							{
								if (membershipUser3 != null)
								{
									this.bllUsers.Delete(AdminCommonJC.ApplicationName, new Guid(membershipUser3.ProviderUserKey.ToString()));
								}
								stringBuilder.Append(string.Concat(new string[]
								{
									"<li>学生",
									text,
									"家庭成员：",
									text16,
									"创建失败!</li>"
								}));
							}
						}
					}
				}
				IL_1929:;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060009CA RID: 2506 RVA: 0x000D5BE8 File Offset: 0x000D3DE8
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

		// Token: 0x060009CB RID: 2507 RVA: 0x000D5C40 File Offset: 0x000D3E40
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
				HSSFSheet hssfsheet = (HSSFSheet)hssfworkbook.CreateSheet("Sheet" + (i + 1).ToString());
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
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow, hssfcellStyle, hssfcellStyle2, true, true);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow2, hssfcellStyle, hssfcellStyle2, true, true);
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
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow4, hssfcellStyle, hssfcellStyle2, false, false);
				hssfsheet.AddMergedRegion(new CellRangeAddress(3, 3, 0, 7));
				hssfrow4.GetCell(0).SetCellValue("学生个人基础信息");
				HSSFRow hssfrow5 = (HSSFRow)hssfsheet.CreateRow(4);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow5, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow5.GetCell(0).SetCellValue("1");
				hssfrow5.GetCell(1).SetCellValue("姓名★");
				hssfrow5.GetCell(3).SetCellValue(dtSource.Rows[i]["StudentName"].ToString());
				hssfrow5.GetCell(4).SetCellValue("8");
				hssfrow5.GetCell(5).SetCellValue("身份证件类型★");
				hssfrow5.GetCell(7).SetCellValue(JC_ManageStudent_list_main.TranslateCode(dict, "31", dtSource.Rows[i]["CardTypeCode"].ToString()));
				HSSFRow hssfrow6 = (HSSFRow)hssfsheet.CreateRow(5);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow6, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow6.GetCell(0).SetCellValue("2");
				hssfrow6.GetCell(1).SetCellValue("性别★");
				hssfrow6.GetCell(3).SetCellValue(JC_ManageStudent_list_main.TranslateCode(dict, "27", dtSource.Rows[i]["Sex"].ToString()));
				hssfrow6.GetCell(4).SetCellValue("9");
				hssfrow6.GetCell(5).SetCellValue("身份证件号");
				hssfrow6.GetCell(7).SetCellValue(dtSource.Rows[i]["IdCardNo"].ToString());
				HSSFRow hssfrow7 = (HSSFRow)hssfsheet.CreateRow(6);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow7, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow7.GetCell(0).SetCellValue("3");
				hssfrow7.GetCell(1).SetCellValue("出生日期★");
				if (!string.IsNullOrEmpty(dtSource.Rows[i]["BirthDay"].ToString()))
				{
					hssfrow7.GetCell(3).SetCellValue(Convert.ToDateTime(dtSource.Rows[i]["BirthDay"].ToString()).ToString("yyyy-MM-dd"));
				}
				hssfrow7.GetCell(4).SetCellValue("10");
				hssfrow7.GetCell(5).SetCellValue("港澳台侨外★");
				hssfrow7.GetCell(7).SetCellValue(JC_ManageStudent_list_main.TranslateCode(dict, "49", dtSource.Rows[i]["GATQW"].ToString()));
				HSSFRow hssfrow8 = (HSSFRow)hssfsheet.CreateRow(7);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow8, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow8.GetCell(0).SetCellValue("4");
				hssfrow8.GetCell(1).SetCellValue("出生地★");
				hssfrow8.GetCell(3).SetCellValue(JC_ManageStudent_list_main.TranslateCode(dict, "50", dtSource.Rows[i]["AreaCode"].ToString()));
				hssfrow8.GetCell(4).SetCellValue("11");
				hssfrow8.GetCell(5).SetCellValue("政治面貌");
				hssfrow8.GetCell(7).SetCellValue(JC_ManageStudent_list_main.TranslateCode(dict, "33", dtSource.Rows[i]["PoliticsCode"].ToString()));
				HSSFRow hssfrow9 = (HSSFRow)hssfsheet.CreateRow(8);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow9, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow9.GetCell(0).SetCellValue("5");
				hssfrow9.GetCell(1).SetCellValue("籍贯★");
				hssfrow9.GetCell(3).SetCellValue(dtSource.Rows[i]["Native"].ToString());
				hssfrow9.GetCell(4).SetCellValue("12");
				hssfrow9.GetCell(5).SetCellValue("健康状况★");
				hssfrow9.GetCell(7).SetCellValue(JC_ManageStudent_list_main.TranslateCode(dict, "35", dtSource.Rows[i]["HealthStatusCode"].ToString()));
				HSSFRow hssfrow10 = (HSSFRow)hssfsheet.CreateRow(9);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow10, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow10.GetCell(0).SetCellValue("6");
				hssfrow10.GetCell(1).SetCellValue("民族★");
				hssfrow10.GetCell(3).SetCellValue(JC_ManageStudent_list_main.TranslateCode(dict, "29", dtSource.Rows[i]["NationCode"].ToString()));
				hssfrow10.GetCell(4).SetCellValue("13");
				hssfrow10.GetCell(5).SetCellValue("血型");
				hssfrow10.GetCell(7).SetCellValue(JC_ManageStudent_list_main.TranslateCode(dict, "36", dtSource.Rows[i]["BloodTypeCode"].ToString()));
				HSSFRow hssfrow11 = (HSSFRow)hssfsheet.CreateRow(10);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow11, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow11.GetCell(0).SetCellValue("7");
				hssfrow11.GetCell(1).SetCellValue("国籍/地区★");
				hssfrow11.GetCell(3).SetCellValue(JC_ManageStudent_list_main.TranslateCode(dict, "45", dtSource.Rows[i]["NationalityCode"].ToString()));
				hssfrow11.GetCell(4).SetCellValue("14");
				hssfrow11.GetCell(5).SetCellValue("照片★");
				HSSFRow hssfrow12 = (HSSFRow)hssfsheet.CreateRow(11);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow12, hssfcellStyle, hssfcellStyle2, false, false);
				hssfsheet.AddMergedRegion(new CellRangeAddress(11, 11, 0, 7));
				hssfrow12.GetCell(0).SetCellValue("学生个人辅助信息");
				HSSFRow hssfrow13 = (HSSFRow)hssfsheet.CreateRow(12);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow13, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow13.GetCell(0).SetCellValue("15");
				hssfrow13.GetCell(1).SetCellValue("姓名拼音");
				hssfrow13.GetCell(3).SetCellValue(dtSource.Rows[i]["NamePY"].ToString());
				hssfrow13.GetCell(4).SetCellValue("18");
				hssfrow13.GetCell(5).SetCellValue("户口所在地★");
				hssfrow13.GetCell(7).SetCellValue(dtSource.Rows[i]["RegisteredPlace"].ToString());
				HSSFRow hssfrow14 = (HSSFRow)hssfsheet.CreateRow(13);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow14, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow14.GetCell(0).SetCellValue("16");
				hssfrow14.GetCell(1).SetCellValue("曾用名");
				hssfrow14.GetCell(3).SetCellValue(dtSource.Rows[i]["UsedName"].ToString());
				hssfrow14.GetCell(4).SetCellValue("19");
				hssfrow14.GetCell(5).SetCellValue("户口性质★");
				hssfrow14.GetCell(7).SetCellValue(JC_ManageStudent_list_main.TranslateCode(dict, "38", dtSource.Rows[i]["RegisteredTypeCode"].ToString()));
				HSSFRow hssfrow15 = (HSSFRow)hssfsheet.CreateRow(14);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow15, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow15.GetCell(0).SetCellValue("17");
				hssfrow15.GetCell(1).SetCellValue("身份证件有效期");
				hssfrow15.GetCell(3).SetCellValue(dtSource.Rows[i]["IdCardIndate"].ToString());
				hssfrow15.GetCell(4).SetCellValue("20");
				hssfrow15.GetCell(5).SetCellValue("特长");
				hssfrow15.GetCell(7).SetCellValue(dtSource.Rows[i]["Specialty"].ToString());
				HSSFRow hssfrow16 = (HSSFRow)hssfsheet.CreateRow(15);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow16, hssfcellStyle, hssfcellStyle2, false, false);
				hssfsheet.AddMergedRegion(new CellRangeAddress(15, 15, 0, 7));
				hssfrow16.GetCell(0).SetCellValue("学生学籍基本信息");
				HSSFRow hssfrow17 = (HSSFRow)hssfsheet.CreateRow(16);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow17, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow17.GetCell(0).SetCellValue("21");
				hssfrow17.GetCell(1).SetCellValue("学籍辅号");
				hssfrow17.GetCell(3).SetCellValue(dtSource.Rows[i]["StuAssistNo"].ToString());
				hssfrow17.GetCell(4).SetCellValue("25");
				hssfrow17.GetCell(5).SetCellValue("入学年月★");
				hssfrow17.GetCell(6).SetCellValue("年/月");
				if (!string.IsNullOrEmpty(dtSource.Rows[i]["ToSchoolYear"].ToString()))
				{
					hssfrow17.GetCell(7).SetCellValue(Convert.ToDateTime(dtSource.Rows[i]["ToSchoolYear"].ToString()).ToString("yyyy/MM"));
				}
				HSSFRow hssfrow18 = (HSSFRow)hssfsheet.CreateRow(17);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow18, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow18.GetCell(0).SetCellValue("22");
				hssfrow18.GetCell(1).SetCellValue("班内学号");
				hssfrow18.GetCell(3).SetCellValue(dtSource.Rows[i]["StuInClassNo"].ToString());
				hssfrow18.GetCell(4).SetCellValue("26");
				hssfrow18.GetCell(5).SetCellValue("入学方式★");
				hssfrow18.GetCell(7).SetCellValue(JC_ManageStudent_list_main.TranslateCode(dict, "42", dtSource.Rows[i]["ToSchoolCode"].ToString()));
				HSSFRow hssfrow19 = (HSSFRow)hssfsheet.CreateRow(18);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow19, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow19.GetCell(0).SetCellValue("23");
				hssfrow19.GetCell(1).SetCellValue("年级");
				if (!string.IsNullOrEmpty(dtSource.Rows[i]["GradeID"].ToString()))
				{
					jc_GradeInfos2 = jc_GradeInfos.GetModel(new Guid(dtSource.Rows[i]["GradeID"].ToString()));
					if (jc_GradeInfos2 != null)
					{
						hssfrow19.GetCell(3).SetCellValue(jc_GradeInfos2.GradeName);
					}
				}
				hssfrow19.GetCell(4).SetCellValue("27");
				hssfrow19.GetCell(5).SetCellValue("就读方式★");
				hssfrow19.GetCell(7).SetCellValue(JC_ManageStudent_list_main.TranslateCode(dict, "62", dtSource.Rows[i]["AttendSchoolCode"].ToString()));
				HSSFRow hssfrow20 = (HSSFRow)hssfsheet.CreateRow(19);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow20, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow20.GetCell(0).SetCellValue("24");
				hssfrow20.GetCell(1).SetCellValue("班级");
				if (!string.IsNullOrEmpty(dtSource.Rows[i]["ClassID"].ToString()))
				{
					jc_ClassInfos2 = jc_ClassInfos.GetModel(new Guid(dtSource.Rows[i]["ClassID"].ToString()));
					if (jc_GradeInfos2 != null)
					{
						hssfrow20.GetCell(3).SetCellValue(jc_ClassInfos2.ClassName);
					}
				}
				hssfrow20.GetCell(4).SetCellValue("28");
				hssfrow20.GetCell(5).SetCellValue("学生来源");
				hssfrow20.GetCell(7).SetCellValue(JC_ManageStudent_list_main.TranslateCode(dict, "43", dtSource.Rows[i]["StudentSourceCode"].ToString()));
				HSSFRow hssfrow21 = (HSSFRow)hssfsheet.CreateRow(20);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow21, hssfcellStyle, hssfcellStyle2, false, false);
				hssfsheet.AddMergedRegion(new CellRangeAddress(20, 20, 0, 7));
				hssfrow21.GetCell(0).SetCellValue("学生个人联系信息");
				HSSFRow hssfrow22 = (HSSFRow)hssfsheet.CreateRow(21);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow22, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow22.GetCell(0).SetCellValue("29");
				hssfrow22.GetCell(1).SetCellValue("现住址★");
				hssfrow22.GetCell(3).SetCellValue(dtSource.Rows[i]["CurrentAddress"].ToString());
				hssfrow22.GetCell(4).SetCellValue("33");
				hssfrow22.GetCell(5).SetCellValue("邮政编码★");
				hssfrow22.GetCell(7).SetCellValue(dtSource.Rows[i]["PostalCode"].ToString());
				HSSFRow hssfrow23 = (HSSFRow)hssfsheet.CreateRow(22);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow23, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow23.GetCell(0).SetCellValue("30");
				hssfrow23.GetCell(1).SetCellValue("通信地址★");
				hssfrow23.GetCell(3).SetCellValue(dtSource.Rows[i]["CommunicateAddress"].ToString());
				hssfrow23.GetCell(4).SetCellValue("34");
				hssfrow23.GetCell(5).SetCellValue("电子信箱");
				hssfrow23.GetCell(7).SetCellValue(dtSource.Rows[i]["Email"].ToString());
				HSSFRow hssfrow24 = (HSSFRow)hssfsheet.CreateRow(23);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow24, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow24.GetCell(0).SetCellValue("31");
				hssfrow24.GetCell(1).SetCellValue("家庭地址★");
				hssfrow24.GetCell(3).SetCellValue(dtSource.Rows[i]["HomeAddress"].ToString());
				hssfrow24.GetCell(4).SetCellValue("35");
				hssfrow24.GetCell(5).SetCellValue("主页地址");
				hssfrow24.GetCell(7).SetCellValue(dtSource.Rows[i]["HomePage"].ToString());
				HSSFRow hssfrow25 = (HSSFRow)hssfsheet.CreateRow(24);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow25, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow25.GetCell(0).SetCellValue("32");
				hssfrow25.GetCell(1).SetCellValue("联系电话★");
				hssfrow25.GetCell(3).SetCellValue(dtSource.Rows[i]["TelPhone"].ToString());
				HSSFRow hssfrow26 = (HSSFRow)hssfsheet.CreateRow(25);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow26, hssfcellStyle, hssfcellStyle2, false, false);
				hssfsheet.AddMergedRegion(new CellRangeAddress(25, 25, 0, 7));
				hssfrow26.GetCell(0).SetCellValue("学生个人扩展信息");
				HSSFRow hssfrow27 = (HSSFRow)hssfsheet.CreateRow(26);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow27, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow27.GetCell(0).SetCellValue("36");
				hssfrow27.GetCell(1).SetCellValue("是否独生子女★");
				hssfrow27.GetCell(3).SetCellValue(((bool)dtSource.Rows[i]["IsOnlyChild"]) ? "是" : "否");
				hssfrow27.GetCell(4).SetCellValue("42");
				hssfrow27.GetCell(5).SetCellValue("随班就读");
				hssfrow27.GetCell(7).SetCellValue(JC_ManageStudent_list_main.TranslateCode(dict, "19", dtSource.Rows[i]["WithClassCode"].ToString()));
				HSSFRow hssfrow28 = (HSSFRow)hssfsheet.CreateRow(27);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow28, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow28.GetCell(0).SetCellValue("37");
				hssfrow28.GetCell(1).SetCellValue("是否受过学前教育★");
				hssfrow28.GetCell(3).SetCellValue(((bool)dtSource.Rows[i]["IsPreschoolEdu"]) ? "是" : "否");
				hssfrow28.GetCell(4).SetCellValue("43");
				hssfrow28.GetCell(5).SetCellValue("残疾人类型");
				hssfrow28.GetCell(7).SetCellValue(JC_ManageStudent_list_main.TranslateCode(dict, "21", dtSource.Rows[i]["DisabilityTypeCode"].ToString()));
				HSSFRow hssfrow29 = (HSSFRow)hssfsheet.CreateRow(28);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow29, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow29.GetCell(0).SetCellValue("38");
				hssfrow29.GetCell(1).SetCellValue("是否留守儿童★");
				hssfrow29.GetCell(3).SetCellValue(JC_ManageStudent_list_main.TranslateCode(dict, "44", dtSource.Rows[i]["IsLeftChildrenCode"].ToString()));
				hssfrow29.GetCell(4).SetCellValue("44");
				hssfrow29.GetCell(5).SetCellValue("是否由政府购买学位");
				hssfrow29.GetCell(7).SetCellValue(((bool)dtSource.Rows[i]["IsGovBuyDegree"]) ? "是" : "否");
				HSSFRow hssfrow30 = (HSSFRow)hssfsheet.CreateRow(29);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow30, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow30.GetCell(0).SetCellValue("39");
				hssfrow30.GetCell(1).SetCellValue("是否进城务工人员随迁子女★");
				hssfrow30.GetCell(3).SetCellValue(((bool)dtSource.Rows[i]["IsAccompanyingChildren"]) ? "是" : "否");
				hssfrow30.GetCell(4).SetCellValue("45");
				hssfrow30.GetCell(5).SetCellValue("是否需要申请资助★");
				hssfrow30.GetCell(7).SetCellValue(((bool)dtSource.Rows[i]["IsApplySupport"]) ? "是" : "否");
				HSSFRow hssfrow31 = (HSSFRow)hssfsheet.CreateRow(30);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow31, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow31.GetCell(0).SetCellValue("40");
				hssfrow31.GetCell(1).SetCellValue("是否孤儿★");
				hssfrow31.GetCell(3).SetCellValue(((bool)dtSource.Rows[i]["IsOrphan"]) ? "是" : "否");
				hssfrow31.GetCell(4).SetCellValue("46");
				hssfrow31.GetCell(5).SetCellValue("是否享受一补★");
				hssfrow31.GetCell(7).SetCellValue(((bool)dtSource.Rows[i]["IsHaveSubsidy"]) ? "是" : "否");
				HSSFRow hssfrow32 = (HSSFRow)hssfsheet.CreateRow(31);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow32, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow32.GetCell(0).SetCellValue("41");
				hssfrow32.GetCell(1).SetCellValue("是否烈士或优抚子女★");
				hssfrow32.GetCell(3).SetCellValue(((bool)dtSource.Rows[i]["IsMartyr"]) ? "是" : "否");
				HSSFRow hssfrow33 = (HSSFRow)hssfsheet.CreateRow(32);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow33, hssfcellStyle, hssfcellStyle2, false, false);
				hssfsheet.AddMergedRegion(new CellRangeAddress(32, 32, 0, 7));
				hssfrow33.GetCell(0).SetCellValue("学生上下学交通方式");
				HSSFRow hssfrow34 = (HSSFRow)hssfsheet.CreateRow(33);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow34, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow34.GetCell(0).SetCellValue("47");
				hssfrow34.GetCell(1).SetCellValue("上下学距离");
				hssfrow34.GetCell(2).SetCellValue("公里");
				hssfrow34.GetCell(3).SetCellValue(dtSource.Rows[i]["SchoolDistance"].ToString());
				hssfrow34.GetCell(4).SetCellValue("49");
				hssfrow34.GetCell(5).SetCellValue("是否需要乘坐校车");
				hssfrow34.GetCell(7).SetCellValue(((bool)dtSource.Rows[i]["IsBySchoolBus"]) ? "是" : "否");
				HSSFRow hssfrow35 = (HSSFRow)hssfsheet.CreateRow(34);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow35, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow35.GetCell(0).SetCellValue("48");
				hssfrow35.GetCell(1).SetCellValue("上下学交通方式");
				hssfrow35.GetCell(3).SetCellValue(JC_ManageStudent_list_main.TranslateCode(dict, "24", dtSource.Rows[i]["TrafficModesCode"].ToString()));
				HSSFRow hssfrow36 = (HSSFRow)hssfsheet.CreateRow(35);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow36, hssfcellStyle, hssfcellStyle2, false, false);
				hssfsheet.AddMergedRegion(new CellRangeAddress(35, 35, 0, 7));
				hssfrow36.GetCell(0).SetCellValue("学生家庭成员或监护人信息一");
				HSSFRow hssfrow37 = (HSSFRow)hssfsheet.CreateRow(36);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow37, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow37.GetCell(0).SetCellValue("50");
				hssfrow37.GetCell(1).SetCellValue("家庭成员或监护人姓名★");
				hssfrow37.GetCell(4).SetCellValue("56");
				hssfrow37.GetCell(5).SetCellValue("户口所在地★");
				HSSFRow hssfrow38 = (HSSFRow)hssfsheet.CreateRow(37);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow38, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow38.GetCell(0).SetCellValue("51");
				hssfrow38.GetCell(1).SetCellValue("关系★");
				hssfrow38.GetCell(4).SetCellValue("57");
				hssfrow38.GetCell(5).SetCellValue("联系电话★");
				HSSFRow hssfrow39 = (HSSFRow)hssfsheet.CreateRow(38);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow39, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow39.GetCell(0).SetCellValue("52");
				hssfrow39.GetCell(1).SetCellValue("关系说明");
				hssfrow39.GetCell(4).SetCellValue("58");
				hssfrow39.GetCell(5).SetCellValue("是否监护人★");
				HSSFRow hssfrow40 = (HSSFRow)hssfsheet.CreateRow(39);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow40, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow40.GetCell(0).SetCellValue("53");
				hssfrow40.GetCell(1).SetCellValue("民族");
				hssfrow40.GetCell(4).SetCellValue("59");
				hssfrow40.GetCell(5).SetCellValue("身份证件类型");
				HSSFRow hssfrow41 = (HSSFRow)hssfsheet.CreateRow(40);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow41, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow41.GetCell(0).SetCellValue("54");
				hssfrow41.GetCell(1).SetCellValue("工作单位");
				hssfrow41.GetCell(4).SetCellValue("60");
				hssfrow41.GetCell(5).SetCellValue("身份证件号");
				HSSFRow hssfrow42 = (HSSFRow)hssfsheet.CreateRow(41);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow42, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow42.GetCell(0).SetCellValue("55");
				hssfrow42.GetCell(1).SetCellValue("现住址★");
				hssfrow42.GetCell(4).SetCellValue("61");
				hssfrow42.GetCell(5).SetCellValue("职务");
				HSSFRow hssfrow43 = (HSSFRow)hssfsheet.CreateRow(42);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow43, hssfcellStyle, hssfcellStyle2, false, false);
				hssfsheet.AddMergedRegion(new CellRangeAddress(42, 42, 0, 7));
				hssfrow43.GetCell(0).SetCellValue("学生家庭成员或监护人信息二");
				HSSFRow hssfrow44 = (HSSFRow)hssfsheet.CreateRow(43);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow44, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow44.GetCell(0).SetCellValue("62");
				hssfrow44.GetCell(1).SetCellValue("家庭成员或监护人姓名★");
				hssfrow44.GetCell(4).SetCellValue("68");
				hssfrow44.GetCell(5).SetCellValue("户口所在地★");
				HSSFRow hssfrow45 = (HSSFRow)hssfsheet.CreateRow(44);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow45, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow45.GetCell(0).SetCellValue("63");
				hssfrow45.GetCell(1).SetCellValue("关系★");
				hssfrow45.GetCell(4).SetCellValue("69");
				hssfrow45.GetCell(5).SetCellValue("联系电话★");
				HSSFRow hssfrow46 = (HSSFRow)hssfsheet.CreateRow(45);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow46, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow46.GetCell(0).SetCellValue("64");
				hssfrow46.GetCell(1).SetCellValue("关系说明");
				hssfrow46.GetCell(4).SetCellValue("70");
				hssfrow46.GetCell(5).SetCellValue("是否监护人★");
				HSSFRow hssfrow47 = (HSSFRow)hssfsheet.CreateRow(46);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow47, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow47.GetCell(0).SetCellValue("65");
				hssfrow47.GetCell(1).SetCellValue("民族");
				hssfrow47.GetCell(4).SetCellValue("71");
				hssfrow47.GetCell(5).SetCellValue("身份证件类型");
				HSSFRow hssfrow48 = (HSSFRow)hssfsheet.CreateRow(47);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow48, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow48.GetCell(0).SetCellValue("66");
				hssfrow48.GetCell(1).SetCellValue("工作单位");
				hssfrow48.GetCell(4).SetCellValue("72");
				hssfrow48.GetCell(5).SetCellValue("身份证件号");
				HSSFRow hssfrow49 = (HSSFRow)hssfsheet.CreateRow(48);
				JC_ManageStudent_list_main.CreateCellCustom(hssfrow49, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow49.GetCell(0).SetCellValue("67");
				hssfrow49.GetCell(1).SetCellValue("现住址★");
				hssfrow49.GetCell(4).SetCellValue("73");
				hssfrow49.GetCell(5).SetCellValue("职务");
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

		// Token: 0x060009CC RID: 2508 RVA: 0x000D7B80 File Offset: 0x000D5D80
		private static string TranslateCode(DataTable dict, string typeId, string code)
		{
			dict.DefaultView.RowFilter = string.Format("DictTypeId={0} and DictValue='{1}'", typeId, code);
			string result = string.Empty;
			if (dict.DefaultView.Count > 0)
			{
				result = dict.DefaultView.ToTable().Rows[0]["DictText"].ToString();
			}
			return result;
		}

		// Token: 0x060009CD RID: 2509 RVA: 0x000D7BE0 File Offset: 0x000D5DE0
		private static string TranslateText(DataTable dict, string typeId, string text)
		{
			dict.DefaultView.RowFilter = string.Format("DictTypeId={0} and DictText='{1}'", typeId, text);
			string result = string.Empty;
			if (dict.DefaultView.Count > 0)
			{
				result = dict.DefaultView.ToTable().Rows[0]["DictValue"].ToString();
			}
			else
			{
				result = text;
			}
			return result;
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x000D7C43 File Offset: 0x000D5E43
		private void DeleteStudent(Guid studentId)
		{
			this.bllUsers.DeleteStudent(studentId);
		}

		// Token: 0x060009CF RID: 2511 RVA: 0x000D7C52 File Offset: 0x000D5E52
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData(false);
		}

		// Token: 0x060009D0 RID: 2512 RVA: 0x000D7C5C File Offset: 0x000D5E5C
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
				"JC_ManageStudent_edit.aspx?t=",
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

		// Token: 0x060009D1 RID: 2513 RVA: 0x000D7D54 File Offset: 0x000D5F54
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

		// Token: 0x060009D2 RID: 2514 RVA: 0x000D7E90 File Offset: 0x000D6090
		protected void btnDeleteAll_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(this.hidSchool.Value))
			{
				MessageBox.Show(this, "请选择学校！");
				return;
			}
			string where = this.GetWhere(false);
			DataSet list = this.bllStudent.GetList(where);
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

		// Token: 0x060009D3 RID: 2515 RVA: 0x000D7FB0 File Offset: 0x000D61B0
		protected void btnImport_Click(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				if (this.fuStudent.PostedFile != null && this.fuStudent.PostedFile.FileName.Length > 0)
				{
					if (base.Request.Cookies["UserName"] == null)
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
					DataTable excelData = this.GetExcelData(uploadFileInfo.RelativePath);
					stringBuilder.Append(this.ImportData(excelData));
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

		// Token: 0x060009D4 RID: 2516 RVA: 0x000D80FC File Offset: 0x000D62FC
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
					DataSet list = this.bllStudent.GetList(strWhere);
					string text2 = CodeTable.GetDirectoryTemp(this._schoolPath, base.UserName, CodeTable.FileType.files) + "学生信息" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
					if (list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
					{
						JC_ManageStudent_list_main.ExportEasy(list.Tables[0], text2, base.Server.MapPath("/"), dict);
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
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x060009D5 RID: 2517 RVA: 0x000D8324 File Offset: 0x000D6524
		protected void btnDownload_Click(object sender, EventArgs e)
		{
			base.Response.Clear();
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("学生模板.xls", Encoding.UTF8));
			string filename = base.Server.MapPath("/Admin/jc_infos/templates/学生模板.xls");
			base.Response.TransmitFile(filename);
		}

		// Token: 0x060009D6 RID: 2518 RVA: 0x000D8392 File Offset: 0x000D6592
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData(false);
		}

		// Token: 0x060009D7 RID: 2519 RVA: 0x000D839C File Offset: 0x000D659C
		protected void btnChange_Click(object sender, EventArgs e)
		{
			int num = 0;
			foreach (object obj in this.gvStudents.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					Guid id = new Guid(this.gvStudents.DataKeys[gridViewRow.RowIndex][0].ToString());
					this.modelStudent = this.bllStudent.GetModel(id);
					if (this.modelStudent != null)
					{
						this.modelStudent.StatusCode = this.ddlStatus.SelectedValue;
						if (this.bllStudent.Update(this.modelStudent))
						{
							num++;
						}
					}
				}
			}
			if (num > 0)
			{
				this.BindData(false);
			}
		}

		// Token: 0x060009D8 RID: 2520 RVA: 0x000D8498 File Offset: 0x000D6698
		protected void gvStudents_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				Label label = (Label)e.Row.FindControl("lblStatus");
				DataSet list = this.bllExchange.GetList(string.Format("IsConfirm<>1 and UserId='{0}'", this.gvStudents.DataKeys[e.Row.RowIndex].Value));
				if (list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
				{
					label.Text = "学籍调动中";
					label.ForeColor = Color.Red;
					return;
				}
				if (label.Text == "正常")
				{
					label.ForeColor = Color.Black;
					label.Font.Bold = false;
					return;
				}
				if (label.Text == "休学")
				{
					label.ForeColor = Color.FromArgb(74, 203, 181);
					label.Font.Bold = true;
					return;
				}
				label.ForeColor = Color.Red;
				label.Font.Bold = true;
			}
		}

		// Token: 0x060009D9 RID: 2521 RVA: 0x000D85B8 File Offset: 0x000D67B8
		protected void btnTransfer2_Click(object sender, EventArgs e)
		{
			if ((this.hfColumnId.Value == string.Empty || this.hfColumnId.Value == "0") && this.txtComment.Text.Trim() == "")
			{
				MessageBox.Show(this, "请先选择目标学校或填写备注！");
			}
			this.lblMessage.Text = "";
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			foreach (object obj in this.gvStudents.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					DataSet list = this.bllExchange.GetList(string.Format("IsConfirm<>1 and UserId='{0}'", this.gvStudents.DataKeys[gridViewRow.RowIndex].Value));
					if (list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
					{
						stringBuilder.Append("<li>学籍调动中,不可再调动！</li>");
					}
					else
					{
						num++;
						stringBuilder.Append("<li>" + this.TransferStudents(this.gvStudents.DataKeys[gridViewRow.RowIndex].Value.ToString()) + "</li>");
					}
				}
			}
			this.lblMessage.Text = stringBuilder.ToString();
			this.BindData(false);
		}

		// Token: 0x060009DA RID: 2522 RVA: 0x000D876C File Offset: 0x000D696C
		private string TransferStudents(string StudentId)
		{
			new YunEdu.Model.JC_StudentInfos();
			YunEdu.Model.JC_Students_Exchanges jc_Students_Exchanges = new YunEdu.Model.JC_Students_Exchanges();
			this.modelStudent = this.bllStudent.GetModel(new Guid(StudentId));
			jc_Students_Exchanges.ColumnId = this.modelStudent.ColumnId;
			jc_Students_Exchanges.ColumnPath = this.modelStudent.ColumnPath;
			jc_Students_Exchanges.GradeId = this.modelStudent.GradeID;
			jc_Students_Exchanges.ClassId = this.modelStudent.ClassID;
			jc_Students_Exchanges.UserId = new Guid(StudentId);
			jc_Students_Exchanges.DoChangeUserId = new Guid(base.UserId);
			jc_Students_Exchanges.ExChangeDate = new DateTime?(DateTime.Now);
			jc_Students_Exchanges.Comment = this.txtComment.Text;
			jc_Students_Exchanges.IsConfirm = false;
			if (this.modelStudent == null)
			{
				return "学生：" + this.modelStudent.StudentName + " 调动失败！";
			}
			if (this.hfColumnId.Value == string.Empty || this.hfColumnId.Value == "0")
			{
				this.modelStudent.ColumnId = null;
				this.modelStudent.ColumnPath = null;
				jc_Students_Exchanges.NewColumnId = null;
				jc_Students_Exchanges.NewColumnPath = null;
			}
			else
			{
				this.modelArea = this.bllArea.GetModel(Convert.ToInt32(this.hfColumnId.Value));
				this.modelStudent.ColumnId = new int?(this.modelArea.ColumnID);
				this.modelStudent.ColumnPath = this.modelArea.ColumnPath;
				jc_Students_Exchanges.NewColumnId = new int?(this.modelArea.ColumnID);
				jc_Students_Exchanges.NewColumnPath = this.modelArea.ColumnPath;
			}
			string result;
			try
			{
				this.bllStudent.Update(this.modelStudent);
				this.bllExchange.Add(jc_Students_Exchanges);
				result = "学生：" + this.modelStudent.StudentName + " 调动成功！";
			}
			catch (Exception)
			{
				result = "学生：" + this.modelStudent.StudentName + " 调动失败！";
			}
			return result;
		}

		// Token: 0x060009DB RID: 2523 RVA: 0x000D8994 File Offset: 0x000D6B94
		protected void btnUpdateInfo_Click(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				if (this.fuUpdate.PostedFile != null && this.fuUpdate.PostedFile.FileName.Length > 0)
				{
					if (base.Request.Cookies["UserName"] == null)
					{
						MessageBox.Show(this, "登录超时请重新！");
						return;
					}
					if (Path.GetExtension(this.fuUpdate.PostedFile.FileName) != ".xls")
					{
						MessageBox.Show(this, "请选择Excel文件!");
						return;
					}
					UpLoad upLoad = new UpLoad();
					UpLoad.UploadFileInfo uploadFileInfo = upLoad.UpLoadFileTemp(this.fuUpdate, base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
					DataTable excelData = DataToExcel.GetExcelData(uploadFileInfo.AbsolutePath);
					stringBuilder.Append(this.UpdateData(excelData));
					if (excelData != null && excelData.Rows.Count > 0)
					{
						string text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files) + "/住宿信息.xls";
						DataToExcel.ExportEasy(excelData, "", text, base.Server.MapPath("/"));
						base.Response.ContentType = "application/x-zip-compressed";
						base.Response.AddHeader("Content-Disposition", "attachment;filename=" + base.Server.UrlEncode("住宿信息.xls"));
						string filename = base.Server.MapPath(text);
						base.Response.TransmitFile(filename);
					}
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
		}

		// Token: 0x060009DC RID: 2524 RVA: 0x000D8B64 File Offset: 0x000D6D64
		private string UpdateData(DataTable dt)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			if (dt.Columns.Contains("身份证号码"))
			{
				if (!dt.Columns.Contains("结果"))
				{
					dt.Columns.Add("结果");
				}
				foreach (object obj in dt.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow["身份证号码"].ToString() == "")
					{
						dataRow["结果"] = "无身份证号";
					}
					else
					{
						this.modelStudent = this.bllStudent.GetModelByIdCard(dataRow["身份证号码"].ToString().ToLower());
						if (this.modelStudent != null)
						{
							this.modelStudent.AttendSchoolCode = "2";
							if (this.bllStudent.Update(this.modelStudent))
							{
								num++;
								dataRow["结果"] = "更新成功";
							}
						}
						else
						{
							dataRow["结果"] = "身份证号不存在";
							stringBuilder.Append(dataRow["身份证号码"].ToString() + ",");
						}
					}
				}
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append("以上身份证不存在");
				}
				stringBuilder.Append("导入成功:" + num + "条");
				return stringBuilder.ToString();
			}
			return "请确认Excel中存在[身份证号码]列!";
		}

		// Token: 0x04001338 RID: 4920
		private YunEdu.BLL.JC_Subjects bllSubjects = new YunEdu.BLL.JC_Subjects();

		// Token: 0x04001339 RID: 4921
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x0400133A RID: 4922
		private YunEdu.BLL.aspnet_UsersInRoles bllUserRole = new YunEdu.BLL.aspnet_UsersInRoles();

		// Token: 0x0400133B RID: 4923
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x0400133C RID: 4924
		private YunEdu.BLL.JC_FamilyInfos bllFamily = new YunEdu.BLL.JC_FamilyInfos();

		// Token: 0x0400133D RID: 4925
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400133E RID: 4926
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400133F RID: 4927
		private YunEdu.Model.JC_StudentInfos modelStudent = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x04001340 RID: 4928
		private YunEdu.BLL.JC_Students_Exchanges bllExchange = new YunEdu.BLL.JC_Students_Exchanges();

		// Token: 0x04001341 RID: 4929
		private YunEdu.BLL.aspnet_Users bllUsers = new YunEdu.BLL.aspnet_Users();

		// Token: 0x04001342 RID: 4930
		private YunEdu.BLL.JC_TestScores bllTestScore = new YunEdu.BLL.JC_TestScores();

		// Token: 0x04001343 RID: 4931
		private YunEdu.BLL.JC_StudentComment bllStudentComment = new YunEdu.BLL.JC_StudentComment();

		// Token: 0x04001344 RID: 4932
		private YunEdu.BLL.JC_StudentEvaluate bllStudentEvalute = new YunEdu.BLL.JC_StudentEvaluate();

		// Token: 0x04001345 RID: 4933
		private YunEdu.BLL.JC_StudentGrowRecord bllStuGrowRecord = new YunEdu.BLL.JC_StudentGrowRecord();

		// Token: 0x04001346 RID: 4934
		private YunEdu.BLL.JC_StudentHonors bllStudentHonors = new YunEdu.BLL.JC_StudentHonors();

		// Token: 0x04001347 RID: 4935
		public string _selectType = string.Empty;

		// Token: 0x04001348 RID: 4936
		public string _id = string.Empty;

		// Token: 0x04001349 RID: 4937
		private string _schoolId = string.Empty;

		// Token: 0x0400134A RID: 4938
		private string _schoolPath = string.Empty;

		// Token: 0x0400134B RID: 4939
		private string _gradeId = string.Empty;

		// Token: 0x0400134C RID: 4940
		private string _classId = string.Empty;

		// Token: 0x0400134D RID: 4941
		public string _purl = string.Empty;

		// Token: 0x0400134E RID: 4942
		public string _menuId = string.Empty;

		// Token: 0x0400134F RID: 4943
		protected HtmlForm form1;

		// Token: 0x04001350 RID: 4944
		protected Panel pnlSearch;

		// Token: 0x04001351 RID: 4945
		protected TextBox txtName;

		// Token: 0x04001352 RID: 4946
		protected TextBox txtStudentCode;

		// Token: 0x04001353 RID: 4947
		protected TextBox txtIdCardNo;

		// Token: 0x04001354 RID: 4948
		protected DropDownList ddlAttendSchoolCode;

		// Token: 0x04001355 RID: 4949
		protected DropDownList ddlPoliticsCode;

		// Token: 0x04001356 RID: 4950
		protected DropDownList ddlSex;

		// Token: 0x04001357 RID: 4951
		protected DropDownList ddlToSchoolCode;

		// Token: 0x04001358 RID: 4952
		protected DropDownList ddlIsOnlyChild;

		// Token: 0x04001359 RID: 4953
		protected DropDownList ddlStatusType;

		// Token: 0x0400135A RID: 4954
		protected Button btnSearch;

		// Token: 0x0400135B RID: 4955
		protected GridView gvStudents;

		// Token: 0x0400135C RID: 4956
		protected AspNetPager AspNetPager1;

		// Token: 0x0400135D RID: 4957
		protected Panel pnlButtons;

		// Token: 0x0400135E RID: 4958
		protected Button btnDel;

		// Token: 0x0400135F RID: 4959
		protected Button btnDeleteAll;

		// Token: 0x04001360 RID: 4960
		protected DropDownList ddlStatus;

		// Token: 0x04001361 RID: 4961
		protected Button btnChange;

		// Token: 0x04001362 RID: 4962
		protected Button btnAdd;

		// Token: 0x04001363 RID: 4963
		protected Button btnExport;

		// Token: 0x04001364 RID: 4964
		protected Panel pnlImportStudent;

		// Token: 0x04001365 RID: 4965
		protected FileUpload fuStudent;

		// Token: 0x04001366 RID: 4966
		protected Button btnImport;

		// Token: 0x04001367 RID: 4967
		protected Button btnDownload;

		// Token: 0x04001368 RID: 4968
		protected Panel pnlUpdate;

		// Token: 0x04001369 RID: 4969
		protected FileUpload fuUpdate;

		// Token: 0x0400136A RID: 4970
		protected Button btnUpdateInfo;

		// Token: 0x0400136B RID: 4971
		protected Panel pnlExChange;

		// Token: 0x0400136C RID: 4972
		protected DropDownList ddlAreaCountry;

		// Token: 0x0400136D RID: 4973
		protected DropDownList ddlAreaSchool;

		// Token: 0x0400136E RID: 4974
		protected DropDownList ddlAreaChildSchool;

		// Token: 0x0400136F RID: 4975
		protected HiddenField hfColumnId;

		// Token: 0x04001370 RID: 4976
		protected Button btnTransfer2;

		// Token: 0x04001371 RID: 4977
		protected TextBox txtComment;

		// Token: 0x04001372 RID: 4978
		protected Label lblMessage;

		// Token: 0x04001373 RID: 4979
		protected HiddenField hidSchool;
	}
}
