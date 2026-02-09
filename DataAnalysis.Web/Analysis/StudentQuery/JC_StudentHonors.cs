using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace DataAnalysis.Web.Analysis.StudentQuery
{
	// Token: 0x02000015 RID: 21
	public class JC_StudentHonors : AdminCommonJC
	{
		// Token: 0x06000079 RID: 121 RVA: 0x0000C488 File Offset: 0x0000A688
		protected void Page_Load(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(base.Request.QueryString["purl"]))
			{
				this.id = base.UserId;
			}
			if (base.Request.QueryString["ID"] != null)
			{
				this.id = base.Request.QueryString["ID"].ToString();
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

		// Token: 0x0600007A RID: 122 RVA: 0x0000C53C File Offset: 0x0000A73C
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
			}
		}

		// Token: 0x040000C3 RID: 195
		public string id = string.Empty;

		// Token: 0x040000C4 RID: 196
		private YunEdu.BLL.BM_Areas bllAreas = new YunEdu.BLL.BM_Areas();

		// Token: 0x040000C5 RID: 197
		private YunEdu.BLL.Site_Dictionary dllDic = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x040000C6 RID: 198
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x040000C7 RID: 199
		private YunEdu.Model.JC_StudentHonors modelStudentHonors = new YunEdu.Model.JC_StudentHonors();

		// Token: 0x040000C8 RID: 200
		private YunEdu.BLL.JC_AwardsAttachment bllAttachment = new YunEdu.BLL.JC_AwardsAttachment();

		// Token: 0x040000C9 RID: 201
		private YunEdu.BLL.JC_StudentHonors bllHonors = new YunEdu.BLL.JC_StudentHonors();

		// Token: 0x040000CA RID: 202
		private YunEdu.Model.JC_ClassInfos modelClassInfos = new YunEdu.Model.JC_ClassInfos();

		// Token: 0x040000CB RID: 203
		protected HtmlForm form1;

		// Token: 0x040000CC RID: 204
		protected Label lblHonors;

		// Token: 0x040000CD RID: 205
		protected Label lblSchool;

		// Token: 0x040000CE RID: 206
		protected Label lblGrade;

		// Token: 0x040000CF RID: 207
		protected Label lblClass;

		// Token: 0x040000D0 RID: 208
		protected Label lblStudent;

		// Token: 0x040000D1 RID: 209
		protected Label lblStuCode;

		// Token: 0x040000D2 RID: 210
		protected Label lblType;

		// Token: 0x040000D3 RID: 211
		protected Label lblLevel;

		// Token: 0x040000D4 RID: 212
		protected Label lblRank;

		// Token: 0x040000D5 RID: 213
		protected Label lblToUnit;

		// Token: 0x040000D6 RID: 214
		protected Label txtTName;

		// Token: 0x040000D7 RID: 215
		protected Label lblAwardsDate;

		// Token: 0x040000D8 RID: 216
		protected HtmlGenericControl pics;

		// Token: 0x040000D9 RID: 217
		protected Label lblAwardsDesc;
	}
}
