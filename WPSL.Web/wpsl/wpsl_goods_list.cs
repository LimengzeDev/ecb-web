using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WPSL.BLL;
using WPSL.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.Common;

namespace WPSL.Web.wpsl
{
	// Token: 0x02000023 RID: 35
	public class wpsl_goods_list : AdminCommonJC
	{
		// Token: 0x06000107 RID: 263 RVA: 0x00017E88 File Offset: 0x00016088
		protected void Page_Load(object sender, EventArgs e)
		{
			this.lblMessage.Text = "";
			if (!base.IsPostBack)
			{
				this.Bind();
				this.Bindddltype();
				this.BindddlBrand();
			}
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00017EC8 File Offset: 0x000160C8
		private void Bind()
		{
			string where = this.GetWhere();
			string text = "wpsl_goods a left join wpsl_goods_type b on a.TypeId=b.id left join wpsl_goods_brand c on a.BrandId=c.id";
			string showField = "  a.SerialNo,Name,Unit,Description,b.TypeName,c.BrandName";
			string orderField = " CreateTime desc";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00017F3C File Offset: 0x0001613C
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("a.ColumnId=" + base.modelAreaUser.ColumnID);
			if (this.txtName.Text.Trim() != "")
			{
				if (this.ddlSelect.SelectedValue == "1")
				{
					stringBuilder.AppendFormat(" and charindex('{0}',a.SerialNo)>0 ", DataSecurity.FilteSQLStrAll(this.txtName.Text.Trim()));
				}
				if (this.ddlSelect.SelectedValue == "2")
				{
					stringBuilder.AppendFormat(" and charindex('{0}',a.Name)>0 ", DataSecurity.FilteSQLStrAll(this.txtName.Text.Trim()));
				}
			}
			if (this.ddlType.SelectedValue != "")
			{
				stringBuilder.AppendFormat(" and TypeId={0}", this.ddlType.SelectedValue.Trim());
			}
			if (this.ddlBrand.SelectedValue != "")
			{
				stringBuilder.AppendFormat(" and BrandId={0}", this.ddlBrand.SelectedValue.Trim());
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600010A RID: 266 RVA: 0x0001808C File Offset: 0x0001628C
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

		// Token: 0x0600010B RID: 267 RVA: 0x00018290 File Offset: 0x00016490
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

		// Token: 0x0600010C RID: 268 RVA: 0x00018494 File Offset: 0x00016694
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600010D RID: 269 RVA: 0x000184A0 File Offset: 0x000166A0
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					string serialNo = this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString();
					if (this.bll_goods_stock.GetRecordCount("StockNum= 0 ") > 0)
					{
						if (!this.bll_apply_goods.Exists(serialNo) && !this.bll_purchase_detail.Exists(serialNo))
						{
							this.bllGoods.Delete(serialNo);
							this.bll_goods_stock.Delete(serialNo);
							this.bll_goods_images.Delete(serialNo);
							base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('删除成功！');</script>");
						}
						else
						{
							base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('该物品下有申领或申购！',{time: 2000}, function(){ColseWindow(); });</script>");
						}
					}
					else
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('该物品下有库存 不可删除！',{time: 2000}, function(){ColseWindow(); });</script>");
					}
				}
			}
			this.Bind();
		}

