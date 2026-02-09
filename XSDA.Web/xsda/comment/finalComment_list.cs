using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using XSDA.BLL;
using XSDA.Model;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace XSDA.Web.xsda.comment
{
	// Token: 0x02000014 RID: 20
	public class finalComment_list : AdminCommonJC
	{
		// Token: 0x06000070 RID: 112 RVA: 0x0000971C File Offset: 0x0000791C
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Class1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			this.Area_Class1.RoleLevel = base.RoleLevel;
			this.Area_Class1.UserName = base.UserName;
			this.Area_Class1.UserId = base.UserId;
			if (!base.IsPostBack)
			{
				this.BindTerm();
				this.Bind();
				if (GetRecordByPageOrder.GetCount("UserInfos", "UserId='" + base.UserId + "'", null) > 0)
				{
					this.btnStudentCommentPush.Visible = true;
				}
			}
		}

		// Token: 0x06000071 RID: 113 RVA: 0x000097B8 File Offset: 0x000079B8
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			this.chkAll1.Checked = false;
			this.gvInfo.Columns[0].Visible = (this.chkAll1.Visible = this.btnDel.Visible);
			if (base.modelAreaUser.ColumnDepth > 3)
			{
				this.gvInfo.Columns[1].Visible = false;
			}
			if (this.gvInfo.Rows.Count == 0)
			{
				this.chkAll1.Visible = (this.btnDel.Visible = false);
			}
			if (base.RoleLevel.Contains(7.ToString()) || base.RoleLevel.Contains(8.ToString()))
			{
				this.ddlSearchType.Visible = false;
				this.pnlImport.Visible = false;
				this.txtKeywords.Attributes["placeholder"] = "评语内容";
			}
		}

		// Token: 0x06000072 RID: 114 RVA: 0x000098B8 File Offset: 0x00007AB8
		private void Bind()
		{
			this.AspNetPager1.RecordCount = this.bllComment.GetRecordCount(this.GetWhere());
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList("DA_XS_Comment", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", this.GetWhere(), "CommentTime desc", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00009928 File Offset: 0x00007B28
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder(string.Concat(new object[]
			{
				"Type='",
				2,
				"'AND(SchoolColumnPath='",
				this.Area_Class1.CurrentColumnPath,
				"'OR SchoolColumnPath LIKE '",
				this.Area_Class1.CurrentColumnPath,
				"|%')"
			}));
			stringBuilder.AppendFormat(" and id NOT IN(SELECT comment.ID FROM DA_XS_Comment comment WHERE comment.SchoolColumnId=DA_XS_Comment.SchoolColumnId AND comment.TermId=DA_XS_Comment.TermId AND comment.GradeId=DA_XS_Comment.GradeId AND comment.ClassId=DA_XS_Comment.ClassId AND comment.StudentId=DA_XS_Comment.StudentId AND comment.CreatorType='{0}' AND comment.StudentId!=comment.CreatorUserId)", 1);
			if (this.Area_Class1.CurrentLevel > 3)
			{
				stringBuilder.Append(" and SchoolYear='" + this.Area_Class1.SchoolYear + "'");
			}
			if (base.RoleLevel.Contains(7.ToString()))
			{
				stringBuilder.AppendFormat(" and StudentId='{0}' and CreatorUserId=StudentId", base.UserId);
			}
			else if (base.RoleLevel.Contains(8.ToString()))
			{
				stringBuilder.AppendFormat(" and StudentId='{0}'and CreatorType='{1}'", base.StudentId, 2);
			}
			else if (!string.IsNullOrEmpty(this.Area_Class1.ClassId))
			{
				stringBuilder.AppendFormat(" and ClassId='{0}'", this.Area_Class1.ClassId);
			}
			else if (!string.IsNullOrEmpty(this.Area_Class1.GradeId))
			{
				stringBuilder.AppendFormat(" and GradeId='{0}'", this.Area_Class1.GradeId);
			}
			if (!string.IsNullOrEmpty(this.ddlTerm.SelectedValue.Trim()))
			{
				stringBuilder.AppendFormat(" and TermId='{0}'", DataSecurity.FilteSQLStrAll(this.ddlTerm.SelectedValue.Trim()));
			}
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				if (this.ddlSearchType.SelectedValue == "0")
				{
					stringBuilder.AppendFormat(" and Contents like'%{0}%'", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
				}
				else
				{
					stringBuilder.AppendFormat(" and StudentId in (select id from JC_StudentInfos WHERE ColumnId=SchoolColumnId AND JC_StudentInfos.GradeID=DA_XS_Comment.GradeID AND JC_StudentInfos.ClassID=DA_XS_Comment.ClassID and StudentName like '%{0}%')", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
				}
			}
			if (base.RoleLevel.Contains(6.ToString()))
			{
				stringBuilder.AppendFormat(string.Concat(new string[]
				{
					" and classid in(select id from JC_ClassInfos where TeacherNo='",
					base.UserName,
					"'and SchoolYear='",
					base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear,
					"') "
				}), new object[0]);
				stringBuilder.AppendFormat(" and CreatorType='{0}'", 3);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00009BD8 File Offset: 0x00007DD8
		private void BindTerm()
		{
			YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(this.Area_Class1.CurrentColumnId.ToString());
			if (this.Area_Class1.CurrentLevel.Value > 3 && jc_TermInfos != null)
			{
				if (!base.IsPostBack)
				{
					this.ddlTerm.SelectedValue = jc_TermInfos.ID.ToString();
				}
				GetRecordByPageOrder.BindDropDownList(this.ddlTerm, new YunEdu.BLL.JC_TermInfos().GetList(string.Concat(new object[]
				{
					"SchoolYear='",
					jc_TermInfos.SchoolYear,
					"' and SchoolColumnId=",
					jc_TermInfos.SchoolColumnId
				})).Tables[0], "", "TermName", "ID", "请选择学期", "");
				return;
			}
			GetRecordByPageOrder.BindDropDownList(this.ddlTerm, null, "", "", "", "学期", "");
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00009CE4 File Offset: 0x00007EE4
		public string GetSchoolName(string strSchoolId)
		{
			string result = string.Empty;
			if (!string.IsNullOrEmpty(strSchoolId))
			{
				this.modelBM = this.bllBM.GetModel(int.Parse(strSchoolId));
				if (this.modelBM != null)
				{
					result = this.modelBM.AreaName;
				}
			}
			return result;
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00009D2C File Offset: 0x00007F2C
		public string GetTermName(Guid termId)
		{
			string result = string.Empty;
			if (termId != Guid.Empty)
			{
				YunEdu.Model.JC_TermInfos model = new YunEdu.BLL.JC_TermInfos().GetModel(termId);
				if (model != null)
				{
					result = model.TermName;
				}
			}
			return result;
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00009D64 File Offset: 0x00007F64
		public string GetClassName(Guid classId)
		{
			string result = string.Empty;
			if (classId != Guid.Empty)
			{
				YunEdu.Model.JC_ClassInfos model = new YunEdu.BLL.JC_ClassInfos().GetModel(classId);
				if (model != null)
				{
					result = model.ClassName;
				}
			}
			return result;
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00009D9C File Offset: 0x00007F9C
		public string GetStudentName(Guid studentId)
		{
			string result = string.Empty;
			if (studentId != Guid.Empty)
			{
				this.modelStudentInfos = this.bllStudentInfos.GetModel(studentId);
				if (this.modelStudentInfos != null)
				{
					result = this.modelStudentInfos.StudentName;
				}
			}
			return result;
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00009DE4 File Offset: 0x00007FE4
		public string GetCommentByName(Guid userId, string CreatorType)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (userId != Guid.Empty)
			{
				stringBuilder.Append(new YunEdu.BLL.aspnet_Users().GetCName(userId));
				if (CreatorType == 1.ToString())
				{
					stringBuilder.Append("【学生】");
				}
				else if (CreatorType == 2.ToString())
				{
					stringBuilder.Append("【家长】");
				}
				else if (CreatorType == 3.ToString())
				{
					stringBuilder.Append("【班主任】");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00009E78 File Offset: 0x00008078
		public string GetCommentPassBy(Guid termId, Guid studentId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			this.modelComment = this.bllComment.GetCommentPassBy(termId, studentId);
			if (this.modelComment != null)
			{
				this.modelStudentInfos = this.bllStudentInfos.GetModel(this.modelComment.CreatorUserId);
				if (this.modelStudentInfos != null)
				{
					stringBuilder.Append(this.modelStudentInfos.StudentName + "&nbsp;" + (this.modelComment.IsComment ? "<span style=\"color:blue;\">已评</span>" : "<span style=\"color:red;\">未评</span>"));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00009F08 File Offset: 0x00008108
		private string Import(Guid termId, Guid classId, DataTable data)
		{
			StringBuilder stringBuilder = new StringBuilder();
			YunEdu.BLL.JC_ClassInfos jc_ClassInfos = new YunEdu.BLL.JC_ClassInfos();
			YunEdu.BLL.JC_StudentInfos jc_StudentInfos = new YunEdu.BLL.JC_StudentInfos();
			XSDA.BLL.DA_Catalog da_Catalog = new XSDA.BLL.DA_Catalog();
			YunEdu.Model.JC_ClassInfos model = jc_ClassInfos.GetModel(classId);
			if (model != null)
			{
				int num = 0;
				int num2 = 0;
				foreach (object obj in data.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string userName = string.Empty;
					string text = string.Empty;
					string contents = string.Empty;
					try
					{
						userName = dataRow["用户名"].ToString();
						text = dataRow["姓名"].ToString();
						contents = dataRow["期末评价"].ToString();
					}
					catch (Exception)
					{
						stringBuilder.Append("<li>文档格式不正确，请检查文档中是否包含以下列：用户名、姓名、期末评价！</li>");
						break;
					}
					YunEdu.Model.JC_StudentInfos modelByUserName = jc_StudentInfos.GetModelByUserName(userName);
					if (modelByUserName != null)
					{
						if (da_Catalog.CatalogExists(modelByUserName.ID))
						{
							XSDA.Model.DA_XS_Comment da_XS_Comment = new XSDA.Model.DA_XS_Comment();
							da_XS_Comment.StudentId = modelByUserName.ID;
							da_XS_Comment.ClassId = model.ID;
							da_XS_Comment.SchoolYear = model.SchoolYear;
							da_XS_Comment.SchoolColumnId = new int?(int.Parse(model.SchoolId));
							da_XS_Comment.SchoolColumnPath = model.SchoolColumnPath;
							YunEdu.Model.JC_GradeInfos model2 = new YunEdu.BLL.JC_GradeInfos().GetModel(model.GradeId);
							if (model2 != null)
							{
								da_XS_Comment.GradeId = model2.ID;
							}
							da_XS_Comment.TermId = termId;
							da_XS_Comment.CommentTime = new DateTime?(DateTime.Now);
							da_XS_Comment.Type = 2.ToString();
							da_XS_Comment.Contents = contents;
							da_XS_Comment.CreatorUserId = new Guid(base.UserId);
							da_XS_Comment.CreatorType = 3.ToString();
							XSDA.Model.DA_XS_Comment model3 = this.bllComment.GetModel(da_XS_Comment.TermId, da_XS_Comment.StudentId, da_XS_Comment.Type, da_XS_Comment.CreatorUserId);
							if (model3 != null)
							{
								da_XS_Comment.ID = model3.ID;
								this.bllComment.Update(da_XS_Comment);
							}
							else
							{
								this.bllComment.Add(da_XS_Comment);
							}
							da_Catalog.ModifyCatalog(modelByUserName.ID);
							num2++;
						}
						else
						{
							stringBuilder.Append(string.Concat(new string[]
							{
								"<li>第",
								(num + 2).ToString(),
								"行,学生:",
								text,
								"成长档案未创建！</li>"
							}));
						}
					}
					else
					{
						stringBuilder.Append(string.Concat(new string[]
						{
							"<li>第",
							(num + 2).ToString(),
							"行,学生:",
							text,
							"不存在！</li>"
						}));
					}
					num++;
				}
				stringBuilder.Append("<li>成功导入" + num2.ToString() + "条数据！</li>");
			}
			else
			{
				stringBuilder.Append("<li>当前选择的班级不存在！</li>");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600007C RID: 124 RVA: 0x0000A24C File Offset: 0x0000844C
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600007D RID: 125 RVA: 0x0000A254 File Offset: 0x00008454
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600007E RID: 126 RVA: 0x0000A25C File Offset: 0x0000845C
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			string empty = string.Empty;
			if (base.RoleLevel.Contains(8.ToString()))
			{
				MessageBox.ResponseScript(this, string.Concat(new string[]
				{
					"layer.open({type: 2,title: '家长对孩子的期末评语',skin: 'layui-layer-rim',shift: 5,area: ['500px', '250px'],content: 'finalComment_edit.aspx?t=",
					DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
					"&CtlId=btnAdd&MenuId=",
					base.Request.QueryString["MenuId"],
					"'});"
				}));
				return;
			}
			if (base.RoleLevel.Contains(7.ToString()))
			{
				MessageBox.ResponseScript(this, string.Concat(new string[]
				{
					"layer.open({type: 2,title: '期末自我评语',skin: 'layui-layer-rim',shift: 5,area: ['500px', '250px'],content: 'finalComment_edit.aspx?t=",
					DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
					"&CtlId=btnEdit&MenuId=",
					base.Request.QueryString["MenuId"],
					"'});"
				}));
				return;
			}
			MessageBox.ResponseScript(this, string.Concat(new object[]
			{
				" top.topManager.openPage({id: 'finalComment_edit',href: '/xsda/comment/finalComment_edit.aspx?t=",
				DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
				"&CtlId=btnAdd&MenuId=",
				base.Request.QueryString["MenuId"],
				"&new=",
				DateTime.Now.Millisecond,
				"',title: '编辑期末评价'});"
			}));
		}

		// Token: 0x0600007F RID: 127 RVA: 0x0000A3E4 File Offset: 0x000085E4
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					this.modelComment = this.bllComment.GetModel(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
					if (this.modelComment != null)
					{
						if (this.modelComment.CreatorType == 3.ToString())
						{
							new XSDA.BLL.DA_XS_CommentClassTeacher().Delete(this.modelComment.TermId, this.modelComment.StudentId, this.modelComment.CreatorUserId);
						}
						this.bllComment.Delete(this.modelComment.ID);
					}
				}
			}
			this.chkAll1.Checked = false;
			this.Bind();
		}

		// Token: 0x06000080 RID: 128 RVA: 0x0000A518 File Offset: 0x00008718
		protected void btnStudentCommentPush_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(this.Area_Class1.ClassId))
			{
				MessageBox.Show(this, "请选择班级！");
				return;
			}
			YunEdu.Model.JC_ClassInfos model = new YunEdu.BLL.JC_ClassInfos().GetModel(new Guid(this.Area_Class1.ClassId));
			if (model == null || string.IsNullOrEmpty(model.TeacherNo) || !(model.TeacherNo == base.UserName))
			{
				MessageBox.Show(this, "推送失败！你不是该班[班主任].");
				return;
			}
			int recordCount = new YunEdu.BLL.JC_StudentInfos().GetRecordCount("ClassID='" + model.ID + "'");
			if (recordCount == 0)
			{
				MessageBox.Show(this, "推送失败！该班没有学生.");
				return;
			}
			if (recordCount == 1)
			{
				MessageBox.Show(this, "推送失败！该班只有一个学生,无法互评.");
				return;
			}
			YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
			if (jc_TermInfos == null)
			{
				MessageBox.Show(this, "推送失败！学校没有设置当前学期");
				return;
			}
			DataTable dataTable = this.bllComment.GetCreatorStudentList(jc_TermInfos.ID, new Guid(this.Area_Class1.ClassId)).Tables[0];
			dataTable.PrimaryKey = new DataColumn[]
			{
				dataTable.Columns["ID"]
			};
			if (dataTable.Rows.Count == 0)
			{
				MessageBox.Show(this, "该班已推送互评的学生");
				return;
			}
			DataTable dataTable2 = this.bllComment.GetCreatorStudentList(jc_TermInfos.ID, new Guid(this.Area_Class1.ClassId)).Tables[0];
			foreach (object obj in dataTable2.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (!new XSDA.BLL.DA_Catalog().CatalogExists((Guid)dataRow["id"]))
				{
					MessageBox.Show(this, "推送失败！没有为学生【" + dataRow["StudentName"] + "】创建成长档案！");
					break;
				}
				this.modelComment.SchoolColumnId = new int?(jc_TermInfos.SchoolColumnId);
				this.modelComment.SchoolColumnPath = jc_TermInfos.SchoolColumnPath;
				this.modelComment.SchoolYear = jc_TermInfos.SchoolYear;
				this.modelComment.TermId = jc_TermInfos.ID;
				this.modelComment.ClassId = model.ID;
				this.modelComment.GradeId = model.GradeId;
				this.modelComment.StudentId = (Guid)dataRow["id"];
				this.modelComment.Type = 2.ToString();
				this.modelComment.Contents = string.Empty;
				this.modelComment.CommentTime = null;
				this.modelComment.CreatorType = 1.ToString();
				int index = new Random().Next(0, dataTable.Rows.Count);
				if (dataTable.Rows.Count + dataTable2.Rows.Count == 2)
				{
					while (this.modelComment.StudentId == (Guid)dataTable.Rows[index][0])
					{
						index = new Random().Next(0, dataTable.Rows.Count);
					}
				}
				else
				{
					while (this.modelComment.StudentId == (Guid)dataTable.Rows[index][0] && this.bllComment.GetRecordCount(string.Concat(new object[]
					{
						"[Type]='",
						2,
						"'AND CreatorType='",
						1,
						"'and DA_XS_Comment.TermId='",
						jc_TermInfos.ID,
						"'AND ClassID='",
						model.ID,
						"'AND StudentId!=CreatorUserId AND StudentId='",
						(Guid)dataTable.Rows[index][0],
						"'AND CreatorUserId='",
						dataRow["id"],
						"'"
					})) > 0)
					{
						index = new Random().Next(0, dataTable.Rows.Count);
					}
				}
				this.modelComment.CreatorUserId = (Guid)dataTable.Rows[index][0];
				if (this.bllComment.Add(this.modelComment))
				{
					dataTable.Rows.RemoveAt(index);
				}
				new XSDA.BLL.DA_Catalog().ModifyCatalog(this.modelComment.StudentId);
			}
			MessageBox.Show(this, "推送同学互评成功！");
			this.Bind();
		}

		// Token: 0x06000081 RID: 129 RVA: 0x0000AA0C File Offset: 0x00008C0C
		protected void btnEdit_Command(object sender, CommandEventArgs e)
		{
			string empty = string.Empty;
			if (base.RoleLevel.Contains(8.ToString()))
			{
				MessageBox.ResponseScript(this, string.Concat(new object[]
				{
					"layer.open({type: 2,title: '家长对孩子的期末评语 ',skin: 'layui-layer-rim',shift: 5,area: ['500px', '250px'],content: 'finalComment_edit.aspx?t=",
					DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
					"&CtlId=btnComment&MenuId=",
					base.Request.QueryString["MenuId"],
					"&id=",
					e.CommandArgument,
					"'});"
				}));
				return;
			}
			if (base.RoleLevel.Contains(7.ToString()))
			{
				MessageBox.ResponseScript(this, string.Concat(new object[]
				{
					"layer.open({type: 2,title: '期末自我评语',skin: 'layui-layer-rim',shift: 5,area: ['500px', '250px'],content: 'finalComment_edit.aspx?t=",
					DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
					"&CtlId=btnEdit&MenuId=",
					base.Request.QueryString["MenuId"],
					"&id=",
					e.CommandArgument,
					"'});"
				}));
				return;
			}
			MessageBox.ResponseScript(this, string.Concat(new object[]
			{
				"top.topManager.openPage({id: 'finalComment_edit',href: '/xsda/comment/finalComment_edit.aspx?t=",
				DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
				"&CtlId=btnEdit&MenuId=",
				base.Request.QueryString["MenuId"],
				"&ID=",
				e.CommandArgument,
				"',title: '编辑期末评价'});"
			}));
		}

		// Token: 0x06000082 RID: 130 RVA: 0x0000ABAC File Offset: 0x00008DAC
		protected void btnImport_Click(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			Guid classId;
			Guid termId;
			if (!string.IsNullOrEmpty(this.Area_Class1.ClassId) && Guid.TryParse(this.Area_Class1.ClassId, out classId) && !string.IsNullOrEmpty(this.ddlTerm.SelectedValue.Trim()) && Guid.TryParse(this.ddlTerm.SelectedValue.Trim(), out termId))
			{
				if (this.fuTermComment.PostedFile != null && this.fuTermComment.PostedFile.FileName.Length > 0)
				{
					if (string.IsNullOrEmpty(base.UserName))
					{
						MessageBox.Show(this, "登录超时请重新！");
						return;
					}
					if (Path.GetExtension(this.fuTermComment.PostedFile.FileName) != ".xls")
					{
						MessageBox.Show(this, "请选择Excel文件!");
						return;
					}
					UpLoad upLoad = new UpLoad();
					UpLoad.UploadFileInfo uploadFileInfo = upLoad.UpLoadFileTemp(this.fuTermComment, base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
					DataTable excelData = DataToExcel.GetExcelData(uploadFileInfo.AbsolutePath);
					stringBuilder.Append(this.Import(termId, classId, excelData));
					this.Bind();
				}
				else
				{
					MessageBox.Show(this, "请选择Excel文件!");
				}
			}
			else
			{
				stringBuilder.Append("<li>请选择班级、学期进行导入！</li>");
			}
			this.lblMessage.Text = stringBuilder.ToString();
		}

		// Token: 0x06000083 RID: 131 RVA: 0x0000AD0C File Offset: 0x00008F0C
		protected void btnDownload_Click(object sender, EventArgs e)
		{
			Guid guid;
			if (!string.IsNullOrEmpty(this.Area_Class1.ClassId) && Guid.TryParse(this.Area_Class1.ClassId, out guid))
			{
				YunEdu.BLL.JC_ClassInfos jc_ClassInfos = new YunEdu.BLL.JC_ClassInfos();
				YunEdu.Model.JC_ClassInfos model = jc_ClassInfos.GetModel(guid);
				if (model != null)
				{
					string text = model.ClassName + "期末评价.xls";
					YunEdu.BLL.JC_StudentInfos jc_StudentInfos = new YunEdu.BLL.JC_StudentInfos();
					DataSet listByClass = jc_StudentInfos.GetListByClass(0, "UserName '用户名',StudentCode '学籍号',StudentName '姓名','' as '期末评价'", guid);
					if (listByClass != null && listByClass.Tables.Count > 0 && listByClass.Tables[0].Rows.Count > 0)
					{
						string text2 = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files) + text;
						DataToExcel.ExportEasy(listByClass.Tables[0], "", text2, base.Server.MapPath("/"));
						base.Response.ContentType = "application/x-zip-compressed";
						base.Response.AddHeader("Content-Disposition", "attachment;filename=" + base.Server.UrlEncode(text));
						string filename = base.Server.MapPath(text2);
						base.Response.TransmitFile(filename);
					}
				}
			}
		}

		// Token: 0x06000084 RID: 132 RVA: 0x0000AE51 File Offset: 0x00009051
		protected void Area_Class1_SchoolSelectChanged(object sender, EventArgs e)
		{
			this.BindTerm();
		}

		// Token: 0x040000A8 RID: 168
		private YunEdu.Model.BM_Areas modelBM = new YunEdu.Model.BM_Areas();

		// Token: 0x040000A9 RID: 169
		private YunEdu.BLL.BM_Areas bllBM = new YunEdu.BLL.BM_Areas();

		// Token: 0x040000AA RID: 170
		private YunEdu.Model.UserInfos modelUserInfos = new YunEdu.Model.UserInfos();

		// Token: 0x040000AB RID: 171
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x040000AC RID: 172
		private XSDA.BLL.DA_XS_Comment bllComment = new XSDA.BLL.DA_XS_Comment();

		// Token: 0x040000AD RID: 173
		private XSDA.Model.DA_XS_Comment modelComment = new XSDA.Model.DA_XS_Comment();

		// Token: 0x040000AE RID: 174
		private YunEdu.Model.JC_StudentInfos modelStudentInfos = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x040000AF RID: 175
		private YunEdu.BLL.JC_StudentInfos bllStudentInfos = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x040000B0 RID: 176
		protected HtmlForm form1;

		// Token: 0x040000B1 RID: 177
		protected Panel PnlAdminTop;

		// Token: 0x040000B2 RID: 178
		protected Panel PnlSchool;

		// Token: 0x040000B3 RID: 179
		protected Area_Class Area_Class1;

		// Token: 0x040000B4 RID: 180
		protected CustomValidator CustomValidator2;

		// Token: 0x040000B5 RID: 181
		protected DropDownList ddlTerm;

		// Token: 0x040000B6 RID: 182
		protected DropDownList ddlSearchType;

		// Token: 0x040000B7 RID: 183
		protected TextBox txtKeywords;

		// Token: 0x040000B8 RID: 184
		protected Button btnSearch;

		// Token: 0x040000B9 RID: 185
		protected GridView gvInfo;

		// Token: 0x040000BA RID: 186
		protected Panel pnlPage;

		// Token: 0x040000BB RID: 187
		protected AspNetPager AspNetPager1;

		// Token: 0x040000BC RID: 188
		protected Panel pnlButtons;

		// Token: 0x040000BD RID: 189
		protected CheckBox chkAll1;

		// Token: 0x040000BE RID: 190
		protected Button btnDel;

		// Token: 0x040000BF RID: 191
		protected Button btnAdd;

		// Token: 0x040000C0 RID: 192
		protected Button btnStudentCommentPush;

		// Token: 0x040000C1 RID: 193
		protected Panel pnlImport;

		// Token: 0x040000C2 RID: 194
		protected HtmlInputButton btnFileImport;

		// Token: 0x040000C3 RID: 195
		protected FileUpload fuTermComment;

		// Token: 0x040000C4 RID: 196
		protected Button btnDownload;

		// Token: 0x040000C5 RID: 197
		protected Button btnImport;

		// Token: 0x040000C6 RID: 198
		protected Label lblMessage;
	}
}
