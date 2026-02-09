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

namespace XSDA.Web.xsda.activities
{
	// Token: 0x02000002 RID: 2
	public class activities_edit : AdminCommonJC
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["id"] != null)
			{
				this.id = base.Request.QueryString["id"];
			}
			if (!base.IsPostBack)
			{
				if (!base.RoleLevel.Contains(6.ToString()) && !base.RoleLevel.Contains(4.ToString()))
				{
					throw new Exception("你没有权限进行编辑");
				}
				this.BindGradeInfos(base.modelAreaUser.ColumnID.ToString(), "");
				if (!string.IsNullOrEmpty(this.id))
				{
					this.Show(this.id);
				}
			}
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002108 File Offset: 0x00000308
		public void Bind()
		{
			if (base.RoleLevel.Contains(7.ToString()))
			{
				this.hidClassId.Value = new YunEdu.BLL.JC_StudentInfos().GetModel(new Guid(base.UserId)).ClassID.ToString();
			}
			else if (base.RoleLevel.Contains(8.ToString()))
			{
				if (base.StudentId != Guid.Empty)
				{
					YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel(base.StudentId);
					if (model != null)
					{
						this.hidClassId.Value = model.ClassID.ToString();
					}
				}
			}
			else
			{
				if (base.modelAreaUser.ColumnDepth <= 3 || base.RoleLevel.Contains(7.ToString()) || base.RoleLevel.Contains(8.ToString()))
				{
					throw new Exception("您没有所属学校 , 只有校级用户可操作");
				}
				this.pnlClass.Visible = true;
				DataTable dt;
				if (base.RoleLevel.Contains(6.ToString()) && !base.RoleLevel.Contains(4.ToString()))
				{
					dt = new YunEdu.BLL.JC_Subjects().GetTeachGrade(base.modelAreaUser.ColumnID, base.UserName).Tables[0];
				}
				else
				{
					dt = new YunEdu.BLL.JC_GradeInfos().GetGradeBySchoolYear(base.modelAreaUser.ColumnID.ToString(), base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear).Tables[0];
				}
				GetRecordByPageOrder.BindDropDownList(this.ddlGrade, dt, "", "GradeName", "ID", "请选择年级", "");
			}
			string columnPath = base.modelAreaUser.ColumnPath;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000022FC File Offset: 0x000004FC
		private void BindGradeInfos(string schoolId, string selectedValue = "")
		{
			YunEdu.BLL.JC_GradeInfos jc_GradeInfos = new YunEdu.BLL.JC_GradeInfos();
			DataSet dataSet = new DataSet();
			if (base.RoleLevel.Contains(4.ToString()) || base.RoleLevel.Contains(3.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(1.ToString()))
			{
				dataSet = jc_GradeInfos.GetGradeBySchoolId(schoolId);
			}
			else if (base.RoleLevel.Contains(6.ToString()))
			{
				dataSet = new YunEdu.BLL.JC_Subjects().GetGradeByTeacher(int.Parse(schoolId), base.UserName);
			}
			else if (base.RoleLevel.Contains(8.ToString()))
			{
				string text = base.UserName;
				text = text.Substring(0, text.Length - 1);
				YunEdu.Model.JC_StudentInfos modelByUserName = new YunEdu.BLL.JC_StudentInfos().GetModelByUserName(text);
				if (modelByUserName != null)
				{
					selectedValue = modelByUserName.GradeID.ToString();
					dataSet = jc_GradeInfos.GetList("ID='" + modelByUserName.GradeID.ToString() + "'");
				}
			}
			else if (base.RoleLevel.Contains(7.ToString()))
			{
				YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel(new Guid(base.UserId));
				if (model != null)
				{
					selectedValue = model.GradeID.ToString();
					dataSet = jc_GradeInfos.GetList("ID='" + model.GradeID.ToString() + "'");
				}
			}
			else
			{
				dataSet = jc_GradeInfos.GetGradeBySchoolYear(schoolId, base.ModelTermInfos(schoolId).SchoolYear);
			}
			if (dataSet != null && dataSet.Tables.Count > 0)
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlGrade, dataSet.Tables[0], "", "GradeName", "ID", "请选择", "");
				if (!string.IsNullOrEmpty(selectedValue))
				{
					this.ddlGrade.SelectedValue = selectedValue;
					this.hidGradeId.Value = selectedValue;
					this.BindClassInfos(new Guid(selectedValue), this.hidClassId.Value);
				}
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x0000253C File Offset: 0x0000073C
		private void BindClassInfos(Guid gradeId, string selectedValue = "")
		{
			YunEdu.BLL.JC_ClassInfos jc_ClassInfos = new YunEdu.BLL.JC_ClassInfos();
			DataSet dataSet = new DataSet();
			if (base.RoleLevel.Contains(4.ToString()) || base.RoleLevel.Contains(3.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(1.ToString()))
			{
				dataSet = jc_ClassInfos.GetList(0, string.Format("GradeId='{0}'", gradeId.ToString()), "OrderId");
			}
			else if (base.RoleLevel.Contains(6.ToString()))
			{
				dataSet = new YunEdu.BLL.JC_Subjects().GetTeachClass(base.modelAreaUser.ColumnID, base.UserName, gradeId.ToString());
			}
			else if (base.RoleLevel.Contains(8.ToString()))
			{
				string text = base.UserName;
				text = text.Substring(0, text.Length - 1);
				YunEdu.Model.JC_StudentInfos modelByUserName = new YunEdu.BLL.JC_StudentInfos().GetModelByUserName(text);
				if (modelByUserName != null)
				{
					dataSet = jc_ClassInfos.GetList("ID='" + modelByUserName.ClassID + "'", "*", "OrderId");
				}
			}
			else if (base.RoleLevel.Contains(7.ToString()))
			{
				YunEdu.Model.JC_StudentInfos modelByUserName2 = new YunEdu.BLL.JC_StudentInfos().GetModelByUserName(base.UserName);
				if (modelByUserName2 != null)
				{
					dataSet = jc_ClassInfos.GetList("ID='" + modelByUserName2.ClassID + "'", "*", "OrderId");
				}
			}
			else
			{
				dataSet = jc_ClassInfos.GetList(0, string.Format("GradeId='{0}'", gradeId.ToString()), "OrderId");
			}
			if (dataSet != null && dataSet.Tables.Count > 0)
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlClass, dataSet.Tables[0], "", "ClassName", "ID", "请选择", "");
				if (!string.IsNullOrEmpty(selectedValue))
				{
					this.ddlClass.SelectedValue = selectedValue;
				}
			}
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002760 File Offset: 0x00000960
		public void Show(string id)
		{
			this.model_feat = this.bll_feat.GetModel(new Guid(id));
			if (this.model_feat != null)
			{
				this.txtName.Text = this.model_feat.Name.ToString();
				this.txtDesc.Text = this.model_feat.Description.ToString();
				this.hidGradeId.Value = this.model_feat.GradeId.ToString();
				this.ddlGrade.SelectedValue = this.model_feat.GradeId.ToString();
				this.BindClassInfos(this.model_feat.GradeId, this.model_feat.ClassId.ToString());
				this.hidClassId.Value = this.model_feat.ClassId.ToString();
				this.ddlGrade.Enabled = (this.ddlClass.Enabled = false);
				StringBuilder stringBuilder = new StringBuilder("[");
				DataTable dataTable = this.bll_grow.GetList("RelationId='" + this.model_feat.ID + "'", "FileName,FilePath").Tables[0];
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
			}
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000029B8 File Offset: 0x00000BB8
		protected void btnSave_Click(object sender, EventArgs e)
		{
			Guid relationId = Guid.NewGuid();
			YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
			bool flag;
			if (!string.IsNullOrEmpty(this.id))
			{
				this.model_feat = this.bll_feat.GetModel(new Guid(this.id));
				this.model_feat.Name = this.txtName.Text;
				this.model_feat.Description = this.txtDesc.Text.ToString();
				flag = this.bll_feat.Update(this.model_feat);
				relationId = this.model_feat.ID;
			}
			else
			{
				this.model_feat.ID = relationId;
				this.model_feat.SchoolColumnId = new int?(base.modelAreaUser.ColumnID);
				this.model_feat.SchoolColumnPath = base.modelAreaUser.ColumnPath;
				this.model_feat.TermId = jc_TermInfos.ID;
				this.model_feat.SchoolYear = jc_TermInfos.SchoolYear;
				this.model_feat.CreatorUserId = new Guid(base.UserId);
				this.model_feat.CreateTime = new DateTime?(DateTime.Now);
				this.model_feat.CreatorName = this.bll_user.GetCName(new Guid(base.UserId));
				this.model_feat.ClassId = new Guid(this.hidClassId.Value.ToString());
				this.model_feat.GradeId = new Guid(this.hidGradeId.Value.ToString());
				this.model_feat.Name = this.txtName.Text;
				this.model_feat.Description = this.txtDesc.Text.ToString();
				flag = this.bll_feat.Add(this.model_feat);
			}
			if (flag)
			{
				XSDA.Model.ecb_Active_School ecb_Active_School = new XSDA.Model.ecb_Active_School();
				ecb_Active_School.ColumnId = this.model_feat.SchoolColumnId;
				ecb_Active_School.ColumnPath = this.model_feat.SchoolColumnPath;
				ecb_Active_School.ScoreType = new int?(1);
				ecb_Active_School.Score = new decimal?(1m);
				ecb_Active_School.ContinueDays = new int?(0);
				ecb_Active_School.RecordDate = new DateTime?(DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd")));
				XSDA.BLL.ecb_Active_School ecb_Active_School2 = new XSDA.BLL.ecb_Active_School();
				ecb_Active_School2.addActiveScore(ecb_Active_School);
				XSDA.Model.ecb_Active_Class ecb_Active_Class = new XSDA.Model.ecb_Active_Class();
				ecb_Active_Class.ClassId = this.model_feat.ClassId;
				ecb_Active_Class.ColumnId = this.model_feat.SchoolColumnId.Value;
				ecb_Active_Class.ColumnPath = this.model_feat.SchoolColumnPath;
				ecb_Active_Class.ScoreType = new int?(1);
				ecb_Active_Class.Score = new decimal?(1m);
				ecb_Active_Class.ContinueDays = new int?(0);
				ecb_Active_Class.RecordDate = new DateTime?(DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd")));
				new XSDA.BLL.ecb_Active_Class().addActiveScore(ecb_Active_Class);
				this.bll_grow.DeleteByRelationId(relationId);
				this.model_grow.RelationId = relationId;
				this.model_grow.SchoolColumnId = new int?(base.modelAreaUser.ColumnID);
				this.model_grow.SchoolColumnPath = base.modelAreaUser.ColumnPath;
				this.model_grow.SchoolYear = jc_TermInfos.SchoolYear;
				this.model_grow.UploadTime = new DateTime?(DateTime.Now);
				this.model_grow.CreatorUserId = new Guid(base.UserId);
				this.model_grow.CreatorName = this.bll_user.GetCName(this.model_grow.CreatorUserId);
				if (!string.IsNullOrEmpty(this.hidUploadFile.Value.ToString()))
				{
					List<File> list = new JavaScriptSerializer().Deserialize<List<File>>(this.hidUploadFile.Value);
					foreach (File file in list)
					{
						this.model_grow.FileName = file.Name;
						this.model_grow.FileType = new int?(1);
						this.model_grow.FilePath = file.Path;
						this.bll_grow.Add(this.model_grow);
					}
				}
			}
			base.ClientScript.RegisterClientScriptBlock(base.GetType(), "1", "<script>alert('保存成功！');CloseBox(1);</script>");
		}

		// Token: 0x04000001 RID: 1
		private YunEdu.BLL.BM_Areas bllBm_Areas = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000002 RID: 2
		private YunEdu.Model.BM_Areas modelBm_Areas = new YunEdu.Model.BM_Areas();

		// Token: 0x04000003 RID: 3
		private XSDA.BLL.DA_XS_FeaturedActivities bll_feat = new XSDA.BLL.DA_XS_FeaturedActivities();

		// Token: 0x04000004 RID: 4
		private XSDA.BLL.DA_XS_GrowAttachment bll_grow = new XSDA.BLL.DA_XS_GrowAttachment();

		// Token: 0x04000005 RID: 5
		private XSDA.Model.DA_XS_FeaturedActivities model_feat = new XSDA.Model.DA_XS_FeaturedActivities();

		// Token: 0x04000006 RID: 6
		private XSDA.Model.DA_XS_GrowAttachment model_grow = new XSDA.Model.DA_XS_GrowAttachment();

		// Token: 0x04000007 RID: 7
		private string id = string.Empty;

		// Token: 0x04000008 RID: 8
		private YunEdu.BLL.aspnet_Users bll_user = new YunEdu.BLL.aspnet_Users();

		// Token: 0x04000009 RID: 9
		protected HtmlForm form1;

		// Token: 0x0400000A RID: 10
		protected HtmlTableRow pnlClass;

		// Token: 0x0400000B RID: 11
		protected DropDownList ddlGrade;

		// Token: 0x0400000C RID: 12
		protected DropDownList ddlClass;

		// Token: 0x0400000D RID: 13
		protected HiddenField hidClassId;

		// Token: 0x0400000E RID: 14
		protected HiddenField hidGradeId;

		// Token: 0x0400000F RID: 15
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04000010 RID: 16
		protected TextBox txtName;

		// Token: 0x04000011 RID: 17
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x04000012 RID: 18
		protected HiddenField hidUploadFile;

		// Token: 0x04000013 RID: 19
		protected TextBox txtDesc;

		// Token: 0x04000014 RID: 20
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x04000015 RID: 21
		protected Button btnSave;
	}
}
