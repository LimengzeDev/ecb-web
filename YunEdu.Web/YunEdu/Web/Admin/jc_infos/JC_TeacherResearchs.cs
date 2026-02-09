using System;
using System.Collections.Generic;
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
	// Token: 0x020001A0 RID: 416
	public class JC_TeacherResearchs : AdminCommonJC
	{
		// Token: 0x06000BF8 RID: 3064 RVA: 0x001051C4 File Offset: 0x001033C4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.RoleLevel.Contains(4.ToString()) && !base.RoleLevel.Contains(3.ToString()) && !base.RoleLevel.Contains(2.ToString()) && !base.RoleLevel.Contains(1.ToString()))
			{
				this.btnSubmit.Visible = false;
			}
			if (base.Request.QueryString["ID"] != null)
			{
				this.id = base.Request.QueryString["ID"].ToString();
			}
			else
			{
				MessageBox.ShowAndRedirect(this, "信息有误!", "JC_TeacherResearchs_list.aspx?module=" + base.Request.QueryString["module"] + "&MenuId=" + base.Request.QueryString["MenuId"]);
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

		// Token: 0x06000BF9 RID: 3065 RVA: 0x001052E0 File Offset: 0x001034E0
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

		// Token: 0x06000BFA RID: 3066 RVA: 0x001056F4 File Offset: 0x001038F4
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			this.model = this.bllResearchs.GetModel(new Guid(this.id));
			if (this.model == null)
			{
				MessageBox.Show(this, "审核信息错误,审核失败!");
				return;
			}
			if (base.RoleLevel.Contains(4.ToString()))
			{
				this.model.IsPassSchool = true;
				this.model.SchoolPassTime = new DateTime?(DateTime.Now);
			}
			else if (base.RoleLevel.Contains(3.ToString()))
			{
				if (!this.model.IsPassSchool)
				{
					MessageBox.Show(this, "此荣誉需先通过学校审核!");
					return;
				}
				this.model.IsPassCounty = true;
				this.model.CountyPassTime = new DateTime?(DateTime.Now);
			}
			else if (base.RoleLevel.Contains(2.ToString()))
			{
				if (!this.model.IsPassCounty)
				{
					MessageBox.Show(this, "此荣誉需先通过县级审核!");
					return;
				}
				this.model.IsPassCity = true;
				this.model.CitylPassTime = new DateTime?(DateTime.Now);
			}
			else if (base.RoleLevel.Contains(1.ToString()))
			{
				if (!this.model.IsPassCity)
				{
					MessageBox.Show(this, "此荣誉需先通过市级审核!");
					return;
				}
				this.model.IsPassProvince = true;
				this.model.ProvincePassTime = new DateTime?(DateTime.Now);
			}
			if ((base.RoleLevel.Contains(4.ToString()) || base.RoleLevel.Contains(3.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(1.ToString())) && this.bllResearchs.Update(this.model))
			{
				MessageBox.ShowAndRedirect(this, "审核通过!", "JC_TeacherResearchs_list.aspx?module=" + base.Request.QueryString["module"] + "&MenuId=" + base.Request.QueryString["MenuId"]);
				return;
			}
			MessageBox.Show(this, "审核失败!");
		}

		// Token: 0x0400195F RID: 6495
		private string id = string.Empty;

		// Token: 0x04001960 RID: 6496
		private AdminCommon ac = new AdminCommon();

		// Token: 0x04001961 RID: 6497
		private YunEdu.BLL.BM_Areas bllAreas = new YunEdu.BLL.BM_Areas();

		// Token: 0x04001962 RID: 6498
		private YunEdu.BLL.Site_Dictionary dllDic = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04001963 RID: 6499
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x04001964 RID: 6500
		private YunEdu.Model.JC_TeacherResearchs model = new YunEdu.Model.JC_TeacherResearchs();

		// Token: 0x04001965 RID: 6501
		private YunEdu.BLL.JC_AwardsAttachment bllAttachment = new YunEdu.BLL.JC_AwardsAttachment();

		// Token: 0x04001966 RID: 6502
		private YunEdu.BLL.JC_TeacherResearchs bllResearchs = new YunEdu.BLL.JC_TeacherResearchs();

		// Token: 0x04001967 RID: 6503
		protected HtmlForm form1;

		// Token: 0x04001968 RID: 6504
		protected Label lblResearch;

		// Token: 0x04001969 RID: 6505
		protected Label lblPublishUnit;

		// Token: 0x0400196A RID: 6506
		protected Label lblPublishDate;

		// Token: 0x0400196B RID: 6507
		protected Label lblFirst;

		// Token: 0x0400196C RID: 6508
		protected Label lblName;

		// Token: 0x0400196D RID: 6509
		protected Label lblSchool;

		// Token: 0x0400196E RID: 6510
		protected Label lblTeacher;

		// Token: 0x0400196F RID: 6511
		protected Label lblType;

		// Token: 0x04001970 RID: 6512
		protected Label lblLevel;

		// Token: 0x04001971 RID: 6513
		protected Label lblRank;

		// Token: 0x04001972 RID: 6514
		protected Label lblToUnit;

		// Token: 0x04001973 RID: 6515
		protected Label lblAwardsDate;

		// Token: 0x04001974 RID: 6516
		protected HtmlGenericControl pics;

		// Token: 0x04001975 RID: 6517
		protected Label lblAwardsDesc;

		// Token: 0x04001976 RID: 6518
		protected Button btnSubmit;
	}
}
