using System;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200006E RID: 110
	public class JC_ZhiDaoHonors_view : Page
	{
		// Token: 0x060002B3 RID: 691 RVA: 0x000311E0 File Offset: 0x0002F3E0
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

		// Token: 0x060002B4 RID: 692 RVA: 0x00031280 File Offset: 0x0002F480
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

		// Token: 0x04000569 RID: 1385
		private string id = string.Empty;

		// Token: 0x0400056A RID: 1386
		private YunEdu.BLL.BM_Areas bllAreas = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400056B RID: 1387
		private YunEdu.BLL.Site_Dictionary dllDic = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x0400056C RID: 1388
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x0400056D RID: 1389
		private YunEdu.Model.JC_StudentHonors modelStudentHonors = new YunEdu.Model.JC_StudentHonors();

		// Token: 0x0400056E RID: 1390
		private YunEdu.BLL.JC_AwardsAttachment bllAttachment = new YunEdu.BLL.JC_AwardsAttachment();

		// Token: 0x0400056F RID: 1391
		private YunEdu.BLL.JC_StudentHonors bllHonors = new YunEdu.BLL.JC_StudentHonors();

		// Token: 0x04000570 RID: 1392
		private YunEdu.Model.JC_ClassInfos modelClassInfos = new YunEdu.Model.JC_ClassInfos();

		// Token: 0x04000571 RID: 1393
		protected HtmlForm form1;

		// Token: 0x04000572 RID: 1394
		protected Label lblHonors;

		// Token: 0x04000573 RID: 1395
		protected Label lblSchool;

		// Token: 0x04000574 RID: 1396
		protected Label lblGrade;

		// Token: 0x04000575 RID: 1397
		protected Label lblClass;

		// Token: 0x04000576 RID: 1398
		protected Label lblStudent;

		// Token: 0x04000577 RID: 1399
		protected Label lblStuCode;

		// Token: 0x04000578 RID: 1400
		protected Label lblType;

		// Token: 0x04000579 RID: 1401
		protected Label lblLevel;

		// Token: 0x0400057A RID: 1402
		protected Label lblRank;

		// Token: 0x0400057B RID: 1403
		protected Label lblToUnit;

		// Token: 0x0400057C RID: 1404
		protected Label txtTName;

		// Token: 0x0400057D RID: 1405
		protected Label lblAwardsDate;

		// Token: 0x0400057E RID: 1406
		protected HtmlGenericControl pics;

		// Token: 0x0400057F RID: 1407
		protected Label lblAwardsDesc;
	}
}
