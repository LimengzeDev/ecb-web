using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;

namespace YunEdu.Web.Ajax
{
	// Token: 0x020001E8 RID: 488
	public class GetUserInfo : UserCommon
	{
		// Token: 0x06000E39 RID: 3641 RVA: 0x0012B4C8 File Offset: 0x001296C8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["userid"] != null)
			{
				this._userId = base.Request.QueryString["userid"].ToString();
			}
			if (this._userId.ToLower().Equals(base.MyUser.ProviderUserKey.ToString().ToLower()))
			{
				this._strWhere = this._strWhere + " and userid='" + this._userId + "'";
				new StringBuilder();
				DataTable dataTable = GetRecordByPageOrder.GetListByVW("userinfos", 0, "*", this._strWhere, "userId asc", null).Tables[0];
				DataTable dataTable2 = new DataTable();
				foreach (object obj in dataTable.Columns)
				{
					DataColumn dataColumn = (DataColumn)obj;
					dataTable2.Columns.Add(dataColumn.ColumnName);
				}
				foreach (object obj2 in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj2;
					DataRow dataRow2 = dataTable2.NewRow();
					int num = 0;
					foreach (object obj3 in dataTable.Columns)
					{
						DataColumn dataColumn2 = (DataColumn)obj3;
						dataRow2[dataColumn2.ColumnName] = dataRow[dataColumn2.ColumnName].ToString();
						num++;
					}
					try
					{
						dataRow2["IdCard"] = DESEncrypt.Decrypt(dataRow["IdCard"].ToString());
					}
					catch (Exception)
					{
						dataRow2["IdCard"] = "";
					}
					try
					{
						dataRow2["MobilePhone"] = DESEncrypt.Decrypt(dataRow["MobilePhone"].ToString());
					}
					catch (Exception)
					{
						dataRow2["MobilePhone"] = "";
					}
					try
					{
						dataRow2["Email"] = DESEncrypt.Decrypt(dataRow["Email"].ToString());
					}
					catch (Exception)
					{
						dataRow2["Email"] = "";
					}
					dataTable2.Rows.Add(dataRow2);
				}
				string s = JsonConvert.SerializeObject(dataTable2, new JsonConverter[]
				{
					new DataTableConverter()
				});
				base.Response.Clear();
				base.Response.Write(s);
				base.Response.End();
				return;
			}
			base.Response.Clear();
			base.Response.Write("");
			base.Response.End();
		}

		// Token: 0x04001E2F RID: 7727
		private string _strWhere = " 1=1 ";

		// Token: 0x04001E30 RID: 7728
		private string _userId = Guid.Empty.ToString();

		// Token: 0x04001E31 RID: 7729
		protected HtmlForm form1;
	}
}
