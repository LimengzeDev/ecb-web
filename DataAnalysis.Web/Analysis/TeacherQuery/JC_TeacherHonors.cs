using System;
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
	// Token: 0x02000034 RID: 52
	public class JC_TeacherHonors : Page
	{
		// Token: 0x060000FC RID: 252 RVA: 0x00011BFC File Offset: 0x0000FDFC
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

		// Token: 0x060000FD RID: 253 RVA: 0x00011C80 File Offset: 0x0000FE80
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

		// Token: 0x040001FD RID: 509
		private string id = string.Empty;

		// Token: 0x040001FE RID: 510
		private YunEdu.BLL.BM_Areas bllAreas = new YunEdu.BLL.BM_Areas();

		// Token: 0x040001FF RID: 511
		private YunEdu.BLL.Site_Dictionary dllDic = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04000200 RID: 512
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x04000201 RID: 513
		private YunEdu.Model.JC_TeacherHonors model = new YunEdu.Model.JC_TeacherHonors();

		// Token: 0x04000202 RID: 514
		private YunEdu.BLL.JC_AwardsAttachment bllAttachment = new YunEdu.BLL.JC_AwardsAttachment();

		// Token: 0x04000203 RID: 515
		private YunEdu.BLL.JC_TeacherHonors bllHonors = new YunEdu.BLL.JC_TeacherHonors();

		// Token: 0x04000204 RID: 516
		protected HtmlForm form1;

		// Token: 0x04000205 RID: 517
		protected Label lblHonors;

		// Token: 0x04000206 RID: 518
		protected Label lblSchool;

		// Token: 0x04000207 RID: 519
		protected Label lblTeacher;

		// Token: 0x04000208 RID: 520
		protected Label lblType;

		// Token: 0x04000209 RID: 521
		protected Label lblLevel;

		// Token: 0x0400020A RID: 522
		protected Label lblRank;

		// Token: 0x0400020B RID: 523
		protected Label lblToUnit;

		// Token: 0x0400020C RID: 524
		protected Label lblAwardsDate;

		// Token: 0x0400020D RID: 525
		protected HtmlGenericControl pics;

		// Token: 0x0400020E RID: 526
		protected Label lblAwardsDesc;
	}
}
