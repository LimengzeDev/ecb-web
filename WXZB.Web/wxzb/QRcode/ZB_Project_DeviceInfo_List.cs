using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace WXZB.Web.wxzb.QRcode
{
	// Token: 0x0200001D RID: 29
	public class ZB_Project_DeviceInfo_List : AdminCommonJC
	{
		// Token: 0x0600008A RID: 138 RVA: 0x0000B1E0 File Offset: 0x000093E0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				Guid.TryParse(base.Request.QueryString["Id"], out this.ProjectId);
			}
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				this.BindPage();
				this.Bind();
			}
		}

		// Token: 0x0600008B RID: 139 RVA: 0x0000B250 File Offset: 0x00009450
		private void Bind()
		{
			this.AspNetPager1.PageSize = Convert.ToInt32(this.ddlPageSize.SelectedValue);
			string where = this.GetWhere();
			string text = "ZB_DeviceInfo a left join ZB_BrandInfo b on a.ModelId=b.Id  left join ZB_TypeInfo c on a.TypeId = c.Id  ";
			string showField = "a.*,TypeName,BrandName";
			string orderField = " a.CreateTime desc,a.IsBfPass";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x0600008C RID: 140 RVA: 0x0000B2E0 File Offset: 0x000094E0
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("1=1");
			if (this.ProjectId != Guid.Empty)
			{
				stringBuilder.AppendFormat("AND ProjectId='{0}'", this.ProjectId);
			}
			if (this.ddlQRCode.SelectedValue != "-1")
			{
				if (this.ddlQRCode.SelectedValue == "0")
				{
					stringBuilder.Append(" and ( QRCodeNo = '' OR QRCodeNo IS NULL )");
				}
				else if (this.ddlQRCode.SelectedValue == "1")
				{
					stringBuilder.Append(" and QRCodeNo <> ''");
				}
			}
			if (this.txtSelect.Text.Trim() != "")
			{
				stringBuilder.AppendFormat(" and (charindex('{0}',DeviceCode)>0 or  charindex('{0}',DeviceName)>0)", DataSecurity.FilteSQLStrAll(this.txtSelect.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600008D RID: 141 RVA: 0x0000B3F4 File Offset: 0x000095F4
		protected void BindPage()
		{
			this.ddlPageSize.Items.Add(new ListItem("10", "10"));
			this.ddlPageSize.Items.Add(new ListItem("25", "25"));
			this.ddlPageSize.Items.Add(new ListItem("50", "50"));
			this.ddlPageSize.Items.Add(new ListItem("100", "100"));
			this.ddlQRCode.Items.Add(new ListItem("==请选择==", "-1"));
			this.ddlQRCode.Items.Add(new ListItem("已绑定", "1"));
			this.ddlQRCode.Items.Add(new ListItem("未绑定", "0"));
		}

		// Token: 0x0600008E RID: 142 RVA: 0x0000B4E4 File Offset: 0x000096E4
		protected void btnImport_Click(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				if (this.fuProfessor.PostedFile != null && this.fuProfessor.PostedFile.FileName.Length > 0)
				{
					if (string.IsNullOrEmpty(base.UserName))
					{
						MessageBox.Show(this, "登录超时请重新登录！");
						return;
					}
					if (Path.GetExtension(this.fuProfessor.PostedFile.FileName) != ".xls")
					{
						MessageBox.Show(this, "请选择Execl文件！");
						return;
					}
					UpLoad upLoad = new UpLoad();
					UpLoad.UploadFileInfo uploadFileInfo = upLoad.UpLoadFileTemp(this.fuProfessor, base.modelAreaUser.ColumnPath, base.modelAreaUser.UserName, CodeTable.FileType.files);
					DataTable excelData = DataToExcel.GetExcelData(uploadFileInfo.AbsolutePath);
					stringBuilder.Append(this.ImportData(excelData));
					this.Bind();
				}
				else
				{
					MessageBox.Show(this, "请选择Excel文件!");
				}
			}
			catch (Exception ex)
			{
				stringBuilder.Append("<li>文件内容格式不正确，请按照模板进行填写！" + ex.ToString() + ex.StackTrace + "</li>");
			}
			this.lblMessage.Text = stringBuilder.ToString();
		}

		// Token: 0x0600008F RID: 143 RVA: 0x0000B63C File Offset: 0x0000983C
		protected string ImportData(DataTable dt)
		{
			int num = 0;
			StringBuilder stringBuilder = new StringBuilder();
			DataTable dataTable = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId=87").Tables[0];
			DataTable dataTable2 = this.bllBrandInfo.GetList("ParentID=0 AND ColumnId=" + base.modelAreaUser.ColumnID).Tables[0];
			DataTable dataTable3 = this.bllSiteInfo.GetList("ParentID=0 AND ColumnId=" + base.modelAreaUser.ColumnID).Tables[0];
			string text = "(ParentID=0 AND ColumnId=" + base.modelAreaUser.ColumnID + ")";
			if (base.modelAreaUser.ColumnDepth > 3)
			{
				object obj = text;
				text = string.Concat(new object[]
				{
					obj,
					"OR(ParentID=0 AND IsPublish=1 AND ColumnId=",
					base.modelAreaUser.ParentID,
					")"
				});
			}
			DataTable dataTable4 = this.bllTypeInfo.GetList(text).Tables[0];
			try
			{
				for (int i = 0; i < dt.Rows.Count; i++)
				{
					int num2 = i + 2;
					DataTable dataTable5 = new DataTable();
					if (!string.IsNullOrEmpty(dt.Rows[i]["所属学校(非必填)"].ToString()) && (dataTable5 = this.bllArea.GetList(string.Concat(new string[]
					{
						"AreaName='",
						dt.Rows[i]["所属学校(非必填)"].ToString(),
						"'  AND ColumnPath LIKE '",
						base.modelAreaUser.ColumnPath,
						"|%'"
					})).Tables[0]).Rows.Count == 0)
					{
						stringBuilder.Append("<li>excel:第" + num2 + "行,所属学校：不存在！</li>");
					}
					else
					{
						string text2 = dt.Rows[i]["设备名称"].ToString();
						DateTime value;
						if (string.IsNullOrEmpty(text2))
						{
							stringBuilder.Append("<li>excel:第" + num2 + "行,设备名称：不能为空！</li>");
						}
						else if (!DateTime.TryParse(dt.Rows[i]["购买时间"].ToString(), out value))
						{
							stringBuilder.Append(string.Concat(new object[]
							{
								"<li>第",
								num2,
								"行,设备：",
								text2,
								",购买时间：格式错误，请设为'yyyy/MM/dd'格式！</li>"
							}));
						}
						else
						{
							int num3 = 0;
							if (!int.TryParse(dt.Rows[i]["保修月份"].ToString(), out num3))
							{
								stringBuilder.Append(string.Concat(new object[]
								{
									"<li>第",
									num2,
									"行,设备：",
									text2,
									",保修月份：格式错误，请设为数字！</li>"
								}));
							}
							else
							{
								decimal value2 = 0m;
								if (!decimal.TryParse(dt.Rows[i]["设备价格"].ToString(), out value2))
								{
									stringBuilder.Append(string.Concat(new object[]
									{
										"<li>第",
										num2,
										"行,设备：",
										text2,
										",设备价格：格式错误，请设为金额数字！</li>"
									}));
								}
								else
								{
									dataTable2.DefaultView.RowFilter = "BrandName='" + dt.Rows[i]["品牌名"] + "'";
									if (dataTable2.DefaultView.Count == 0)
									{
										stringBuilder.Append(string.Concat(new object[]
										{
											"<li>第",
											num2,
											"行,设备：",
											text2,
											",品牌名：不存在！</li>"
										}));
									}
									else
									{
										DataTable dataTable6 = this.bllBrandInfo.GetList(string.Concat(new object[]
										{
											"ParentID=",
											dataTable2.DefaultView.ToTable().Rows[0]["Id"],
											" AND BrandName='",
											dt.Rows[i]["品牌型号"],
											"'"
										})).Tables[0];
										if (dataTable6.Rows.Count == 0)
										{
											stringBuilder.Append(string.Concat(new object[]
											{
												"<li>第",
												num2,
												"行,设备：",
												text2,
												",品牌型号：错误或不存在！</li>"
											}));
										}
										else
										{
											dataTable4.DefaultView.RowFilter = "TypeName='" + dt.Rows[i]["设备父类型"] + "'";
											if (dataTable4.DefaultView.Count == 0)
											{
												stringBuilder.Append(string.Concat(new object[]
												{
													"<li>第",
													num2,
													"行,设备：",
													text2,
													",设备父类型：不存在！</li>"
												}));
											}
											else
											{
												DataTable dataTable7 = this.bllTypeInfo.GetList(string.Concat(new object[]
												{
													"ParentID=",
													dataTable4.DefaultView.ToTable().Rows[0]["Id"],
													" AND TypeName='",
													dt.Rows[i]["设备子类型"],
													"'"
												})).Tables[0];
												if (dataTable7.Rows.Count == 0)
												{
													stringBuilder.Append(string.Concat(new object[]
													{
														"<li>第",
														num2,
														"行,设备：",
														text2,
														",设备子类型：错误或不存在！</li>"
													}));
												}
												else
												{
													WXZB.Model.ZB_DeviceInfo zb_DeviceInfo = new WXZB.Model.ZB_DeviceInfo();
													zb_DeviceInfo.Id = Guid.NewGuid();
													zb_DeviceInfo.DeviceName = text2;
													zb_DeviceInfo.ModelId = new int?(int.Parse(dataTable6.Rows[0]["Id"].ToString()));
													zb_DeviceInfo.TypeId = new int?(int.Parse(dataTable7.Rows[0]["Id"].ToString()));
													zb_DeviceInfo.EquipTime = new DateTime?(value);
													zb_DeviceInfo.GuaranteeMonth = new int?(num3);
													zb_DeviceInfo.GuaranteePeriod = new DateTime?(value.AddMonths(num3));
													zb_DeviceInfo.DeviceState = new int?(Convert.ToInt32(0.ToString()));
													zb_DeviceInfo.MaintenanceNum = new int?(0);
													zb_DeviceInfo.DevicePrice = new decimal?(value2);
													zb_DeviceInfo.CreateUser = new Guid(base.UserId);
													zb_DeviceInfo.CreateTime = new DateTime?(DateTime.Now);
													if (dataTable5.Rows.Count > 0)
													{
														zb_DeviceInfo.ColumnId = new int?(Convert.ToInt32(dataTable5.Rows[0]["ColumnID"].ToString()));
														zb_DeviceInfo.ColumnPath = dataTable5.Rows[0]["ColumnPath"].ToString();
													}
													else
													{
														zb_DeviceInfo.ColumnId = new int?(base.modelAreaUser.ColumnID);
														zb_DeviceInfo.ColumnPath = base.modelAreaUser.ColumnPath;
													}
													zb_DeviceInfo.WLStatus = 0.ToString();
													this.model_Project = this.bll_Project.GetModel(this.ProjectId);
													if (this.model_Project != null)
													{
														this.model_Fun = this.bll_Fun.GetModelByDictValue(Convert.ToInt32(this.model_Project.FundingSourceId), base.modelAreaUser.ColumnID);
														if (this.model_Fun != null)
														{
															zb_DeviceInfo.MoneyPlace = this.model_Fun.DictText;
															zb_DeviceInfo.IsSubmitCountry = this.model_Fun.IsSubmitCountry;
														}
														zb_DeviceInfo.Supplier = this.model_Project.Supplier;
														zb_DeviceInfo.ProjectId = this.ProjectId;
													}
													dataTable3.DefaultView.RowFilter = "SiteName='" + dt.Rows[i]["所属楼栋(非必填)"] + "'";
													DataTable dataTable8;
													if (dataTable3.DefaultView.Count > 0 && !string.IsNullOrEmpty(dt.Rows[i]["所属单元(非必填)"].ToString()) && (dataTable8 = this.bllSiteInfo.GetList(string.Concat(new object[]
													{
														"ParentID=",
														dataTable3.DefaultView.ToTable().Rows[0]["Id"],
														" AND SiteName='",
														dt.Rows[i]["所属单元(非必填)"],
														"'"
													})).Tables[0]).Rows.Count > 0)
													{
														zb_DeviceInfo.SiteId = new int?(int.Parse(dataTable8.Rows[0]["Id"].ToString()));
														zb_DeviceInfo.SitePath = dataTable8.Rows[0]["SitePath"].ToString();
													}
													DataTable dataTable9 = this.bllDeviceInfo.GetList(1, "TypeId=" + zb_DeviceInfo.TypeId, "DeviceCode desc").Tables[0];
													if (dataTable9.Rows.Count > 0)
													{
														zb_DeviceInfo.DeviceCode = (long.Parse(dataTable9.Rows[0]["DeviceCode"].ToString()) + 1L).ToString();
													}
													else
													{
														zb_DeviceInfo.DeviceCode = zb_DeviceInfo.TypeId + "00001";
														while (this.bllDeviceInfo.GetRecordCount("DeviceCode='" + zb_DeviceInfo.DeviceCode + "'") > 0)
														{
															zb_DeviceInfo.DeviceCode = (long.Parse(dataTable9.Rows[0]["DeviceCode"].ToString()) + 1L).ToString();
														}
													}
													zb_DeviceInfo.EquipNo = DateTime.Now.ToString("yyyyMMdd") + this.bllDeviceInfo.GetRecordCount("CONVERT(DATE,CreateTime)='" + DateTime.Now.ToString("yyyyMMdd") + "'").ToString("0000");
													while (this.bllDeviceInfo.GetRecordCount("EquipNo='" + zb_DeviceInfo.EquipNo + "'") > 0)
													{
														zb_DeviceInfo.EquipNo = DateTime.Now.ToString("yyyyMMdd") + long.Parse(zb_DeviceInfo.EquipNo.Substring(5, 4) + 1);
													}
													if (this.bllDeviceInfo.Add(zb_DeviceInfo))
													{
														num++;
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
			catch
			{
				stringBuilder.Append("<li>导入模板格式错误，请使用最新下载的模板</li>");
			}
			stringBuilder.Append("<li>导入设备成功" + num + "条</li>");
			return stringBuilder.ToString();
		}

		// Token: 0x06000090 RID: 144 RVA: 0x0000C318 File Offset: 0x0000A518
		private string TranslateText(DataTable dict, string typeId, string text)
		{
			dict.DefaultView.RowFilter = string.Format("DictTypeId={0} and DictText='{1}'", typeId, text);
			string result = string.Empty;
			if (dict.DefaultView.Count > 0)
			{
				result = dict.DefaultView.ToTable().Rows[0]["DictValue"].ToString();
			}
			return result;
		}

		// Token: 0x06000091 RID: 145 RVA: 0x0000C388 File Offset: 0x0000A588
		public string IdToPath(string columnId)
		{
			return this.bllArea.GetList("ColumnId = '" + columnId + "'").Tables[0].Rows[0]["ColumnPath"].ToString();
		}

		// Token: 0x06000092 RID: 146 RVA: 0x0000C3DC File Offset: 0x0000A5DC
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				if (!string.IsNullOrEmpty(this.gvInfo.DataKeys[e.Row.RowIndex][0].ToString()))
				{
					Guid id = new Guid(this.gvInfo.DataKeys[e.Row.RowIndex][0].ToString());
					this.modelDeviceInfo = this.bllDeviceInfo.GetModel(id);
					Label label = (Label)e.Row.FindControl("lblEndTime");
					label.Text = Convert.ToDateTime(this.bllDeviceInfo.GetModel(id).GuaranteePeriod.ToString()).ToLongDateString();
					YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
					YunEdu.BLL.Site_DictType site_DictType = new YunEdu.BLL.Site_DictType();
					DataTable dataTable = site_Dictionary.GetList("DictTypeId = 87 and DictValue ='" + this.modelDeviceInfo.DeviceState.ToString() + "'").Tables[0];
					Label label2 = (Label)e.Row.FindControl("lblState");
					object obj = dataTable.Rows[0]["DictText"];
					if (dataTable.Rows.Count > 0 && !string.IsNullOrEmpty(obj.ToString()))
					{
						label2.Text = obj.ToString();
					}
					else
					{
						label2.Text = "状态异常";
					}
					HyperLink hyperLink = (HyperLink)e.Row.FindControl("btnBind");
					LinkButton linkButton = (LinkButton)e.Row.FindControl("btnRelieve");
					if (this.modelDeviceInfo != null)
					{
						if (!string.IsNullOrEmpty(this.modelDeviceInfo.QRCodeNo))
						{
							linkButton.Visible = true;
						}
						else
						{
							hyperLink.Visible = true;
						}
					}
				}
			}
		}

		// Token: 0x06000093 RID: 147 RVA: 0x0000C5F3 File Offset: 0x0000A7F3
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000094 RID: 148 RVA: 0x0000C5FD File Offset: 0x0000A7FD
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000095 RID: 149 RVA: 0x0000C608 File Offset: 0x0000A808
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "btnRelieve")
			{
				GridViewRow gridViewRow = (GridViewRow)((LinkButton)e.CommandSource).Parent.Parent;
				Guid id = new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex].Value.ToString());
				this.modelDeviceInfo = this.bllDeviceInfo.GetModel(id);
				if (!string.IsNullOrEmpty(this.modelDeviceInfo.QRCode) && File.Exists(base.Server.MapPath(this.modelDeviceInfo.QRCode)))
				{
					File.Delete(base.Server.MapPath(this.modelDeviceInfo.QRCode));
				}
				this.modelDeviceInfo.QRCode = "";
				this.modelDeviceInfo.QRCodeNo = "";
				if (this.bllDeviceInfo.Update(this.modelDeviceInfo))
				{
					MessageBox.Show(this, "成功解除绑定!");
					this.Bind();
				}
				else
				{
					MessageBox.Show(this, "操作失败!");
				}
			}
		}

		// Token: 0x06000096 RID: 150 RVA: 0x0000C73C File Offset: 0x0000A93C
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					Guid id = new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString());
					this.bllDeviceInfo.Delete(id);
				}
			}
			this.Bind();
		}

		// Token: 0x06000097 RID: 151 RVA: 0x0000C810 File Offset: 0x0000AA10
		protected void btnSearch_Click1(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000098 RID: 152 RVA: 0x0000C81A File Offset: 0x0000AA1A
		protected void ddlPageSize_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000099 RID: 153 RVA: 0x0000C824 File Offset: 0x0000AA24
		protected void ddlQRCode_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600009A RID: 154 RVA: 0x0000C830 File Offset: 0x0000AA30
		protected void btnBindQRCode_Click(object sender, EventArgs e)
		{
			List<Guid> list = new List<Guid>();
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = gridViewRow.FindControl("chkItem1") as CheckBox;
				if (checkBox != null && checkBox.Checked)
				{
					list.Add(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
				}
			}
			if (list.Count == 0)
			{
				MessageBox.ResponseScript(this, "layer.alert(\"请选择一项操作！\", { icon: 7, title: '系统提示' });");
			}
			else
			{
				DataCache.SetCache(base.UserId + "_DeviceId", list);
				MessageBox.ResponseScript(this, "top.topManager.openPage({id:'qrcode_order',href:\"/wxzb/QRcode/QRcodePayment.aspx?type=1&s=" + DateTime.Now.Millisecond + "\",title:'订单详情'});");
			}
		}

		// Token: 0x04000145 RID: 325
		private WXZB.Model.ZB_DeviceInfo modelDeviceInfo = new WXZB.Model.ZB_DeviceInfo();

		// Token: 0x04000146 RID: 326
		private WXZB.BLL.ZB_DeviceInfo bllDeviceInfo = new WXZB.BLL.ZB_DeviceInfo();

		// Token: 0x04000147 RID: 327
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000148 RID: 328
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000149 RID: 329
		private WXZB.Model.ZB_Project model_Project = new WXZB.Model.ZB_Project();

		// Token: 0x0400014A RID: 330
		private WXZB.BLL.ZB_Project bll_Project = new WXZB.BLL.ZB_Project();

		// Token: 0x0400014B RID: 331
		private WXZB.BLL.ZB_Funding_Sources bll_Fun = new WXZB.BLL.ZB_Funding_Sources();

		// Token: 0x0400014C RID: 332
		private WXZB.Model.ZB_Funding_Sources model_Fun = new WXZB.Model.ZB_Funding_Sources();

		// Token: 0x0400014D RID: 333
		private WXZB.BLL.ZB_BrandInfo bllBrandInfo = new WXZB.BLL.ZB_BrandInfo();

		// Token: 0x0400014E RID: 334
		private WXZB.BLL.ZB_TypeInfo bllTypeInfo = new WXZB.BLL.ZB_TypeInfo();

		// Token: 0x0400014F RID: 335
		private WXZB.BLL.ZB_SiteInfo bllSiteInfo = new WXZB.BLL.ZB_SiteInfo();

		// Token: 0x04000150 RID: 336
		private WXZB.Model.ZB_SiteInfo modelSiteInfo = new WXZB.Model.ZB_SiteInfo();

		// Token: 0x04000151 RID: 337
		public Guid ProjectId = Guid.Empty;

		// Token: 0x04000152 RID: 338
		protected HtmlForm form1;

		// Token: 0x04000153 RID: 339
		protected Panel pnlSelect;

		// Token: 0x04000154 RID: 340
		protected Label lblPageSize;

		// Token: 0x04000155 RID: 341
		protected DropDownList ddlPageSize;

		// Token: 0x04000156 RID: 342
		protected Label Label1;

		// Token: 0x04000157 RID: 343
		protected DropDownList ddlQRCode;

		// Token: 0x04000158 RID: 344
		protected TextBox txtSelect;

		// Token: 0x04000159 RID: 345
		protected Button btnSearch;

		// Token: 0x0400015A RID: 346
		protected HtmlInputButton btnAdd_zb;

		// Token: 0x0400015B RID: 347
		protected Button btnDel;

		// Token: 0x0400015C RID: 348
		protected FileUpload fuProfessor;

		// Token: 0x0400015D RID: 349
		protected Button btnImport;

		// Token: 0x0400015E RID: 350
		protected Label lblNoBind;

		// Token: 0x0400015F RID: 351
		protected Button btnBindQRCode;

		// Token: 0x04000160 RID: 352
		protected GridView gvInfo;

		// Token: 0x04000161 RID: 353
		protected AspNetPager AspNetPager1;

		// Token: 0x04000162 RID: 354
		protected Panel Panel1;

		// Token: 0x04000163 RID: 355
		protected Label lblMessage;
	}
}
