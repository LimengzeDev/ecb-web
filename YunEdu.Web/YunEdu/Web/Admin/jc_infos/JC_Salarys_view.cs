using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000164 RID: 356
	public class JC_Salarys_view : AdminCommonJC
	{
		// Token: 0x06000A18 RID: 2584 RVA: 0x000DE280 File Offset: 0x000DC480
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.txtYear.Text = DateTime.Now.Year.ToString();
				this.txtMonth.Text = DateTime.Now.Month.ToString();
				string id = string.Empty;
				if (base.Request.QueryString["id"] != null)
				{
					id = base.Request.QueryString["id"].ToString();
				}
				this.BindData(id);
			}
		}

		// Token: 0x06000A19 RID: 2585 RVA: 0x000DE318 File Offset: 0x000DC518
		private void BindData(string id)
		{
			YunEdu.BLL.JC_Salarys jc_Salarys = new YunEdu.BLL.JC_Salarys();
			DataTable dataTable = null;
			if (!string.IsNullOrEmpty(id))
			{
				this.pnlAdminTop.Visible = false;
				YunEdu.Model.JC_Salarys model = jc_Salarys.GetModel(new Guid(id));
				if (model != null)
				{
					if (!string.IsNullOrEmpty(model.SalaryContent))
					{
						dataTable = JsonConvert.DeserializeObject<DataTable>(model.SalaryContent);
						this.lblTitle.Text = model.SalaryTitle;
					}
					new YunEdu.BLL.JC_MessageRead().ReadMessage(CodeTable.MessageType.gong_zi, model.Id.ToString(), new Guid(base.UserId));
				}
			}
			else if (base.RoleLevel.Contains(6.ToString()))
			{
				string where = this.GetWhere();
				DataSet list = jc_Salarys.GetList(where);
				if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
				{
					string value = list.Tables[0].Rows[0]["SalaryContent"].ToString();
					this.lblTitle.Text = list.Tables[0].Rows[0]["SalaryTitle"].ToString();
					if (!string.IsNullOrEmpty(value))
					{
						dataTable = JsonConvert.DeserializeObject<DataTable>(value);
						if (dataTable != null && dataTable.Rows.Count > 0)
						{
							DataRow[] source = dataTable.Select("UserId='" + base.UserId + "'");
							DataTable dataTable2 = source.CopyToDataTable<DataRow>();
							dataTable = dataTable2;
						}
					}
					new YunEdu.BLL.JC_MessageRead().ReadMessage(CodeTable.MessageType.gong_zi, list.Tables[0].Rows[0]["Id"].ToString(), new Guid(base.UserId));
				}
			}
			if (dataTable != null && dataTable.Columns.IndexOf("UserId") != -1)
			{
				dataTable.Columns.Remove("UserId");
			}
			this.gvSalarys.DataSource = dataTable;
			this.gvSalarys.DataBind();
		}

		// Token: 0x06000A1A RID: 2586 RVA: 0x000DE534 File Offset: 0x000DC734
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CHARINDEX('" + base.UserId + "', SalaryContent)>0");
			if (!string.IsNullOrEmpty(this.txtYear.Text.Trim()))
			{
				stringBuilder.Append(" and SalaryYear=" + this.txtYear.Text.Trim());
			}
			else
			{
				stringBuilder.Append(" and SalaryYear=" + DateTime.Now.Year.ToString());
			}
			if (!string.IsNullOrEmpty(this.txtMonth.Text.Trim()))
			{
				stringBuilder.Append(" and SalaryMonth=" + this.txtMonth.Text.Trim());
			}
			else
			{
				stringBuilder.Append(" and SalaryMonth=" + DateTime.Now.Month.ToString());
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000A1B RID: 2587 RVA: 0x000DE62A File Offset: 0x000DC82A
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData("");
		}

		// Token: 0x0400143E RID: 5182
		protected HtmlForm form1;

		// Token: 0x0400143F RID: 5183
		protected Panel pnlAdminTop;

		// Token: 0x04001440 RID: 5184
		protected TextBox txtYear;

		// Token: 0x04001441 RID: 5185
		protected TextBox txtMonth;

		// Token: 0x04001442 RID: 5186
		protected Button btnSearch;

		// Token: 0x04001443 RID: 5187
		protected Label lblTitle;

		// Token: 0x04001444 RID: 5188
		protected GridView gvSalarys;
	}
}
