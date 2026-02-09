using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using Wuqi.Webdiyer;
using XYArea.Grade;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200007D RID: 125
	public class JC_ClassInfos_list : AdminCommonJC
	{
		// Token: 0x0600031B RID: 795 RVA: 0x0003AB70 File Offset: 0x00038D70
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.Area_Grade1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Area_Grade1.RoleLevel = base.RoleLevel;
				this.Area_Grade1.UserName = base.UserName;
				this.Area_Grade1.UserId = base.UserId;
				base.PreRenderComplete += this.Page_Render;
			}
		}

		// Token: 0x0600031C RID: 796 RVA: 0x0003ABF0 File Offset: 0x00038DF0
		protected void Page_Render(object sender, EventArgs e)
		{
			int? currentLevel = this.Area_Grade1.CurrentLevel;
			int num = 3;
			bool flag = currentLevel.GetValueOrDefault() > num & currentLevel != null;
			if (flag)
			{
				this.Bind();
			}
			this.OnLoadComplete(e);
		}

		// Token: 0x0600031D RID: 797 RVA: 0x0003AC33 File Offset: 0x00038E33
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			this.gvData.Columns[0].Visible = this.btnDel.Visible;
		}

		// Token: 0x0600031E RID: 798 RVA: 0x0003AC60 File Offset: 0x00038E60
		public void Bind()
		{
			this.strWhere = this.GetStrWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_ClassInfos", this.strWhere, null);
			this.gvData.DataSource = GetRecordByPageOrder.GetList("JC_ClassInfos", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", this.strWhere, "OrderId,ClassName", null);
			this.gvData.DataBind();
		}

		// Token: 0x0600031F RID: 799 RVA: 0x0003ACE0 File Offset: 0x00038EE0
		private string GetStrWhere()
		{
			base.CheckIsHistory(this.Area_Grade1.IsHistory);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("(CHARINDEX('{0}|',SchoolColumnPath)>0 OR SchoolId={1}) and  SchoolYear='{2}'", this.Area_Grade1.CurrentColumnPath, this.Area_Grade1.CurrentColumnId, this.Area_Grade1.SelectedSchoolYear);
			bool flag = !string.IsNullOrEmpty(this.Area_Grade1.GradeId);
			if (flag)
			{
				stringBuilder.AppendFormat(" AND GradeId='{0}'", this.Area_Grade1.GradeId);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000320 RID: 800 RVA: 0x0003AD74 File Offset: 0x00038F74
		public string GetType(object obj, string typeName)
		{
			string result = string.Empty;
			bool flag = obj != null;
			if (flag)
			{
				this.dtType.DefaultView.RowFilter = "DictTypeNo='" + typeName + "'";
				bool flag2 = this.dtType.DefaultView.Count > 0;
				if (flag2)
				{
					this.ds.Clear();
					YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
					string[] array = new string[5];
					array[0] = "DictTypeId=";
					int num = 1;
					object obj2 = this.dtType.DefaultView.ToTable().Rows[0]["DictTypeId"];
					array[num] = ((obj2 != null) ? obj2.ToString() : null);
					array[2] = " AND DictValue='";
					array[3] = obj.ToString();
					array[4] = "'";
					this.ds = site_Dictionary.GetList(string.Concat(array));
					bool flag3 = this.ds.Tables[0].Rows.Count > 0;
					if (flag3)
					{
						result = this.ds.Tables[0].Rows[0]["DictText"].ToString();
					}
				}
			}
			return result;
		}

		// Token: 0x06000321 RID: 801 RVA: 0x0003AEA8 File Offset: 0x000390A8
		public string GetSchool(object obj)
		{
			string result = string.Empty;
			bool flag = obj != null;
			if (flag)
			{
				YunEdu.Model.BM_Areas bm_Areas = new YunEdu.Model.BM_Areas();
				bm_Areas = new YunEdu.BLL.BM_Areas().GetModel(int.Parse(obj.ToString()));
				bool flag2 = bm_Areas != null;
				if (flag2)
				{
					result = bm_Areas.AreaName;
				}
			}
			return result;
		}

		// Token: 0x06000322 RID: 802 RVA: 0x0003AEF8 File Offset: 0x000390F8
		public string GetTerm(string gradeId)
		{
			string result = string.Empty;
			bool flag = !string.IsNullOrEmpty(gradeId);
			if (flag)
			{
				DataSet list = new YunEdu.BLL.JC_TermInfos().GetList("id in (select termid from jc_gradeinfos where id='" + gradeId + "')");
				bool flag2 = list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0;
				if (flag2)
				{
					string str = "[";
					object obj = list.Tables[0].Rows[0]["SchoolYear"];
					string str2 = (obj != null) ? obj.ToString() : null;
					string str3 = "]";
					object obj2 = list.Tables[0].Rows[0]["TermName"];
					result = str + str2 + str3 + ((obj2 != null) ? obj2.ToString() : null);
				}
			}
			return result;
		}

		// Token: 0x06000323 RID: 803 RVA: 0x0003AFDC File Offset: 0x000391DC
		public string GetGrade(object obj)
		{
			string result = string.Empty;
			bool flag = obj != null;
			if (flag)
			{
				YunEdu.Model.JC_GradeInfos jc_GradeInfos = new YunEdu.Model.JC_GradeInfos();
				jc_GradeInfos = new YunEdu.BLL.JC_GradeInfos().GetModel(new Guid(obj.ToString()));
				bool flag2 = jc_GradeInfos != null;
				if (flag2)
				{
					result = jc_GradeInfos.GradeName;
				}
			}
			return result;
		}

		// Token: 0x06000324 RID: 804 RVA: 0x0003B02C File Offset: 0x0003922C
		private string GetClassDictType(object obj)
		{
			string result = string.Empty;
			bool flag = obj != null;
			if (flag)
			{
				this.ds.Clear();
				this.ds = new YunEdu.BLL.Site_Dictionary().GetList("DictValue='" + obj.ToString() + "'");
				bool flag2 = this.ds.Tables[0].Rows.Count > 0;
				if (flag2)
				{
					result = this.ds.Tables[0].Rows[0]["DictText"].ToString();
				}
			}
			return result;
		}

		// Token: 0x06000325 RID: 805 RVA: 0x0003B0D4 File Offset: 0x000392D4
		protected void btnSort_Click(object sender, EventArgs e)
		{
			bool flag = false;
			for (int i = 0; i < this.gvData.Rows.Count; i++)
			{
				string value = ((HiddenField)this.gvData.Rows[i].FindControl("hfldId")).Value;
				int num;
				bool flag2 = !int.TryParse(((TextBox)this.gvData.Rows[i].FindControl("txtSort")).Text.Trim(), out num);
				if (flag2)
				{
					num = 99;
				}
				flag = new YunEdu.BLL.JC_ClassInfos().Update("orderId=" + num.ToString(), "id='" + value + "'");
			}
			bool flag3 = flag;
			if (flag3)
			{
				this.Bind();
				MessageBox.Show(this, "保存排序成功！");
			}
			else
			{
				this.Bind();
				MessageBox.Show(this, "保存排序失败！");
			}
		}

		// Token: 0x06000326 RID: 806 RVA: 0x0003B1D4 File Offset: 0x000393D4
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			base.Response.Redirect(string.Concat(new string[]
			{
				"JC_ClassInfos_edit.aspx?t=",
				DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
				"&CtlId=",
				this.btnAdd.ClientID,
				"&MenuId=",
				base.Request.QueryString["MenuId"]
			}));
		}

		// Token: 0x06000327 RID: 807 RVA: 0x0003B254 File Offset: 0x00039454
		protected void btnDelSelect_Click(object sender, EventArgs e)
		{
			int num = 0;
			for (int i = 0; i < this.gvData.Rows.Count; i++)
			{
				string value = ((HiddenField)this.gvData.Rows[i].FindControl("hfldId")).Value;
				CheckBox checkBox = (CheckBox)this.gvData.Rows[i].FindControl("chkItem1");
				bool @checked = checkBox.Checked;
				if (@checked)
				{
					YunEdu.Model.JC_ClassInfos model = new YunEdu.BLL.JC_ClassInfos().GetModel(new Guid(value));
					bool flag = model != null;
					if (flag)
					{
						bool flag2 = new YunEdu.BLL.JC_StudentInfos().ExistsByClassID(new Guid(value));
						if (flag2)
						{
							num++;
						}
						else
						{
							new ECB.PC.BLL.JC_ClassInfos().DeleteAll(new Guid(value));
							bool flag3 = new ECB.PC.BLL.JC_ClassInfos().Delete(new Guid(value));
							if (flag3)
							{
								YunEdu.Model.JC_GradeInfos model2 = new YunEdu.BLL.JC_GradeInfos().GetModel(model.GradeId);
								bool flag4 = model2 != null;
								if (flag4)
								{
									model2.ClassNum--;
									new YunEdu.BLL.JC_GradeInfos().Update(model2);
								}
							}
						}
					}
				}
			}
			bool flag5 = num > 0;
			if (flag5)
			{
				MessageBox.Show(this, "删除失败！班级存在学生！");
			}
			else
			{
				this.Bind();
			}
		}

		// Token: 0x06000328 RID: 808 RVA: 0x0003B3D2 File Offset: 0x000395D2
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000329 RID: 809 RVA: 0x0003B3D2 File Offset: 0x000395D2
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600032A RID: 810 RVA: 0x0003B3DC File Offset: 0x000395DC
		protected void btnImport_Click(object sender, EventArgs e)
		{
			int num = 0;
			DataTable dataTable = null;
			int? currentLevel = this.Area_Grade1.CurrentLevel;
			int num2 = 4;
			bool flag = currentLevel.GetValueOrDefault() < num2 & currentLevel != null;
			if (flag)
			{
				MessageBox.ResponseScript(this, "layer.msg('请选择学校!');");
			}
			else
			{
				bool flag2 = this.fuStudent.PostedFile != null && this.fuStudent.PostedFile.FileName.Length > 0;
				if (!flag2)
				{
					MessageBox.Show(this, "请选择Excel文件!");
					return;
				}
				bool flag3 = base.Request.Cookies["UserName"] == null;
				if (flag3)
				{
					MessageBox.Show(this, "登录超时请重新！");
					return;
				}
				bool flag4 = Path.GetExtension(this.fuStudent.PostedFile.FileName) != ".xls";
				if (flag4)
				{
					MessageBox.Show(this, "请选择Excel文件!");
					return;
				}
				UpLoad upLoad = new UpLoad();
				UpLoad.UploadFileInfo uploadFileInfo = upLoad.UpLoadFileTemp(this.fuStudent, base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
				string absolutePath = uploadFileInfo.AbsolutePath;
				dataTable = DataToExcel.getExcelData(absolutePath, out num);
				base.CheckIsHistory(false);
			}
			bool flag5 = this.dtRepeat.Columns.Count <= 0;
			if (flag5)
			{
				this.dtRepeat.Columns.Add("ClassName");
				this.dtRepeat.Columns.Add("SubjectName");
				this.dtRepeat.Columns.Add("TName");
				this.dtRepeat.Columns.Add("TeacherNo");
				this.dtRepeat.Columns.Add("TermId");
				this.dtRepeat.Columns.Add("GradeId");
				this.dtRepeat.Columns.Add("SubjectCode");
				this.dtRepeat.Columns.Add("ColumnId");
				this.dtRepeat.Columns.Add("ColumnPath");
				this.dtRepeat.Columns.Add("ClassId");
				this.dtRepeat.Columns.Add("IsHeadTeacher", typeof(bool));
			}
			int num3 = 0;
			StringBuilder stringBuilder = new StringBuilder();
			bool flag6 = num == 0;
			if (flag6)
			{
				bool flag7 = !dataTable.Columns.Contains("班级");
				if (flag7)
				{
					stringBuilder.Append("<li>未找到“班级”列</li>");
				}
				else
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						this.modelClass = this.bllClass.GetModel(dataRow["班级"].ToString(), this.Area_Grade1.CurrentColumnId.Value.ToString(), this.Area_Grade1.SelectedSchoolYear);
						bool flag8 = this.modelClass == null;
						if (flag8)
						{
							stringBuilder.Append("<li>班级:" + dataRow["班级"].ToString() + "不存在！</li>");
						}
						else
						{
							this.modelGrade = this.bllGrade.GetModel(this.modelClass.GradeId);
							YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(this.modelGrade.SchoolColumnId.ToString());
							bool flag9 = jc_TermInfos == null;
							if (flag9)
							{
								jc_TermInfos = new YunEdu.Model.JC_TermInfos();
							}
							string text = dataRow["班主任"].ToString();
							bool flag10 = !string.IsNullOrEmpty(text);
							if (flag10)
							{
								DataSet list = this.bllTeacher.GetList(string.Format("TName='{0}' and '{1}' like ColumnPath+'%'", text, this.modelClass.SchoolColumnPath));
								bool flag11 = list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0;
								if (flag11)
								{
									bool flag12 = list.Tables[0].Rows.Count == 1;
									if (flag12)
									{
										this.modelClass.HeadTeacherName = text;
										this.modelClass.TeacherNo = list.Tables[0].Rows[0]["UserNo"].ToString();
										bool flag13 = this.bllClass.Update(this.modelClass);
										if (flag13)
										{
											num3++;
										}
									}
									else
									{
										DataRow dataRow2 = this.dtRepeat.NewRow();
										dataRow2["ClassName"] = dataRow["班级"].ToString();
										dataRow2["SubjectName"] = "班主任";
										dataRow2["TName"] = text;
										dataRow2["TermId"] = jc_TermInfos.ID;
										dataRow2["ClassId"] = this.modelClass.ID;
										dataRow2["GradeId"] = this.modelGrade.ID;
										dataRow2["SubjectCode"] = "";
										dataRow2["ColumnId"] = this.modelClass.SchoolId;
										dataRow2["ColumnPath"] = this.modelClass.SchoolColumnPath;
										string text2 = "";
										foreach (object obj2 in list.Tables[0].Rows)
										{
											DataRow dataRow3 = (DataRow)obj2;
											text2 = text2 + dataRow3["UserNo"].ToString() + ",";
										}
										text2 = text2.Substring(0, text2.LastIndexOf(","));
										dataRow2["TeacherNo"] = text2;
										dataRow2["IsHeadTeacher"] = true;
										this.dtRepeat.Rows.Add(dataRow2);
									}
								}
								else
								{
									stringBuilder.Append("<li>班主任:" + text + "不存在！</li>");
								}
							}
							else
							{
								stringBuilder.Append("<li>班级:" + dataRow["班级"].ToString() + "班主任姓名不能为空！</li>");
							}
							this.bllSubject.DeleteByClassID(this.modelClass.ID);
							DataTable dataTable2 = GetRecordByPageOrder.GetModel("JC_GradeSubjectConfig a left join Site_Dictionary b on b.DictTypeId=28 and a.SubjectCode=b.DictValue ", "a.SubjectCode,b.DictText SubjectName", string.Format("a.GradeCode='{0}' and a.PropertyCode in ('{1}','3') and a.ColumnId={2}", this.modelGrade.GradeCode, this.modelClass.ClassPropertyCode, this.modelGrade.SchoolColumnId), null).Tables[0];
							foreach (object obj3 in dataTable2.Rows)
							{
								DataRow dataRow4 = (DataRow)obj3;
								bool flag14 = dataTable.Columns.IndexOf(dataRow4["SubjectName"].ToString()) <= 0;
								if (flag14)
								{
									stringBuilder.Append("<li>科目：" + dataRow4["SubjectName"].ToString() + "不存在！</li>");
								}
								else
								{
									string text3 = dataRow[dataRow4["SubjectName"].ToString()].ToString().Trim();
									DataSet list = this.bllTeacher.GetList(string.Format("TName='{0}' and '{1}' like ColumnPath+'%'", text3, this.modelClass.SchoolColumnPath));
									bool flag15 = list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0;
									if (flag15)
									{
										bool flag16 = list.Tables[0].Rows.Count == 1;
										if (flag16)
										{
											this.modelSubject.TermID = jc_TermInfos.ID;
											this.modelSubject.GradeID = this.modelGrade.ID;
											this.modelSubject.ClassID = this.modelClass.ID;
											this.modelSubject.SubjectCode = dataRow4["SubjectCode"].ToString();
											this.modelSubject.LastEditBy = new Guid(base.UserId);
											this.modelSubject.LastEditDate = new DateTime?(DateTime.Now);
											this.modelSubject.TeacherNo = list.Tables[0].Rows[0]["UserNo"].ToString();
											this.modelSubject.TName = text3;
											this.modelSubject.StatusCode = "1";
											this.modelSubject.CreateDate = new DateTime?(DateTime.Now);
											this.modelSubject.ColumnId = this.modelGrade.SchoolColumnId;
											this.modelSubject.ColumnPath = this.modelGrade.SchoolColumnPath;
											this.modelSubject.SchoolYear = this.modelGrade.SchoolYear;
											bool flag17 = this.bllSubject.Add(this.modelSubject);
											if (flag17)
											{
												this.bllSubject.UpdateSubjectTeacher(this.modelSubject.ClassID, this.modelSubject.SubjectCode, new Guid(list.Tables[0].Rows[0]["UserID"].ToString()));
												num3++;
											}
										}
										else
										{
											DataRow dataRow5 = this.dtRepeat.NewRow();
											dataRow5["ClassName"] = dataRow["班级"].ToString();
											dataRow5["SubjectName"] = dataRow4["SubjectName"].ToString();
											dataRow5["TName"] = text3;
											dataRow5["TermId"] = jc_TermInfos.ID;
											dataRow5["ClassId"] = this.modelClass.ID;
											dataRow5["GradeId"] = this.modelGrade.ID;
											dataRow5["SubjectCode"] = dataRow4["SubjectCode"].ToString();
											dataRow5["ColumnId"] = this.modelClass.SchoolId;
											dataRow5["ColumnPath"] = this.modelClass.SchoolColumnPath;
											string text4 = "";
											foreach (object obj4 in list.Tables[0].Rows)
											{
												DataRow dataRow6 = (DataRow)obj4;
												text4 = text4 + dataRow6["UserNo"].ToString() + ",";
											}
											text4 = text4.Substring(0, text4.LastIndexOf(","));
											dataRow5["TeacherNo"] = text4;
											dataRow5["IsHeadTeacher"] = false;
											this.dtRepeat.Rows.Add(dataRow5);
										}
									}
									else
									{
										bool flag18 = text3 != "";
										if (flag18)
										{
											stringBuilder.Append("<li>教师:" + text3 + "不存在！</li>");
										}
									}
								}
							}
						}
					}
					this.BindDataRepeat();
					this.lblMessage.Visible = true;
					this.lblMessage.Text = "<li>共计有:" + num3.ToString() + "导入成功！</li>" + stringBuilder.ToString();
					this.Bind();
				}
			}
		}

		// Token: 0x0600032B RID: 811 RVA: 0x0003C074 File Offset: 0x0003A274
		private void BindDataRepeat()
		{
			bool flag = this.dtRepeat != null && this.dtRepeat.Rows.Count > 0;
			if (flag)
			{
				this.gvRepeat.DataSource = this.dtRepeat;
				this.gvRepeat.DataBind();
				this.ClassInfos.Visible = false;
				this.tname_repeat.Visible = true;
				this.ViewState["dtRepeat"] = this.dtRepeat;
			}
		}

		// Token: 0x0600032C RID: 812 RVA: 0x0003C0F8 File Offset: 0x0003A2F8
		public List<FileInfo> getFile(string path, string extName)
		{
			this.getdir(path, extName);
			return this.lst;
		}

		// Token: 0x0600032D RID: 813 RVA: 0x0003C11C File Offset: 0x0003A31C
		private void getdir(string path, string extName)
		{
			try
			{
				string[] directories = Directory.GetDirectories(path);
				DirectoryInfo directoryInfo = new DirectoryInfo(path);
				FileInfo[] files = directoryInfo.GetFiles();
				bool flag = files.Length != 0 || directories.Length != 0;
				if (flag)
				{
					foreach (FileInfo fileInfo in files)
					{
						bool flag2 = extName.ToLower().IndexOf(fileInfo.Extension.ToLower()) >= 0;
						if (flag2)
						{
							this.lst.Add(fileInfo);
						}
					}
					foreach (string path2 in directories)
					{
						this.getdir(path2, extName);
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600032E RID: 814 RVA: 0x0003C1E8 File Offset: 0x0003A3E8
		protected void gvRepeat_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			bool flag = e.Row.RowType == DataControlRowType.DataRow;
			if (flag)
			{
				DropDownList dropDownList = e.Row.FindControl("ddlRepeatTeacher") as DropDownList;
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				string[] array = dataRowView["TeacherNo"].ToString().Split(new char[]
				{
					','
				});
				for (int i = 0; i < array.Length; i++)
				{
					dropDownList.Items.Add(new ListItem(array[i], array[i]));
				}
			}
		}

		// Token: 0x0600032F RID: 815 RVA: 0x0003C288 File Offset: 0x0003A488
		protected void btnConfirm_Click(object sender, EventArgs e)
		{
			YunEdu.Model.JC_ClassInfos jc_ClassInfos = new YunEdu.Model.JC_ClassInfos();
			YunEdu.BLL.JC_ClassInfos jc_ClassInfos2 = new YunEdu.BLL.JC_ClassInfos();
			try
			{
				base.CheckIsHistory(false);
				this.dtRepeat = (this.ViewState["dtRepeat"] as DataTable);
				StringBuilder stringBuilder = new StringBuilder();
				int num = 0;
				foreach (object obj in this.gvRepeat.Rows)
				{
					GridViewRow gridViewRow = (GridViewRow)obj;
					DropDownList dropDownList = gridViewRow.FindControl("ddlRepeatTeacher") as DropDownList;
					bool flag = !string.IsNullOrEmpty(dropDownList.SelectedValue);
					if (flag)
					{
						DataRow dataRow = this.dtRepeat.Rows[gridViewRow.RowIndex];
						bool flag2 = (bool)dataRow["IsHeadTeacher"];
						bool flag3 = flag2;
						if (flag3)
						{
							jc_ClassInfos = jc_ClassInfos2.GetModel(new Guid(dataRow["ClassId"].ToString()));
							bool flag4 = jc_ClassInfos != null;
							if (flag4)
							{
								jc_ClassInfos.TeacherNo = dropDownList.SelectedValue;
								jc_ClassInfos.HeadTeacherName = dataRow["TName"].ToString();
								bool flag5 = jc_ClassInfos2.Update(jc_ClassInfos);
								if (flag5)
								{
									num++;
								}
							}
						}
						else
						{
							this.modelSubject.TermID = new Guid(dataRow["TermID"].ToString());
							this.modelSubject.GradeID = new Guid(dataRow["GradeId"].ToString());
							this.modelSubject.ClassID = new Guid(dataRow["ClassId"].ToString());
							this.modelSubject.SubjectCode = dataRow["SubjectCode"].ToString();
							this.modelSubject.LastEditBy = new Guid(base.UserId);
							this.modelSubject.LastEditDate = new DateTime?(DateTime.Now);
							this.modelSubject.TeacherNo = dropDownList.SelectedValue;
							this.modelSubject.TName = dataRow["TName"].ToString();
							this.modelSubject.StatusCode = "1";
							this.modelSubject.CreateDate = new DateTime?(DateTime.Now);
							this.modelSubject.ColumnId = new int?(int.Parse(dataRow["ColumnId"].ToString()));
							this.modelSubject.ColumnPath = dataRow["ColumnPath"].ToString();
							this.modelSubject.SchoolYear = new YunEdu.BLL.JC_TermInfos().GetModel(this.modelSubject.TermID).SchoolYear;
							bool flag6 = this.bllSubject.Add(this.modelSubject);
							if (flag6)
							{
								this.bllSubject.UpdateSubjectTeacher(this.modelSubject.ClassID, this.modelSubject.SubjectCode, this.bllTeacher.GetModelByUserNo(this.modelSubject.TeacherNo).UserID);
								num++;
							}
						}
					}
				}
				this.ClassInfos.Visible = true;
				this.tname_repeat.Visible = false;
				this.lblMessage.Text = "<li>共计有:" + num.ToString() + "导入成功！</li>";
				this.ViewState["dtRepeat"] = null;
			}
			catch (Exception)
			{
				throw;
			}
			this.Bind();
		}

		// Token: 0x06000330 RID: 816 RVA: 0x0003C644 File Offset: 0x0003A844
		protected void btnDownload_Click(object sender, EventArgs e)
		{
			base.Response.Clear();
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("任课教师模板.xls", Encoding.UTF8));
			string filename = base.Server.MapPath("/ECB.PC/template/任课教师模板.xls");
			base.Response.TransmitFile(filename);
		}

		// Token: 0x04000691 RID: 1681
		private DataSet ds = new DataSet();

		// Token: 0x04000692 RID: 1682
		private string strWhere = string.Empty;

		// Token: 0x04000693 RID: 1683
		private List<FileInfo> lst = new List<FileInfo>();

		// Token: 0x04000694 RID: 1684
		private DataTable dtRepeat = new DataTable();

		// Token: 0x04000695 RID: 1685
		private YunEdu.BLL.aspnet_Membership bll_membership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04000696 RID: 1686
		private ECB.PC.BLL.JC_Subjects bllSubject = new ECB.PC.BLL.JC_Subjects();

		// Token: 0x04000697 RID: 1687
		private ECB.PC.Model.JC_Subjects modelSubject = new ECB.PC.Model.JC_Subjects();

		// Token: 0x04000698 RID: 1688
		private ECB.PC.BLL.JC_ClassInfos bllClass = new ECB.PC.BLL.JC_ClassInfos();

		// Token: 0x04000699 RID: 1689
		private ECB.PC.Model.JC_ClassInfos modelClass = new ECB.PC.Model.JC_ClassInfos();

		// Token: 0x0400069A RID: 1690
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x0400069B RID: 1691
		private YunEdu.Model.JC_GradeInfos modelGrade = new YunEdu.Model.JC_GradeInfos();

		// Token: 0x0400069C RID: 1692
		private YunEdu.BLL.UserInfos bllTeacher = new YunEdu.BLL.UserInfos();

		// Token: 0x0400069D RID: 1693
		private YunEdu.Model.UserInfos modelTeacher = new YunEdu.Model.UserInfos();

		// Token: 0x0400069E RID: 1694
		private DataTable dtType = new YunEdu.BLL.Site_DictType().GetAllList().Tables[0];

		// Token: 0x0400069F RID: 1695
		protected HtmlForm form1;

		// Token: 0x040006A0 RID: 1696
		protected HtmlGenericControl ClassInfos;

		// Token: 0x040006A1 RID: 1697
		protected Panel pnlButtons;

		// Token: 0x040006A2 RID: 1698
		protected Area_Grade Area_Grade1;

		// Token: 0x040006A3 RID: 1699
		protected TextBox txtAreaName;

		// Token: 0x040006A4 RID: 1700
		protected Button btnSearch;

		// Token: 0x040006A5 RID: 1701
		protected Button btnDel;

		// Token: 0x040006A6 RID: 1702
		protected Button btnAdd;

		// Token: 0x040006A7 RID: 1703
		protected Button btnSort;

		// Token: 0x040006A8 RID: 1704
		protected Panel pnlImportStudent;

		// Token: 0x040006A9 RID: 1705
		protected Button btnDownload;

		// Token: 0x040006AA RID: 1706
		protected FileUpload fuStudent;

		// Token: 0x040006AB RID: 1707
		protected Button btnImport;

		// Token: 0x040006AC RID: 1708
		protected GridView gvData;

		// Token: 0x040006AD RID: 1709
		protected AspNetPager AspNetPager1;

		// Token: 0x040006AE RID: 1710
		protected HtmlGenericControl tname_repeat;

		// Token: 0x040006AF RID: 1711
		protected GridView gvRepeat;

		// Token: 0x040006B0 RID: 1712
		protected Button btnConfirm;

		// Token: 0x040006B1 RID: 1713
		protected Label lblMessage;
	}
}
