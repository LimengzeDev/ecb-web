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

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200014E RID: 334
	public class JC_FamilyInfos_list : AdminCommonJC
	{
		// Token: 0x06000948 RID: 2376 RVA: 0x000C7740 File Offset: 0x000C5940
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.User.Identity.IsAuthenticated)
			{
				FormsAuthentication.RedirectToLoginPage();
			}
			else if (!base.IsPostBack)
			{
				this.Area_Class1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Area_Class1.UserId = base.UserId;
				this.Area_Class1.RoleLevel = base.RoleLevel;
				this.Area_Class1.UserName = base.UserName;
				if (base.RoleLevel.Contains(6.ToString()) && this.Area_Class1.ClassId == "")
				{
					return;
				}
				if (!base.RoleLevel.Contains(7.ToString()) && !base.RoleLevel.Contains(8.ToString()) && string.IsNullOrEmpty(base.Request.QueryString["code"]) && !base.RoleLevel.Contains(4.ToString()))
				{
					return;
				}
				this.BindData();
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["studentId"]))
			{
				this.StudentId = this.bllStudent.GetModel(base.Request.QueryString["studentId"]).ID.ToString();
			}
		}

		// Token: 0x06000949 RID: 2377 RVA: 0x000C78A8 File Offset: 0x000C5AA8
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

		// Token: 0x0600094A RID: 2378 RVA: 0x000C793C File Offset: 0x000C5B3C
		private string GetStrWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("f.StudentId IS NOT NULL  and b.SchoolYear IN (SELECT x.SchoolYear FROM JC_TermInfos x WHERE x.SchoolColumnId=b.ColumnId AND IsCurrentTerm=1)");
			if (base.RoleLevel.Contains(7.ToString()))
			{
				stringBuilder.Append(" and f.StudentId='" + base.UserId + "'");
			}
			else if (base.RoleLevel.Contains(8.ToString()))
			{
				stringBuilder.Append(" and F.FamilyId='" + base.UserId + "'");
			}
			else
			{
				if (this.Area_Class1.CurrentColumnId != null)
				{
					stringBuilder.Append(" AND a.columnID=" + this.Area_Class1.CurrentColumnId);
				}
				if (!string.IsNullOrEmpty(this.Area_Class1.GradeId))
				{
					stringBuilder.Append("and b.GradeId='" + this.Area_Class1.GradeId + "'");
				}
				if (!string.IsNullOrEmpty(this.Area_Class1.ClassId))
				{
					stringBuilder.Append(" and b.ClassId='" + this.Area_Class1.ClassId + "'");
				}
				if (!string.IsNullOrEmpty(this.txtName.Text.Trim()))
				{
					stringBuilder.Append(string.Concat(new string[]
					{
						"and ( b.StudentName='",
						this.txtName.Text.Trim(),
						"' or a.Name = '",
						this.txtName.Text.Trim(),
						"')"
					}));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600094B RID: 2379 RVA: 0x000C7AD4 File Offset: 0x000C5CD4
		protected void btnDel_Click(object sender, EventArgs e)
		{
			this.lblMessage.Text = "";
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			foreach (object obj in this.gvFamilys.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					this.modelFamily = this.bllFamily.GetModel(new Guid(this.gvFamilys.DataKeys[gridViewRow.RowIndex][0].ToString()));
					if (this.modelFamily != null && new YunEdu.BLL.aspnet_Users().DeleteFamily(this.modelFamily.ID, new Guid(this.gvFamilys.DataKeys[gridViewRow.RowIndex][1].ToString())))
					{
						stringBuilder.Append("<li>成功删除【" + this.modelFamily.Name + "】！</li>");
					}
				}
			}
			if (num == 0)
			{
				Type type = base.GetType();
				base.ClientScript.RegisterStartupScript(type, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
			}
			this.lblMessage.Text = stringBuilder.ToString();
			this.BindData();
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x000C7C4C File Offset: 0x000C5E4C
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0600094D RID: 2381 RVA: 0x000C7C54 File Offset: 0x000C5E54
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x000C7C5C File Offset: 0x000C5E5C
		protected void btnImport_Click(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				if (this.fupScore.PostedFile != null && this.fupScore.PostedFile.FileName.Length > 0)
				{
					if (base.Request.Cookies["UserName"] == null)
					{
						MessageBox.Show(this, "登录超时请重新！");
						return;
					}
					if (this.Area_Class1.CurrentColumnId == null || this.Area_Class1.CurrentLevel < 4)
					{
						MessageBox.Show(this, "请选择学校！");
						return;
					}
					if (!this.fupScore.HasFile)
					{
						MessageBox.Show(this, "你没有选择导入的Excel文件！");
						return;
					}
					if (Path.GetExtension(this.fupScore.PostedFile.FileName) != ".xls")
					{
						MessageBox.Show(this, "请选择Excel文件!");
						return;
					}
					UpLoad upLoad = new UpLoad();
					UpLoad.UploadFileInfo uploadFileInfo = upLoad.UpLoadFileTemp(this.fupScore, base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
					DataTable excelData = DataToExcel.GetExcelData(uploadFileInfo.AbsolutePath);
					stringBuilder.Append(this.ImportFimaly(excelData));
				}
				else
				{
					MessageBox.Show(this, "请选择Excel文件!");
				}
			}
			catch (Exception)
			{
				stringBuilder.Append("<li  style='color:red;'>文件内容格式不正确，请按照模板进行填写！或者请检查导入的Excel是否2003版本</li>");
			}
			this.lblMessage.Text = stringBuilder.ToString();
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x000C7DE0 File Offset: 0x000C5FE0
		private string ImportFimaly(DataTable dt)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = string.Empty;
			if (dt.Columns.Contains("学生姓名") && dt.Columns.Contains("班级") && dt.Columns.Contains("用户名") && dt.Columns.Contains("家庭成员姓名"))
			{
				DataTable dtPaymentModule = new YunEdu.BLL.Payment_Module().GetList("IsEnable=1 and IsTry=1 ").Tables[0];
				for (int i = 0; i < dt.Rows.Count; i++)
				{
					DataTable dataTable = this.bllStudent.GetList(string.Concat(new object[]
					{
						"StudentName='",
						dt.Rows[i]["学生姓名"],
						"' AND UserName='",
						dt.Rows[i]["用户名"],
						"' and ColumnId=",
						this.Area_Class1.CurrentColumnId.Value
					})).Tables[0];
					if (dataTable.Rows.Count > 0 && !string.IsNullOrEmpty(dt.Rows[i]["家庭成员姓名"].ToString()))
					{
						this.modelStudent = this.bllStudent.GetModel(new Guid(dataTable.Rows[0]["ID"].ToString()));
						new StringBuilder();
						string[] array = dt.Rows[i]["家庭成员联系电话"].ToString().Replace(",,", ",").Split(new char[]
						{
							','
						});
						int num = 0;
						string[] array2 = dt.Rows[i]["家庭成员姓名"].ToString().Split(new char[]
						{
							','
						});
						int j = 0;
						while (j < array2.Length)
						{
							string text2 = array2[j];
							if (string.IsNullOrEmpty(text2))
							{
								goto IL_543;
							}
							if (array.Length <= num || !PageValidate.IsMobilePhone(array[num]))
							{
								stringBuilder.AppendLine(string.Concat(new object[]
								{
									"Excel第",
									i + 2,
									"行：[家庭成员]",
									text2,
									" ,手机号无效！"
								}));
							}
							else
							{
								DataTable dataTable2 = this.bllFamily.GetListByStudentId("StudentId='" + this.modelStudent.ID + "' and UserId is not null").Tables[0];
								this.modelFamily = this.bllFamily.GetModel(text2, array[num]);
								if (dataTable2.Rows.Count < 2)
								{
									if (this.modelFamily != null)
									{
										if (this.modelFamily.UserId == Guid.Empty)
										{
											text = this.AddUser(dtPaymentModule, stringBuilder, i, true);
											if (!string.IsNullOrEmpty(text))
											{
												MessageBox.Show(this, text);
												break;
											}
										}
										else if (this.bllFamily.GetRecordStuFamily(string.Format("StudentId='{0}' AND FamilyId='{1}'", this.modelStudent.ID, this.modelFamily.ID)) == 0)
										{
											this.bllFamily.AddStuFamily(this.modelStudent.ID, this.modelFamily.ID, "");
										}
									}
									else
									{
										DataTable dataTable3 = new YunEdu.BLL.aspnet_Membership().GetList("MobilePhone='" + DESEncrypt.Encrypt(array[num]) + "'").Tables[0];
										if (dataTable3.Rows.Count != 0)
										{
											stringBuilder.AppendLine(string.Concat(new object[]
											{
												"Excel第",
												i + 2,
												"行：[家庭成员联系电话] , 添加失败！手机号",
												array[num],
												"已存在。"
											}));
											goto IL_549;
										}
										this.modelFamily = new YunEdu.Model.JC_FamilyInfos();
										this.modelFamily.TelPhone = array[num];
										this.modelFamily.Name = text2;
										this.modelFamily.ColumnID = this.modelStudent.ColumnId;
										this.modelFamily.ColumnPath = this.modelStudent.ColumnPath;
										this.modelFamily.UserName = this.bllFamily.GetUserNameByTelPhone(array[num]);
										text = this.AddUser(dtPaymentModule, stringBuilder, i, false);
										if (!string.IsNullOrEmpty(text))
										{
											MessageBox.Show(this, text);
											break;
										}
									}
									if (!string.IsNullOrEmpty(dt.Rows[i]["接收短信手机"].ToString()) && dt.Rows[i]["接收短信手机"].ToString() == this.modelFamily.TelPhone)
									{
										this.AddTryModule(dtPaymentModule);
										goto IL_543;
									}
									goto IL_543;
								}
								else
								{
									if (dataTable2.Rows.Count <= 1)
									{
										goto IL_543;
									}
									stringBuilder.AppendLine(string.Concat(new object[]
									{
										"Excel第",
										i + 2,
										"行：[家庭成员]",
										text2,
										" , 添加失败！家庭成员已存在两个 , 不能在增加了。"
									}));
								}
							}
							IL_549:
							j++;
							continue;
							IL_543:
							num++;
							goto IL_549;
						}
					}
					else if (string.IsNullOrEmpty(dt.Rows[i]["家庭成员姓名"].ToString()))
					{
						stringBuilder.AppendLine("Excel第" + (i + 2) + "行：[家庭成员姓名] , 不能为空！");
					}
					else
					{
						stringBuilder.AppendLine(string.Concat(new object[]
						{
							"Excel第",
							i + 2,
							"行：[",
							dt.Rows[i]["用户名"],
							"]、[",
							dt.Rows[i]["学生姓名"],
							"] , 未找到信息"
						}));
					}
				}
				stringBuilder.AppendLine("<li style='color:red;'>导入成功！</li>");
			}
			else
			{
				stringBuilder.AppendLine("<li style='color:red;'>请确保列名存在[学生姓名]、[班级]、[用户名]、[家庭成员姓名]、[家庭成员联系电话]、[接收短信手机]</li>");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x000C8440 File Offset: 0x000C6640
		private bool AddTryModule(DataTable dtPaymentModule)
		{
			bool result = false;
			DataTable dataTable = this.bllTryModule.GetList("UserId='" + this.modelFamily.UserId + "'").Tables[0];
			foreach (object obj in dtPaymentModule.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataTable.DefaultView.RowFilter = "ModuleId='" + dataRow["Id"] + "'";
				if (dataTable.DefaultView.Count == 0)
				{
					this.modelTryModule = new YunEdu.Model.SMS_TryModule();
					this.modelTryModule.ColumnId = this.modelFamily.ColumnID;
					this.modelTryModule.ColumnPath = this.modelFamily.ColumnPath;
					this.modelTryModule.UserId = this.modelFamily.UserId;
					this.modelTryModule.ModuleId = new Guid(dataRow["Id"].ToString());
					this.modelTryModule.TryTimes = new int?(string.IsNullOrEmpty(dataRow["TryTimes"].ToString()) ? 0 : ((int)dataRow["TryTimes"]));
					this.modelTryModule.TryUsedTimes = new int?(0);
					this.modelTryModule.TryStartTime = new DateTime?(DateTime.Now);
					this.modelTryModule.TryEndTime = new DateTime?(DateTime.Now.AddDays((double)(string.IsNullOrEmpty(dataRow["TryDays"].ToString()) ? 0 : ((int)dataRow["TryDays"]))));
					result = this.bllTryModule.Add(this.modelTryModule);
				}
				else if (dataTable.DefaultView.ToTable().Select(string.Concat(new object[]
				{
					"TryStartTime <= '",
					DateTime.Now,
					"' and TryEndTime >='",
					DateTime.Now,
					"'"
				})).Count<DataRow>() == 0)
				{
					this.modelTryModule = this.bllTryModule.GetModel(new Guid(dataTable.DefaultView.ToTable().Rows[0]["Id"].ToString()));
					this.modelTryModule.TryTimes = new int?(string.IsNullOrEmpty(dataRow["TryTimes"].ToString()) ? 0 : ((int)dataRow["TryTimes"]));
					this.modelTryModule.TryUsedTimes = new int?(0);
					this.modelTryModule.TryStartTime = new DateTime?(DateTime.Now);
					this.modelTryModule.TryEndTime = new DateTime?(DateTime.Now.AddDays((double)(string.IsNullOrEmpty(dataRow["TryDays"].ToString()) ? 0 : ((int)dataRow["TryDays"]))));
					result = this.bllTryModule.Update(this.modelTryModule);
				}
			}
			return result;
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x000C8798 File Offset: 0x000C6998
		private string AddUser(DataTable dtPaymentModule, StringBuilder sbResultText, int i, bool _actionUpdate)
		{
			string result = string.Empty;
			string text = "123456";
			DataTable dataTable = new YunEdu.BLL.aspnet_Users().GetList("UserName='" + this.modelFamily.UserName + "'").Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(new Guid(dataTable.Rows[0]["UserId"].ToString()));
				DataTable dataTable2 = new YunEdu.BLL.aspnet_UsersInRoles().GetList("UserId='" + dataTable.Rows[0]["UserId"] + "'").Tables[0];
				if (model == null)
				{
					new YunEdu.BLL.aspnet_Users().Delete(AdminCommonJC.ApplicationName, new Guid(dataTable.Rows[0]["UserId"].ToString()));
				}
				else if (dataTable2.Rows.Count == 0)
				{
					new YunEdu.BLL.aspnet_Users().Delete(AdminCommonJC.ApplicationName, new Guid(dataTable.Rows[0]["UserId"].ToString()));
				}
				else if (this.bllFamily.GetRecordCount("UserName='" + this.modelFamily.UserName + "'") == 0)
				{
					new YunEdu.BLL.aspnet_Users().Delete(AdminCommonJC.ApplicationName, new Guid(dataTable.Rows[0]["UserId"].ToString()));
				}
				else
				{
					sbResultText.AppendLine(string.Concat(new object[]
					{
						"Excel第",
						i + 2,
						"行：[家庭成员姓名] [",
						this.modelFamily.Name,
						"], 添加失败！用户名",
						this.modelFamily.UserName,
						"已存在。"
					}));
				}
			}
			try
			{
				MembershipUser membershipUser = Membership.CreateUser(this.modelFamily.UserName, text);
				if (membershipUser != null)
				{
					try
					{
						this.modelFamily.UserId = new Guid(membershipUser.ProviderUserKey.ToString());
						YunEdu.BLL.aspnet_UsersInRoles aspnet_UsersInRoles = new YunEdu.BLL.aspnet_UsersInRoles();
						YunEdu.BLL.aspnet_Roles aspnet_Roles = new YunEdu.BLL.aspnet_Roles();
						YunEdu.Model.aspnet_Roles model2 = aspnet_Roles.GetModel(AdminCommonJC.ApplicationId, "Parents", this.modelStudent.ColumnId.Value);
						if (model2 != null)
						{
							YunEdu.Model.aspnet_UsersInRoles aspnet_UsersInRoles2 = new YunEdu.Model.aspnet_UsersInRoles();
							aspnet_UsersInRoles2.RoleId = model2.RoleId;
							aspnet_UsersInRoles2.UserId = new Guid(membershipUser.ProviderUserKey.ToString());
							aspnet_UsersInRoles2.ColumnID = this.modelStudent.ColumnId.Value;
							aspnet_UsersInRoles2.ColumnDepth = model2.ColumnDepth;
							aspnet_UsersInRoles2.ColumnPath = model2.ColumnPath;
							try
							{
								aspnet_UsersInRoles.Add(aspnet_UsersInRoles2);
								this.modelFamily.IsGuardian = true;
								if (_actionUpdate)
								{
									this.bllFamily.Update(this.modelFamily);
								}
								else
								{
									this.modelFamily.ID = Guid.NewGuid();
									this.bllFamily.Add(this.modelFamily);
									this.bllFamily.AddStuFamily(this.modelStudent.ID, this.modelFamily.ID, "");
								}
								this.AddTryModule(dtPaymentModule);
								YunEdu.Model.aspnet_Membership model3 = new YunEdu.BLL.aspnet_Membership().GetModel(new Guid(membershipUser.ProviderUserKey.ToString()));
								model3.ColumnID = this.modelFamily.ColumnID.Value;
								model3.ColumnPath = this.modelFamily.ColumnPath;
								model3.DPassword = DESEncrypt.Encrypt(text, "t@oZh1#888~");
								model3.MobilePhone = DESEncrypt.Encrypt(this.modelFamily.TelPhone);
								model3.CName = this.modelFamily.Name;
								model3.UserName = this.modelFamily.UserName;
								if (this.modelFamily.IdCardNo != null && PageValidate.CheckIDCard(this.modelFamily.IdCardNo))
								{
									model3.IDCardNo = this.modelFamily.IdCardNo;
								}
								new YunEdu.BLL.aspnet_Membership().Update(model3);
								goto IL_49E;
							}
							catch
							{
								sbResultText.AppendLine(string.Concat(new object[]
								{
									"Excel第",
									i + 2,
									"行：",
									this.modelStudent.StudentName,
									"[家庭成员姓名] [",
									this.modelFamily.Name,
									"], 添加失败！出现异常错误。"
								}));
								new YunEdu.BLL.aspnet_Users().DeleteFamily(this.modelFamily.UserId);
								goto IL_49E;
							}
						}
						result = "当前学校不存在家长角色！";
						IL_49E:;
					}
					catch
					{
						sbResultText.AppendLine(string.Concat(new object[]
						{
							"Excel第",
							i + 2,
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
				sbResultText.AppendLine(string.Concat(new object[]
				{
					"Excel第",
					i + 2,
					"行：[家庭成员姓名] [",
					this.modelFamily.Name,
					"], 添加失败！非法数据，出现异常错误。"
				}));
				new YunEdu.BLL.aspnet_Users().DeleteFamily(this.modelFamily.UserId);
			}
			return result;
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x000C8D60 File Offset: 0x000C6F60
		protected void btnDownload_Click(object sender, EventArgs e)
		{
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + this.Context.Server.UrlEncode("家长模板.xls"));
			string filename = base.Server.MapPath("/Admin/jc_infos/templates/家长模板.xls");
			base.Response.TransmitFile(filename);
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x000C8DCC File Offset: 0x000C6FCC
		protected void btnExport_Click(object sender, EventArgs e)
		{
			if (this.Area_Class1.CurrentColumnId == null || this.Area_Class1.CurrentLevel < 4)
			{
				MessageBox.ResponseScript(this, "layer.msg('请选择学校、年级或班级！导出')");
				return;
			}
			string text = " JC_StudentInfos.SchoolYear in(select a.SchoolYear from JC_TermInfos a where IsCurrentTerm=1 and a.SchoolColumnId=" + this.Area_Class1.CurrentColumnId.Value + ") \r\n                and  JC_StudentInfos.ID IN(SELECT JC_StudentFamily.StudentId FROM JC_StudentFamily WHERE JC_StudentFamily.StudentId=JC_StudentInfos.ID)";
			if (this.Area_Class1.CurrentColumnId != null)
			{
				text = text + " and JC_StudentInfos.ColumnId=" + this.Area_Class1.CurrentColumnId.Value;
			}
			if (!string.IsNullOrEmpty(this.Area_Class1.GradeId))
			{
				text = text + " and JC_StudentInfos.GradeId='" + this.Area_Class1.GradeId + "'";
			}
			if (!string.IsNullOrEmpty(this.Area_Class1.ClassId))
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
				DataTable dataTable2 = this.bllFamily.GetListByStudentId("StudentId='" + dataRow["ID"] + "'").Tables[0];
				foreach (object obj2 in dataTable2.Rows)
				{
					DataRow dataRow2 = (DataRow)obj2;
					if (!string.IsNullOrEmpty(dataRow2["TelPhone"].ToString()))
					{
						DataRow dataRow3;
						(dataRow3 = dataRow)["家庭成员联系电话"] = dataRow3["家庭成员联系电话"] + dataRow2["TelPhone"] + ",";
					}
					DataRow dataRow4;
					(dataRow4 = dataRow)["家庭成员姓名"] = dataRow4["家庭成员姓名"] + dataRow2["Name"] + ",";
					DataRow dataRow5;
					(dataRow5 = dataRow)["家庭成员用户名"] = dataRow5["家庭成员用户名"] + dataRow2["UserName"] + ",";
					if (!string.IsNullOrEmpty(dataRow2["UserId"].ToString()))
					{
						YunEdu.Model.aspnet_Membership model = this.bll_membership.GetModel(new Guid(dataRow2["UserId"].ToString()));
						if (model != null && model.DPassword != null)
						{
							try
							{
								DataRow dataRow6;
								(dataRow6 = dataRow)["家庭成员密码"] = dataRow6["家庭成员密码"] + DESEncrypt.Decrypt(model.DPassword, "t@oZh1#888~") + ",";
							}
							catch
							{
							}
						}
					}
				}
				if (dataRow["家庭成员姓名"].ToString().Length > 0)
				{
					dataRow["家庭成员姓名"] = dataRow["家庭成员姓名"].ToString().Remove(dataRow["家庭成员姓名"].ToString().Length - 1);
				}
				if (dataRow["家庭成员用户名"].ToString().Length > 0)
				{
					dataRow["家庭成员用户名"] = dataRow["家庭成员用户名"].ToString().Remove(dataRow["家庭成员用户名"].ToString().Length - 1);
				}
				if (dataRow["家庭成员密码"].ToString().Length > 0)
				{
					dataRow["家庭成员密码"] = dataRow["家庭成员密码"].ToString().Remove(dataRow["家庭成员密码"].ToString().Length - 1);
				}
				if (dataRow["家庭成员联系电话"].ToString().Length > 0)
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

		// Token: 0x040011A5 RID: 4517
		private YunEdu.BLL.JC_FamilyInfos bllFamily = new YunEdu.BLL.JC_FamilyInfos();

		// Token: 0x040011A6 RID: 4518
		private YunEdu.Model.JC_FamilyInfos modelFamily = new YunEdu.Model.JC_FamilyInfos();

		// Token: 0x040011A7 RID: 4519
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x040011A8 RID: 4520
		private YunEdu.Model.JC_StudentInfos modelStudent = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x040011A9 RID: 4521
		private YunEdu.Model.SMS_TryModule modelTryModule = new YunEdu.Model.SMS_TryModule();

		// Token: 0x040011AA RID: 4522
		private YunEdu.BLL.SMS_TryModule bllTryModule = new YunEdu.BLL.SMS_TryModule();

		// Token: 0x040011AB RID: 4523
		private YunEdu.BLL.aspnet_Membership bll_membership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x040011AC RID: 4524
		public new string StudentId = "";

		// Token: 0x040011AD RID: 4525
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040011AE RID: 4526
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040011AF RID: 4527
		protected HtmlForm form1;

		// Token: 0x040011B0 RID: 4528
		protected Panel PnlAdminTop;

		// Token: 0x040011B1 RID: 4529
		protected Area_Class Area_Class1;

		// Token: 0x040011B2 RID: 4530
		protected DropDownList ddlPageCount;

		// Token: 0x040011B3 RID: 4531
		protected TextBox txtName;

		// Token: 0x040011B4 RID: 4532
		protected Button btnSearch;

		// Token: 0x040011B5 RID: 4533
		protected Panel pnlMb;

		// Token: 0x040011B6 RID: 4534
		protected Button btnDownload;

		// Token: 0x040011B7 RID: 4535
		protected FileUpload fupScore;

		// Token: 0x040011B8 RID: 4536
		protected Button btnImport;

		// Token: 0x040011B9 RID: 4537
		protected Button btnExport;

		// Token: 0x040011BA RID: 4538
		protected GridView gvFamilys;

		// Token: 0x040011BB RID: 4539
		protected Panel pnlAdmin;

		// Token: 0x040011BC RID: 4540
		protected AspNetPager AspNetPager1;

		// Token: 0x040011BD RID: 4541
		protected Button btnDel;

		// Token: 0x040011BE RID: 4542
		protected Label lblMessage;
	}
}
