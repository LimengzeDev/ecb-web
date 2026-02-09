using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WPSL.BLL;
using WPSL.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace WPSL.Web.wpsl
{
	// Token: 0x02000021 RID: 33
	public class wpsl_GoodsManage_Edit : AdminCommonJC
	{
		// Token: 0x060000FB RID: 251 RVA: 0x00016CF4 File Offset: 0x00014EF4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				this.SerialNo = base.Request.QueryString["id"].ToString();
			}
			if (!base.IsPostBack)
			{
				this.BindddlBrand();
				this.Bindddltype();
				this.Show();
			}
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00016D64 File Offset: 0x00014F64
		public void getSerialNo()
		{
			DateTime today = DateTime.Today;
			string str = string.Format("{0:yyyyMMdd}", today);
			DataTable dataTable = new WPSL.BLL.wpsl_goods().GetList(" SerialNo like '%" + str + "%' order by SerialNo desc").Tables[0];
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				int num = 0;
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (num >= 1)
					{
						break;
					}
					if (!string.IsNullOrEmpty(dataRow["SerialNo"].ToString()))
					{
						string text = dataRow["SerialNo"].ToString().Substring(10, 4);
						text = "WP" + str + (int.Parse(text) + 1).ToString();
						this.txtSerialNo.Text = text;
						num++;
					}
				}
			}
			else
			{
				this.txtSerialNo.Text = "WP" + str + "1001";
			}
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00016ED8 File Offset: 0x000150D8
		private void Bindddltype()
		{
			int index = 0;
			DataTable dataTable = new WPSL.BLL.wpsl_goods_type().GetList("ColumnId=" + base.modelAreaUser.ColumnID + " order by SortId desc").Tables[0];
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (Convert.ToInt32(dataRow["TypeDepth"]) == 1)
				{
					this.ddlType.Items.Insert(index, new ListItem(dataRow["TypeName"].ToString(), dataRow["Id"].ToString()));
				}
				else
				{
					this.ddlType.Items.Insert(index, new ListItem(HttpUtility.HtmlDecode("&nbsp;&nbsp;") + dataRow["TypeName"].ToString(), dataRow["Id"].ToString()));
				}
			}
			this.ddlType.Items.Insert(0, new ListItem("==请选择==", ""));
			foreach (object obj2 in this.ddlType.Items)
			{
				ListItem listItem = (ListItem)obj2;
				string text = StringHelper.ToHtml(listItem.Text);
				if (text.Length > 15)
				{
					listItem.Text = text.Substring(0, 12) + "...";
				}
			}
		}

		// Token: 0x060000FE RID: 254 RVA: 0x000170DC File Offset: 0x000152DC
		private void BindddlBrand()
		{
			int index = 0;
			DataTable dataTable = new WPSL.BLL.wpsl_goods_brand().GetList("ColumnId=" + base.modelAreaUser.ColumnID + "order by SortId desc").Tables[0];
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (Convert.ToInt32(dataRow["BrandDepth"]) == 1)
				{
					this.ddlBrand.Items.Insert(index, new ListItem(dataRow["BrandName"].ToString(), dataRow["Id"].ToString()));
				}
				else
				{
					this.ddlBrand.Items.Insert(index, new ListItem(HttpUtility.HtmlDecode("&nbsp;&nbsp;") + dataRow["BrandName"].ToString(), dataRow["Id"].ToString()));
				}
			}
			this.ddlBrand.Items.Insert(0, new ListItem("==请选择==", ""));
			foreach (object obj2 in this.ddlBrand.Items)
			{
				ListItem listItem = (ListItem)obj2;
				string text = StringHelper.ToHtml(listItem.Text);
				if (text.Length > 15)
				{
					listItem.Text = text.Substring(0, 12) + "...";
				}
			}
		}

		// Token: 0x060000FF RID: 255 RVA: 0x000172E0 File Offset: 0x000154E0
		public void Show()
		{
			this.ModelGoods = this.bllGoods.GetModel(this.SerialNo);
			this._SerialNo.Visible = false;
			if (!string.IsNullOrEmpty(this.SerialNo))
			{
				if (this.ModelGoods != null)
				{
					this._SerialNo.Visible = true;
					this.txtSerialNo.Text = this.ModelGoods.SerialNo;
					this.txtName.Text = StringHelper.ToHtml(this.ModelGoods.Name);
					this.txtUnit.Text = StringHelper.ToHtml(this.ModelGoods.Unit);
					this.txtDescription.Text = StringHelper.ToHtml(this.ModelGoods.Description);
					this.ddlType.SelectedValue = this.ModelGoods.TypeId.ToString();
					this.ddlBrand.SelectedValue = this.ModelGoods.BrandId.ToString();
					StringBuilder stringBuilder = new StringBuilder("[");
					DataTable dataTable = this.bllImages.GetList("SerialNo='" + this.ModelGoods.SerialNo + "'").Tables[0];
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						stringBuilder.Append(string.Concat(new object[]
						{
							"{\"Path\":\"",
							dataRow["Image"],
							"\",\"Name\":\"",
							dataRow["Name"],
							"\"},"
						}));
						this.ImgName = this.ImgName + dataRow["Name"].ToString() + "|";
					}
					if (this.ImgName.Length > 0)
					{
						this.ImgName.Substring(0, this.ImgName.Length - 1);
					}
					if (dataTable.Rows.Count > 0)
					{
						stringBuilder.Remove(stringBuilder.ToString().LastIndexOf(","), 1);
					}
					stringBuilder.Append("]");
					base.ClientScript.RegisterStartupScript(base.GetType(), "uploadFile_List", "<script>$.uploadFile_List=JSON.parse('" + stringBuilder.ToString() + "');</script>");
				}
				else
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>layer.msg('物品不存在！');</script>");
				}
			}
		}

		// Token: 0x06000100 RID: 256 RVA: 0x000175C4 File Offset: 0x000157C4
		protected void btnsubmit_Click(object sender, EventArgs e)
		{
			if (this.ModelGoods != null)
			{
				if (!string.IsNullOrEmpty(this.SerialNo))
				{
					this.ModelGoods = this.bllGoods.GetModel(this.SerialNo);
					this.ModelGoods.SerialNo = this.txtSerialNo.Text.Trim();
					this.ModelGoods.Name = StringHelper.ToText(this.txtName.Text.Trim().Replace("\n", "").Replace("\r", ""));
					this.ModelGoods.Unit = StringHelper.ToText(this.txtUnit.Text.Trim().Replace("\n", "").Replace("\r", ""));
					string description = StringHelper.ToText(this.txtDescription.Text.Trim().Replace("\n", "").Replace("\r", ""));
					this.ModelGoods.Description = description;
					this.ModelGoods.TypeId = new int?(int.Parse(this.ddlType.SelectedValue));
					if (this.ddlBrand.SelectedValue != "")
					{
						this.ModelGoods.BrandId = new int?(int.Parse(this.ddlBrand.SelectedValue));
					}
					else
					{
						this.ModelGoods.BrandId = null;
					}
					this.ModelGoods.LastEditor = new Guid(base.UserId);
					this.ModelGoods.LastEditTime = new DateTime?(DateTime.Now);
					this.ModelGoods.ColumnId = base.modelAreaUser.ColumnID;
					this.ModelGoods.ColumnPath = base.modelAreaUser.ColumnPath;
					this.model_goods_stock = this.bll_goods_stock.GetModelbySerialNo(this.SerialNo);
					this.model_goods_stock.SerialNo = this.ModelGoods.SerialNo;
					this.model_goods_stock.StockNum = new int?(0);
					this.model_goods_stock.PreDeliverStockNum = new int?(0);
					this.model_goods_stock.ColumnPath = base.modelAreaUser.ColumnPath;
					this.model_goods_stock.ColumnId = new int?(base.modelAreaUser.ColumnID);
					if (!this.bllGoods.Exists(this.ModelGoods.SerialNo, this.ModelGoods.Name, base.modelAreaUser.ColumnID))
					{
						if (this.bllGoods.Update(this.ModelGoods) && this.bll_goods_stock.Update(this.model_goods_stock))
						{
							List<FileName> list = new JavaScriptSerializer().Deserialize<List<FileName>>(this.hidUploadFile.Value);
							if (list.Count > 0)
							{
								this.bllImages.Delete(this.SerialNo);
								foreach (FileName fileName in list)
								{
									this.ModelImages = new WPSL.Model.wpsl_good_images();
									this.ModelImages.SerialNo = this.txtSerialNo.Text.Trim();
									this.ModelImages.Image = fileName.Path;
									if (!string.IsNullOrEmpty(fileName.Name))
									{
										this.ModelImages.Name = fileName.Name;
									}
									this.bllImages.Add(this.ModelImages);
								}
							}
							else
							{
								this.bllImages.Delete(this.SerialNo);
							}
							MessageBox.ResponseScript(this, "showMessage('true','添加成功！',1)");
						}
					}
					else
					{
						MessageBox.ResponseScript(this, "showMessage('false','添加失败！" + this.ModelGoods.Name + "已存在！',0)");
					}
				}
				else
				{
					this.getSerialNo();
					this.ModelGoods = new WPSL.Model.wpsl_goods();
					this.ModelGoods.SerialNo = this.txtSerialNo.Text.Trim();
					this.ModelGoods.Name = this.txtName.Text.Trim().Replace(" ", "").Replace("\n", "").Replace("\r", "");
					this.ModelGoods.Unit = this.txtUnit.Text.Trim().Replace(" ", "").Replace("\n", "").Replace("\r", "");
					string description = StringHelper.ToText(this.txtDescription.Text.Trim().Replace("\n", "").Replace("\r", ""));
					this.ModelGoods.Description = description;
					this.ModelGoods.TypeId = new int?(int.Parse(this.ddlType.SelectedValue));
					if (this.ddlBrand.SelectedValue != "")
					{
						this.ModelGoods.BrandId = new int?(int.Parse(this.ddlBrand.SelectedValue));
					}
					else
					{
						this.ModelGoods.BrandId = null;
					}
					this.ModelGoods.Creator = new Guid(base.UserId);
					this.ModelGoods.CreateTime = new DateTime?(DateTime.Now);
					this.ModelGoods.ColumnId = base.modelAreaUser.ColumnID;
					this.ModelGoods.ColumnPath = base.modelAreaUser.ColumnPath;
					this.model_goods_stock = new WPSL.Model.wpsl_goods_stock();
					this.model_goods_stock.Id = Guid.NewGuid();
					this.model_goods_stock.SerialNo = this.txtSerialNo.Text.Trim();
					this.model_goods_stock.StockNum = new int?(0);
					this.model_goods_stock.PreDeliverStockNum = new int?(0);
					this.model_goods_stock.ColumnPath = base.modelAreaUser.ColumnPath;
					this.model_goods_stock.ColumnId = new int?(base.modelAreaUser.ColumnID);
					if (!this.bllGoods.Exists(this.ModelGoods.Name, base.modelAreaUser.ColumnID))
					{
						if (this.bllGoods.Add(this.ModelGoods) && this.bll_goods_stock.Add(this.model_goods_stock))
						{
							List<FileName> list = new JavaScriptSerializer().Deserialize<List<FileName>>(this.hidUploadFile.Value);
							if (list.Count > 0)
							{
								foreach (FileName fileName in list)
								{
									this.ModelImages = new WPSL.Model.wpsl_good_images();
									this.ModelImages.SerialNo = this.txtSerialNo.Text.Trim();
									this.ModelImages.Image = fileName.Path;
									this.ModelImages.Name = fileName.Name;
									this.bllImages.Add(this.ModelImages);
								}
							}
							MessageBox.ResponseScript(this, "showMessage('true','添加成功！',1)");
						}
						else
						{
							MessageBox.ResponseScript(this, "showMessage('false','添加失败！',0)");
						}
					}
					else
					{
						MessageBox.ResponseScript(this, "showMessage('false','该物品已存在 请勿重复添加',0)");
					}
				}
			}
		}

		// Token: 0x0400014C RID: 332
		private WPSL.Model.wpsl_goods ModelGoods = new WPSL.Model.wpsl_goods();

		// Token: 0x0400014D RID: 333
		private WPSL.BLL.wpsl_goods bllGoods = new WPSL.BLL.wpsl_goods();

		// Token: 0x0400014E RID: 334
		private WPSL.Model.wpsl_good_images ModelImages = new WPSL.Model.wpsl_good_images();

		// Token: 0x0400014F RID: 335
		private WPSL.BLL.wpsl_good_images bllImages = new WPSL.BLL.wpsl_good_images();

		// Token: 0x04000150 RID: 336
		private WPSL.Model.wpsl_goods_brand ModelBrand = new WPSL.Model.wpsl_goods_brand();

		// Token: 0x04000151 RID: 337
		private WPSL.BLL.wpsl_goods_brand bllBrand = new WPSL.BLL.wpsl_goods_brand();

		// Token: 0x04000152 RID: 338
		private WPSL.Model.wpsl_goods_type ModelType = new WPSL.Model.wpsl_goods_type();

		// Token: 0x04000153 RID: 339
		private WPSL.BLL.wpsl_goods_type bllType = new WPSL.BLL.wpsl_goods_type();

		// Token: 0x04000154 RID: 340
		private WPSL.Model.wpsl_goods_stock model_goods_stock = new WPSL.Model.wpsl_goods_stock();

		// Token: 0x04000155 RID: 341
		private WPSL.BLL.wpsl_goods_stock bll_goods_stock = new WPSL.BLL.wpsl_goods_stock();

		// Token: 0x04000156 RID: 342
		private string SerialNo = "";

		// Token: 0x04000157 RID: 343
		public string ImgName = "";

		// Token: 0x04000158 RID: 344
		protected HtmlForm form1;

		// Token: 0x04000159 RID: 345
		protected HtmlTableRow _SerialNo;

		// Token: 0x0400015A RID: 346
		protected TextBox txtSerialNo;

		// Token: 0x0400015B RID: 347
		protected TextBox txtName;

		// Token: 0x0400015C RID: 348
		protected DropDownList ddlType;

		// Token: 0x0400015D RID: 349
		protected DropDownList ddlBrand;

		// Token: 0x0400015E RID: 350
		protected TextBox txtUnit;

		// Token: 0x0400015F RID: 351
		protected TextBox txtDescription;

		// Token: 0x04000160 RID: 352
		protected HiddenField hidUploadFile;

		// Token: 0x04000161 RID: 353
		protected Button btnsubmit;

		// Token: 0x04000162 RID: 354
		protected Button btncancel;
	}
}
