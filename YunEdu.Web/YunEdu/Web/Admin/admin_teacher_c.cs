using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Security;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.Weixin.Utilities;

namespace YunEdu.Web.Admin
{
	// Token: 0x020000B4 RID: 180
	public class admin_teacher_c : AdminCommonJC
	{
		// Token: 0x060004B2 RID: 1202 RVA: 0x000595DF File Offset: 0x000577DF
		protected void Page_Load(object sender, EventArgs e)
		{
			this.GetArea();
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x000595E8 File Offset: 0x000577E8
		private void GetArea()
		{
			string columnPath;
			if (!base.IsPostBack)
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hdSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
			}
			else if (string.IsNullOrEmpty(this.hdSchoolId.Value) || this.hdSchoolId.Value == "0")
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hdSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
			}
			else
			{
				this.modelArea = this.bllArea.GetModel(int.Parse(this.hdSchoolId.Value));
				if (this.modelArea == null)
				{
					return;
				}
				columnPath = this.modelArea.ColumnPath;
			}
			if (string.IsNullOrEmpty(columnPath))
			{
				return;
			}
			string[] array = columnPath.Split(new char[]
			{
				'|'
			});
			this.bllArea.BindAreaDropDown(this.S1, "", base.IsPostBack, "", "请选择市", "", false);
			this.bllArea.BindAreaDropDown(this.S2, "", base.IsPostBack, "", "请选择县区", "", false);
			this.bllArea.BindAreaDropDown(this.S3, "", base.IsPostBack, "", "请选择学校", "", false);
			this.bllArea.BindAreaDropDown(this.ddlChildSchool, "", base.IsPostBack, "", "请选择附属学校", "", false);
			switch (array.Length)
			{
			case 1:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, "", "请选择市", "", false);
				return;
			case 2:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, "", "请选择县区", "", false);
				return;
			case 3:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, "", "请选择学校", "", false);
				return;
			case 4:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, "", "请选择学校", "", false);
				if (this.ddlChildSchool.Items.Count > 1)
				{
					this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
					if (!string.IsNullOrEmpty(this.hdSchoolId.Value))
					{
						this.ddlChildSchool.SelectedValue = this.hdSchoolId.Value;
						return;
					}
				}
				break;
			case 5:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, array[4], "请选择附属学校", "", false);
				this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
				break;
			default:
				return;
			}
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x00059A80 File Offset: 0x00057C80
		protected void btnDaoRu_Click(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				if (this.fuTeacherExcel.PostedFile != null && this.fuTeacherExcel.PostedFile.FileName.Length > 0)
				{
					UpLoad upLoad = new UpLoad();
					UpLoad.UploadFileInfo uploadFileInfo = upLoad.UpLoadFileTemp(this.fuTeacherExcel, base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
					int num = 0;
					DataTable excelData = DataToExcel.getExcelData(uploadFileInfo.AbsolutePath, out num);
					stringBuilder.Append(this.ImportData(excelData));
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
			this.lblMessage.Text = stringBuilder.ToString();
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x00059B40 File Offset: 0x00057D40
		private string ImportData(DataTable dt)
		{
			StringBuilder stringBuilder = new StringBuilder();
			YunEdu.BLL.UserInfos userInfos = new YunEdu.BLL.UserInfos();
			YunEdu.Model.UserInfos userInfos2 = new YunEdu.Model.UserInfos();
			YunEdu.BLL.UserInfos_Teacher userInfos_Teacher = new YunEdu.BLL.UserInfos_Teacher();
			YunEdu.Model.UserInfos_Teacher userInfos_Teacher2 = new YunEdu.Model.UserInfos_Teacher();
			if (this.hdSchoolId.Value.Equals("0") || this.hdSchoolId.Value.Equals(""))
			{
				MessageBox.Show(this.Page, "请选择学校!");
			}
			bool flag = false;
			foreach (object obj in dt.Columns)
			{
				DataColumn dataColumn = (DataColumn)obj;
				if (dataColumn.ColumnName.Trim().Equals("姓名"))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return "xls表格中不包含姓名的字段(列标题)!";
			}
			flag = false;
			foreach (object obj2 in dt.Columns)
			{
				DataColumn dataColumn2 = (DataColumn)obj2;
				if (dataColumn2.ColumnName.Trim().Equals("身份证号"))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return "xls表格中不包含身份证号的字段(列标题)!";
			}
			if (dt.Columns.IndexOf("上级部门") < 0)
			{
				return "xls表格中不包含上级部门的字段(列标题)!";
			}
			if (dt.Columns.IndexOf("部门名称") < 0)
			{
				return "xls表格中不包含部门名称的字段(列标题)!";
			}
			if (dt.Columns.IndexOf("手机号") < 0)
			{
				return "xls表格中不包含手机号的字段(列标题)!";
			}
			this.modelArea1 = this.bllArea.GetModel(int.Parse(this.hdSchoolId.Value));
			if (this.modelArea1 != null)
			{
				new DataSet();
				Guid guid = new Guid("00000000-0000-0000-0000-000000000000");
				Random random = new Random();
				long num = 1L;
				DataSet model = GetRecordByPageOrder.GetModel("UserInfos", "max(UserNo)", "userno like '" + this.modelArea1.UserName + "%'", null);
				if (model.Tables[0].Rows[0][0].ToString() != "")
				{
					num = long.Parse(model.Tables[0].Rows[0][0].ToString()) + 1L;
				}
				else
				{
					num = long.Parse(this.modelArea1.UserName + "0001");
				}
				for (int i = 0; i < dt.Rows.Count; i++)
				{
					if (dt.Rows[i][0].ToString() != "" && dt.Rows[i][1].ToString() != "")
					{
						Regex regex = new Regex("(^\\d{15}$)|(^\\d{17}([0-9]|X|x)$)");
						string text = dt.Rows[i]["身份证号"].ToString().ToUpper();
						if (regex.IsMatch(text) && PageValidate.CheckIDCard(text))
						{
							DataTable dataTable = new YunEdu.BLL.aspnet_Membership().GetList("IDCardNo='" + text.ToUpper() + "'").Tables[0];
							if (dataTable != null && dataTable.Rows.Count > 0)
							{
								stringBuilder.Append("<li>身份证号已存在！</li>");
								goto IL_CB3;
							}
							string text2;
							if (this.chkIsRndPwd.Checked)
							{
								text2 = random.Next(111111, 999999).ToString();
							}
							else
							{
								text2 = this.txtInitPwd.Text.Trim();
							}
							string text3 = dt.Rows[i]["姓名"].ToString().Trim();
							string parentDept = dt.Rows[i]["上级部门"].ToString().Trim();
							string deptName = dt.Rows[i]["部门名称"].ToString().Trim();
							string text4 = dt.Rows[i]["手机号"].ToString().Trim();
							if (!string.IsNullOrEmpty(text4) && !PageValidate.IsMobilePhone(text4))
							{
								stringBuilder.Append("<li>手机号不正确！</li>");
								goto IL_CB3;
							}
							string text5 = (num + (long)i).ToString();
							userInfos2 = new YunEdu.Model.UserInfos();
							userInfos2.UserNo = text5;
							userInfos2.TName = text3;
							userInfos2.ColumnPath = this.modelArea1.ColumnPath;
							userInfos2.ColumnId = this.modelArea1.ColumnID;
							userInfos2.CengYongMing = "";
							userInfos2.NewCardId = text;
							if (text.Length == 18)
							{
								userInfos2.Birthday = string.Concat(new object[]
								{
									text.Substring(6, 4),
									'-',
									text.Substring(10, 2),
									'-',
									text.Substring(12, 2)
								});
							}
							else if (text.Length == 15)
							{
								userInfos2.Birthday = string.Concat(new object[]
								{
									"19",
									text.Substring(6, 2),
									'-',
									text.Substring(8, 2),
									'-',
									text.Substring(10, 2)
								});
							}
							else
							{
								userInfos2.Birthday = "";
							}
							userInfos2.Sex = "";
							userInfos2.NationalID = 0;
							userInfos2.PoliticalID = 0;
							userInfos2.NativeID = "";
							userInfos2.UserPhoto = "/UpLoad/pics/photo_default.gif";
							if (dt.Rows[i][1] != null)
							{
								userInfos2.IdCard = DESEncrypt.Encrypt(dt.Rows[i][1].ToString().ToUpper());
							}
							else
							{
								userInfos2.IdCard = DESEncrypt.Encrypt("");
							}
							userInfos2.Email = "";
							userInfos2.WorkingTime = new DateTime?(SqlDateTime.MinValue.Value);
							userInfos2.QualificationID = 0;
							userInfos2.GraduateSchool = "";
							userInfos2.GraduateTime = new DateTime?(SqlDateTime.MinValue.Value);
							userInfos2.MajorName = "";
							userInfos2.OtherQualificationID = new int?(0);
							userInfos2.OtherQualificationGetWay = new int?(0);
							userInfos2.DegreeID = 0;
							userInfos2.UserTypeID = 1;
							userInfos2.UserTypeName = "";
							userInfos2.AsCurrentJobTime = new DateTime?(SqlDateTime.MinValue.Value);
							userInfos2.IsGetHeadmasterZGZ = new bool?(false);
							userInfos2.GetHeadmasterZGZTime = new DateTime?(SqlDateTime.MinValue.Value);
							userInfos2.HeadmasterCultivateCollege = "";
							userInfos2.IsGetHeadmasterAdvanceCultivateHGZ = new bool?(false);
							userInfos2.GetHeadmasterAdvanceCultivateHGZTime = new DateTime?(SqlDateTime.MinValue.Value);
							userInfos2.HeadmasterAdvanceCultivateCollege = "";
							userInfos2.IsPassSchool = false;
							userInfos2.SchoolPassBy = guid;
							userInfos2.SchoolPassTime = new DateTime?(SqlDateTime.MinValue.Value);
							userInfos2.SchoolPassComments = "";
							userInfos2.IsPassCounty = false;
							userInfos2.CountyPassBy = guid;
							userInfos2.CountyPassTime = new DateTime?(SqlDateTime.MinValue.Value);
							userInfos2.CountyPassComments = "";
							userInfos2.IsPassCity = false;
							userInfos2.CityPassBy = guid;
							userInfos2.CitylPassTime = new DateTime?(SqlDateTime.MinValue.Value);
							userInfos2.CityPassComments = "";
							userInfos2.IsPassProvince = false;
							userInfos2.ProvincePassBy = guid;
							userInfos2.ProvincePassTime = new DateTime?(SqlDateTime.MinValue.Value);
							userInfos2.ProvincePassComments = "";
							userInfos2.IsDelete = false;
							userInfos2.LastEditBy = new Guid(base.MyUser.ProviderUserKey.ToString());
							userInfos2.LastEditDate = DateTime.Now;
							userInfos2.UserPwd = "";
							userInfos2.StudyDegreeID = new int?(0);
							userInfos2.StudyQualificationID = new int?(0);
							userInfos2.TeachingSubject = "";
							userInfos2.SubjectHeader = "0";
							userInfos2.EliteTeacher = "0";
							userInfos2.GPNCTeacher = false;
							userInfos2.MBZZTeacher = false;
							userInfos2.TGTeacher = false;
							userInfos2.IsEnabledEdit = new bool?(true);
							userInfos2.LastGraduateSchool = "";
							userInfos2.LastGraduateTime = new DateTime?(SqlDateTime.MinValue.Value);
							userInfos2.LastMajorName = "";
							userInfos2.MobilePhone = DESEncrypt.Encrypt(text4);
							userInfos2.ZGZType = "0";
							userInfos2.FirstDegreeID = new int?(0);
							MembershipUser membershipUser = Membership.GetUser(text5);
							if (membershipUser != null)
							{
								new YunEdu.BLL.aspnet_Users().Delete(AdminCommonJC.ApplicationName, new Guid(membershipUser.ProviderUserKey.ToString()));
							}
							try
							{
								membershipUser = Membership.CreateUser(text5, text2);
								Guid userID = new Guid(membershipUser.ProviderUserKey.ToString());
								YunEdu.BLL.aspnet_UsersInRoles aspnet_UsersInRoles = new YunEdu.BLL.aspnet_UsersInRoles();
								YunEdu.BLL.aspnet_Roles aspnet_Roles = new YunEdu.BLL.aspnet_Roles();
								YunEdu.Model.aspnet_Roles model2 = aspnet_Roles.GetModel(AdminCommonJC.ApplicationId, "Teacher", this.modelArea1.ColumnID);
								if (model2 == null)
								{
									new YunEdu.BLL.aspnet_Users().Delete(AdminCommonJC.ApplicationName, new Guid(membershipUser.ProviderUserKey.ToString()));
									return "<li>当前选择的学校Teacher角色不存在，请创建后再导入教师！</li>";
								}
								aspnet_UsersInRoles.Add(new YunEdu.Model.aspnet_UsersInRoles
								{
									RoleId = model2.RoleId,
									UserId = new Guid(membershipUser.ProviderUserKey.ToString()),
									ColumnID = this.modelArea1.ColumnID,
									ColumnDepth = model2.ColumnDepth,
									ColumnPath = model2.ColumnPath
								});
								this.modelMembership = this.bllMembership.GetModel(new Guid(membershipUser.ProviderUserKey.ToString()));
								this.modelMembership.ColumnID = this.modelArea1.ColumnID;
								this.modelMembership.ColumnPath = model2.ColumnPath;
								this.modelMembership.DPassword = DESEncrypt.Encrypt(text2, "t@oZh1#888~");
								this.modelMembership.IDCardNo = text;
								this.modelMembership.CName = text3;
								this.modelMembership.MobilePhone = DESEncrypt.Encrypt(text4);
								this.modelMembership.TeacherNo = text5;
								this.modelMembership.UserName = userInfos2.UserNo;
								this.bllMembership.Update(this.modelMembership);
								userInfos2.UserStatus = new int?(0);
								userInfos2.UserID = userID;
								userInfos2.IsDeleted = false;
								userInfos2.IsMinBan = false;
								userInfos2.isOrg = "0";
								userInfos2.UserInfoID = Guid.NewGuid();
								userInfos.Add(userInfos2);
								userInfos_Teacher2.UserID = userID;
								userInfos_Teacher2.IsGetZGZ = false;
								userInfos_Teacher2.GetZGZTime = SqlDateTime.MinValue.Value.ToString();
								userInfos_Teacher2.ZGZNo = "";
								userInfos_Teacher2.IsHeadteacher = false;
								userInfos_Teacher2.AsHeadteacherTime = new DateTime?(SqlDateTime.MinValue.Value);
								userInfos_Teacher2.IsSuperTeacher = false;
								userInfos_Teacher2.AsSuperTeacherTime = new DateTime?(SqlDateTime.MinValue.Value);
								userInfos_Teacher2.CurrentTeachingPeriod = "";
								userInfos_Teacher2.MainTeachingSubject = "";
								userInfos_Teacher2.OtherTeachingSubject = "";
								userInfos_Teacher2.JobTitleID = 0;
								userInfos_Teacher2.JobEmployTime = new DateTime?(SqlDateTime.MinValue.Value);
								userInfos_Teacher2.ComputerRank = "";
								userInfos_Teacher2.IsDelete = false;
								userInfos_Teacher2.LastEditDate = DateTime.Now;
								userInfos_Teacher2.PinJobTitleTime = new DateTime?(SqlDateTime.MinValue.Value);
								userInfos_Teacher2.PinJobTtileId = new int?(0);
								userInfos_Teacher2.JobTitleTime = new DateTime?(SqlDateTime.MinValue.Value);
								userInfos_Teacher.Add(userInfos_Teacher2);
								this.ImportDetp(deptName, parentDept, text5);
								stringBuilder.Append(string.Concat(new string[]
								{
									"<li><span style=\"color:green\">教师编号：",
									userInfos2.UserNo,
									" 教师姓名：",
									userInfos2.TName,
									" 添加成功！</span></li>"
								}));
								goto IL_CB3;
							}
							catch (Exception)
							{
								goto IL_CB3;
							}
						}
						stringBuilder.Append(string.Concat(new string[]
						{
							"<li>姓名：",
							dt.Rows[i][0].ToString(),
							",身份证号:",
							dt.Rows[i][1].ToString(),
							" 非法，请确认！</li>"
						}));
					}
					IL_CB3:;
				}
				return stringBuilder.ToString();
			}
			return "<li>所属学校或单位不存在！</li>";
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x0005A874 File Offset: 0x00058A74
		private void ImportDetp(string _deptName, string _parentDept, string _teacherNo)
		{
			YunEdu.Model.JC_Department jc_Department = new YunEdu.Model.JC_Department();
			int num = 0;
			if (!string.IsNullOrEmpty(_deptName))
			{
				if (!string.IsNullOrEmpty(_parentDept))
				{
					DataTable dataTable = this.bllDept.GetList(string.Format("DeptName='{0}' and ColumnId={1}", _parentDept, this.hdSchoolId.Value)).Tables[0];
					if (dataTable.Rows.Count != 0)
					{
						num = this.bllDept.DataTableToList(dataTable)[0].ID;
					}
					else
					{
						YunEdu.Model.JC_Department jc_Department2 = new YunEdu.Model.JC_Department();
						jc_Department2.ColumnId = new int?(this.modelArea1.ColumnID);
						jc_Department2.Columnpath = this.modelArea1.ColumnPath;
						jc_Department2.ParentId = new int?(0);
						jc_Department2.DeptName = _parentDept;
						jc_Department2.OrderId = new int?(0);
						jc_Department2.ChildsNum = new int?(0);
						this.bllDept.Add(jc_Department2, ref num);
					}
				}
				else
				{
					num = 0;
				}
				DataTable dataTable2 = this.bllDept.GetList(string.Format("DeptName='{0}' and ColumnId={1} and ParentId='{2}'", _deptName, this.hdSchoolId.Value, num)).Tables[0];
				if (dataTable2.Rows.Count == 0)
				{
					int id = 0;
					jc_Department = new YunEdu.Model.JC_Department();
					jc_Department.ColumnId = new int?(this.modelArea1.ColumnID);
					jc_Department.Columnpath = this.modelArea1.ColumnPath;
					jc_Department.ParentId = new int?(num);
					jc_Department.DeptName = _deptName;
					jc_Department.OrderId = new int?(0);
					jc_Department.ChildsNum = new int?(0);
					if (this.bllDept.Add(jc_Department, ref id))
					{
						jc_Department = this.bllDept.GetModel(id);
					}
				}
				else
				{
					jc_Department = this.bllDept.DataTableToList(dataTable2)[0];
				}
				this.modelTeacherDept.DeptId = new int?(jc_Department.ID);
				this.modelTeacherDept.DeptPath = jc_Department.DeptPath;
				this.modelTeacherDept.TeacherNo = _teacherNo;
				this.modelTeacherDept.LastEditBy = new Guid(base.UserId);
				this.modelTeacherDept.LastEditDate = new DateTime?(DateTime.Now);
				this.modelTeacherDept.SchoolColumnID = new int?(base.modelAreaUser.ColumnID);
				this.modelTeacherDept.SchoolColumnPath = base.modelAreaUser.ColumnPath;
				if (this.bllTeacherDept.GetList(string.Format(" DeptId={0} and TeacherNo='{1}'", jc_Department.ID, _teacherNo)).Tables[0].Rows.Count == 0)
				{
					this.bllTeacherDept.Add(this.modelTeacherDept);
				}
			}
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x0005AB08 File Offset: 0x00058D08
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			YunEdu.BLL.UserInfos userInfos = new YunEdu.BLL.UserInfos();
			YunEdu.Model.UserInfos userInfos2 = new YunEdu.Model.UserInfos();
			YunEdu.BLL.BM_Areas bm_Areas = new YunEdu.BLL.BM_Areas();
			if (!this.hdSchoolId.Value.Equals("0") && !this.hdSchoolId.Value.Equals(""))
			{
				StringBuilder stringBuilder = new StringBuilder();
				YunEdu.BLL.UserInfos_Teacher userInfos_Teacher = new YunEdu.BLL.UserInfos_Teacher();
				YunEdu.Model.UserInfos_Teacher userInfos_Teacher2 = new YunEdu.Model.UserInfos_Teacher();
				YunEdu.Model.BM_Areas bm_Areas2 = new YunEdu.Model.BM_Areas();
				bm_Areas2 = bm_Areas.GetModel(int.Parse(this.hdSchoolId.Value));
				Regex regex = new Regex("(^\\d{15}$)|(^\\d{17}([0-9]|X|x)$)");
				string text = this.txtCardId.Text.Trim().ToUpper();
				Random random = new Random();
				if (regex.IsMatch(text) && PageValidate.CheckIDCard(text))
				{
					DataTable dataTable = new YunEdu.BLL.aspnet_Membership().GetList("IDCardNo='" + text.ToUpper() + "'").Tables[0];
					if (dataTable != null && dataTable.Rows.Count > 0)
					{
						stringBuilder.Append("<li>身份证号已存在！</li>");
					}
					else
					{
						string text2;
						if (this.chkIsRndPwd.Checked)
						{
							text2 = random.Next(111111, 999999).ToString();
						}
						else
						{
							text2 = this.txtInitPwd.Text.Trim();
						}
						string text3 = this.txtUserName.Text.Trim();
						DataSet model;
						if (bm_Areas2 != null)
						{
							model = GetRecordByPageOrder.GetModel("UserInfos", "max(UserNo)", "userno like '" + bm_Areas2.UserName + "%'", null);
						}
						else
						{
							model = GetRecordByPageOrder.GetModel("UserInfos", "max(UserNo)", "ColumnPath ='" + DESEncrypt.Decrypt(base.Request.Cookies["ColumnPath"].Value) + "'", null);
						}
						long num;
						if (model.Tables[0].Rows[0][0].ToString() != "")
						{
							num = long.Parse(model.Tables[0].Rows[0][0].ToString()) + 1L;
						}
						else
						{
							num = long.Parse(bm_Areas2.UserName + "0001");
						}
						string text4 = num.ToString();
						MembershipUser membershipUser = Membership.GetUser(text4);
						if (membershipUser == null)
						{
							YunEdu.BLL.aspnet_UsersInRoles aspnet_UsersInRoles = new YunEdu.BLL.aspnet_UsersInRoles();
							YunEdu.BLL.aspnet_Roles aspnet_Roles = new YunEdu.BLL.aspnet_Roles();
							YunEdu.Model.aspnet_Roles model2 = aspnet_Roles.GetModel(AdminCommonJC.ApplicationId, "Teacher", bm_Areas2.ColumnID);
							YunEdu.Model.aspnet_UsersInRoles aspnet_UsersInRoles2 = new YunEdu.Model.aspnet_UsersInRoles();
							if (model2 == null)
							{
								stringBuilder.Append("<li>当前区域没有教师角色！</li>");
								this.lblMessage.Text = stringBuilder.ToString();
								return;
							}
							membershipUser = Membership.CreateUser(text4, text2);
							Guid userID = new Guid(membershipUser.ProviderUserKey.ToString());
							aspnet_UsersInRoles2.RoleId = model2.RoleId;
							aspnet_UsersInRoles2.UserId = new Guid(membershipUser.ProviderUserKey.ToString());
							aspnet_UsersInRoles2.ColumnID = bm_Areas2.ColumnID;
							aspnet_UsersInRoles2.ColumnDepth = model2.ColumnDepth;
							aspnet_UsersInRoles2.ColumnPath = model2.ColumnPath;
							aspnet_UsersInRoles.Add(aspnet_UsersInRoles2);
							this.modelMembership = this.bllMembership.GetModel(new Guid(membershipUser.ProviderUserKey.ToString()));
							this.modelMembership.ColumnID = bm_Areas2.ColumnID;
							this.modelMembership.ColumnPath = model2.ColumnPath;
							this.modelMembership.IDCardNo = text;
							this.modelMembership.UserName = text4;
							this.modelMembership.CName = text3;
							this.modelMembership.TeacherNo = text4;
							this.modelMembership.DPassword = DESEncrypt.Encrypt(text2, "t@oZh1#888~");
							this.bllMembership.Update(this.modelMembership);
							userInfos2 = new YunEdu.Model.UserInfos();
							userInfos2.UserNo = num.ToString();
							userInfos2.TName = text3;
							if (bm_Areas2 != null)
							{
								userInfos2.ColumnPath = bm_Areas2.ColumnPath;
								userInfos2.ColumnId = bm_Areas2.ColumnID;
							}
							else
							{
								userInfos2.ColumnPath = "";
								userInfos2.ColumnId = 0;
							}
							userInfos2.CengYongMing = "";
							userInfos2.NameQuanPin = StringToPinyin.Convert(text3).ToLower();
							userInfos2.Sex = "";
							userInfos2.NewCardId = text;
							if (text.Length == 18)
							{
								userInfos2.Birthday = string.Concat(new object[]
								{
									text.Substring(7, 4),
									'-',
									text.Substring(11, 2),
									'-',
									text.Substring(13, 2)
								});
							}
							else if (text.Length == 15)
							{
								userInfos2.Birthday = string.Concat(new object[]
								{
									"19",
									text.Substring(7, 2),
									'-',
									text.Substring(9, 2),
									'-',
									text.Substring(11, 2)
								});
							}
							else
							{
								userInfos2.Birthday = "";
							}
							userInfos2.Birthday = "";
							userInfos2.NationalID = 0;
							userInfos2.PoliticalID = 0;
							userInfos2.NativeID = "";
							userInfos2.UserPhoto = "/UpLoad/pics/photo_default.gif";
							userInfos2.IdCard = DESEncrypt.Encrypt(text);
							userInfos2.Email = "";
							userInfos2.WorkingTime = new DateTime?(SqlDateTime.MinValue.Value);
							userInfos2.QualificationID = 0;
							userInfos2.GraduateSchool = "";
							userInfos2.GraduateTime = new DateTime?(SqlDateTime.MinValue.Value);
							userInfos2.MajorName = "";
							userInfos2.OtherQualificationID = new int?(0);
							userInfos2.OtherQualificationGetWay = new int?(0);
							userInfos2.DegreeID = 0;
							userInfos2.UserTypeID = 1;
							userInfos2.UserTypeName = "";
							userInfos2.AsCurrentJobTime = new DateTime?(SqlDateTime.MinValue.Value);
							userInfos2.IsGetHeadmasterZGZ = new bool?(false);
							userInfos2.GetHeadmasterZGZTime = new DateTime?(SqlDateTime.MinValue.Value);
							userInfos2.HeadmasterCultivateCollege = "";
							userInfos2.IsGetHeadmasterAdvanceCultivateHGZ = new bool?(false);
							userInfos2.GetHeadmasterAdvanceCultivateHGZTime = new DateTime?(SqlDateTime.MinValue.Value);
							userInfos2.HeadmasterAdvanceCultivateCollege = "";
							userInfos2.IsPassSchool = false;
							userInfos2.SchoolPassBy = new Guid(base.MyUser.ProviderUserKey.ToString());
							userInfos2.SchoolPassTime = new DateTime?(SqlDateTime.MinValue.Value);
							userInfos2.SchoolPassComments = "";
							userInfos2.IsPassCounty = false;
							userInfos2.CountyPassBy = new Guid(base.MyUser.ProviderUserKey.ToString());
							userInfos2.CountyPassTime = new DateTime?(SqlDateTime.MinValue.Value);
							userInfos2.CountyPassComments = "";
							userInfos2.IsPassCity = false;
							userInfos2.CityPassBy = new Guid(base.MyUser.ProviderUserKey.ToString());
							userInfos2.CitylPassTime = new DateTime?(SqlDateTime.MinValue.Value);
							userInfos2.CityPassComments = "";
							userInfos2.IsPassProvince = false;
							userInfos2.ProvincePassBy = new Guid(base.MyUser.ProviderUserKey.ToString());
							userInfos2.ProvincePassTime = new DateTime?(SqlDateTime.MinValue.Value);
							userInfos2.ProvincePassComments = "";
							userInfos2.IsDelete = false;
							userInfos2.LastEditBy = new Guid(base.MyUser.ProviderUserKey.ToString());
							userInfos2.LastEditDate = DateTime.Now;
							userInfos2.UserPwd = DESEncrypt.Encrypt(text2);
							userInfos2.isOrg = "0";
							userInfos2.StudyDegreeID = new int?(0);
							userInfos2.StudyQualificationID = new int?(0);
							userInfos2.TeachingSubject = "";
							userInfos2.SubjectHeader = "0";
							userInfos2.EliteTeacher = "0";
							userInfos2.GPNCTeacher = false;
							userInfos2.MBZZTeacher = false;
							userInfos2.TGTeacher = false;
							userInfos2.IsEnabledEdit = new bool?(true);
							userInfos2.LastGraduateSchool = "";
							userInfos2.LastGraduateTime = new DateTime?(SqlDateTime.MinValue.Value);
							userInfos2.LastMajorName = "";
							userInfos2.ZGZType = "0";
							userInfos2.FirstDegreeID = new int?(0);
							userInfos2.UserStatus = new int?(0);
							userInfos2.UserID = userID;
							userInfos2.IsDeleted = false;
							userInfos2.IsMinBan = false;
							userInfos2.UserInfoID = Guid.NewGuid();
							userInfos.Add(userInfos2);
							userInfos_Teacher2.UserID = userID;
							userInfos_Teacher2.IsGetZGZ = false;
							userInfos_Teacher2.GetZGZTime = "";
							userInfos_Teacher2.ZGZNo = "";
							userInfos_Teacher2.IsHeadteacher = false;
							userInfos_Teacher2.AsHeadteacherTime = new DateTime?(SqlDateTime.MinValue.Value);
							userInfos_Teacher2.IsSuperTeacher = false;
							userInfos_Teacher2.AsSuperTeacherTime = new DateTime?(SqlDateTime.MinValue.Value);
							userInfos_Teacher2.CurrentTeachingPeriod = "";
							userInfos_Teacher2.MainTeachingSubject = "";
							userInfos_Teacher2.OtherTeachingSubject = "";
							userInfos_Teacher2.JobTitleID = 0;
							userInfos_Teacher2.JobEmployTime = new DateTime?(SqlDateTime.MinValue.Value);
							userInfos_Teacher2.ComputerRank = "";
							userInfos_Teacher2.IsDelete = false;
							userInfos2.LastEditBy = new Guid(base.MyUser.ProviderUserKey.ToString());
							userInfos_Teacher2.LastEditDate = DateTime.Now;
							userInfos_Teacher2.PinJobTitleTime = new DateTime?(SqlDateTime.MinValue.Value);
							userInfos_Teacher2.PinJobTtileId = new int?(0);
							userInfos_Teacher2.JobTitleTime = new DateTime?(SqlDateTime.MinValue.Value);
							userInfos_Teacher.Add(userInfos_Teacher2);
							stringBuilder.Append(string.Concat(new string[]
							{
								"<li><span style=\"color:green;\">教师姓名：",
								userInfos2.TName,
								" 身份证号：",
								text,
								"，成功导入！</span></li>"
							}));
						}
						else
						{
							userInfos2 = userInfos.GetModelByUserId(new Guid(membershipUser.ProviderUserKey.ToString()));
							if (userInfos2 != null)
							{
								stringBuilder.Append(string.Concat(new string[]
								{
									"<li>用户添加失败，教师编号：",
									userInfos2.UserNo,
									"的用户已经存在，姓名：",
									userInfos2.TName,
									"，可能是因为单位调动造成，请与管理员联系确认！</li>"
								}));
							}
							else
							{
								stringBuilder.Append("<li>用户添加失败，新生成的教师编号" + text4 + "已经存在于用户表中，但没有任何教师信息，已经删除，请重新添加一次即可！</li>");
								new YunEdu.BLL.aspnet_Users().Delete(AdminCommonJC.ApplicationName, new Guid(membershipUser.ProviderUserKey.ToString()));
							}
						}
					}
				}
				else
				{
					stringBuilder.Append(string.Concat(new string[]
					{
						"<li>姓名：",
						this.txtUserName.Text.Trim(),
						",身份证号:",
						text,
						" 非法，请确认！</li>"
					}));
				}
				this.lblMessage.Text = stringBuilder.ToString();
				return;
			}
			MessageBox.Show(this.Page, "请选择学校!");
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x0005B640 File Offset: 0x00059840
		protected void btnDownloadTeacher_Click(object sender, EventArgs e)
		{
			base.Response.Clear();
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("教师模板.xls", Encoding.UTF8));
			string filename = base.Server.MapPath("/Admin/teacher_infos/template/教师模板.xls");
			base.Response.TransmitFile(filename);
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x0005B6B0 File Offset: 0x000598B0
		private void SyncAddDeptToOtherSystem(YunEdu.Model.JC_Department model)
		{
			if (string.IsNullOrEmpty(this.siteApiUrl))
			{
				this.model_oauth_config = this.bll_oauth_config.GetModelByDomain(base.Request.Url.Authority.ToLower());
				if (this.model_oauth_config != null)
				{
					YunEdu.BLL.OAuth_WebSites oauth_WebSites = new YunEdu.BLL.OAuth_WebSites();
					DataSet list = oauth_WebSites.GetList("ConfigID='" + this.model_oauth_config.ConfigID + "' and SiteName='JCJS'");
					if (list.Tables[0].Rows.Count > 0)
					{
						YunEdu.Model.OAuth_WebSites oauth_WebSites2 = oauth_WebSites.DataTableToList(list.Tables[0])[0];
						this.siteApiUrl = oauth_WebSites2.SiteDomain;
						this.siteId = oauth_WebSites2.WebSiteID;
						var value = new
						{
							oauth_WebSites2.AppKey,
							oauth_WebSites2.AppSecret
						};
						this.jcjs_access_token = DESEncrypt.Encrypt(JsonConvert.SerializeObject(value), "Xue@Yun%66");
					}
				}
			}
			if (this.siteApiUrl != "")
			{
				string url = this.siteApiUrl + (this.siteApiUrl.EndsWith("/") ? "" : "/") + "api/Dept.ashx?action=add&access_token=" + this.jcjs_access_token;
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("DeptName", model.DeptName);
				dictionary.Add("ParentName", (model.ParentId.Value == 0) ? "0" : this.bllDept.GetModel(model.ParentId.Value).DeptName);
				dictionary.Add("ColumnId", model.ColumnId);
				dictionary.Add("Columnpath", model.Columnpath);
				dictionary.Add("DeptPhone", model.DeptPhone);
				dictionary.Add("DeptDesc", model.DeptDesc);
				dictionary.Add("OrderId", model.OrderId);
				try
				{
					CommonHttpUtility.HttpPost<string>(url, JsonConvert.SerializeObject(dictionary));
				}
				catch (Exception)
				{
				}
			}
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x0005B8CC File Offset: 0x00059ACC
		private void SyncAddUserToOtherSystem(string deptName, YunEdu.Model.aspnet_Membership model)
		{
			if (string.IsNullOrEmpty(this.siteApiUrl))
			{
				this.model_oauth_config = this.bll_oauth_config.GetModelByDomain(base.Request.Url.Authority.ToLower());
				if (this.model_oauth_config != null)
				{
					YunEdu.BLL.OAuth_WebSites oauth_WebSites = new YunEdu.BLL.OAuth_WebSites();
					DataSet list = oauth_WebSites.GetList("ConfigID='" + this.model_oauth_config.ConfigID + "' and SiteName='JCJS'");
					if (list.Tables[0].Rows.Count > 0)
					{
						YunEdu.Model.OAuth_WebSites oauth_WebSites2 = oauth_WebSites.DataTableToList(list.Tables[0])[0];
						this.siteApiUrl = oauth_WebSites2.SiteDomain;
						this.siteId = oauth_WebSites2.WebSiteID;
						var value = new
						{
							oauth_WebSites2.AppKey,
							oauth_WebSites2.AppSecret
						};
						this.jcjs_access_token = DESEncrypt.Encrypt(JsonConvert.SerializeObject(value), "Xue@Yun%66");
					}
				}
			}
			if (this.siteApiUrl != "")
			{
				string url = this.siteApiUrl + (this.siteApiUrl.EndsWith("/") ? "" : "/") + "api/User.ashx?action=add&access_token=" + this.jcjs_access_token;
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("ColumnId", model.ColumnID);
				dictionary.Add("ColumnPath", model.ColumnPath);
				dictionary.Add("DeptName", deptName);
				dictionary.Add("CName", model.CName);
				dictionary.Add("MobilePhone", (!string.IsNullOrEmpty(model.MobilePhone)) ? DESEncrypt.Decrypt(model.MobilePhone) : "");
				dictionary.Add("Role", CodeTable.AdminRoleLevel.Teacher);
				try
				{
					ApiResult apiResult = CommonHttpUtility.HttpPost<ApiResult>(url, JsonConvert.SerializeObject(dictionary));
					if (apiResult.code == 0)
					{
						YunEdu.BLL.UserMapping userMapping = new YunEdu.BLL.UserMapping();
						userMapping.Add(new YunEdu.Model.UserMapping
						{
							UserId = model.UserId,
							MapUserId = apiResult.data,
							WebSiteID = this.siteId,
							CreateTime = new DateTime?(DateTime.Now)
						});
					}
				}
				catch (Exception)
				{
				}
			}
		}

		// Token: 0x0400098D RID: 2445
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400098E RID: 2446
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400098F RID: 2447
		private YunEdu.BLL.aspnet_Membership bllMembership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04000990 RID: 2448
		private YunEdu.Model.aspnet_Membership modelMembership = new YunEdu.Model.aspnet_Membership();

		// Token: 0x04000991 RID: 2449
		private YunEdu.BLL.JC_Department bllDept = new YunEdu.BLL.JC_Department();

		// Token: 0x04000992 RID: 2450
		private YunEdu.Model.BM_Areas modelArea1 = new YunEdu.Model.BM_Areas();

		// Token: 0x04000993 RID: 2451
		private YunEdu.BLL.JC_TeacherDept bllTeacherDept = new YunEdu.BLL.JC_TeacherDept();

		// Token: 0x04000994 RID: 2452
		private YunEdu.Model.JC_TeacherDept modelTeacherDept = new YunEdu.Model.JC_TeacherDept();

		// Token: 0x04000995 RID: 2453
		private YunEdu.BLL.OAuth_Config bll_oauth_config = new YunEdu.BLL.OAuth_Config();

		// Token: 0x04000996 RID: 2454
		private YunEdu.Model.OAuth_Config model_oauth_config;

		// Token: 0x04000997 RID: 2455
		private string siteApiUrl = string.Empty;

		// Token: 0x04000998 RID: 2456
		private string jcjs_access_token = string.Empty;

		// Token: 0x04000999 RID: 2457
		private int siteId;

		// Token: 0x0400099A RID: 2458
		protected HtmlForm form1;

		// Token: 0x0400099B RID: 2459
		protected DropDownList S1;

		// Token: 0x0400099C RID: 2460
		protected DropDownList S2;

		// Token: 0x0400099D RID: 2461
		protected DropDownList S3;

		// Token: 0x0400099E RID: 2462
		protected DropDownList ddlChildSchool;

		// Token: 0x0400099F RID: 2463
		protected HiddenField hdSchoolId;

		// Token: 0x040009A0 RID: 2464
		protected TextBox txtInitPwd;

		// Token: 0x040009A1 RID: 2465
		protected CheckBox chkIsRndPwd;

		// Token: 0x040009A2 RID: 2466
		protected Panel pnlAddNew;

		// Token: 0x040009A3 RID: 2467
		protected TextBox txtUserName;

		// Token: 0x040009A4 RID: 2468
		protected TextBox txtCardId;

		// Token: 0x040009A5 RID: 2469
		protected Button btnAdd;

		// Token: 0x040009A6 RID: 2470
		protected Panel pnlImport;

		// Token: 0x040009A7 RID: 2471
		protected FileUpload fuTeacherExcel;

		// Token: 0x040009A8 RID: 2472
		protected Button btnDownloadTeacher;

		// Token: 0x040009A9 RID: 2473
		protected Button btnDaoRu;

		// Token: 0x040009AA RID: 2474
		protected HyperLink excelUrl;

		// Token: 0x040009AB RID: 2475
		protected Label lblMessage;
	}
}
