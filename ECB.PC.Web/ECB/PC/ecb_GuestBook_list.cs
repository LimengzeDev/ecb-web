using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200002A RID: 42
	public class ecb_GuestBook_list : AdminCommonJC
	{
		// Token: 0x060000E2 RID: 226 RVA: 0x00013F94 File Offset: 0x00012194
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.Bind();
			}
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00013FB8 File Offset: 0x000121B8
		public void Bind()
		{
			string where = this.GetWhere();
			string text = " ecb_GuestBook ";
			string showField = " * ";
			string orderField = " SendTime DESC";
			bool flag = base.RoleLevel.Contains(6.ToString());
			if (flag)
			{
				this.txtSearch.Visible = true;
				text = " dbo.ecb_GuestBook a LEFT JOIN dbo.JC_StudentInfos b ON a.SendUserId=b.ID OR a.ReceiveUserId=b.ID ";
				showField = " a.*,B.StudentName ";
			}
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			DataSet list = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00014068 File Offset: 0x00012268
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = this.ddlMsgType.SelectedValue == "-1";
			if (flag)
			{
				bool flag2 = this.txtSearch.Text.Trim() != "";
				if (flag2)
				{
					stringBuilder.AppendFormat("(SendUserId='{0}'and CHARINDEX('{1}',StudentName)>0) OR (ReceiveUserId='{0}' and CHARINDEX('{1}',StudentName)>0)", base.UserId, this.txtSearch.Text);
				}
				else
				{
					stringBuilder.Append(string.Concat(new string[]
					{
						" SendUserId='",
						base.UserId,
						"' OR ReceiveUserId='",
						base.UserId,
						"'"
					}));
				}
			}
			else
			{
				bool flag3 = this.ddlMsgType.SelectedValue == "1";
				if (flag3)
				{
					stringBuilder.Append(" ReceiveUserId='" + base.UserId + "'");
					bool flag4 = this.txtSearch.Text.Trim() != "";
					if (flag4)
					{
						stringBuilder.AppendFormat(" and CHARINDEX('{0}',StudentName)>0", this.txtSearch.Text);
					}
				}
				else
				{
					bool flag5 = this.ddlMsgType.SelectedValue == "2";
					if (flag5)
					{
						stringBuilder.Append(" SendUserId='" + base.UserId + "'");
						bool flag6 = this.txtSearch.Text.Trim() != "";
						if (flag6)
						{
							stringBuilder.AppendFormat(" and CHARINDEX('{0}',StudentName)>0", this.txtSearch.Text);
						}
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x0001420C File Offset: 0x0001240C
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x0001420C File Offset: 0x0001240C
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00014218 File Offset: 0x00012418
		protected void btnDel_Click(object sender, EventArgs e)
		{
			bool flag = this.bllGuestBook.Delete(new Guid(this.hidId.Value));
			if (flag)
			{
				MessageBox.ResponseScript(this, "showMessage('true','删除成功！',1)");
				this.Bind();
			}
			else
			{
				MessageBox.ResponseScript(this, "showMessage('false','删除失败！',0)");
			}
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x0001426C File Offset: 0x0001246C
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			bool flag = e.Row.RowType == DataControlRowType.DataRow;
			if (flag)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.modelGuestBook = this.bllGuestBook.GetModel(new Guid(dataRowView["Id"].ToString()));
				bool flag2 = this.modelGuestBook != null;
				if (flag2)
				{
					Label label = (Label)e.Row.FindControl("lblSend");
					YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(this.modelGuestBook.SendUserId);
					bool flag3 = model != null;
					if (flag3)
					{
						label.Text = model.CName;
					}
					Label label2 = (Label)e.Row.FindControl("lblReceive");
					model = new YunEdu.BLL.aspnet_Membership().GetModel(this.modelGuestBook.ReceiveUserId);
					bool flag4 = model != null;
					if (flag4)
					{
						label2.Text = model.CName;
					}
					Label label3 = (Label)e.Row.FindControl("lblSendTime");
					label3.Text = this.modelGuestBook.SendTime.ToString("yyyy-MM-dd HH:mm:ss");
					Label label4 = (Label)e.Row.FindControl("lblType");
					HyperLink hyperLink = (HyperLink)e.Row.FindControl("lnkRemind");
					label4.Text = "已读";
					DataTable dataTable = new ECB.PC.BLL.xy_app_msg_receive().GetRead(this.modelGuestBook.ID).Tables[0];
					bool flag5 = dataTable.Rows.Count > 0 && dataTable.Rows[0]["isRead"].ToString() == "0";
					if (flag5)
					{
						label4.Text = "未读";
						bool flag6 = this.modelGuestBook.SendUserId == new Guid(base.UserId);
						if (flag6)
						{
							hyperLink.Visible = true;
						}
					}
				}
			}
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00014478 File Offset: 0x00012678
		protected void btnRemind_Click(object sender, EventArgs e)
		{
			this.modelGuestBook = this.bllGuestBook.GetModel(new Guid(this.hidId.Value));
			bool flag = this.modelGuestBook != null;
			if (flag)
			{
				List<ECB.PC.Model.xy_app_msg> list = new List<ECB.PC.Model.xy_app_msg>();
				List<ECB.PC.Model.xy_app_msg_receive> list2 = new List<ECB.PC.Model.xy_app_msg_receive>();
				string msg_content = "{\"content\":\"您有一条新的留言！\",\"url\":\"/htmls/app-list/guest-book.html\",\"pcUrl\":\"\"}";
				this.modelxy_app_msg = new ECB.PC.Model.xy_app_msg();
				this.modelxy_app_msg.id = Guid.NewGuid();
				this.modelxy_app_msg.cateId = "06";
				this.modelxy_app_msg.catePath = "06";
				this.modelxy_app_msg.businessId = this.modelGuestBook.ID.ToString();
				this.modelxy_app_msg.send_time = new DateTime?(DateTime.Now);
				this.modelxy_app_msg.send_userId = new Guid(base.UserId);
				this.modelxy_app_msg.msg_type = new int?(2);
				this.modelxy_app_msg.receive_type = new int?(2);
				this.modelxy_app_msg.msg_title = "留言提醒";
				this.modelxy_app_msg.msg_content = msg_content;
				this.modelxy_app_msg.receive_num = new int?(1);
				list.Add(this.modelxy_app_msg);
				this.modelxy_app_msg_receive = new ECB.PC.Model.xy_app_msg_receive();
				this.modelxy_app_msg_receive.msgId = this.modelxy_app_msg.id;
				this.modelxy_app_msg_receive.cateId = this.modelxy_app_msg.cateId;
				this.modelxy_app_msg_receive.catePath = this.modelxy_app_msg.catePath;
				this.modelxy_app_msg_receive.userId = this.modelGuestBook.ReceiveUserId;
				this.modelxy_app_msg_receive.msg_title = this.modelxy_app_msg.msg_title;
				this.modelxy_app_msg_receive.msg_content = this.modelxy_app_msg.msg_content;
				this.modelxy_app_msg_receive.send_time = this.modelxy_app_msg.send_time;
				list2.Add(this.modelxy_app_msg_receive);
				bool flag2 = this.bllxy_app_msg_receive.Addappmsg(list, list2);
				if (flag2)
				{
					MessageBox.ResponseScript(this, "showMessage('true','提醒成功！',1)");
				}
			}
		}

		// Token: 0x0400024B RID: 587
		private ECB.PC.Model.ecb_GuestBook modelGuestBook = new ECB.PC.Model.ecb_GuestBook();

		// Token: 0x0400024C RID: 588
		private ECB.PC.BLL.ecb_GuestBook bllGuestBook = new ECB.PC.BLL.ecb_GuestBook();

		// Token: 0x0400024D RID: 589
		private ECB.PC.Model.xy_app_msg modelxy_app_msg = new ECB.PC.Model.xy_app_msg();

		// Token: 0x0400024E RID: 590
		private ECB.PC.BLL.xy_app_msg bllxy_app_msg = new ECB.PC.BLL.xy_app_msg();

		// Token: 0x0400024F RID: 591
		private ECB.PC.Model.xy_app_msg_receive modelxy_app_msg_receive = new ECB.PC.Model.xy_app_msg_receive();

		// Token: 0x04000250 RID: 592
		private ECB.PC.BLL.xy_app_msg_receive bllxy_app_msg_receive = new ECB.PC.BLL.xy_app_msg_receive();

		// Token: 0x04000251 RID: 593
		protected HtmlForm form1;

		// Token: 0x04000252 RID: 594
		protected Panel pnlButtons;

		// Token: 0x04000253 RID: 595
		protected DropDownList ddlMsgType;

		// Token: 0x04000254 RID: 596
		protected TextBox txtSearch;

		// Token: 0x04000255 RID: 597
		protected Button btnSearch;

		// Token: 0x04000256 RID: 598
		protected HtmlInputButton btnAdd;

		// Token: 0x04000257 RID: 599
		protected Button btnDel;

		// Token: 0x04000258 RID: 600
		protected HiddenField hidId;

		// Token: 0x04000259 RID: 601
		protected Button btnRemind;

		// Token: 0x0400025A RID: 602
		protected GridView gvInfo;

		// Token: 0x0400025B RID: 603
		protected Panel pnlPage;

		// Token: 0x0400025C RID: 604
		protected AspNetPager AspNetPager1;
	}
}
