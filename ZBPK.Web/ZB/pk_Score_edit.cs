using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;
using ZBPK.BLL;
using ZBPK.Model;

namespace ZBPK.Web.ZB
{
	// Token: 0x02000017 RID: 23
	public class pk_Score_edit : AdminCommonJC
	{
		// Token: 0x0600009B RID: 155 RVA: 0x00012510 File Offset: 0x00010710
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				Guid.TryParse(base.Request.QueryString["Id"], out this.ID);
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["select_config_id"]))
			{
				Guid.TryParse(base.Request.QueryString["select_config_id"], out this.select_config_id);
			}
			ZBPK.Model.xk_select_config model = new ZBPK.BLL.xk_select_config().GetModel(this.select_config_id);
			if (model != null)
			{
				string[] array = model.Subjects.Split(new char[]
				{
					','
				});
				for (int i = 0; i < array.Length; i++)
				{
					this.model_Subject = this.bll_Subject.GetModelBySubjectCode(array[i], Convert.ToInt32(base.modelAreaUser.ColumnID));
					if (this.model_Subject != null)
					{
						this._SubjectName[i] = this.model_Subject.SubjectName;
					}
				}
				this.lblwl.Text = this._SubjectName[0] + "：";
				this.Label1.Text = this._SubjectName[1] + "：";
				this.Label2.Text = this._SubjectName[2] + "：";
				this.Label3.Text = this._SubjectName[3] + "：";
				this.Label4.Text = this._SubjectName[4] + "：";
				this.Label5.Text = this._SubjectName[5] + "：";
			}
			if (!base.IsPostBack)
			{
				if (this.ID != Guid.Empty)
				{
					this.Show();
				}
			}
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00012710 File Offset: 0x00010910
		public void Show()
		{
			DataTable dataTable = this.bll_Score.GetList("StudentName, Score, IdCardNo,SubjectName", "dbo.pk_Score A LEFT JOIN dbo.pk_subjects B ON A.SubjectCode=B.SubjectCode LEFT JOIN dbo.fb_students C ON a.StudentId=c.Id", "A.StudentId='" + this.ID + "'", "Score").Tables[0];
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				this.txtStudentName.Text = dataRow["StudentName"].ToString();
				this.txtIDCard.Text = dataRow["IdCardNo"].ToString();
				DataRow[] array = dataTable.Select("SubjectName like '%语文%'");
				if (array.Length > 0)
				{
					this.txtYW.Text = array[0]["Score"].ToString();
				}
				DataRow[] array2 = dataTable.Select("SubjectName like '%数学%'");
				if (array2.Length > 0)
				{
					this.txtSX.Text = array2[0]["Score"].ToString();
				}
				DataRow[] array3 = dataTable.Select("SubjectName like '%英语%' or SubjectName like '%外语%'");
				if (array3.Length > 0)
				{
					this.txtYY.Text = array3[0]["Score"].ToString();
				}
				DataRow[] array4 = dataTable.Select("SubjectName like '%" + this._SubjectName[0] + "%'");
				if (array4.Length > 0)
				{
					this.txtWL.Text = array4[0]["Score"].ToString();
				}
				DataRow[] array5 = dataTable.Select("SubjectName like '%" + this._SubjectName[1] + "%'");
				if (array5.Length > 0)
				{
					this.txtHX.Text = array5[0]["Score"].ToString();
				}
				DataRow[] array6 = dataTable.Select("SubjectName like '%" + this._SubjectName[2] + "%'");
				if (array6.Length > 0)
				{
					this.txtSW.Text = array6[0]["Score"].ToString();
				}
				DataRow[] array7 = dataTable.Select("SubjectName like '%" + this._SubjectName[3] + "%'");
				if (array7.Length > 0)
				{
					this.txtZZ.Text = array7[0]["Score"].ToString();
				}
				DataRow[] array8 = dataTable.Select("SubjectName like '%" + this._SubjectName[4] + "%'");
				if (array8.Length > 0)
				{
					this.txtLS.Text = array8[0]["Score"].ToString();
				}
				DataRow[] array9 = dataTable.Select("SubjectName like '%" + this._SubjectName[5] + "%'");
				if (array9.Length > 0)
				{
					this.txtDL.Text = array9[0]["Score"].ToString();
				}
			}
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00012A98 File Offset: 0x00010C98
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (!this.bll_Students.Exists(this.txtIDCard.Text.Trim()))
			{
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", string.Concat(new string[]
				{
					"<script>layer.msg('不存在“",
					this.txtStudentName.Text,
					"”这个学生(",
					this.txtIDCard.Text.Trim(),
					")！');</script>"
				}));
			}
			else
			{
				this.model_Students = this.bll_Students.GetModel(this.txtIDCard.Text.Trim());
				int recordCount = this.bll_Score.GetRecordCount("StudentId='" + this.model_Students.Id + "'");
				if (recordCount <= 0 || !(this.ID == Guid.Empty))
				{
					this.UpdateScore(this.model_Students);
					if (this.ID != Guid.Empty || recordCount > 0)
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('更新成功！',{time: 1500}, function(){ColseWindow();}); </script>");
					}
					else
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('添加成功！',{time: 1500}, function(){ColseWindow();}); </script>");
					}
				}
			}
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00012C08 File Offset: 0x00010E08
		public void UpdateScore(ZBPK.Model.fb_students model_Students)
		{
			try
			{
				this.bll_Score.Delete(model_Students.Id);
				if (!string.IsNullOrEmpty(this.txtYW.Text.Trim()))
				{
					this.model_Score = new ZBPK.Model.pk_Score();
					this.model_Score.StudentId = model_Students.Id;
					this.model_Score.TermId = model_Students.TermId;
					this.model_Score.ColumnId = base.modelAreaUser.ColumnID;
					this.model_Score.ColumnPath = base.modelAreaUser.ColumnPath;
					this.model_Subject = this.bll_Subject.GetModelBySubjectName("语文", base.modelAreaUser.ColumnID);
					if (this.model_Subject != null)
					{
						this.model_Score.SubjectCode = this.model_Subject.SubjectCode;
						this.model_Score.Score = Convert.ToDecimal(this.txtYW.Text.Trim());
						this.bll_Score.Add(this.model_Score);
					}
				}
				if (!string.IsNullOrEmpty(this.txtSX.Text.Trim()))
				{
					this.model_Score = new ZBPK.Model.pk_Score();
					this.model_Score.StudentId = model_Students.Id;
					this.model_Score.TermId = model_Students.TermId;
					this.model_Score.ColumnId = base.modelAreaUser.ColumnID;
					this.model_Score.ColumnPath = base.modelAreaUser.ColumnPath;
					this.model_Subject = this.bll_Subject.GetModelBySubjectName("数学", base.modelAreaUser.ColumnID);
					if (this.model_Subject != null)
					{
						this.model_Score.SubjectCode = this.model_Subject.SubjectCode;
						this.model_Score.Score = Convert.ToDecimal(this.txtSX.Text.Trim());
						this.bll_Score.Add(this.model_Score);
					}
				}
				if (!string.IsNullOrEmpty(this.txtYY.Text.Trim()))
				{
					this.model_Score = new ZBPK.Model.pk_Score();
					this.model_Score.StudentId = model_Students.Id;
					this.model_Score.TermId = model_Students.TermId;
					this.model_Score.ColumnId = base.modelAreaUser.ColumnID;
					this.model_Score.ColumnPath = base.modelAreaUser.ColumnPath;
					this.model_Subject = this.bll_Subject.GetModelBySubjectName("英语", base.modelAreaUser.ColumnID);
					if (this.model_Subject != null)
					{
						this.model_Score.SubjectCode = this.model_Subject.SubjectCode;
						this.model_Score.Score = Convert.ToDecimal(this.txtYY.Text.Trim());
						this.bll_Score.Add(this.model_Score);
					}
				}
				if (!string.IsNullOrEmpty(this.txtWL.Text.Trim()))
				{
					this.model_Score = new ZBPK.Model.pk_Score();
					this.model_Score.StudentId = model_Students.Id;
					this.model_Score.TermId = model_Students.TermId;
					this.model_Score.ColumnId = base.modelAreaUser.ColumnID;
					this.model_Score.ColumnPath = base.modelAreaUser.ColumnPath;
					this.model_Subject = this.bll_Subject.GetModelBySubjectName(this._SubjectName[0], base.modelAreaUser.ColumnID);
					if (this.model_Subject != null)
					{
						this.model_Score.SubjectCode = this.model_Subject.SubjectCode;
						this.model_Score.Score = Convert.ToDecimal(this.txtWL.Text.Trim());
						this.bll_Score.Add(this.model_Score);
					}
				}
				if (!string.IsNullOrEmpty(this.txtHX.Text.Trim()))
				{
					this.model_Score = new ZBPK.Model.pk_Score();
					this.model_Score.StudentId = model_Students.Id;
					this.model_Score.TermId = model_Students.TermId;
					this.model_Score.ColumnId = base.modelAreaUser.ColumnID;
					this.model_Score.ColumnPath = base.modelAreaUser.ColumnPath;
					this.model_Subject = this.bll_Subject.GetModelBySubjectName(this._SubjectName[1], base.modelAreaUser.ColumnID);
					if (this.model_Subject != null)
					{
						this.model_Score.SubjectCode = this.model_Subject.SubjectCode;
						this.model_Score.Score = Convert.ToDecimal(this.txtHX.Text.Trim());
						this.bll_Score.Add(this.model_Score);
					}
				}
				if (!string.IsNullOrEmpty(this.txtSW.Text.Trim()))
				{
					this.model_Score = new ZBPK.Model.pk_Score();
					this.model_Score.StudentId = model_Students.Id;
					this.model_Score.TermId = model_Students.TermId;
					this.model_Score.ColumnId = base.modelAreaUser.ColumnID;
					this.model_Score.ColumnPath = base.modelAreaUser.ColumnPath;
					this.model_Subject = this.bll_Subject.GetModelBySubjectName(this._SubjectName[2], base.modelAreaUser.ColumnID);
					if (this.model_Subject != null)
					{
						this.model_Score.SubjectCode = this.model_Subject.SubjectCode;
						this.model_Score.Score = Convert.ToDecimal(this.txtSW.Text.Trim());
						this.bll_Score.Add(this.model_Score);
					}
				}
				if (!string.IsNullOrEmpty(this.txtZZ.Text.Trim()))
				{
					this.model_Score = new ZBPK.Model.pk_Score();
					this.model_Score.StudentId = model_Students.Id;
					this.model_Score.TermId = model_Students.TermId;
					this.model_Score.ColumnId = base.modelAreaUser.ColumnID;
					this.model_Score.ColumnPath = base.modelAreaUser.ColumnPath;
					this.model_Subject = this.bll_Subject.GetModelBySubjectName(this._SubjectName[3], base.modelAreaUser.ColumnID);
					if (this.model_Subject != null)
					{
						this.model_Score.SubjectCode = this.model_Subject.SubjectCode;
						this.model_Score.Score = Convert.ToDecimal(this.txtZZ.Text.Trim());
						this.bll_Score.Add(this.model_Score);
					}
				}
				if (!string.IsNullOrEmpty(this.txtLS.Text.Trim()))
				{
					this.model_Score = new ZBPK.Model.pk_Score();
					this.model_Score.StudentId = model_Students.Id;
					this.model_Score.TermId = model_Students.TermId;
					this.model_Score.ColumnId = base.modelAreaUser.ColumnID;
					this.model_Score.ColumnPath = base.modelAreaUser.ColumnPath;
					this.model_Subject = this.bll_Subject.GetModelBySubjectName(this._SubjectName[4], base.modelAreaUser.ColumnID);
					if (this.model_Subject != null)
					{
						this.model_Score.SubjectCode = this.model_Subject.SubjectCode;
						this.model_Score.Score = Convert.ToDecimal(this.txtLS.Text.Trim());
						this.bll_Score.Add(this.model_Score);
					}
				}
				if (!string.IsNullOrEmpty(this.txtDL.Text.Trim()))
				{
					this.model_Score = new ZBPK.Model.pk_Score();
					this.model_Score.StudentId = model_Students.Id;
					this.model_Score.TermId = model_Students.TermId;
					this.model_Score.ColumnId = base.modelAreaUser.ColumnID;
					this.model_Score.ColumnPath = base.modelAreaUser.ColumnPath;
					this.model_Subject = this.bll_Subject.GetModelBySubjectName(this._SubjectName[5], base.modelAreaUser.ColumnID);
					if (this.model_Subject != null)
					{
						this.model_Score.SubjectCode = this.model_Subject.SubjectCode;
						this.model_Score.Score = Convert.ToDecimal(this.txtDL.Text.Trim());
						this.bll_Score.Add(this.model_Score);
					}
				}
			}
			catch (Exception)
			{
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('操作失败！');</script>");
			}
		}

		// Token: 0x0600009F RID: 159 RVA: 0x0001351C File Offset: 0x0001171C
		protected void btnUpdate_Click(object sender, EventArgs e)
		{
			this.model_Students = this.bll_Students.GetModel(this.txtIDCard.Text.Trim());
			this.UpdateScore(this.model_Students);
			base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('更新成功！',{time: 1500}, function(){ColseWindow();}); </script>");
		}

		// Token: 0x04000136 RID: 310
		private new Guid ID = Guid.Empty;

		// Token: 0x04000137 RID: 311
		private ZBPK.Model.pk_Score model_Score = new ZBPK.Model.pk_Score();

		// Token: 0x04000138 RID: 312
		private ZBPK.BLL.pk_Score bll_Score = new ZBPK.BLL.pk_Score();

		// Token: 0x04000139 RID: 313
		private YunEdu.Model.BM_Areas Model_BM_Areas = new YunEdu.Model.BM_Areas();

		// Token: 0x0400013A RID: 314
		private YunEdu.BLL.BM_Areas Bll_BM_Areas = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400013B RID: 315
		private ZBPK.Model.fb_students model_Students = new ZBPK.Model.fb_students();

		// Token: 0x0400013C RID: 316
		private ZBPK.BLL.fb_students bll_Students = new ZBPK.BLL.fb_students();

		// Token: 0x0400013D RID: 317
		private ZBPK.Model.pk_subjects model_Subject = new ZBPK.Model.pk_subjects();

		// Token: 0x0400013E RID: 318
		private ZBPK.BLL.pk_subjects bll_Subject = new ZBPK.BLL.pk_subjects();

		// Token: 0x0400013F RID: 319
		private string[] _SubjectName = new string[6];

		// Token: 0x04000140 RID: 320
		public Guid select_config_id = Guid.Empty;

		// Token: 0x04000141 RID: 321
		protected HtmlForm form1;

		// Token: 0x04000142 RID: 322
		protected TextBox txtStudentName;

		// Token: 0x04000143 RID: 323
		protected TextBox txtIDCard;

		// Token: 0x04000144 RID: 324
		protected TextBox txtYW;

		// Token: 0x04000145 RID: 325
		protected TextBox txtSX;

		// Token: 0x04000146 RID: 326
		protected TextBox txtYY;

		// Token: 0x04000147 RID: 327
		protected Label lblwl;

		// Token: 0x04000148 RID: 328
		protected TextBox txtWL;

		// Token: 0x04000149 RID: 329
		protected Label Label1;

		// Token: 0x0400014A RID: 330
		protected TextBox txtHX;

		// Token: 0x0400014B RID: 331
		protected Label Label2;

		// Token: 0x0400014C RID: 332
		protected TextBox txtSW;

		// Token: 0x0400014D RID: 333
		protected Label Label3;

		// Token: 0x0400014E RID: 334
		protected TextBox txtZZ;

		// Token: 0x0400014F RID: 335
		protected Label Label4;

		// Token: 0x04000150 RID: 336
		protected TextBox txtLS;

		// Token: 0x04000151 RID: 337
		protected Label Label5;

		// Token: 0x04000152 RID: 338
		protected TextBox txtDL;

		// Token: 0x04000153 RID: 339
		protected Button btnUpdate;

		// Token: 0x04000154 RID: 340
		protected Button btnSubmit;

		// Token: 0x04000155 RID: 341
		protected Button btnExit;
	}
}
