using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using OA.BLL;
using OA.Common;
using OA.Model;
using OA.Modules.Page;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;

namespace OA.Web.oa.Admin.Mail
{
	// Token: 0x0200007E RID: 126
	public class mail_send : AdminCommonJC
	{
		// Token: 0x060002D7 RID: 727 RVA: 0x0003841C File Offset: 0x0003661C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["redirect_url"]))
			{
				this._encript_redirec_url = base.Request.QueryString["redirect_url"];
				this._redirect_url = DESEncrypt.Decrypt(base.Request.QueryString["redirect_url"]);
			}
			if (!base.IsPostBack)
			{
				if (base.Request.QueryString["id"] != null)
				{
					this.ShowEditInfo(base.Request.QueryString["id"].ToString());
				}
				if (base.Request.QueryString["mailid"] != null)
				{
					this.ShowResponse(base.Request.QueryString["mailid"].ToString());
				}
				if (base.Request.QueryString["onemailid"] != null)
				{
					this.ShowOneResponse(base.Request.QueryString["onemailid"].ToString());
				}
				if (base.Request.QueryString["forwardmailid"] != null)
				{
					this.ShowForwardEdit(base.Request.QueryString["forwardmailid"].ToString());
				}
				if (base.Request.QueryString["againedit"] != null)
				{
					this.ShowAgainEdit(base.Request.QueryString["againedit"].ToString());
				}
			}
			if (base.Request.Form["type"] != null && !string.IsNullOrEmpty(base.Request.Form["type"].ToString()))
			{
				this.Save();
			}
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x000385DC File Offset: 0x000367DC
		private void ShowEditInfo(string mailId)
		{
			string connectionString = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
			OA.BLL.OA_MailReceive oa_MailReceive = new OA.BLL.OA_MailReceive();
			OA.BLL.OA_Files oa_Files = new OA.BLL.OA_Files();
			OA.Model.OA_MailInfo model = this.bllMailInfo.GetModel(new Guid(mailId));
			if (model != null)
			{
				this.hidMailId.Value = model.MailID.ToString();
				List<OA.Model.OA_MailReceive> modelList = oa_MailReceive.GetModelList("MailId='" + model.MailID + "'");
				List<AdminHomePage.Receive> list = new List<AdminHomePage.Receive>();
				string text = string.Empty;
				foreach (OA.Model.OA_MailReceive oa_MailReceive2 in modelList)
				{
					if (oa_MailReceive2 != null)
					{
						AdminHomePage.Receive receive = new AdminHomePage.Receive();
						receive.ColumnId = oa_MailReceive2.ColumnID.ToString();
						receive.ColumnPath = oa_MailReceive2.ColumnPath;
						receive.DeptId = oa_MailReceive2.DeptID.ToString();
						receive.UserId = oa_MailReceive2.ReceiverID.ToString();
						text = text + this.bllUsers.GetCName(oa_MailReceive2.ReceiverID) + ";";
						list.Add(receive);
					}
				}
				string text2 = JsonConvert.SerializeObject(list);
				text2 = text2.Replace("[", "").Replace("]", "");
				this.txtReceiveName.Value = text;
				this.hfReceiveIDs.Value = text2;
				this.txtTitle.Value = model.MailTitle;
				this.txtContent.Value = model.MailContent;
				this.hidContent.Value = model.MailContent;
				this.chIsImport.Checked = (model.MailRank.Value == 0);
				this.chHuiZhi.Checked = model.IsReceipt;
				List<OA.Model.OA_Files> modelList2 = oa_Files.GetModelList("MailId='" + model.MailID + "'");
				string text3 = string.Empty;
				foreach (OA.Model.OA_Files oa_Files2 in modelList2)
				{
					text3 = text3 + "," + oa_Files2.FilePath;
				}
				this.file_path.Value = text3;
				this.showEdit = "true";
			}
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x00038884 File Offset: 0x00036A84
		private void ShowResponse(string mailId)
		{
			string connectionString = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
			OA.BLL.OA_MailReceive oa_MailReceive = new OA.BLL.OA_MailReceive();
			new OA.BLL.OA_Files();
			OA.Model.OA_MailInfo model = this.bllMailInfo.GetModel(new Guid(mailId));
			if (model != null)
			{
				List<OA.Model.OA_MailReceive> modelList = oa_MailReceive.GetModelList("MailId='" + model.MailID + "'");
				List<AdminHomePage.Receive> list = new List<AdminHomePage.Receive>();
				string text = string.Empty;
				AdminHomePage.Receive receive = new AdminHomePage.Receive();
				receive.ColumnId = model.ColumnID.ToString();
				receive.ColumnPath = model.ColumnPath;
				receive.DeptId = model.DeptID.ToString();
				receive.UserId = model.SenderID.ToString();
				text = text + this.bllUsers.GetCName(model.SenderID) + ";";
				list.Add(receive);
				foreach (OA.Model.OA_MailReceive oa_MailReceive2 in modelList)
				{
					if (oa_MailReceive2 != null && oa_MailReceive2.ReceiverID.ToString() != base.UserId)
					{
						AdminHomePage.Receive receive2 = new AdminHomePage.Receive();
						receive2.ColumnId = oa_MailReceive2.ColumnID.ToString();
						receive2.ColumnPath = oa_MailReceive2.ColumnPath;
						receive2.DeptId = oa_MailReceive2.DeptID.ToString();
						receive2.UserId = oa_MailReceive2.ReceiverID.ToString();
						text = text + this.bllUsers.GetCName(oa_MailReceive2.ReceiverID) + ";";
						list.Add(receive2);
					}
				}
				string text2 = JsonConvert.SerializeObject(list);
				text2 = text2.Replace("[", "").Replace("]", "");
				this.txtReceiveName.Value = text;
				this.hfReceiveIDs.Value = text2;
				this.txtTitle.Value = "回复：" + model.MailTitle;
				string text3 = "<b style=\"font-weight:bold\">发送人：</b>" + this.bllUsers.GetCName(model.SenderID) + "<br />";
				string text4 = "<b style=\"font-weight:bold\">发送时间：</b>" + model.SendTime.ToString() + "<br />";
				string text5 = "<b style=\"font-weight:bold\">接收人：</b>";
				foreach (OA.Model.OA_MailReceive oa_MailReceive3 in modelList)
				{
					if (oa_MailReceive3 != null)
					{
						text5 = text5 + this.bllUsers.GetCName(oa_MailReceive3.ReceiverID) + ";";
					}
				}
				text5 += "<br />";
				string text6 = "<b style=\"font-weight:bold\">主题：</b>" + model.MailTitle + "<br />";
				string mailContent = model.MailContent;
				string value = string.Concat(new string[]
				{
					"<div> <br /><br /><br />------------------ 原始邮件 ------------------<br />",
					text3,
					text4,
					text5,
					text6,
					"<br />",
					mailContent,
					"<br /></div>"
				});
				this.hidContent.Value = value;
				this.txtContent.Value = value;
				this.showEdit = "true";
			}
		}

		// Token: 0x060002DA RID: 730 RVA: 0x00038C30 File Offset: 0x00036E30
		private void ShowOneResponse(string mailId)
		{
			string connectionString = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
			OA.BLL.OA_MailReceive oa_MailReceive = new OA.BLL.OA_MailReceive();
			new OA.BLL.OA_Files();
			OA.Model.OA_MailInfo model = this.bllMailInfo.GetModel(new Guid(mailId));
			if (model != null)
			{
				List<AdminHomePage.Receive> list = new List<AdminHomePage.Receive>();
				string text = string.Empty;
				AdminHomePage.Receive receive = new AdminHomePage.Receive();
				receive.ColumnId = model.ColumnID.ToString();
				receive.ColumnPath = model.ColumnPath;
				receive.DeptId = model.DeptID.ToString();
				receive.UserId = model.SenderID.ToString();
				text = text + this.bllUsers.GetCName(model.SenderID) + ";";
				list.Add(receive);
				string text2 = JsonConvert.SerializeObject(list);
				text2 = text2.Replace("[", "").Replace("]", "");
				this.txtReceiveName.Value = text;
				this.hfReceiveIDs.Value = text2;
				this.txtTitle.Value = "回复：" + model.MailTitle;
				string text3 = "<b style=\"font-weight:bold\">发送人：</b>" + this.bllUsers.GetCName(model.SenderID) + "<br />";
				string text4 = "<b style=\"font-weight:bold\">发送时间：</b>" + model.SendTime.ToString() + "<br />";
				string text5 = "<b style=\"font-weight:bold\">接收人：</b>";
				List<OA.Model.OA_MailReceive> modelList = oa_MailReceive.GetModelList("MailId='" + model.MailID + "'");
				foreach (OA.Model.OA_MailReceive oa_MailReceive2 in modelList)
				{
					if (oa_MailReceive2 != null)
					{
						text5 = text5 + this.bllUsers.GetCName(oa_MailReceive2.ReceiverID) + ";";
					}
				}
				text5 += "<br />";
				string text6 = "<b style=\"font-weight:bold\">主题：</b>" + model.MailTitle + "<br />";
				string mailContent = model.MailContent;
				string value = string.Concat(new string[]
				{
					"<div> <br /><br /><br /><br /><br />------------------ 原始邮件 ------------------<br />",
					text3,
					text4,
					text5,
					text6,
					"<br />",
					mailContent,
					"<br /></div>"
				});
				this.hidContent.Value = value;
				this.txtContent.Value = value;
				this.showEdit = "true";
			}
		}

		// Token: 0x060002DB RID: 731 RVA: 0x00038EDC File Offset: 0x000370DC
		private void ShowForwardEdit(string mailId)
		{
			string connectionString = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
			OA.BLL.OA_MailReceive oa_MailReceive = new OA.BLL.OA_MailReceive();
			new OA.BLL.OA_Files();
			OA.Model.OA_MailInfo model = this.bllMailInfo.GetModel(new Guid(mailId));
			if (model != null)
			{
				this.txtTitle.Value = "转发：" + model.MailTitle;
				string text = "<b style=\"font-weight:bold\">发件人：</b>" + this.bllUsers.GetCName(model.SenderID) + "<br />";
				string text2 = "<b style=\"font-weight:bold\">发送时间：</b>" + model.SendTime.ToString() + "<br />";
				string text3 = "<b style=\"font-weight:bold\">收件人：</b>";
				List<OA.Model.OA_MailReceive> modelList = oa_MailReceive.GetModelList("MailId='" + model.MailID + "'");
				foreach (OA.Model.OA_MailReceive oa_MailReceive2 in modelList)
				{
					if (oa_MailReceive2 != null)
					{
						text3 = text3 + this.bllUsers.GetCName(oa_MailReceive2.ReceiverID) + ";";
					}
				}
				text3 += "<br />";
				string text4 = "<b style=\"font-weight:bold\">主题：</b>" + model.MailTitle + "<br />";
				string mailContent = model.MailContent;
				string value = string.Concat(new string[]
				{
					"<div> <br /><br /><br /><br /><br />------------------ 原始邮件 ------------------<br />",
					text,
					text2,
					text3,
					text4,
					"<br />",
					mailContent,
					"<br /></div>"
				});
				this.hidContent.Value = value;
				this.txtContent.Value = value;
				this.showEdit = "true";
			}
		}

		// Token: 0x060002DC RID: 732 RVA: 0x000390A8 File Offset: 0x000372A8
		private void ShowAgainEdit(string mailId)
		{
			string connectionString = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
			OA.BLL.OA_MailReceive oa_MailReceive = new OA.BLL.OA_MailReceive();
			OA.BLL.OA_Files oa_Files = new OA.BLL.OA_Files();
			OA.Model.OA_MailInfo model = this.bllMailInfo.GetModel(new Guid(mailId));
			if (model != null)
			{
				List<AdminHomePage.Receive> list = new List<AdminHomePage.Receive>();
				List<OA.Model.OA_MailReceive> modelList = oa_MailReceive.GetModelList("MailId='" + model.MailID + "'");
				foreach (OA.Model.OA_MailReceive oa_MailReceive2 in modelList)
				{
					if (oa_MailReceive2 != null)
					{
						list.Add(new AdminHomePage.Receive
						{
							ColumnId = oa_MailReceive2.ColumnID.ToString(),
							ColumnPath = oa_MailReceive2.ColumnPath,
							DeptId = oa_MailReceive2.DeptID.ToString(),
							UserId = oa_MailReceive2.ReceiverID.ToString()
						});
					}
				}
				string text = JsonConvert.SerializeObject(list);
				text = text.Replace("[", "").Replace("]", "");
				for (int i = 0; i < model.AllReceiverID.Split(new char[]
				{
					','
				}).Length; i++)
				{
					string text2 = model.AllReceiverID.Split(new char[]
					{
						','
					})[i];
					if (text2 != "")
					{
						HtmlInputText htmlInputText = this.txtReceiveName;
						htmlInputText.Value = htmlInputText.Value + this.bllUsers.GetCName(new Guid(text2)) + ";";
					}
				}
				this.hfReceiveIDs.Value = text;
				this.txtTitle.Value = model.MailTitle;
				this.hidContent.Value = model.MailContent;
				this.txtContent.Value = model.MailContent;
				List<OA.Model.OA_Files> modelList2 = oa_Files.GetModelList("MailId='" + model.MailID + "'");
				string text3 = string.Empty;
				foreach (OA.Model.OA_Files oa_Files2 in modelList2)
				{
					text3 = text3 + "," + oa_Files2.FilePath;
				}
				this.file_path.Value = text3;
				this.showEdit = "true";
			}
		}

		// Token: 0x060002DD RID: 733 RVA: 0x00039354 File Offset: 0x00037554
		private bool Send(int flag)
		{
			bool flag2 = true;
			if (!string.IsNullOrEmpty(this.hfReceiveIDs.Value.Trim()) && !string.IsNullOrEmpty(this.txtTitle.Value.Trim()))
			{
				new OA.BLL.JC_TeacherDept();
				new OA.BLL.BM_Areas();
				OA.BLL.OA_MailReceive oa_MailReceive = new OA.BLL.OA_MailReceive();
				OA.BLL.OA_Files oa_Files = new OA.BLL.OA_Files();
				OA.BLL.JC_Department jc_Department = new OA.BLL.JC_Department();
				if (!string.IsNullOrEmpty(this.hidMailId.Value))
				{
					this.modelMailInfo.MailID = new Guid(this.hidMailId.Value);
				}
				else
				{
					this.modelMailInfo.MailID = Guid.NewGuid();
				}
				this.modelMailInfo.ColumnID = new int?(base.modelAreaUser.ColumnID);
				this.modelMailInfo.ColumnPath = base.modelAreaUser.ColumnPath;
				this.modelMailInfo.SenderID = new Guid(base.UserId);
				this.modelMailInfo.SendTime = new DateTime?(DateTime.Now);
				this.modelMailInfo.States = new int?(flag);
				List<OA.Model.JC_Department> modelByUserId = jc_Department.GetModelByUserId(new Guid(base.UserId));
				if (modelByUserId != null && modelByUserId.Count > 0)
				{
					this.modelMailInfo.DeptID = new int?(modelByUserId[0].ID);
				}
				this.modelMailInfo.MailTitle = DataSecurity.FilteSQLStrAll(this.txtTitle.Value.Trim());
				this.modelMailInfo.MailContent = this.txtContent.Value;
				this.modelMailInfo.MailRank = new int?(this.chIsImport.Checked ? 0 : 1);
				this.modelMailInfo.IsReceipt = this.chHuiZhi.Checked;
				string[] array = base.Request.Params["file_path"].ToString().Split(new char[]
				{
					','
				});
				if (array.Length > 1)
				{
					this.modelMailInfo.IsFiles = true;
				}
				else
				{
					this.modelMailInfo.IsFiles = false;
				}
				this.modelMailInfo.IsDelete = false;
				this.modelMailInfo.IsDustbin = false;
				string text = string.Empty;
				string value = "[" + this.hfReceiveIDs.Value + "]";
				List<AdminHomePage.Receive> list = JsonConvert.DeserializeObject<List<AdminHomePage.Receive>>(value);
				foreach (AdminHomePage.Receive receive in list)
				{
					text = text + "," + receive.UserId;
				}
				this.modelMailInfo.AllReceiverID = text;
				bool flag3;
				if (!string.IsNullOrEmpty(this.hidMailId.Value))
				{
					flag3 = this.bllMailInfo.Update(this.modelMailInfo);
				}
				else
				{
					flag3 = this.bllMailInfo.Add(this.modelMailInfo);
				}
				if (flag3)
				{
					if (!string.IsNullOrEmpty(this.hidMailId.Value))
					{
						oa_Files.Delete(this.modelMailInfo.MailID);
					}
					string text2 = "0|1|2|3|4|5|6|7|8|9";
					string[] array2 = text2.Split(new char[]
					{
						'|'
					});
					Random random = new Random();
					OA.Model.OA_Files oa_Files2 = new OA.Model.OA_Files();
					foreach (string text3 in array)
					{
						if (!string.IsNullOrWhiteSpace(text3))
						{
							string desFilePath = string.Concat(new string[]
							{
								"/userfiles/",
								DateTime.Now.Year.ToString(),
								"/",
								DateTime.Now.Month.ToString(),
								"/",
								DateTime.Now.Day.ToString(),
								"/"
							});
							string text4 = string.Empty;
							for (int j = 0; j < 4; j++)
							{
								text4 += array2[random.Next(j, array2.Length)];
							}
							string rename = DateTime.Now.ToString().Replace("-", "").Replace("/", "").Replace(" ", "").Replace(":", "") + text4;
							string text5 = IO.UploadMoveFile(base.Server.MapPath("/"), text3, desFilePath, base.UserName, rename);
							if (text3.ToLower().IndexOf("temp") > 0 && text5 == text3)
							{
								flag2 = false;
								break;
							}
							oa_Files2.FilePath = text5;
							oa_Files2.MailID = this.modelMailInfo.MailID;
							oa_Files2.FileType = text3.Substring(text3.LastIndexOf('.') + 1);
							FileInfo fileInfo = new FileInfo(base.Server.MapPath(text5));
							oa_Files2.FileSize = new int?((int)fileInfo.Length / 1024);
							oa_Files2.CreateTime = new DateTime?(DateTime.Now);
							oa_Files2.IsDelete = false;
							oa_Files.Add(oa_Files2);
						}
					}
					if (flag2)
					{
						if (!string.IsNullOrEmpty(this.hidMailId.Value))
						{
							oa_MailReceive.Delete(this.modelMailInfo.MailID);
						}
						OA.Model.OA_MailReceive oa_MailReceive2 = new OA.Model.OA_MailReceive();
						string value2 = "[" + this.hfReceiveIDs.Value + "]";
						List<AdminHomePage.Receive> list2 = JsonConvert.DeserializeObject<List<AdminHomePage.Receive>>(value2);
						foreach (AdminHomePage.Receive receive2 in list2)
						{
							if (receive2 != null)
							{
								oa_MailReceive2.MailID = this.modelMailInfo.MailID;
								oa_MailReceive2.ReceiverID = new Guid(receive2.UserId);
								if (receive2.DeptId != null && !string.IsNullOrEmpty(receive2.DeptId.ToString()))
								{
									oa_MailReceive2.DeptID = new int?(int.Parse(receive2.DeptId.ToString()));
								}
								if (receive2.ColumnId != null && !string.IsNullOrEmpty(receive2.ColumnId.ToString()))
								{
									oa_MailReceive2.ColumnID = new int?(int.Parse(receive2.ColumnId.ToString()));
								}
								oa_MailReceive2.ColumnPath = receive2.ColumnPath;
								oa_MailReceive2.IsRead = false;
								oa_MailReceive2.IsDelete = false;
								oa_MailReceive.Add(oa_MailReceive2);
							}
						}
					}
				}
				if (!flag2)
				{
					this.bllMailInfo.Delete(this.modelMailInfo.MailID);
				}
			}
			return flag2;
		}

		// Token: 0x060002DE RID: 734 RVA: 0x00039A14 File Offset: 0x00037C14
		private void Save()
		{
			bool flag = true;
			OA.Model.OA_MailInfo oa_MailInfo = new OA.Model.OA_MailInfo();
			OA.BLL.JC_TeacherDept jc_TeacherDept = new OA.BLL.JC_TeacherDept();
			OA.BLL.BM_Areas bm_Areas = new OA.BLL.BM_Areas();
			OA.BLL.OA_MailReceive oa_MailReceive = new OA.BLL.OA_MailReceive();
			OA.BLL.OA_Files oa_Files = new OA.BLL.OA_Files();
			string text = base.Request.Form["receives"].ToString();
			string text2 = base.Request.Form["title"].ToString();
			string mailContent = base.Request.Form["content"].ToString();
			bool flag2 = bool.Parse(base.Request.Form["MailRank"]);
			string text3 = base.Request.Form["fujian"].ToString();
			string text4 = base.Request.Form["mailId"].ToString();
			bool flag3 = bool.Parse(base.Request.Form["fjChange"]);
			bool flag4 = bool.Parse(base.Request.Form["receivesChange"]);
			string empty = string.Empty;
			if (!string.IsNullOrEmpty(text.Trim()) && !string.IsNullOrEmpty(text2.Trim()))
			{
				if (!string.IsNullOrEmpty(text4))
				{
					oa_MailInfo.MailID = new Guid(text4);
				}
				else
				{
					oa_MailInfo.MailID = Guid.NewGuid();
				}
				oa_MailInfo.ColumnID = new int?(base.modelAreaUser.ColumnID);
				oa_MailInfo.ColumnPath = base.modelAreaUser.ColumnPath;
				oa_MailInfo.SenderID = new Guid(base.UserId);
				oa_MailInfo.SendTime = new DateTime?(DateTime.Now);
				oa_MailInfo.States = new int?(2);
				if (base.RoleList.Contains("oaTeacher"))
				{
					DataSet list = jc_TeacherDept.GetList("TeacherNo='" + base.UserName + "'");
					if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
					{
						oa_MailInfo.DeptID = new int?(int.Parse(list.Tables[0].Rows[0]["deptId"].ToString()));
					}
				}
				else
				{
					OA.Model.BM_Areas modelByUserName = bm_Areas.GetModelByUserName(base.UserName);
					if (modelByUserName != null)
					{
						oa_MailInfo.DeptID = modelByUserName.DeptId;
					}
				}
				oa_MailInfo.MailTitle = DataSecurity.FilteSQLStrAll(text2.Trim());
				oa_MailInfo.MailContent = mailContent;
				oa_MailInfo.MailRank = new int?(flag2 ? 0 : 1);
				string[] array = text3.Split(new char[]
				{
					','
				});
				if (array.Length > 1)
				{
					oa_MailInfo.IsFiles = true;
				}
				else
				{
					oa_MailInfo.IsFiles = false;
				}
				oa_MailInfo.IsDelete = false;
				oa_MailInfo.IsDustbin = false;
				string text5 = string.Empty;
				string value = "[" + this.hfReceiveIDs.Value + "]";
				List<AdminHomePage.Receive> list2 = JsonConvert.DeserializeObject<List<AdminHomePage.Receive>>(value);
				foreach (AdminHomePage.Receive receive in list2)
				{
					text5 = text5 + "," + receive.UserId;
				}
				oa_MailInfo.AllReceiverID = text5;
				bool flag5;
				if (!string.IsNullOrEmpty(text4))
				{
					flag5 = this.bllMailInfo.Update(oa_MailInfo);
				}
				else
				{
					flag5 = this.bllMailInfo.Add(oa_MailInfo);
				}
				if (flag5)
				{
					if (flag3)
					{
						if (!string.IsNullOrEmpty(text4))
						{
							oa_Files.Delete(oa_MailInfo.MailID);
						}
						string text6 = "0|1|2|3|4|5|6|7|8|9";
						text6.Split(new char[]
						{
							'|'
						});
						new Random();
						OA.Model.OA_Files oa_Files2 = new OA.Model.OA_Files();
						foreach (string text7 in array)
						{
							if (!string.IsNullOrWhiteSpace(text7))
							{
								oa_Files2.FilePath = text7;
								oa_Files2.MailID = oa_MailInfo.MailID;
								oa_Files2.FileType = text7.Substring(text7.LastIndexOf('.') + 1);
								FileInfo fileInfo = new FileInfo(base.Server.MapPath(text7));
								oa_Files2.FileSize = new int?((int)fileInfo.Length / 1024);
								oa_Files2.CreateTime = new DateTime?(DateTime.Now);
								oa_Files2.IsDelete = false;
								oa_Files.Add(oa_Files2);
							}
						}
					}
					if (flag && flag4)
					{
						if (!string.IsNullOrEmpty(text4))
						{
							oa_MailReceive.Delete(oa_MailInfo.MailID);
						}
						OA.Model.OA_MailReceive oa_MailReceive2 = new OA.Model.OA_MailReceive();
						string value2 = "[" + text + "]";
						List<AdminHomePage.Receive> list3 = JsonConvert.DeserializeObject<List<AdminHomePage.Receive>>(value2);
						foreach (AdminHomePage.Receive receive2 in list3)
						{
							if (receive2 != null)
							{
								oa_MailReceive2.MailID = oa_MailInfo.MailID;
								oa_MailReceive2.ReceiverID = new Guid(receive2.UserId);
								if (receive2.DeptId != null && !string.IsNullOrEmpty(receive2.DeptId.ToString()))
								{
									oa_MailReceive2.DeptID = new int?(int.Parse(receive2.DeptId.ToString()));
								}
								if (receive2.ColumnId != null && !string.IsNullOrEmpty(receive2.ColumnId.ToString()))
								{
									oa_MailReceive2.ColumnID = new int?(int.Parse(receive2.ColumnId.ToString()));
								}
								oa_MailReceive2.ColumnPath = receive2.ColumnPath;
								oa_MailReceive2.IsRead = false;
								oa_MailReceive2.IsDelete = false;
								oa_MailReceive.Add(oa_MailReceive2);
							}
						}
					}
				}
			}
			if (flag)
			{
				base.Response.Clear();
				string s = "{\"success\":1,\"MailId\":\"" + oa_MailInfo.MailID + "\"}";
				base.Response.Write(s);
				base.Response.End();
				return;
			}
			if (string.IsNullOrEmpty(text4))
			{
				this.bllMailInfo.Delete(oa_MailInfo.MailID);
			}
		}

		// Token: 0x060002DF RID: 735 RVA: 0x0003A03C File Offset: 0x0003823C
		protected void btnSend_Click(object sender, EventArgs e)
		{
			string text = string.Empty;
			if (!this.Send(1))
			{
				text = "发送失败！";
			}
			else
			{
				this.modelmessage = new OA.Model.JC_Message();
				string value = "[" + this.hfReceiveIDs.Value + "]";
				List<AdminHomePage.Receive> list = JsonConvert.DeserializeObject<List<AdminHomePage.Receive>>(value);
				if (list.Count == 1)
				{
					using (List<AdminHomePage.Receive>.Enumerator enumerator = list.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							AdminHomePage.Receive receive = enumerator.Current;
							this.bllmessage.AddMessage(new Guid(receive.UserId), CodeTable.MessageType.you_jian, this.modelMailInfo.MailID.ToString());
						}
						goto IL_117;
					}
				}
				List<string> list2 = new List<string>();
				foreach (AdminHomePage.Receive receive2 in list)
				{
					list2.Add(receive2.UserId);
				}
				this.bllmessage.AddMessage(list2, CodeTable.MessageType.you_jian, this.modelMailInfo.MailID.ToString());
				IL_117:
				text = "发送成功！";
			}
			this.file_path.Value = "";
			string text2 = string.Empty;
			string text3 = DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]).Substring(0, 2);
			if (!string.IsNullOrEmpty(this._redirect_url))
			{
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", string.Concat(new string[]
				{
					"<script>alert('",
					text,
					"');location.href='",
					this._redirect_url,
					"'</script>"
				}));
				return;
			}
			string text4 = DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]);
			if (this.showEdit == "true")
			{
				text2 = DESEncrypt.Encrypt(this.bll_modules.GetList(string.Concat(new string[]
				{
					"ModuleId like '",
					text3,
					"%' and  IsShow=1 and ModuleUrl like '/oa/admin/Mail/mail_draft.aspx?uid=",
					text4,
					"%'"
				})).Tables[0].Rows[0]["ModuleId"].ToString());
			}
			else
			{
				text2 = DESEncrypt.Encrypt(this.bll_modules.GetList(string.Concat(new string[]
				{
					"ModuleId like '",
					text3,
					"%' and  IsShow=1 and ModuleUrl like '/oa/admin/Mail/mail_send_list.aspx?uid=",
					text4,
					"%'"
				})).Tables[0].Rows[0]["ModuleId"].ToString());
			}
			if (this.showEdit == "true")
			{
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", string.Concat(new string[]
				{
					"<script>alert('",
					text,
					"');location.href='/oa/Admin/Mail/mail_draft.aspx?uid=",
					text4,
					"&MenuId=",
					text2,
					"'</script>"
				}));
				return;
			}
			base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", string.Concat(new string[]
			{
				"<script>alert('",
				text,
				"');location.href='/oa/Admin/Mail/mail_send_list.aspx?uid=",
				text4,
				"&MenuId=",
				text2,
				"'</script>"
			}));
		}

		// Token: 0x04000648 RID: 1608
		private OA.BLL.OA_MailInfo bllMailInfo = new OA.BLL.OA_MailInfo();

		// Token: 0x04000649 RID: 1609
		private OA.BLL.aspnet_Users bllUsers = new OA.BLL.aspnet_Users();

		// Token: 0x0400064A RID: 1610
		private OA.BLL.JC_Message bllmessage = new OA.BLL.JC_Message();

		// Token: 0x0400064B RID: 1611
		private OA.Model.JC_Message modelmessage = new OA.Model.JC_Message();

		// Token: 0x0400064C RID: 1612
		private OA.Model.OA_MailInfo modelMailInfo = new OA.Model.OA_MailInfo();

		// Token: 0x0400064D RID: 1613
		private YunEdu.BLL.aspnet_Modules bll_modules = new YunEdu.BLL.aspnet_Modules();

		// Token: 0x0400064E RID: 1614
		public string showEdit = "false";

		// Token: 0x0400064F RID: 1615
		private string _redirect_url = string.Empty;

		// Token: 0x04000650 RID: 1616
		private string _encript_redirec_url = string.Empty;

		// Token: 0x04000651 RID: 1617
		protected HtmlForm form1;

		// Token: 0x04000652 RID: 1618
		protected Panel Panel1;

		// Token: 0x04000653 RID: 1619
		protected Button btnSend;

		// Token: 0x04000654 RID: 1620
		protected HtmlInputText txtReceiveName;

		// Token: 0x04000655 RID: 1621
		protected HiddenField hfReceiveIDs;

		// Token: 0x04000656 RID: 1622
		protected HtmlInputText txtTitle;

		// Token: 0x04000657 RID: 1623
		protected HiddenField file_path;

		// Token: 0x04000658 RID: 1624
		protected HtmlInputCheckBox chIsImport;

		// Token: 0x04000659 RID: 1625
		protected HtmlInputCheckBox chHuiZhi;

		// Token: 0x0400065A RID: 1626
		protected HtmlTextArea txtContent;

		// Token: 0x0400065B RID: 1627
		protected HiddenField hidContent;

		// Token: 0x0400065C RID: 1628
		protected Panel Panel2;

		// Token: 0x0400065D RID: 1629
		protected Button btnSend1;

		// Token: 0x0400065E RID: 1630
		protected HiddenField hidMailId;
	}
}
