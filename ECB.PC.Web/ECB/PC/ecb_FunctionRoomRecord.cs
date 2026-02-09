using System;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.BLL;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000020 RID: 32
	public class ecb_FunctionRoomRecord : Page
	{
		// Token: 0x060000A6 RID: 166 RVA: 0x0000EA28 File Offset: 0x0000CC28
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !string.IsNullOrEmpty(base.Request.QueryString["id"]);
			if (flag)
			{
				Guid.TryParse(base.Request.QueryString["id"], out this.Id);
			}
			bool flag2 = !base.IsPostBack;
			if (flag2)
			{
				this.Bind();
			}
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x0000EA90 File Offset: 0x0000CC90
		public void Bind()
		{
			StringBuilder stringBuilder = new StringBuilder();
			this.modelRoom = this.bllRoom.GetModel(this.Id);
			bool flag = this.modelRoom != null;
			if (flag)
			{
				this.lblTitle.Text = this.modelRoom.RoomName + "的使用记录";
				ECB.PC.BLL.ecb_FunctionSubject ecb_FunctionSubject = new ECB.PC.BLL.ecb_FunctionSubject();
				string str = " RoomId='";
				Guid id = this.Id;
				DataTable dataTable = ecb_FunctionSubject.GetRecordList(str + id.ToString() + "' ").Tables[0];
				bool flag2 = dataTable.Rows.Count > 0;
				if (flag2)
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						stringBuilder.Append("<tr>");
						StringBuilder stringBuilder2 = stringBuilder;
						string str2 = "<td style='text-align: left;'>";
						object obj2 = dataRow["ClassName"];
						stringBuilder2.Append(str2 + ((obj2 != null) ? obj2.ToString() : null) + "</td>");
						stringBuilder.Append(string.Concat(new string[]
						{
							"<td style='text-align: center;'>",
							Convert.ToDateTime(dataRow["StaTime"].ToString()).ToString("yyyy年MM月dd日"),
							"    ",
							this.GetDayWeek(Convert.ToInt32(dataRow["WeekDay"].ToString())),
							"   第",
							dataRow["Number"].ToString(),
							"节课</td>"
						}));
						bool flag3 = !string.IsNullOrEmpty(dataRow["DictText"].ToString());
						if (flag3)
						{
							StringBuilder stringBuilder3 = stringBuilder;
							string str3 = "<td style='text-align: left;'>";
							object obj3 = dataRow["DictText"];
							stringBuilder3.Append(str3 + ((obj3 != null) ? obj3.ToString() : null) + "</td>");
						}
						else
						{
							bool flag4 = dataRow["SubjectCode"].ToString() == "CM";
							if (flag4)
							{
								stringBuilder.Append("<td style='text-align: left;'>班会</td>");
							}
						}
						YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(new Guid(dataRow["CreateUserId"].ToString()));
						bool flag5 = model != null;
						if (flag5)
						{
							stringBuilder.Append("<td style='text-align: left;'>" + model.CName + "</td>");
						}
						stringBuilder.Append("<td style='text-align: center;'>" + Convert.ToDateTime(dataRow["CreateTime"].ToString()).ToString("yyyy-MM-dd HH:mm") + "</td>");
						stringBuilder.Append("</tr>");
					}
				}
				this.Items.InnerHtml = stringBuilder.ToString();
			}
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x0000ED90 File Offset: 0x0000CF90
		private string GetDayWeek(int n)
		{
			string result = string.Empty;
			switch (n)
			{
			case 0:
				result = "星期日";
				break;
			case 1:
				result = "星期一";
				break;
			case 2:
				result = "星期二";
				break;
			case 3:
				result = "星期三";
				break;
			case 4:
				result = "星期四";
				break;
			case 5:
				result = "星期五";
				break;
			case 6:
				result = "星期六";
				break;
			case 7:
				result = "星期日";
				break;
			default:
				result = "";
				break;
			}
			return result;
		}

		// Token: 0x040001BB RID: 443
		public Guid Id = Guid.Empty;

		// Token: 0x040001BC RID: 444
		private ECB.PC.BLL.ecb_FunctionRoom bllRoom = new ECB.PC.BLL.ecb_FunctionRoom();

		// Token: 0x040001BD RID: 445
		private ECB.PC.Model.ecb_FunctionRoom modelRoom = new ECB.PC.Model.ecb_FunctionRoom();

		// Token: 0x040001BE RID: 446
		protected HtmlForm form1;

		// Token: 0x040001BF RID: 447
		protected Label lblTitle;

		// Token: 0x040001C0 RID: 448
		protected new HtmlGenericControl Items;
	}
}
