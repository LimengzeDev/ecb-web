using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace DataAnalysis.Web.Analysis.TeacherQuery
{
	// Token: 0x02000035 RID: 53
	public class JC_TeacherResearchs : Page
	{
		// Token: 0x060000FF RID: 255 RVA: 0x000120EC File Offset: 0x000102EC
		protected void Page_Load(object sender, EventArgs e)
		{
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

		// Token: 0x06000100 RID: 256 RVA: 0x00012170 File Offset: 0x00010370
		private void Show()
		{
			this.model = this.bllResearchs.GetModel(new Guid(this.id));
			if (this.model != null)
			{
				this.lblResearch.Text = this.model.ResearchName;
				this.lblPublishUnit.Text = this.model.PublishUnit;
				this.lblPublishDate.Text = ((this.model.PublishDate == null) ? "" : this.model.PublishDate.Value.ToString("yyyy-MM-dd"));
				this.lblFirst.Text = (this.model.IsFirstAuthor ? "是" : "否");
				this.lblName.Text = this.model.AwardsName;
				this.lblToUnit.Text = this.model.ToAwardsUnit;
				this.lblAwardsDate.Text = this.model.AwardsDate.ToString();
				this.lblAwardsDesc.Text = this.model.AwardsDesc;
				this.lblTeacher.Text = new YunEdu.BLL.UserInfos().GetModelByUserNo(this.model.TeacherNo).TName;
				List<YunEdu.Model.Site_Dictionary> list = new List<YunEdu.Model.Site_Dictionary>();
				list = this.dllDic.GetModelList(string.Format("DictTypeNo='CGHJLB' and DictValue='{0}'", this.model.TypeCode));
				if (list.Count != 0)
				{
					this.lblType.Text = list[0].DictText;
				}
				list = this.dllDic.GetModelList(string.Format("DictTypeNo='JB' and DictValue='{0}'", this.model.LeveCode));
				if (list.Count != 0)
				{
					this.lblLevel.Text = list[0].DictText;
				}
				list = this.dllDic.GetModelList(string.Format("DictTypeNo='JLDJ' and DictValue='{0}'", this.model.RankCode));
				if (list.Count != 0)
				{
					this.lblRank.Text = list[0].DictText;
				}
				string[] array = this.bllAreas.GetModel(int.Parse(this.model.ColumnID.ToString())).ColumnPath.Split(new string[]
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
				DataTable dataTable = this.bllAttachment.GetList(string.Format("HonorCode='{0}'", this.model.ID)).Tables[0];
				StringBuilder stringBuilder = new StringBuilder();
				if (dataTable.Rows.Count != 0)
				{
					foreach (object obj in dataTable.Rows)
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

		// Token: 0x0400020F RID: 527
		private string id = string.Empty;

		// Token: 0x04000210 RID: 528
		private YunEdu.BLL.BM_Areas bllAreas = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000211 RID: 529
		private YunEdu.BLL.Site_Dictionary dllDic = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04000212 RID: 530
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x04000213 RID: 531
		private YunEdu.Model.JC_TeacherResearchs model = new YunEdu.Model.JC_TeacherResearchs();

		// Token: 0x04000214 RID: 532
		private YunEdu.BLL.JC_AwardsAttachment bllAttachment = new YunEdu.BLL.JC_AwardsAttachment();

		// Token: 0x04000215 RID: 533
		private YunEdu.BLL.JC_TeacherResearchs bllResearchs = new YunEdu.BLL.JC_TeacherResearchs();

		// Token: 0x04000216 RID: 534
		protected HtmlForm form1;

		// Token: 0x04000217 RID: 535
		protected Label lblResearch;

		// Token: 0x04000218 RID: 536
		protected Label lblPublishUnit;

		// Token: 0x04000219 RID: 537
		protected Label lblPublishDate;

		// Token: 0x0400021A RID: 538
		protected Label lblFirst;

		// Token: 0x0400021B RID: 539
		protected Label lblName;

		// Token: 0x0400021C RID: 540
		protected Label lblSchool;

		// Token: 0x0400021D RID: 541
		protected Label lblTeacher;

		// Token: 0x0400021E RID: 542
		protected Label lblType;

		// Token: 0x0400021F RID: 543
		protected Label lblLevel;

		// Token: 0x04000220 RID: 544
		protected Label lblRank;

		// Token: 0x04000221 RID: 545
		protected Label lblToUnit;

		// Token: 0x04000222 RID: 546
		protected Label lblAwardsDate;

		// Token: 0x04000223 RID: 547
		protected HtmlGenericControl pics;

		// Token: 0x04000224 RID: 548
		protected Label lblAwardsDesc;
	}
}
