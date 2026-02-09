using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.DBUtility;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000134 RID: 308
	public class JC_ImportMobilePhone : Page
	{
		// Token: 0x0600086E RID: 2158 RVA: 0x000B9138 File Offset: 0x000B7338
		protected void Page_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x0600086F RID: 2159 RVA: 0x000B913C File Offset: 0x000B733C
		protected void btnImport_Click(object sender, EventArgs e)
		{
			DataSet listByVW = GetRecordByPageOrder.GetListByVW("JC_StudentInfos", 0, "ID UserId,TelPhone MobilePhone", "TelPhone is not null and len(TelPhone)=11", "", null);
			this.Import(listByVW, "学生");
			listByVW = GetRecordByPageOrder.GetListByVW("JC_FamilyInfos", 0, "UserId,TelPhone MobilePhone", "UserId is not null and TelPhone is not null and len(TelPhone)=11", "", null);
			this.Import(listByVW, "家长");
			listByVW = GetRecordByPageOrder.GetListByVW("UserInfos", 0, "UserId,MobilePhone MobilePhone", "MobilePhone is not null", "", null);
			this.Import(listByVW, "教师");
			listByVW = GetRecordByPageOrder.GetListByVW("BM_Areas", 0, "UserId,Phone MobilePhone", "Phone is not null and LEN(Phone)=11", "", null);
			this.Import(listByVW, "机构");
		}

		// Token: 0x06000870 RID: 2160 RVA: 0x000B91F4 File Offset: 0x000B73F4
		private void Import(DataSet dsData, string type)
		{
			Regex regex = new Regex("^(0|86|17951)?(13[0-9]|15[012356789]|18[0-9]|14[57])[0-9]{8}$");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MobilePhone", SqlDbType.NVarChar, 50),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			string sql = "update aspnet_Membership set MobilePhone=@MobilePhone where UserId=@UserId";
			int num = 0;
			if (dsData != null && dsData.Tables.Count > 0 && dsData.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in dsData.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					try
					{
						string text = string.Empty;
						if (type == "教师")
						{
							text = DESEncrypt.Decrypt(dataRow["MobilePhone"].ToString());
						}
						else
						{
							text = dataRow["MobilePhone"].ToString();
						}
						if (regex.IsMatch(text))
						{
							text = DESEncrypt.Encrypt(text);
						}
						else
						{
							text = null;
						}
						array[0].Value = text;
						array[1].Value = new Guid(dataRow["UserId"].ToString());
						int num2 = GetRecordByPageOrder.ExeSql(sql, array, DbHelperSQL.CommonConnection);
						if (num2 == 1)
						{
							base.ClientScript.RegisterStartupScript(base.GetType(), "count", string.Concat(new string[]
							{
								"<script>Count('",
								num.ToString(),
								"','",
								type,
								"');</script>"
							}));
						}
					}
					catch (Exception)
					{
						throw;
					}
				}
			}
		}

		// Token: 0x04000FE7 RID: 4071
		protected HtmlForm form1;

		// Token: 0x04000FE8 RID: 4072
		protected Button btnImport;

		// Token: 0x04000FE9 RID: 4073
		protected Label lblInfo;
	}
}
