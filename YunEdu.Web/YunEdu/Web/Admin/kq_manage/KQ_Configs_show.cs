using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web.Admin.kq_manage
{
	// Token: 0x020001C1 RID: 449
	public class KQ_Configs_show : AdminCommonJC
	{
		// Token: 0x06000D0E RID: 3342 RVA: 0x0011B8F4 File Offset: 0x00119AF4
		protected void Page_Load(object sender, EventArgs e)
		{
			string text = base.Request.QueryString["id"];
			if (!base.IsPostBack && !string.IsNullOrEmpty(text))
			{
				this.BindData(text);
			}
		}

		// Token: 0x06000D0F RID: 3343 RVA: 0x0011B930 File Offset: 0x00119B30
		private string TranslateCode(DataTable dict, string typeId, string code)
		{
			dict.DefaultView.RowFilter = string.Format("DictTypeId={0} and DictValue='{1}'", typeId, code);
			string result = string.Empty;
			if (dict.DefaultView.Count > 0)
			{
				result = dict.DefaultView.ToTable().Rows[0]["DictText"].ToString();
			}
			return result;
		}

		// Token: 0x06000D10 RID: 3344 RVA: 0x0011B990 File Offset: 0x00119B90
		private void BindData(string id)
		{
			YunEdu.BLL.KQ_Configs kq_Configs = new YunEdu.BLL.KQ_Configs();
			YunEdu.BLL.JC_Department jc_Department = new YunEdu.BLL.JC_Department();
			YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
			YunEdu.BLL.BM_Areas bm_Areas = new YunEdu.BLL.BM_Areas();
			YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
			DataTable dict = site_Dictionary.GetList("DictTypeId=70").Tables[0];
			YunEdu.Model.KQ_Configs model = kq_Configs.GetModel(new Guid(id));
			if (model != null)
			{
				this.lblConfigName.Text = model.ConfigName;
				YunEdu.Model.BM_Areas model2 = bm_Areas.GetModel(model.ColumnId.Value);
				if (model2 != null)
				{
					this.lblAreaName.Text = model2.AreaName;
				}
				this.lblStartTime.Text = model.StartTime.Value.ToShortTimeString();
				this.lblEndTime.Text = model.EndTime.Value.ToShortTimeString();
				this.lblTimeSection.Text = this.TranslateCode(dict, "70", model.TimeSection.ToString());
				this.lblWeek.Text = this.GetWeekName(model.WeekId.ToString());
				if (model.DeptId != null && !string.IsNullOrEmpty(model.DeptId.ToString()))
				{
					YunEdu.Model.JC_Department model3 = jc_Department.GetModel(model.DeptId.Value);
					if (model3 != null)
					{
						this.lblDepts.Text = model3.DeptName;
					}
				}
				if (!string.IsNullOrEmpty(model.UserId.ToString()) && model.UserId != Guid.Empty)
				{
					this.lblUserName.Text = aspnet_Users.GetCName(model.UserId);
				}
				this.lblCreator.Text = aspnet_Users.GetCName(model.CreateUserId);
				this.lblCreateTime.Text = model.CreateTime.Value.ToShortDateString();
			}
		}

		// Token: 0x06000D11 RID: 3345 RVA: 0x0011BBA8 File Offset: 0x00119DA8
		private string GetWeekName(string weekId)
		{
			string result = string.Empty;
			switch (weekId)
			{
			case "1":
				result = "星期一";
				break;
			case "2":
				result = "星期二";
				break;
			case "3":
				result = "星期三";
				break;
			case "4":
				result = "星期四";
				break;
			case "5":
				result = "星期五";
				break;
			case "6":
				result = "星期六";
				break;
			case "7":
				result = "星期日";
				break;
			}
			return result;
		}

		// Token: 0x04001C2B RID: 7211
		protected HtmlForm form1;

		// Token: 0x04001C2C RID: 7212
		protected Label lblConfigName;

		// Token: 0x04001C2D RID: 7213
		protected Label lblAreaName;

		// Token: 0x04001C2E RID: 7214
		protected Label lblStartTime;

		// Token: 0x04001C2F RID: 7215
		protected Label lblEndTime;

		// Token: 0x04001C30 RID: 7216
		protected Label lblTimeSection;

		// Token: 0x04001C31 RID: 7217
		protected Label lblWeek;

		// Token: 0x04001C32 RID: 7218
		protected Label lblDepts;

		// Token: 0x04001C33 RID: 7219
		protected Label lblUserName;

		// Token: 0x04001C34 RID: 7220
		protected Label lblCreator;

		// Token: 0x04001C35 RID: 7221
		protected Label lblCreateTime;
	}
}
