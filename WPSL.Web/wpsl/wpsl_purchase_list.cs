using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WPSL.BLL;
using WPSL.Common;
using WPSL.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;

namespace WPSL.Web.wpsl
{
	// Token: 0x02000036 RID: 54
	public class wpsl_purchase_list : AdminCommonJC
	{
		// Token: 0x0600017B RID: 379 RVA: 0x0001EB48 File Offset: 0x0001CD48
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				CommonEnum.DropDownList(this.ddlStatus, typeof(CommonEnum.purchase_StatusCode));
				this.BindData();
			}
		}

		// Token: 0x0600017C RID: 380 RVA: 0x0001EB80 File Offset: 0x0001CD80
		private void BindData()
		{
			string text = "wpsl_purchase a LEFT JOIN dbo.aspnet_Membership b ON a.Creator=b.UserId LEFT JOIN dbo.wpsl_flow_detail c ON a.FlowId=c.FlowId AND a.FlowCode=c.FlowCode";
			string showField = "a.*,b.CName CreatorName,c.FlowName";
			string orderField = "a.CreateTime DESC";
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x0600017D RID: 381 RVA: 0x0001EBF4 File Offset: 0x0001CDF4
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("a.ColumnId={0}", base.modelAreaUser.ColumnID);
			stringBuilder.AppendFormat(" and a.Creator='{0}'", base.UserId);
			if (!string.IsNullOrEmpty(this.txtStart.Text.Trim()))
			{
				DateTime minValue = DateTime.MinValue;
				if (DateTime.TryParse(this.txtStart.Text.Trim(), out minValue))
				{
					stringBuilder.Append(" and a.CreateTime>=cast('" + minValue.AddDays(-1.0).ToString("yyyy-MM-dd 23:59:59") + "' as DateTime)");
				}
			}
			if (!string.IsNullOrEmpty(this.txtEnd.Text.Trim()))
			{
				DateTime minValue2 = DateTime.MinValue;
				if (DateTime.TryParse(this.txtEnd.Text.Trim(), out minValue2))
				{
					stringBuilder.Append(" and a.CreateTime<=cast('" + minValue2.ToString("yyyy-MM-dd 23:59:59") + "' as DateTime)");
				}
			}
			if (!string.IsNullOrEmpty(this.ddlStatus.SelectedValue))
			{
				stringBuilder.Append(" and a.StatusCode=" + this.ddlStatus.SelectedValue);
			}
			if (!string.IsNullOrEmpty(this.txtPurchaseNo.Text.Trim()))
			{
				stringBuilder.Append(" and a.PurchaseNo='" + DataSecurity.FilteSQLStrAll(this.txtPurchaseNo.Text.Trim()) + "'");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600017E RID: 382 RVA: 0x0001ED9C File Offset: 0x0001CF9C
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				Label label = (Label)e.Row.FindControl("lblStatus");
				Label label2 = (Label)e.Row.FindControl("lblFlow");
				Label label3 = (Label)e.Row.FindControl("lblFlowChecker");
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("btnEdit");
				string text = dataRowView["StatusCode"].ToString();
				label.Text = CommonEnum.GetPurchaseStatus(text);
				if (text != 1.ToString())
				{
					label2.Text = "";
					if (dataRowView["StatusCode"].ToString() == 0.ToString() || dataRowView["StatusCode"].ToString() == 4.ToString() || dataRowView["StatusCode"].ToString() == 3.ToString() || dataRowView["StatusCode"].ToString() == 2.ToString())
					{
						DataSet list = this.bll_check_records.GetList(1, string.Concat(new object[]
						{
							"ColumnId=",
							base.modelAreaUser.ColumnID,
							" AND MapNo ='",
							dataRowView["PurchaseNo"].ToString(),
							"' AND FlowId='",
							dataRowView["FlowId"],
							"' AND FlowCode='",
							dataRowView["FlowCode"],
							"'"
						}), "CheckTime desc");
						if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
						{
							string cname = this.bll_users.GetCName(new Guid(list.Tables[0].Rows[0]["Checker"].ToString()));
							label3.Attributes["title"] = cname;
							label3.Text = cname;
						}
					}
				}
				if (text == 2.ToString() || text == 5.ToString())
				{
					hyperLink.Visible = true;
				}
				else if (text == 1.ToString())
				{
					if (!this.bll_check_records.ExitsRecord(base.modelAreaUser.ColumnID, dataRowView["PurchaseNo"].ToString()))
					{
						hyperLink.Visible = true;
					}
					else
					{
						hyperLink.Visible = false;
					}
				}
				else
				{
					hyperLink.Visible = false;
				}
			}
		}

		// Token: 0x0600017F RID: 383 RVA: 0x0001F0E1 File Offset: 0x0001D2E1
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000180 RID: 384 RVA: 0x0001F0EB File Offset: 0x0001D2EB
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000181 RID: 385 RVA: 0x0001F0F8 File Offset: 0x0001D2F8
		protected void btnDelete_Click(object sender, EventArgs e)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			WPSL.BLL.wpsl_flow_detail wpsl_flow_detail = new WPSL.BLL.wpsl_flow_detail();
			WPSL.Model.wpsl_flow_detail flow = wpsl_flow_detail.GetFlow(base.modelAreaUser.ColumnID, 2.ToString());
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null)
				{
					if (checkBox.Checked)
					{
						num++;
						string purchaseNo = this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString();
						WPSL.Model.wpsl_purchase model = this.bll_purchase.GetModel(purchaseNo);
						if (model != null)
						{
							if (model.StatusCode == 1.ToString())
							{
								if (!this.bll_check_records.ExitsRecord(model.ColumnId.Value, model.PurchaseNo) || model.FlowCode == flow.FlowCode)
								{
									this.bll_purchase.Delete(model.PurchaseNo);
									stringBuilder.AppendFormat("<li>单号：{0}，删除成功！</li>", model.PurchaseNo);
									num2++;
								}
								else
								{
									stringBuilder.AppendFormat("<li>单号：{0}，未能删除，申购单处于审核过程中！</li>", model.PurchaseNo);
									num3++;
								}
							}
							else if (model.StatusCode == 2.ToString() || model.StatusCode == 0.ToString() || model.StatusCode == 5.ToString())
							{
								this.bll_purchase.Delete(model.PurchaseNo);
								stringBuilder.AppendFormat("<li>单号：{0}，删除成功！</li>", model.PurchaseNo);
								num2++;
							}
							else if (model.StatusCode == 3.ToString() || model.StatusCode == 8.ToString() || model.StatusCode == 7.ToString() || model.StatusCode == 6.ToString())
							{
								stringBuilder.AppendFormat("<li>单号：{0}，未能删除，申购单处于采购流程中！</li>", model.PurchaseNo);
								num3++;
							}
							else if (model.StatusCode == 4.ToString())
							{
								stringBuilder.AppendFormat("<li>单号：{0}，未能删除，物品已入库！</li>", model.PurchaseNo);
								num3++;
							}
						}
					}
				}
			}
			if (num == 0)
			{
				MessageBox.ResponseScript(this, this.UpdatePanel1, "showMessage('false','请选择要删除的申购单！',0)");
			}
			else if (num2 > 0 && num3 == 0)
			{
				MessageBox.ResponseScript(this, this.UpdatePanel1, "showMessage('true','删除成功！',1)");
			}
			else if (num3 > 0)
			{
				MessageBox.ResponseScript(this, this.UpdatePanel1, "showMessage('true','" + stringBuilder.ToString() + "',0)");
			}
			this.BindData();
		}

		// Token: 0x06000182 RID: 386 RVA: 0x0001F4AC File Offset: 0x0001D6AC
		protected void btnCancel_Click(object sender, EventArgs e)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			WPSL.BLL.wpsl_flow_detail wpsl_flow_detail = new WPSL.BLL.wpsl_flow_detail();
			WPSL.BLL.wpsl_purchase_records wpsl_purchase_records = new WPSL.BLL.wpsl_purchase_records();
			WPSL.Model.wpsl_flow_detail flow = wpsl_flow_detail.GetFlow(base.modelAreaUser.ColumnID, 2.ToString());
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null)
				{
					if (checkBox.Checked)
					{
						num++;
						string purchaseNo = this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString();
						WPSL.Model.wpsl_purchase model = this.bll_purchase.GetModel(purchaseNo);
						if (model != null)
						{
							WPSL.Model.wpsl_purchase_records wpsl_purchase_records2 = new WPSL.Model.wpsl_purchase_records();
							wpsl_purchase_records2.ColumnId = model.ColumnId.Value;
							wpsl_purchase_records2.ColumnPath = model.ColumnPath;
							wpsl_purchase_records2.PurchaseNo = model.PurchaseNo;
							wpsl_purchase_records2.Modifier = new Guid(base.UserId);
							wpsl_purchase_records2.ModifTime = new DateTime?(DateTime.Now);
							wpsl_purchase_records2.FlowCode = "";
							wpsl_purchase_records2.FlowId = Guid.Empty;
							wpsl_purchase_records2.StatusCode = 8.ToString();
							if (model.StatusCode == 1.ToString() || model.StatusCode == 2.ToString())
							{
								model.StatusCode = 5.ToString();
								this.bll_purchase.UpdatePurchase(model);
								wpsl_purchase_records.Add(wpsl_purchase_records2);
								num2++;
							}
							else if (model.StatusCode == 0.ToString())
							{
								stringBuilder.AppendFormat("<li>单号：{0}，未能撤回，申购单已废弃！</li>", model.PurchaseNo);
								num3++;
							}
							else if (model.StatusCode == 3.ToString() || model.StatusCode == 8.ToString() || model.StatusCode == 7.ToString() || model.StatusCode == 6.ToString())
							{
								stringBuilder.AppendFormat("<li>单号：{0}，未能撤回，申购单处于待采购流程中！</li>", model.PurchaseNo);
								num3++;
							}
							else if (model.StatusCode == 4.ToString())
							{
								stringBuilder.AppendFormat("<li>单号：{0}，未能撤回，物品已入库！</li>", model.PurchaseNo);
								num3++;
							}
							else if (model.StatusCode == 5.ToString())
							{
								stringBuilder.AppendFormat("<li>单号：{0}，申购单已是撤回状态！</li>", model.PurchaseNo);
								num3++;
							}
						}
					}
				}
			}
			if (num == 0)
			{
				MessageBox.ResponseScript(this, this.UpdatePanel1, "showMessage('false','请选择要撤回的申购单！',0)");
			}
			else if (num2 > 0 && num3 == 0)
			{
				MessageBox.ResponseScript(this, this.UpdatePanel1, "showMessage('true','撤回成功！',1)");
			}
			else if (num3 > 0)
			{
				MessageBox.ResponseScript(this, this.UpdatePanel1, "showMessage('false','" + stringBuilder.ToString() + "',0)");
			}
			this.BindData();
		}

		// Token: 0x06000183 RID: 387 RVA: 0x0001F8A4 File Offset: 0x0001DAA4
		protected void btnPrint_Click(object sender, EventArgs e)
		{
			List<WPSL.Model.wpsl_purchase> list = new List<WPSL.Model.wpsl_purchase>();
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null)
				{
					if (checkBox.Checked)
					{
						string purchaseNo = this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString();
						WPSL.Model.wpsl_purchase wpsl_purchase = this.bll_purchase.GetModel(purchaseNo);
						if (wpsl_purchase != null)
						{
							list.Add(wpsl_purchase);
						}
					}
				}
			}
			if (list.Count == 0)
			{
				MessageBox.ResponseScript(this, this.UpdatePanel1, "showMessage('false','请选择要打印的申购单！',0);");
			}
			else
			{
				string text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
				text += "/wpsl/purchase/";
				string text2 = text + "/single/";
				string path = base.Server.MapPath(text);
				string text3 = base.Server.MapPath(text2);
				if (!Directory.Exists(text3))
				{
					Directory.CreateDirectory(text3);
				}
				else
				{
					Directory.GetFiles(path).ToList<string>().ForEach(new Action<string>(File.Delete));
					Directory.GetFiles(text3).ToList<string>().ForEach(new Action<string>(File.Delete));
				}
				bool flag = list.Count == 1;
				foreach (WPSL.Model.wpsl_purchase wpsl_purchase in list)
				{
					this.ExprotPurchase(text2, wpsl_purchase, flag);
				}
				if (!flag)
				{
					string text4 = text + "/申购单.zip";
					ZipHelper.PackFiles(base.Server.MapPath(text4), text3);
					MessageBox.ResponseScript(this, this.UpdatePanel1, string.Concat(new string[]
					{
						"window.location.href='/admin/download.aspx?path=",
						DESEncrypt.Encrypt(text4),
						"&name=",
						DESEncrypt.Encrypt("申购单.zip"),
						"'"
					}));
				}
			}
		}

		// Token: 0x06000184 RID: 388 RVA: 0x0001FB40 File Offset: 0x0001DD40
		private void ExprotPurchase(string filePath, WPSL.Model.wpsl_purchase model, bool download = false)
		{
			string xmlPath = base.Server.MapPath("/wpsl/template/Purchase.xml");
			WPSL.Common.WordMLHelper wordMLHelper = new WPSL.Common.WordMLHelper();
			wordMLHelper.CreateXmlDom(xmlPath);
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			string cname = this.bll_users.GetCName(model.Creator);
			dictionary.Add("PurchaseName", cname + "的申购单");
			dictionary.Add("CName", cname);
			dictionary.Add("PurchaseNo", model.PurchaseNo);
			dictionary.Add("Reason", model.Reason);
			dictionary.Add("TotalPrice", model.TotalPrice.ToString());
			wordMLHelper.ReplaceNodeText(dictionary);
			DataTable dataTable = this.bll_purchase_detail.GetPurchaseDetail(model.PurchaseNo).Tables[0];
			if (dataTable.Rows.Count == 0)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow.ItemArray = new string[]
				{
					"",
					"",
					"",
					"",
					"",
					""
				};
				dataTable.Rows.Add(dataRow);
			}
			List<string> list = new List<string>();
			foreach (object obj in dataTable.Columns)
			{
				DataColumn dataColumn = (DataColumn)obj;
				list.Add(dataColumn.ColumnName);
			}
			wordMLHelper.CreateRow(8, dataTable, list);
			DataTable dataTable2 = new DataTable();
			dataTable2.Columns.Add("StageName");
			dataTable2.Columns.Add("Creator");
			dataTable2.Columns.Add("Status");
			dataTable2.Columns.Add("Mark");
			dataTable2.Columns.Add("Time");
			list.Clear();
			list.AddRange(new string[]
			{
				"StageName",
				"Creator",
				"Status",
				"Mark",
				"Time"
			});
			DataSet recordinfo = this.bll_purchase_record.GetRecordinfo(model.PurchaseNo);
			if (recordinfo.Tables[0].Rows.Count > 0)
			{
				int num = 1;
				foreach (object obj2 in recordinfo.Tables[0].Rows)
				{
					DataRow dataRow2 = (DataRow)obj2;
					string text = string.Empty;
					string text2 = string.Empty;
					string text3 = string.Empty;
					string text4 = string.Empty;
					string text5 = string.Empty;
					string text6 = dataRow2["StatusCode"].ToString();
					Guid userId = new Guid(dataRow2["Modifier"].ToString());
					Guid id = (!string.IsNullOrEmpty(dataRow2["CheckId"].ToString())) ? new Guid(dataRow2["CheckId"].ToString()) : Guid.Empty;
					string text7 = dataRow2["FlowId"].ToString();
					string text8 = dataRow2["FlowCode"].ToString();
					text3 = CommonEnum.Getoperationpurchasestatu(text6);
					text5 = DateTime.Parse(dataRow2["ModifTime"].ToString()).ToString("yyyy-MM-dd HH:mm:ss");
					if (text6 == 1.ToString())
					{
						text2 = this.bll_users.GetCName(userId);
						if (num == 1)
						{
							text = "开始";
						}
						else
						{
							text = "提交人";
						}
					}
					else if (text6 == 11.ToString())
					{
						text = "采购人";
						text2 = this.bll_users.GetCName(userId);
					}
					else if (text6 == 8.ToString())
					{
						text2 = this.bll_users.GetCName(userId);
						text = "提交人";
					}
					else if (text6 == 4.ToString() || text6 == 3.ToString() || text6 == 9.ToString() || text6 == 5.ToString() || text6 == 12.ToString())
					{
						WPSL.Model.wpsl_check_records model2 = this.bll_check_records.GetModel(id);
						if (model2 != null)
						{
							WPSL.Model.wpsl_flow_detail modelByflowIdCode = this.bll_flow_detail.GetModelByflowIdCode(model2.FlowId, model2.FlowCode);
							text = modelByflowIdCode.FlowName;
							text2 = this.bll_users.GetCName(model2.Checker);
							text4 = model2.Reason;
						}
					}
					else if (text6 == 7.ToString())
					{
						text = "结束";
						text2 = this.bll_users.GetCName(userId);
					}
					DataRow dataRow = dataTable2.NewRow();
					dataRow.ItemArray = new string[]
					{
						text,
						text2,
						text3,
						text4,
						text5
					};
					dataTable2.Rows.Add(dataRow);
					num++;
				}
			}
			else
			{
				DataRow dataRow = dataTable2.NewRow();
				dataRow.ItemArray = new string[]
				{
					"",
					"",
					"",
					"",
					""
				};
				dataTable2.Rows.Add(dataRow);
			}
			wordMLHelper.CreateRow(11 + dataTable.Rows.Count, dataTable2, list);
			string text9 = cname + "的申购单" + model.PurchaseNo + ".doc";
			filePath = filePath + "/" + text9;
			wordMLHelper.Save(base.Server.MapPath(filePath));
			if (!model.IsPrint)
			{
				model.IsPrint = true;
				this.bll_purchase.UpdatePurchase(model);
			}
			if (download)
			{
				MessageBox.ResponseScript(this, this.UpdatePanel1, string.Concat(new string[]
				{
					"window.location.href='/admin/download.aspx?path=",
					DESEncrypt.Encrypt(filePath),
					"&name=",
					DESEncrypt.Encrypt(text9),
					"'"
				}));
			}
		}

		// Token: 0x0400023E RID: 574
		private WPSL.BLL.wpsl_purchase bll_purchase = new WPSL.BLL.wpsl_purchase();

		// Token: 0x0400023F RID: 575
		private aspnet_Users bll_users = new aspnet_Users();

		// Token: 0x04000240 RID: 576
		private WPSL.BLL.wpsl_check_records bll_check_records = new WPSL.BLL.wpsl_check_records();

		// Token: 0x04000241 RID: 577
		private WPSL.BLL.wpsl_purchase_detail bll_purchase_detail = new WPSL.BLL.wpsl_purchase_detail();

		// Token: 0x04000242 RID: 578
		private WPSL.BLL.wpsl_flow_checker bll_flow_checker = new WPSL.BLL.wpsl_flow_checker();

		// Token: 0x04000243 RID: 579
		private WPSL.BLL.wpsl_purchase_records bll_purchase_record = new WPSL.BLL.wpsl_purchase_records();

		// Token: 0x04000244 RID: 580
		private WPSL.BLL.wpsl_flow_detail bll_flow_detail = new WPSL.BLL.wpsl_flow_detail();

		// Token: 0x04000245 RID: 581
		protected HtmlForm form1;

		// Token: 0x04000246 RID: 582
		protected DropDownList ddlStatus;

		// Token: 0x04000247 RID: 583
		protected TextBox txtStart;

		// Token: 0x04000248 RID: 584
		protected TextBox txtEnd;

		// Token: 0x04000249 RID: 585
		protected TextBox txtPurchaseNo;

		// Token: 0x0400024A RID: 586
		protected Button btnSearch;

		// Token: 0x0400024B RID: 587
		protected HtmlInputButton btnAdd;

		// Token: 0x0400024C RID: 588
		protected Button btnPrint;

		// Token: 0x0400024D RID: 589
		protected Button btnCancel;

		// Token: 0x0400024E RID: 590
		protected Button btnDelete;

		// Token: 0x0400024F RID: 591
		protected ScriptManager ScriptManager1;

		// Token: 0x04000250 RID: 592
		protected UpdatePanel UpdatePanel1;

		// Token: 0x04000251 RID: 593
		protected GridView gvInfo;

		// Token: 0x04000252 RID: 594
		protected AspNetPager AspNetPager1;
	}
}
