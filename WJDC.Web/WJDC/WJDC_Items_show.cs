using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ThoughtWorks.QRCode.Codec;
using WJDC.BLL;
using WJDC.Common;
using WJDC.Model;
using YunEdu.Authority;
using YunEdu.Common;
using YunEdu.DBUtility;

namespace WJDC.Web.WJDC
{
	// Token: 0x0200000A RID: 10
	public class WJDC_Items_show : AdminCommonJC
	{
		// Token: 0x06000046 RID: 70 RVA: 0x00006878 File Offset: 0x00004A78
		protected void Page_Load(object sender, EventArgs e)
		{
			try
			{
				if (!string.IsNullOrEmpty(base.Request.QueryString["SuerveryId"]))
				{
					Guid.TryParse(base.Request.QueryString["SuerveryId"], out this.SuerveryId);
				}
				if (!string.IsNullOrEmpty(base.Request.QueryString["Status"]))
				{
					this.Stutas = base.Request.QueryString["Status"].ToString();
				}
				if (!string.IsNullOrEmpty(base.Request.QueryString["ResponseUsersId"]))
				{
					Guid.TryParse(base.Request.QueryString["ResponseUsersId"], out this.ResponseUsersId);
				}
				if (!base.IsPostBack)
				{
					if (this.Stutas == "mobile")
					{
						this.btnDownload.Visible = false;
						this.btnSubmit.Visible = false;
						this.imgCoder.Visible = false;
					}
					if (this.Stutas == "show")
					{
						try
						{
							AdminCommonJC adminCommonJC = new AdminCommonJC();
							if (adminCommonJC.UserId == "")
							{
								WJDC.Common.MessageBox.Show(this, "你没有权限");
								return;
							}
							this.btnDownload.Visible = true;
						}
						catch
						{
							this.ResponseUsersId = Guid.Empty;
							WJDC.Common.MessageBox.Show(this, "你没有权限");
							return;
						}
					}
					this.modelSurveys = new WJDC.BLL.WJDC_Surveys().GetModel(this.SuerveryId);
					if (this.modelSurveys == null)
					{
						throw new Exception("当前问卷调查不存在或已删除!");
					}
					this.ShowItems();
					if (this.Stutas == "answer")
					{
						if (this.modelSurveys.Status == 1.ToString())
						{
							this.rptList.Visible = false;
							WJDC.Common.MessageBox.Show(this, "问卷未开始发布!");
							return;
						}
						if (this.modelSurveys.Status == 2.ToString())
						{
							this.rptList.Visible = false;
							WJDC.Common.MessageBox.Show(this, "问卷已暂停发布!");
							return;
						}
						if (this.modelSurveys.Status == 4.ToString())
						{
							this.rptList.Visible = false;
							WJDC.Common.MessageBox.Show(this, "问卷已结束!");
							return;
						}
						if (DateTime.Now < this.modelSurveys.StartDate && DateTime.Now > this.modelSurveys.EndDate)
						{
							this.rptList.Visible = false;
							WJDC.Common.MessageBox.Show(this, "问卷已过期!");
							return;
						}
						if (this.modelSurveys.Status == 3.ToString())
						{
							this.btnSubmit.Visible = true;
						}
						AdminCommonJC adminCommonJC = new AdminCommonJC();
						base.CheckIsHistory(false);
						if (this.modelSurveys.IsAnonymity)
						{
							WJDC.Model.WJDC_ResponseUsers wjdc_ResponseUsers = new WJDC.Model.WJDC_ResponseUsers();
							if (adminCommonJC.UserId != Guid.Empty.ToString() && new WJDC.BLL.WJDC_RangeUnits().GetRecordCount(string.Concat(new object[]
							{
								"SuerveryId='",
								this.SuerveryId,
								"'AND RangeColumnId=",
								adminCommonJC.modelAreaUser.ColumnID
							})) > 0 && this.bllResponseUsers.GetRecordCount(string.Concat(new object[]
							{
								"SuerveryId='",
								this.SuerveryId,
								"''",
								this.SuerveryId,
								"'and UserId='",
								adminCommonJC.UserId,
								"'and PostTime is not null"
							})) >= this.modelSurveys.AnswerNum)
							{
								this.btnSubmit.Visible = false;
								WJDC.Common.MessageBox.Show(this, "您已答卷，不能重复答卷");
							}
							else if ((!(adminCommonJC.UserId != Guid.Empty.ToString()) || new WJDC.BLL.WJDC_RangeUnits().GetRecordCount(string.Concat(new object[]
							{
								"SuerveryId='",
								this.SuerveryId,
								"'AND RangeColumnId=",
								adminCommonJC.modelAreaUser.ColumnID
							})) <= 0) && this.bllResponseUsers.GetRecordCount(string.Concat(new object[]
							{
								"SuerveryId='",
								this.SuerveryId,
								"'and FromIP='",
								IPHelper.GetHostAddress(),
								"'and PostTime is not null"
							})) >= this.modelSurveys.AnswerNum)
							{
								this.btnSubmit.Visible = false;
								WJDC.Common.MessageBox.Show(this, "您已答卷，不能重复答卷");
							}
							else if (adminCommonJC.UserId == Guid.Empty.ToString())
							{
								wjdc_ResponseUsers = this.bllResponseUsers.GetModel(this.modelSurveys.Id, IPHelper.GetHostAddress());
								if (wjdc_ResponseUsers != null && this.bllResponseUsers.GetRecordCount(string.Concat(new object[]
								{
									"SuerveryId='",
									this.modelSurveys.Id,
									"'and FromIP='",
									IPHelper.GetHostAddress(),
									"'and PostTime is null"
								})) < 2)
								{
									wjdc_ResponseUsers.StartTime = new DateTime?(DateTime.Now);
									this.bllResponseUsers.Update(wjdc_ResponseUsers);
								}
								else
								{
									wjdc_ResponseUsers = new WJDC.Model.WJDC_ResponseUsers();
									wjdc_ResponseUsers.ColumnId = this.modelSurveys.ColumnId;
									wjdc_ResponseUsers.ColumnPath = this.modelSurveys.ColumnPath;
									wjdc_ResponseUsers.StartTime = new DateTime?(DateTime.Now);
									wjdc_ResponseUsers.SuerveryId = this.modelSurveys.Id;
									wjdc_ResponseUsers.UserId = new Guid(adminCommonJC.UserId);
									wjdc_ResponseUsers.TermId = this.modelSurveys.TermId;
									wjdc_ResponseUsers.SchoolYear = this.modelSurveys.SchoolYear;
									wjdc_ResponseUsers.FromIP = IPHelper.GetHostAddress();
									this.bllResponseUsers.Add(wjdc_ResponseUsers);
								}
							}
							else
							{
								wjdc_ResponseUsers = this.bllResponseUsers.GetModel(this.modelSurveys.Id, new Guid(adminCommonJC.UserId));
								if (wjdc_ResponseUsers == null)
								{
									wjdc_ResponseUsers = new WJDC.Model.WJDC_ResponseUsers();
									wjdc_ResponseUsers.ColumnId = this.modelSurveys.ColumnId;
									wjdc_ResponseUsers.ColumnPath = this.modelSurveys.ColumnPath;
									wjdc_ResponseUsers.StartTime = new DateTime?(DateTime.Now);
									wjdc_ResponseUsers.SuerveryId = this.modelSurveys.Id;
									wjdc_ResponseUsers.UserId = new Guid(adminCommonJC.UserId);
									wjdc_ResponseUsers.TermId = this.modelSurveys.TermId;
									wjdc_ResponseUsers.SchoolYear = this.modelSurveys.SchoolYear;
									wjdc_ResponseUsers.FromIP = IPHelper.GetHostAddress();
									this.bllResponseUsers.Add(wjdc_ResponseUsers);
								}
								else
								{
									wjdc_ResponseUsers.StartTime = new DateTime?(DateTime.Now);
									wjdc_ResponseUsers.FromIP = IPHelper.GetHostAddress();
									this.bllResponseUsers.Update(wjdc_ResponseUsers);
								}
							}
						}
						else
						{
							if (new WJDC.BLL.WJDC_RangeUsers().GetRecordCount(string.Concat(new object[]
							{
								"SuerveryId='",
								this.SuerveryId,
								"'and UserId='",
								adminCommonJC.UserId,
								"'"
							})) <= 0 && new WJDC.BLL.WJDC_RangeUnits().GetRecordCount(string.Concat(new object[]
							{
								"SuerveryId='",
								this.SuerveryId,
								"'and RangeColumnId=",
								adminCommonJC.modelAreaUser.ColumnID
							})) <= 0)
							{
								this.btnSubmit.Visible = false;
								this.rptList.Visible = false;
								WJDC.Common.MessageBox.Show(this, "你没有权限查看");
								return;
							}
							if (this.bllResponseUsers.GetRecordCount(string.Concat(new object[]
							{
								"SuerveryId='",
								this.SuerveryId,
								"'and UserId='",
								adminCommonJC.UserId,
								"'and PostTime is not null"
							})) >= this.modelSurveys.AnswerNum)
							{
								this.btnSubmit.Visible = false;
								WJDC.Common.MessageBox.Show(this, "您已超过答卷次数");
							}
							else
							{
								WJDC.Model.WJDC_ResponseUsers wjdc_ResponseUsers = this.bllResponseUsers.GetModel(this.modelSurveys.Id, new Guid(adminCommonJC.UserId));
								if (wjdc_ResponseUsers == null)
								{
									wjdc_ResponseUsers = new WJDC.Model.WJDC_ResponseUsers();
									wjdc_ResponseUsers.ColumnId = this.modelSurveys.ColumnId;
									wjdc_ResponseUsers.ColumnPath = this.modelSurveys.ColumnPath;
									wjdc_ResponseUsers.StartTime = new DateTime?(DateTime.Now);
									wjdc_ResponseUsers.SuerveryId = this.modelSurveys.Id;
									wjdc_ResponseUsers.UserId = new Guid(adminCommonJC.UserId);
									wjdc_ResponseUsers.TermId = this.modelSurveys.TermId;
									wjdc_ResponseUsers.SchoolYear = this.modelSurveys.SchoolYear;
									wjdc_ResponseUsers.FromIP = IPHelper.GetHostAddress();
									this.bllResponseUsers.Add(wjdc_ResponseUsers);
								}
								else
								{
									wjdc_ResponseUsers.StartTime = new DateTime?(DateTime.Now);
									wjdc_ResponseUsers.FromIP = IPHelper.GetHostAddress();
									this.bllResponseUsers.Update(wjdc_ResponseUsers);
								}
								if (this.modelSurveys.Status == 3.ToString() && this.bllResponseOptions.GetRecordCount(string.Concat(new object[]
								{
									"SuerveryId='",
									this.SuerveryId,
									"'and UserId='",
									adminCommonJC.UserId,
									"'"
								})) == 0)
								{
									this.btnSubmit.Visible = true;
								}
							}
						}
					}
					this.Coder();
				}
			}
			catch (Exception ex)
			{
				LogHelper.AddErrorLog(ex.Message);
			}
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00007380 File Offset: 0x00005580
		private void ShowItems()
		{
			this.lblTitle.Text = this.modelSurveys.Title;
			this.lblDesc.Text = this.modelSurveys.Memo;
			DataTable dataSource = new WJDC.BLL.WJDC_Items().GetList("SuerveryId='" + this.modelSurveys.Id + "'order by SortId").Tables[0];
			this.dtOptions = new WJDC.BLL.WJDC_Options().GetList("SuerveryId='" + this.modelSurveys.Id + "'order by SortId").Tables[0];
			this.rptList.DataSource = dataSource;
			this.rptList.DataBind();
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00007444 File Offset: 0x00005644
		protected void rptList_ItemDataBound(object sender, RepeaterItemEventArgs e)
		{
			try
			{
				DataRowView dataRowView = e.Item.DataItem as DataRowView;
				int responseUsersCount = this.bllResponseOptions.GetResponseUsersCount((Guid)dataRowView["Id"], "");
				DataTable dataTable = this.bllResponseOptions.GetList("id='" + Guid.Empty + "'").Tables[0];
				if (this.Stutas == "show")
				{
					if (this.ResponseUsersId != Guid.Empty)
					{
						dataTable = this.bllResponseOptions.GetList(string.Concat(new object[]
						{
							"SuerveryId='",
							this.SuerveryId,
							"' and ResponseUsersId='",
							this.ResponseUsersId,
							"' and ItemId='",
							dataRowView["Id"],
							"'"
						})).Tables[0];
					}
				}
				if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
				{
					Literal literal = e.Item.FindControl("liCheck") as Literal;
					if ((int)dataRowView["itemType"] == 2 || (int)dataRowView["itemType"] == 4)
					{
						this.dtOptions.DefaultView.RowFilter = "ItemId='" + dataRowView["Id"] + "'";
						this.dvOptions = this.dtOptions.DefaultView;
						this._sbHtml.Clear();
						this._sbHtml.Append("<div class=\"icheckbox_div\"><span>");
						for (int i = 0; i < this.dvOptions.Count; i++)
						{
							this._controlID = string.Concat(new object[]
							{
								this.rptList.ClientID,
								"_ctl",
								e.Item.ItemIndex,
								"_ct",
								i
							});
							this._sbHtml.Append(string.Concat(new object[]
							{
								"<input id=\"",
								this._controlID,
								"\" type=\"radio\" name=\"",
								this.rptList.ClientID,
								"_ctl",
								e.Item.ItemIndex,
								"\" value=\"",
								this.dvOptions[i]["id"],
								"\" ",
								(dataTable.Rows.Count > 0 && dataTable.Rows[0]["OptionId"].ToString() == this.dvOptions[i]["id"].ToString()) ? "checked=\"checked\"" : string.Empty,
								" >"
							}));
							if (!string.IsNullOrEmpty(this.dvOptions[i]["OptionImg"].ToString()))
							{
								this._sbHtml.Append(string.Concat(new object[]
								{
									"<label for=\"",
									this._controlID,
									"\" style=\"margin-right:28px\"><img style=\"max-width:650px;display:initial;border:solid 2px #eeeeee;margin-bottom:5px;margin-top: 5px;\" src=\"",
									this.dvOptions[i]["OptionImg"],
									"\"><span>",
									this.dvOptions[i]["OptionTitle"],
									"</span></label>"
								}));
							}
							else if (!string.IsNullOrEmpty(this.dvOptions[i]["OptionFile"].ToString()))
							{
								this._sbHtml.Append(string.Concat(new object[]
								{
									"<label for=\"",
									this._controlID,
									"\" style=\"margin-right:30px\"><a href=\"",
									this.dvOptions[i]["OptionFile"],
									"\" target=\"_blank\" style=\"text-decoration: underline;\">",
									this.dvOptions[i]["OptionFileName"],
									"</a><span>",
									this.dvOptions[i]["OptionTitle"],
									"</span></label>"
								}));
							}
							else
							{
								this._sbHtml.Append(string.Concat(new object[]
								{
									"<label for=\"",
									this._controlID,
									"\" style=\"margin-right:30px\">",
									this.dvOptions[i]["OptionTitle"],
									"</label>"
								}));
							}
							if ((int)dataRowView["itemType"] == 4)
							{
								double num = (double)this.bllOptions.GetSelectedNum((Guid)this.dvOptions[i]["id"]);
								double num2 = num / double.Parse(responseUsersCount.ToString()) * 100.0;
								if (double.IsNaN(num2))
								{
									num2 = 0.0;
								}
								else
								{
									num2 = Math.Round(num2, 2);
								}
								this._sbHtml.Append(string.Concat(new object[]
								{
									"<span style=\"color:#ff6600;\">",
									num,
									"票</span>(",
									num2,
									"%)"
								}));
							}
							if (this.dvOptions.Count - i != 1)
							{
								this._sbHtml.Append("<br>");
							}
						}
						this._sbHtml.Append("</span></div>");
						literal.Text = this._sbHtml.ToString();
					}
					else if ((int)dataRowView["itemType"] == 3 || (int)dataRowView["itemType"] == 5)
					{
						this.dtOptions.DefaultView.RowFilter = "ItemId='" + dataRowView["Id"] + "'";
						this.dvOptions = this.dtOptions.DefaultView;
						this._sbHtml.Clear();
						this._sbHtml.Append("<div class=\"icheckbox_div\">");
						if ((int)dataRowView["MaxSelect"] == 0)
						{
							this._sbHtml.Append("<span style=\"font-size:10pt;color:#ADAAAD;\">（最少选择" + dataRowView["MinSelect"] + "项）</span>");
						}
						else
						{
							this._sbHtml.Append(string.Concat(new object[]
							{
								"<span style=\"font-size:10pt;color:#ADAAAD;\">（最少选择",
								dataRowView["MinSelect"],
								"项 , 最多选择",
								dataRowView["MaxSelect"],
								"项）</span>"
							}));
						}
						this._sbHtml.Append("<table>");
						for (int i = 0; i < this.dvOptions.Count; i++)
						{
							dataTable.DefaultView.RowFilter = "OptionId='" + this.dvOptions[i]["id"] + "'";
							this._sbHtml.Append("<tr><td><span>");
							this._controlID = string.Concat(new object[]
							{
								this.rptList.ClientID,
								"_ctl",
								e.Item.ItemIndex,
								"_ct",
								i
							});
							this._sbHtml.Append(string.Concat(new object[]
							{
								"<input id=\"",
								this._controlID,
								"\" type=\"checkbox\" name=\"",
								this.rptList.ClientID,
								"_ctl",
								e.Item.ItemIndex,
								"\" ",
								(dataTable.DefaultView.Count > 0) ? "checked=\"checked\"" : string.Empty,
								" value=\"",
								this.dvOptions[i]["id"],
								"\">"
							}));
							if (!string.IsNullOrEmpty(this.dvOptions[i]["OptionImg"].ToString()))
							{
								this._sbHtml.Append(string.Concat(new object[]
								{
									"<label for=\"",
									this._controlID,
									"\" style=\"margin-right:28px\"><img style=\"max-width:650px;display:initial;border:solid 2px #eeeeee;margin-bottom:5px;margin-top: 5px;\" src=\"",
									this.dvOptions[i]["OptionImg"],
									"\"><span>",
									this.dvOptions[i]["OptionTitle"],
									"</span></label>"
								}));
							}
							else if (!string.IsNullOrEmpty(this.dvOptions[i]["OptionFile"].ToString()))
							{
								this._sbHtml.Append(string.Concat(new object[]
								{
									"<label for=\"",
									this._controlID,
									"\" style=\"margin-right:30px\"><a href=\"",
									this.dvOptions[i]["OptionFile"],
									"\" target=\"_blank\" style=\"text-decoration: underline;\">",
									this.dvOptions[i]["OptionFileName"],
									"</a><span>",
									this.dvOptions[i]["OptionTitle"],
									"</span></label>"
								}));
							}
							else
							{
								this._sbHtml.Append(string.Concat(new object[]
								{
									"<label for=\"",
									this._controlID,
									"\" style=\"margin-right:30px\">",
									this.dvOptions[i]["OptionTitle"],
									"</label>"
								}));
							}
							if ((int)dataRowView["itemType"] == 5)
							{
								double num = (double)this.bllOptions.GetSelectedNum((Guid)this.dvOptions[i]["id"]);
								double num2 = num / double.Parse(responseUsersCount.ToString()) * 100.0;
								if (double.IsNaN(num2))
								{
									num2 = 0.0;
								}
								else
								{
									num2 = Math.Round(num2, 2);
								}
								this._sbHtml.Append(string.Concat(new object[]
								{
									"<span style=\"color:#ff6600;\">",
									num,
									"票</span>(",
									num2,
									"%)"
								}));
							}
							this._sbHtml.Append("</span></td></tr>");
						}
						this._sbHtml.Append("</table></div>");
						literal.Text = this._sbHtml.ToString();
					}
					else if ((int)dataRowView["itemType"] == 1)
					{
						this._controlID = string.Concat(new object[]
						{
							this.rptList.ClientID,
							"_ctl",
							e.Item.ItemIndex,
							"_ct0"
						});
						literal.Text = string.Concat(new object[]
						{
							"<div class=\"icheckbox_div\"><input type=\"text\" id=\"",
							this._controlID,
							"\" style=\"height:24px;width:300px;\" value=\"",
							(dataTable.Rows.Count > 0) ? dataTable.Rows[0]["AnswerText"] : string.Empty,
							"\"></div>"
						});
					}
				}
			}
			catch (Exception ex)
			{
				LogHelper.AddErrorLog(ex.Message);
			}
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00008168 File Offset: 0x00006368
		protected void btnDownload_Click(object sender, EventArgs e)
		{
			this.modelSurveys = new WJDC.BLL.WJDC_Surveys().GetModel(this.SuerveryId);
			Random random = new Random();
			string str = DateTime.Now.ToString("yyyyMMddhhmm") + random.Next() + ".doc";
			base.Response.Buffer = true;
			base.Response.Clear();
			base.Response.ClearContent();
			base.Response.ClearHeaders();
			base.Response.AppendHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode(str, Encoding.UTF8));
			base.Response.ContentType = "application/ms-word";
			base.Response.Charset = "UTF-8";
			base.Response.HeaderEncoding = Encoding.UTF8;
			base.Response.ContentEncoding = Encoding.UTF8;
			StringWriter stringWriter = new StringWriter(new CultureInfo("ZH-CN", true));
			stringWriter.WriteLine(this.modelSurveys.Title);
			stringWriter.WriteLine("");
			if (this.ResponseUsersId != Guid.Empty)
			{
				stringWriter.WriteLine(this.Joining());
			}
			else
			{
				stringWriter.WriteLine(this.JoiningSuervrys());
			}
			base.Response.Write(stringWriter);
			base.Response.End();
			stringWriter.Dispose();
		}

		// Token: 0x0600004A RID: 74 RVA: 0x000082E0 File Offset: 0x000064E0
		public string Joining()
		{
			int num = 1;
			WJDC.Model.WJDC_ResponseUsers wjdc_ResponseUsers = new WJDC.Model.WJDC_ResponseUsers();
			wjdc_ResponseUsers = new WJDC.BLL.WJDC_ResponseUsers().GetModel(this.ResponseUsersId);
			DataTable dataTable = new WJDC.BLL.WJDC_Items().GetList("SuerveryId='" + this.SuerveryId + "' order by SortId").Tables[0];
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				string arg = string.Empty;
				if (dataTable.Rows.Count > 0)
				{
					arg = dataRow["ItemTitle"].ToString() + "[" + new WJDC.BLL.WJDC_Items().GetItemTypeName((int)dataRow["ItemType"]) + "]";
				}
				DataTable dataTable2 = new WJDC.BLL.WJDC_ResponseOptions().GetList(string.Concat(new object[]
				{
					"SuerveryId='",
					wjdc_ResponseUsers.SuerveryId,
					"'  and ItemId='",
					dataRow["Id"],
					"' and ResponseUsersId='",
					wjdc_ResponseUsers.Id,
					"'"
				})).Tables[0];
				StringBuilder stringBuilder2 = new StringBuilder();
				foreach (object obj2 in dataTable2.Rows)
				{
					DataRow dataRow2 = (DataRow)obj2;
					if (new Guid(dataRow2["OptionId"].ToString()) != Guid.Empty)
					{
						DataTable dataTable3 = this.bllOptions.GetList("Id='" + dataRow2["OptionId"] + "'").Tables[0];
						if (dataTable3.Rows.Count > 0)
						{
							stringBuilder2.Append(dataTable3.Rows[0]["OptionTitle"].ToString() + "  ");
						}
					}
					else if (!string.IsNullOrEmpty(dataTable2.Rows[0]["AnswerText"].ToString()))
					{
						stringBuilder2.AppendLine(dataRow2["AnswerText"].ToString());
					}
				}
				stringBuilder.AppendLine(num + "、" + arg);
				stringBuilder.AppendLine("  " + stringBuilder2.ToString());
				num++;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00008620 File Offset: 0x00006820
		public string JoiningSuervrys()
		{
			int num = 1;
			WJDC.Model.WJDC_ResponseUsers wjdc_ResponseUsers = new WJDC.Model.WJDC_ResponseUsers();
			DataTable dataTable = new WJDC.BLL.WJDC_Items().GetList("SuerveryId='" + this.SuerveryId + "' order by SortId").Tables[0];
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				string arg = string.Empty;
				if (dataTable.Rows.Count > 0)
				{
					arg = dataRow["ItemTitle"].ToString() + "[" + new WJDC.BLL.WJDC_Items().GetItemTypeName((int)dataRow["ItemType"]) + "]";
				}
				string str = string.Empty;
				if (dataRow["ItemType"].ToString() != "1")
				{
					DataTable dataTable2 = this.bllOptions.GetList(string.Concat(new object[]
					{
						"SuerveryId='",
						this.SuerveryId,
						"' and ItemId='",
						dataRow["Id"],
						"' ORDER BY SortId"
					})).Tables[0];
					StringBuilder stringBuilder2 = new StringBuilder();
					foreach (object obj2 in dataTable2.Rows)
					{
						DataRow dataRow2 = (DataRow)obj2;
						if (dataRow["ItemType"].ToString() == "2" || dataRow["ItemType"].ToString() == "4")
						{
							stringBuilder2.Append("○" + dataRow2["OptionTitle"].ToString() + "    ");
						}
						else if (dataRow["ItemType"].ToString() == "3" || dataRow["ItemType"].ToString() == "5")
						{
							stringBuilder2.Append("□" + dataRow2["OptionTitle"].ToString() + "    ");
						}
					}
					str = stringBuilder2.ToString();
				}
				else
				{
					str = "";
				}
				stringBuilder.AppendLine(num + "、" + arg);
				stringBuilder.AppendLine("  " + str);
				num++;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600004C RID: 76 RVA: 0x0000896C File Offset: 0x00006B6C
		public void Coder()
		{
			string text = base.Request.Url.ToString();
			text = text.Replace("Status=show", "Status=mobile");
			Bitmap bitmap = new QRCodeEncoder
			{
				QRCodeEncodeMode = QRCodeEncoder.ENCODE_MODE.BYTE,
				QRCodeVersion = 0,
				QRCodeErrorCorrect = QRCodeEncoder.ERROR_CORRECTION.M
			}.Encode(text);
			AdminCommonJC adminCommonJC = new AdminCommonJC();
			string directoryTemp = CodeTable.GetDirectoryTemp(adminCommonJC.modelAreaUser.ColumnPath, adminCommonJC.UserName, CodeTable.FileType.images);
			string text2 = base.Server.MapPath(directoryTemp);
			string str = DateTime.Now.ToString("yyyyMMddHHmmssffff") + ".jpg";
			if (!Directory.Exists(text2))
			{
				Directory.CreateDirectory(text2);
			}
			bitmap.Save(text2 + str);
			this.imgCoder.ImageUrl = directoryTemp + str;
		}

		// Token: 0x04000062 RID: 98
		public Guid SuerveryId = Guid.Empty;

		// Token: 0x04000063 RID: 99
		private WJDC.Model.WJDC_Surveys modelSurveys = new WJDC.Model.WJDC_Surveys();

		// Token: 0x04000064 RID: 100
		private string Stutas = string.Empty;

		// Token: 0x04000065 RID: 101
		public Guid ResponseUsersId = Guid.Empty;

		// Token: 0x04000066 RID: 102
		public DataTable dtOptions = new DataTable();

		// Token: 0x04000067 RID: 103
		private WJDC.BLL.WJDC_Options bllOptions = new WJDC.BLL.WJDC_Options();

		// Token: 0x04000068 RID: 104
		private WJDC.BLL.WJDC_ResponseOptions bllResponseOptions = new WJDC.BLL.WJDC_ResponseOptions();

		// Token: 0x04000069 RID: 105
		private WJDC.BLL.WJDC_ResponseUsers bllResponseUsers = new WJDC.BLL.WJDC_ResponseUsers();

		// Token: 0x0400006A RID: 106
		private DataView dvOptions = new DataView();

		// Token: 0x0400006B RID: 107
		private StringBuilder _sbHtml = new StringBuilder();

		// Token: 0x0400006C RID: 108
		private string _controlID = string.Empty;

		// Token: 0x0400006D RID: 109
		protected HtmlForm form1;

		// Token: 0x0400006E RID: 110
		protected System.Web.UI.WebControls.Image imgCoder;

		// Token: 0x0400006F RID: 111
		protected Label lblTitle;

		// Token: 0x04000070 RID: 112
		protected Label lblDesc;

		// Token: 0x04000071 RID: 113
		protected Repeater rptList;

		// Token: 0x04000072 RID: 114
		protected HtmlInputButton btnSubmit;

		// Token: 0x04000073 RID: 115
		protected Button btnDownload;
	}
}
