using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using WPSL.BLL;
using WPSL.Common;
using WPSL.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace WPSL.Web.wpsl
{
	// Token: 0x02000037 RID: 55
	public class wpsl_purchase_show : AdminCommonJC
	{
		// Token: 0x06000186 RID: 390 RVA: 0x000202F0 File Offset: 0x0001E4F0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["PurchaseNo"]))
			{
				this.PurchaseNo = base.Request.QueryString["PurchaseNo"].ToString();
			}
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x06000187 RID: 391 RVA: 0x000203A8 File Offset: 0x0001E5A8
		private void Bind()
		{
			if (this.PurchaseNo != "")
			{
				this.gvInfo1.DataSource = this.bll_purchase_record.GetRecordinfo(this.PurchaseNo);
				this.gvInfo1.DataBind();
				this.model_purchase = this.bll_purchase.GetModel(this.PurchaseNo);
				if (this.model_purchase != null)
				{
					YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(this.model_purchase.Creator);
					if (model != null)
					{
						this.lblname.Text = model.CName;
					}
					YunEdu.Model.aspnet_Membership model2 = new YunEdu.BLL.aspnet_Membership().GetModel(this.model_purchase.Purchaser);
					if (model2 != null)
					{
						this.lblPurchaser.Text = model2.CName;
						this.lblPhone.Text = this.model_purchase.PurchaserPhone;
					}
					this.lbltitle.Text = this.model_purchase.Title;
					this.lblPurchaseNo.Text = this.model_purchase.PurchaseNo;
					this.lblreason.Text = this.model_purchase.Reason;
					DataTable dataTable = this.bll_purchase_detail.GetGoogsList(0, "PurchaseNo='" + this.model_purchase.PurchaseNo + "'", "wpsl_purchase_detail.SerialNo", "wpsl_purchase_detail.SerialNo,wpsl_purchase_detail.Price,wpsl_purchase_detail.TotalPrice,wpsl_purchase_detail.EstimatePrice,wpsl_purchase_detail.EstimateTotalPrice,wpsl_purchase_detail.PurchaseNum,ISNULL(Name,'')Name,ISNULL(Unit,'')Unit,Num,Name").Tables[0];
					this.rptGoods.DataSource = dataTable;
					this.rptGoods.DataBind();
					decimal? num = null;
					decimal? num2 = null;
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (!string.IsNullOrEmpty(dataRow["TotalPrice"].ToString()))
						{
							num = ((num != null) ? num : new decimal?(0m));
							num += decimal.Parse(dataRow["TotalPrice"].ToString());
						}
						if (!string.IsNullOrEmpty(dataRow["EstimateTotalPrice"].ToString()))
						{
							num2 = ((num2 != null) ? num2 : new decimal?(0m));
							num2 += decimal.Parse(dataRow["EstimateTotalPrice"].ToString());
						}
					}
					this.lblTotal.Text = ((num != null) ? num.Value.ToString("F2") : "");
					this.lblestimatetotal.Text = ((num2 != null) ? num2.Value.ToString("F2") : "");
					string directoryTemp = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnID.ToString(), base.UserName, CodeTable.FileType.images);
					if (!Directory.Exists(base.Server.MapPath(directoryTemp)))
					{
						Directory.CreateDirectory(base.Server.MapPath(directoryTemp));
					}
					List<wpsl_procurement_edit.Goods> list = new List<wpsl_procurement_edit.Goods>();
					DataTable dataTable2 = this.bllPurchase_files.GetList("PurchaseNo='" + this.model_purchase.PurchaseNo + "'").Tables[0];
					foreach (object obj2 in dataTable2.Rows)
					{
						DataRow dataRow = (DataRow)obj2;
						WPSL.Model.wpsl_purchase_files modelPuchase_files = this.bllPurchase_files.DataRowToModel(dataRow);
						if (modelPuchase_files != null)
						{
							string path = directoryTemp + modelPuchase_files.Path.Substring(modelPuchase_files.Path.LastIndexOf("/") + 1);
							FileInfo fileInfo = new FileInfo(base.Server.MapPath(modelPuchase_files.Path));
							long size = 0L;
							if (fileInfo.Exists)
							{
								File.Copy(fileInfo.FullName, base.Server.MapPath(path), true);
								size = fileInfo.Length;
							}
							if (list.Exists((wpsl_procurement_edit.Goods x) => x.id == modelPuchase_files.SerialNo))
							{
								int index = list.FindIndex((wpsl_procurement_edit.Goods x) => x.id == modelPuchase_files.SerialNo);
								list[index].file.Add(new wpsl_procurement_edit.Files
								{
									name = modelPuchase_files.Name + fileInfo.Extension,
									path = path,
									size = size,
									type = wpsl_procurement_edit.MimeMapping.GetMimeMapping(fileInfo.Extension)
								});
							}
							else
							{
								list.Add(new wpsl_procurement_edit.Goods
								{
									id = modelPuchase_files.SerialNo,
									file = new List<wpsl_procurement_edit.Files>(),
									file = 
									{
										new wpsl_procurement_edit.Files
										{
											name = modelPuchase_files.Name + fileInfo.Extension,
											path = path,
											size = size,
											type = wpsl_procurement_edit.MimeMapping.GetMimeMapping(fileInfo.Extension)
										}
									}
								});
							}
						}
					}
					this.hidUploadFile.Value = JsonConvert.SerializeObject(list);
				}
			}
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00020A28 File Offset: 0x0001EC28
		protected void gvInfo1_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				Label label = (Label)e.Row.FindControl("lblflowName");
				Label label2 = (Label)e.Row.FindControl("lblaudit");
				Label label3 = (Label)e.Row.FindControl("lblcaozuo");
				Label label4 = (Label)e.Row.FindControl("lbltime");
				Label label5 = (Label)e.Row.FindControl("lblsuggest");
				this.model_purchase_record = this.bll_purchase_record.GetModel(new Guid(dataRowView["Id"].ToString()));
				if (this.model_purchase_record != null)
				{
					YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(this.model_purchase_record.Modifier);
					if (model != null)
					{
						if (this.model_purchase_record.StatusCode == Convert.ToString(2))
						{
							label2.Text = "";
						}
						else
						{
							label2.Text = model.CName;
						}
					}
					WPSL.Model.wpsl_flow_detail modelByflowIdCode = new WPSL.BLL.wpsl_flow_detail().GetModelByflowIdCode(this.model_purchase_record.FlowId, this.model_purchase_record.FlowCode);
					if (modelByflowIdCode != null)
					{
						label.Text = modelByflowIdCode.FlowName;
						if (this.model_purchase_record.StatusCode == Convert.ToString(2))
						{
							label5.Text = "";
						}
						else if (dataRowView["CheckId"] != null && !string.IsNullOrEmpty(dataRowView["CheckId"].ToString()))
						{
							this.mdoel_checkrecord = this.bll_checkrecord.GetModel(new Guid(dataRowView["CheckId"].ToString()));
							if (this.mdoel_checkrecord != null)
							{
								label5.Text = this.mdoel_checkrecord.Reason;
							}
						}
					}
					else if (this.model_purchase_record.StatusCode == Convert.ToString(1))
					{
						if (e.Row.RowIndex == 0)
						{
							label.Text = "开始";
						}
						else
						{
							label.Text = "提交人";
						}
					}
					else if (this.model_purchase_record.StatusCode == Convert.ToString(11))
					{
						label.Text = "采购人";
					}
					else if (this.model_purchase_record.StatusCode == Convert.ToString(7))
					{
						label.Text = "结束";
					}
					else if (this.model_purchase_record.StatusCode == Convert.ToString(8))
					{
						label.Text = "提交人";
					}
					else if (this.model_purchase_record.StatusCode != Convert.ToString(6) && this.model_purchase_record.StatusCode != Convert.ToString(10))
					{
						label.Text = "仓库";
					}
					label3.Text = CommonEnum.Getoperationpurchasestatu(this.model_purchase_record.StatusCode.ToString());
					label4.Text = string.Format("{0:yyyy-MM-dd HH:mm:ss}", this.model_purchase_record.ModifTime);
				}
			}
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00020DD8 File Offset: 0x0001EFD8
		protected void rptGoods_ItemDataBound(object sender, RepeaterItemEventArgs e)
		{
			if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
			{
				DataRowView dataRowView = (DataRowView)e.Item.DataItem;
				HtmlTableRow htmlTableRow = e.Item.FindControl("trSerial") as HtmlTableRow;
				htmlTableRow.Attributes.Add("no", dataRowView["SerialNo"].ToString());
				htmlTableRow.Cells[5].InnerText = dataRowView["PurchaseNum"].ToString();
				string innerText = (!string.IsNullOrEmpty(dataRowView["Price"].ToString())) ? decimal.Parse(dataRowView["Price"].ToString()).ToString("F0") : "";
				htmlTableRow.Cells[6].InnerText = innerText;
			}
			this.hd_fd.Value = this._dd.ToString();
		}

		// Token: 0x04000253 RID: 595
		private WPSL.Model.wpsl_purchase model_purchase = new WPSL.Model.wpsl_purchase();

		// Token: 0x04000254 RID: 596
		private WPSL.BLL.wpsl_purchase bll_purchase = new WPSL.BLL.wpsl_purchase();

		// Token: 0x04000255 RID: 597
		private WPSL.Model.wpsl_purchase_detail model_purchase_detail = new WPSL.Model.wpsl_purchase_detail();

		// Token: 0x04000256 RID: 598
		private WPSL.BLL.wpsl_purchase_detail bll_purchase_detail = new WPSL.BLL.wpsl_purchase_detail();

		// Token: 0x04000257 RID: 599
		private WPSL.Model.wpsl_goods model_goods = new WPSL.Model.wpsl_goods();

		// Token: 0x04000258 RID: 600
		private WPSL.BLL.wpsl_goods bll_goods = new WPSL.BLL.wpsl_goods();

		// Token: 0x04000259 RID: 601
		private WPSL.Model.wpsl_purchase_records model_purchase_record = new WPSL.Model.wpsl_purchase_records();

		// Token: 0x0400025A RID: 602
		private WPSL.BLL.wpsl_purchase_records bll_purchase_record = new WPSL.BLL.wpsl_purchase_records();

		// Token: 0x0400025B RID: 603
		private WPSL.Model.wpsl_check_records mdoel_checkrecord = new WPSL.Model.wpsl_check_records();

		// Token: 0x0400025C RID: 604
		private WPSL.BLL.wpsl_check_records bll_checkrecord = new WPSL.BLL.wpsl_check_records();

		// Token: 0x0400025D RID: 605
		private WPSL.Model.wpsl_entry model_entry = new WPSL.Model.wpsl_entry();

		// Token: 0x0400025E RID: 606
		private WPSL.BLL.wpsl_entry bll_entry = new WPSL.BLL.wpsl_entry();

		// Token: 0x0400025F RID: 607
		private WPSL.Model.wpsl_entry_detail model_entry_detail = new WPSL.Model.wpsl_entry_detail();

		// Token: 0x04000260 RID: 608
		private WPSL.BLL.wpsl_entry_detail bll_entry_detail = new WPSL.BLL.wpsl_entry_detail();

		// Token: 0x04000261 RID: 609
		private WPSL.BLL.wpsl_purchase_files bllPurchase_files = new WPSL.BLL.wpsl_purchase_files();

		// Token: 0x04000262 RID: 610
		public string PurchaseNo = "";

		// Token: 0x04000263 RID: 611
		public decimal _dd;

		// Token: 0x04000264 RID: 612
		protected HtmlForm form1;

		// Token: 0x04000265 RID: 613
		protected Label lbltitle;

		// Token: 0x04000266 RID: 614
		protected Label lblname;

		// Token: 0x04000267 RID: 615
		protected Label lblPurchaseNo;

		// Token: 0x04000268 RID: 616
		protected Label lblreason;

		// Token: 0x04000269 RID: 617
		protected Repeater rptGoods;

		// Token: 0x0400026A RID: 618
		protected Label lblestimatetotal;

		// Token: 0x0400026B RID: 619
		protected Label lblTotal;

		// Token: 0x0400026C RID: 620
		protected Label lblPurchaser;

		// Token: 0x0400026D RID: 621
		protected Label lblPhone;

		// Token: 0x0400026E RID: 622
		protected HiddenField hd_fd;

		// Token: 0x0400026F RID: 623
		protected HiddenField hidUploadFile;

		// Token: 0x04000270 RID: 624
		protected HtmlGenericControl flowlist;

		// Token: 0x04000271 RID: 625
		protected Label Label1;

		// Token: 0x04000272 RID: 626
		protected GridView gvInfo1;
	}
}
