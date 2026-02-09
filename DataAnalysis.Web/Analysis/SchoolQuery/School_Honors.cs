using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace DataAnalysis.Web.Analysis.SchoolQuery
{
	// Token: 0x0200000F RID: 15
	public class School_Honors : AdminCommonJC
	{
		// Token: 0x06000055 RID: 85 RVA: 0x00009E40 File Offset: 0x00008040
		protected void Page_Load(object sender, EventArgs e)
		{
			int columnID = 0;
			int.TryParse(base.Request.QueryString["id"], out columnID);
			this.modelArea = this.bllArea.GetModel(columnID);
			if (this.modelArea != null)
			{
				if (!base.IsPostBack)
				{
					this.DropBind();
					this.Bind();
				}
				return;
			}
			throw new Exception("参数错误！");
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00009EB6 File Offset: 0x000080B6
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00009EC4 File Offset: 0x000080C4
		private void DropBind()
		{
			this.ddlLeve.DataSource = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId = 22");
			this.ddlLeve.DataTextField = "DictText";
			this.ddlLeve.DataValueField = "DictValue";
			this.ddlLeve.DataBind();
			this.ddlLeve.Items.Insert(0, new ListItem("==请选择级别==", ""));
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00009F3C File Offset: 0x0000813C
		public void Bind()
		{
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_SchoolHonors", where, null);
			this.AspNetPager1.PageSize = 8;
			this.dlData.DataSource = GetRecordByPageOrder.GetList("JC_SchoolHonors", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", where, "AwardsDate desc,CreateDate desc", null);
			this.dlData.DataBind();
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00009FBC File Offset: 0x000081BC
		public string GetSchoolName(string SchoolId)
		{
			string result = string.Empty;
			if (!string.IsNullOrEmpty(SchoolId))
			{
				YunEdu.Model.BM_Areas model = this.bllArea.GetModel(int.Parse(SchoolId));
				result = model.AreaName;
			}
			return result;
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00009FFC File Offset: 0x000081FC
		public string GetImgUrl(string strId)
		{
			string result = string.Empty;
			if (!string.IsNullOrEmpty(strId))
			{
				DataSet list = new YunEdu.BLL.JC_AwardsAttachment().GetList("HonorCode='" + strId + "' order by UploadDate");
				if (list.Tables[0].Rows.Count > 0)
				{
					result = list.Tables[0].Rows[0]["FilePath"].ToString();
				}
			}
			return result;
		}

		// Token: 0x0600005B RID: 91 RVA: 0x0000A088 File Offset: 0x00008288
		public string GetType(object obj, string typeName)
		{
			DataTable dataTable = new YunEdu.BLL.Site_DictType().GetAllList().Tables[0];
			string result = string.Empty;
			if (obj != null)
			{
				dataTable.DefaultView.RowFilter = "DictTypeNo='" + typeName + "'";
				if (dataTable.DefaultView.Count > 0)
				{
					this.ds.Clear();
					this.ds = new YunEdu.BLL.Site_Dictionary().GetList(string.Concat(new object[]
					{
						"DictTypeId=",
						dataTable.DefaultView.ToTable().Rows[0]["DictTypeId"],
						" AND DictValue='",
						obj.ToString(),
						"'"
					}));
					if (this.ds.Tables[0].Rows.Count > 0)
					{
						result = this.ds.Tables[0].Rows[0]["DictText"].ToString();
					}
				}
			}
			return result;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x0000A1C1 File Offset: 0x000083C1
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600005D RID: 93 RVA: 0x0000A1CC File Offset: 0x000083CC
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("ColumnID={0} ", this.modelArea.ColumnID);
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				stringBuilder.AppendFormat("and(AwardsName like '%{0}%')", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			if (!string.IsNullOrEmpty(this.ddlLeve.SelectedValue))
			{
				stringBuilder.AppendFormat(" and LeveCode='{0}'", this.ddlLeve.SelectedValue);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600005E RID: 94 RVA: 0x0000A26F File Offset: 0x0000846F
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600005F RID: 95 RVA: 0x0000A27C File Offset: 0x0000847C
		public string FormatTime(object time)
		{
			if (time != null || time.ToString() != string.Empty)
			{
				DateTime dateTime = default(DateTime);
				if (DateTime.TryParse(time.ToString(), out dateTime))
				{
					return dateTime.ToString("yyyy-MM-dd");
				}
			}
			return string.Empty;
		}

		// Token: 0x0400004D RID: 77
		private DataSet ds = new DataSet();

		// Token: 0x0400004E RID: 78
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400004F RID: 79
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000050 RID: 80
		protected HtmlForm form1;

		// Token: 0x04000051 RID: 81
		protected Panel pnlAdminTop;

		// Token: 0x04000052 RID: 82
		protected DropDownList ddlLeve;

		// Token: 0x04000053 RID: 83
		protected TextBox txtKeywords;

		// Token: 0x04000054 RID: 84
		protected Button btnSearch;

		// Token: 0x04000055 RID: 85
		protected DataList dlData;

		// Token: 0x04000056 RID: 86
		protected Panel pnlPage;

		// Token: 0x04000057 RID: 87
		protected AspNetPager AspNetPager1;
	}
}
