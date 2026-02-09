using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000178 RID: 376
	public class JC_SelectTeacherByDept : Page
	{
		// Token: 0x06000AAE RID: 2734 RVA: 0x000E8724 File Offset: 0x000E6924
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["SchoolId"]))
			{
				this.hidSchoolId.Value = base.Request.QueryString["SchoolId"];
				this.modelArea = this.bllArea.GetModel(int.Parse(this.hidSchoolId.Value));
				if (this.modelArea != null)
				{
					this._strSchoolName = this.modelArea.AreaName;
				}
				if (base.Request.QueryString["GradeCode"] != null)
				{
					this._gradeCode = base.Request.QueryString["GradeCode"];
					this._gradeCode = this.bllDictionary.GetList(string.Format("DictTypeId=40 and DictValue={0}", this._gradeCode)).Tables[0].Rows[0]["DictText"].ToString();
				}
				if (base.Request.QueryString["duty"] != null)
				{
					this._duty = base.Request.QueryString["duty"];
					this._duty = this.bllDictionary.GetList(string.Format("DictTypeId=51 and DictValue={0}", this._duty)).Tables[0].Rows[0]["DictText"].ToString();
				}
				if (base.Request.QueryString["onlyOne"] != null)
				{
					this._onlyOne = base.Request.QueryString["onlyOne"];
					return;
				}
			}
			else
			{
				base.Response.End();
			}
		}

		// Token: 0x040015E5 RID: 5605
		private AdminCommon ac = new AdminCommon();

		// Token: 0x040015E6 RID: 5606
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040015E7 RID: 5607
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040015E8 RID: 5608
		public string _strSchoolName = string.Empty;

		// Token: 0x040015E9 RID: 5609
		public string _gradeCode = "";

		// Token: 0x040015EA RID: 5610
		public string _duty = "";

		// Token: 0x040015EB RID: 5611
		public string _onlyOne = "true";

		// Token: 0x040015EC RID: 5612
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x040015ED RID: 5613
		protected HtmlForm form1;

		// Token: 0x040015EE RID: 5614
		protected HiddenField hidSchoolId;
	}
}
