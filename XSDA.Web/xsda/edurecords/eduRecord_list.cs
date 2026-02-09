using System;
using System.Linq;
using System.Text;
using System.Web.Security;
using System.Web.UI;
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

namespace XSDA.Web.xsda.edurecords
{
	// Token: 0x02000024 RID: 36
	public class eduRecord_list : AdminCommonJC
	{
		// Token: 0x060000F3 RID: 243 RVA: 0x00010D8C File Offset: 0x0000EF8C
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

		// Token: 0x060000F4 RID: 244 RVA: 0x00010DF8 File Offset: 0x0000EFF8
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			this.gvInfo.Columns[0].Visible = (this.chkAll1.Visible = this.btnDel.Visible);
			if (base.modelAreaUser.ColumnDepth > 3)
			{
				this.gvInfo.Columns[1].Visible = false;
			}
			if (this.gvInfo.Rows.Count == 0)
			{
				this.chkAll1.Visible = (this.btnDel.Visible = false);
			}
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00010E8C File Offset: 0x0000F08C
		private void Bind()
		{
			this.AspNetPager1.RecordCount = this.bllEduRecord.GetRecordCount(this.GetWhere());
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList("DA_XS_EduRecord", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", this.GetWhere(), "CreateTime desc", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00010EFC File Offset: 0x0000F0FC
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("(SchoolColumnPath='{0}'OR SchoolColumnPath like '{0}|%')", this.Area_Class1.CurrentColumnPath);
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and(WeekNum like '%{0}%'or Theme like '%{0}%'or Description like '%{0}%')", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			if (!string.IsNullOrEmpty(this.Area_Class1.ClassId))
			{
				stringBuilder.AppendFormat(" and ClassId='{0}'", this.Area_Class1.ClassId);
			}
			else if (!string.IsNullOrEmpty(this.Area_Class1.GradeId))
			{
				if (base.RoleLevel.Contains(6.ToString()) && !base.RoleLevel.Contains(4.ToString()))
				{
					stringBuilder.AppendFormat(" and (ClassId in(select distinct id from JC_ClassInfos where JC_ClassInfos.SchoolYear=DA_XS_EduRecord.SchoolYear and TeacherNo='{0}'and JC_ClassInfos.GradeID='{1}')or ClassId in(select distinct ClassID from JC_Subjects where JC_Subjects.SchoolYear=DA_XS_EduRecord.SchoolYear and TeacherNo='{0}'and JC_Subjects.GradeID='{1}'))", base.UserName, this.Area_Class1.GradeId);
				}
				else
				{
					stringBuilder.AppendFormat(" and GradeId='{0}'", this.Area_Class1.GradeId);
				}
			}
			else if (this.Area_Class1.CurrentLevel > 3)
			{
				stringBuilder.Append(" and SchoolYear='" + this.Area_Class1.SchoolYear + "'");
			}
			if (base.RoleLevel.Contains(6.ToString()))
			{
				stringBuilder.AppendFormat(" and (ClassId in(select distinct id from JC_ClassInfos where JC_ClassInfos.SchoolYear=DA_XS_EduRecord.SchoolYear and TeacherNo='{0}')or ClassId in(select distinct ClassID from JC_Subjects where JC_Subjects.SchoolYear=DA_XS_EduRecord.SchoolYear and TeacherNo='{0}'))", base.UserName);
			}
			if (!string.IsNullOrEmpty(this.hidTermId.Value))
			{
				stringBuilder.AppendFormat(" and TermId='{0}'", this.hidTermId.Value);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x000110A0 File Offset: 0x0000F2A0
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

		// Token: 0x060000F8 RID: 248 RVA: 0x000111B8 File Offset: 0x0000F3B8
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x000111C0 File Offset: 0x0000F3C0
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000FA RID: 250 RVA: 0x000111C8 File Offset: 0x0000F3C8
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					this.modelEduRecord = this.bllEduRecord.GetModel(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
					if (this.modelEduRecord != null && this.bllEduRecord.DeleteEduComment(this.modelEduRecord.ID))
					{
						this.bllEduRecord.Delete(this.modelEduRecord.ID);
					}
				}
			}
			this.Bind();
		}

		// Token: 0x060000FB RID: 251 RVA: 0x000112B8 File Offset: 0x0000F4B8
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

		// Token: 0x060000FC RID: 252 RVA: 0x00011300 File Offset: 0x0000F500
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

		// Token: 0x060000FD RID: 253 RVA: 0x00011338 File Offset: 0x0000F538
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

		// Token: 0x060000FE RID: 254 RVA: 0x00011370 File Offset: 0x0000F570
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

		// Token: 0x060000FF RID: 255 RVA: 0x000113A8 File Offset: 0x0000F5A8
		public string GetCommentByName(Guid userId, Guid classId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (userId != Guid.Empty)
			{
				YunEdu.Model.JC_ClassInfos model = new YunEdu.BLL.JC_ClassInfos().GetModel(classId);
				YunEdu.Model.UserInfos modelByUserId = new YunEdu.BLL.UserInfos().GetModelByUserId(userId);
				if (model != null && modelByUserId != null && model.TeacherNo == modelByUserId.UserNo)
				{
					stringBuilder.Append(modelByUserId.TName + "【班主任】");
				}
				else
				{
					stringBuilder.Append(new YunEdu.BLL.aspnet_Users().GetCName(userId));
					MembershipUser user = Membership.GetUser(userId);
					if (user != null)
					{
						stringBuilder.AppendFormat("【{0}】", new YunEdu.BLL.aspnet_Roles().GetRoleDesciption(AdminCommonJC.ApplicationId, userId));
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00011458 File Offset: 0x0000F658
		protected void btnComment_Command(object sender, CommandEventArgs e)
		{
			if (base.RoleLevel.Contains(7.ToString()))
			{
				base.ClientScript.RegisterStartupScript(base.GetType(), "_btnComment", string.Concat(new object[]
				{
					"<script>layer.open({type: 2,title: '自我评价',skin: 'layui-layer-rim',shift: 5,area: ['520px', '280px'],content: 'eduRecord_comment.aspx?t=",
					DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
					"&CtlId=btnComment&MenuId=",
					base.Request.QueryString["MenuId"],
					"&id=",
					e.CommandArgument,
					"'});</script>"
				}));
				return;
			}
			if (base.RoleLevel.Contains(8.ToString()))
			{
				base.ClientScript.RegisterStartupScript(base.GetType(), "_btnComment", string.Concat(new object[]
				{
					"<script>layer.open({type: 2,title: '家长评价',skin: 'layui-layer-rim',shift: 5,area: ['520px', '280px'],content: 'eduRecord_comment.aspx?t=",
					DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
					"&CtlId=btnComment&MenuId=",
					base.Request.QueryString["MenuId"],
					"&id=",
					e.CommandArgument,
					"'});</script>"
				}));
				return;
			}
			this.modelEduRecord = this.bllEduRecord.GetModel(Guid.Parse(e.CommandArgument.ToString()));
			if (this.modelEduRecord == null)
			{
				throw new Exception("参数出现错误");
			}
			YunEdu.Model.JC_ClassInfos model = new YunEdu.BLL.JC_ClassInfos().GetModel(this.modelEduRecord.ClassId);
			if (base.RoleLevel.Contains(6.ToString()) || model.TeacherNo == base.UserName)
			{
				base.ClientScript.RegisterStartupScript(base.GetType(), "_btnComment", string.Concat(new object[]
				{
					"<script>top.topManager.openPage({id: 'eduRecord_comment',href: '/xsda/edurecords/eduRecord_comment.aspx?t=",
					DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
					"&CtlId=btnComment&MenuId=",
					base.Request.QueryString["MenuId"],
					"&id=",
					e.CommandArgument,
					"',title: '教育成长记录评价'});</script>"
				}));
				return;
			}
			MessageBox.Show(this, "你没有权限评价！");
		}

		// Token: 0x06000101 RID: 257 RVA: 0x000116B4 File Offset: 0x0000F8B4
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				Control control = e.Row.FindControl("liComment");
				if (control != null)
				{
					if (base.RoleLevel.Contains(7.ToString()) || base.RoleLevel.Contains(8.ToString()))
					{
						control.Visible = true;
						return;
					}
					string text = DataBinder.Eval(e.Row.DataItem, "ClassId").ToString();
					if (new YunEdu.BLL.JC_Subjects().GetRecordCount(string.Concat(new string[]
					{
						"TeacherNo='",
						base.UserName,
						"'and ClassId='",
						text,
						"'"
					})) > 0)
					{
						control.Visible = true;
						return;
					}
					if (new YunEdu.BLL.JC_ClassInfos().GetRecordCount(string.Concat(new string[]
					{
						"TeacherNo='",
						base.UserName,
						"'and Id='",
						text,
						"'"
					})) > 0)
					{
						control.Visible = true;
					}
				}
			}
		}

		// Token: 0x06000102 RID: 258 RVA: 0x000117D3 File Offset: 0x0000F9D3
		protected void Area_Class1_SchoolSelectChanged(object sender, EventArgs e)
		{
			this.BindTerm();
		}

		// Token: 0x040001CC RID: 460
		private YunEdu.Model.BM_Areas modelBM = new YunEdu.Model.BM_Areas();

		// Token: 0x040001CD RID: 461
		private YunEdu.BLL.BM_Areas bllBM = new YunEdu.BLL.BM_Areas();

		// Token: 0x040001CE RID: 462
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x040001CF RID: 463
		private XSDA.BLL.DA_XS_EduRecord bllEduRecord = new XSDA.BLL.DA_XS_EduRecord();

		// Token: 0x040001D0 RID: 464
		private XSDA.Model.DA_XS_EduRecord modelEduRecord = new XSDA.Model.DA_XS_EduRecord();

		// Token: 0x040001D1 RID: 465
		protected HtmlForm form1;

		// Token: 0x040001D2 RID: 466
		protected Panel PnlAdminTop;

		// Token: 0x040001D3 RID: 467
		protected Panel PnlSchool;

		// Token: 0x040001D4 RID: 468
		protected Area_Class Area_Class1;

		// Token: 0x040001D5 RID: 469
		protected CustomValidator CustomValidator2;

		// Token: 0x040001D6 RID: 470
		protected DropDownList ddlTerm;

		// Token: 0x040001D7 RID: 471
		protected TextBox txtKeywords;

		// Token: 0x040001D8 RID: 472
		protected Button btnSearch;

		// Token: 0x040001D9 RID: 473
		protected HiddenField hidTermId;

		// Token: 0x040001DA RID: 474
		protected GridView gvInfo;

		// Token: 0x040001DB RID: 475
		protected Panel pnlPage;

		// Token: 0x040001DC RID: 476
		protected AspNetPager AspNetPager1;

		// Token: 0x040001DD RID: 477
		protected Panel pnlButtons;

		// Token: 0x040001DE RID: 478
		protected CheckBox chkAll1;

		// Token: 0x040001DF RID: 479
		protected Button btnDel;

		// Token: 0x040001E0 RID: 480
		protected HtmlInputButton btnAdd;
	}
}
