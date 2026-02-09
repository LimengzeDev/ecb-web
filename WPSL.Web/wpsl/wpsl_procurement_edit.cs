using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using WPSL.BLL;
using WPSL.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace WPSL.Web.wpsl
{
	// Token: 0x0200002E RID: 46
	public class wpsl_procurement_edit : AdminCommonJC
	{
		// Token: 0x06000150 RID: 336 RVA: 0x0001C4CC File Offset: 0x0001A6CC
		protected void Page_Load(object sender, EventArgs e)
		{
			this.modelPurchase = this.bllPurchase.GetModel(DESEncrypt.Decrypt(base.Request.QueryString["purchaseNo"]));
			if (this.modelPurchase == null)
			{
				MessageBox.ResponseScript(this, "Close('申购单不存在！');");
			}
			else
			{
				if (this.modelPurchase.StatusCode != 3.ToString() && this.modelPurchase.StatusCode != 8.ToString())
				{
					this.IsEdit = false;
					this.btnSave.Visible = false;
					this.Uploadfile.Visible = false;
				}
				if (!base.IsPostBack)
				{
					this.lblTitle.Text = this.modelPurchase.Title;
					this.lblName.Text = new YunEdu.BLL.aspnet_Users().GetCName(this.modelPurchase.Creator);
					this.lblNo.Text = this.modelPurchase.PurchaseNo;
					this.lblReason.Text = this.modelPurchase.Reason;
					this.lblPhone.Text = (this.txtPhone.Text = this.modelPurchase.PurchaserPhone);
					if (this.IsEdit)
					{
						this.txtPhone.Visible = true;
						YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(new Guid(base.UserId));
						if (model != null)
						{
							this.lblPurchaser.Text = model.CName;
							if (string.IsNullOrEmpty(this.modelPurchase.PurchaserPhone) && !string.IsNullOrEmpty(model.MobilePhone))
							{
								this.txtPhone.Text = DESEncrypt.Decrypt(model.MobilePhone);
							}
						}
					}
					else
					{
						this.lblPhone.Visible = true;
						YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(this.modelPurchase.Purchaser);
						if (model != null)
						{
							this.lblPurchaser.Text = model.CName;
						}
					}
					DataTable dataTable = this.bllPurchase_detail.GetGoogsList(0, "PurchaseNo='" + this.modelPurchase.PurchaseNo + "'", "wpsl_purchase_detail.SerialNo", "wpsl_purchase_detail.SerialNo,wpsl_purchase_detail.Price,wpsl_purchase_detail.TotalPrice,wpsl_purchase_detail.PurchaseNum,ISNULL(Name,'')Name,ISNULL(Unit,'')Unit,Num,Name").Tables[0];
					this.rptPurchase.DataSource = dataTable;
					this.rptPurchase.DataBind();
					decimal? num = null;
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (!string.IsNullOrEmpty(dataRow["TotalPrice"].ToString()))
						{
							num = ((num != null) ? num : new decimal?(0m));
							num += decimal.Parse(dataRow["TotalPrice"].ToString());
						}
					}
					this.lblTotal.Text = ((num != null) ? num.Value.ToString("F2") : "");
					string directoryTemp = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnID.ToString(), base.UserName, CodeTable.FileType.images);
					if (!Directory.Exists(base.Server.MapPath(directoryTemp)))
					{
						Directory.CreateDirectory(base.Server.MapPath(directoryTemp));
					}
					List<wpsl_procurement_edit.Goods> list = new List<wpsl_procurement_edit.Goods>();
					DataTable dataTable2 = this.bllPurchase_files.GetList("PurchaseNo='" + this.modelPurchase.PurchaseNo + "'").Tables[0];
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

		// Token: 0x06000151 RID: 337 RVA: 0x0001CB84 File Offset: 0x0001AD84
		protected void rptPurchase_ItemDataBound(object sender, RepeaterItemEventArgs e)
		{
			if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
			{
				DataRowView dataRowView = e.Item.DataItem as DataRowView;
				HtmlTableRow htmlTableRow = e.Item.FindControl("trSerial") as HtmlTableRow;
				htmlTableRow.Attributes.Add("no", dataRowView["SerialNo"].ToString());
				TextBox textBox = e.Item.FindControl("txtNum") as TextBox;
				textBox.Text = dataRowView["PurchaseNum"].ToString();
				string text = (!string.IsNullOrEmpty(dataRowView["Price"].ToString())) ? decimal.Parse(dataRowView["Price"].ToString()).ToString("F0") : "";
				TextBox textBox2 = e.Item.FindControl("txtPrice") as TextBox;
				textBox2.Text = text;
				if (!this.IsEdit)
				{
					htmlTableRow.Cells[4].InnerText = dataRowView["PurchaseNum"].ToString();
					htmlTableRow.Cells[5].InnerText = text;
				}
			}
		}

		// Token: 0x06000152 RID: 338 RVA: 0x0001CCDC File Offset: 0x0001AEDC
		protected void btnSave_Click(object sender, EventArgs e)
		{
			if (!this.IsEdit)
			{
				MessageBox.ResponseScript(this, "Close('提交失败：申购单已提交采购！');");
			}
			else if (!string.IsNullOrEmpty(this.hidUploadFile.Value))
			{
				List<wpsl_procurement_edit.Goods> list = new List<wpsl_procurement_edit.Goods>();
				list = JsonConvert.DeserializeObject<List<wpsl_procurement_edit.Goods>>(this.hidUploadFile.Value);
				if (list.Count != 0)
				{
					string directory = CodeTable.GetDirectory(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.images);
					if (!Directory.Exists(base.Server.MapPath(directory)))
					{
						Directory.CreateDirectory(base.Server.MapPath(directory));
					}
					decimal num = 0m;
					DataTable dataTable = this.bllPurchase_detail.GetList("PurchaseNo='" + this.modelPurchase.PurchaseNo + "'").Tables[0];
					foreach (object obj in this.rptPurchase.Items)
					{
						RepeaterItem repeaterItem = (RepeaterItem)obj;
						HtmlTableRow htmlTableRow = repeaterItem.FindControl("trSerial") as HtmlTableRow;
						TextBox textBox = repeaterItem.FindControl("txtNum") as TextBox;
						TextBox textBox2 = repeaterItem.FindControl("txtPrice") as TextBox;
						foreach (wpsl_procurement_edit.Goods goods in list)
						{
							if (goods.id == htmlTableRow.Attributes["no"])
							{
								dataTable.DefaultView.RowFilter = "SerialNo='" + goods.id + "'";
								if (dataTable.DefaultView.Count != 0)
								{
									DataTable dataTable2 = this.bllPurchase_files.GetList(string.Concat(new string[]
									{
										"PurchaseNo='",
										this.modelPurchase.PurchaseNo,
										"'AND SerialNo='",
										goods.id,
										"'"
									})).Tables[0];
									foreach (object obj2 in dataTable2.Rows)
									{
										DataRow dataRow = (DataRow)obj2;
										string path = base.Server.MapPath(dataRow["Path"].ToString());
										if (File.Exists(path))
										{
											File.Delete(path);
										}
									}
									this.bllPurchase_files.Delete(this.modelPurchase.PurchaseNo, goods.id);
									foreach (wpsl_procurement_edit.Files files in goods.file)
									{
										if (File.Exists(base.Server.MapPath(files.path)))
										{
											WPSL.Model.wpsl_purchase_files wpsl_purchase_files = new WPSL.Model.wpsl_purchase_files();
											wpsl_purchase_files.PurchaseNo = this.modelPurchase.PurchaseNo;
											wpsl_purchase_files.SerialNo = goods.id;
											wpsl_purchase_files.Name = files.name.Remove(files.name.LastIndexOf("."));
											wpsl_purchase_files.Path = directory + files.path.Substring(files.path.LastIndexOf("/") + 1);
											File.Move(base.Server.MapPath(files.path), base.Server.MapPath(wpsl_purchase_files.Path));
											this.bllPurchase_files.Add(wpsl_purchase_files);
										}
									}
									WPSL.Model.wpsl_purchase_detail wpsl_purchase_detail = this.bllPurchase_detail.DataRowToModel(dataTable.DefaultView.ToTable().Rows[0]);
									wpsl_purchase_detail.PurchaseNum = new int?(int.Parse(textBox.Text));
									wpsl_purchase_detail.Price = new decimal?(decimal.Parse(textBox2.Text));
									decimal d = num;
									WPSL.Model.wpsl_purchase_detail wpsl_purchase_detail2 = wpsl_purchase_detail;
									int? purchaseNum = wpsl_purchase_detail.PurchaseNum;
									decimal? price = wpsl_purchase_detail.Price;
									num = d + (wpsl_purchase_detail2.TotalPrice = ((purchaseNum != null & price != null) ? new decimal?(purchaseNum.GetValueOrDefault() * price.GetValueOrDefault()) : null)).Value;
									this.bllPurchase_detail.Update(wpsl_purchase_detail);
									list.Remove(goods);
									break;
								}
							}
						}
					}
					this.modelPurchase.TotalPrice = new decimal?(num);
					this.modelPurchase.StatusCode = 7.ToString();
					this.modelPurchase.Purchaser = new Guid(base.UserId);
					this.modelPurchase.PurchaserPhone = this.txtPhone.Text.Trim();
					this.modelPurchase.PurchaseTime = new DateTime?(DateTime.Now);
					this.bllPurchase.UpdatePurchase(this.modelPurchase);
					WPSL.Model.wpsl_purchase_records wpsl_purchase_records = new WPSL.Model.wpsl_purchase_records();
					wpsl_purchase_records.PurchaseNo = this.modelPurchase.PurchaseNo;
					wpsl_purchase_records.ColumnId = this.modelPurchase.ColumnId.Value;
					wpsl_purchase_records.ColumnPath = this.modelPurchase.ColumnPath;
					wpsl_purchase_records.StatusCode = 11.ToString();
					wpsl_purchase_records.Modifier = new Guid(base.UserId);
					wpsl_purchase_records.ModifTime = new DateTime?(DateTime.Now);
					new WPSL.BLL.wpsl_purchase_records().Add(wpsl_purchase_records);
					MessageBox.ResponseScript(this, "$(\"#" + this.btnSave.ClientID + "\").attr(\"disabled\",\"disabled\");Close(1);");
				}
			}
		}

		// Token: 0x040001EE RID: 494
		private WPSL.Model.wpsl_purchase modelPurchase = new WPSL.Model.wpsl_purchase();

		// Token: 0x040001EF RID: 495
		private WPSL.BLL.wpsl_purchase bllPurchase = new WPSL.BLL.wpsl_purchase();

		// Token: 0x040001F0 RID: 496
		private WPSL.BLL.wpsl_purchase_detail bllPurchase_detail = new WPSL.BLL.wpsl_purchase_detail();

		// Token: 0x040001F1 RID: 497
		private WPSL.BLL.wpsl_purchase_files bllPurchase_files = new WPSL.BLL.wpsl_purchase_files();

		// Token: 0x040001F2 RID: 498
		public bool IsEdit = true;

		// Token: 0x040001F3 RID: 499
		protected HtmlForm form1;

		// Token: 0x040001F4 RID: 500
		protected Label lblTitle;

		// Token: 0x040001F5 RID: 501
		protected Label lblName;

		// Token: 0x040001F6 RID: 502
		protected Label lblNo;

		// Token: 0x040001F7 RID: 503
		protected Label lblReason;

		// Token: 0x040001F8 RID: 504
		protected Repeater rptPurchase;

		// Token: 0x040001F9 RID: 505
		protected Label lblTotal;

		// Token: 0x040001FA RID: 506
		protected Label lblPurchaser;

		// Token: 0x040001FB RID: 507
		protected TextBox txtPhone;

		// Token: 0x040001FC RID: 508
		protected Label lblPhone;

		// Token: 0x040001FD RID: 509
		protected Panel Uploadfile;

		// Token: 0x040001FE RID: 510
		protected FileUpload fileupload;

		// Token: 0x040001FF RID: 511
		protected HiddenField hidUploadFile;

		// Token: 0x04000200 RID: 512
		protected Button btnSave;

		// Token: 0x0200002F RID: 47
		public static class MimeMapping
		{
			// Token: 0x06000154 RID: 340 RVA: 0x0001D3C4 File Offset: 0x0001B5C4
			static MimeMapping()
			{
				wpsl_procurement_edit.MimeMapping._mimeMappingTable.Add(".jpg", "image/jpeg");
				wpsl_procurement_edit.MimeMapping._mimeMappingTable.Add(".jpe", "image/jpeg");
				wpsl_procurement_edit.MimeMapping._mimeMappingTable.Add(".jpeg", "image/jpeg");
				wpsl_procurement_edit.MimeMapping._mimeMappingTable.Add(".gif", "image/gif");
				wpsl_procurement_edit.MimeMapping._mimeMappingTable.Add(".png", "image/png");
				wpsl_procurement_edit.MimeMapping._mimeMappingTable.Add(".bmp", "image/bmp");
			}

			// Token: 0x06000155 RID: 341 RVA: 0x0001D45C File Offset: 0x0001B65C
			public static string GetMimeMapping(string FileName)
			{
				int num = FileName.LastIndexOf('.');
				string result;
				if (0 < num && num > FileName.LastIndexOf('\\'))
				{
					result = (string)wpsl_procurement_edit.MimeMapping._mimeMappingTable[FileName.Substring(num)];
				}
				else
				{
					result = (string)wpsl_procurement_edit.MimeMapping._mimeMappingTable[FileName];
				}
				return result;
			}

			// Token: 0x04000201 RID: 513
			private static Hashtable _mimeMappingTable = new Hashtable();
		}

		// Token: 0x02000030 RID: 48
		public class Goods
		{
			// Token: 0x1700002E RID: 46
			// (get) Token: 0x06000156 RID: 342 RVA: 0x0001D4C8 File Offset: 0x0001B6C8
			// (set) Token: 0x06000157 RID: 343 RVA: 0x0001D4DF File Offset: 0x0001B6DF
			public string id { get; set; }

			// Token: 0x1700002F RID: 47
			// (get) Token: 0x06000158 RID: 344 RVA: 0x0001D4E8 File Offset: 0x0001B6E8
			// (set) Token: 0x06000159 RID: 345 RVA: 0x0001D4FF File Offset: 0x0001B6FF
			public List<wpsl_procurement_edit.Files> file { get; set; }
		}

		// Token: 0x02000031 RID: 49
		public class Files
		{
			// Token: 0x17000030 RID: 48
			// (get) Token: 0x0600015B RID: 347 RVA: 0x0001D510 File Offset: 0x0001B710
			// (set) Token: 0x0600015C RID: 348 RVA: 0x0001D527 File Offset: 0x0001B727
			public string name { get; set; }

			// Token: 0x17000031 RID: 49
			// (get) Token: 0x0600015D RID: 349 RVA: 0x0001D530 File Offset: 0x0001B730
			// (set) Token: 0x0600015E RID: 350 RVA: 0x0001D547 File Offset: 0x0001B747
			public long size { get; set; }

			// Token: 0x17000032 RID: 50
			// (get) Token: 0x0600015F RID: 351 RVA: 0x0001D550 File Offset: 0x0001B750
			// (set) Token: 0x06000160 RID: 352 RVA: 0x0001D567 File Offset: 0x0001B767
			public string type { get; set; }

			// Token: 0x17000033 RID: 51
			// (get) Token: 0x06000161 RID: 353 RVA: 0x0001D570 File Offset: 0x0001B770
			// (set) Token: 0x06000162 RID: 354 RVA: 0x0001D587 File Offset: 0x0001B787
			public string path { get; set; }
		}
	}
}
