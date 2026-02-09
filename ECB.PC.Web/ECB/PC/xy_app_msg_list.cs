using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x020000A0 RID: 160
	public class xy_app_msg_list : AdminCommonJC
	{
		// Token: 0x0600041C RID: 1052 RVA: 0x000542FC File Offset: 0x000524FC
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.BindDDL();
				this.Binddata();
			}
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x00054328 File Offset: 0x00052528
		private void Binddata()
		{
			string strWhere = this.strWhere();
			string text = "xy_app_msg_receive a LEFT JOIN xy_app_msg_cate b ON a.cateId = b.id left join aspnet_Membership c on a.userId=c.UserId";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, strWhere, null);
			DataTable dataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.name,c.CName", strWhere, "a.send_time DESC", null).Tables[0];
			this.gvInfo.DataSource = dataSource;
			this.gvInfo.DataBind();
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x000543A4 File Offset: 0x000525A4
		public void BindDDL()
		{
			ECB.PC.BLL.xy_app_msg_cate xy_app_msg_cate = new ECB.PC.BLL.xy_app_msg_cate();
			DataTable dt = xy_app_msg_cate.GetList(" 1=1 ORDER BY OrderId ").Tables[0];
			GetRecordByPageOrder.BindDropDownList(this.ddlType, dt, "", "name", "id", "请选择", "");
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x000543F8 File Offset: 0x000525F8
		private string strWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("1=1 ");
			bool flag = this.txtKeywords.Text.Trim() != "";
			if (flag)
			{
				stringBuilder.AppendFormat(" and ( charindex('{0}',msg_title)>0 or charindex('{0}',msg_content)>0)", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			bool flag2 = this.txtBeginTime.Text != "";
			if (flag2)
			{
				stringBuilder.Append(" and  send_time>='" + Convert.ToDateTime(this.txtBeginTime.Text).AddDays(-1.0).ToString("yyyy-MM-dd 23:59:59") + "'");
			}
			bool flag3 = this.txtEndTime.Text != "";
			if (flag3)
			{
				stringBuilder.Append(" and  send_time<='" + Convert.ToDateTime(this.txtEndTime.Text).ToString("yyyy-MM-dd 23:59:59") + "'");
			}
			bool flag4 = this.ddlType.SelectedValue != "";
			if (flag4)
			{
				stringBuilder.Append(" and  cateId='" + this.ddlType.SelectedValue + "'");
			}
			bool flag5 = this.ddlIsRead.SelectedValue != "";
			if (flag5)
			{
				stringBuilder.Append(" and  isRead='" + this.ddlIsRead.SelectedValue + "'");
			}
			bool flag6 = this.ddlSend.SelectedValue != "";
			if (flag6)
			{
				bool flag7 = this.ddlSend.SelectedValue == "0";
				if (flag7)
				{
					stringBuilder.Append(" and gt_result is null");
				}
				bool flag8 = this.ddlSend.SelectedValue == "1";
				if (flag8)
				{
					stringBuilder.Append(" and (gt_result ='[0]' or gt_result='ok')");
				}
				bool flag9 = this.ddlSend.SelectedValue == "2";
				if (flag9)
				{
					stringBuilder.Append(" and gt_result is not null and gt_result !='[0]' and gt_result!='ok'");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x00054624 File Offset: 0x00052824
		public string getImage(int Value)
		{
			string result = "false";
			bool flag = Value == 1;
			if (flag)
			{
				result = "true";
			}
			return result;
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x0005464D File Offset: 0x0005284D
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Binddata();
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x0005464D File Offset: 0x0005284D
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Binddata();
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x00054658 File Offset: 0x00052858
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			bool flag = e.Row.RowType == DataControlRowType.DataRow;
			if (flag)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.model_msgrecive = this.bll_msgrecive.GetModel(new Guid(dataRowView["Id"].ToString()));
				bool flag2 = this.model_msgrecive != null;
				if (flag2)
				{
					Label label = (Label)e.Row.FindControl("lblcontent");
					bool flag3 = this.model_msgrecive.msg_content != "";
					if (flag3)
					{
						string text = "";
						try
						{
							JObject jobject = (JObject)JsonConvert.DeserializeObject(this.model_msgrecive.msg_content);
							foreach (KeyValuePair<string, JToken> keyValuePair in jobject)
							{
								bool flag4 = keyValuePair.Key == "content";
								if (flag4)
								{
									text += keyValuePair.Value.ToString().Replace("</br>", "");
								}
								bool flag5 = keyValuePair.Key == "status";
								if (flag5)
								{
									text = text + "，" + keyValuePair.Value.ToString();
								}
							}
						}
						catch (Exception)
						{
							text = this.model_msgrecive.msg_content;
						}
						label.Text = ((text.Length > 200) ? (text.Substring(0, 200) + "...") : text);
						label.ToolTip = text;
					}
					bool flag6 = !string.IsNullOrEmpty(this.model_msgrecive.send_time.ToString());
					if (flag6)
					{
						Label label2 = (Label)e.Row.FindControl("lblSendTime");
						label2.Text = Convert.ToDateTime(this.model_msgrecive.send_time).ToString("yyyy-MM-dd HH:mm");
					}
					bool flag7 = !string.IsNullOrEmpty(this.model_msgrecive.read_time.ToString());
					if (flag7)
					{
						Label label3 = (Label)e.Row.FindControl("lblReadTime");
						label3.Text = Convert.ToDateTime(this.model_msgrecive.read_time).ToString("yyyy-MM-dd HH:mm");
					}
					Label label4 = (Label)e.Row.FindControl("lblSend");
					bool flag8 = !string.IsNullOrEmpty(this.model_msgrecive.gt_result);
					if (flag8)
					{
						bool flag9 = this.model_msgrecive.gt_result == "[0]" || this.model_msgrecive.gt_result == "ok";
						if (flag9)
						{
							label4.Text = "发送成功";
						}
						else
						{
							label4.Text = "发送失败";
							Label label5 = (Label)e.Row.FindControl("lblSendResult");
							label5.Text = ((this.model_msgrecive.gt_result.Length > 13) ? (this.model_msgrecive.gt_result.Substring(0, 13) + "...") : this.model_msgrecive.gt_result);
							label5.ToolTip = this.model_msgrecive.gt_result;
						}
					}
					else
					{
						label4.Text = "未发送";
					}
				}
			}
		}

		// Token: 0x04000933 RID: 2355
		private ECB.PC.Model.xy_app_msg_receive model_msgrecive = new ECB.PC.Model.xy_app_msg_receive();

		// Token: 0x04000934 RID: 2356
		private ECB.PC.BLL.xy_app_msg_receive bll_msgrecive = new ECB.PC.BLL.xy_app_msg_receive();

		// Token: 0x04000935 RID: 2357
		protected HtmlForm form1;

		// Token: 0x04000936 RID: 2358
		protected Panel pnlAdminTop;

		// Token: 0x04000937 RID: 2359
		protected DropDownList ddlType;

		// Token: 0x04000938 RID: 2360
		protected DropDownList ddlIsRead;

		// Token: 0x04000939 RID: 2361
		protected DropDownList ddlSend;

		// Token: 0x0400093A RID: 2362
		protected TextBox txtBeginTime;

		// Token: 0x0400093B RID: 2363
		protected TextBox txtEndTime;

		// Token: 0x0400093C RID: 2364
		protected TextBox txtKeywords;

		// Token: 0x0400093D RID: 2365
		protected Button btnSearch;

		// Token: 0x0400093E RID: 2366
		protected GridView gvInfo;

		// Token: 0x0400093F RID: 2367
		protected AspNetPager AspNetPager1;
	}
}
