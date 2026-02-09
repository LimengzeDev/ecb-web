using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000187 RID: 391
	public class JC_StudentHonors : AdminCommonJC
	{
		// Token: 0x06000B14 RID: 2836 RVA: 0x000EEA8C File Offset: 0x000ECC8C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["ID"] != null)
			{
				this.id = base.Request.QueryString["ID"].ToString();
			}
			else
			{
				MessageBox.ShowAndRedirect(this, "信息有误!", "JC_StudentHonors_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
			}
			if (!base.IsPostBack)
			{
				try
				{
					this.Show();
				}
				catch (Exception)
				{
					MessageBox.Show(this, "信息初始化失败!");
				}
			}
		}

		// Token: 0x06000B15 RID: 2837 RVA: 0x000EEB2C File Offset: 0x000ECD2C
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000B16 RID: 2838 RVA: 0x000EEB38 File Offset: 0x000ECD38
		private void Show()
		{
			this.modelStudentHonors = new YunEdu.BLL.JC_StudentHonors().GetModel(new Guid(this.id));
			if (this.modelStudentHonors != null)
			{
				this.modelClassInfos = new YunEdu.BLL.JC_ClassInfos().GetModel(this.modelStudentHonors.ClassID);
				if (this.modelClassInfos != null)
				{
					this.lblClass.Text = this.modelClassInfos.ClassName;
				}
				this.lblHonors.Text = this.modelStudentHonors.AwardsName;
				this.lblToUnit.Text = this.modelStudentHonors.ToAwardsUnit;
				this.lblGrade.Text = new YunEdu.BLL.JC_GradeInfos().GetModel(this.modelStudentHonors.GradeID).GradeName;
				this.lblStudent.Text = new YunEdu.BLL.JC_StudentInfos().GetModel(this.modelStudentHonors.UserID).StudentName;
				this.lblStuCode.Text = this.modelStudentHonors.StudentCode;
				this.lblAwardsDate.Text = this.modelStudentHonors.AwardsDate.ToString();
				this.lblAwardsDesc.Text = this.modelStudentHonors.AwardsDesc;
				Guid tutor = this.modelStudentHonors.Tutor;
				if (this.modelStudentHonors.Tutor != Guid.Empty)
				{
					YunEdu.Model.UserInfos modelByUserId = this.bllUserInfos.GetModelByUserId(this.modelStudentHonors.Tutor);
					if (modelByUserId != null)
					{
						this.txtTName.Text = modelByUserId.TName;
					}
				}
				DataTable dataTable = new YunEdu.BLL.Site_DictType().GetList("DictTypeNo='XSHJLB' or DictTypeNo='JB' or DictTypeNo='JLDJ'").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					dataTable.DefaultView.RowFilter = "DictTypeNo='XSHJLB'";
					if (dataTable.DefaultView.Count > 0)
					{
						this.lblType.Text = this.dllDic.GetModelList(string.Format("DictTypeId=" + dataTable.DefaultView.ToTable().Rows[0]["DictTypeId"] + " and DictValue='{0}'", this.modelStudentHonors.TypeCode))[0].DictText;
					}
					dataTable.DefaultView.RowFilter = "DictTypeNo='JB'";
					if (dataTable.DefaultView.Count > 0)
					{
						this.lblLevel.Text = this.dllDic.GetModelList(string.Format("DictTypeId=" + dataTable.DefaultView.ToTable().Rows[0]["DictTypeId"] + " and DictValue='{0}'", this.modelStudentHonors.LeveCode))[0].DictText;
					}
					dataTable.DefaultView.RowFilter = "DictTypeNo='JLDJ'";
					if (dataTable.DefaultView.Count > 0)
					{
						this.lblRank.Text = this.dllDic.GetModelList(string.Format("DictTypeId=" + dataTable.DefaultView.ToTable().Rows[0]["DictTypeId"] + " and DictValue='{0}'", this.modelStudentHonors.RankCode))[0].DictText;
					}
				}
				string[] array = this.bllAreas.GetModel(int.Parse(this.modelStudentHonors.ColumnID.ToString())).ColumnPath.Split(new string[]
				{
					"|"
				}, StringSplitOptions.RemoveEmptyEntries);
				this.lblSchool.Text = string.Concat(new string[]
				{
					this.bllAreas.GetModel(int.Parse(array[1])).AreaName,
					" ",
					this.bllAreas.GetModel(int.Parse(array[2])).AreaName,
					" ",
					this.bllAreas.GetModel(int.Parse(array[3])).AreaName
				});
				DataTable dataTable2 = this.bllAttachment.GetList(string.Format("HonorCode='{0}'", this.modelStudentHonors.ID)).Tables[0];
				StringBuilder stringBuilder = new StringBuilder();
				if (dataTable2.Rows.Count != 0)
				{
					foreach (object obj in dataTable2.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						stringBuilder.Append("    <li class=\"myli\" id=\"" + dataRow["FilePath"] + "\">");
						stringBuilder.Append(string.Concat(new object[]
						{
							"    <a href=\"",
							dataRow["FilePath"],
							"\" target=\"_blank\"><img style=\"border:3px solid rgba(221, 221, 221, 1);\" src=\"",
							dataRow["FilePath"],
							"\" class=\"myimg\"/></a>"
						}));
						stringBuilder.Append("    </li>");
					}
				}
				this.pics.InnerHtml = stringBuilder.ToString();
				if (!string.IsNullOrEmpty(this.modelClassInfos.TeacherNo) && base.UserName == this.modelClassInfos.TeacherNo && !this.modelStudentHonors.IsPassTeacher)
				{
					this.btnSubmit.Visible = true;
					return;
				}
				if (base.RoleLevel.Contains(4.ToString()) && this.modelStudentHonors.IsPassTeacher && !this.modelStudentHonors.IsPassSchool)
				{
					this.btnSubmit.Visible = true;
				}
			}
		}

		// Token: 0x06000B17 RID: 2839 RVA: 0x000EF0D8 File Offset: 0x000ED2D8
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			this.modelStudentHonors = new YunEdu.BLL.JC_StudentHonors().GetModel(new Guid(this.id));
			if (this.modelStudentHonors != null)
			{
				this.modelClassInfos = new YunEdu.BLL.JC_ClassInfos().GetModel(this.modelStudentHonors.ClassID);
				if (!string.IsNullOrEmpty(this.modelClassInfos.TeacherNo) && base.UserName == this.modelClassInfos.TeacherNo && !this.modelStudentHonors.IsPassTeacher)
				{
					this.modelStudentHonors.IsPassTeacher = true;
					this.modelStudentHonors.TeacherPassBy = new Guid(base.UserId);
					this.modelStudentHonors.TeacherPassTime = new DateTime?(DateTime.Now);
				}
				else if (base.RoleLevel.Contains(4.ToString()) && this.modelStudentHonors.IsPassTeacher && !this.modelStudentHonors.IsPassSchool)
				{
					this.modelStudentHonors.IsPassSchool = true;
					this.modelStudentHonors.SchoolPassBy = new Guid(base.UserId);
					this.modelStudentHonors.SchoolPassTime = new DateTime?(DateTime.Now);
				}
				bool flag = this.bllHonors.Update(this.modelStudentHonors);
				if (flag)
				{
					MessageBox.ShowAndRedirect(this, "审核通过!", "JC_StudentHonors_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
					return;
				}
			}
			else
			{
				MessageBox.Show(this, "审核信息错误,审核失败!");
			}
		}

		// Token: 0x040016E7 RID: 5863
		private string id = string.Empty;

		// Token: 0x040016E8 RID: 5864
		private YunEdu.BLL.BM_Areas bllAreas = new YunEdu.BLL.BM_Areas();

		// Token: 0x040016E9 RID: 5865
		private YunEdu.BLL.Site_Dictionary dllDic = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x040016EA RID: 5866
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x040016EB RID: 5867
		private YunEdu.Model.JC_StudentHonors modelStudentHonors = new YunEdu.Model.JC_StudentHonors();

		// Token: 0x040016EC RID: 5868
		private YunEdu.BLL.JC_AwardsAttachment bllAttachment = new YunEdu.BLL.JC_AwardsAttachment();

		// Token: 0x040016ED RID: 5869
		private YunEdu.BLL.JC_StudentHonors bllHonors = new YunEdu.BLL.JC_StudentHonors();

		// Token: 0x040016EE RID: 5870
		private YunEdu.Model.JC_ClassInfos modelClassInfos = new YunEdu.Model.JC_ClassInfos();

		// Token: 0x040016EF RID: 5871
		protected HtmlForm form1;

		// Token: 0x040016F0 RID: 5872
		protected Label lblHonors;

		// Token: 0x040016F1 RID: 5873
		protected Label lblSchool;

		// Token: 0x040016F2 RID: 5874
		protected Label lblGrade;

		// Token: 0x040016F3 RID: 5875
		protected Label lblClass;

		// Token: 0x040016F4 RID: 5876
		protected Label lblStudent;

		// Token: 0x040016F5 RID: 5877
		protected Label lblStuCode;

		// Token: 0x040016F6 RID: 5878
		protected Label lblType;

		// Token: 0x040016F7 RID: 5879
		protected Label lblLevel;

		// Token: 0x040016F8 RID: 5880
		protected Label lblRank;

		// Token: 0x040016F9 RID: 5881
		protected Label lblToUnit;

		// Token: 0x040016FA RID: 5882
		protected Label txtTName;

		// Token: 0x040016FB RID: 5883
		protected Label lblAwardsDate;

		// Token: 0x040016FC RID: 5884
		protected HtmlGenericControl pics;

		// Token: 0x040016FD RID: 5885
		protected Label lblAwardsDesc;

		// Token: 0x040016FE RID: 5886
		protected Button btnSubmit;
	}
}
