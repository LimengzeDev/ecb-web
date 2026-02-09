using System;
using System.Data;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using OA.BLL;
using OA.Common;
using OA.Model;
using OA.Modules.Page;
using YunEdu.Authority;

namespace OA.Web.oa.Ajax
{
	// Token: 0x020000C9 RID: 201
	public class getMailOperation : IHttpHandler
	{
		// Token: 0x0600046D RID: 1133 RVA: 0x00055278 File Offset: 0x00053478
		public void ProcessRequest(HttpContext context)
		{
			if (context.Request.QueryString["tp"] != null)
			{
				this._type = context.Request.QueryString["tp"];
			}
			string type;
			switch (type = this._type)
			{
			case "maillist":
				this.GetMailList(context);
				return;
			case "maildraft":
				this.GetMailDraft(context);
				return;
			case "mailsend":
				this.GetMailSend(context);
				return;
			case "maillistDelop":
				this.MailListDeleteTraver(context);
				return;
			case "mailread":
				this.UpdateMailRead(context);
				return;
			case "mailmarker":
				this.UpdateMailMarker(context);
				return;
			case "maildraftDelop":
				this.DraftDelete(context);
				return;
			case "mailsendDelop":
				this.MailSendDeleteTraver(context);
				return;
			case "dustbinmaillist":
				this.GetDustbinMailList(context);
				return;
			case "foreverDelop":
				this.MailDustbinDelete(context);
				return;
			case "mailrestore":
				this.MailDustbinRestore(context);
				return;
			case "mail_receipt":
				this.GetMailReceipt(context);
				break;

				return;
			}
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x0005541C File Offset: 0x0005361C
		private void GetMailList(HttpContext context)
		{
			if (context.Request.QueryString["page"] != null)
			{
				this._page = context.Request.QueryString["page"].ToString();
			}
			this._strWhere = "States = 1 and IsDustbin=0 and MailID in(SELECT MailID FROM OA_MailReceive WHERE IsDelete = 0 and ReceiverID = '" + this._ac.UserId + "')";
			string a;
			if (!string.IsNullOrEmpty(context.Request.Form["inputName"]) && (a = context.Request.Form["dropType"]) != null && a == "0")
			{
				this._strWhere = this._strWhere + " and MailTitle like '%" + context.Request.Form["inputName"] + "%'";
			}
			AdminHomePage.ModelList modelList = new AdminHomePage.ModelList();
			this.sb = new StringBuilder();
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			int num = 0;
			DateTime dateTime = DateTime.Now;
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_MailInfo", this._pageSize, int.Parse(this._page), "*", this._strWhere, "SendTime desc").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					this.modelMR = this.bllMR.GetModelByMail(dataRow["MailID"].ToString(), this._ac.UserId);
					if (this.modelMR != null)
					{
						string text = string.Empty;
						string text2 = string.Empty;
						if (dataRow["MailRank"].ToString() == "0")
						{
							text += "<div title=\"邮件投递状态：紧急\" class=\"ci Zh\"></div>";
						}
						if (this.modelMR.IsRead)
						{
							text += "<div title=\"已读\" class=\"ci Rr\"></div>";
						}
						else
						{
							text += "<div title=\"未读\" class=\"ci Ru\"></div>";
							text2 = "font-weight:bold;";
						}
						if ((bool)dataRow["IsFiles"])
						{
							text += "<div title=\"附件\" class=\"ci Ju\"></div>";
						}
						if ((bool)dataRow["IsReceipt"])
						{
							if (this.modelMR.IsRead)
							{
								text += "<div title=\"您已经回执\" class=\"ci Hz\"></div>";
							}
							else
							{
								text += "<div title=\"需要回执\" class=\"ci Hz\"></div>";
							}
						}
						string cname = new OA.BLL.aspnet_Users().GetCName((Guid)dataRow["SenderID"]);
						this.modelType = new OA.Model.OA_MailTypes();
						if (this.modelMR.MailType != null && this.modelMR.MailType.Value > 0)
						{
							this.modelType = this.bllType.GetModel(this.modelMR.MailType.Value);
						}
						this.modelMail = this.bllMail.GetModel(Guid.Parse(dataRow["MailID"].ToString()));
						if (this.modelMail != null)
						{
							if (this.modelMail.SendTime.Value.ToShortDateString().Equals(DateTime.Now.ToShortDateString()))
							{
								if (stringBuilder.Length == 0)
								{
									stringBuilder = new StringBuilder();
									stringBuilder.Append("<div class=\"day\">今天 ([mailCount] 封)</div>");
									stringBuilder.Append("<table class=\"tablelist maillist\">");
									stringBuilder.Append("<tbody>[mailContent]</tbody>");
									stringBuilder.Append("</table>");
								}
								dateTime = this.modelMail.SendTime.Value;
								num++;
							}
							else if (this.modelMail.SendTime.Value.ToShortDateString().Equals(DateTime.Now.AddDays(-1.0).ToShortDateString()))
							{
								if (!dateTime.ToShortDateString().Equals(this.modelMail.SendTime.Value.ToShortDateString()))
								{
									if (stringBuilder.Length > 0)
									{
										stringBuilder2.Append(stringBuilder.Replace("[mailCount]", num.ToString()).Replace("[mailContent]", this.sb.ToString()));
									}
									stringBuilder = new StringBuilder();
									this.sb = new StringBuilder();
									num = 0;
									stringBuilder.Append("<div class=\"day\">昨天 ([mailCount] 封)</div>");
									stringBuilder.Append("<table class=\"tablelist maillist\">");
									stringBuilder.Append("<tbody>[mailContent]</tbody>");
									stringBuilder.Append("</table>");
								}
								dateTime = this.modelMail.SendTime.Value;
								num++;
							}
							else if (this.modelMail.SendTime.Value.ToShortDateString().Equals(DateTime.Now.AddDays(-2.0).ToShortDateString()))
							{
								if (!dateTime.ToShortDateString().Equals(this.modelMail.SendTime.Value.ToShortDateString()))
								{
									if (stringBuilder.Length > 0)
									{
										stringBuilder2.Append(stringBuilder.Replace("[mailCount]", num.ToString()).Replace("[mailContent]", this.sb.ToString()));
									}
									stringBuilder = new StringBuilder();
									this.sb = new StringBuilder();
									num = 0;
									stringBuilder.Append("<div class=\"day\">" + DateConvert.GetDayName(this.modelMail.SendTime.Value) + " ([mailCount] 封)</div>");
									stringBuilder.Append("<table class=\"tablelist maillist\">");
									stringBuilder.Append("<tbody>[mailContent]</tbody>");
									stringBuilder.Append("</table>");
								}
								dateTime = this.modelMail.SendTime.Value;
								num++;
							}
							else
							{
								if (!dateTime.ToShortDateString().Equals(DateTime.MinValue.ToShortDateString()) || stringBuilder.Length == 0)
								{
									if (stringBuilder.Length > 0)
									{
										stringBuilder2.Append(stringBuilder.Replace("[mailCount]", num.ToString()).Replace("[mailContent]", this.sb.ToString()));
									}
									stringBuilder = new StringBuilder();
									this.sb = new StringBuilder();
									num = 0;
									stringBuilder.Append("<div class=\"day\">更早 ([mailCount] 封)</div>");
									stringBuilder.Append("<table class=\"tablelist maillist\">");
									stringBuilder.Append("<tbody>[mailContent]</tbody>");
									stringBuilder.Append("</table>");
									dateTime = DateTime.MinValue;
								}
								num++;
							}
							this.sb.Append(string.Concat(new string[]
							{
								"<tr style=\"",
								text2,
								"\" onclick=\"maillistEdit('",
								dataRow["MailID"].ToString(),
								"');\">"
							}));
							this.sb.Append("<td style=\"width: 40px;\"><input name=\"chkItem1\" type=\"checkbox\" class=\"checkboxes\" value=\"" + this.modelMR.ReceiveId + "\" /></td>");
							this.sb.Append("<td style=\"width: 60px;\">" + text + "</td>");
							this.sb.Append("<td style=\"width: 140px;\">" + ((!string.IsNullOrEmpty(cname)) ? cname : string.Empty) + "</td>");
							this.sb.Append(string.Concat(new string[]
							{
								"<td><a href=\"javascript:maillistEdit('",
								dataRow["MailID"].ToString(),
								"');\">",
								(dataRow["MailTitle"].ToString() == string.Empty) ? "(无主题)" : dataRow["MailTitle"].ToString(),
								"</a><span class=\"mailtype\" title=\"分类\" style=\"",
								(this.modelType != null) ? ("background:" + this.modelType.Color + ";") : string.Empty,
								" \">",
								(this.modelType != null) ? this.modelType.TypeName : string.Empty,
								"</span></td>"
							}));
							this.sb.Append("<td style=\"width: 120px;\">" + DateConvert.getDateDiff(DateTime.Parse(dataRow["SendTime"].ToString())) + "</td>");
							string modelField = GetRecordByPageOrder.GetModelField("OA_Files", "SUM(FileSize)", "MailID='" + this.modelMail.MailID + "'");
							if (!string.IsNullOrEmpty(modelField) && modelField != "0")
							{
								this.sb.Append("<td style=\"width: 40px;\">" + FileConvert.GetKBFileSize(int.Parse(modelField)) + "</td>");
							}
							else
							{
								this.sb.Append("<td style=\"width: 40px;\">2KB</td>");
							}
							this.sb.Append("</tr>");
						}
					}
				}
				catch (Exception)
				{
				}
			}
			if (stringBuilder.Length > 0)
			{
				stringBuilder2.Append(stringBuilder.Replace("[mailCount]", num.ToString()).Replace("[mailContent]", this.sb.ToString()));
			}
			context.Response.Clear();
			modelList.Content = stringBuilder2.ToString();
			modelList.totalCount = GetRecordByPageOrder.GetCount("OA_MailInfo", this._strWhere);
			modelList.totalPages = (modelList.totalCount + this._pageSize - 1) / this._pageSize;
			if (modelList.totalPages == 0)
			{
				modelList.Content = "<div class=nomail>没有邮件</div>";
				modelList.totalCount = 0;
				modelList.totalPages = 1;
			}
			context.Response.Write(JsonConvert.SerializeObject(modelList));
			context.Response.End();
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x00055E20 File Offset: 0x00054020
		private void MailListDeleteTraver(HttpContext context)
		{
			string text = "0";
			AdminHomePage.OperateResult operateResult = new AdminHomePage.OperateResult();
			try
			{
				if (!string.IsNullOrEmpty(context.Request.Form["val"]))
				{
					text = "";
					this._idlist = StringPlus.SQLSafe(context.Request.Form["val"]);
					for (int i = 0; i < this._idlist.Split(new char[]
					{
						','
					}).Length; i++)
					{
						string text2 = this._idlist.Split(new char[]
						{
							','
						})[i];
						if (!string.IsNullOrEmpty(text2))
						{
							this.modelMR = this.bllMR.GetModel(int.Parse(text2));
							if (this.modelMR != null)
							{
								this.bllMR.Update("IsDelete=1", text2);
								text += "1";
							}
							else
							{
								text += "2";
							}
						}
					}
				}
				if (text == "0")
				{
					operateResult.Result = "操作失败！请重新尝试或刷新页面。";
					operateResult.rType = "error";
				}
				else if (text.Contains("2"))
				{
					operateResult.Result = "部分操作失败！可能是ID不存在。";
					operateResult.rType = "info";
				}
				else
				{
					operateResult.Result = "操作成功！";
					operateResult.rType = "success";
				}
			}
			catch (Exception ex)
			{
				operateResult.Result = "未知错误！" + ex.Message;
				operateResult.rType = "error";
			}
			context.Response.Write(JsonConvert.SerializeObject(operateResult));
			context.Response.End();
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x00055FDC File Offset: 0x000541DC
		private void UpdateMailRead(HttpContext context)
		{
			string text = "0";
			AdminHomePage.OperateResult operateResult = new AdminHomePage.OperateResult();
			try
			{
				if (!string.IsNullOrEmpty(context.Request.Form["dropRead"]) && !string.IsNullOrEmpty(context.Request.Form["val"]))
				{
					text = "";
					string text2 = StringPlus.SQLSafe(context.Request.Form["dropRead"]);
					string text3 = StringPlus.SQLSafe(context.Request.Form["val"]);
					string[] array = text3.Substring(0, text3.Length - 1).Split(new char[]
					{
						','
					});
					if (text3.LastIndexOf(',') + 1 == text3.Length)
					{
						text3 = text3.Remove(text3.LastIndexOf(','), 1);
					}
					if (text2.ToLower().Contains("read"))
					{
						text2 = text2.Substring(4);
						if (new OA.BLL.OA_MailReceive().Update("IsRead=" + text2, text3))
						{
							for (int i = 0; i < array.Length; i++)
							{
								this.modelMR = this.bllMR.GetModel(int.Parse(array[i]));
								if (this.modelMR != null)
								{
									this.bllMessageRead.ReadMessage(CodeTable.MessageType.you_jian, this.modelMR.MailID.ToString(), new Guid(this._ac.UserId));
								}
							}
							text += "1";
						}
						else
						{
							text += "2";
						}
					}
					else if (new OA.BLL.OA_MailReceive().Update("MailType=" + text2, text3))
					{
						text += "1";
					}
					else
					{
						text += "2";
					}
				}
				if (text == "0")
				{
					operateResult.Result = "操作失败！请重新尝试或刷新页面。";
					operateResult.rType = "error";
				}
				else if (text.Contains("2"))
				{
					operateResult.Result = "部分操作失败！可能是ID不存在。";
					operateResult.rType = "info";
				}
				else
				{
					operateResult.Result = "操作成功！";
					operateResult.rType = "success";
				}
			}
			catch (Exception ex)
			{
				operateResult.Result = "未知错误！" + ex.Message;
				operateResult.rType = "error";
			}
			context.Response.Write(JsonConvert.SerializeObject(operateResult));
			context.Response.End();
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x00056268 File Offset: 0x00054468
		private void UpdateMailMarker(HttpContext context)
		{
			string text = "0";
			AdminHomePage.OperateResult operateResult = new AdminHomePage.OperateResult();
			try
			{
				if (!string.IsNullOrEmpty(context.Request.Form["dropMarker"]) && !string.IsNullOrEmpty(context.Request.Form["val"]))
				{
					text = "";
					string str = StringPlus.SQLSafe(context.Request.Form["dropMarker"]);
					string text2 = StringPlus.SQLSafe(context.Request.Form["val"]);
					if (text2.LastIndexOf(',') + 1 == text2.Length)
					{
						text2 = text2.Remove(text2.LastIndexOf(','), 1);
					}
					if (new OA.BLL.OA_MailReceive().Update("MailType=" + str, text2))
					{
						text += "1";
					}
					else
					{
						text += "2";
					}
				}
				if (text == "0")
				{
					operateResult.Result = "操作失败！请重新尝试或刷新页面。";
					operateResult.rType = "error";
				}
				else if (text.Contains("2"))
				{
					operateResult.Result = "部分操作失败！可能是ID不存在。";
					operateResult.rType = "info";
				}
				else
				{
					operateResult.Result = "操作成功！";
					operateResult.rType = "success";
				}
			}
			catch (Exception ex)
			{
				operateResult.Result = "未知错误！" + ex.Message;
				operateResult.rType = "error";
			}
			context.Response.Write(JsonConvert.SerializeObject(operateResult));
			context.Response.End();
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x00056410 File Offset: 0x00054610
		private void GetMailSend(HttpContext context)
		{
			if (context.Request.QueryString["page"] != null)
			{
				this._page = context.Request.QueryString["page"].ToString();
			}
			this._strWhere = "States = 1 and IsDelete = 0 and IsDustbin = 0 and SenderID = '" + this._ac.UserId + "'";
			AdminHomePage.ModelList modelList = new AdminHomePage.ModelList();
			this.sb = new StringBuilder();
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			int num = 0;
			DateTime dateTime = DateTime.Now;
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_MailInfo", this._pageSize, int.Parse(this._page), "*", this._strWhere, "SendTime desc").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					string text = string.Empty;
					if (dataRow["MailRank"].ToString() == "0")
					{
						text += "<div title=\"邮件投递状态：紧急\" class=\"ci Zh\"></div>";
					}
					if ((bool)dataRow["IsFiles"])
					{
						text += "<div title=\"附件\" class=\"ci Ju\"></div>";
					}
					if ((bool)dataRow["IsReceipt"])
					{
						text += "<div title=\"需要回执\" class=\"ci Hz\"></div>";
					}
					string text2 = string.Empty;
					this.modelMail = this.bllMail.GetModel(new Guid(dataRow["MailID"].ToString()));
					string[] array = this.modelMail.AllReceiverID.Split(new char[]
					{
						','
					});
					for (int i = 0; i < array.Length; i++)
					{
						if (array[i] != "")
						{
							text2 = text2 + new OA.BLL.aspnet_Users().GetCName(new Guid(array[i])) + "，";
						}
					}
					if (text2.Length > 8)
					{
						text2 = text2.Substring(0, 8) + "..";
					}
					this.modelMail = this.bllMail.GetModel(Guid.Parse(dataRow["MailID"].ToString()));
					if (this.modelMail != null)
					{
						if (this.modelMail.SendTime.Value.ToShortDateString().Equals(DateTime.Now.ToShortDateString()))
						{
							if (stringBuilder.Length == 0)
							{
								stringBuilder = new StringBuilder();
								stringBuilder.Append("<div class=\"day\">今天 ([mailCount] 封)</div>");
								stringBuilder.Append("<table class=\"tablelist maillist\">");
								stringBuilder.Append("<tbody>[mailContent]</tbody>");
								stringBuilder.Append("</table>");
							}
							dateTime = this.modelMail.SendTime.Value;
							num++;
						}
						else if (this.modelMail.SendTime.Value.ToShortDateString().Equals(DateTime.Now.AddDays(-1.0).ToShortDateString()))
						{
							if (!dateTime.ToShortDateString().Equals(this.modelMail.SendTime.Value.ToShortDateString()))
							{
								if (stringBuilder.Length > 0)
								{
									stringBuilder2.Append(stringBuilder.Replace("[mailCount]", num.ToString()).Replace("[mailContent]", this.sb.ToString()));
								}
								stringBuilder = new StringBuilder();
								this.sb = new StringBuilder();
								num = 0;
								stringBuilder.Append("<div class=\"day\">昨天 ([mailCount] 封)</div>");
								stringBuilder.Append("<table class=\"tablelist maillist\">");
								stringBuilder.Append("<tbody>[mailContent]</tbody>");
								stringBuilder.Append("</table>");
							}
							dateTime = this.modelMail.SendTime.Value;
							num++;
						}
						else if (this.modelMail.SendTime.Value.ToShortDateString().Equals(DateTime.Now.AddDays(-2.0).ToShortDateString()))
						{
							if (!dateTime.ToShortDateString().Equals(this.modelMail.SendTime.Value.ToShortDateString()))
							{
								if (stringBuilder.Length > 0)
								{
									stringBuilder2.Append(stringBuilder.Replace("[mailCount]", num.ToString()).Replace("[mailContent]", this.sb.ToString()));
								}
								stringBuilder = new StringBuilder();
								this.sb = new StringBuilder();
								num = 0;
								stringBuilder.Append("<div class=\"day\">" + DateConvert.GetDayName(this.modelMail.SendTime.Value) + " ([mailCount] 封)</div>");
								stringBuilder.Append("<table class=\"tablelist maillist\">");
								stringBuilder.Append("<tbody>[mailContent]</tbody>");
								stringBuilder.Append("</table>");
							}
							dateTime = this.modelMail.SendTime.Value;
							num++;
						}
						else
						{
							if (!dateTime.ToShortDateString().Equals(DateTime.MinValue.ToShortDateString()) || stringBuilder.Length == 0)
							{
								if (stringBuilder.Length > 0)
								{
									stringBuilder2.Append(stringBuilder.Replace("[mailCount]", num.ToString()).Replace("[mailContent]", this.sb.ToString()));
								}
								stringBuilder = new StringBuilder();
								this.sb = new StringBuilder();
								num = 0;
								stringBuilder.Append("<div class=\"day\">更早 ([mailCount] 封)</div>");
								stringBuilder.Append("<table class=\"tablelist maillist\">");
								stringBuilder.Append("<tbody>[mailContent]</tbody>");
								stringBuilder.Append("</table>");
								dateTime = DateTime.MinValue;
							}
							num++;
						}
						this.sb.Append("<tr onclick=\"maillistEdit('" + dataRow["MailID"].ToString() + "');\">");
						this.sb.Append("<td style=\"width: 40px;\"><input name=\"chkItem1\" type=\"checkbox\" class=\"checkboxes\" value=\"" + dataRow["MailID"].ToString() + "\" /></td>");
						this.sb.Append("<td style=\"width: 60px;\"><div title='邮件投递成功' class='ci Ss' />" + text + "</td>");
						this.sb.Append("<td style=\"width: 140px;\">" + (string.IsNullOrEmpty(text2) ? "(收件人未填写)" : ((text2.Length > 20) ? (text2.Substring(0, 20) + "...") : text2)) + "</td>");
						this.sb.Append(string.Concat(new object[]
						{
							"<td><a href=\"javascript:maillistEdit('",
							dataRow["MailID"].ToString(),
							"');\">",
							(dataRow["MailTitle"].ToString() == string.Empty) ? "(无主题)" : ((dataRow["MailTitle"].ToString().Length > 30) ? (dataRow["MailTitle"].ToString().Substring(0, 30) + "...") : dataRow["MailTitle"]),
							"</a></td>"
						}));
						this.sb.Append("<td style=\"width: 120px;\"><a href=\"javascript:look('" + dataRow["MailID"].ToString() + "');\" class=\"look\">查看</a></td>");
						this.sb.Append("<td style=\"width: 120px;\">" + DateConvert.getDateDiff(DateTime.Parse(dataRow["SendTime"].ToString())) + "</td>");
						string modelField = GetRecordByPageOrder.GetModelField("OA_Files", "SUM(FileSize)", "MailID='" + this.modelMail.MailID + "'");
						if (!string.IsNullOrEmpty(modelField) && modelField != "0")
						{
							this.sb.Append("<td style=\"width: 40px;\">" + FileConvert.GetKBFileSize(int.Parse(modelField)) + "</td>");
						}
						else
						{
							this.sb.Append("<td style=\"width: 40px;\">2KB</td>");
						}
						this.sb.Append("</tr>");
					}
				}
				catch (Exception)
				{
				}
			}
			if (stringBuilder.Length > 0)
			{
				stringBuilder2.Append(stringBuilder.Replace("[mailCount]", num.ToString()).Replace("[mailContent]", this.sb.ToString()));
			}
			context.Response.Clear();
			modelList.Content = stringBuilder2.ToString();
			modelList.totalCount = GetRecordByPageOrder.GetCount("OA_MailInfo", this._strWhere);
			modelList.totalPages = (modelList.totalCount + this._pageSize - 1) / this._pageSize;
			if (modelList.totalPages == 0)
			{
				modelList.Content = "<div class=nomail>没有邮件</div>";
				modelList.totalCount = 0;
				modelList.totalPages = 1;
			}
			context.Response.Write(JsonConvert.SerializeObject(modelList));
			context.Response.End();
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x00056D50 File Offset: 0x00054F50
		private void MailSendDeleteTraver(HttpContext context)
		{
			string text = "0";
			AdminHomePage.OperateResult operateResult = new AdminHomePage.OperateResult();
			try
			{
				if (!string.IsNullOrEmpty(context.Request.Form["val"]))
				{
					text = "";
					this._idlist = StringPlus.SQLSafe(context.Request.Form["val"]);
					for (int i = 0; i < this._idlist.Split(new char[]
					{
						','
					}).Length; i++)
					{
						string text2 = this._idlist.Split(new char[]
						{
							','
						})[i];
						if (!string.IsNullOrEmpty(text2))
						{
							this.modelMail = this.bllMail.GetModel(Guid.Parse(text2));
							if (this.modelMail != null)
							{
								this.bllMail.Update("IsDustbin=1", text2);
								this.modelMail = this.bllMail.GetModel(new Guid(text2));
								if (this.modelMail != null)
								{
									string[] array = this.modelMail.AllReceiverID.Substring(1, this.modelMail.AllReceiverID.Length - 1).Split(new char[]
									{
										','
									});
									for (int j = 0; j < array.Length; j++)
									{
										this.bllmessage.DeleteMessage(CodeTable.MessageType.you_jian, text2.ToString(), new Guid(array[j]));
									}
								}
								text += "1";
							}
							else
							{
								text += "2";
							}
						}
					}
				}
				if (text == "0")
				{
					operateResult.Result = "操作失败！请重新尝试或刷新页面。";
					operateResult.rType = "error";
				}
				else if (text.Contains("2"))
				{
					operateResult.Result = "部分操作失败！可能是ID不存在。";
					operateResult.rType = "info";
				}
				else
				{
					operateResult.Result = "操作成功！";
					operateResult.rType = "success";
				}
			}
			catch (Exception ex)
			{
				operateResult.Result = "未知错误！" + ex.Message;
				operateResult.rType = "error";
			}
			context.Response.Write(JsonConvert.SerializeObject(operateResult));
			context.Response.End();
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x00056F9C File Offset: 0x0005519C
		private void GetMailDraft(HttpContext context)
		{
			if (context.Request.QueryString["page"] != null)
			{
				this._page = context.Request.QueryString["page"].ToString();
			}
			this._strWhere = "States = 2 and IsDelete = 0 and SenderID='" + this._ac.UserId + "'";
			AdminHomePage.ModelList modelList = new AdminHomePage.ModelList();
			this.sb = new StringBuilder();
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			int num = 0;
			DateTime dateTime = DateTime.Now;
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_MailInfo", this._pageSize, int.Parse(this._page), "*", this._strWhere, "SendTime desc").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					string text = string.Empty;
					if (dataRow["MailRank"].ToString() == "0")
					{
						text += "<div title=\"邮件投递状态：紧急\" class=\"ci Zh\"></div>";
					}
					text += "<div title=\"草稿\" class=\"ci Rc\"></div>";
					if ((bool)dataRow["IsFiles"])
					{
						text += "<div title=\"附件\" class=\"ci Ju\"></div>";
					}
					string text2 = string.Empty;
					DataSet list = this.bllMR.GetList("MailID='" + dataRow["MailID"] + "'");
					for (int i = 0; i < list.Tables[0].Rows.Count; i++)
					{
						text2 = text2 + new OA.BLL.aspnet_Users().GetCName((Guid)list.Tables[0].Rows[i]["ReceiverID"]) + ",";
					}
					if (!string.IsNullOrEmpty(text2))
					{
						text2 = text2.Remove(text2.LastIndexOf(","), 1);
					}
					this.modelMail = this.bllMail.GetModel(Guid.Parse(dataRow["MailID"].ToString()));
					if (this.modelMail != null)
					{
						if (this.modelMail.SendTime.Value.ToShortDateString().Equals(DateTime.Now.ToShortDateString()))
						{
							if (stringBuilder.Length == 0)
							{
								stringBuilder = new StringBuilder();
								stringBuilder.Append("<div class=\"day\">今天 ([mailCount] 封)</div>");
								stringBuilder.Append("<table class=\"tablelist maillist\">");
								stringBuilder.Append("<tbody>[mailContent]</tbody>");
								stringBuilder.Append("</table>");
							}
							dateTime = this.modelMail.SendTime.Value;
							num++;
						}
						else if (this.modelMail.SendTime.Value.ToShortDateString().Equals(DateTime.Now.AddDays(-1.0).ToShortDateString()))
						{
							if (!dateTime.ToShortDateString().Equals(this.modelMail.SendTime.Value.ToShortDateString()))
							{
								if (stringBuilder.Length > 0)
								{
									stringBuilder2.Append(stringBuilder.Replace("[mailCount]", num.ToString()).Replace("[mailContent]", this.sb.ToString()));
								}
								stringBuilder = new StringBuilder();
								this.sb = new StringBuilder();
								num = 0;
								stringBuilder.Append("<div class=\"day\">昨天 ([mailCount] 封)</div>");
								stringBuilder.Append("<table class=\"tablelist maillist\">");
								stringBuilder.Append("<tbody>[mailContent]</tbody>");
								stringBuilder.Append("</table>");
							}
							dateTime = this.modelMail.SendTime.Value;
							num++;
						}
						else if (this.modelMail.SendTime.Value.ToShortDateString().Equals(DateTime.Now.AddDays(-2.0).ToShortDateString()))
						{
							if (!dateTime.ToShortDateString().Equals(this.modelMail.SendTime.Value.ToShortDateString()))
							{
								if (stringBuilder.Length > 0)
								{
									stringBuilder2.Append(stringBuilder.Replace("[mailCount]", num.ToString()).Replace("[mailContent]", this.sb.ToString()));
								}
								stringBuilder = new StringBuilder();
								this.sb = new StringBuilder();
								num = 0;
								stringBuilder.Append("<div class=\"day\">" + DateConvert.GetDayName(this.modelMail.SendTime.Value) + " ([mailCount] 封)</div>");
								stringBuilder.Append("<table class=\"tablelist maillist\">");
								stringBuilder.Append("<tbody>[mailContent]</tbody>");
								stringBuilder.Append("</table>");
							}
							dateTime = this.modelMail.SendTime.Value;
							num++;
						}
						else
						{
							if (!dateTime.ToShortDateString().Equals(DateTime.Now.ToShortDateString()) || stringBuilder.Length == 0)
							{
								if (stringBuilder.Length > 0)
								{
									stringBuilder2.Append(stringBuilder.Replace("[mailCount]", num.ToString()).Replace("[mailContent]", this.sb.ToString()));
								}
								stringBuilder = new StringBuilder();
								this.sb = new StringBuilder();
								num = 0;
								stringBuilder.Append("<div class=\"day\">更早 ([mailCount] 封)</div>");
								stringBuilder.Append("<table class=\"tablelist maillist\">");
								stringBuilder.Append("<tbody>[mailContent]</tbody>");
								stringBuilder.Append("</table>");
								dateTime = DateTime.Now;
							}
							num++;
						}
						this.sb.Append("<tr onclick=\"maillistEdit('" + dataRow["MailID"].ToString() + "');\">");
						this.sb.Append("<td style=\"width: 40px;\"><input name=\"chkItem1\" type=\"checkbox\" class=\"checkboxes\" value=\"" + dataRow["MailID"].ToString() + "\" /></td>");
						this.sb.Append("<td style=\"width: 60px;\">" + text + "<div title='邮件投递成功' class='ci Ss' /></td>");
						this.sb.Append("<td style=\"width: 140px;\">" + (string.IsNullOrEmpty(text2) ? "(收件人未填写)" : ((text2.Length > 20) ? (text2.Substring(0, 20) + "...") : text2)) + "</td>");
						this.sb.Append(string.Concat(new object[]
						{
							"<td><a href=\"javascript:maillistEdit('",
							dataRow["MailID"].ToString(),
							"');\">",
							(dataRow["MailTitle"].ToString() == string.Empty) ? "(无主题)" : ((dataRow["MailTitle"].ToString().Length > 30) ? (dataRow["MailTitle"].ToString().Substring(0, 30) + "...") : dataRow["MailTitle"]),
							"</a></td>"
						}));
						this.sb.Append("<td style=\"width: 120px;\">" + DateConvert.getDateDiff(DateTime.Parse(dataRow["SendTime"].ToString())) + "</td>");
						string modelField = GetRecordByPageOrder.GetModelField("OA_Files", "SUM(FileSize)", "MailID='" + this.modelMail.MailID + "'");
						if (!string.IsNullOrEmpty(modelField) && modelField != "0")
						{
							this.sb.Append("<td style=\"width: 40px;\">" + FileConvert.GetKBFileSize(int.Parse(modelField)) + "</td>");
						}
						else
						{
							this.sb.Append("<td style=\"width: 40px;\">2KB</td>");
						}
						this.sb.Append("</tr>");
					}
					else
					{
						this.sb.Append("<tr class=\"gradeX\">");
						this.sb.Append("<td>&nbsp;</td>");
						this.sb.Append("<td>" + text + "</td>");
						this.sb.Append("<td>&nbsp;</td>");
						this.sb.Append("<td>" + (string.IsNullOrEmpty(text2) ? "(收件人未填写)" : ((text2.Length > 20) ? (text2.Substring(0, 20) + "...") : text2)) + "</td>");
						this.sb.Append(string.Concat(new object[]
						{
							"<td><span title=\"",
							dataRow["MailTitle"],
							"\">",
							(dataRow["MailTitle"].ToString() == string.Empty) ? "(无主题)" : ((dataRow["MailTitle"].ToString().Length > 30) ? (dataRow["MailTitle"].ToString().Substring(0, 30) + "...") : dataRow["MailTitle"]),
							"</span></td>"
						}));
						this.sb.Append("<td>" + dataRow["SendTime"] + "</td>");
						this.sb.Append("<td style=\"font-weight:none;\" colspan=\"2\">未找到草稿</td>");
						this.sb.Append("</tr>");
					}
				}
				catch (Exception)
				{
				}
			}
			if (stringBuilder.Length > 0)
			{
				stringBuilder2.Append(stringBuilder.Replace("[mailCount]", num.ToString()).Replace("[mailContent]", this.sb.ToString()));
			}
			context.Response.Clear();
			modelList.Content = stringBuilder2.ToString();
			modelList.totalCount = GetRecordByPageOrder.GetCount("OA_MailInfo", this._strWhere);
			modelList.totalPages = (modelList.totalCount + this._pageSize - 1) / this._pageSize;
			if (modelList.totalPages == 0)
			{
				modelList.Content = "<div class=nomail>没有草稿</div>";
				modelList.totalCount = 0;
				modelList.totalPages = 1;
			}
			context.Response.Write(JsonConvert.SerializeObject(modelList));
			context.Response.End();
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x00057A40 File Offset: 0x00055C40
		private void DraftDelete(HttpContext context)
		{
			string text = "0";
			AdminHomePage.OperateResult operateResult = new AdminHomePage.OperateResult();
			try
			{
				if (!string.IsNullOrEmpty(context.Request.Form["val"]))
				{
					text = "";
					this._idlist = StringPlus.SQLSafe(context.Request.Form["val"]);
					for (int i = 0; i < this._idlist.Split(new char[]
					{
						','
					}).Length; i++)
					{
						string text2 = this._idlist.Split(new char[]
						{
							','
						})[i];
						if (!string.IsNullOrEmpty(text2))
						{
							this.modelMail = this.bllMail.GetModel(new Guid(text2));
							if (this.modelMail != null)
							{
								this.bllMail.Update("IsDelete=1", text2);
								text += "1";
							}
							else
							{
								text += "2";
							}
						}
					}
				}
				if (text == "0")
				{
					operateResult.Result = "操作失败！请重新尝试或刷新页面。";
					operateResult.rType = "error";
				}
				else if (text.Contains("2"))
				{
					operateResult.Result = "部分操作失败！可能是ID不存在。";
					operateResult.rType = "info";
				}
				else
				{
					operateResult.Result = "操作成功！";
					operateResult.rType = "success";
				}
			}
			catch (Exception ex)
			{
				operateResult.Result = "未知错误！" + ex.Message;
				operateResult.rType = "error";
			}
			context.Response.Write(JsonConvert.SerializeObject(operateResult));
			context.Response.End();
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x00057BFC File Offset: 0x00055DFC
		private void GetDustbinMailList(HttpContext context)
		{
			if (context.Request.QueryString["page"] != null)
			{
				this._page = context.Request.QueryString["page"].ToString();
			}
			this._strWhere = string.Concat(new string[]
			{
				"(States = 1 and IsDelete = 0 and IsDustbin = 1 and SenderID = '",
				this._ac.UserId,
				"') OR (States = 1 and MailID IN (SELECT MailID FROM [OA_MailReceive] WHERE ReceiverID = '",
				this._ac.UserId,
				"' AND IsDelete=1))"
			});
			AdminHomePage.ModelList modelList = new AdminHomePage.ModelList();
			this.sb = new StringBuilder();
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			int num = 0;
			DateTime dateTime = DateTime.Now;
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_MailInfo", this._pageSize, int.Parse(this._page), "*", this._strWhere, "SendTime desc").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					string text = string.Empty;
					if (dataRow["MailRank"].ToString() == "0")
					{
						text += "<div title=\"邮件投递状态：紧急\" class=\"ci Zh\"></div>";
					}
					if ((bool)dataRow["IsFiles"])
					{
						text += "<div title=\"附件\" class=\"ci Ju\"></div>";
					}
					string cname = new OA.BLL.aspnet_Users().GetCName((Guid)dataRow["SenderID"]);
					this.modelMail = this.bllMail.GetModel(Guid.Parse(dataRow["MailID"].ToString()));
					if (this.modelMail != null)
					{
						if (this.modelMail.SendTime.Value.ToShortDateString().Equals(DateTime.Now.ToShortDateString()))
						{
							if (stringBuilder.Length == 0)
							{
								stringBuilder = new StringBuilder();
								stringBuilder.Append("<div class=\"day\">今天 ([mailCount] 封)</div>");
								stringBuilder.Append("<table class=\"tablelist maillist\">");
								stringBuilder.Append("<tbody>[mailContent]</tbody>");
								stringBuilder.Append("</table>");
							}
							dateTime = this.modelMail.SendTime.Value;
							num++;
						}
						else if (this.modelMail.SendTime.Value.ToShortDateString().Equals(DateTime.Now.AddDays(-1.0).ToShortDateString()))
						{
							if (!dateTime.ToShortDateString().Equals(this.modelMail.SendTime.Value.ToShortDateString()))
							{
								if (stringBuilder.Length > 0)
								{
									stringBuilder2.Append(stringBuilder.Replace("[mailCount]", num.ToString()).Replace("[mailContent]", this.sb.ToString()));
								}
								stringBuilder = new StringBuilder();
								this.sb = new StringBuilder();
								num = 0;
								stringBuilder.Append("<div class=\"day\">昨天 ([mailCount] 封)</div>");
								stringBuilder.Append("<table class=\"tablelist maillist\">");
								stringBuilder.Append("<tbody>[mailContent]</tbody>");
								stringBuilder.Append("</table>");
							}
							dateTime = this.modelMail.SendTime.Value;
							num++;
						}
						else if (this.modelMail.SendTime.Value.ToShortDateString().Equals(DateTime.Now.AddDays(-2.0).ToShortDateString()))
						{
							if (!dateTime.ToShortDateString().Equals(this.modelMail.SendTime.Value.ToShortDateString()))
							{
								if (stringBuilder.Length > 0)
								{
									stringBuilder2.Append(stringBuilder.Replace("[mailCount]", num.ToString()).Replace("[mailContent]", this.sb.ToString()));
								}
								stringBuilder = new StringBuilder();
								this.sb = new StringBuilder();
								num = 0;
								stringBuilder.Append("<div class=\"day\">" + DateConvert.GetDayName(this.modelMail.SendTime.Value) + " ([mailCount] 封)</div>");
								stringBuilder.Append("<table class=\"tablelist maillist\">");
								stringBuilder.Append("<tbody>[mailContent]</tbody>");
								stringBuilder.Append("</table>");
							}
							dateTime = this.modelMail.SendTime.Value;
							num++;
						}
						else
						{
							if (!dateTime.ToShortDateString().Equals(DateTime.MinValue.ToShortDateString()) || stringBuilder.Length == 0)
							{
								if (stringBuilder.Length > 0)
								{
									stringBuilder2.Append(stringBuilder.Replace("[mailCount]", num.ToString()).Replace("[mailContent]", this.sb.ToString()));
								}
								stringBuilder = new StringBuilder();
								this.sb = new StringBuilder();
								num = 0;
								stringBuilder.Append("<div class=\"day\">更早 ([mailCount] 封)</div>");
								stringBuilder.Append("<table class=\"tablelist maillist\">");
								stringBuilder.Append("<tbody>[mailContent]</tbody>");
								stringBuilder.Append("</table>");
								dateTime = DateTime.MinValue;
							}
							num++;
						}
						this.sb.Append("<tr onclick=\"maillistEdit('" + dataRow["MailID"].ToString() + "');\">");
						this.sb.Append("<td style=\"width: 40px;\"><input name=\"chkItem1\" type=\"checkbox\" class=\"checkboxes\" value=\"" + dataRow["MailID"].ToString() + "\" /></td>");
						this.sb.Append("<td style=\"width: 60px;\">" + text + "<div title='邮件投递成功' class='ci Ss' /></td>");
						this.sb.Append("<td style=\"width: 140px;\">" + (string.IsNullOrEmpty(cname) ? "(收件人未填写)" : ((cname.Length > 20) ? (cname.Substring(0, 20) + "...") : cname)) + "</td>");
						this.sb.Append(string.Concat(new object[]
						{
							"<td><a href=\"javascript:maillistEdit('",
							dataRow["MailID"].ToString(),
							"');\">",
							(dataRow["MailTitle"].ToString() == string.Empty) ? "(无主题)" : ((dataRow["MailTitle"].ToString().Length > 30) ? (dataRow["MailTitle"].ToString().Substring(0, 30) + "...") : dataRow["MailTitle"]),
							"</a></td>"
						}));
						this.sb.Append("<td style=\"width: 120px;\">" + DateConvert.getDateDiff(DateTime.Parse(dataRow["SendTime"].ToString())) + "</td>");
						string modelField = GetRecordByPageOrder.GetModelField("OA_Files", "SUM(FileSize)", "MailID='" + this.modelMail.MailID + "'");
						if (!string.IsNullOrEmpty(modelField))
						{
							this.sb.Append("<td style=\"width: 40px;\">" + FileConvert.GetKBFileSize(int.Parse(modelField)) + "</td>");
						}
						else
						{
							this.sb.Append("<td style=\"width: 40px;\">2KB</td>");
						}
						this.sb.Append("</tr>");
					}
				}
				catch (Exception)
				{
				}
			}
			if (stringBuilder.Length > 0)
			{
				stringBuilder2.Append(stringBuilder.Replace("[mailCount]", num.ToString()).Replace("[mailContent]", this.sb.ToString()));
			}
			context.Response.Clear();
			modelList.Content = stringBuilder2.ToString();
			modelList.totalCount = GetRecordByPageOrder.GetCount("OA_MailInfo", this._strWhere);
			modelList.totalPages = (modelList.totalCount + this._pageSize - 1) / this._pageSize;
			if (modelList.totalPages == 0)
			{
				modelList.Content = "<div class=nomail>没有邮件</div>";
				modelList.totalCount = 0;
				modelList.totalPages = 1;
			}
			context.Response.Write(JsonConvert.SerializeObject(modelList));
			context.Response.End();
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x00058478 File Offset: 0x00056678
		private void MailDustbinDelete(HttpContext context)
		{
			string text = "0";
			AdminHomePage.OperateResult operateResult = new AdminHomePage.OperateResult();
			try
			{
				if (!string.IsNullOrEmpty(context.Request.Form["val"]))
				{
					text = "";
					this._idlist = StringPlus.SQLSafe(context.Request.Form["val"]);
					for (int i = 0; i < this._idlist.Split(new char[]
					{
						','
					}).Length; i++)
					{
						string text2 = this._idlist.Split(new char[]
						{
							','
						})[i];
						if (!string.IsNullOrEmpty(text2))
						{
							this.modelMail = this.bllMail.GetModel(new Guid(text2));
							string a = this.modelMail.SenderID.ToString();
							if (a != this._ac.UserId)
							{
								int receiveId = (int)this.bllMR.GetList(string.Concat(new string[]
								{
									"MailID='",
									text2,
									"' and ReceiverID='",
									this._ac.UserId,
									"'"
								})).Tables[0].Rows[0]["ReceiveId"];
								this.modelMR = this.bllMR.GetModel(receiveId);
								if (this.modelMR != null)
								{
									this.bllMR.Delete(receiveId);
									text += "1";
								}
								else
								{
									text += "2";
								}
							}
							else
							{
								this.modelMail = this.bllMail.GetModel(Guid.Parse(text2));
								if (this.modelMail != null)
								{
									this.bllMail.Update("IsDelete=1", text2);
									text += "1";
								}
								else
								{
									text += "2";
								}
							}
						}
					}
				}
				if (text == "0")
				{
					operateResult.Result = "操作失败！请重新尝试或刷新页面。";
					operateResult.rType = "error";
				}
				else if (text.Contains("2"))
				{
					operateResult.Result = "部分操作失败！可能是ID不存在。";
					operateResult.rType = "info";
				}
				else
				{
					operateResult.Result = "操作成功！";
					operateResult.rType = "success";
				}
			}
			catch (Exception ex)
			{
				operateResult.Result = "未知错误！" + ex.Message;
				operateResult.rType = "error";
			}
			context.Response.Write(JsonConvert.SerializeObject(operateResult));
			context.Response.End();
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x00058738 File Offset: 0x00056938
		private void MailDustbinRestore(HttpContext context)
		{
			string text = "0";
			AdminHomePage.OperateResult operateResult = new AdminHomePage.OperateResult();
			try
			{
				if (!string.IsNullOrEmpty(context.Request.Form["val"]))
				{
					text = "";
					this._idlist = StringPlus.SQLSafe(context.Request.Form["val"]);
					for (int i = 0; i < this._idlist.Split(new char[]
					{
						','
					}).Length; i++)
					{
						string text2 = this._idlist.Split(new char[]
						{
							','
						})[i];
						if (!string.IsNullOrEmpty(text2))
						{
							this.modelMail = this.bllMail.GetModel(new Guid(text2));
							string a = this.modelMail.SenderID.ToString();
							if (a != this._ac.UserId)
							{
								int receiveId = (int)this.bllMR.GetList(string.Concat(new string[]
								{
									"MailID='",
									text2,
									"' and ReceiverID='",
									this._ac.UserId,
									"'"
								})).Tables[0].Rows[0]["ReceiveId"];
								this.modelMR = this.bllMR.GetModel(receiveId);
								if (this.bllMR != null)
								{
									this.bllMR.Update("IsDelete = 0", receiveId.ToString());
									text += "1";
								}
								else
								{
									text += "2";
								}
							}
							else
							{
								this.modelMail = this.bllMail.GetModel(Guid.Parse(text2));
								if (this.bllMail != null)
								{
									this.bllMail.Update("IsDustbin = 0", text2);
									text += "1";
								}
								else
								{
									text += "2";
								}
							}
						}
					}
				}
				if (text == "0")
				{
					operateResult.Result = "操作失败！请重新尝试或刷新页面。";
					operateResult.rType = "error";
				}
				else if (text.Contains("2"))
				{
					operateResult.Result = "部分操作失败！可能是ID不存在。";
					operateResult.rType = "info";
				}
				else
				{
					operateResult.Result = "操作成功！";
					operateResult.rType = "success";
				}
			}
			catch (Exception ex)
			{
				operateResult.Result = "未知错误！" + ex.Message;
				operateResult.rType = "error";
			}
			context.Response.Write(JsonConvert.SerializeObject(operateResult));
			context.Response.End();
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x00058A04 File Offset: 0x00056C04
		private void GetMailReceipt(HttpContext context)
		{
			if (context.Request.QueryString["page"] != null)
			{
				this._page = context.Request.QueryString["page"].ToString();
			}
			string orderConditon = "ReadTime desc";
			this._strWhere = "MailID='" + context.Request.Form["id"] + "'";
			AdminHomePage.ModelList modelList = new AdminHomePage.ModelList();
			this.sb = new StringBuilder();
			foreach (object obj in GetRecordByPageOrder.GetListByPage("OA_MailReceive", this._pageSize, int.Parse(this._page), "*", this._strWhere, orderConditon).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					this.sb.Append("<tr>");
					this.sb.Append("<td>" + this.blluser.GetCName(new Guid(dataRow["ReceiverID"].ToString())) + "</td>");
					this.sb.Append("<td>" + (bool.Parse(dataRow["IsRead"].ToString()) ? "<font color=green>是</font>" : "否") + "</td>");
					this.sb.Append("<td>" + dataRow["ReadTime"].ToString() + "</td>");
					this.sb.Append("<td>" + (bool.Parse(dataRow["IsReceipt"].ToString()) ? "<font color=green>是</font>" : "否") + "</td>");
					this.sb.Append("<td>" + dataRow["ReceiptSummary"].ToString() + "</td>");
					this.sb.Append("<td>");
					int num = 1;
					foreach (object obj2 in new OA.BLL.OA_MailReceiptFiles().GetList("ReceiveID=" + dataRow["receiveId"].ToString()).Tables[0].Rows)
					{
						DataRow dataRow2 = (DataRow)obj2;
						this.sb.AppendFormat("<a href=\"{0}\" target=_blank>[附件{1}]</a>", dataRow2["FilePath"].ToString(), num);
						num++;
					}
					this.sb.Append("</td>");
					this.sb.Append("</tr>");
				}
				catch (Exception)
				{
				}
			}
			context.Response.Clear();
			modelList.Content = this.sb.ToString();
			modelList.totalCount = GetRecordByPageOrder.GetCount("OA_MailReceive", this._strWhere);
			modelList.totalPages = (modelList.totalCount + this._pageSize - 1) / this._pageSize;
			if (modelList.totalPages == 0)
			{
				modelList.Content = "<tr><td colspan=\"7\">暂无数据</td></tr>";
				modelList.totalCount = 0;
				modelList.totalPages = 1;
			}
			context.Response.Write(JsonConvert.SerializeObject(modelList));
			context.Response.End();
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x00058DC4 File Offset: 0x00056FC4
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000998 RID: 2456
		private OA.BLL.OA_MailInfo bllMail = new OA.BLL.OA_MailInfo();

		// Token: 0x04000999 RID: 2457
		private OA.Model.OA_MailInfo modelMail = new OA.Model.OA_MailInfo();

		// Token: 0x0400099A RID: 2458
		private OA.BLL.OA_MailReceive bllMR = new OA.BLL.OA_MailReceive();

		// Token: 0x0400099B RID: 2459
		private OA.Model.OA_MailReceive modelMR = new OA.Model.OA_MailReceive();

		// Token: 0x0400099C RID: 2460
		private OA.BLL.OA_MailTypes bllType = new OA.BLL.OA_MailTypes();

		// Token: 0x0400099D RID: 2461
		private OA.Model.OA_MailTypes modelType = new OA.Model.OA_MailTypes();

		// Token: 0x0400099E RID: 2462
		private OA.BLL.aspnet_Users blluser = new OA.BLL.aspnet_Users();

		// Token: 0x0400099F RID: 2463
		private OA.BLL.JC_Message bllmessage = new OA.BLL.JC_Message();

		// Token: 0x040009A0 RID: 2464
		private OA.Model.JC_Message modelmessage = new OA.Model.JC_Message();

		// Token: 0x040009A1 RID: 2465
		private OA.BLL.JC_MessageRead bllMessageRead = new OA.BLL.JC_MessageRead();

		// Token: 0x040009A2 RID: 2466
		private OA.Model.JC_MessageRead modelMessageRead = new OA.Model.JC_MessageRead();

		// Token: 0x040009A3 RID: 2467
		private string _idlist = "";

		// Token: 0x040009A4 RID: 2468
		private string _type = "";

		// Token: 0x040009A5 RID: 2469
		private string _page = "1";

		// Token: 0x040009A6 RID: 2470
		private string _strWhere = "1=1";

		// Token: 0x040009A7 RID: 2471
		private int _pageSize = 15;

		// Token: 0x040009A8 RID: 2472
		private StringBuilder sb = new StringBuilder();

		// Token: 0x040009A9 RID: 2473
		private AdminCommonJC _ac = new AdminCommonJC();
	}
}
