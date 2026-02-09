using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Model;
using YunEdu.Authority;
using YunEdu.Common.DEncrypt;

namespace OA.Web.oa.Admin.Mail
{
	// Token: 0x02000077 RID: 119
	public class mail_content_display : AdminCommonJC
	{
		// Token: 0x060002B6 RID: 694 RVA: 0x000367A4 File Offset: 0x000349A4
		protected void Page_Load(object sender, EventArgs e)
		{
			this.mailid = base.Request.QueryString["id"];
			if (!string.IsNullOrEmpty(base.Request.QueryString["redirect_url"]))
			{
				this._encript_redirec_url = base.Request.QueryString["redirect_url"];
				this._redirect_url = DESEncrypt.Decrypt(base.Request.QueryString["redirect_url"]);
			}
			if (!base.IsPostBack)
			{
				this.hdUserName.Value = base.UserName;
				this.DefaultDataBound();
			}
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x00036844 File Offset: 0x00034A44
		private void DefaultDataBound()
		{
			if (base.Request.QueryString["id"] != null)
			{
				this.modelmailinfo = this.bllmailinfo.GetModel(new Guid(this.mailid));
				this.lblTopic.Text = this.modelmailinfo.MailTitle;
				this.lblSender.Text = this.bllUsers.GetCName(this.modelmailinfo.SenderID);
				this.lblTime.Text = this.modelmailinfo.SendTime.ToString();
				DataSet list = this.bllmailreceive.GetList("MailID='" + this.mailid + "'");
				this.lblReceiver.Text = "";
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					Label label = this.lblReceiver;
					label.Text = label.Text + this.bllUsers.GetCName(new Guid(dataRow["ReceiverID"].ToString())) + ";";
				}
				if (this.modelmailinfo.SenderID.ToString() != base.UserId)
				{
					this.divWriteArea.Visible = (this.divWriteArea1.Visible = true);
					this.divAgain.Visible = false;
					if (list != null && list.Tables.Count != 0 && list.Tables[0].Rows.Count > 1)
					{
						this.lblResponse.Text = "快捷回复给所有人";
					}
					else
					{
						this.lblResponse.Text = "快捷回复给 " + this.bllUsers.GetCName(this.modelmailinfo.SenderID);
					}
					if (this.modelmailinfo.IsReceipt)
					{
						this.modelmailreceive = this.bllmailreceive.GetModelByMail(this.mailid, base.UserId);
						this.divReceipt.Visible = !this.modelmailreceive.IsReceipt;
					}
					else
					{
						this.divReceipt.Visible = false;
					}
				}
				else
				{
					this.divWriteArea.Visible = (this.divWriteArea1.Visible = false);
					this.divAgain.Visible = true;
				}
				this.Literal1.Text = this.modelmailinfo.MailContent;
				if (this.modelmailinfo.IsFiles)
				{
					this.files.Visible = true;
					this.attachment.Visible = true;
					DataSet list2 = this.bllFiles.GetList("MailID='" + this.mailid + "'");
					string path = list2.Tables[0].Rows[0]["FilePath"].ToString();
					string fileName = Path.GetFileName(path);
					int count = GetRecordByPageOrder.GetCount("OA_Files", "MailID='" + this.mailid + "'");
					this.lblFileCount.Text = count.ToString();
					this.lblCount.Text = count.ToString();
					this.rptFiles.DataSource = list2.Tables[0];
					this.rptFiles.DataBind();
					this.lblFileFirstName.Text = fileName;
				}
				else
				{
					this.files.Visible = false;
					this.attachment.Visible = false;
				}
				DataTable dataTable = this.bllmailreceive.GetList(string.Concat(new string[]
				{
					"MailID='",
					this.mailid,
					"' and ReceiverID='",
					base.UserId,
					"'"
				})).Tables[0];
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					this.modelmailreceive = this.bllmailreceive.GetModel(int.Parse(dataTable.Rows[0]["ReceiveId"].ToString()));
					if (!this.modelmailreceive.IsRead)
					{
						this.modelmailreceive.IsRead = true;
						this.modelmailreceive.ReadTime = new DateTime?(DateTime.Now);
						this.bllmailreceive.Update(this.modelmailreceive);
					}
				}
				this.bllMessageRead.ReadMessage(CodeTable.MessageType.you_jian, base.Request.QueryString["id"], new Guid(base.UserId));
			}
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x00036D00 File Offset: 0x00034F00
		private void DownLoadFile(string customerFileName, string filePath, string fileType)
		{
			FileInfo fileInfo = new FileInfo(filePath);
			if (fileInfo.Exists)
			{
				byte[] buffer = new byte[102400L];
				base.Response.Clear();
				FileStream fileStream = System.IO.File.OpenRead(filePath);
				long num = fileStream.Length;
				if (fileType.Trim() != "")
				{
					base.Response.ContentType = fileType;
				}
				else
				{
					base.Response.ContentType = "application/octet-stream";
				}
				base.Response.AddHeader("Content-Disposition", "attachment; filename=" + HttpUtility.UrlEncode(customerFileName));
				while (num > 0L && base.Response.IsClientConnected)
				{
					int num2 = fileStream.Read(buffer, 0, Convert.ToInt32(102400L));
					base.Response.OutputStream.Write(buffer, 0, num2);
					base.Response.Flush();
					num -= (long)num2;
				}
				base.Response.Close();
			}
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x00036DF0 File Offset: 0x00034FF0
		protected void rptFiles_ItemDataBound(object sender, RepeaterItemEventArgs e)
		{
			if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
			{
				DataRowView dataRowView = (DataRowView)e.Item.DataItem;
				Label label = e.Item.FindControl("lblFileName") as Label;
				Label label2 = e.Item.FindControl("lblFileSize") as Label;
				HiddenField hiddenField = e.Item.FindControl("hfFileId") as HiddenField;
				hiddenField.Value = dataRowView["FileID"].ToString();
				string path = dataRowView["FilePath"].ToString();
				string fileName = Path.GetFileName(path);
				string text = dataRowView["FileSize"].ToString();
				if (int.Parse(text) > 1024)
				{
					text = (int.Parse(text) / 1024).ToString() + "M";
				}
				else
				{
					text += "K";
				}
				label.Text = fileName;
				label2.Text = text;
			}
		}

		// Token: 0x060002BA RID: 698 RVA: 0x00036F04 File Offset: 0x00035104
		protected void rptFiles_ItemCreated(object sender, RepeaterItemEventArgs e)
		{
			if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
			{
				LinkButton linkButton = e.Item.FindControl("lblDown") as LinkButton;
				if (linkButton != null)
				{
					linkButton.CommandArgument = e.Item.ItemIndex.ToString();
					linkButton.CommandName = "down";
				}
			}
		}

		// Token: 0x060002BB RID: 699 RVA: 0x00036F6C File Offset: 0x0003516C
		protected void rptFiles_ItemCommand(object source, RepeaterCommandEventArgs e)
		{
			if (e.CommandName == "down")
			{
				HiddenField hiddenField = e.Item.FindControl("hfFileId") as HiddenField;
				OA.Model.OA_Files model = this.bllFiles.GetModel(int.Parse(hiddenField.Value));
				if (model != null)
				{
					this.DownLoadFile(model.FilePath.Substring(model.FilePath.LastIndexOf('/') + 1), base.Server.MapPath(model.FilePath), "");
					return;
				}
				MessageBox.Show(this, "下载失败！");
			}
		}

		// Token: 0x060002BC RID: 700 RVA: 0x00037000 File Offset: 0x00035200
		protected void lbtnDownAllFiles_Click(object sender, EventArgs e)
		{
			if (base.Request.QueryString["id"] != null)
			{
				DataSet list = this.bllFiles.GetList("MailID='" + this.mailid + "'");
				if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
				{
					foreach (object obj in list.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (dataRow["FilePath"] != null)
						{
							string text = dataRow["FilePath"].ToString();
							this.DownLoadFile(text.Substring(text.LastIndexOf('/') + 1), base.Server.MapPath(text), "");
						}
						else
						{
							MessageBox.Show(this, "下载失败！");
						}
					}
				}
			}
		}

		// Token: 0x060002BD RID: 701 RVA: 0x00037120 File Offset: 0x00035320
		protected void btnReturn_Click(object sender, EventArgs e)
		{
			base.Response.Redirect(this._redirect_url);
		}

		// Token: 0x060002BE RID: 702 RVA: 0x00037134 File Offset: 0x00035334
		protected void btnSend_Click(object sender, EventArgs e)
		{
			if (base.Request.QueryString["id"] != null)
			{
				if (this.txtContent.Value.Trim() != string.Empty)
				{
					this.modelmailinfo = this.bllmailinfo.GetModel(new Guid(this.mailid));
					string text = "<b style=\"font-weight:bold\">发送人：</b>" + this.bllUsers.GetCName(this.modelmailinfo.SenderID) + "<br />";
					string text2 = "<b style=\"font-weight:bold\">发送时间：</b>" + this.modelmailinfo.SendTime.ToString() + "<br />";
					DataSet list = this.bllmailreceive.GetList("MailID='" + this.mailid + "'");
					string text3 = "<b style=\"font-weight:bold\">接收人：</b>";
					foreach (object obj in list.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						text3 = text3 + this.bllUsers.GetCName(new Guid(dataRow["ReceiverID"].ToString())) + ";";
					}
					text3 += "<br />";
					string text4 = "<b style=\"font-weight:bold\">主题：</b>" + this.modelmailinfo.MailTitle + "<br />";
					string mailContent = this.modelmailinfo.MailContent;
					string value = this.txtContent.Value;
					string mailContent2 = string.Concat(new string[]
					{
						"<div>",
						value,
						"<br /><br /><br />------------------ 原始邮件 ------------------<br />",
						text,
						text2,
						text3,
						text4,
						"<br />",
						mailContent,
						"<br /></div>"
					});
					string mailTitle = "回复：" + this.modelmailinfo.MailTitle;
					string userId = base.UserId;
					this.modelmailinfo.SenderID.ToString();
					string g = Guid.NewGuid().ToString();
					this.modelmailinfo.MailID = new Guid(g);
					this.modelmailinfo.SenderID = new Guid(userId);
					this.modelmailinfo.MailTitle = mailTitle;
					this.modelmailinfo.SendTime = new DateTime?(DateTime.Now);
					this.modelmailinfo.MailContent = mailContent2;
					this.modelmailinfo.ColumnID = new int?(base.modelAreaUser.ColumnID);
					this.modelmailinfo.ColumnPath = base.modelAreaUser.ColumnPath;
					List<OA.Model.JC_Department> modelByUserId = this.bllDept.GetModelByUserId(new Guid(base.UserId));
					if (modelByUserId != null && modelByUserId.Count > 0)
					{
						this.modelmailreceive.DeptID = new int?(modelByUserId[0].ID);
					}
					this.bllmailinfo.Add(this.modelmailinfo);
					this.modelmailinfo = this.bllmailinfo.GetModel(new Guid(this.mailid));
					List<OA.Model.OA_MailReceive> modelList = this.bllmailreceive.GetModelList("MailId='" + this.modelmailinfo.MailID + "'");
					if (modelList != null)
					{
						foreach (OA.Model.OA_MailReceive oa_MailReceive in modelList)
						{
							if (oa_MailReceive.ReceiverID.ToString() != base.UserId)
							{
								this.modelmailreceive.MailID = new Guid(g);
								this.modelmailreceive.ReceiverID = oa_MailReceive.ReceiverID;
								this.modelmailreceive.ColumnID = oa_MailReceive.ColumnID;
								this.modelmailreceive.ColumnPath = oa_MailReceive.ColumnPath;
								this.modelmailreceive.DeptID = oa_MailReceive.DeptID;
								this.bllmailreceive.Add(this.modelmailreceive);
							}
						}
					}
					this.modelmailreceive.MailID = new Guid(g);
					this.modelmailreceive.ReceiverID = this.modelmailinfo.SenderID;
					this.modelmailreceive.ColumnID = this.modelmailinfo.ColumnID;
					this.modelmailreceive.ColumnPath = this.modelmailinfo.ColumnPath;
					this.modelmailreceive.DeptID = this.modelmailinfo.DeptID;
					this.bllmailreceive.Add(this.modelmailreceive);
					string text5 = "发送成功";
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", string.Concat(new string[]
					{
						"<script>alert('",
						text5,
						"');location.href='",
						this._redirect_url,
						"'</script>"
					}));
					return;
				}
				MessageBox.Show(this, "回复内容不能为空！");
			}
		}

