using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.Common;
using ZBPK.BLL;
using ZBPK.Model;

namespace ZBPK.Web.ZB
{
	// Token: 0x02000021 RID: 33
	public class zb_Student_Edit : AdminCommonJC
	{
		// Token: 0x060000DA RID: 218 RVA: 0x00018D88 File Offset: 0x00016F88
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				Guid.TryParse(base.Request.QueryString["Id"], out this.ID);
			}
			this.subjects = base.Request.QueryString["subject"];
			this.type = base.Request.QueryString["type"];
			if (!base.IsPostBack)
			{
				if (this.ID != Guid.Empty)
				{
					this.BindClass();
					this.Show();
				}
			}
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00018E40 File Offset: 0x00017040
		public void BindClass()
		{
			this.model_Students = this.bll_Students.GetModel(this.ID);
			if (this.model_Students != null)
			{
				DataTable dataTable = this.bll_Class.GetList(string.Concat(new object[]
				{
					"ColumnId='",
					base.modelAreaUser.ColumnID,
					"' and GradeId='",
					this.model_Students.GradeId,
					"' Order By OrderId"
				})).Tables[0];
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					int recordCount = this.bll_Students.GetRecordCount("ClassId='" + dataTable.Rows[i]["Id"].ToString() + "'");
					this.ddlClass.Items.Insert(i, new ListItem(string.Concat(new object[]
					{
						dataTable.Rows[i]["ClassName"].ToString(),
						"{已有",
						recordCount,
						"人}"
					}), dataTable.Rows[i]["Id"].ToString()));
				}
				this.ddlClass.Items.Insert(0, new ListItem("==请选择==", "-1"));
				this.model_xkcfg = this.bll_xkcfg.GetModel(this.model_Students.TermId, this.model_Students.GradeId);
				if (this.model_xkcfg != null)
				{
					string[] array = this.model_xkcfg.Subjects.Split(new char[]
					{
						','
					});
					int num = 0;
					foreach (string text in array)
					{
						this.model_pksubject = this.bll_pxsubject.GetModelBySubjectCode(text.ToString(), base.modelAreaUser.ColumnID);
						if (this.model_pksubject != null)
						{
							this.cblSubject.Items.Insert(num, new ListItem(this.model_pksubject.SubjectName, this.model_pksubject.SubjectCode));
							num++;
						}
					}
				}
			}
		}

		// Token: 0x060000DC RID: 220 RVA: 0x000190CC File Offset: 0x000172CC
		public void Show()
		{
			this.model_Students = this.bll_Students.GetModel(this.ID);
			if (this.model_Students != null)
			{
				this.txtStudentName.Text = this.model_Students.StudentName;
				this.txtIdCard.Text = this.model_Students.IdCardNo;
			}
			if (this.type != "2")
			{
				StringBuilder stringBuilder = new StringBuilder();
				string[] array = this.subjects.Split(new char[]
				{
					','
				});
				foreach (string text in array)
				{
					this.model_pksubject = this.bll_pxsubject.GetModelBySubjectCode(text.ToString(), base.modelAreaUser.ColumnID);
					if (this.model_pksubject != null)
					{
						stringBuilder.Append(this.model_pksubject.SubjectName + ",");
						foreach (object obj in this.cblSubject.Items)
						{
							ListItem listItem = (ListItem)obj;
							if (this.model_pksubject.SubjectName == listItem.Text)
							{
								listItem.Selected = true;
							}
						}
					}
					else
					{
						stringBuilder.Append("");
					}
				}
			}
			int num = 1;
			for (int j = 0; j < this.cblSubject.Items.Count; j++)
			{
				if (this.cblSubject.Items[j].Selected)
				{
					num++;
				}
				if (num > 3)
				{
					for (int k = 0; k < this.cblSubject.Items.Count; k++)
					{
						if (!this.cblSubject.Items[k].Selected)
						{
							this.cblSubject.Items[k].Enabled = false;
						}
					}
				}
			}
			if (this.type == "1")
			{
				this.cblSubject.Enabled = false;
			}
			else if (this.type == "2")
			{
				this.tr_Subject.Style.Add("display", "none");
			}
			else
			{
				this.tr_class.Style.Add("display", "none");
			}
		}

		// Token: 0x060000DD RID: 221 RVA: 0x000193D0 File Offset: 0x000175D0
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (this.ID != Guid.Empty)
			{
				this.model_Students = this.bll_Students.GetModel(this.ID);
				if (this.type == "2")
				{
					this.model_Students.ClassId = new Guid(this.ddlClass.SelectedValue);
					if (this.bll_Students.Update(this.model_Students))
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('编辑成功！',{time: 1000}, function(){ColseWindow();}); </script>");
					}
				}
				else if (this.model_Students != null)
				{
					this.bll_xkrecord.DeleteByStudentId(this.model_Students.Id, this.model_Students.TermId);
					foreach (object obj in this.cblSubject.Items)
					{
						ListItem listItem = (ListItem)obj;
						if (listItem.Selected)
						{
							this.model_course = this.bll_course.GetModel(listItem.Value.ToString(), this.model_Students.GradeId);
							if (this.model_course != null)
							{
								this.model_xkrecord = new ZBPK.Model.xk_record();
								this.model_xkrecord.Id = Guid.NewGuid();
								this.model_xkrecord.ColumnId = new int?(base.modelAreaUser.ColumnID);
								this.model_xkrecord.ColumnPath = base.modelAreaUser.ColumnPath;
								this.model_xkrecord.SelectTime = new DateTime?(DateTime.Now);
								this.model_xkrecord.StudentId = this.model_Students.Id;
								this.model_xkrecord.CourseId = this.model_course.Id;
								this.model_xkrecord.TermId = this.model_course.TermId;
								if (this.bll_xkrecord.Add(this.model_xkrecord) > 0)
								{
									MessageBox.ResponseScript(this, "layer.msg('编辑成功！',{time: 1000}, function(){ColseWindow();});");
								}
								else
								{
									MessageBox.ResponseScript(this, "layer.msg('编辑失败！')");
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00019650 File Offset: 0x00017850
		protected void cblSubject_SelectedIndexChanged(object sender, EventArgs e)
		{
			int num = 1;
			for (int i = 0; i < this.cblSubject.Items.Count; i++)
			{
				if (this.cblSubject.Items[i].Selected)
				{
					num++;
				}
				if (num > 3)
				{
					for (int j = 0; j < this.cblSubject.Items.Count; j++)
					{
						if (!this.cblSubject.Items[j].Selected)
						{
							this.cblSubject.Items[j].Enabled = false;
						}
					}
				}
				else
				{
					for (int j = 0; j < this.cblSubject.Items.Count; j++)
					{
						if (!this.cblSubject.Items[j].Selected)
						{
							this.cblSubject.Items[j].Enabled = true;
						}
					}
				}
			}
		}

		// Token: 0x040001C0 RID: 448
		public new Guid ID = Guid.Empty;

		// Token: 0x040001C1 RID: 449
		public string subjects = "";

		// Token: 0x040001C2 RID: 450
		public string type = "";

		// Token: 0x040001C3 RID: 451
		private ZBPK.Model.fb_students model_Students = new ZBPK.Model.fb_students();

		// Token: 0x040001C4 RID: 452
		private ZBPK.BLL.fb_students bll_Students = new ZBPK.BLL.fb_students();

		// Token: 0x040001C5 RID: 453
		private ZBPK.BLL.fb_class bll_Class = new ZBPK.BLL.fb_class();

		// Token: 0x040001C6 RID: 454
		private ZBPK.Model.fb_class model_Class = new ZBPK.Model.fb_class();

		// Token: 0x040001C7 RID: 455
		private ZBPK.Model.xk_select_config model_xkcfg = new ZBPK.Model.xk_select_config();

		// Token: 0x040001C8 RID: 456
		private ZBPK.BLL.xk_select_config bll_xkcfg = new ZBPK.BLL.xk_select_config();

		// Token: 0x040001C9 RID: 457
		private ZBPK.Model.fb_class modelclass = new ZBPK.Model.fb_class();

		// Token: 0x040001CA RID: 458
		private ZBPK.BLL.fb_class bllclass = new ZBPK.BLL.fb_class();

		// Token: 0x040001CB RID: 459
		private ZBPK.Model.xk_record model_xkrecord = new ZBPK.Model.xk_record();

		// Token: 0x040001CC RID: 460
		private ZBPK.BLL.xk_record bll_xkrecord = new ZBPK.BLL.xk_record();

		// Token: 0x040001CD RID: 461
		private ZBPK.Model.pk_subjects model_pksubject = new ZBPK.Model.pk_subjects();

		// Token: 0x040001CE RID: 462
		private ZBPK.BLL.pk_subjects bll_pxsubject = new ZBPK.BLL.pk_subjects();

		// Token: 0x040001CF RID: 463
		private ZBPK.Model.xk_course model_course = new ZBPK.Model.xk_course();

		// Token: 0x040001D0 RID: 464
		private ZBPK.BLL.xk_course bll_course = new ZBPK.BLL.xk_course();

		// Token: 0x040001D1 RID: 465
		protected HtmlForm form1;

		// Token: 0x040001D2 RID: 466
		protected TextBox txtIdCard;

		// Token: 0x040001D3 RID: 467
		protected TextBox txtStudentName;

		// Token: 0x040001D4 RID: 468
		protected HtmlTableRow tr_Subject;

		// Token: 0x040001D5 RID: 469
		protected CheckBoxList cblSubject;

		// Token: 0x040001D6 RID: 470
		protected HtmlTableRow tr_class;

		// Token: 0x040001D7 RID: 471
		protected DropDownList ddlClass;

		// Token: 0x040001D8 RID: 472
		protected Button btnSubmit;

		// Token: 0x040001D9 RID: 473
		protected Button btnExit;
	}
}
