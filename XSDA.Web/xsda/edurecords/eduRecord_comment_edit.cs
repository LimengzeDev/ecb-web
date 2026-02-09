using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.Script.Serialization;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XSDA.BLL;
using XSDA.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace XSDA.Web.xsda.edurecords
{
	// Token: 0x02000020 RID: 32
	public class eduRecord_comment_edit : AdminCommonJC
	{
		// Token: 0x060000DA RID: 218 RVA: 0x0000EA18 File Offset: 0x0000CC18
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["eduRecordId"] != null)
			{
				Guid.TryParse(base.Request.QueryString["eduRecordId"], out this.eduRecordId);
			}
			if (base.Request.QueryString["id"] != null)
			{
				Guid.TryParse(base.Request.QueryString["id"], out this.id);
			}
			if (!base.IsPostBack)
			{
				if (this.eduRecordId != Guid.Empty)
				{
					this.Bind();
				}
				else
				{
					this.btnSubmit.Enabled = false;
				}
				this.Show();
			}
		}

		// Token: 0x060000DB RID: 219 RVA: 0x0000EACC File Offset: 0x0000CCCC
		private void Bind()
		{
			XSDA.Model.DA_XS_EduRecord model = new XSDA.BLL.DA_XS_EduRecord().GetModel(this.eduRecordId);
			if (model != null)
			{
				this.lblWeekNum.InnerText = "第 " + model.WeekNum + " 周";
				this.lblTheme.InnerText = model.Theme;
				this.tdDesc.InnerText = model.Description;
				this.cblistStudent.DataSource = new YunEdu.BLL.JC_StudentInfos().GetList("ClassID='" + model.ClassId + "'");
				this.cblistStudent.DataTextField = "studentname";
				this.cblistStudent.DataValueField = "id";
				this.cblistStudent.DataBind();
				this.modelClassInfos = this.bllClassInfos.GetModel(model.ClassId);
				if (this.modelClassInfos.TeacherNo == base.UserName)
				{
					this.cblItems.DataSource = new XSDA.BLL.DA_ZD_EduRecords().GetList(0, "SchoolColumnId=" + base.modelAreaUser.ColumnID, "OrderId,ModifyUserId desc,CreatorUserId desc").Tables[0];
					this.cblItems.DataTextField = "Name";
					this.cblItems.DataValueField = "ID";
					this.cblItems.DataBind();
					this.pnlItems.Visible = true;
				}
				if (this.bllSubjects.GetRecordCount(string.Concat(new object[]
				{
					"ClassID='",
					model.ClassId,
					"' and TeacherNo='",
					base.UserName,
					"'"
				})) > 0)
				{
					this.modelCommonType = this.bllCommonType.GetModel("ycjyjspjlx");
					if (this.modelCommonType != null)
					{
						this.cblSubject.DataSource = this.bllZD_Comment.GetList(string.Concat(new object[]
						{
							" SchoolColumnId=",
							base.modelAreaUser.ColumnID,
							" and CommonTypeId='",
							this.modelCommonType.ID,
							"' order by OrderId,ModifyTime desc,CreateTime desc"
						}), "ItemText,id").Tables[0];
						this.cblSubject.DataTextField = "ItemText";
						this.cblSubject.DataValueField = "id";
						this.cblSubject.DataBind();
					}
					else
					{
						MessageBox.Show(this, "请联系超级管理员，添加【养成教育教师评价类别】字典！");
						this.btnSubmit.Visible = false;
					}
					this.trSubject.Visible = true;
				}
				if (base.RoleLevel.Contains(7.ToString()))
				{
					this.modelCommonType = this.bllCommonType.GetModel("ycjyzwpjlx");
					if (this.modelCommonType != null)
					{
						this.radlStudentComment.DataSource = this.bllZD_Comment.GetList(string.Concat(new object[]
						{
							" SchoolColumnId=",
							base.modelAreaUser.ColumnID,
							" and CommonTypeId='",
							this.modelCommonType.ID,
							"' order by OrderId,ModifyTime desc,CreateTime desc"
						}), "ItemText,ItemValue").Tables[0];
						this.radlStudentComment.DataTextField = "ItemText";
						this.radlStudentComment.DataValueField = "ItemValue";
						this.radlStudentComment.DataBind();
					}
					else
					{
						MessageBox.Show(this, "请联系超级管理员，添加【养成教育学生自我评价类别】字典！");
						this.btnSubmit.Visible = false;
					}
					this.pnlStudentComment.Visible = true;
					return;
				}
				if (base.RoleLevel.Contains(8.ToString()))
				{
					this.modelCommonType = this.bllCommonType.GetModel("ycjyjzpjlx");
					if (this.modelCommonType != null)
					{
						this.radlStudentComment.DataSource = this.bllZD_Comment.GetList(string.Concat(new object[]
						{
							" SchoolColumnId=",
							base.modelAreaUser.ColumnID,
							" and CommonTypeId='",
							this.modelCommonType.ID,
							"' order by OrderId,ModifyTime desc,CreateTime desc"
						}), "ItemText,ItemValue").Tables[0];
						this.radlStudentComment.DataTextField = "ItemText";
						this.radlStudentComment.DataValueField = "ItemValue";
						this.radlStudentComment.DataBind();
					}
					else
					{
						MessageBox.Show(this, "请联系超级管理员，添加【养成教育家长评价类别】字典！");
						this.btnSubmit.Visible = false;
					}
					this.pnlStudentComment.Visible = true;
					this.trComments.Visible = true;
					return;
				}
				this.pnlSelectStudent.Visible = true;
			}
		}

		// Token: 0x060000DC RID: 220 RVA: 0x0000EF88 File Offset: 0x0000D188
		private void Show()
		{
			this.modelEduRecord = this.bllEduRecord.GetModel(this.eduRecordId);
			if (this.modelEduRecord != null)
			{
				if (base.RoleLevel.Contains(7.ToString()))
				{
					YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel(new Guid(base.UserId));
					if (model != null)
					{
						this.modelEduCommentSelf = this.bllEduCommentSelf.GetModel(this.modelEduRecord.ID, model.ID);
						if (this.modelEduCommentSelf != null)
						{
							this.radlStudentComment.SelectedValue = this.modelEduCommentSelf.CommentValue;
							return;
						}
					}
				}
				else if (base.RoleLevel.Contains(8.ToString()))
				{
					this.modelEduCommentParent = this.bllEduCommentParent.GetModel(this.modelEduRecord.ID, base.StudentId, new Guid(base.UserId));
					if (this.modelEduCommentParent != null)
					{
						this.radlStudentComment.SelectedValue = this.modelEduCommentParent.CommentValue;
						this.txtContents.Text = this.modelEduCommentParent.Comments;
						return;
					}
				}
				else if (this.id != Guid.Empty)
				{
					this.pnlStudent.Visible = false;
					this.modelClassInfos = this.bllClassInfos.GetModel(this.modelEduRecord.ClassId);
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
					DataTable dataTable = new DataTable();
					DataTable dataTable2 = new DataTable();
					if (this.modelClassInfos.TeacherNo == base.UserName)
					{
						this.modelEduCommentClassTeacher = this.bllEduCommentClassTeacher.GetModel(this.id);
						if (this.modelEduCommentClassTeacher != null)
						{
							this.cblistStudent.Items.Clear();
							this.cblistStudent.Items.Insert(0, new ListItem("", this.modelEduCommentClassTeacher.StudentId.ToString()));
							this.cblistStudent.SelectedValue = this.modelEduCommentClassTeacher.StudentId.ToString();
							this.lblStudent.Text = new YunEdu.BLL.JC_StudentInfos().GetModel(this.modelEduCommentClassTeacher.StudentId).StudentName;
							dataTable = this.bllEduCommentClassTeacher.GetList(string.Concat(new object[]
							{
								"EduRecordId='",
								this.modelEduRecord.ID,
								"' and StudentId='",
								this.modelEduCommentClassTeacher.StudentId,
								"' and CreateUserId='",
								this.modelEduCommentClassTeacher.CreateUserId,
								"'"
							}), "ItemCode,ItemValue").Tables[0];
							dataTable.PrimaryKey = new DataColumn[]
							{
								dataTable.Columns["ItemCode"]
							};
							foreach (object obj in this.cblItems.Items)
							{
								ListItem listItem = (ListItem)obj;
								if (dataTable.Rows.Contains(listItem.Value))
								{
									DataRow dataRow = dataTable.Rows.Find(listItem.Value);
									listItem.Selected = true;
									dictionary.Add(listItem.Value, dataRow["ItemValue"]);
								}
							}
						}
					}
					if (this.bllSubjects.GetRecordCount(string.Concat(new object[]
					{
						"ClassID='",
						this.modelEduRecord.ClassId,
						"' and TeacherNo='",
						base.UserName,
						"'"
					})) > 0)
					{
						this.modelEduCommentTeacher = this.bllEduCommnetTeacher.GetModel(this.id);
						if (this.modelClassInfos.TeacherNo == base.UserName)
						{
							this.modelEduCommentTeacher = new XSDA.Model.DA_XS_EduCommentTeacher();
							this.modelEduCommentTeacher.CreateUserId = this.modelEduCommentClassTeacher.CreateUserId;
							this.modelEduCommentTeacher.StudentId = this.modelEduCommentClassTeacher.StudentId;
							this.modelEduCommentTeacher.CreateTime = this.modelEduCommentClassTeacher.CreateTime;
						}
						if (this.modelEduCommentTeacher != null)
						{
							this.cblistStudent.Items.Clear();
							this.cblistStudent.Items.Insert(0, new ListItem("", this.modelEduCommentTeacher.StudentId.ToString()));
							this.cblistStudent.SelectedValue = this.modelEduCommentTeacher.StudentId.ToString();
							this.lblStudent.Text = new YunEdu.BLL.JC_StudentInfos().GetModel(this.modelEduCommentTeacher.StudentId).StudentName;
							dataTable2 = this.bllEduCommnetTeacher.GetList(string.Concat(new object[]
							{
								"EduRecordId='",
								this.modelEduRecord.ID,
								"' and StudentId='",
								this.modelEduCommentTeacher.StudentId,
								"' and CreateUserId='",
								this.modelEduCommentTeacher.CreateUserId,
								"'"
							}), "ItemCode,ItemValue").Tables[0];
							dataTable2.PrimaryKey = new DataColumn[]
							{
								dataTable2.Columns["ItemCode"]
							};
							foreach (object obj2 in this.cblSubject.Items)
							{
								ListItem listItem2 = (ListItem)obj2;
								if (dataTable2.Rows.Contains(listItem2.Value))
								{
									DataRow dataRow2 = dataTable2.Rows.Find(listItem2.Value);
									listItem2.Selected = true;
									dictionary2.Add(listItem2.Value, dataRow2["ItemValue"]);
								}
							}
						}
					}
					base.ClientScript.RegisterStartupScript(base.GetType(), "_CommonvalList", string.Concat(new string[]
					{
						"<script>_CommonvalList=JSON.parse('",
						new JavaScriptSerializer().Serialize(dictionary),
						"');_SubjectvalList=JSON.parse('",
						new JavaScriptSerializer().Serialize(dictionary2),
						"');</script>"
					}));
				}
			}
		}

		// Token: 0x060000DD RID: 221 RVA: 0x0000F630 File Offset: 0x0000D830
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			this.modelEduRecord = this.bllEduRecord.GetModel(this.eduRecordId);
			if (this.modelEduRecord != null)
			{
				DateTime now = DateTime.Now;
				bool flag = true;
				if (base.RoleLevel.Contains(7.ToString()))
				{
					YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel(new Guid(base.UserId));
					if (model != null)
					{
						this.modelEduCommentSelf = this.bllEduCommentSelf.GetModel(this.modelEduRecord.ID, model.ID);
						if (this.modelEduCommentSelf != null)
						{
							this.modelEduCommentSelf.CommentValue = this.radlStudentComment.SelectedValue;
							this.modelEduCommentSelf.CreateTime = new DateTime?(now);
							this.bllEduCommentSelf.Update(this.modelEduCommentSelf);
						}
						else
						{
							if (!new XSDA.BLL.DA_Catalog().CatalogExists(model.ID))
							{
								MessageBox.Show(this, "保存失败：没有为学生创建成长档案！");
								flag = false;
								return;
							}
							this.modelEduCommentSelf = new XSDA.Model.DA_XS_EduCommentSelf();
							this.modelEduCommentSelf.SchoolColumnId = this.modelEduRecord.SchoolColumnId;
							this.modelEduCommentSelf.SchoolColumnPath = this.modelEduRecord.SchoolColumnPath;
							this.modelEduCommentSelf.SchoolYear = this.modelEduRecord.SchoolYear;
							this.modelEduCommentSelf.TermId = this.modelEduRecord.TermId;
							this.modelEduCommentSelf.EduRecordId = this.modelEduRecord.ID;
							this.modelEduCommentSelf.CreateUserId = model.ID;
							this.modelEduCommentSelf.CreateTime = new DateTime?(now);
							this.modelEduCommentSelf.CommentValue = this.radlStudentComment.SelectedValue;
							this.bllEduCommentSelf.Add(this.modelEduCommentSelf);
							new XSDA.BLL.DA_Catalog().ModifyCatalog(model.ID);
						}
					}
					if (flag)
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('保存成功！');CloseBox();</script>");
						return;
					}
				}
				else if (base.RoleLevel.Contains(8.ToString()))
				{
					this.modelEduCommentParent = this.bllEduCommentParent.GetModel(this.modelEduRecord.ID, base.StudentId, new Guid(base.UserId));
					if (this.modelEduCommentParent != null)
					{
						this.modelEduCommentParent.CommentValue = this.radlStudentComment.SelectedValue;
						this.modelEduCommentParent.CreateTime = new DateTime?(now);
						this.modelEduCommentParent.Comments = this.txtContents.Text;
						this.bllEduCommentParent.Update(this.modelEduCommentParent);
					}
					else
					{
						if (!new XSDA.BLL.DA_Catalog().CatalogExists(base.StudentId))
						{
							MessageBox.Show(this, "保存失败：没有为学生创建成长档案！");
							flag = false;
							return;
						}
						this.modelEduCommentParent = new XSDA.Model.DA_XS_EduCommentParent();
						this.modelEduCommentParent.SchoolColumnId = this.modelEduRecord.SchoolColumnId;
						this.modelEduCommentParent.SchoolColumnPath = this.modelEduRecord.SchoolColumnPath;
						this.modelEduCommentParent.SchoolYear = this.modelEduRecord.SchoolYear;
						this.modelEduCommentParent.TermId = this.modelEduRecord.TermId;
						this.modelEduCommentParent.EduRecordId = this.modelEduRecord.ID;
						this.modelEduCommentParent.CreateUserId = new Guid(base.UserId);
						this.modelEduCommentParent.StudentId = base.StudentId;
						this.modelEduCommentParent.CreateTime = new DateTime?(now);
						this.modelEduCommentParent.CommentValue = this.radlStudentComment.SelectedValue;
						this.modelEduCommentParent.Comments = this.txtContents.Text;
						this.bllEduCommentParent.Add(this.modelEduCommentParent);
						new XSDA.BLL.DA_Catalog().ModifyCatalog(this.modelEduCommentParent.StudentId);
					}
					if (flag)
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('保存成功！');CloseBox();</script>");
						return;
					}
				}
				else
				{
					this.modelClassInfos = this.bllClassInfos.GetModel(this.modelEduRecord.ClassId);
					DataSet subjectByClassTeacherNo = new YunEdu.BLL.JC_Subjects().GetSubjectByClassTeacherNo(this.modelEduRecord.ClassId.ToString(), base.UserName);
					string subjectCode = string.Empty;
					if (subjectByClassTeacherNo.Tables[0].Rows.Count > 0)
					{
						subjectCode = subjectByClassTeacherNo.Tables[0].Rows[0]["dictValue"].ToString();
					}
					Dictionary<string, string> dictionary = new JavaScriptSerializer().Deserialize<Dictionary<string, string>>(this.hidItems.Value);
					Dictionary<string, string> dictionary2 = new JavaScriptSerializer().Deserialize<Dictionary<string, string>>(this.hidSubject.Value);
					foreach (object obj in this.cblistStudent.Items)
					{
						ListItem listItem = (ListItem)obj;
						if (listItem.Selected)
						{
							if (new XSDA.BLL.DA_Catalog().CatalogExists(new Guid(listItem.Value)))
							{
								new XSDA.BLL.DA_Catalog().ModifyCatalog(new Guid(listItem.Value));
								if (this.modelClassInfos.TeacherNo == base.UserName)
								{
									this.bllEduCommentClassTeacher.Delete(this.modelEduRecord.ID, new Guid(listItem.Value), new Guid(base.UserId));
									foreach (object obj2 in this.cblItems.Items)
									{
										ListItem listItem2 = (ListItem)obj2;
										if (listItem2.Selected && dictionary.ContainsKey(listItem2.Value) && decimal.Parse(dictionary[listItem2.Value]) >= 0m)
										{
											this.modelEduCommentClassTeacher = new XSDA.Model.DA_XS_EduCommentClassTeacher();
											this.modelEduCommentClassTeacher.SchoolColumnId = this.modelEduRecord.SchoolColumnId;
											this.modelEduCommentClassTeacher.SchoolColumnPath = this.modelEduRecord.SchoolColumnPath;
											this.modelEduCommentClassTeacher.SchoolYear = this.modelEduRecord.SchoolYear;
											this.modelEduCommentClassTeacher.TermId = this.modelEduRecord.TermId;
											this.modelEduCommentClassTeacher.EduRecordId = this.modelEduRecord.ID;
											this.modelEduCommentClassTeacher.CreateUserId = new Guid(base.UserId);
											this.modelEduCommentClassTeacher.StudentId = new Guid(listItem.Value);
											this.modelEduCommentClassTeacher.CreateTime = new DateTime?(now);
											this.modelEduCommentClassTeacher.ItemCode = new Guid(listItem2.Value);
											this.modelEduCommentClassTeacher.ItemName = listItem2.Text;
											this.modelEduCommentClassTeacher.ItemValue = new decimal?(decimal.Parse(dictionary[listItem2.Value]));
											this.bllEduCommentClassTeacher.Add(this.modelEduCommentClassTeacher);
										}
									}
								}
								if (this.bllSubjects.GetRecordCount(string.Concat(new object[]
								{
									"ClassID='",
									this.modelEduRecord.ClassId,
									"' and TeacherNo='",
									base.UserName,
									"'"
								})) <= 0)
								{
									continue;
								}
								this.bllEduCommnetTeacher.Delete(this.modelEduRecord.ID, new Guid(listItem.Value), new Guid(base.UserId));
								using (IEnumerator enumerator3 = this.cblSubject.Items.GetEnumerator())
								{
									while (enumerator3.MoveNext())
									{
										object obj3 = enumerator3.Current;
										ListItem listItem3 = (ListItem)obj3;
										if (listItem3.Selected && dictionary2.ContainsKey(listItem3.Value) && decimal.Parse(dictionary2[listItem3.Value]) >= 0m)
										{
											this.modelEduCommentTeacher = new XSDA.Model.DA_XS_EduCommentTeacher();
											this.modelEduCommentTeacher.SchoolColumnId = this.modelEduRecord.SchoolColumnId;
											this.modelEduCommentTeacher.SchoolColumnPath = this.modelEduRecord.SchoolColumnPath;
											this.modelEduCommentTeacher.SchoolYear = this.modelEduRecord.SchoolYear;
											this.modelEduCommentTeacher.TermId = this.modelEduRecord.TermId;
											this.modelEduCommentTeacher.EduRecordId = this.modelEduRecord.ID;
											this.modelEduCommentTeacher.CreateUserId = new Guid(base.UserId);
											this.modelEduCommentTeacher.StudentId = new Guid(listItem.Value);
											this.modelEduCommentTeacher.CreateTime = new DateTime?(now);
											this.modelEduCommentTeacher.ItemCode = new Guid(listItem3.Value);
											this.modelEduCommentTeacher.ItemName = listItem3.Text;
											this.modelEduCommentTeacher.ItemValue = new decimal?(decimal.Parse(dictionary2[listItem3.Value]));
											this.modelEduCommentTeacher.SubjectCode = subjectCode;
											this.bllEduCommnetTeacher.Add(this.modelEduCommentTeacher);
										}
									}
									continue;
								}
							}
							MessageBox.Show(this, "保存失败：没有为学生创建成长档案！");
							flag = false;
							break;
						}
					}
					if (flag)
					{
						MessageBox.ResponseScript(this, "alert('保存成功！');CloseBox(1);");
					}
				}
			}
		}

		// Token: 0x060000DE RID: 222 RVA: 0x0000FFD8 File Offset: 0x0000E1D8
		protected override void OnLoadComplete(EventArgs e)
		{
			foreach (object obj in this.cblItems.Items)
			{
				ListItem listItem = (ListItem)obj;
				listItem.Attributes["onclick"] = "items(this);";
				listItem.Attributes["itemsid"] = listItem.Value;
			}
			foreach (object obj2 in this.cblSubject.Items)
			{
				ListItem listItem2 = (ListItem)obj2;
				listItem2.Attributes["onclick"] = "subject(this);";
				listItem2.Attributes["itemsid"] = listItem2.Value;
			}
		}

		// Token: 0x04000171 RID: 369
		private XSDA.Model.DA_ZD_CommonType modelCommonType = new XSDA.Model.DA_ZD_CommonType();

		// Token: 0x04000172 RID: 370
		private XSDA.BLL.DA_ZD_CommonType bllCommonType = new XSDA.BLL.DA_ZD_CommonType();

		// Token: 0x04000173 RID: 371
		private XSDA.BLL.DA_ZD_Common bllZD_Comment = new XSDA.BLL.DA_ZD_Common();

		// Token: 0x04000174 RID: 372
		private YunEdu.Model.JC_Subjects modelSubjects = new YunEdu.Model.JC_Subjects();

		// Token: 0x04000175 RID: 373
		private YunEdu.BLL.JC_Subjects bllSubjects = new YunEdu.BLL.JC_Subjects();

		// Token: 0x04000176 RID: 374
		private YunEdu.Model.JC_ClassInfos modelClassInfos = new YunEdu.Model.JC_ClassInfos();

		// Token: 0x04000177 RID: 375
		private YunEdu.BLL.JC_ClassInfos bllClassInfos = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04000178 RID: 376
		private XSDA.Model.DA_XS_EduRecord modelEduRecord = new XSDA.Model.DA_XS_EduRecord();

		// Token: 0x04000179 RID: 377
		private XSDA.BLL.DA_XS_EduRecord bllEduRecord = new XSDA.BLL.DA_XS_EduRecord();

		// Token: 0x0400017A RID: 378
		private XSDA.Model.DA_XS_EduCommentSelf modelEduCommentSelf = new XSDA.Model.DA_XS_EduCommentSelf();

		// Token: 0x0400017B RID: 379
		private XSDA.BLL.DA_XS_EduCommentSelf bllEduCommentSelf = new XSDA.BLL.DA_XS_EduCommentSelf();

		// Token: 0x0400017C RID: 380
		private XSDA.Model.DA_XS_EduCommentParent modelEduCommentParent = new XSDA.Model.DA_XS_EduCommentParent();

		// Token: 0x0400017D RID: 381
		private XSDA.BLL.DA_XS_EduCommentParent bllEduCommentParent = new XSDA.BLL.DA_XS_EduCommentParent();

		// Token: 0x0400017E RID: 382
		private XSDA.BLL.DA_XS_EduCommentTeacher bllEduCommnetTeacher = new XSDA.BLL.DA_XS_EduCommentTeacher();

		// Token: 0x0400017F RID: 383
		private XSDA.BLL.DA_XS_EduCommentClassTeacher bllEduCommentClassTeacher = new XSDA.BLL.DA_XS_EduCommentClassTeacher();

		// Token: 0x04000180 RID: 384
		private XSDA.Model.DA_XS_EduCommentClassTeacher modelEduCommentClassTeacher = new XSDA.Model.DA_XS_EduCommentClassTeacher();

		// Token: 0x04000181 RID: 385
		private XSDA.Model.DA_XS_EduCommentTeacher modelEduCommentTeacher = new XSDA.Model.DA_XS_EduCommentTeacher();

		// Token: 0x04000182 RID: 386
		private DataTable dtCommon = new DataTable();

		// Token: 0x04000183 RID: 387
		private Guid eduRecordId = default(Guid);

		// Token: 0x04000184 RID: 388
		private Guid id = default(Guid);

		// Token: 0x04000185 RID: 389
		protected HtmlForm form1;

		// Token: 0x04000186 RID: 390
		protected HtmlGenericControl lblWeekNum;

		// Token: 0x04000187 RID: 391
		protected HtmlGenericControl lblTheme;

		// Token: 0x04000188 RID: 392
		protected HtmlTableCell tdDesc;

		// Token: 0x04000189 RID: 393
		protected HtmlTableRow pnlStudentComment;

		// Token: 0x0400018A RID: 394
		protected RadioButtonList radlStudentComment;

		// Token: 0x0400018B RID: 395
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x0400018C RID: 396
		protected HtmlTableRow pnlSelectStudent;

		// Token: 0x0400018D RID: 397
		protected Label lblStudent;

		// Token: 0x0400018E RID: 398
		protected Panel pnlStudent;

		// Token: 0x0400018F RID: 399
		protected CheckBoxList cblistStudent;

		// Token: 0x04000190 RID: 400
		protected CustomValidator CustomValidator1;

		// Token: 0x04000191 RID: 401
		protected HtmlTableRow pnlItems;

		// Token: 0x04000192 RID: 402
		protected CheckBox ckbAll;

		// Token: 0x04000193 RID: 403
		protected CheckBoxList cblItems;

		// Token: 0x04000194 RID: 404
		protected HtmlTable tableItems;

		// Token: 0x04000195 RID: 405
		protected HiddenField hidItems;

		// Token: 0x04000196 RID: 406
		protected CustomValidator CustomValidator2;

		// Token: 0x04000197 RID: 407
		protected HtmlTableRow trSubject;

		// Token: 0x04000198 RID: 408
		protected CheckBox ckbSubject;

		// Token: 0x04000199 RID: 409
		protected CheckBoxList cblSubject;

		// Token: 0x0400019A RID: 410
		protected HtmlTable tableSubject;

		// Token: 0x0400019B RID: 411
		protected HiddenField hidSubject;

		// Token: 0x0400019C RID: 412
		protected CustomValidator CustomValidator4;

		// Token: 0x0400019D RID: 413
		protected HtmlTableRow trComments;

		// Token: 0x0400019E RID: 414
		protected TextBox txtContents;

		// Token: 0x0400019F RID: 415
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x040001A0 RID: 416
		protected Button btnSubmit;
	}
}