		// Token: 0x060002BF RID: 703 RVA: 0x00037654 File Offset: 0x00035854
		protected void lbtnWriteMessage_Click(object sender, EventArgs e)
		{
			if (base.Request.QueryString["id"] != null)
			{
				base.Response.Redirect("/oa/Admin/mail/mail_send.aspx?mailid=" + this.mailid + "&redirect_url=" + this._encript_redirec_url);
			}
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x00037694 File Offset: 0x00035894
		protected void btnResponse_Click(object sender, EventArgs e)
		{
			base.Response.Redirect(string.Concat(new string[]
			{
				"/oa/Admin/mail/mail_send.aspx?t=",
				DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
				"&ctlId=btnResponse&MenuId=",
				base.Request.QueryString["MenuId"],
				"&onemailid=",
				this.mailid,
				"&redirect_url=",
				this._encript_redirec_url
			}));
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x00037720 File Offset: 0x00035920
		protected void btnForward_Click(object sender, EventArgs e)
		{
			if (base.Request.QueryString["id"] != null)
			{
				base.Response.Redirect("/oa/Admin/mail/mail_send.aspx?forwardmailid=" + this.mailid + "&redirect_url=" + this._encript_redirec_url);
			}
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x00037760 File Offset: 0x00035960
		protected void btnAgain_Click(object sender, EventArgs e)
		{
			if (base.Request.QueryString["id"] != null)
			{
				base.Response.Redirect(string.Concat(new string[]
				{
					"/oa/Admin/mail/mail_send.aspx?t=",
					DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
					"&ctlId=btnEditAgain&MenuId=",
					base.Request.QueryString["MenuId"],
					"&againedit=",
					this.mailid,
					"&redirect_url=",
					this._encript_redirec_url
				}));
			}
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x00037804 File Offset: 0x00035A04
		protected void btnDelete_Click(object sender, EventArgs e)
		{
			if (base.Request.QueryString["id"] != null)
			{
				string text;
				if (this.bllmailinfo.Update("IsDustbin = 1", this.mailid))
				{
					this.modelmailinfo = this.bllmailinfo.GetModel(new Guid(this.mailid));
					if (this.modelmailinfo != null)
					{
						string[] array = this.modelmailinfo.AllReceiverID.Substring(1, this.modelmailinfo.AllReceiverID.Length - 1).Split(new char[]
						{
							','
						});
						for (int i = 0; i < array.Length; i++)
						{
							this.bllmessage.DeleteMessage(CodeTable.MessageType.you_jian, this.mailid.ToString(), new Guid(array[i]));
						}
					}
					text = "成功删除";
				}
				else
				{
					text = "删除失败";
				}
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", string.Concat(new string[]
				{
					"<script>alert('",
					text,
					"');location.href='",
					this._redirect_url,
					"'</script>"
				}));
			}
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x0003792C File Offset: 0x00035B2C
		protected void btnSendMail_Click(object sender, EventArgs e)
		{
			if (base.Request.QueryString["id"] != null)
			{
				base.Response.Redirect(string.Concat(new string[]
				{
					"/oa/Admin/mail/mail_send.aspx?t=",
					DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
					"&ctlId=btnSend&MenuId=",
					base.Request.QueryString["MenuId"],
					"&redirect_url=",
					this._encript_redirec_url
				}));
			}
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x000379C0 File Offset: 0x00035BC0
		protected void btnDel_Click(object sender, EventArgs e)
		{
			if (base.Request.QueryString["id"] != null)
			{
				DataSet list = this.bllmailreceive.GetList(string.Concat(new string[]
				{
					"MailID='",
					this.mailid,
					"' and ReceiverID='",
					base.UserId,
					"'"
				}));
				string text;
				if (this.bllmailreceive.Update("IsDelete = 1", "'" + list.Tables[0].Rows[0]["ReceiveId"].ToString() + "'"))
				{
					text = "成功删除";
				}
				else
				{
					text = "删除失败";
				}
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", string.Concat(new string[]
				{
					"<script>alert('",
					text,
					"');location.href='",
					this._redirect_url,
					"'</script>"
				}));
			}
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x00037AD0 File Offset: 0x00035CD0
		protected void btnHuiZhi_Click(object sender, EventArgs e)
		{
			if (base.Request.QueryString["id"] != null)
			{
				this.modelmailinfo = this.bllmailinfo.GetModel(new Guid(this.mailid));
				if (this.modelmailinfo.IsReceipt)
				{
					this.modelmailreceive = this.bllmailreceive.GetModelByMail(this.mailid, base.UserId);
					this.modelmailreceive.IsReceipt = true;
					this.modelmailreceive.ReceiptSummary = this.txtHuiZhi.Value;
					this.bllmailreceive.Update(this.modelmailreceive);
					foreach (string text in this.file_path.Value.Split(new char[]
					{
						','
					}))
					{
						if (!string.IsNullOrWhiteSpace(text))
						{
							this.modelreceiptFile = new OA.Model.OA_MailReceiptFiles();
							this.modelreceiptFile.FilePath = IO.UploadMoveFile(base.Server.MapPath("/"), text, "/userfiles/" + base.UserName + "/files/gongwen/", base.UserName, "");
							FileInfo fileInfo = new FileInfo(base.Server.MapPath(this.modelreceiptFile.FilePath));
							if (fileInfo.Exists)
							{
								this.modelreceiptFile.ReceiveID = new int?(this.modelmailreceive.ReceiveId);
								this.modelreceiptFile.FileName = Path.GetFileName(text);
								this.modelreceiptFile.FileSize = new int?(int.Parse(fileInfo.Length.ToString()));
								this.modelreceiptFile.IsDelete = false;
								this.modelreceiptFile.CreateTime = new DateTime?(DateTime.Now);
								this.bllreceiptFile.Add(this.modelreceiptFile);
							}
						}
					}
				}
			}
			MessageBox.ShowAndRedirect(this, "回执成功！", this._redirect_url);
		}

		// Token: 0x040005F1 RID: 1521
		private string mailid;

		// Token: 0x040005F2 RID: 1522
		private OA.BLL.OA_MailInfo bllmailinfo = new OA.BLL.OA_MailInfo();

		// Token: 0x040005F3 RID: 1523
		private OA.Model.OA_MailInfo modelmailinfo = new OA.Model.OA_MailInfo();

		// Token: 0x040005F4 RID: 1524
		private OA.BLL.OA_Files bllFiles = new OA.BLL.OA_Files();

		// Token: 0x040005F5 RID: 1525
		private OA.BLL.OA_MailReceive bllmailreceive = new OA.BLL.OA_MailReceive();

		// Token: 0x040005F6 RID: 1526
		private OA.Model.OA_MailReceive modelmailreceive = new OA.Model.OA_MailReceive();

		// Token: 0x040005F7 RID: 1527
		private OA.BLL.OA_MailReceiptFiles bllreceiptFile = new OA.BLL.OA_MailReceiptFiles();

		// Token: 0x040005F8 RID: 1528
		private OA.Model.OA_MailReceiptFiles modelreceiptFile = new OA.Model.OA_MailReceiptFiles();

		// Token: 0x040005F9 RID: 1529
		private OA.BLL.UserInfos blluser = new OA.BLL.UserInfos();

		// Token: 0x040005FA RID: 1530
		private OA.Model.UserInfos modeluser = new OA.Model.UserInfos();

		// Token: 0x040005FB RID: 1531
		private OA.BLL.JC_Department bllDept = new OA.BLL.JC_Department();

		// Token: 0x040005FC RID: 1532
		private OA.Model.aspnet_Users modelUsers = new OA.Model.aspnet_Users();

		// Token: 0x040005FD RID: 1533
		private OA.BLL.aspnet_Users bllUsers = new OA.BLL.aspnet_Users();

		// Token: 0x040005FE RID: 1534
		private OA.BLL.JC_Message bllmessage = new OA.BLL.JC_Message();

		// Token: 0x040005FF RID: 1535
		private OA.Model.JC_Message modelmessage = new OA.Model.JC_Message();

		// Token: 0x04000600 RID: 1536
		private OA.BLL.JC_MessageRead bllMessageRead = new OA.BLL.JC_MessageRead();

		// Token: 0x04000601 RID: 1537
		private OA.Model.JC_MessageRead modelMessageRead = new OA.Model.JC_MessageRead();

		// Token: 0x04000602 RID: 1538
		private string _redirect_url = string.Empty;

		// Token: 0x04000603 RID: 1539
		private string _encript_redirec_url = string.Empty;

		// Token: 0x04000604 RID: 1540
		protected HtmlForm form1;

		// Token: 0x04000605 RID: 1541
		protected HiddenField hdUserName;

		// Token: 0x04000606 RID: 1542
		protected Button btnReturn;

		// Token: 0x04000607 RID: 1543
		protected Button btnDel1;

		// Token: 0x04000608 RID: 1544
		protected Button btnResponse1;

		// Token: 0x04000609 RID: 1545
		protected Label lblTopic;

		// Token: 0x0400060A RID: 1546
		protected Label lblSender;

		// Token: 0x0400060B RID: 1547
		protected Label lblTime;

		// Token: 0x0400060C RID: 1548
		protected Label lblReceiver;

		// Token: 0x0400060D RID: 1549
		protected HtmlGenericControl files;

		// Token: 0x0400060E RID: 1550
		protected Label lblFileCount;

		// Token: 0x0400060F RID: 1551
		protected Label lblFileFirstName;

		// Token: 0x04000610 RID: 1552
		protected Literal Literal1;

		// Token: 0x04000611 RID: 1553
		protected HtmlGenericControl attachment;

		// Token: 0x04000612 RID: 1554
		protected Label lblCount;

		// Token: 0x04000613 RID: 1555
		protected LinkButton lbtnDownAllFiles;

		// Token: 0x04000614 RID: 1556
		protected Repeater rptFiles;

		// Token: 0x04000615 RID: 1557
		protected HtmlGenericControl divWriteArea;

		// Token: 0x04000616 RID: 1558
		protected Label lblResponse;

		// Token: 0x04000617 RID: 1559
		protected LinkButton lbtnWriteMessage;

		// Token: 0x04000618 RID: 1560
		protected HtmlTextArea txtContent;

		// Token: 0x04000619 RID: 1561
		protected HtmlGenericControl divWriteArea1;

		// Token: 0x0400061A RID: 1562
		protected Button btnSend;

		// Token: 0x0400061B RID: 1563
		protected Button btnResponse;

		// Token: 0x0400061C RID: 1564
		protected Button btnDel;

		// Token: 0x0400061D RID: 1565
		protected Button btnForward;

		// Token: 0x0400061E RID: 1566
		protected HtmlGenericControl divAgain;

		// Token: 0x0400061F RID: 1567
		protected Button btnAgain;

		// Token: 0x04000620 RID: 1568
		protected Button btnDelete;

		// Token: 0x04000621 RID: 1569
		protected Button btnSendMail;

		// Token: 0x04000622 RID: 1570
		protected HtmlGenericControl divReceipt;

		// Token: 0x04000623 RID: 1571
		protected HtmlInputHidden file_path;

		// Token: 0x04000624 RID: 1572
		protected HtmlTextArea txtHuiZhi;

		// Token: 0x04000625 RID: 1573
		protected Button btnHuiZhi;
	}
}
