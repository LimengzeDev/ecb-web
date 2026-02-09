using System;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using YunEdu.BLL;

namespace YunEdu.Web.Admin.payment
{
	// Token: 0x02000080 RID: 128
	public class selectModule : Page
	{
		// Token: 0x06000312 RID: 786 RVA: 0x000379D2 File Offset: 0x00035BD2
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack && base.Request.QueryString["Action"] == "GetData")
			{
				this.Bind();
			}
		}

		// Token: 0x06000313 RID: 787 RVA: 0x00037A04 File Offset: 0x00035C04
		private void Bind()
		{
			try
			{
				DataSet list = new Payment_GroupModule().GetList(0, "", "Sortid");
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("{Rows:[");
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append("{");
					stringBuilder.Append(string.Concat(new object[]
					{
						"\"id\":\"",
						dataRow["id"],
						"\",\"Name\":\"",
						dataRow["GroupName"],
						"\",\"Description\":\"",
						dataRow["Description"],
						"\",\"Price\":\"",
						dataRow["Price"],
						"\","
					}));
					stringBuilder.Append("},");
				}
				DataSet list2 = new Payment_Module().GetList(0, "", "Sortid");
				foreach (object obj2 in list2.Tables[0].Rows)
				{
					DataRow dataRow2 = (DataRow)obj2;
					stringBuilder.Append("{");
					stringBuilder.Append(string.Concat(new object[]
					{
						"\"id\":\"",
						dataRow2["id"],
						"\",\"Name\":\"",
						dataRow2["ModuleName"],
						"\",\"Description\":\"",
						dataRow2["Description"],
						"\",\"Price\":\"",
						dataRow2["Price"],
						"\","
					}));
					stringBuilder.Append("},");
				}
				if (list.Tables[0].Rows.Count > 0 || list2.Tables[0].Rows.Count > 0)
				{
					stringBuilder.Remove(stringBuilder.ToString().LastIndexOf(","), 1);
				}
				stringBuilder.Append("],Total:" + (list.Tables[0].Rows.Count + list2.Tables[0].Rows.Count) + "}");
				base.Response.Write(stringBuilder.ToString());
				base.Response.End();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		// Token: 0x04000612 RID: 1554
		protected HtmlForm form1;
	}
}
