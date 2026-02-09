using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.Script.Serialization;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using JsonHelper;
using XSDA.BLL;
using XSDA.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace XSDA.Web.xsda.comment
{
	// Token: 0x02000013 RID: 19
	public class finalComment_edit : AdminCommonJC
	{
		// Token: 0x06000067 RID: 103 RVA: 0x00008518 File Offset: 0x00006718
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
			if (base.RoleLevel.Contains(6.ToString()))
			{
				XSDA.Model.DA_ZD_CommonType model = new XSDA.BLL.DA_ZD_CommonType().GetModel("qmpjrank");
				if (model != null)
				{
					this.dtCommon = new XSDA.BLL.DA_ZD_Common().GetList(string.Concat(new object[]
					{
						"SchoolColumnId=",
						base.modelAreaUser.ColumnID,
						" and CommonTypeId='",
						model.ID,
						"' order by OrderId,ModifyTime desc,CreateTime desc"
					}), "ItemText,ItemValue").Tables[0];
					this.dtCommon.PrimaryKey = new DataColumn[]
					{
						this.dtCommon.Columns["ItemValue"]
					};
					if (this.dtCommon.Rows.Count == 0)
					{
						MessageBox.Show(this, "请联系学校管理员，添加 学校公用字典【期末评价等级】！");
						return;
					}
					base.ClientScript.RegisterStartupScript(base.GetType(), "_Commonlist", "<script>_Commonlist=JSON.parse('" + Json.DtToSON(this.dtCommon) + "');</script>");
					return;
				}
				else
				{
					MessageBox.Show(this, "请联系超级管理员，添加【期末评价等级】字典！");
					this.btnSave.Visible = false;
				}
			}
		}

		// Token: 0x06000068 RID: 104 RVA: 0x000086AC File Offset: 0x000068AC
		private void Bind()
		{
			if (base.RoleLevel.Contains(7.ToString()))
			{
				this.hidClassId.Value = new YunEdu.BLL.JC_StudentInfos().GetModel(new Guid(base.UserId)).ClassID.ToString();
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
				return;
			}
			if (base.modelAreaUser.ColumnDepth <= 3 || base.RoleLevel.Contains(7.ToString()) || base.RoleLevel.Contains(8.ToString()))
			{
				throw new Exception("您没有所属学校 , 只有校级用户可操作");
			}
			this.pnlClass.Visible = (this.pnlSelectStudent.Visible = true);
			this.modelUserInfos = this.bllUserInfos.GetModelByUserId(new Guid(base.UserId));
			if (this.modelUserInfos != null && !string.IsNullOrEmpty(this.modelUserInfos.UserNo))
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlClass, new YunEdu.BLL.JC_ClassInfos().GetList(string.Concat(new object[]
				{
					"TeacherNo='",
					this.modelUserInfos.UserNo,
					"'and SchoolId=",
					base.modelAreaUser.ColumnID,
					" and SchoolYear='",
					base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear,
					"'"
				}), "*", "OrderId").Tables[0], "", "ClassName", "ID", "请选择班级", "");
			}
			if (this.ddlClass.Items.Count <= 1)
			{
				throw new Exception("你不是班主任！");
			}
			this.pnlItems.Visible = true;
			this.cblItems.DataSource = new XSDA.BLL.DA_ZD_CommentItems().GetList(0, "SchoolColumnId=" + base.modelAreaUser.ColumnID, "OrderId,ModifyUserId desc").Tables[0];
			this.cblItems.DataTextField = "Name";
			this.cblItems.DataValueField = "ID";
			this.cblItems.DataBind();
			this.btnClose.Visible = false;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x0000896C File Offset: 0x00006B6C
		private void Show()
		{
			this.pnlStudent.Visible = false;
			this.modelComment = this.bllComment.GetModel(this.id);
			if (this.modelComment != null)
			{
				this.txtContents.Text = this.modelComment.Contents;
				this.hidClassId.Value = this.modelComment.ClassId.ToString();
				if (!base.RoleLevel.Contains(7.ToString()) && !base.RoleLevel.Contains(8.ToString()))
				{
					this.ddlClass.Items.Clear();
					this.ddlClass.DataSource = this.bllClassInfos.GetList("ID='" + this.modelComment.ClassId + "'", "*", "OrderId");
					this.ddlClass.DataTextField = "ClassName";
					this.ddlClass.DataValueField = "ID";
					this.ddlClass.DataBind();
					this.ddlClass.Enabled = false;
					this.cblistStudent.Items.Insert(0, new ListItem("", this.modelComment.StudentId.ToString()));
					this.cblistStudent.SelectedValue = this.modelComment.StudentId.ToString();
					this.lblStudent.Text = new YunEdu.BLL.JC_StudentInfos().GetModel(this.modelComment.StudentId).StudentName;
					this.modelClassInfos = this.bllClassInfos.GetModel(this.modelComment.ClassId);
					if (this.modelClassInfos != null && base.UserName == this.modelClassInfos.TeacherNo)
					{
						this.pnlItems.Visible = true;
						DataTable dataTable = this.bllCommentClassTeacher.GetList(string.Concat(new object[]
						{
							"TermId='",
							this.modelComment.TermId,
							"' and StudentId='",
							this.modelComment.StudentId,
							"' and CreatorUserId='",
							this.modelComment.CreatorUserId,
							"'"
						}), "CommentItemsId,CommentValue").Tables[0];
						dataTable.PrimaryKey = new DataColumn[]
						{
							dataTable.Columns["CommentItemsId"]
						};
						Dictionary<string, string> dictionary = new Dictionary<string, string>();
						foreach (object obj in this.cblItems.Items)
						{
							ListItem listItem = (ListItem)obj;
							if (dataTable.Rows.Contains(listItem.Value))
							{
								DataRow dataRow = dataTable.Rows.Find(listItem.Value);
								listItem.Selected = true;
								dictionary.Add(listItem.Value, dataRow["CommentValue"].ToString());
							}
						}
						base.ClientScript.RegisterStartupScript(base.GetType(), "_CommonvalList", "<script>_CommonvalList=JSON.parse('" + new JavaScriptSerializer().Serialize(dictionary) + "');</script>");
					}
				}
			}
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00008CE8 File Offset: 0x00006EE8
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (this.id != Guid.Empty)
			{
				this.modelComment = this.bllComment.GetModel(this.id);
				this.modelClassInfos = this.bllClassInfos.GetModel(this.modelComment.ClassId);
			}
			else
			{
				Guid guid = default(Guid);
				if (string.IsNullOrEmpty(this.hidClassId.Value))
				{
					MessageBox.Show(this, "请选择班级！");
					return;
				}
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
					if (string.IsNullOrEmpty(this.cblistStudent.SelectedValue))
					{
						MessageBox.Show(this, "请选择学生！");
						return;
					}
				}
			}
			this.modelComment.CommentTime = new DateTime?(DateTime.Now);
			this.modelComment.Type = 2.ToString();
			this.modelComment.Contents = this.txtContents.Text;
			this.modelComment.CreatorUserId = new Guid(base.UserId);
			bool flag = true;
			XSDA.Model.DA_XS_Comment da_XS_Comment = new XSDA.Model.DA_XS_Comment();
			Dictionary<string, string> dictionary = new JavaScriptSerializer().Deserialize<Dictionary<string, string>>(this.hidItems.Value);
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
						this.bllComment.Add(this.modelComment);
						new XSDA.BLL.DA_Catalog().ModifyCatalog(this.modelComment.StudentId);
					}
				}
				if (flag)
				{
					MessageBox.ResponseScript(this, "alert('保存成功！');CloseBox('refresh');");
					return;
				}
			}
			else
			{
				XSDA.Model.DA_XS_CommentClassTeacher da_XS_CommentClassTeacher = new XSDA.Model.DA_XS_CommentClassTeacher();
				foreach (object obj in this.cblistStudent.Items)
				{
					ListItem listItem = (ListItem)obj;
					if (listItem.Selected)
					{
						this.modelComment.StudentId = new Guid(listItem.Value);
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
								break;
							}
							this.bllComment.Add(this.modelComment);
							new XSDA.BLL.DA_Catalog().ModifyCatalog(this.modelComment.StudentId);
						}
						if (!string.IsNullOrEmpty(this.cblItems.SelectedValue) && this.modelClassInfos.TeacherNo == base.UserName)
						{
							this.bllCommentClassTeacher.Delete(this.modelComment.TermId, this.modelComment.StudentId, this.modelComment.CreatorUserId);
							foreach (object obj2 in this.cblItems.Items)
							{
								ListItem listItem2 = (ListItem)obj2;
								if (listItem2.Selected && dictionary.ContainsKey(listItem2.Value) && this.dtCommon.Rows.Contains(dictionary[listItem2.Value]))
								{
									da_XS_CommentClassTeacher = new XSDA.Model.DA_XS_CommentClassTeacher();
									da_XS_CommentClassTeacher.SchoolColumnId = this.modelComment.SchoolColumnId;
									da_XS_CommentClassTeacher.SchoolColumnPath = this.modelComment.SchoolColumnPath;
									da_XS_CommentClassTeacher.SchoolYear = this.modelComment.SchoolYear;
									da_XS_CommentClassTeacher.TermId = this.modelComment.TermId;
									da_XS_CommentClassTeacher.GradeId = this.modelComment.GradeId;
									da_XS_CommentClassTeacher.ClassId = this.modelComment.ClassId;
									da_XS_CommentClassTeacher.StudentId = this.modelComment.StudentId;
									da_XS_CommentClassTeacher.CreatorUserId = this.modelComment.CreatorUserId;
									da_XS_CommentClassTeacher.CommentTime = this.modelComment.CommentTime;
									da_XS_CommentClassTeacher.CommentItemsId = new Guid(listItem2.Value);
									da_XS_CommentClassTeacher.CommentValue = dictionary[listItem2.Value];
									this.bllCommentClassTeacher.Add(da_XS_CommentClassTeacher);
								}
							}
						}
					}
				}
				if (flag)
				{
					MessageBox.ResponseScript(this, "alert('保存成功！');top.topManager.reloadPage('" + base.Request.QueryString["t"] + "');top.topManager.closePage();");
				}
			}
		}

		// Token: 0x0600006B RID: 107 RVA: 0x000093E4 File Offset: 0x000075E4
		protected void ddlClass_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.hidClassId.Value.Trim()))
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlClass, new YunEdu.BLL.JC_ClassInfos().GetList(string.Concat(new string[]
				{
					"SchoolYear='",
					base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear,
					"'and TeacherNo='",
					base.UserName,
					"'"
				}), "*", "OrderId").Tables[0], "", "ClassName", "ID", "请选择班级", "");
				this.ddlClass.SelectedValue = this.hidClassId.Value;
				this.StudentlistBind();
				return;
			}
			this.cblistStudent.Items.Clear();
		}

		// Token: 0x0600006C RID: 108 RVA: 0x000094CC File Offset: 0x000076CC
		public void StudentlistBind()
		{
			this.cblistStudent.DataSource = new YunEdu.BLL.JC_StudentInfos().GetList(string.Concat(new object[]
			{
				"ClassID='",
				this.hidClassId.Value,
				"' and id not in (select StudentId from DA_XS_Comment where TermId ='",
				base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID,
				"' and CreatorUserId ='",
				base.UserId,
				"' and ClassId='",
				this.hidClassId.Value,
				"' and type='",
				2,
				"') "
			}));
			this.cblistStudent.DataTextField = "studentname";
			this.cblistStudent.DataValueField = "id";
			this.cblistStudent.DataBind();
		}

		// Token: 0x0600006D RID: 109 RVA: 0x000095B0 File Offset: 0x000077B0
		protected override void OnLoadComplete(EventArgs e)
		{
			foreach (object obj in this.cblItems.Items)
			{
				ListItem listItem = (ListItem)obj;
				listItem.Attributes["onclick"] = "items(this);";
				listItem.Attributes["itemsid"] = listItem.Value;
			}
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00009634 File Offset: 0x00007834
		protected void btnClose_Click(object sender, EventArgs e)
		{
			if (base.RoleLevel.Contains(7.ToString()) || base.RoleLevel.Contains(8.ToString()))
			{
				MessageBox.ResponseScript(this, "CloseBox();");
				return;
			}
			base.Response.Redirect("finalComment_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
		}

		// Token: 0x0400008B RID: 139
		private XSDA.Model.DA_XS_Comment modelComment = new XSDA.Model.DA_XS_Comment();

		// Token: 0x0400008C RID: 140
		private XSDA.BLL.DA_XS_Comment bllComment = new XSDA.BLL.DA_XS_Comment();

		// Token: 0x0400008D RID: 141
		private XSDA.BLL.DA_XS_CommentClassTeacher bllCommentClassTeacher = new XSDA.BLL.DA_XS_CommentClassTeacher();

		// Token: 0x0400008E RID: 142
		private YunEdu.Model.UserInfos modelUserInfos = new YunEdu.Model.UserInfos();

		// Token: 0x0400008F RID: 143
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x04000090 RID: 144
		private YunEdu.Model.JC_ClassInfos modelClassInfos = new YunEdu.Model.JC_ClassInfos();

		// Token: 0x04000091 RID: 145
		private YunEdu.BLL.JC_ClassInfos bllClassInfos = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04000092 RID: 146
		private DataTable dtCommon = new DataTable();

		// Token: 0x04000093 RID: 147
		private Guid id = Guid.Empty;

		// Token: 0x04000094 RID: 148
		protected HtmlForm form1;

		// Token: 0x04000095 RID: 149
		protected HtmlTableRow pnlClass;

		// Token: 0x04000096 RID: 150
		protected DropDownList ddlClass;

		// Token: 0x04000097 RID: 151
		protected HiddenField hidClassId;

		// Token: 0x04000098 RID: 152
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04000099 RID: 153
		protected HtmlTableRow pnlSelectStudent;

		// Token: 0x0400009A RID: 154
		protected Label lblStudent;

		// Token: 0x0400009B RID: 155
		protected Panel pnlStudent;

		// Token: 0x0400009C RID: 156
		protected CheckBoxList cblistStudent;

		// Token: 0x0400009D RID: 157
		protected CustomValidator CustomValidator1;

		// Token: 0x0400009E RID: 158
		protected HtmlTableRow pnlItems;

		// Token: 0x0400009F RID: 159
		protected CheckBox ckbAll;

		// Token: 0x040000A0 RID: 160
		protected CheckBoxList cblItems;

		// Token: 0x040000A1 RID: 161
		protected HtmlTable tableItems;

		// Token: 0x040000A2 RID: 162
		protected HiddenField hidItems;

		// Token: 0x040000A3 RID: 163
		protected CustomValidator CustomValidator2;

		// Token: 0x040000A4 RID: 164
		protected TextBox txtContents;

		// Token: 0x040000A5 RID: 165
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x040000A6 RID: 166
		protected Button btnSave;

		// Token: 0x040000A7 RID: 167
		protected Button btnClose;
	}
}
