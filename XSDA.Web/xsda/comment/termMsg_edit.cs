using System;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XSDA.BLL;
using XSDA.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace XSDA.Web.xsda.comment
{
	// Token: 0x02000018 RID: 24
	public class termMsg_edit : AdminCommonJC
	{
		// Token: 0x0600009A RID: 154 RVA: 0x0000B8C0 File Offset: 0x00009AC0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["id"] != null)
			{
				Guid.TryParse(base.Request.QueryString["id"], out this.id);
			}
			if (!base.IsPostBack)
			{
				this.Bind();
				if (this.id != Guid.Empty)
				{
					this.Show();
				}
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x0000B92C File Offset: 0x00009B2C
		private void Bind()
		{
			if (base.RoleLevel.Contains(7.ToString()))
			{
				this.hidClassId.Value = new YunEdu.BLL.JC_StudentInfos().GetModel(new Guid(base.UserId)).ClassID.ToString();
				this.trMb.Visible = true;
				this.lblTitle_JY.InnerText = "我对自己说";
				return;
			}
			if (base.RoleLevel.Contains(8.ToString()))
			{
				if (base.StudentId != Guid.Empty)
				{
					YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel(base.StudentId);
					if (model != null)
					{
						this.hidClassId.Value = model.ClassID.ToString();
						return;
					}
				}
			}
			else
			{
				if (base.modelAreaUser.ColumnDepth <= 3 || base.RoleLevel.Contains(7.ToString()) || base.RoleLevel.Contains(8.ToString()))
				{
					throw new Exception("您没有所属学校 , 只有校级用户可操作");
				}
				this.trSelectStudent.Visible = (this.trClass.Visible = true);
				GetRecordByPageOrder.BindDropDownList(this.ddlClass, new YunEdu.BLL.JC_ClassInfos().GetList(string.Concat(new object[]
				{
					"TeacherNo='",
					base.UserName,
					"'and SchoolId=",
					base.modelAreaUser.ColumnID,
					"  and SchoolYear='",
					base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear,
					"'"
				}), "*", "OrderId").Tables[0], "", "ClassName", "ID", "请选择班级", "");
				if (this.ddlClass.Items.Count <= 1)
				{
					throw new Exception("你不是班主任！");
				}
			}
		}

		// Token: 0x0600009C RID: 156 RVA: 0x0000BB44 File Offset: 0x00009D44
		private void Show()
		{
			this.pnlStudent.Visible = false;
			this.modelComment = this.bllComment.GetModel(this.id);
			if (this.modelComment != null)
			{
				this.txtContents.Text = this.modelComment.Contents;
				this.hidClassId.Value = this.modelComment.ClassId.ToString();
				this.txtTarget.Text = this.modelComment.Target;
				if (!base.RoleLevel.Contains(7.ToString()) && !base.RoleLevel.Contains(8.ToString()))
				{
					this.ddlClass.Items.Clear();
					this.ddlClass.DataSource = this.bllClassInfos.GetList("ID='" + this.modelComment.ClassId + "'", "*", "OrderId");
					this.ddlClass.DataTextField = "ClassName";
					this.ddlClass.DataValueField = "ID";
					this.ddlClass.DataBind();
					this.ddlClass.Enabled = false;
					this.lblStudent.Text = new YunEdu.BLL.JC_StudentInfos().GetModel(this.modelComment.StudentId).StudentName;
				}
			}
		}

		// Token: 0x0600009D RID: 157 RVA: 0x0000BCAC File Offset: 0x00009EAC
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (this.id != Guid.Empty)
			{
				this.modelComment = this.bllComment.GetModel(this.id);
			}
			else
			{
				Guid guid = default(Guid);
				if (!Guid.TryParse(this.hidClassId.Value, out guid))
				{
					MessageBox.Show(this, "班级已不存在！");
					return;
				}
				this.modelClassInfos = this.bllClassInfos.GetModel(guid);
				if (this.modelClassInfos == null)
				{
					MessageBox.Show(this, "班级已不存在！");
					return;
				}
				this.modelComment.ClassId = this.modelClassInfos.ID;
				this.modelComment.SchoolYear = this.modelClassInfos.SchoolYear;
				this.modelComment.SchoolColumnId = new int?(int.Parse(this.modelClassInfos.SchoolId));
				this.modelComment.SchoolColumnPath = this.modelClassInfos.SchoolColumnPath;
				YunEdu.Model.JC_GradeInfos model = new YunEdu.BLL.JC_GradeInfos().GetModel(this.modelClassInfos.GradeId);
				if (model != null)
				{
					this.modelComment.GradeId = model.ID;
				}
				this.modelComment.TermId = base.ModelTermInfos(this.modelComment.SchoolColumnId.ToString()).ID;
				if (!string.IsNullOrEmpty(this.modelClassInfos.TeacherNo))
				{
					this.modelUserInfos = this.bllUserInfos.GetModelByUserNo(this.modelClassInfos.TeacherNo);
				}
			}
			this.modelComment.CommentTime = new DateTime?(DateTime.Now);
			this.modelComment.Type = 1.ToString();
			this.modelComment.Contents = this.txtContents.Text;
			this.modelComment.Target = this.txtTarget.Text;
			this.modelComment.CreatorUserId = new Guid(base.UserId);
			if (base.RoleLevel.Contains(7.ToString()))
			{
				this.modelComment.CreatorType = 1.ToString();
				this.modelComment.StudentId = new Guid(base.UserId);
			}
			else if (base.RoleLevel.Contains(8.ToString()))
			{
				this.modelComment.CreatorType = 2.ToString();
				Guid studentId = base.StudentId;
				this.modelComment.StudentId = base.StudentId;
			}
			else
			{
				this.modelComment.CreatorType = 3.ToString();
				if (string.IsNullOrEmpty(this.cblistStudent.SelectedValue) && this.modelComment.StudentId == Guid.Empty)
				{
					MessageBox.Show(this, "请选择学生！");
					return;
				}
			}
			XSDA.Model.DA_XS_Comment da_XS_Comment = new XSDA.Model.DA_XS_Comment();
			bool flag = true;
			if (base.RoleLevel.Contains(7.ToString()) || base.RoleLevel.Contains(8.ToString()))
			{
				if (this.id != Guid.Empty)
				{
					this.bllComment.Update(this.modelComment);
				}
				else
				{
					da_XS_Comment = this.bllComment.GetModel(this.modelComment.TermId, this.modelComment.StudentId, this.modelComment.Type, this.modelComment.CreatorUserId);
					if (da_XS_Comment != null)
					{
						this.modelComment.ID = da_XS_Comment.ID;
						this.bllComment.Update(this.modelComment);
					}
					else
					{
						if (!new XSDA.BLL.DA_Catalog().CatalogExists(this.modelComment.StudentId))
						{
							MessageBox.Show(this, "保存失败：没有为学生创建成长档案！");
							flag = false;
							return;
						}
						this.bllComment.Add(this.modelComment);
						new XSDA.BLL.DA_Catalog().ModifyCatalog(this.modelComment.StudentId);
					}
				}
			}
			else if (this.id != Guid.Empty)
			{
				this.bllComment.Update(this.modelComment);
			}
			else
			{
				foreach (object obj in this.cblistStudent.Items)
				{
					ListItem listItem = (ListItem)obj;
					if (listItem.Selected)
					{
						this.modelComment.StudentId = new Guid(listItem.Value);
						if (!new XSDA.BLL.DA_Catalog().CatalogExists(this.modelComment.StudentId))
						{
							MessageBox.Show(this, "保存失败：没有为学生创建成长档案！");
							flag = false;
							break;
						}
						this.bllComment.Add(this.modelComment);
						new XSDA.BLL.DA_Catalog().ModifyCatalog(this.modelComment.StudentId);
					}
				}
			}
			if (flag)
			{
				MessageBox.ResponseScript(this, "alert('保存成功！');CloseBox(1);");
			}
		}

		// Token: 0x0600009E RID: 158 RVA: 0x0000C180 File Offset: 0x0000A380
		protected void ddlClass_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.hidClassId.Value.Trim()))
			{
				this.modelUserInfos = this.bllUserInfos.GetModelByUserId(new Guid(base.UserId));
				if (this.modelUserInfos != null && !string.IsNullOrEmpty(this.modelUserInfos.UserNo))
				{
					GetRecordByPageOrder.BindDropDownList(this.ddlClass, new YunEdu.BLL.JC_ClassInfos().GetList(string.Concat(new string[]
					{
						"SchoolYear='",
						base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear,
						"'and TeacherNo='",
						this.modelUserInfos.UserNo,
						"'"
					}), "*", "OrderId").Tables[0], "", "ClassName", "ID", "请选择班级", "");
				}
				this.ddlClass.SelectedValue = this.hidClassId.Value;
				this.cbListBind();
				return;
			}
			this.cblistStudent.Items.Clear();
		}

		// Token: 0x0600009F RID: 159 RVA: 0x0000C2A8 File Offset: 0x0000A4A8
		public void cbListBind()
		{
			this.cblistStudent.DataSource = new YunEdu.BLL.JC_StudentInfos().GetList(string.Concat(new object[]
			{
				"ClassID='",
				this.hidClassId.Value,
				"' and id not in (select StudentId from DA_XS_Comment where TermId ='",
				base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID,
				"'and CreatorUserId ='",
				base.UserId,
				"' and ClassId='",
				this.hidClassId.Value,
				"' and type='",
				1,
				"') "
			}));
			this.cblistStudent.DataTextField = "studentname";
			this.cblistStudent.DataValueField = "id";
			this.cblistStudent.DataBind();
		}

		// Token: 0x040000E8 RID: 232
		private XSDA.Model.DA_XS_Comment modelComment = new XSDA.Model.DA_XS_Comment();

		// Token: 0x040000E9 RID: 233
		private XSDA.BLL.DA_XS_Comment bllComment = new XSDA.BLL.DA_XS_Comment();

		// Token: 0x040000EA RID: 234
		private YunEdu.Model.UserInfos modelUserInfos = new YunEdu.Model.UserInfos();

		// Token: 0x040000EB RID: 235
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x040000EC RID: 236
		private YunEdu.Model.JC_ClassInfos modelClassInfos = new YunEdu.Model.JC_ClassInfos();

		// Token: 0x040000ED RID: 237
		private YunEdu.BLL.JC_ClassInfos bllClassInfos = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x040000EE RID: 238
		private Guid id = Guid.Empty;

		// Token: 0x040000EF RID: 239
		protected HtmlForm form1;

		// Token: 0x040000F0 RID: 240
		protected HtmlTableRow trClass;

		// Token: 0x040000F1 RID: 241
		protected Panel pnlClass;

		// Token: 0x040000F2 RID: 242
		protected DropDownList ddlClass;

		// Token: 0x040000F3 RID: 243
		protected HiddenField hidClassId;

		// Token: 0x040000F4 RID: 244
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x040000F5 RID: 245
		protected HtmlTableRow trSelectStudent;

		// Token: 0x040000F6 RID: 246
		protected Label lblStudent;

		// Token: 0x040000F7 RID: 247
		protected Panel pnlStudent;

		// Token: 0x040000F8 RID: 248
		protected CheckBoxList cblistStudent;

		// Token: 0x040000F9 RID: 249
		protected CustomValidator CustomValidator1;

		// Token: 0x040000FA RID: 250
		protected HtmlTableRow trMb;

		// Token: 0x040000FB RID: 251
		protected TextBox txtTarget;

		// Token: 0x040000FC RID: 252
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x040000FD RID: 253
		protected HtmlGenericControl lblTitle_JY;

		// Token: 0x040000FE RID: 254
		protected TextBox txtContents;

		// Token: 0x040000FF RID: 255
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x04000100 RID: 256
		protected Button btnSubmit;
	}
}
