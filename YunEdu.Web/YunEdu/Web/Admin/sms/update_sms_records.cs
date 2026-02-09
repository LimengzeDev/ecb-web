using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web.Admin.sms
{
	// Token: 0x0200009A RID: 154
	public class update_sms_records : Page
	{
		// Token: 0x060003BB RID: 955 RVA: 0x00042D29 File Offset: 0x00040F29
		protected void Page_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x060003BC RID: 956 RVA: 0x00042D2C File Offset: 0x00040F2C
		protected void btnUpdate_Click(object sender, EventArgs e)
		{
			YunEdu.BLL.SMS_Records sms_Records = new YunEdu.BLL.SMS_Records();
			YunEdu.BLL.SMS_Records_Detail sms_Records_Detail = new YunEdu.BLL.SMS_Records_Detail();
			DataSet allList = sms_Records.GetAllList();
			foreach (object obj in allList.Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (dataRow["ReceiveUsers"] != null && !string.IsNullOrEmpty(dataRow["ReceiveUsers"].ToString()))
				{
					string text = dataRow["ReceiveUsers"].ToString();
					if (!text.Contains("["))
					{
						text = "[" + text + "]";
					}
					else
					{
						text = text.Replace("\\", "").Replace("\"{", "{").Replace("}\"", "}");
					}
					List<update_sms_records.receiverUser> list = JsonConvert.DeserializeObject<List<update_sms_records.receiverUser>>(text);
					foreach (update_sms_records.receiverUser receiverUser in list)
					{
						YunEdu.Model.SMS_Records_Detail sms_Records_Detail2 = new YunEdu.Model.SMS_Records_Detail();
						sms_Records_Detail2.ColumnId = new int?(int.Parse(dataRow["ColumnId"].ToString()));
						sms_Records_Detail2.ColumnPath = dataRow["ColumnPath"].ToString();
						if (string.IsNullOrEmpty(receiverUser.Name))
						{
							sms_Records_Detail2.Name = "自选用户";
						}
						else
						{
							sms_Records_Detail2.Name = receiverUser.Name;
						}
						sms_Records_Detail2.Phone = receiverUser.Phone;
						sms_Records_Detail2.RecordId = new Guid(dataRow["Id"].ToString());
						sms_Records_Detail2.SendContent = dataRow["SendContent"].ToString();
						sms_Records_Detail2.SendStatus = new int?(int.Parse(dataRow["SendStatus"].ToString()));
						if (string.IsNullOrEmpty(receiverUser.UserId))
						{
							sms_Records_Detail2.UserId = Guid.Empty;
						}
						else
						{
							sms_Records_Detail2.UserId = new Guid(receiverUser.UserId);
						}
						sms_Records_Detail.Add(sms_Records_Detail2);
					}
				}
			}
		}

		// Token: 0x04000798 RID: 1944
		protected HtmlForm form1;

		// Token: 0x04000799 RID: 1945
		protected Button btnUpdate;

		// Token: 0x0200009B RID: 155
		private class receiverUser
		{
			// Token: 0x17000029 RID: 41
			// (get) Token: 0x060003BE RID: 958 RVA: 0x00042FA4 File Offset: 0x000411A4
			// (set) Token: 0x060003BF RID: 959 RVA: 0x00042FAC File Offset: 0x000411AC
			public string UserId { get; set; }

			// Token: 0x1700002A RID: 42
			// (get) Token: 0x060003C0 RID: 960 RVA: 0x00042FB5 File Offset: 0x000411B5
			// (set) Token: 0x060003C1 RID: 961 RVA: 0x00042FBD File Offset: 0x000411BD
			public string Phone { get; set; }

			// Token: 0x1700002B RID: 43
			// (get) Token: 0x060003C2 RID: 962 RVA: 0x00042FC6 File Offset: 0x000411C6
			// (set) Token: 0x060003C3 RID: 963 RVA: 0x00042FCE File Offset: 0x000411CE
			public string Name { get; set; }
		}
	}
}
