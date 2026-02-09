using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace DataAnalysis.Web.Analysis.SchoolQuery
{
	// Token: 0x02000011 RID: 17
	public class School_Radar : AdminCommonJC
	{
		// Token: 0x06000065 RID: 101 RVA: 0x0000AFEC File Offset: 0x000091EC
		protected void Page_Load(object sender, EventArgs e)
		{
			this._schoolId = base.Request.QueryString["id"];
			this._purl = base.Request.QueryString["purl"];
			this._menuId = base.Request.QueryString["MenuId"];
			if (!base.IsPostBack)
			{
				if (string.IsNullOrEmpty(this._schoolId))
				{
					throw new Exception("非法的参数！");
				}
				this.GetRedirectUrls();
			}
		}

		// Token: 0x06000066 RID: 102 RVA: 0x0000B080 File Offset: 0x00009280
		private void GetRedirectUrls()
		{
			YunEdu.BLL.BM_Areas bm_Areas = new YunEdu.BLL.BM_Areas();
			YunEdu.Model.BM_Areas model = bm_Areas.GetModel(int.Parse(this._schoolId));
			if (model != null)
			{
				this._areaName = model.AreaName;
				this.lblTitle.Text = this._areaName + "信息";
				this._basicInfo = string.Concat(new string[]
				{
					"/Analysis/SchoolQuery/School_Info.aspx?id=",
					this._schoolId,
					"&purl=",
					this._purl,
					"&MenuId=",
					this._menuId
				});
				this._addressList = string.Concat(new string[]
				{
					"/Analysis/SchoolQuery/School_AddressList.aspx?id=",
					this._schoolId,
					"&purl=",
					this._purl,
					"&MenuId=",
					this._menuId
				});
				this._subjectList = string.Concat(new string[]
				{
					"/Analysis/SchoolQuery/School_Subjects.aspx?id=",
					this._schoolId,
					"&purl=",
					this._purl,
					"&MenuId=",
					this._menuId
				});
				this._schoolHonor = string.Concat(new string[]
				{
					"/Analysis/SchoolQuery/School_Honors.aspx?id=",
					this._schoolId,
					"&purl=",
					this._purl,
					"&MenuId=",
					this._menuId
				});
				this._classTimeTable = string.Concat(new string[]
				{
					"/Analysis/SchoolQuery/School_ClassTimeTable.aspx?id=",
					this._schoolId,
					"&purl=",
					this._purl,
					"&MenuId=",
					this._menuId
				});
			}
		}

		// Token: 0x04000088 RID: 136
		public string _basicInfo = string.Empty;

		// Token: 0x04000089 RID: 137
		public string _addressList = string.Empty;

		// Token: 0x0400008A RID: 138
		public string _subjectList = string.Empty;

		// Token: 0x0400008B RID: 139
		public string _schoolHonor = string.Empty;

		// Token: 0x0400008C RID: 140
		public string _classTimeTable = string.Empty;

		// Token: 0x0400008D RID: 141
		private string _purl = string.Empty;

		// Token: 0x0400008E RID: 142
		private string _menuId = string.Empty;

		// Token: 0x0400008F RID: 143
		public string _schoolId = string.Empty;

		// Token: 0x04000090 RID: 144
		public string _areaName = string.Empty;

		// Token: 0x04000091 RID: 145
		protected HtmlForm form1;

		// Token: 0x04000092 RID: 146
		protected Label lblTitle;
	}
}
