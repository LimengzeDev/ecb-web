using System;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x020001A3 RID: 419
	public class JC_Teacher_view : Page
	{
		// Token: 0x06000C1E RID: 3102 RVA: 0x0010892C File Offset: 0x00106B2C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["ID"] != null)
			{
				this.id = base.Request.QueryString["ID"].ToString();
			}
			if (base.Request.QueryString["NAME"] != null)
			{
				this.strName = base.Request.QueryString["name"].ToString();
			}
			if (base.Request.QueryString["VALUE"] != null)
			{
				this.strValue = base.Request.QueryString["value"].ToString();
			}
			if (base.Request.QueryString["IsCheck"] != null)
			{
				this.strIsCheck = base.Request.QueryString["IsCheck"].ToString();
			}
			if (this.id != string.Empty)
			{
				this.Bind();
			}
		}

		// Token: 0x06000C1F RID: 3103 RVA: 0x00108A30 File Offset: 0x00106C30
		private void Bind()
		{
			this.strWhere = "IsDelete=0 and ColumnId='" + this.id + "' ";
			DataSet model = GetRecordByPageOrder.GetModel("UserInfos", "UserNo,TName,Sex,IdCard,TeachingSubject", this.strWhere, null);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{Rows:[");
			foreach (object obj in model.Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				stringBuilder.Append("{");
				stringBuilder.Append(string.Concat(new object[]
				{
					"\"No\":\"",
					dataRow["UserNo"],
					"\",\"Name\":\"",
					dataRow["TName"].ToString().Trim(),
					"\","
				}));
				stringBuilder.Append("\"Sex\":\"" + dataRow["Sex"] + "\",");
				if (dataRow["IdCard"] != null && dataRow["IdCard"].ToString() != string.Empty)
				{
					stringBuilder.Append("\"IdCard\":\"" + DESEncrypt.Decrypt(dataRow["IdCard"].ToString()) + "\",");
				}
				stringBuilder.Append("\"Subject\":\"" + dataRow["TeachingSubject"] + "\"");
				stringBuilder.Append("},");
			}
			if (model.Tables[0].Rows.Count > 0)
			{
				stringBuilder.Remove(stringBuilder.ToString().LastIndexOf(","), 1);
			}
			stringBuilder.Append("],Total:" + model.Tables[0].Rows.Count + "}");
			this.strData = stringBuilder.ToString();
		}

		// Token: 0x040019D1 RID: 6609
		private string id = string.Empty;

		// Token: 0x040019D2 RID: 6610
		private string strWhere = string.Empty;

		// Token: 0x040019D3 RID: 6611
		public string strName = string.Empty;

		// Token: 0x040019D4 RID: 6612
		public string strValue = string.Empty;

		// Token: 0x040019D5 RID: 6613
		public string strIsCheck = "0";

		// Token: 0x040019D6 RID: 6614
		public string strData = string.Empty;

		// Token: 0x040019D7 RID: 6615
		protected HtmlForm form1;
	}
}
