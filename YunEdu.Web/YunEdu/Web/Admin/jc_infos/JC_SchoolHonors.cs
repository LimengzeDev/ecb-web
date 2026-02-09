using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000167 RID: 359
	public class JC_SchoolHonors : AdminCommonJC
	{
		// Token: 0x06000A27 RID: 2599 RVA: 0x000DEC38 File Offset: 0x000DCE38
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["ID"] != null)
			{
				this.id = base.Request.QueryString["ID"].ToString();
			}
			else
			{
				MessageBox.ShowAndRedirect(this, "信息有误!", "JC_SchoolHonors_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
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

		// Token: 0x06000A28 RID: 2600 RVA: 0x000DECD8 File Offset: 0x000DCED8
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000A29 RID: 2601 RVA: 0x000DECE4 File Offset: 0x000DCEE4
		private void Show()
		{
			this.model = new YunEdu.BLL.JC_SchoolHonors().GetModel(new Guid(this.id));
			if (this.model != null)
			{
				this.lblHonors.Text = this.model.AwardsName;
				this.lblToUnit.Text = this.model.ToAwardsUnit;
				this.lblAwardsDate.Text = DateTime.Parse(this.model.AwardsDate.ToString()).ToString("yyyy-MM-dd");
				this.lblAwardsDesc.Text = this.model.AwardsDesc;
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
				DataTable dataTable = this.bllAttachment.GetList(string.Format("HonorCode='{0}' order by UploadDate", this.model.ID)).Tables[0];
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
							"\" target=\"_blank\"><img src=\"",
							dataRow["FilePath"],
							"\" class=\"myimg\"/></a>"
						}));
						stringBuilder.Append("    </li>");
					}
				}
				this.pics.InnerHtml = stringBuilder.ToString();
			}
		}

		// Token: 0x04001459 RID: 5209
		private string id = string.Empty;

		// Token: 0x0400145A RID: 5210
		private AdminCommon ac = new AdminCommon();

		// Token: 0x0400145B RID: 5211
		private YunEdu.BLL.BM_Areas bllAreas = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400145C RID: 5212
		private YunEdu.BLL.Site_Dictionary dllDic = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x0400145D RID: 5213
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x0400145E RID: 5214
		private YunEdu.Model.JC_SchoolHonors model = new YunEdu.Model.JC_SchoolHonors();

		// Token: 0x0400145F RID: 5215
		private YunEdu.BLL.JC_AwardsAttachment bllAttachment = new YunEdu.BLL.JC_AwardsAttachment();

		// Token: 0x04001460 RID: 5216
		private YunEdu.BLL.JC_SchoolHonors bllHonors = new YunEdu.BLL.JC_SchoolHonors();

		// Token: 0x04001461 RID: 5217
		protected HtmlForm form1;

		// Token: 0x04001462 RID: 5218
		protected Label lblHonors;

		// Token: 0x04001463 RID: 5219
		protected Label lblSchool;

		// Token: 0x04001464 RID: 5220
		protected Label lblType;

		// Token: 0x04001465 RID: 5221
		protected Label lblLevel;

		// Token: 0x04001466 RID: 5222
		protected Label lblRank;

		// Token: 0x04001467 RID: 5223
		protected Label lblToUnit;

		// Token: 0x04001468 RID: 5224
		protected Label lblAwardsDate;

		// Token: 0x04001469 RID: 5225
		protected HtmlGenericControl pics;

		// Token: 0x0400146A RID: 5226
		protected Label lblAwardsDesc;
	}
}
