using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000068 RID: 104
	public class JC_StudentScoreCustom_show : Page
	{
		// Token: 0x06000285 RID: 645 RVA: 0x0002F1F4 File Offset: 0x0002D3F4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["id"] != null)
			{
				this.id = base.Request.QueryString["id"];
			}
			if (!base.IsPostBack && !string.IsNullOrEmpty(this.id))
			{
				this.Show();
			}
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0002F250 File Offset: 0x0002D450
		private void Show()
		{
			YunEdu.Model.JC_StudentScoreCustom model = new YunEdu.BLL.JC_StudentScoreCustom().GetModel(new Guid(this.id));
			if (model != null && !string.IsNullOrEmpty(model.TestScore))
			{
				DataTable dataTable = JsonConvert.DeserializeObject<DataTable>(model.TestScore);
				if (dataTable.Rows.Count > 0)
				{
					foreach (object obj in dataTable.Columns)
					{
						DataColumn dataColumn = (DataColumn)obj;
						if (dataColumn.ColumnName != "UserID")
						{
							BoundField boundField = new BoundField();
							boundField.DataField = dataColumn.ColumnName;
							boundField.HeaderText = dataColumn.ColumnName;
							this.gvData.Columns.Insert(this.gvData.Columns.Count, boundField);
						}
					}
					this.gvData.DataSource = dataTable;
					this.gvData.DataBind();
				}
			}
		}

		// Token: 0x06000287 RID: 647 RVA: 0x0002F35C File Offset: 0x0002D55C
		public string GetClassName(string userId)
		{
			string result = string.Empty;
			this.modelStudentInfos = this.bllStudentInfos.GetModel(new Guid(userId));
			if (this.modelStudentInfos != null)
			{
				YunEdu.Model.JC_ClassInfos model = new YunEdu.BLL.JC_ClassInfos().GetModel(this.modelStudentInfos.ClassID);
				if (model != null)
				{
					result = model.ClassName;
				}
			}
			return result;
		}

		// Token: 0x06000288 RID: 648 RVA: 0x0002F3B0 File Offset: 0x0002D5B0
		public string GetStudentName(string userId)
		{
			string result = string.Empty;
			this.modelStudentInfos = this.bllStudentInfos.GetModel(new Guid(userId));
			if (this.modelStudentInfos != null)
			{
				result = this.modelStudentInfos.StudentName;
			}
			return result;
		}

		// Token: 0x0400051B RID: 1307
		private YunEdu.Model.JC_StudentInfos modelStudentInfos = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x0400051C RID: 1308
		private YunEdu.BLL.JC_StudentInfos bllStudentInfos = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x0400051D RID: 1309
		private string id = string.Empty;

		// Token: 0x0400051E RID: 1310
		protected HtmlForm form1;

		// Token: 0x0400051F RID: 1311
		protected GridView gvData;
	}
}
