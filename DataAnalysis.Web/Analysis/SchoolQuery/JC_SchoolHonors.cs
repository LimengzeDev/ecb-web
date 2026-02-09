using System;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace DataAnalysis.Web.Analysis.SchoolQuery
{
	// Token: 0x0200000B RID: 11
	public class JC_SchoolHonors : Page
	{
		// Token: 0x06000042 RID: 66 RVA: 0x00008BA8 File Offset: 0x00006DA8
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

		// Token: 0x06000043 RID: 67 RVA: 0x00008C2C File Offset: 0x00006E2C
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

		// Token: 0x0400001C RID: 28
		private string id = string.Empty;

		// Token: 0x0400001D RID: 29
		private YunEdu.BLL.BM_Areas bllAreas = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400001E RID: 30
		private YunEdu.BLL.Site_Dictionary dllDic = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x0400001F RID: 31
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x04000020 RID: 32
		private YunEdu.Model.JC_SchoolHonors model = new YunEdu.Model.JC_SchoolHonors();

		// Token: 0x04000021 RID: 33
		private YunEdu.BLL.JC_AwardsAttachment bllAttachment = new YunEdu.BLL.JC_AwardsAttachment();

		// Token: 0x04000022 RID: 34
		private YunEdu.BLL.JC_SchoolHonors bllHonors = new YunEdu.BLL.JC_SchoolHonors();

		// Token: 0x04000023 RID: 35
		protected HtmlForm form1;

		// Token: 0x04000024 RID: 36
		protected Label lblHonors;

		// Token: 0x04000025 RID: 37
		protected Label lblSchool;

		// Token: 0x04000026 RID: 38
		protected Label lblType;

		// Token: 0x04000027 RID: 39
		protected Label lblLevel;

		// Token: 0x04000028 RID: 40
		protected Label lblRank;

		// Token: 0x04000029 RID: 41
		protected Label lblToUnit;

		// Token: 0x0400002A RID: 42
		protected Label lblAwardsDate;

		// Token: 0x0400002B RID: 43
		protected HtmlGenericControl pics;

		// Token: 0x0400002C RID: 44
		protected Label lblAwardsDesc;
	}
}
