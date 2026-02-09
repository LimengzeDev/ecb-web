using System;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jk_manage
{
	// Token: 0x020001B8 RID: 440
	public class JK_Teacher_view : Page
	{
		// Token: 0x06000CBB RID: 3259 RVA: 0x00118C68 File Offset: 0x00116E68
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
			if (!string.IsNullOrEmpty(this.id) && base.Request.QueryString["Action"] == "GetData")
			{
				this.Bind();
			}
		}

		// Token: 0x06000CBC RID: 3260 RVA: 0x00118D50 File Offset: 0x00116F50
		private void Bind()
		{
			try
			{
				YunEdu.Model.JK_Manages model = new YunEdu.BLL.JK_Manages().GetModel(new Guid(this.id));
				DataSet model2 = GetRecordByPageOrder.GetModel("UserInfos", "UserID,UserNo,TName,Sex,IdCard,TeachingSubject", string.Concat(new object[]
				{
					"UserInfos.IsDelete=0 and ColumnId='",
					model.ColumnId,
					"'and UserInfos.UserId not in (select JK_UserAuthority.UserId from JK_UserAuthority where JK_ID='",
					model.JK_ID,
					"')"
				}), null);
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("{Rows:[");
				foreach (object obj in model2.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append("{");
					stringBuilder.Append("\"ID\":\"" + dataRow["UserID"] + "\",");
					stringBuilder.Append(string.Concat(new object[]
					{
						"\"No\":\"",
						dataRow["UserNo"],
						"\",\"Name\":\"",
						dataRow["TName"],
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
				if (model2.Tables[0].Rows.Count > 0)
				{
					stringBuilder.Remove(stringBuilder.ToString().LastIndexOf(","), 1);
				}
				stringBuilder.Append("],Total:" + model2.Tables[0].Rows.Count + "}");
				base.Response.Write(stringBuilder.ToString());
				base.Response.End();
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		// Token: 0x04001BAA RID: 7082
		private string id = string.Empty;

		// Token: 0x04001BAB RID: 7083
		private string strWhere = string.Empty;

		// Token: 0x04001BAC RID: 7084
		public string strName = string.Empty;

		// Token: 0x04001BAD RID: 7085
		public string strValue = string.Empty;

		// Token: 0x04001BAE RID: 7086
		protected HtmlForm form1;
	}
}