		// Token: 0x0600010E RID: 270 RVA: 0x0001863C File Offset: 0x0001683C
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00018646 File Offset: 0x00016846
		protected void ddlType_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00018650 File Offset: 0x00016850
		protected void ddlBrand_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000111 RID: 273 RVA: 0x0001865C File Offset: 0x0001685C
		protected void btnTemplate_Click(object sender, EventArgs e)
		{
			base.Response.Clear();
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("物品信息模板.xls", Encoding.UTF8));
			string filename = base.Server.MapPath("/wpsl/template/物品信息模板.xls");
			base.Response.TransmitFile(filename);
		}

		// Token: 0x06000112 RID: 274 RVA: 0x000186D0 File Offset: 0x000168D0
		protected void btnImport_Click(object sender, EventArgs e)
		{
			if (this.fpFile.PostedFile.FileName.Length == 0 || this.fpFile.PostedFile.ContentLength == 0)
			{
				MessageBox.ResponseScript(this, "layer.alert(\"请选择Excel文件上传!\",{icon:5})");
			}
			else if (Path.GetExtension(this.fpFile.PostedFile.FileName) != ".xls" && Path.GetExtension(this.fpFile.PostedFile.FileName) != ".xlsx")
			{
				MessageBox.ResponseScript(this, "layer.alert(\"请选择Excel文件上传!\",{icon:5})");
			}
			else
			{
				UpLoad upLoad = new UpLoad();
				UpLoad.UploadFileInfo uploadFileInfo = upLoad.UpLoadFileTemp(this.fpFile, base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
				DataTable excelData = DataToExcel.GetExcelData(uploadFileInfo.AbsolutePath);
				int num = 0;
				int num2 = 0;
				if (excelData.Rows.Count > 0)
				{
					int i = 1;
					object text;
					while (i < excelData.Rows.Count)
					{
						DataRow dataRow = excelData.Rows[i - 1];
						try
						{
							if (excelData.Rows[i][0].ToString().Trim().Length == 0)
							{
								Label label = this.lblMessage;
								text = label.Text;
								label.Text = string.Concat(new object[]
								{
									text,
									"第",
									i + 2,
									"行 物品名称 为空<br/>"
								});
								num2++;
								goto IL_A30;
							}
							if (excelData.Rows[i][0].ToString().Trim().Length > 150)
							{
								Label label2 = this.lblMessage;
								text = label2.Text;
								label2.Text = string.Concat(new object[]
								{
									text,
									"第",
									i + 2,
									"行 物品名称 过长<br/>"
								});
								num2++;
								goto IL_A30;
							}
							if (this.bllGoods.Exists(excelData.Rows[i][0].ToString().Trim(), base.modelAreaUser.ColumnID))
							{
								Label label3 = this.lblMessage;
								text = label3.Text;
								label3.Text = string.Concat(new object[]
								{
									text,
									"第",
									i + 2,
									"行 物品名称:",
									excelData.Rows[i][0].ToString().Trim(),
									" 已存在<br/>"
								});
								num2++;
								goto IL_A30;
							}
							if (excelData.Rows[i][1].ToString().Trim().Length == 0)
							{
								Label label4 = this.lblMessage;
								text = label4.Text;
								label4.Text = string.Concat(new object[]
								{
									text,
									"第",
									i + 2,
									"行 物品类型 为空<br/>"
								});
								num2++;
								goto IL_A30;
							}
							if (excelData.Rows[i][1].ToString().Trim().Length > 150)
							{
								Label label5 = this.lblMessage;
								text = label5.Text;
								label5.Text = string.Concat(new object[]
								{
									text,
									"第",
									i + 2,
									"行 物品类型 过长<br/>"
								});
								num2++;
								goto IL_A30;
							}
							if (excelData.Rows[i][3].ToString().Trim().Length == 0)
							{
								Label label6 = this.lblMessage;
								text = label6.Text;
								label6.Text = string.Concat(new object[]
								{
									text,
									"第",
									i + 2,
									"行 单位 为空<br/>"
								});
								num2++;
								goto IL_A30;
							}
							if (excelData.Rows[i][3].ToString().Trim().Length > 150)
							{
								Label label7 = this.lblMessage;
								text = label7.Text;
								label7.Text = string.Concat(new object[]
								{
									text,
									"第",
									i + 2,
									"行 单位 过长<br/>"
								});
								num2++;
								goto IL_A30;
							}
						}
						catch (Exception)
						{
							throw;
						}
						goto IL_4F1;
						IL_A30:
						i++;
						continue;
						IL_4F1:
						DataTable dataTable = this.bllType.GetList("TypeName='" + excelData.Rows[i][1].ToString().Trim() + "'").Tables[0];
						DataTable dataTable2 = this.bllBrand.GetList("BrandName='" + excelData.Rows[i][2].ToString().Trim() + "'").Tables[0];
						this.ModelGoods = new WPSL.Model.wpsl_goods();
						this.ModelGoods.SerialNo = this.bllGoods.getGoodsSerialNo();
						this.ModelGoods.Name = excelData.Rows[i][0].ToString().Trim();
						if (dataTable.Rows.Count > 0)
						{
							this.ModelGoods.TypeId = new int?(int.Parse(dataTable.Rows[0]["Id"].ToString()));
						}
						else
						{
							this.ModelType.TypeName = excelData.Rows[i][1].ToString().Trim();
							this.ModelType.ParentId = new int?(0);
							this.ModelType.ColumnId = new int?(base.modelAreaUser.ColumnID);
							this.ModelType.ColumnPath = base.modelAreaUser.ColumnPath;
							bool flag = this.bllType.Add(this.ModelType) > 0;
							if (!flag)
							{
								Label label8 = this.lblMessage;
								text = label8.Text;
								label8.Text = string.Concat(new object[]
								{
									text,
									"第",
									i,
									1,
									"行 物品类型：",
									excelData.Rows[i][1].ToString().Trim(),
									" 添加失败<br/>"
								});
								goto IL_A30;
							}
							DataTable dataTable3 = this.bllType.GetList("TypeName='" + excelData.Rows[i][1].ToString().Trim() + "'").Tables[0];
							this.ModelGoods.TypeId = new int?(int.Parse(dataTable3.Rows[0]["Id"].ToString()));
						}
						if (!string.IsNullOrEmpty(excelData.Rows[i][2].ToString().Trim()))
						{
							if (dataTable2.Rows.Count > 0)
							{
								this.ModelGoods.BrandId = new int?(int.Parse(dataTable2.Rows[0]["Id"].ToString()));
							}
							else
							{
								this.ModelBrand.BrandName = excelData.Rows[i][2].ToString().Trim();
								this.ModelBrand.ParentId = new int?(0);
								this.ModelBrand.ColumnId = new int?(base.modelAreaUser.ColumnID);
								this.ModelBrand.ColumnPath = base.modelAreaUser.ColumnPath;
								if (this.bllBrand.Add(this.ModelBrand))
								{
									DataTable dataTable4 = this.bllBrand.GetList("BrandName='" + excelData.Rows[i][2].ToString().Trim() + "'").Tables[0];
									this.ModelGoods.BrandId = new int?(int.Parse(dataTable4.Rows[0]["Id"].ToString()));
								}
								else
								{
									this.ModelGoods.BrandId = null;
								}
							}
						}
						else
						{
							this.ModelGoods.BrandId = null;
						}
						this.ModelGoods.Unit = excelData.Rows[i][3].ToString().Trim();
						this.ModelGoods.Description = excelData.Rows[i][4].ToString().Trim();
						this.ModelGoods.Creator = base.modelAreaUser.UserId;
						this.ModelGoods.CreateTime = new DateTime?(DateTime.Now);
						this.ModelGoods.ColumnId = base.modelAreaUser.ColumnID;
						this.ModelGoods.ColumnPath = base.modelAreaUser.ColumnPath;
						if (this.bllGoods.Add(this.ModelGoods))
						{
							num++;
						}
						else
						{
							num2++;
						}
						goto IL_A30;
					}
					this.Bind();
					Label label9 = this.lblMessage;
					text = label9.Text;
					label9.Text = string.Concat(new object[]
					{
						text,
						"全部数据：",
						excelData.Rows.Count - 1,
						"条  导入成功：",
						num,
						"条 导入失败：",
						excelData.Rows.Count - 1 - num
					});
				}
				else
				{
					MessageBox.ResponseScript(this, "layer.alert(\"无数据导入\",{icon:5})");
				}
			}
		}

		// Token: 0x04000165 RID: 357
		private WPSL.Model.wpsl_goods ModelGoods = new WPSL.Model.wpsl_goods();

		// Token: 0x04000166 RID: 358
		private WPSL.BLL.wpsl_goods bllGoods = new WPSL.BLL.wpsl_goods();

		// Token: 0x04000167 RID: 359
		private WPSL.Model.wpsl_goods_brand ModelBrand = new WPSL.Model.wpsl_goods_brand();

		// Token: 0x04000168 RID: 360
		private WPSL.BLL.wpsl_goods_brand bllBrand = new WPSL.BLL.wpsl_goods_brand();

		// Token: 0x04000169 RID: 361
		private WPSL.Model.wpsl_goods_type ModelType = new WPSL.Model.wpsl_goods_type();

		// Token: 0x0400016A RID: 362
		private WPSL.BLL.wpsl_goods_type bllType = new WPSL.BLL.wpsl_goods_type();

		// Token: 0x0400016B RID: 363
		private WPSL.Model.wpsl_goods_stock model_goods_stock = new WPSL.Model.wpsl_goods_stock();

		// Token: 0x0400016C RID: 364
		private WPSL.BLL.wpsl_goods_stock bll_goods_stock = new WPSL.BLL.wpsl_goods_stock();

		// Token: 0x0400016D RID: 365
		private WPSL.BLL.wpsl_apply_goods bll_apply_goods = new WPSL.BLL.wpsl_apply_goods();

		// Token: 0x0400016E RID: 366
		private WPSL.BLL.wpsl_purchase_detail bll_purchase_detail = new WPSL.BLL.wpsl_purchase_detail();

		// Token: 0x0400016F RID: 367
		private WPSL.BLL.wpsl_good_images bll_goods_images = new WPSL.BLL.wpsl_good_images();

		// Token: 0x04000170 RID: 368
		private Guid id = Guid.Empty;

		// Token: 0x04000171 RID: 369
		protected HtmlForm form1;

		// Token: 0x04000172 RID: 370
		protected Panel pnlPage;

		// Token: 0x04000173 RID: 371
		protected Panel Panel1;

		// Token: 0x04000174 RID: 372
		protected DropDownList ddlType;

		// Token: 0x04000175 RID: 373
		protected DropDownList ddlBrand;

		// Token: 0x04000176 RID: 374
		protected DropDownList ddlSelect;

		// Token: 0x04000177 RID: 375
		protected TextBox txtName;

		// Token: 0x04000178 RID: 376
		protected Button btnSearch;

		// Token: 0x04000179 RID: 377
		protected Button btnTemplate;

		// Token: 0x0400017A RID: 378
		protected Panel File;

		// Token: 0x0400017B RID: 379
		protected FileUpload fpFile;

		// Token: 0x0400017C RID: 380
		protected Button btnImport;

		// Token: 0x0400017D RID: 381
		protected HtmlInputButton btnAdd;

		// Token: 0x0400017E RID: 382
		protected Button btnDel;

		// Token: 0x0400017F RID: 383
		protected GridView gvInfo;

		// Token: 0x04000180 RID: 384
		protected AspNetPager AspNetPager1;

		// Token: 0x04000181 RID: 385
		protected Label lblMessage;
	}
}
