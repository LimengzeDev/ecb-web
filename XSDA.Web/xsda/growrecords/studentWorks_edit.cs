using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XSDA.BLL;
using XSDA.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace XSDA.Web.xsda.growrecords
{
	// Token: 0x0200002D RID: 45
	public class studentWorks_edit : AdminCommonJC
	{
		// Token: 0x0600012E RID: 302 RVA: 0x000133BC File Offset: 0x000115BC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				if (base.Request.QueryString["id"] != null)
				{
					this.isAdd = "0";
					this.id = base.Request.QueryString["id"].ToString();
					this._modelStudentWork = this._bllStudentWork.GetModel(new Guid(this.id));
					if (this._modelStudentWork.TeacherCheck)
					{
						throw new Exception("已审核作品无法修改");
					}
					this.Bind(this.id);
				}
				if (base.RoleLevel.Contains(8.ToString()))
				{
					YunEdu.Model.JC_FamilyInfos modelByUserId = new YunEdu.BLL.JC_FamilyInfos().GetModelByUserId(base.UserId);
					if (modelByUserId != null)
					{
						DataTable dataTable = new YunEdu.BLL.JC_StudentInfos().GetList(string.Concat(new object[]
						{
							"ID IN (SELECT StudentId FROM dbo.JC_StudentFamily WHERE  FamilyId='",
							modelByUserId.ID,
							"') and ColumnId=",
							base.modelAreaUser.ColumnID,
							" ORDER BY StudentName"
						})).Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							this.ddlChilden.Style.Add("display", "inline-block");
							foreach (object obj in dataTable.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								this.ddlChilden.Items.Add(new ListItem(dataRow["StudentName"].ToString(), dataRow["ID"].ToString()));
							}
						}
					}
					this.trChilden.Style.Add("display", "table-row;");
				}
			}
		}

		// Token: 0x0600012F RID: 303 RVA: 0x000135B0 File Offset: 0x000117B0
		protected void Bind(string id)
		{
			this._modelStudentWork = this._bllStudentWork.GetModel(new Guid(id));
			this.txtIName.Text = this._modelStudentWork.WorkName;
			this.txtDSScript.Text = this._modelStudentWork.Description;
			StringBuilder stringBuilder = new StringBuilder("[");
			DataTable dataTable = this._bllGrow.GetList("RelationId='" + id + "'", "FileName,FilePath").Tables[0];
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				stringBuilder.Append(string.Concat(new object[]
				{
					"{\"Name\":\"",
					dataRow["FileName"],
					"\",\"Path\":\"",
					dataRow["FilePath"],
					"\"},"
				}));
			}
			if (dataTable.Rows.Count > 0)
			{
				stringBuilder.Remove(stringBuilder.ToString().LastIndexOf(","), 1);
			}
			stringBuilder.Append("]");
			base.ClientScript.RegisterStartupScript(base.GetType(), "uploadFile_List", "<script>$.uploadFile_List=JSON.parse('" + stringBuilder.ToString() + "');</script>");
			this.hidID.Value = id;
			if (base.RoleLevel.Contains(8.ToString()))
			{
				this.ddlChilden.SelectedValue = this._modelStudentWork.StudentId.ToString();
			}
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00013774 File Offset: 0x00011974
		protected void btnSave_Click(object sender, EventArgs e)
		{
			this.id = this.hidID.Value.ToString();
			YunEdu.BLL.JC_StudentInfos jc_StudentInfos = new YunEdu.BLL.JC_StudentInfos();
			Guid guid = new Guid(base.UserId);
			YunEdu.Model.JC_StudentInfos model = jc_StudentInfos.GetModel(guid);
			if (base.RoleLevel.Contains(8.ToString()) && !string.IsNullOrEmpty(this.ddlChilden.SelectedValue))
			{
				model = jc_StudentInfos.GetModel(new Guid(this.ddlChilden.SelectedValue));
			}
			if (model != null)
			{
				this._modelStudentWork.StudentName = model.StudentName;
				this._modelStudentWork.GradeId = model.GradeID;
				this._modelStudentWork.ClassId = model.ClassID;
				this._modelStudentWork.StudentId = model.ID;
				bool flag;
				Guid relationId;
				if (!string.IsNullOrEmpty(this.id))
				{
					this._modelStudentWork = this._bllStudentWork.GetModel(new Guid(this.id));
					this._modelStudentWork.WorkName = this.txtIName.Text.ToString();
					this._modelStudentWork.Description = this.txtDSScript.Text.ToString();
					this._modelStudentWork.IsShowInClass = false;
					this._modelStudentWork.IsShowInSchool = false;
					flag = this._bllStudentWork.Update(this._modelStudentWork);
					relationId = this._modelStudentWork.ID;
				}
				else
				{
					relationId = Guid.NewGuid();
					if (this._bllGrow.GetRecordCount(" RelationId IN (SELECT ID FROM DA_XS_StudentWorks WHERE StudentId='" + model.ID + "' and CreateTime >=DATEADD(MM,DATEDIFF(MM,0,GETDATE()),0) and DA_XS_StudentWorks.CreateTime<=dateadd(ms,-3,DATEADD(mm, DATEDIFF(m,0,getdate())+1, 0)))") >= 5)
					{
						MessageBox.Show(this, "每个学生每月只能上传五次图片");
						return;
					}
					this._modelStudentWork.ID = relationId;
					this._modelStudentWork.SchoolColumnId = new int?(base.modelAreaUser.ColumnID);
					this._modelStudentWork.SchoolColumnPath = base.modelAreaUser.ColumnPath;
					this._modelStudentWork.SchoolYear = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear;
					this._modelStudentWork.TermId = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID;
					this._modelStudentWork.WorkName = this.txtIName.Text.ToString();
					this._modelStudentWork.Description = this.txtDSScript.Text.ToString();
					this._modelStudentWork.WorkName = this.txtIName.Text.ToString();
					this._modelStudentWork.Description = this.txtDSScript.Text.ToString();
					this._modelStudentWork.AgreeCount = new int?(0);
					this._modelStudentWork.DisagreeCount = new int?(0);
					this._modelStudentWork.CreateTime = new DateTime?(DateTime.Now);
					this._modelStudentWork.IsShowInClass = true;
					this._modelStudentWork.IsShowInSchool = false;
					flag = this._bllStudentWork.Add(this._modelStudentWork);
					new XSDA.BLL.DA_Catalog().ModifyCatalog(this._modelStudentWork.StudentId);
				}
				if (flag)
				{
					XSDA.Model.ecb_Active_School ecb_Active_School = new XSDA.Model.ecb_Active_School();
					ecb_Active_School.ColumnId = this._modelStudentWork.SchoolColumnId;
					ecb_Active_School.ColumnPath = this._modelStudentWork.SchoolColumnPath;
					ecb_Active_School.ScoreType = new int?(3);
					ecb_Active_School.Score = new decimal?(1m);
					ecb_Active_School.ContinueDays = new int?(0);
					ecb_Active_School.RecordDate = new DateTime?(DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd")));
					XSDA.BLL.ecb_Active_School ecb_Active_School2 = new XSDA.BLL.ecb_Active_School();
					ecb_Active_School2.addActiveScore(ecb_Active_School);
					XSDA.Model.ecb_Active_Class ecb_Active_Class = new XSDA.Model.ecb_Active_Class();
					ecb_Active_Class.ClassId = this._modelStudentWork.ClassId;
					ecb_Active_Class.ColumnId = this._modelStudentWork.SchoolColumnId.Value;
					ecb_Active_Class.ColumnPath = this._modelStudentWork.SchoolColumnPath;
					ecb_Active_Class.ScoreType = new int?(3);
					ecb_Active_Class.Score = new decimal?(1m);
					ecb_Active_Class.ContinueDays = new int?(0);
					ecb_Active_Class.RecordDate = new DateTime?(DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd")));
					new XSDA.BLL.ecb_Active_Class().addActiveScore(ecb_Active_Class);
					this._bllGrow.DeleteByRelationId(relationId);
					this._modelGrow.RelationId = relationId;
					this._modelGrow.SchoolColumnId = new int?(base.modelAreaUser.ColumnID);
					this._modelGrow.SchoolColumnPath = base.modelAreaUser.ColumnPath;
					this._modelGrow.UploadTime = new DateTime?(DateTime.Now);
					this._modelGrow.CreatorName = this._bllUser.GetCName(this._modelGrow.CreatorUserId);
					List<File> list = new JavaScriptSerializer().Deserialize<List<File>>(this.hidUploadFile.Value);
					if (list.Count > 1)
					{
						MessageBox.Show(this, "一次只能上传一个附件");
					}
					else
					{
						foreach (File file in list)
						{
							this._modelGrow.FileName = file.Name;
							this._modelGrow.FileType = new int?(1);
							this._modelGrow.FilePath = file.Path;
							this._bllGrow.Add(this._modelGrow);
						}
					}
				}
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "1", "<script>alert('保存成功！');CloseBox(1);</script>");
				return;
			}
			throw new Exception("您没有学生信息，只有学生可以操作");
		}

		// Token: 0x04000253 RID: 595
		private XSDA.BLL.DA_XS_StudentWorks _bllStudentWork = new XSDA.BLL.DA_XS_StudentWorks();

		// Token: 0x04000254 RID: 596
		private XSDA.Model.DA_XS_StudentWorks _modelStudentWork = new XSDA.Model.DA_XS_StudentWorks();

		// Token: 0x04000255 RID: 597
		private XSDA.BLL.DA_XS_GrowAttachment _bllGrow = new XSDA.BLL.DA_XS_GrowAttachment();

		// Token: 0x04000256 RID: 598
		private XSDA.Model.DA_XS_GrowAttachment _modelGrow = new XSDA.Model.DA_XS_GrowAttachment();

		// Token: 0x04000257 RID: 599
		private YunEdu.BLL.BM_Areas _bllBM = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000258 RID: 600
		private YunEdu.Model.BM_Areas _modelBM = new YunEdu.Model.BM_Areas();

		// Token: 0x04000259 RID: 601
		private YunEdu.BLL.aspnet_Users _bllUser = new YunEdu.BLL.aspnet_Users();

		// Token: 0x0400025A RID: 602
		private string id = string.Empty;

		// Token: 0x0400025B RID: 603
		public string isAdd = "1";

		// Token: 0x0400025C RID: 604
		protected HtmlForm form1;

		// Token: 0x0400025D RID: 605
		protected HtmlTableRow trChilden;

		// Token: 0x0400025E RID: 606
		protected DropDownList ddlChilden;

		// Token: 0x0400025F RID: 607
		protected TextBox txtIName;

		// Token: 0x04000260 RID: 608
		protected Label lblINameMessage;

		// Token: 0x04000261 RID: 609
		protected HiddenField hidUploadFile;

		// Token: 0x04000262 RID: 610
		protected Label lblMsg;

		// Token: 0x04000263 RID: 611
		protected TextBox txtDSScript;

		// Token: 0x04000264 RID: 612
		protected Label lblDSScripteMessage;

		// Token: 0x04000265 RID: 613
		protected Button btnSave;

		// Token: 0x04000266 RID: 614
		protected HiddenField hidFilePath;

		// Token: 0x04000267 RID: 615
		protected HiddenField hidFileName;

		// Token: 0x04000268 RID: 616
		protected HiddenField hidID;
	}
}
