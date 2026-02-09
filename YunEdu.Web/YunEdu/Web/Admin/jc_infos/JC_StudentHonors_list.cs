using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.UI;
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
	// Token: 0x02000189 RID: 393
	public class JC_StudentHonors_list : AdminCommonJC
	{
		// Token: 0x06000B21 RID: 2849 RVA: 0x000EFFB8 File Offset: 0x000EE1B8
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Class1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			this.Area_Class1.RoleLevel = base.RoleLevel;
			this.Area_Class1.UserName = base.UserName;
			this.Area_Class1.UserId = base.UserId;
			this.Area_Class1.IsTermEnable = false;
			if (!base.IsPostBack)
			{
				base.PreRenderComplete += this.Page_Render;
			}
		}

		// Token: 0x06000B22 RID: 2850 RVA: 0x000F0034 File Offset: 0x000EE234
		protected void Page_Render(object sender, EventArgs e)
		{
			if (!base.RoleLevel.Contains(7.ToString()) && !base.RoleLevel.Contains(8.ToString()))
			{
				this.ddlSelectSearch.Items.Add(new ListItem("学生", "1"));
				this.ddlSelectSearch.Items.Add(new ListItem("学籍号", "2"));
			}
			this.ddlSelectSearch.Items.Add(new ListItem("荣誉名称", "3"));
			this.ddlSelectSearch.Items.Add(new ListItem("授权单位", "4"));
			if (this.Area_Class1.CurrentLevel > 3)
			{
				this.Bind();
			}
			this.OnLoadComplete(e);
		}

		// Token: 0x06000B23 RID: 2851 RVA: 0x000F0118 File Offset: 0x000EE318
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			this.gvData.Columns[0].Visible = this.btnDelete.Visible;
			if (base.RoleLevel.Contains(7.ToString()) || base.RoleLevel.Contains(8.ToString()))
			{
				this.gvData.Columns[1].Visible = (this.gvData.Columns[2].Visible = (this.gvData.Columns[3].Visible = false));
				this.pnlAdminMB.Visible = false;
			}
			else if (base.RoleLevel.Contains(6.ToString()) || base.RoleLevel.Contains(4.ToString()))
			{
				this.gvData.Columns[1].Visible = false;
			}
			if (this.gvData.Rows.Count == 0)
			{
				this.btnDelete.Visible = false;
			}
		}

		// Token: 0x06000B24 RID: 2852 RVA: 0x000F0234 File Offset: 0x000EE434
		public void Bind()
		{
			base.CheckIsHistory(this.Area_Class1.IsHistory);
			string strWhere = this.GetWhere().ToString();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_StudentHonors", strWhere, null);
			this.gvData.DataSource = GetRecordByPageOrder.GetList("JC_StudentHonors", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", strWhere, "CreateDate desc", null);
			this.gvData.DataBind();
		}

		// Token: 0x06000B25 RID: 2853 RVA: 0x000F02B8 File Offset: 0x000EE4B8
		public string GetSchoolName(string SchoolId)
		{
			string result = string.Empty;
			if (!string.IsNullOrEmpty(SchoolId))
			{
				YunEdu.Model.BM_Areas model = new YunEdu.BLL.BM_Areas().GetModel(int.Parse(SchoolId));
				result = model.AreaName;
			}
			return result;
		}

		// Token: 0x06000B26 RID: 2854 RVA: 0x000F02EC File Offset: 0x000EE4EC
		public string GetTermName(Guid TermId)
		{
			string result = string.Empty;
			YunEdu.Model.JC_TermInfos model = new YunEdu.BLL.JC_TermInfos().GetModel(TermId);
			if (model != null)
			{
				result = "[" + model.SchoolYear + "]" + model.TermName;
			}
			return result;
		}

		// Token: 0x06000B27 RID: 2855 RVA: 0x000F032C File Offset: 0x000EE52C
		public string GetGradeName(object obj)
		{
			string result = string.Empty;
			if (obj != null)
			{
				YunEdu.Model.JC_GradeInfos model = new YunEdu.BLL.JC_GradeInfos().GetModel(new Guid(obj.ToString()));
				if (model != null)
				{
					result = model.GradeName;
				}
			}
			return result;
		}

		// Token: 0x06000B28 RID: 2856 RVA: 0x000F0364 File Offset: 0x000EE564
		public string GetClassName(object obj)
		{
			string result = string.Empty;
			if (obj != null)
			{
				this.modelClassInfos = this.bllClassInfos.GetModel(new Guid(obj.ToString()));
				if (this.modelClassInfos != null)
				{
					result = this.modelClassInfos.ClassName;
				}
			}
			return result;
		}

		// Token: 0x06000B29 RID: 2857 RVA: 0x000F03AC File Offset: 0x000EE5AC
		public string GetStudentName(object obj)
		{
			YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel((Guid)obj);
			if (model != null)
			{
				return model.StudentName;
			}
			return string.Empty;
		}

		// Token: 0x06000B2A RID: 2858 RVA: 0x000F03DC File Offset: 0x000EE5DC
		public string GetType(object obj, string typeName)
		{
			DataTable dataTable = new YunEdu.BLL.Site_DictType().GetAllList().Tables[0];
			string result = string.Empty;
			if (obj != null)
			{
				dataTable.DefaultView.RowFilter = "DictTypeNo='" + typeName + "'";
				if (dataTable.DefaultView.Count > 0)
				{
					DataSet list = new YunEdu.BLL.Site_Dictionary().GetList(string.Concat(new object[]
					{
						"DictTypeId=",
						dataTable.DefaultView.ToTable().Rows[0]["DictTypeId"],
						" AND DictValue='",
						obj.ToString(),
						"'"
					}));
					if (list.Tables[0].Rows.Count > 0)
					{
						result = list.Tables[0].Rows[0]["DictText"].ToString();
					}
				}
			}
			return result;
		}

		// Token: 0x06000B2B RID: 2859 RVA: 0x000F04D4 File Offset: 0x000EE6D4
		protected void btnDelSelect_Click(object sender, EventArgs e)
		{
			Guid guid = default(Guid);
			foreach (object obj in this.gvData.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					guid = new Guid(this.gvData.DataKeys[gridViewRow.RowIndex][0].ToString());
					new YunEdu.BLL.JC_AwardsAttachment().Delete(guid, "");
					new YunEdu.BLL.JC_StudentHonors().Delete(guid);
				}
			}
			this.Bind();
		}

		// Token: 0x06000B2C RID: 2860 RVA: 0x000F059C File Offset: 0x000EE79C
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000B2D RID: 2861 RVA: 0x000F05A4 File Offset: 0x000EE7A4
		private StringBuilder GetWhere()
		{
			base.CheckIsHistory(this.Area_Class1.IsHistory);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("(CHARINDEX('{0}|',ColumnPath)>0 OR ColumnID={1}) ", this.Area_Class1.CurrentColumnPath, this.Area_Class1.CurrentColumnId);
			string selectedValue;
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()) && (selectedValue = this.ddlSelectSearch.SelectedValue) != null)
			{
				if (!(selectedValue == "1"))
				{
					if (!(selectedValue == "2"))
					{
						if (!(selectedValue == "3"))
						{
							if (selectedValue == "4")
							{
								stringBuilder.AppendFormat(" and ToAwardsUnit like '%{0}%'", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
							}
						}
						else
						{
							stringBuilder.AppendFormat(" and AwardsName like '%{0}%'", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
						}
					}
					else
					{
						stringBuilder.AppendFormat(" and StudentCode like '%{0}%'", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
					}
				}
				else
				{
					stringBuilder.AppendFormat(" and UserID in (SELECT ID FROM JC_StudentInfos where JC_StudentHonors.ColumnID=JC_StudentInfos.ColumnId and JC_StudentHonors.ClassID=JC_StudentInfos.ClassID and StudentName like'%{0}%')", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
				}
			}
			if (!string.IsNullOrEmpty(this.Area_Class1.ClassId))
			{
				stringBuilder.AppendFormat(" and ClassID='{0}'", this.Area_Class1.ClassId);
			}
			else if (!string.IsNullOrEmpty(this.Area_Class1.GradeId))
			{
				stringBuilder.AppendFormat(" and GradeID='{0}'", this.Area_Class1.GradeId);
			}
			if (!string.IsNullOrEmpty(this.Area_Class1.TermId))
			{
				stringBuilder.AppendFormat(" and TermID='{0}'", this.Area_Class1.TermId);
			}
			if (base.RoleLevel.Contains(7.ToString()))
			{
				stringBuilder.Append(" and UserID='" + base.UserId + "'");
			}
			else if (base.RoleLevel.Contains(8.ToString()) && !base.RoleLevel.Contains(6.ToString()))
			{
				stringBuilder.AppendFormat(" and UserID ='" + base.StudentId.ToString() + "'", new object[0]);
			}
			else if (base.RoleLevel.Contains(6.ToString()) && !base.RoleLevel.Contains(4.ToString()))
			{
				stringBuilder.AppendFormat(" and(ClassID IN(SELECT ID FROM JC_ClassInfos WHERE TeacherNo='{0}') OR ClassID IN(SELECT ClassID FROM JC_Subjects WHERE JC_Subjects.TeacherNo='{0}'AND JC_Subjects.TermID=JC_StudentHonors.TermID))", base.UserName);
			}
			return stringBuilder;
		}

		// Token: 0x06000B2E RID: 2862 RVA: 0x000F0833 File Offset: 0x000EEA33
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000B2F RID: 2863 RVA: 0x000F083C File Offset: 0x000EEA3C
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			base.Response.Redirect(string.Concat(new string[]
			{
				"JC_StudentHonors_edit.ASPX?t=",
				DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
				"&MenuId=",
				base.Request.QueryString["MenuId"],
				"&ctlId=",
				this.btnAdd.ClientID
			}));
		}

		// Token: 0x06000B30 RID: 2864 RVA: 0x000F08BC File Offset: 0x000EEABC
		protected void btnImport_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.Area_Class1.CurrentLevel < 4)
				{
					MessageBox.Show(this, "请选择学校后再导入！");
				}
				else if (this.fupScore.FileName.Length == 0)
				{
					MessageBox.Show(this, "请选择导入的Excel文件！");
				}
				else if (Path.GetExtension(this.fupScore.FileName) != ".xls" && Path.GetExtension(this.fupScore.FileName) != ".xlsx")
				{
					MessageBox.Show(this, "请选择Excel格式“*.xls”的文件！");
				}
				else
				{
					UpLoad upLoad = new UpLoad();
					UpLoad.UploadFileInfo uploadFileInfo = upLoad.UpLoadFileTemp(this.fupScore, base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
					DataTable excelData = DataToExcel.GetExcelData(uploadFileInfo.AbsolutePath);
					base.CheckIsHistory(false);
					this.ImportData(excelData);
					this.Bind();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, "出现错误：" + ex.Message);
			}
		}

		// Token: 0x06000B31 RID: 2865 RVA: 0x000F09D4 File Offset: 0x000EEBD4
		private void ImportData(DataTable dt)
		{
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				if (!this.CheckExcel(dt))
				{
					MessageBox.Show(this, "导入失败！");
				}
				else
				{
					int num = 0;
					YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(this.Area_Class1.CurrentColumnId.Value.ToString());
					for (int i = 0; i < dt.Rows.Count; i++)
					{
						if (!string.IsNullOrEmpty(dt.Rows[i]["UserID"].ToString()) && !string.IsNullOrEmpty(dt.Rows[i]["荣誉名称"].ToString()))
						{
							YunEdu.Model.JC_StudentHonors jc_StudentHonors = new YunEdu.Model.JC_StudentHonors();
							jc_StudentHonors.ColumnID = this.Area_Class1.CurrentColumnId;
							jc_StudentHonors.ColumnPath = new YunEdu.BLL.BM_Areas().GetModel(jc_StudentHonors.ColumnID.Value).ColumnPath;
							jc_StudentHonors.CreateDate = new DateTime?(DateTime.Now);
							jc_StudentHonors.UserID = (Guid)dt.Rows[i]["UserID"];
							jc_StudentHonors.ClassID = new YunEdu.BLL.JC_StudentInfos().GetModel(jc_StudentHonors.UserID).ClassID;
							jc_StudentHonors.GradeID = new YunEdu.BLL.JC_ClassInfos().GetModel(jc_StudentHonors.ClassID).GradeId;
							jc_StudentHonors.StudentCode = dt.Rows[i]["StudentCode"].ToString();
							jc_StudentHonors.AwardsName = dt.Rows[i]["荣誉名称"].ToString();
							jc_StudentHonors.AwardsDesc = dt.Rows[i]["获奖概要"].ToString();
							jc_StudentHonors.ToAwardsUnit = dt.Rows[i]["授奖单位"].ToString();
							jc_StudentHonors.TermID = jc_TermInfos.ID;
							jc_StudentHonors.SchoolYear = jc_StudentHonors.SchoolYear;
							jc_StudentHonors.ID = Guid.NewGuid();
							string empty = string.Empty;
							DateTime dateTime;
							if (DateTime.TryParse(dt.Rows[i]["获奖日期"].ToString(), out dateTime))
							{
								jc_StudentHonors.AwardsDate = new DateTime?(DateTime.Parse(dt.Rows[i]["获奖日期"].ToString()));
							}
							if (!string.IsNullOrEmpty(dt.Rows[i]["TypeCode"].ToString()))
							{
								jc_StudentHonors.TypeCode = dt.Rows[i]["TypeCode"].ToString();
							}
							if (!string.IsNullOrEmpty(dt.Rows[i]["LeveCode"].ToString()))
							{
								jc_StudentHonors.LeveCode = dt.Rows[i]["LeveCode"].ToString();
							}
							if (!string.IsNullOrEmpty(dt.Rows[i]["RankCode"].ToString()))
							{
								jc_StudentHonors.RankCode = dt.Rows[i]["RankCode"].ToString();
							}
							DataSet list = new YunEdu.BLL.JC_StudentHonors().GetList(string.Concat(new object[]
							{
								"UserID='",
								dt.Rows[i]["UserID"],
								"' AND AwardsName='",
								dt.Rows[i]["荣誉名称"],
								"' AND AwardsDate = '",
								dt.Rows[i]["获奖日期"],
								"' AND ToAwardsUnit='",
								dt.Rows[i]["授奖单位"],
								"' "
							}));
							if (list.Tables[0].Rows.Count > 0)
							{
								stringBuilder.Append(string.Concat(new object[]
								{
									"<li  style=\"color: Black;\">导入数据，Excel第",
									i + 2,
									"行 教师获奖荣誉：“",
									dt.Rows[i]["荣誉名称"],
									"”数据库已存在数据！</li>"
								}));
							}
							else
							{
								new YunEdu.BLL.JC_StudentHonors().Add(jc_StudentHonors);
								num++;
							}
						}
					}
					stringBuilder.Append("<li style=\"color: Black;\">成功导入 " + num + "条 学生获奖荣誉！</li>");
					Label label = this.lblMessage;
					label.Text += stringBuilder.ToString();
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		// Token: 0x06000B32 RID: 2866 RVA: 0x000F0E9C File Offset: 0x000EF09C
		private bool CheckExcel(DataTable dt)
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			bool flag5 = false;
			bool flag6 = false;
			bool flag7 = false;
			bool flag8 = false;
			bool flag9 = false;
			bool flag10 = false;
			string text = string.Empty;
			if (dt.Columns.Contains("学生姓名"))
			{
				flag2 = true;
			}
			if (dt.Columns.Contains("学籍号"))
			{
				flag3 = true;
			}
			if (dt.Columns.Contains("荣誉名称"))
			{
				flag4 = true;
			}
			if (dt.Columns.Contains("学生获奖类别"))
			{
				flag8 = true;
			}
			if (dt.Columns.Contains("获奖级别"))
			{
				flag9 = true;
			}
			if (dt.Columns.Contains("获奖等级"))
			{
				flag10 = true;
			}
			if (dt.Columns.Contains("获奖日期"))
			{
				flag5 = true;
			}
			if (dt.Columns.Contains("获奖概要"))
			{
				flag6 = true;
			}
			if (dt.Columns.Contains("授奖单位"))
			{
				flag7 = true;
			}
			if (!flag2)
			{
				text += "<li>“学生姓名”标题未找到</li>";
			}
			if (!flag3)
			{
				text += "<li>“学籍号”标题未找到</li>";
			}
			if (!flag4)
			{
				text += "<li>“荣誉名称”标题未找到</li>";
			}
			if (!flag8)
			{
				text += "<li>“学生获奖类别”标题未找到</li>";
			}
			if (!flag9)
			{
				text += "<li>“获奖级别”标题未找到</li>";
			}
			if (!flag10)
			{
				text += "<li>“获奖等级”标题未找到</li>";
			}
			if (!flag5)
			{
				text += "<li>“获奖日期”标题未找到</li>";
			}
			if (!flag6)
			{
				text += "<li>“获奖概要”标题未找到</li>";
			}
			if (!flag7)
			{
				text += "<li>“授奖单位”标题未找到</li>";
			}
			if (flag2 && flag4 && flag5 && flag6 && flag7 && flag3)
			{
				flag = true;
			}
			else
			{
				text += "<li>导入文件的标题内容格式不正确！</li>";
			}
			this.lblMessage.Text = text;
			if (flag)
			{
				string text2 = string.Empty;
				YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(this.Area_Class1.CurrentColumnId.Value.ToString());
				if (jc_TermInfos == null)
				{
					text2 = "没有设置当前学期";
				}
				else
				{
					dt.Columns.Add("UserID", typeof(object));
					dt.Columns.Add("StudentCode", typeof(object));
					dt.Columns.Add("TypeCode", typeof(object));
					dt.Columns.Add("LeveCode", typeof(object));
					dt.Columns.Add("RankCode", typeof(object));
					DataSet list = new YunEdu.BLL.Site_Dictionary().GetList(" DictTypeId in(65,22,23) ");
					for (int i = 0; i < dt.Rows.Count; i++)
					{
						DataSet list2 = new YunEdu.BLL.JC_StudentInfos().GetList(string.Concat(new object[]
						{
							"StudentName='",
							dt.Rows[i]["学生姓名"],
							"'AND SchoolYear='",
							jc_TermInfos.SchoolYear,
							"'AND ColumnId=",
							this.Area_Class1.CurrentColumnId
						}));
						if (list2.Tables[0].Rows.Count == 0)
						{
							object obj = text2;
							text2 = string.Concat(new object[]
							{
								obj,
								"<li>导入数据，Excel第 ",
								i + 2,
								" 行 当前学校 不存在学生“",
								dt.Rows[i]["学生姓名"],
								"”！</li>"
							});
						}
						else
						{
							list2.Tables[0].DefaultView.RowFilter = "StudentCode='" + dt.Rows[i]["学籍号"] + "'";
							if (list2.Tables[0].Rows.Count > 1 && list2.Tables[0].DefaultView.Count == 0)
							{
								object obj2 = text2;
								text2 = string.Concat(new object[]
								{
									obj2,
									"<li>导入数据，Excel第 ",
									i + 2,
									" 行 当前学校 存在多个同名学生“",
									dt.Rows[i]["学生姓名"],
									"” 找不到指定的学籍号：“",
									dt.Rows[i]["学籍号"],
									"”不存在！</li>"
								});
							}
							else if (list2.Tables[0].DefaultView.Count > 0)
							{
								dt.Rows[i]["StudentCode"] = list2.Tables[0].DefaultView.ToTable().Rows[0]["StudentCode"];
								dt.Rows[i]["UserID"] = list2.Tables[0].DefaultView.ToTable().Rows[0]["ID"];
							}
							else if (list2.Tables[0].Rows.Count == 1)
							{
								dt.Rows[i]["StudentCode"] = list2.Tables[0].Rows[0]["StudentCode"];
								dt.Rows[i]["UserID"] = list2.Tables[0].Rows[0]["ID"];
							}
							if (string.IsNullOrEmpty(dt.Rows[i]["荣誉名称"].ToString()))
							{
								object obj3 = text2;
								text2 = string.Concat(new object[]
								{
									obj3,
									"<li>Excel第 ",
									i + 2,
									" 行的荣誉名称：不能为空！</li>"
								});
							}
							list.Tables[0].DefaultView.RowFilter = "DictTypeId=65 and DictText='" + dt.Rows[i]["学生获奖类别"] + "'";
							if (list.Tables[0].DefaultView.Count == 0)
							{
								object obj4 = text2;
								text2 = string.Concat(new object[]
								{
									obj4,
									"<li>导入数据，Excel第 ",
									i + 2,
									" 行的奖类别：“",
									dt.Rows[i]["学生获奖类别"],
									"”不存在！</li>"
								});
							}
							else
							{
								dt.Rows[i]["TypeCode"] = list.Tables[0].DefaultView.ToTable().Rows[0]["DictValue"];
							}
							list.Tables[0].DefaultView.RowFilter = "DictTypeId=22 and DictText='" + dt.Rows[i]["获奖级别"] + "'";
							if (list.Tables[0].DefaultView.Count == 0)
							{
								object obj5 = text2;
								text2 = string.Concat(new object[]
								{
									obj5,
									"<li>导入数据，Excel第 ",
									i + 2,
									" 行的获奖级别：“",
									dt.Rows[i]["获奖级别"],
									"”不存在！</li>"
								});
							}
							else
							{
								dt.Rows[i]["LeveCode"] = list.Tables[0].DefaultView.ToTable().Rows[0]["DictValue"];
							}
							list.Tables[0].DefaultView.RowFilter = "DictTypeId=23 and DictText='" + dt.Rows[i]["获奖等级"] + "'";
							if (list.Tables[0].DefaultView.Count == 0)
							{
								object obj6 = text2;
								text2 = string.Concat(new object[]
								{
									obj6,
									"<li>导入数据，Excel第 ",
									i + 2,
									" 行的获奖等级：“",
									dt.Rows[i]["获奖等级"],
									"”不存在！</li>"
								});
							}
							else
							{
								dt.Rows[i]["RankCode"] = list.Tables[0].DefaultView.ToTable().Rows[0]["DictValue"];
							}
						}
					}
				}
				if (text2 != string.Empty)
				{
					this.lblMessage.Text = text2;
				}
			}
			return flag;
		}

		// Token: 0x06000B33 RID: 2867 RVA: 0x000F17D4 File Offset: 0x000EF9D4
		protected void btnDownload_Click(object sender, EventArgs e)
		{
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + this.Context.Server.UrlEncode("学生荣誉模板.xls"));
			string filename = base.Server.MapPath("/Admin/jc_infos/templates/学生荣誉模板.xls");
			base.Response.TransmitFile(filename);
		}

		// Token: 0x06000B34 RID: 2868 RVA: 0x000F1840 File Offset: 0x000EFA40
		protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataBinder.Eval(e.Row.DataItem, "IsPassTeacher");
				bool flag = false;
				bool.TryParse(DataBinder.Eval(e.Row.DataItem, "IsPassTeacher").ToString(), out flag);
				bool flag2 = false;
				bool.TryParse(DataBinder.Eval(e.Row.DataItem, "IsPassSchool").ToString(), out flag2);
				if (flag)
				{
					Control control = e.Row.FindControl("spanEdit");
					if (control != null)
					{
						control.Visible = false;
					}
				}
				this.modelClassInfos = this.bllClassInfos.GetModel((Guid)DataBinder.Eval(e.Row.DataItem, "ClassID"));
				if (!string.IsNullOrEmpty(this.modelClassInfos.TeacherNo) && base.UserName == this.modelClassInfos.TeacherNo && flag)
				{
					Button button = e.Row.FindControl("btnClassHomepage") as Button;
					button.Visible = true;
					bool flag3 = (bool)DataBinder.Eval(e.Row.DataItem, "IsShowInClass");
					if (flag3)
					{
						button.Text = "班级主页取消";
						button.CssClass = "btnRed check-action";
					}
					else
					{
						button.Text = "班级主页显示";
					}
				}
				if (base.RoleLevel.Contains(4.ToString()) && flag2)
				{
					Button button2 = e.Row.FindControl("btnSchoolHomepage") as Button;
					button2.Visible = true;
					bool flag4 = (bool)DataBinder.Eval(e.Row.DataItem, "IsShowInSchool");
					if (flag4)
					{
						button2.Text = "学校主页取消";
						button2.CssClass = "btnRed check-action";
						return;
					}
					button2.Text = "学校主页显示";
				}
			}
		}

		// Token: 0x06000B35 RID: 2869 RVA: 0x000F1A10 File Offset: 0x000EFC10
		protected void gvData_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			Guid id = new Guid(e.CommandArgument.ToString().Split(new char[]
			{
				'|'
			})[0]);
			bool flag = bool.Parse(e.CommandArgument.ToString().Split(new char[]
			{
				'|'
			})[1]);
			this.modelStudentHonors = this.bllStudentHonors.GetModel(id);
			if (this.modelStudentHonors != null)
			{
				if (e.CommandName == "ClassHomepage")
				{
					this.modelStudentHonors.IsShowInClass = !flag;
				}
				else if (e.CommandName == "SchoolHomepage")
				{
					this.modelStudentHonors.IsShowInSchool = !flag;
				}
				this.bllStudentHonors.Update(this.modelStudentHonors);
				this.Bind();
			}
		}

		// Token: 0x0400171B RID: 5915
		private YunEdu.Model.UserInfos modelUserInfos = new YunEdu.Model.UserInfos();

		// Token: 0x0400171C RID: 5916
		private YunEdu.Model.JC_ClassInfos modelClassInfos = new YunEdu.Model.JC_ClassInfos();

		// Token: 0x0400171D RID: 5917
		private YunEdu.BLL.JC_ClassInfos bllClassInfos = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x0400171E RID: 5918
		private YunEdu.Model.JC_StudentHonors modelStudentHonors = new YunEdu.Model.JC_StudentHonors();

		// Token: 0x0400171F RID: 5919
		private YunEdu.BLL.JC_StudentHonors bllStudentHonors = new YunEdu.BLL.JC_StudentHonors();

		// Token: 0x04001720 RID: 5920
		protected HtmlForm form1;

		// Token: 0x04001721 RID: 5921
		protected Panel pnlButtons;

		// Token: 0x04001722 RID: 5922
		protected Area_Class Area_Class1;

		// Token: 0x04001723 RID: 5923
		protected DropDownList ddlSelectSearch;

		// Token: 0x04001724 RID: 5924
		protected TextBox txtKeywords;

		// Token: 0x04001725 RID: 5925
		protected Button btnSearch;

		// Token: 0x04001726 RID: 5926
		protected Button btnDelete;

		// Token: 0x04001727 RID: 5927
		protected Button btnAdd;

		// Token: 0x04001728 RID: 5928
		protected Panel pnlAdminMB;

		// Token: 0x04001729 RID: 5929
		protected Button btnDownload;

		// Token: 0x0400172A RID: 5930
		protected FileUpload fupScore;

		// Token: 0x0400172B RID: 5931
		protected Button btnImport;

		// Token: 0x0400172C RID: 5932
		protected GridView gvData;

		// Token: 0x0400172D RID: 5933
		protected Panel pnlPage;

		// Token: 0x0400172E RID: 5934
		protected AspNetPager AspNetPager1;

		// Token: 0x0400172F RID: 5935
		protected Label lblMessage;
	}
}
