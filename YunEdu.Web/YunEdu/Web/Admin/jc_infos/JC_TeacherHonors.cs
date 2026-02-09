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
	// Token: 0x02000198 RID: 408
	public class JC_TeacherHonors : AdminCommonJC
	{
		// Token: 0x06000BAB RID: 2987 RVA: 0x000FEA14 File Offset: 0x000FCC14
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
				MessageBox.ShowAndRedirect(this, "信息有误!", "JC_TeacherHonors_list.aspx?module=" + base.Request.QueryString["module"] + "&MenuId=" + base.Request.QueryString["MenuId"]);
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

		// Token: 0x06000BAC RID: 2988 RVA: 0x000FEB30 File Offset: 0x000FCD30
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000BAD RID: 2989 RVA: 0x000FEB3C File Offset: 0x000FCD3C
		private void Show()
		{
			this.model = new YunEdu.BLL.JC_TeacherHonors().GetModel(new Guid(this.id));
			if (this.model != null)
			{
				this.lblHonors.Text = this.model.AwardsName;
				this.lblToUnit.Text = this.model.ToAwardsUnit;
				this.lblAwardsDate.Text = this.model.AwardsDate.ToString();
				this.lblAwardsDesc.Text = this.model.AwardsDesc;
				this.lblTeacher.Text = new YunEdu.BLL.UserInfos().GetModelByUserNo(this.model.TeacherNo).TName;
				if (this.dllDic.GetModelList(string.Format("DictTypeId=20 and DictValue='{0}'", this.model.TypeCode)).Count != 0)
				{
					this.lblType.Text = this.dllDic.GetModelList(string.Format("DictTypeId=20 and DictValue='{0}'", this.model.TypeCode))[0].DictText;
				}
				if (this.dllDic.GetModelList(string.Format("DictTypeId=22 and DictValue='{0}'", this.model.LeveCode)).Count != 0)
				{
					this.lblLevel.Text = this.dllDic.GetModelList(string.Format("DictTypeId=22 and DictValue='{0}'", this.model.LeveCode))[0].DictText;
				}
				if (this.dllDic.GetModelList(string.Format("DictTypeId=23 and DictValue='{0}'", this.model.RankCode)).Count != 0)
				{
					this.lblRank.Text = this.dllDic.GetModelList(string.Format("DictTypeId=23 and DictValue='{0}'", this.model.RankCode))[0].DictText;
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

		// Token: 0x06000BAE RID: 2990 RVA: 0x000FEF04 File Offset: 0x000FD104
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			this.model = new YunEdu.BLL.JC_TeacherHonors().GetModel(new Guid(this.id));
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
			if ((base.RoleLevel.Contains(4.ToString()) || base.RoleLevel.Contains(3.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(1.ToString())) && this.bllHonors.Update(this.model))
			{
				MessageBox.ShowAndRedirect(this, "审核通过!", "JC_TeacherHonors_list.aspx?module=" + base.Request.QueryString["module"] + "&MenuId=" + base.Request.QueryString["MenuId"]);
				return;
			}
			MessageBox.Show(this, "审核失败!");
		}

		// Token: 0x040018A9 RID: 6313
		private string id = string.Empty;

		// Token: 0x040018AA RID: 6314
		private AdminCommon ac = new AdminCommon();

		// Token: 0x040018AB RID: 6315
		private YunEdu.BLL.BM_Areas bllAreas = new YunEdu.BLL.BM_Areas();

		// Token: 0x040018AC RID: 6316
		private YunEdu.BLL.Site_Dictionary dllDic = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x040018AD RID: 6317
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x040018AE RID: 6318
		private YunEdu.Model.JC_TeacherHonors model = new YunEdu.Model.JC_TeacherHonors();

		// Token: 0x040018AF RID: 6319
		private YunEdu.BLL.JC_AwardsAttachment bllAttachment = new YunEdu.BLL.JC_AwardsAttachment();

		// Token: 0x040018B0 RID: 6320
		private YunEdu.BLL.JC_TeacherHonors bllHonors = new YunEdu.BLL.JC_TeacherHonors();

		// Token: 0x040018B1 RID: 6321
		protected HtmlForm form1;

		// Token: 0x040018B2 RID: 6322
		protected Label lblHonors;

		// Token: 0x040018B3 RID: 6323
		protected Label lblSchool;

		// Token: 0x040018B4 RID: 6324
		protected Label lblTeacher;

		// Token: 0x040018B5 RID: 6325
		protected Label lblType;

		// Token: 0x040018B6 RID: 6326
		protected Label lblLevel;

		// Token: 0x040018B7 RID: 6327
		protected Label lblRank;

		// Token: 0x040018B8 RID: 6328
		protected Label lblToUnit;

		// Token: 0x040018B9 RID: 6329
		protected Label lblAwardsDate;

		// Token: 0x040018BA RID: 6330
		protected HtmlGenericControl pics;

		// Token: 0x040018BB RID: 6331
		protected Label lblAwardsDesc;

		// Token: 0x040018BC RID: 6332
		protected Button btnSubmit;
	}
}
