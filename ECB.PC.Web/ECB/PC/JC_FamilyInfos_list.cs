using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Security;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200007F RID: 127
	public class JC_FamilyInfos_list : AdminCommonJC
	{
		// Token: 0x06000335 RID: 821 RVA: 0x0003CBB8 File Offset: 0x0003ADB8
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.User.Identity.IsAuthenticated;
			if (flag)
			{
				FormsAuthentication.RedirectToLoginPage();
			}
			else
			{
				bool flag2 = !base.IsPostBack;
				if (flag2)
				{
					this.Area_Class1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
					this.Area_Class1.UserId = base.UserId;
					this.Area_Class1.RoleLevel = base.RoleLevel;
					this.Area_Class1.UserName = base.UserName;
					bool flag3 = base.RoleLevel.Contains(6.ToString()) && !base.RoleLevel.Contains(4.ToString());
					if (flag3)
					{
						bool flag4 = this.Area_Class1.ClassId == "";
						if (flag4)
						{
							return;
						}
					}
					this.BindData();
				}
			}
			bool flag5 = !string.IsNullOrEmpty(base.Request.QueryString["studentId"]);
			if (flag5)
			{
				this.StudentId = this.bllStudent.GetModel(base.Request.QueryString["studentId"]).ID.ToString();
			}
		}

		// Token: 0x06000336 RID: 822 RVA: 0x0003CD08 File Offset: 0x0003AF08
		private void BindData()
		{
			base.CheckIsHistory(false);
			string strWhere = this.GetStrWhere();
			this.AspNetPager1.PageSize = int.Parse(this.ddlPageCount.SelectedValue);
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_FamilyInfos a left join JC_StudentFamily f on a.ID=f.FamilyId left join  JC_StudentInfos b  on f.StudentId=b.ID and f.StudentId IS NOT null ", strWhere, null);
			DataSet list = GetRecordByPageOrder.GetList("JC_FamilyInfos a left join JC_StudentFamily f on a.ID=f.FamilyId left join JC_StudentInfos b on f.StudentId=b.ID and f.StudentId IS NOT null\r\n            left join Site_Dictionary e on e.DictTypeId=26 and f.RelationCode=e.DictValue\r\n            left join Site_Dictionary c on c.DictTypeId=29 and a.NationCode=c.DictValue\r\n            left join Site_Dictionary d on d.DictTypeId=31 and a.CardTypeCode=d.DictValue", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.ID,a.Name,a.ColumnID,a.ColumnPath,e.DictText RelationCode,a.UserName,c.DictText NationCode,a.WorkUnit,a.CurrentAddress,a.RegisterPlace,a.TelPhone,d.DictText CardTypeCode,a.IdCardNo,a.Duty,b.StudentName,f.StudentId", strWhere, "a.id desc", null);
			this.gvFamilys.DataSource = list;
			this.gvFamilys.DataBind();
		}

		// Token: 0x06000337 RID: 823 RVA: 0x0003CDA0 File Offset: 0x0003AFA0
		private string GetStrWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("f.StudentId IS NOT NULL  and b.SchoolYear IN (SELECT x.SchoolYear FROM JC_TermInfos x WHERE x.SchoolColumnId=b.ColumnId AND IsCurrentTerm=1)");
			bool flag = base.RoleLevel.Contains(7.ToString());
			if (flag)
			{
				stringBuilder.Append(" and f.StudentId='" + base.UserId + "'");
			}
			else
			{
				bool flag2 = base.RoleLevel.Contains(8.ToString());
				if (flag2)
				{
					stringBuilder.Append(" and a.UserId='" + base.UserId + "'");
				}
				else
				{
					stringBuilder.Append(" AND a.columnID=" + base.modelAreaUser.ColumnID.ToString());
					bool flag3 = !string.IsNullOrEmpty(this.Area_Class1.GradeId);
					if (flag3)
					{
						stringBuilder.Append(" and b.GradeId='" + this.Area_Class1.GradeId + "'");
					}
					bool flag4 = !string.IsNullOrEmpty(this.Area_Class1.ClassId);
					if (flag4)
					{
						stringBuilder.Append(" and b.ClassId='" + this.Area_Class1.ClassId + "'");
					}
					bool flag5 = !string.IsNullOrEmpty(this.txtName.Text.Trim());
					if (flag5)
					{
						stringBuilder.Append(string.Concat(new string[]
						{
							" and ( b.StudentName='",
							this.txtName.Text.Trim(),
							"' or a.Name = '",
							this.txtName.Text.Trim(),
							"')"
						}));
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000338 RID: 824 RVA: 0x0003CF4C File Offset: 0x0003B14C
		protected void btnDel_Click(object sender, EventArgs e)
		{
			this.lblMessage.Text = "";
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			foreach (object obj in this.gvFamilys.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				bool flag = checkBox != null;
				if (flag)
				{
					bool @checked = checkBox.Checked;
					if (@checked)
					{
						num++;
						this.modelFamily = this.bllFamily.GetModel(new Guid(this.gvFamilys.DataKeys[gridViewRow.RowIndex][0].ToString()));
						bool flag2 = this.modelFamily != null;
						if (flag2)
						{
							bool flag3 = new YunEdu.BLL.aspnet_Users().DeleteFamily(this.modelFamily.ID, new Guid(this.gvFamilys.DataKeys[gridViewRow.RowIndex][1].ToString()));
							if (flag3)
							{
								stringBuilder.Append("<li>成功删除【" + this.modelFamily.Name + "】！</li>");
							}
						}
					}
				}
			}
			bool flag4 = num == 0;
			if (flag4)
			{
				Type type = base.GetType();
				base.ClientScript.RegisterStartupScript(type, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
			}
			this.lblMessage.Text = stringBuilder.ToString();
			this.BindData();
		}

		// Token: 0x06000339 RID: 825 RVA: 0x0003D100 File Offset: 0x0003B300
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0600033A RID: 826 RVA: 0x0003D100 File Offset: 0x0003B300
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0600033B RID: 827 RVA: 0x0003D10C File Offset: 0x0003B30C
		protected void btnImport_Click(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				bool flag = this.fupScore.PostedFile != null && this.fupScore.PostedFile.FileName.Length > 0;
				if (flag)
				{
					bool flag2 = base.Request.Cookies["UserName"] == null;
					if (flag2)
					{
						MessageBox.Show(this, "登录超时请重新！");
						return;
					}
					bool flag3;
					if (this.Area_Class1.CurrentColumnId != null)
					{
						int? currentLevel = this.Area_Class1.CurrentLevel;
						int num = 4;
						flag3 = (currentLevel.GetValueOrDefault() < num & currentLevel != null);
					}
					else
					{
						flag3 = true;
					}
					bool flag4 = flag3;
					if (flag4)
					{
						MessageBox.Show(this, "请选择学校！");
						return;
					}
					bool flag5 = !this.fupScore.HasFile;
					if (flag5)
					{
						MessageBox.Show(this, "你没有选择导入的Excel文件！");
						return;
					}
					bool flag6 = Path.GetExtension(this.fupScore.PostedFile.FileName) != ".xls";
					if (flag6)
					{
						MessageBox.Show(this, "请选择Excel文件!");
						return;
					}
					UpLoad upLoad = new UpLoad();
					UpLoad.UploadFileInfo uploadFileInfo = upLoad.UpLoadFileTemp(this.fupScore, base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
					DataTable excelData = DataToExcel.GetExcelData(uploadFileInfo.AbsolutePath);
					stringBuilder.Append(this.ImportFimaly(excelData));
					this.BindData();
				}
				else
				{
					MessageBox.Show(this, "请选择Excel文件!");
				}
			}
			catch (Exception ex)
			{
				stringBuilder.Append("<li  style='color:red;'>文件内容格式不正确，请按照模板进行填写！或者请检查导入的Excel是否2003版本 " + ex.Message + "</li>");
			}
			this.lblMessage.Text = stringBuilder.ToString();
		}

		// Token: 0x0600033C RID: 828 RVA: 0x0003D2E0 File Offset: 0x0003B4E0
		private string ImportFimaly(DataTable dt)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = string.Empty;
			bool flag = dt.Columns.Contains("学生姓名") && dt.Columns.Contains("班级") && dt.Columns.Contains("用户名") && dt.Columns.Contains("家庭成员姓名");
			if (flag)
			{
				DataTable dataTable = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId = 26").Tables[0];
				DataTable dtPaymentModule = new YunEdu.BLL.Payment_Module().GetList("IsEnable=1 and IsTry=1 ").Tables[0];
				for (int i = 0; i < dt.Rows.Count; i++)
				{
					YunEdu.BLL.JC_StudentInfos jc_StudentInfos = this.bllStudent;
					string[] array = new string[6];
					array[0] = "StudentName='";
					int num = 1;
					object obj = dt.Rows[i]["学生姓名"];
					array[num] = ((obj != null) ? obj.ToString() : null);
					array[2] = "' AND UserName='";
					int num2 = 3;
					object obj2 = dt.Rows[i]["用户名"];
					array[num2] = ((obj2 != null) ? obj2.ToString() : null);
					array[4] = "' and ColumnId=";
					array[5] = this.Area_Class1.CurrentColumnId.Value.ToString();
					DataTable dataTable2 = jc_StudentInfos.GetList(string.Concat(array)).Tables[0];
					bool flag2 = dataTable2.Rows.Count > 0 && !string.IsNullOrEmpty(dt.Rows[i]["家庭成员姓名"].ToString());
					if (flag2)
					{
						this.modelStudent = this.bllStudent.GetModel(new Guid(dataTable2.Rows[0]["ID"].ToString()));
						StringBuilder stringBuilder2 = new StringBuilder();
						string[] array2 = dt.Rows[i]["家庭成员联系电话"].ToString().Replace(",,", ",").Split(new char[]
						{
							','
						});
						string[] array3 = dt.Rows[i]["家庭成员关系"].ToString().Replace(",,", ",").Split(new char[]
						{
							','
						});
						int num3 = 0;
						string text2 = "";
						string telPhone = "";
						string[] array4 = dt.Rows[i]["家庭成员姓名"].ToString().Split(new char[]
						{
							','
						});
						int j = 0;
						while (j < array4.Length)
						{
							string text3 = array4[j];
							bool flag3 = !string.IsNullOrEmpty(text3);
							if (!flag3)
							{
								goto IL_7B0;
							}
							bool flag4 = array2.Length != 0 && array2[0] != "" && (array2.Length <= num3 || !PageValidate.IsMobilePhone(array2[num3]));
							if (!flag4)
							{
								bool flag5 = array2.Length != 0 && array2[0] != "";
								if (flag5)
								{
									telPhone = array2[num3];
								}
								bool flag6 = array3.Length != 0 && array3[0] != "";
								if (flag6)
								{
									DataRow[] array5 = dataTable.Select("DictText='" + array3[num3] + "'");
									bool flag7 = array3.Length <= num3 || array5.Length == 0;
									if (flag7)
									{
										stringBuilder.AppendLine(string.Concat(new string[]
										{
											"Excel第",
											(i + 2).ToString(),
											"行：[家庭成员关系]",
											array3[num3],
											"不存在！"
										}));
										goto IL_7B7;
									}
									bool flag8 = array5.Length != 0;
									if (flag8)
									{
										text2 = array5[0]["DictValue"].ToString();
									}
								}
								DataTable dataTable3 = this.bllFamily.GetListByStudentId("StudentId='" + this.modelStudent.ID.ToString() + "' and UserId is not null").Tables[0];
								DataTable dataTable4 = this.bllFamily.GetListByStudentId(string.Concat(new string[]
								{
									"StudentId='",
									this.modelStudent.ID.ToString(),
									"' AND Name='",
									text3,
									"'"
								})).Tables[0];
								bool flag9 = dataTable3.Rows.Count < 2;
								if (flag9)
								{
									bool flag10 = dataTable4.Rows.Count > 0;
									if (flag10)
									{
										bool flag11 = new Guid(dataTable4.Rows[0]["UserId"].ToString()) == Guid.Empty;
										if (flag11)
										{
											text = this.AddUser(dtPaymentModule, stringBuilder, i, true, text2);
											bool flag12 = !string.IsNullOrEmpty(text);
											if (flag12)
											{
												MessageBox.Show(this, text);
												break;
											}
										}
										else
										{
											bool flag13 = this.bllFamily.GetRecordStuFamily(string.Format("StudentId='{0}' AND FamilyId='{1}'", this.modelStudent.ID, new Guid(dataTable4.Rows[0]["ID"].ToString()))) == 0;
											if (flag13)
											{
												this.bllFamily.AddStuFamily(this.modelStudent.ID, new Guid(dataTable4.Rows[0]["ID"].ToString()), text2);
											}
										}
									}
									else
									{
										bool flag14 = array2.Length != 0 && array2[0] != "";
										if (flag14)
										{
											DataTable dataTable5 = new YunEdu.BLL.aspnet_Membership().GetList("MobilePhone='" + DESEncrypt.Encrypt(array2[num3]) + "'").Tables[0];
											bool flag15 = dataTable5.Rows.Count != 0;
											if (flag15)
											{
												stringBuilder.AppendLine(string.Concat(new string[]
												{
													"Excel第",
													(i + 2).ToString(),
													"行：[家庭成员联系电话] , 添加失败！手机号",
													array2[num3],
													"已存在。"
												}));
												goto IL_7B7;
											}
										}
										this.modelFamily = new YunEdu.Model.JC_FamilyInfos();
										this.modelFamily.TelPhone = telPhone;
										this.modelFamily.Name = text3;
										this.modelFamily.ColumnID = this.modelStudent.ColumnId;
										this.modelFamily.ColumnPath = this.modelStudent.ColumnPath;
										this.modelFamily.UserName = dt.Rows[i]["用户名"].ToString() + (dataTable3.Rows.Count + 1).ToString();
										this.modelFamily.RelationCode = text2;
										this.modelFamily.RelationInfo = text2;
										text = this.AddUser(dtPaymentModule, stringBuilder, i, false, text2);
										bool flag16 = !string.IsNullOrEmpty(text);
										if (flag16)
										{
											MessageBox.Show(this, text);
											break;
										}
									}
								}
								else
								{
									bool flag17 = dataTable3.Rows.Count > 1;
									if (flag17)
									{
										stringBuilder.AppendLine(string.Concat(new string[]
										{
											"Excel第",
											(i + 2).ToString(),
											"行：[家庭成员]",
											text3,
											" , 添加失败！家庭成员已存在两个 , 不能在增加了。"
										}));
										goto IL_7B7;
									}
								}
								goto IL_7B0;
							}
							stringBuilder.AppendLine(string.Concat(new string[]
							{
								"Excel第",
								(i + 2).ToString(),
								"行：[家庭成员]",
								text3,
								" ,手机号无效！"
							}));
							IL_7B7:
							j++;
							continue;
							IL_7B0:
							num3++;
							goto IL_7B7;
						}
					}
					else
					{
						bool flag18 = string.IsNullOrEmpty(dt.Rows[i]["家庭成员姓名"].ToString());
						if (flag18)
						{
							stringBuilder.AppendLine("Excel第" + (i + 2).ToString() + "行：[家庭成员姓名] , 不能为空！");
						}
						else
						{
							StringBuilder stringBuilder3 = stringBuilder;
							string[] array6 = new string[7];
							array6[0] = "Excel第";
							array6[1] = (i + 2).ToString();
							array6[2] = "行：[";
							int num4 = 3;
							object obj3 = dt.Rows[i]["用户名"];
							array6[num4] = ((obj3 != null) ? obj3.ToString() : null);
							array6[4] = "]、[";
							int num5 = 5;
							object obj4 = dt.Rows[i]["学生姓名"];
							array6[num5] = ((obj4 != null) ? obj4.ToString() : null);
							array6[6] = "] , 未找到信息";
							stringBuilder3.AppendLine(string.Concat(array6));
						}
					}
				}
				bool flag19 = string.IsNullOrEmpty(stringBuilder.ToString());
				if (flag19)
				{
					stringBuilder.AppendLine("<li style='color:red;'>导入成功！</li>");
				}
			}
			else
			{
				stringBuilder.AppendLine("<li style='color:red;'>请确保列名存在[学生姓名]、[班级]、[用户名]、[家庭成员姓名]、[家庭成员关系]、[家庭成员联系电话]、[接收短信手机]</li>");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600033D RID: 829 RVA: 0x0003DBF4 File Offset: 0x0003BDF4
		private bool AddTryModule(DataTable dtPaymentModule)
		{
			bool result = false;
			DataTable dataTable = this.bllTryModule.GetList("UserId='" + this.modelFamily.UserId.ToString() + "'").Tables[0];
			foreach (object obj in dtPaymentModule.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				DataView defaultView = dataTable.DefaultView;
				string str = "ModuleId='";
				object obj2 = dataRow["Id"];
				defaultView.RowFilter = str + ((obj2 != null) ? obj2.ToString() : null) + "'";
				bool flag = dataTable.DefaultView.Count == 0;
				if (flag)
				{
					this.modelTryModule = new YunEdu.Model.SMS_TryModule();
					this.modelTryModule.ColumnId = this.modelFamily.ColumnID;
					this.modelTryModule.ColumnPath = this.modelFamily.ColumnPath;
					this.modelTryModule.UserId = this.modelFamily.UserId;
					this.modelTryModule.ModuleId = new Guid(dataRow["Id"].ToString());
					this.modelTryModule.TryTimes = new int?(string.IsNullOrEmpty(dataRow["TryTimes"].ToString()) ? 0 : ((int)dataRow["TryTimes"]));
					this.modelTryModule.TryUsedTimes = new int?(0);
					this.modelTryModule.TryStartTime = new DateTime?(DateTime.Now);
					YunEdu.Model.SMS_TryModule sms_TryModule = this.modelTryModule;
					DateTime now = DateTime.Now;
					sms_TryModule.TryEndTime = new DateTime?(now.AddDays((double)(string.IsNullOrEmpty(dataRow["TryDays"].ToString()) ? 0 : ((int)dataRow["TryDays"]))));
					result = this.bllTryModule.Add(this.modelTryModule);
				}
				else
				{
					DataTable dataTable2 = dataTable.DefaultView.ToTable();
					string[] array = new string[5];
					array[0] = "TryStartTime <= '";
					int num = 1;
					DateTime now = DateTime.Now;
					array[num] = now.ToString();
					array[2] = "' and TryEndTime >='";
					int num2 = 3;
					now = DateTime.Now;
					array[num2] = now.ToString();
					array[4] = "'";
					bool flag2 = dataTable2.Select(string.Concat(array)).Count<DataRow>() == 0;
					if (flag2)
					{
						this.modelTryModule = this.bllTryModule.GetModel(new Guid(dataTable.DefaultView.ToTable().Rows[0]["Id"].ToString()));
						this.modelTryModule.TryTimes = new int?(string.IsNullOrEmpty(dataRow["TryTimes"].ToString()) ? 0 : ((int)dataRow["TryTimes"]));
						this.modelTryModule.TryUsedTimes = new int?(0);
						this.modelTryModule.TryStartTime = new DateTime?(DateTime.Now);
						YunEdu.Model.SMS_TryModule sms_TryModule2 = this.modelTryModule;
						now = DateTime.Now;
						sms_TryModule2.TryEndTime = new DateTime?(now.AddDays((double)(string.IsNullOrEmpty(dataRow["TryDays"].ToString()) ? 0 : ((int)dataRow["TryDays"]))));
						result = this.bllTryModule.Update(this.modelTryModule);
					}
				}
			}
			return result;
		}

		// Token: 0x0600033E RID: 830 RVA: 0x0003DF98 File Offset: 0x0003C198
		private string AddUser(DataTable dtPaymentModule, StringBuilder sbResultText, int i, bool _actionUpdate, string RelationCode)
		{
			string result = string.Empty;
			string text = "123456";
			DataTable dataTable = new YunEdu.BLL.aspnet_Users().GetList("UserName='" + this.modelFamily.UserName + "'").Tables[0];
			bool flag = dataTable.Rows.Count > 0;
			if (flag)
			{
				YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(new Guid(dataTable.Rows[0]["UserId"].ToString()));
				YunEdu.BLL.aspnet_UsersInRoles aspnet_UsersInRoles = new YunEdu.BLL.aspnet_UsersInRoles();
				string str = "UserId='";
				object obj = dataTable.Rows[0]["UserId"];
				DataTable dataTable2 = aspnet_UsersInRoles.GetList(str + ((obj != null) ? obj.ToString() : null) + "'").Tables[0];
				bool flag2 = model == null;
				if (flag2)
				{
					new YunEdu.BLL.aspnet_Users().Delete(AdminCommonJC.ApplicationName, new Guid(dataTable.Rows[0]["UserId"].ToString()));
				}
				else
				{
					bool flag3 = dataTable2.Rows.Count == 0;
					if (flag3)
					{
						new YunEdu.BLL.aspnet_Users().Delete(AdminCommonJC.ApplicationName, new Guid(dataTable.Rows[0]["UserId"].ToString()));
					}
					else
					{
						bool flag4 = this.bllFamily.GetRecordCount("UserName='" + this.modelFamily.UserName + "'") == 0;
						if (flag4)
						{
							new YunEdu.BLL.aspnet_Users().Delete(AdminCommonJC.ApplicationName, new Guid(dataTable.Rows[0]["UserId"].ToString()));
						}
						else
						{
							sbResultText.AppendLine(string.Concat(new string[]
							{
								"Excel第",
								(i + 2).ToString(),
								"行：[家庭成员姓名] [",
								this.modelFamily.Name,
								"], 添加失败！用户名",
								this.modelFamily.UserName,
								"已存在。"
							}));
						}
					}
				}
			}
			try
			{
				MembershipUser membershipUser = Membership.CreateUser(this.modelFamily.UserName, text);
				bool flag5 = membershipUser != null;
				if (flag5)
				{
					try
					{
						this.modelFamily.UserId = new Guid(membershipUser.ProviderUserKey.ToString());
						YunEdu.BLL.aspnet_UsersInRoles aspnet_UsersInRoles2 = new YunEdu.BLL.aspnet_UsersInRoles();
						YunEdu.BLL.aspnet_Roles aspnet_Roles = new YunEdu.BLL.aspnet_Roles();
						YunEdu.Model.aspnet_Roles model2 = aspnet_Roles.GetModel(AdminCommonJC.ApplicationId, "Parents", this.modelStudent.ColumnId.Value);
						bool flag6 = model2 != null;
						if (flag6)
						{
							YunEdu.Model.aspnet_UsersInRoles aspnet_UsersInRoles3 = new YunEdu.Model.aspnet_UsersInRoles();
							aspnet_UsersInRoles3.RoleId = model2.RoleId;
							aspnet_UsersInRoles3.UserId = new Guid(membershipUser.ProviderUserKey.ToString());
							aspnet_UsersInRoles3.ColumnID = this.modelStudent.ColumnId.Value;
							aspnet_UsersInRoles3.ColumnDepth = model2.ColumnDepth;
							aspnet_UsersInRoles3.ColumnPath = model2.ColumnPath;
							try
							{
								aspnet_UsersInRoles2.Add(aspnet_UsersInRoles3);
								this.modelFamily.IsGuardian = true;
								if (_actionUpdate)
								{
									this.bllFamily.Update(this.modelFamily);
								}
								else
								{
									this.modelFamily.ID = Guid.NewGuid();
									this.modelFamily.RelationCode = RelationCode;
									this.bllFamily.Add(this.modelFamily);
									this.bllFamily.AddStuFamily(this.modelStudent.ID, this.modelFamily.ID, RelationCode);
								}
								this.AddTryModule(dtPaymentModule);
								YunEdu.Model.aspnet_Membership model3 = new YunEdu.BLL.aspnet_Membership().GetModel(new Guid(membershipUser.ProviderUserKey.ToString()));
								model3.ColumnID = this.modelFamily.ColumnID.Value;
								model3.ColumnPath = this.modelFamily.ColumnPath;
								model3.DPassword = DESEncrypt.Encrypt(text, "t@oZh1#888~");
								model3.MobilePhone = DESEncrypt.Encrypt(this.modelFamily.TelPhone);
								model3.CName = this.modelFamily.Name;
								model3.UserName = this.modelFamily.UserName;
								bool flag7 = this.modelFamily.IdCardNo != null;
								if (flag7)
								{
									bool flag8 = PageValidate.CheckIDCard(this.modelFamily.IdCardNo);
									if (flag8)
									{
										model3.IDCardNo = this.modelFamily.IdCardNo;
									}
								}
								new YunEdu.BLL.aspnet_Membership().Update(model3);
							}
							catch
							{
								sbResultText.AppendLine(string.Concat(new string[]
								{
									"Excel第",
									(i + 2).ToString(),
									"行：",
									this.modelStudent.StudentName,
									"[家庭成员姓名] [",
									this.modelFamily.Name,
									"], 添加失败！出现异常错误。"
								}));
								new YunEdu.BLL.aspnet_Users().DeleteFamily(this.modelFamily.UserId);
							}
						}
						else
						{
							result = "当前学校不存在家长角色！";
						}
					}
					catch
					{
						sbResultText.AppendLine(string.Concat(new string[]
						{
							"Excel第",
							(i + 2).ToString(),
							"行：[家庭成员姓名] [",
							this.modelFamily.Name,
							"], 添加失败！出现异常错误。"
						}));
						new YunEdu.BLL.aspnet_Users().DeleteFamily(this.modelFamily.UserId);
					}
				}
			}
			catch
			{
				sbResultText.AppendLine(string.Concat(new string[]
				{
					"Excel第",
					(i + 2).ToString(),
					"行：[家庭成员姓名] [",
					this.modelFamily.Name,
					"], 添加失败！非法数据，出现异常错误。"
				}));
				new YunEdu.BLL.aspnet_Users().DeleteFamily(this.modelFamily.UserId);
			}
			return result;
		}

		// Token: 0x0600033F RID: 831 RVA: 0x0003E5D0 File Offset: 0x0003C7D0
		protected void btnDownload_Click(object sender, EventArgs e)
		{
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + this.Context.Server.UrlEncode("家长模板.xls"));
			string filename = base.Server.MapPath("/ECB.PC/template/家长模板.xls");
			base.Response.TransmitFile(filename);
		}

		// Token: 0x06000340 RID: 832 RVA: 0x0003E640 File Offset: 0x0003C840
		protected void btnExport_Click(object sender, EventArgs e)
		{
			bool flag;
			if (this.Area_Class1.CurrentColumnId != null)
			{
				int? currentLevel = this.Area_Class1.CurrentLevel;
				int num = 4;
				flag = (currentLevel.GetValueOrDefault() < num & currentLevel != null);
			}
			else
			{
				flag = true;
			}
			bool flag2 = flag;
			if (flag2)
			{
				MessageBox.ResponseScript(this, "layer.msg('请选择学校、年级或班级！导出')");
			}
			else
			{
				string text = " JC_StudentInfos.SchoolYear in(select a.SchoolYear from JC_TermInfos a where IsCurrentTerm=1 and a.SchoolColumnId=" + this.Area_Class1.CurrentColumnId.Value.ToString() + ") \r\n                and  JC_StudentInfos.ID IN(SELECT JC_StudentFamily.StudentId FROM JC_StudentFamily WHERE JC_StudentFamily.StudentId=JC_StudentInfos.ID)";
				bool flag3 = this.Area_Class1.CurrentColumnId != null;
				if (flag3)
				{
					text = text + " and JC_StudentInfos.ColumnId=" + this.Area_Class1.CurrentColumnId.Value.ToString();
				}
				bool flag4 = !string.IsNullOrEmpty(this.Area_Class1.GradeId);
				if (flag4)
				{
					text = text + " and JC_StudentInfos.GradeId='" + this.Area_Class1.GradeId + "'";
				}
				bool flag5 = !string.IsNullOrEmpty(this.Area_Class1.ClassId);
				if (flag5)
				{
					text = text + " and JC_StudentInfos.ClassID='" + this.Area_Class1.ClassId + "' ";
				}
				DataTable dataTable = GetRecordByPageOrder.GetModel("JC_StudentInfos LEFT JOIN JC_GradeInfos ON JC_GradeInfos.ID=JC_StudentInfos.GradeID LEFT JOIN JC_ClassInfos ON JC_ClassInfos.ID=ClassID", "JC_StudentInfos.ID,StudentName 学生姓名,GradeName 年级,ClassName 班级", text, null).Tables[0];
				dataTable.Columns.Add("家庭成员姓名", typeof(string));
				dataTable.Columns.Add("家庭成员用户名", typeof(string));
				dataTable.Columns.Add("家庭成员密码", typeof(string));
				dataTable.Columns.Add("家庭成员联系电话", typeof(string));
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					YunEdu.BLL.JC_FamilyInfos jc_FamilyInfos = this.bllFamily;
					string str = "StudentId='";
					object obj2 = dataRow["ID"];
					DataTable dataTable2 = jc_FamilyInfos.GetListByStudentId(str + ((obj2 != null) ? obj2.ToString() : null) + "'").Tables[0];
					foreach (object obj3 in dataTable2.Rows)
					{
						DataRow dataRow2 = (DataRow)obj3;
						bool flag6 = !string.IsNullOrEmpty(dataRow2["TelPhone"].ToString());
						DataRow dataRow3;
						if (flag6)
						{
							dataRow3 = dataRow;
							DataRow dataRow4 = dataRow3;
							string columnName = "家庭成员联系电话";
							object obj4 = dataRow3["家庭成员联系电话"];
							string str2 = (obj4 != null) ? obj4.ToString() : null;
							object obj5 = dataRow2["TelPhone"];
							dataRow4[columnName] = str2 + ((obj5 != null) ? obj5.ToString() : null) + ",";
						}
						dataRow3 = dataRow;
						DataRow dataRow5 = dataRow3;
						string columnName2 = "家庭成员姓名";
						object obj6 = dataRow3["家庭成员姓名"];
						string str3 = (obj6 != null) ? obj6.ToString() : null;
						object obj7 = dataRow2["Name"];
						dataRow5[columnName2] = str3 + ((obj7 != null) ? obj7.ToString() : null) + ",";
						dataRow3 = dataRow;
						DataRow dataRow6 = dataRow3;
						string columnName3 = "家庭成员用户名";
						object obj8 = dataRow3["家庭成员用户名"];
						string str4 = (obj8 != null) ? obj8.ToString() : null;
						object obj9 = dataRow2["UserName"];
						dataRow6[columnName3] = str4 + ((obj9 != null) ? obj9.ToString() : null) + ",";
						bool flag7 = !string.IsNullOrEmpty(dataRow2["UserId"].ToString());
						if (flag7)
						{
							YunEdu.Model.aspnet_Membership model = this.bll_membership.GetModel(new Guid(dataRow2["UserId"].ToString()));
							bool flag8 = model != null && model.DPassword != null;
							if (flag8)
							{
								try
								{
									dataRow3 = dataRow;
									DataRow dataRow7 = dataRow3;
									string columnName4 = "家庭成员密码";
									object obj10 = dataRow3["家庭成员密码"];
									dataRow7[columnName4] = ((obj10 != null) ? obj10.ToString() : null) + DESEncrypt.Decrypt(model.DPassword, "t@oZh1#888~") + ",";
								}
								catch
								{
								}
							}
						}
					}
					bool flag9 = dataRow["家庭成员姓名"].ToString().Length > 0;
					if (flag9)
					{
						dataRow["家庭成员姓名"] = dataRow["家庭成员姓名"].ToString().Remove(dataRow["家庭成员姓名"].ToString().Length - 1);
					}
					bool flag10 = dataRow["家庭成员用户名"].ToString().Length > 0;
					if (flag10)
					{
						dataRow["家庭成员用户名"] = dataRow["家庭成员用户名"].ToString().Remove(dataRow["家庭成员用户名"].ToString().Length - 1);
					}
					bool flag11 = dataRow["家庭成员密码"].ToString().Length > 0;
					if (flag11)
					{
						dataRow["家庭成员密码"] = dataRow["家庭成员密码"].ToString().Remove(dataRow["家庭成员密码"].ToString().Length - 1);
					}
					bool flag12 = dataRow["家庭成员联系电话"].ToString().Length > 0;
					if (flag12)
					{
						dataRow["家庭成员联系电话"] = dataRow["家庭成员联系电话"].ToString().Remove(dataRow["家庭成员联系电话"].ToString().Length - 1);
					}
				}
				dataTable.Columns.Remove("ID");
				string text2 = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files) + "家长信息列表.xls";
				DataToExcel.ExportEasy(dataTable, "学生姓名,年级,班级,家庭成员姓名,家庭成员用户名,家庭成员密码,家庭成员联系电话", text2, base.Server.MapPath("/"));
				base.Response.ContentType = "application/x-zip-compressed";
				base.Response.AddHeader("Content-Disposition", "attachment;filename=" + base.Server.UrlEncode("家长信息列表.xls"));
				base.Response.TransmitFile(base.Server.MapPath(text2));
			}
		}

		// Token: 0x040006CD RID: 1741
		private YunEdu.BLL.JC_FamilyInfos bllFamily = new YunEdu.BLL.JC_FamilyInfos();

		// Token: 0x040006CE RID: 1742
		private YunEdu.Model.JC_FamilyInfos modelFamily = new YunEdu.Model.JC_FamilyInfos();

		// Token: 0x040006CF RID: 1743
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x040006D0 RID: 1744
		private YunEdu.Model.JC_StudentInfos modelStudent = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x040006D1 RID: 1745
		private YunEdu.Model.SMS_TryModule modelTryModule = new YunEdu.Model.SMS_TryModule();

		// Token: 0x040006D2 RID: 1746
		private YunEdu.BLL.SMS_TryModule bllTryModule = new YunEdu.BLL.SMS_TryModule();

		// Token: 0x040006D3 RID: 1747
		private YunEdu.BLL.aspnet_Membership bll_membership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x040006D4 RID: 1748
		public new string StudentId = "";

		// Token: 0x040006D5 RID: 1749
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040006D6 RID: 1750
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040006D7 RID: 1751
		protected HtmlForm form1;

		// Token: 0x040006D8 RID: 1752
		protected Panel PnlAdminTop;

		// Token: 0x040006D9 RID: 1753
		protected Area_Class Area_Class1;

		// Token: 0x040006DA RID: 1754
		protected DropDownList ddlPageCount;

		// Token: 0x040006DB RID: 1755
		protected TextBox txtName;

		// Token: 0x040006DC RID: 1756
		protected Button btnSearch;

		// Token: 0x040006DD RID: 1757
		protected Panel pnlMb;

		// Token: 0x040006DE RID: 1758
		protected Button btnDownload;

		// Token: 0x040006DF RID: 1759
		protected FileUpload fupScore;

		// Token: 0x040006E0 RID: 1760
		protected Button btnImport;

		// Token: 0x040006E1 RID: 1761
		protected Button btnExport;

		// Token: 0x040006E2 RID: 1762
		protected GridView gvFamilys;

		// Token: 0x040006E3 RID: 1763
		protected Panel pnlAdmin;

		// Token: 0x040006E4 RID: 1764
		protected AspNetPager AspNetPager1;

		// Token: 0x040006E5 RID: 1765
		protected Button btnDel;

		// Token: 0x040006E6 RID: 1766
		protected Label lblMessage;
	}
}
