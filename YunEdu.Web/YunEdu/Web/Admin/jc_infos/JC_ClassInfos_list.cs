using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using XYArea.Grade;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000139 RID: 313
	public class JC_ClassInfos_list : AdminCommonJC
	{
		// Token: 0x06000896 RID: 2198 RVA: 0x000BCEAC File Offset: 0x000BB0AC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Area_Grade1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Area_Grade1.RoleLevel = base.RoleLevel;
				this.Area_Grade1.UserName = base.UserName;
				this.Area_Grade1.UserId = base.UserId;
				base.PreRenderComplete += this.Page_Render;
			}
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x000BCF1C File Offset: 0x000BB11C
		protected void Page_Render(object sender, EventArgs e)
		{
			if (this.Area_Grade1.CurrentLevel > 3)
			{
				this.Bind();
			}
			this.OnLoadComplete(e);
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x000BCF58 File Offset: 0x000BB158
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			this.gvData.Columns[0].Visible = this.btnDel.Visible;
		}

		// Token: 0x06000899 RID: 2201 RVA: 0x000BCF84 File Offset: 0x000BB184
		public void Bind()
		{
			this.strWhere = this.GetStrWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_ClassInfos a left join ecb_place b on a.PlaceId=b.Id", this.strWhere, null);
			this.gvData.DataSource = GetRecordByPageOrder.GetList("JC_ClassInfos a left join ecb_place b on a.PlaceId=b.Id", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.Name", this.strWhere, "OrderId,ClassName", null);
			this.gvData.DataBind();
		}

		// Token: 0x0600089A RID: 2202 RVA: 0x000BD000 File Offset: 0x000BB200
		private string GetStrWhere()
		{
			base.CheckIsHistory(this.Area_Grade1.IsHistory);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("(CHARINDEX('{0}|',SchoolColumnPath)>0 OR SchoolId={1}) and  SchoolYear='{2}' and ClassTypeCode<>'4'", this.Area_Grade1.CurrentColumnPath, this.Area_Grade1.CurrentColumnId, this.Area_Grade1.SelectedSchoolYear);
			if (!string.IsNullOrEmpty(this.Area_Grade1.GradeId))
			{
				stringBuilder.AppendFormat(" AND GradeId='{0}'", this.Area_Grade1.GradeId);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600089B RID: 2203 RVA: 0x000BD088 File Offset: 0x000BB288
		public string GetType(object obj, string typeName)
		{
			string result = string.Empty;
			if (obj != null)
			{
				this.dtType.DefaultView.RowFilter = "DictTypeNo='" + typeName + "'";
				if (this.dtType.DefaultView.Count > 0)
				{
					this.ds.Clear();
					this.ds = new YunEdu.BLL.Site_Dictionary().GetList(string.Concat(new object[]
					{
						"DictTypeId=",
						this.dtType.DefaultView.ToTable().Rows[0]["DictTypeId"],
						" AND DictValue='",
						obj.ToString(),
						"'"
					}));
					if (this.ds.Tables[0].Rows.Count > 0)
					{
						result = this.ds.Tables[0].Rows[0]["DictText"].ToString();
					}
				}
			}
			return result;
		}

		// Token: 0x0600089C RID: 2204 RVA: 0x000BD194 File Offset: 0x000BB394
		public string GetSchool(object obj)
		{
			string result = string.Empty;
			if (obj != null)
			{
				YunEdu.Model.BM_Areas bm_Areas = new YunEdu.Model.BM_Areas();
				bm_Areas = new YunEdu.BLL.BM_Areas().GetModel(int.Parse(obj.ToString()));
				if (bm_Areas != null)
				{
					result = bm_Areas.AreaName;
				}
			}
			return result;
		}

		// Token: 0x0600089D RID: 2205 RVA: 0x000BD1D4 File Offset: 0x000BB3D4
		public string GetTerm(string gradeId)
		{
			string result = string.Empty;
			if (!string.IsNullOrEmpty(gradeId))
			{
				DataSet list = new YunEdu.BLL.JC_TermInfos().GetList("id in (select termid from jc_gradeinfos where id='" + gradeId + "')");
				if (list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
				{
					result = string.Concat(new object[]
					{
						"[",
						list.Tables[0].Rows[0]["SchoolYear"],
						"]",
						list.Tables[0].Rows[0]["TermName"]
					});
				}
			}
			return result;
		}

		// Token: 0x0600089E RID: 2206 RVA: 0x000BD29C File Offset: 0x000BB49C
		public string GetGrade(object obj)
		{
			string result = string.Empty;
			if (obj != null)
			{
				YunEdu.Model.JC_GradeInfos jc_GradeInfos = new YunEdu.Model.JC_GradeInfos();
				jc_GradeInfos = new YunEdu.BLL.JC_GradeInfos().GetModel(new Guid(obj.ToString()));
				if (jc_GradeInfos != null)
				{
					result = jc_GradeInfos.GradeName;
				}
			}
			return result;
		}

		// Token: 0x0600089F RID: 2207 RVA: 0x000BD2DC File Offset: 0x000BB4DC
		private string GetClassDictType(object obj)
		{
			string result = string.Empty;
			if (obj != null)
			{
				this.ds.Clear();
				this.ds = new YunEdu.BLL.Site_Dictionary().GetList("DictValue='" + obj.ToString() + "'");
				if (this.ds.Tables[0].Rows.Count > 0)
				{
					result = this.ds.Tables[0].Rows[0]["DictText"].ToString();
				}
			}
			return result;
		}

		// Token: 0x060008A0 RID: 2208 RVA: 0x000BD370 File Offset: 0x000BB570
		protected void btnSort_Click(object sender, EventArgs e)
		{
			bool flag = false;
			for (int i = 0; i < this.gvData.Rows.Count; i++)
			{
				string value = ((HiddenField)this.gvData.Rows[i].FindControl("hfldId")).Value;
				int num;
				if (!int.TryParse(((TextBox)this.gvData.Rows[i].FindControl("txtSort")).Text.Trim(), out num))
				{
					num = 99;
				}
				flag = new YunEdu.BLL.JC_ClassInfos().Update("orderId=" + num, "id='" + value + "'");
			}
			if (flag)
			{
				this.Bind();
				MessageBox.Show(this, "保存排序成功！");
				return;
			}
			this.Bind();
			MessageBox.Show(this, "保存排序失败！");
		}

		// Token: 0x060008A1 RID: 2209 RVA: 0x000BD450 File Offset: 0x000BB650
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			base.Response.Redirect(string.Concat(new string[]
			{
				"JC_CLASSINFOS_EDIT.ASPX?t=",
				DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
				"&CtlId=",
				this.btnAdd.ClientID,
				"&MenuId=",
				base.Request.QueryString["MenuId"]
			}));
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x000BD4D0 File Offset: 0x000BB6D0
		protected void btnDelSelect_Click(object sender, EventArgs e)
		{
			int num = 0;
			for (int i = 0; i < this.gvData.Rows.Count; i++)
			{
				string value = ((HiddenField)this.gvData.Rows[i].FindControl("hfldId")).Value;
				CheckBox checkBox = (CheckBox)this.gvData.Rows[i].FindControl("chkItem1");
				if (checkBox.Checked)
				{
					YunEdu.Model.JC_ClassInfos model = new YunEdu.BLL.JC_ClassInfos().GetModel(new Guid(value));
					if (model != null)
					{
						if (new YunEdu.BLL.JC_StudentInfos().ExistsByClassID(new Guid(value)))
						{
							num++;
						}
						else
						{
							new YunEdu.BLL.JC_ClassInfos().DeleteAll(new Guid(value));
							if (new YunEdu.BLL.JC_ClassInfos().Delete(new Guid(value)))
							{
								YunEdu.Model.JC_GradeInfos model2 = new YunEdu.BLL.JC_GradeInfos().GetModel(model.GradeId);
								if (model2 != null)
								{
									model2.ClassNum--;
									new YunEdu.BLL.JC_GradeInfos().Update(model2);
								}
							}
						}
					}
				}
			}
			if (num > 0)
			{
				MessageBox.Show(this, "删除失败！班级存在学生！");
				return;
			}
			this.Bind();
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x000BD612 File Offset: 0x000BB812
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060008A4 RID: 2212 RVA: 0x000BD61A File Offset: 0x000BB81A
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x000BD624 File Offset: 0x000BB824
		protected void btnImport_Click(object sender, EventArgs e)
		{
			int num = 0;
			DataTable dataTable = null;
			if (this.Area_Grade1.CurrentLevel < 4)
			{
				MessageBox.ResponseScript(this, "layer.msg('请选择学校!');");
			}
			else
			{
				if (this.fuStudent.PostedFile == null || this.fuStudent.PostedFile.FileName.Length <= 0)
				{
					MessageBox.Show(this, "请选择Excel文件!");
					return;
				}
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
				string absolutePath = uploadFileInfo.AbsolutePath;
				dataTable = DataToExcel.getExcelData(absolutePath, out num);
				base.CheckIsHistory(false);
			}
			if (this.dtRepeat.Columns.Count <= 0)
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
			int num2 = 0;
			StringBuilder stringBuilder = new StringBuilder();
			YunEdu.BLL.JC_ClassInfos jc_ClassInfos = new YunEdu.BLL.JC_ClassInfos();
			YunEdu.Model.JC_ClassInfos jc_ClassInfos2 = new YunEdu.Model.JC_ClassInfos();
			YunEdu.BLL.JC_GradeInfos jc_GradeInfos = new YunEdu.BLL.JC_GradeInfos();
			YunEdu.Model.JC_GradeInfos jc_GradeInfos2 = new YunEdu.Model.JC_GradeInfos();
			YunEdu.BLL.UserInfos userInfos = new YunEdu.BLL.UserInfos();
			new YunEdu.Model.UserInfos();
			if (num == 0)
			{
				if (!dataTable.Columns.Contains("班级"))
				{
					stringBuilder.Append("<li>未找到“班级”列</li>");
					return;
				}
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					jc_ClassInfos2 = jc_ClassInfos.GetModel(dataRow["班级"].ToString(), this.Area_Grade1.CurrentColumnId.Value.ToString());
					if (jc_ClassInfos2 == null)
					{
						stringBuilder.Append("<li>班级:" + dataRow["班级"].ToString() + "不存在！</li>");
					}
					else
					{
						jc_GradeInfos2 = jc_GradeInfos.GetModel(jc_ClassInfos2.GradeId);
						YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(jc_GradeInfos2.SchoolColumnId.ToString());
						if (jc_TermInfos == null)
						{
							jc_TermInfos = new YunEdu.Model.JC_TermInfos();
						}
						string text = dataRow["班主任"].ToString();
						if (!string.IsNullOrEmpty(text))
						{
							DataSet list = userInfos.GetList(string.Format("TName='{0}' and ColumnId={1}", text, jc_ClassInfos2.SchoolId));
							if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
							{
								if (list.Tables[0].Rows.Count == 1)
								{
									jc_ClassInfos2.HeadTeacherName = text;
									jc_ClassInfos2.TeacherNo = list.Tables[0].Rows[0]["UserNo"].ToString();
									if (jc_ClassInfos.Update(jc_ClassInfos2))
									{
										num2++;
									}
								}
								else
								{
									DataRow dataRow2 = this.dtRepeat.NewRow();
									dataRow2["ClassName"] = dataRow["班级"].ToString();
									dataRow2["SubjectName"] = "班主任";
									dataRow2["TName"] = text;
									dataRow2["TermId"] = jc_TermInfos.ID;
									dataRow2["ClassId"] = jc_ClassInfos2.ID;
									dataRow2["GradeId"] = jc_GradeInfos2.ID;
									dataRow2["SubjectCode"] = "";
									dataRow2["ColumnId"] = jc_ClassInfos2.SchoolId;
									dataRow2["ColumnPath"] = jc_ClassInfos2.SchoolColumnPath;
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
						this.bllSubject.DeleteByClassID(jc_ClassInfos2.ID);
						DataTable dataTable2 = GetRecordByPageOrder.GetModel("JC_GradeSubjectConfig a left join Site_Dictionary b on b.DictTypeId=28 and a.SubjectCode=b.DictValue ", "a.SubjectCode,b.DictText SubjectName", string.Format("a.GradeCode='{0}' and a.PropertyCode in ('{1}','3') and a.ColumnId={2}", jc_GradeInfos2.GradeCode, jc_ClassInfos2.ClassPropertyCode, jc_GradeInfos2.SchoolColumnId), null).Tables[0];
						foreach (object obj3 in dataTable2.Rows)
						{
							DataRow dataRow4 = (DataRow)obj3;
							if (dataTable.Columns.IndexOf(dataRow4["SubjectName"].ToString()) <= 0)
							{
								stringBuilder.Append("<li>科目：" + dataRow4["SubjectName"].ToString() + "不存在！</li>");
							}
							else
							{
								string text3 = dataRow[dataRow4["SubjectName"].ToString()].ToString().Trim();
								DataSet list = userInfos.GetList(string.Format("TName='{0}' and ColumnId={1}", text3, jc_ClassInfos2.SchoolId));
								if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
								{
									if (list.Tables[0].Rows.Count == 1)
									{
										this.modelSubject.TermID = jc_TermInfos.ID;
										this.modelSubject.GradeID = jc_GradeInfos2.ID;
										this.modelSubject.ClassID = jc_ClassInfos2.ID;
										this.modelSubject.SubjectCode = dataRow4["SubjectCode"].ToString();
										this.modelSubject.LastEditBy = new Guid(base.UserId);
										this.modelSubject.LastEditDate = new DateTime?(DateTime.Now);
										this.modelSubject.TeacherNo = list.Tables[0].Rows[0]["UserNo"].ToString();
										this.modelSubject.TName = text3;
										this.modelSubject.StatusCode = "1";
										this.modelSubject.CreateDate = new DateTime?(DateTime.Now);
										this.modelSubject.ColumnId = jc_GradeInfos2.SchoolColumnId;
										this.modelSubject.ColumnPath = jc_GradeInfos2.SchoolColumnPath;
										this.modelSubject.SchoolYear = jc_GradeInfos2.SchoolYear;
										if (this.bllSubject.Add(this.modelSubject))
										{
											YunEdu.Model.aspnet_Membership modelByUserName = this.bll_membership.GetModelByUserName(this.modelSubject.TeacherNo);
											this.bllSubject.UpdateSubjectTeacher(this.modelSubject.ClassID, this.modelSubject.SubjectCode, modelByUserName.UserId);
											num2++;
										}
									}
									else
									{
										DataRow dataRow5 = this.dtRepeat.NewRow();
										dataRow5["ClassName"] = dataRow["班级"].ToString();
										dataRow5["SubjectName"] = dataRow4["SubjectName"].ToString();
										dataRow5["TName"] = text3;
										dataRow5["TermId"] = jc_TermInfos.ID;
										dataRow5["ClassId"] = jc_ClassInfos2.ID;
										dataRow5["GradeId"] = jc_GradeInfos2.ID;
										dataRow5["SubjectCode"] = dataRow4["SubjectCode"].ToString();
										dataRow5["ColumnId"] = jc_ClassInfos2.SchoolId;
										dataRow5["ColumnPath"] = jc_ClassInfos2.SchoolColumnPath;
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
								else if (text3 != "")
								{
									stringBuilder.Append("<li>教师:" + text3 + "不存在！</li>");
								}
							}
						}
					}
				}
				this.BindDataRepeat();
				this.lblMessage.Visible = true;
				this.lblMessage.Text = "<li>共计有:" + num2.ToString() + "导入成功！</li>" + stringBuilder.ToString();
				this.Bind();
			}
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x000BE174 File Offset: 0x000BC374
		private void BindDataRepeat()
		{
			if (this.dtRepeat != null && this.dtRepeat.Rows.Count > 0)
			{
				this.gvRepeat.DataSource = this.dtRepeat;
				this.gvRepeat.DataBind();
				this.ClassInfos.Visible = false;
				this.tname_repeat.Visible = true;
				this.ViewState["dtRepeat"] = this.dtRepeat;
			}
		}

		// Token: 0x060008A7 RID: 2215 RVA: 0x000BE1E6 File Offset: 0x000BC3E6
		public List<FileInfo> getFile(string path, string extName)
		{
			this.getdir(path, extName);
			return this.lst;
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x000BE1F8 File Offset: 0x000BC3F8
		private void getdir(string path, string extName)
		{
			try
			{
				string[] directories = Directory.GetDirectories(path);
				DirectoryInfo directoryInfo = new DirectoryInfo(path);
				FileInfo[] files = directoryInfo.GetFiles();
				if (files.Length != 0 || directories.Length != 0)
				{
					foreach (FileInfo fileInfo in files)
					{
						if (extName.ToLower().IndexOf(fileInfo.Extension.ToLower()) >= 0)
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

		// Token: 0x060008A9 RID: 2217 RVA: 0x000BE2A0 File Offset: 0x000BC4A0
		protected void gvRepeat_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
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

		// Token: 0x060008AA RID: 2218 RVA: 0x000BE32C File Offset: 0x000BC52C
		protected void btnConfirm_Click(object sender, EventArgs e)
		{
			YunEdu.Model.JC_ClassInfos jc_ClassInfos = new YunEdu.Model.JC_ClassInfos();
			YunEdu.BLL.JC_ClassInfos jc_ClassInfos2 = new YunEdu.BLL.JC_ClassInfos();
			try
			{
				base.CheckIsHistory(false);
				this.dtRepeat = (this.ViewState["dtRepeat"] as DataTable);
				new StringBuilder();
				int num = 0;
				foreach (object obj in this.gvRepeat.Rows)
				{
					GridViewRow gridViewRow = (GridViewRow)obj;
					DropDownList dropDownList = gridViewRow.FindControl("ddlRepeatTeacher") as DropDownList;
					if (!string.IsNullOrEmpty(dropDownList.SelectedValue))
					{
						DataRow dataRow = this.dtRepeat.Rows[gridViewRow.RowIndex];
						bool flag = (bool)dataRow["IsHeadTeacher"];
						if (flag)
						{
							jc_ClassInfos = jc_ClassInfos2.GetModel(new Guid(dataRow["ClassId"].ToString()));
							if (jc_ClassInfos != null)
							{
								jc_ClassInfos.TeacherNo = dropDownList.SelectedValue;
								jc_ClassInfos.HeadTeacherName = dataRow["TName"].ToString();
								if (jc_ClassInfos2.Update(jc_ClassInfos))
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
							if (this.bllSubject.Add(this.modelSubject))
							{
								YunEdu.Model.aspnet_Membership modelByUserName = this.bll_membership.GetModelByUserName(this.modelSubject.TeacherNo);
								this.bllSubject.UpdateSubjectTeacher(this.modelSubject.ClassID, this.modelSubject.SubjectCode, modelByUserName.UserId);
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

		// Token: 0x060008AB RID: 2219 RVA: 0x000BE6AC File Offset: 0x000BC8AC
		protected void btnDownload_Click(object sender, EventArgs e)
		{
			base.Response.Clear();
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("任课教师模板.xls", Encoding.UTF8));
			string filename = base.Server.MapPath("/Admin/jc_infos/templates/任课教师模板.xls");
			base.Response.TransmitFile(filename);
		}

		// Token: 0x0400102E RID: 4142
		private DataSet ds = new DataSet();

		// Token: 0x0400102F RID: 4143
		private string strWhere = string.Empty;

		// Token: 0x04001030 RID: 4144
		private List<FileInfo> lst = new List<FileInfo>();

		// Token: 0x04001031 RID: 4145
		private DataTable dtRepeat = new DataTable();

		// Token: 0x04001032 RID: 4146
		private AdminCommon ac = new AdminCommon();

		// Token: 0x04001033 RID: 4147
		private YunEdu.BLL.aspnet_Membership bll_membership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04001034 RID: 4148
		private YunEdu.BLL.JC_Subjects bllSubject = new YunEdu.BLL.JC_Subjects();

		// Token: 0x04001035 RID: 4149
		private YunEdu.Model.JC_Subjects modelSubject = new YunEdu.Model.JC_Subjects();

		// Token: 0x04001036 RID: 4150
		private DataTable dtType = new YunEdu.BLL.Site_DictType().GetAllList().Tables[0];

		// Token: 0x04001037 RID: 4151
		protected HtmlForm form1;

		// Token: 0x04001038 RID: 4152
		protected HtmlGenericControl ClassInfos;

		// Token: 0x04001039 RID: 4153
		protected Panel pnlButtons;

		// Token: 0x0400103A RID: 4154
		protected Area_Grade Area_Grade1;

		// Token: 0x0400103B RID: 4155
		protected TextBox txtAreaName;

		// Token: 0x0400103C RID: 4156
		protected Button btnSearch;

		// Token: 0x0400103D RID: 4157
		protected Button btnDel;

		// Token: 0x0400103E RID: 4158
		protected Button btnAdd;

		// Token: 0x0400103F RID: 4159
		protected Button btnSort;

		// Token: 0x04001040 RID: 4160
		protected Panel pnlImportStudent;

		// Token: 0x04001041 RID: 4161
		protected Button btnDownload;

		// Token: 0x04001042 RID: 4162
		protected FileUpload fuStudent;

		// Token: 0x04001043 RID: 4163
		protected Button btnImport;

		// Token: 0x04001044 RID: 4164
		protected GridView gvData;

		// Token: 0x04001045 RID: 4165
		protected AspNetPager AspNetPager1;

		// Token: 0x04001046 RID: 4166
		protected HtmlGenericControl tname_repeat;

		// Token: 0x04001047 RID: 4167
		protected GridView gvRepeat;

		// Token: 0x04001048 RID: 4168
		protected Button btnConfirm;

		// Token: 0x04001049 RID: 4169
		protected Label lblMessage;
	}
}
