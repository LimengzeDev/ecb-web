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
using YunEdu.Model;

namespace XSDA.Web.xsda.comment
{
	// Token: 0x02000019 RID: 25
	public class termMsg_list : AdminCommonJC
	{
		// Token: 0x060000A1 RID: 161 RVA: 0x0000C3EC File Offset: 0x0000A5EC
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
			}
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x0000C458 File Offset: 0x0000A658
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

		// Token: 0x060000A3 RID: 163 RVA: 0x0000C558 File Offset: 0x0000A758
		private void Bind()
		{
			this.AspNetPager1.RecordCount = this.bllComment.GetRecordCount(this.GetWhere());
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList("DA_XS_Comment", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", this.GetWhere(), "CommentTime desc", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x0000C5C8 File Offset: 0x0000A7C8
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("Type='" + 1 + "'");
			stringBuilder.AppendFormat(" AND (SchoolColumnPath='{0}'OR SchoolColumnPath like '{0}|%')", this.Area_Class1.CurrentColumnPath);
			if (this.Area_Class1.CurrentLevel > 3)
			{
				stringBuilder.Append(" and SchoolYear='" + this.Area_Class1.SchoolYear + "'");
			}
			if (base.RoleLevel.Contains(7.ToString()))
			{
				stringBuilder.AppendFormat(" and StudentId='{0}' and CreatorUserId=StudentId", base.UserId);
				this.gvInfo.Columns[4].Visible = false;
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
			if (this.Area_Class1.CurrentLevel > 3)
			{
				stringBuilder.Append(" and SchoolYear='" + this.Area_Class1.SchoolYear + "'");
			}
			if (!string.IsNullOrEmpty(this.ddlTerm.SelectedValue))
			{
				stringBuilder.AppendFormat(" and TermId='{0}'", this.ddlTerm.SelectedValue);
			}
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				if (this.ddlSearchType.SelectedValue == "0")
				{
					stringBuilder.AppendFormat(" and Contents like '%{0}%'", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
				}
				else
				{
					stringBuilder.AppendFormat(" and StudentId in (select id from JC_StudentInfos WHERE ColumnId=SchoolColumnId AND JC_StudentInfos.GradeID=DA_XS_Comment.GradeID AND JC_StudentInfos.ClassID=DA_XS_Comment.ClassID and StudentName like '%{0}%')", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
				}
			}
			if (base.RoleLevel.Contains(6.ToString()))
			{
				stringBuilder.AppendFormat(" and CreatorUserId='{0}'", base.UserId);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x0000C828 File Offset: 0x0000AA28
		private void BindTerm()
		{
			YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(this.Area_Class1.CurrentColumnId.ToString());
			if (this.Area_Class1.CurrentLevel > 3 && jc_TermInfos != null)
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

		// Token: 0x060000A6 RID: 166 RVA: 0x0000C940 File Offset: 0x0000AB40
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

		// Token: 0x060000A7 RID: 167 RVA: 0x0000C988 File Offset: 0x0000AB88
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

		// Token: 0x060000A8 RID: 168 RVA: 0x0000C9C0 File Offset: 0x0000ABC0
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

		// Token: 0x060000A9 RID: 169 RVA: 0x0000C9F8 File Offset: 0x0000ABF8
		public string GetStudentName(Guid studentId)
		{
			string result = string.Empty;
			if (studentId != Guid.Empty)
			{
				YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel(studentId);
				if (model != null)
				{
					result = model.StudentName;
				}
			}
			return result;
		}

		// Token: 0x060000AA RID: 170 RVA: 0x0000CA30 File Offset: 0x0000AC30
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

		// Token: 0x060000AB RID: 171 RVA: 0x0000CAC4 File Offset: 0x0000ACC4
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
						contents = dataRow["学期寄语"].ToString();
					}
					catch (Exception)
					{
						stringBuilder.Append("<li>文档格式不正确，请检查文档中是否包含以下列：用户名、姓名、学期寄语！</li>");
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
							da_XS_Comment.Type = 1.ToString();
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

		// Token: 0x060000AC RID: 172 RVA: 0x0000CE08 File Offset: 0x0000B008
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000AD RID: 173 RVA: 0x0000CE10 File Offset: 0x0000B010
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
						this.bllComment.Delete(this.modelComment.ID);
					}
				}
			}
			this.Bind();
		}

		// Token: 0x060000AE RID: 174 RVA: 0x0000CEE4 File Offset: 0x0000B0E4
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000AF RID: 175 RVA: 0x0000CEEC File Offset: 0x0000B0EC
		protected void btnDownload_Click(object sender, EventArgs e)
		{
			Guid guid;
			if (!string.IsNullOrEmpty(this.Area_Class1.ClassId) && Guid.TryParse(this.Area_Class1.ClassId, out guid))
			{
				YunEdu.BLL.JC_ClassInfos jc_ClassInfos = new YunEdu.BLL.JC_ClassInfos();
				YunEdu.Model.JC_ClassInfos model = jc_ClassInfos.GetModel(guid);
				if (model != null)
				{
					string text = model.ClassName + "学生寄语.xls";
					YunEdu.BLL.JC_StudentInfos jc_StudentInfos = new YunEdu.BLL.JC_StudentInfos();
					DataSet listByClass = jc_StudentInfos.GetListByClass(0, "UserName '用户名',StudentCode '学籍号',StudentName '姓名','' as '学期寄语'", guid);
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

		// Token: 0x060000B0 RID: 176 RVA: 0x0000D034 File Offset: 0x0000B234
		protected void btnImport_Click(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			Guid classId;
			Guid termId;
			if (!string.IsNullOrEmpty(this.Area_Class1.ClassId) && Guid.TryParse(this.Area_Class1.ClassId, out classId) && !string.IsNullOrEmpty(this.ddlTerm.SelectedValue) && Guid.TryParse(this.ddlTerm.SelectedValue, out termId))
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

		// Token: 0x060000B1 RID: 177 RVA: 0x0000D187 File Offset: 0x0000B387
		protected void Area_Class1_SchoolSelectChanged(object sender, EventArgs e)
		{
			this.BindTerm();
		}

		// Token: 0x04000101 RID: 257
		private YunEdu.Model.BM_Areas modelBM = new YunEdu.Model.BM_Areas();

		// Token: 0x04000102 RID: 258
		private YunEdu.BLL.BM_Areas bllBM = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000103 RID: 259
		private XSDA.BLL.DA_XS_Comment bllComment = new XSDA.BLL.DA_XS_Comment();

		// Token: 0x04000104 RID: 260
		private XSDA.Model.DA_XS_Comment modelComment = new XSDA.Model.DA_XS_Comment();

		// Token: 0x04000105 RID: 261
		private YunEdu.Model.UserInfos modelUserInfos = new YunEdu.Model.UserInfos();

		// Token: 0x04000106 RID: 262
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x04000107 RID: 263
		protected HtmlForm form1;

		// Token: 0x04000108 RID: 264
		protected Panel PnlAdminTop;

		// Token: 0x04000109 RID: 265
		protected Panel PnlSchool;

		// Token: 0x0400010A RID: 266
		protected Area_Class Area_Class1;

		// Token: 0x0400010B RID: 267
		protected CustomValidator CustomValidator2;

		// Token: 0x0400010C RID: 268
		protected DropDownList ddlTerm;

		// Token: 0x0400010D RID: 269
		protected DropDownList ddlSearchType;

		// Token: 0x0400010E RID: 270
		protected TextBox txtKeywords;

		// Token: 0x0400010F RID: 271
		protected Button btnSearch;

		// Token: 0x04000110 RID: 272
		protected GridView gvInfo;

		// Token: 0x04000111 RID: 273
		protected Panel pnlPage;

		// Token: 0x04000112 RID: 274
		protected AspNetPager AspNetPager1;

		// Token: 0x04000113 RID: 275
		protected Panel pnlButtons;

		// Token: 0x04000114 RID: 276
		protected CheckBox chkAll1;

		// Token: 0x04000115 RID: 277
		protected Button btnDel;

		// Token: 0x04000116 RID: 278
		protected HtmlInputButton btnAdd;

		// Token: 0x04000117 RID: 279
		protected Panel pnlImport;

		// Token: 0x04000118 RID: 280
		protected HtmlInputButton btnFileImport;

		// Token: 0x04000119 RID: 281
		protected FileUpload fuTermComment;

		// Token: 0x0400011A RID: 282
		protected Button btnDownload;

		// Token: 0x0400011B RID: 283
		protected Button btnImport;

		// Token: 0x0400011C RID: 284
		protected Label lblMessage;
	}
}
