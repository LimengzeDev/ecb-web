using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using WXZB.BLL;
using WXZB.Common;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace WXZB.Web.wxzb.QRcode
{
	// Token: 0x0200001E RID: 30
	public class ZB_Project_Edit : AdminCommonJC
	{
		// Token: 0x0600009C RID: 156 RVA: 0x0000CA00 File Offset: 0x0000AC00
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				this.BindList();
				if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
				{
					this.Show();
					this.btnsubmit.Text = "保存";
					this.btnCLer.Visible = true;
					this.ddlDeliveryMethod.Enabled = false;
				}
			}
		}

		// Token: 0x0600009D RID: 157 RVA: 0x0000CA7C File Offset: 0x0000AC7C
		public void BindList()
		{
			string strWhere = "ColumnId='" + base.modelAreaUser.ColumnID + "'";
			DataSet model = GetRecordByPageOrder.GetModel("zb_funding_sources", "*", strWhere, null);
			this.ddlFundingSource.DataSource = model;
			this.ddlFundingSource.DataTextField = "DictText";
			this.ddlFundingSource.DataValueField = "DictValue";
			this.ddlFundingSource.DataBind();
			foreach (object obj in Enum.GetValues(typeof(CommonEnum.DeliveryMethod)))
			{
				CommonEnum.DeliveryMethod deliveryMethod = (CommonEnum.DeliveryMethod)obj;
				ListItem listItem = new ListItem();
				ListItem listItem2 = listItem;
				int num = (int)deliveryMethod;
				listItem2.Value = num.ToString();
				listItem.Text = EnumDescription.GetDescription(deliveryMethod);
				this.ddlDeliveryMethod.Items.Add(listItem);
			}
		}

		// Token: 0x0600009E RID: 158 RVA: 0x0000CB98 File Offset: 0x0000AD98
		public void Show()
		{
			this.model_Project = this.bll_Project.GetModel(new Guid(base.Request.QueryString["Id"]));
			if (this.model_Project != null)
			{
				this.txtProjectNo.Text = this.model_Project.ProjectNo;
				this.txtProjectName.Text = this.model_Project.ProjectName;
				if (this.model_Project.BidDate != null)
				{
					this.txtBidDate.Text = this.model_Project.BidDate.Value.ToString("yyyy-MM-dd");
				}
				this.txtBidMoney.Text = this.model_Project.BidMoney.ToString();
				this.txtTenderManner.Text = this.model_Project.TenderManner;
				this.txtSupplier.Text = this.model_Project.Supplier;
				this.ddlDeliveryMethod.SelectedValue = this.model_Project.DeliveryMethod;
				this.ddlFundingSource.SelectedValue = this.model_Project.FundingSourceId;
				this.txtGuaranteeMoney.Text = this.model_Project.GuaranteeMoney.ToString();
				this.txtGovernmentNo.Text = this.model_Project.GovernmentNo.ToString();
				if (this.model_Project.PledgePeriodBegin != null)
				{
					this.txtPledgePeriodBegin.Text = this.model_Project.PledgePeriodBegin.Value.ToString("yyyy-MM-dd");
				}
				if (this.model_Project.PledgePeriodEnd != null)
				{
					this.txtPledgePeriodEnd.Text = this.model_Project.PledgePeriodEnd.Value.ToString("yyyy-MM-dd");
				}
				this.txtDownPayment.Text = this.model_Project.DownPayment.ToString();
				if (this.model_Project.DownPaymentDay != null)
				{
					this.txtDownPaymentDay.Text = this.model_Project.DownPaymentDay.Value.ToString("yyyy-MM-dd");
				}
				this.txtDownPaymentDesc.Text = this.model_Project.DownPaymentDesc;
				this.txtStagingRatio.Text = this.model_Project.StagingRatio.ToString();
				this.txtStagingDesc.Text = this.model_Project.StagingDesc;
			}
		}

		// Token: 0x0600009F RID: 159 RVA: 0x0000CE6C File Offset: 0x0000B06C
		protected void btnsubmit_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				this.model_Project = this.bll_Project.GetModel(new Guid(base.Request.QueryString["Id"]));
				if (this.model_Project.FundingSourceId != this.ddlFundingSource.SelectedValue)
				{
					this.model_Fun = this.bll_Fun.GetModelByDictValue(Convert.ToInt32(this.ddlFundingSource.SelectedValue), base.modelAreaUser.ColumnID);
					if (this.model_Fun != null)
					{
						if (!this.bllDeviceInfo.Update(this.model_Project.Id, this.model_Fun.IsSubmitCountry, this.model_Fun.DictText))
						{
							return;
						}
					}
				}
				this.GetInfos(this.model_Project);
				if (this.bll_Project.Update(this.model_Project))
				{
					this.HidProjectId.Value = this.model_Project.Id.ToString();
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('保存成功!'); ColseWindow();</script>");
				}
				else
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('发生未知错误!'); </script>");
				}
			}
			else
			{
				this.model_Project = new WXZB.Model.ZB_Project();
				this.model_Project.Id = Guid.NewGuid();
				this.GetInfos(this.model_Project);
				this.model_Project.CheckStatus = 0.ToString();
				if (this.bll_Project.Exists(this.model_Project.ProjectNo, base.modelAreaUser.ColumnID))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('该项目编号已存在!请重试'); </script>");
				}
				else if (this.bll_Project.Add(this.model_Project))
				{
					this.HidProjectId.Value = this.model_Project.Id.ToString();
					this.container.Style.Add("display", "none");
					this.zb_list.Style.Add("display", "block");
					this.Bind();
				}
				else
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('发生未知错误!'); </script>");
				}
			}
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x0000D11C File Offset: 0x0000B31C
		private void Bind()
		{
			string where = this.GetWhere();
			string text = "ZB_DeviceInfo a left join ZB_BrandInfo b on a.ModelId=b.Id  left join ZB_TypeInfo c on a.TypeId = c.Id  ";
			string showField = "a.*,TypeName,BrandName";
			string orderField = " a.CreateTime desc,a.IsBfPass";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x0000D190 File Offset: 0x0000B390
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" a.ColumnPath Like '" + base.modelAreaUser.ColumnPath + "%'");
			stringBuilder.AppendFormat("AND a.ColumnId='{0}'", base.modelAreaUser.ColumnID.ToString());
			if (new Guid(this.HidProjectId.Value.ToString()) != Guid.Empty)
			{
				stringBuilder.AppendFormat("AND ProjectId='{0}'", new Guid(this.HidProjectId.Value.ToString()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x0000D23C File Offset: 0x0000B43C
		public WXZB.Model.ZB_Project GetInfos(WXZB.Model.ZB_Project model)
		{
			model.ProjectNo = this.txtProjectNo.Text.Trim();
			model.ProjectName = this.txtProjectName.Text.Trim();
			model.BidDate = new DateTime?(Convert.ToDateTime(this.txtBidDate.Text.Trim()));
			model.BidMoney = new decimal?(Convert.ToDecimal(this.txtBidMoney.Text.Trim()));
			model.TenderManner = this.txtTenderManner.Text.Trim();
			model.Supplier = this.txtSupplier.Text.Trim();
			model.DeliveryMethod = this.ddlDeliveryMethod.SelectedValue;
			model.FundingSourceId = this.ddlFundingSource.SelectedValue;
			model.GovernmentNo = this.txtGovernmentNo.Text.Trim();
			model.GuaranteeMoney = new decimal?(Convert.ToDecimal(this.txtGuaranteeMoney.Text.Trim()));
			model.PledgePeriodBegin = new DateTime?(Convert.ToDateTime(this.txtPledgePeriodBegin.Text.Trim()));
			model.PledgePeriodEnd = new DateTime?(Convert.ToDateTime(this.txtPledgePeriodEnd.Text.Trim()));
			model.DownPayment = new decimal?(Convert.ToDecimal(this.txtDownPayment.Text.Trim()));
			model.DownPaymentDay = new DateTime?(Convert.ToDateTime(this.txtDownPaymentDay.Text.Trim()));
			model.DownPaymentDesc = this.txtDownPaymentDesc.Text.Trim();
			model.StagingRatio = new decimal?(Convert.ToDecimal(this.txtStagingRatio.Text.Trim()));
			model.StagingDesc = this.txtStagingDesc.Text.Trim();
			model.ColumnId = base.modelAreaUser.ColumnID;
			model.ColumnPath = base.modelAreaUser.ColumnPath;
			model.ApplyCompanyId = new Guid(base.UserId);
			model.ApplyTime = new DateTime?(DateTime.Now);
			return model;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x0000D464 File Offset: 0x0000B664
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

		// Token: 0x060000A4 RID: 164 RVA: 0x0000D5BC File Offset: 0x0000B7BC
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
													this.model_Project = this.bll_Project.GetModel(new Guid(this.HidProjectId.Value.ToString()));
													if (this.model_Project != null)
													{
														this.model_Fun = this.bll_Fun.GetModelByDictValue(Convert.ToInt32(this.model_Project.FundingSourceId), base.modelAreaUser.ColumnID);
														if (this.model_Fun != null)
														{
															zb_DeviceInfo.MoneyPlace = this.model_Fun.DictText;
															zb_DeviceInfo.IsSubmitCountry = this.model_Fun.IsSubmitCountry;
														}
														zb_DeviceInfo.Supplier = this.model_Project.Supplier;
														zb_DeviceInfo.ProjectId = new Guid(this.HidProjectId.Value.ToString());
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

		// Token: 0x060000A5 RID: 165 RVA: 0x0000E2B8 File Offset: 0x0000C4B8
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

		// Token: 0x060000A6 RID: 166 RVA: 0x0000E328 File Offset: 0x0000C528
		public string IdToPath(string columnId)
		{
			return this.bllArea.GetList("ColumnId = '" + columnId + "'").Tables[0].Rows[0]["ColumnPath"].ToString();
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x0000E37C File Offset: 0x0000C57C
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
				}
			}
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x0000E526 File Offset: 0x0000C726
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x0000E530 File Offset: 0x0000C730
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x04000164 RID: 356
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000165 RID: 357
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000166 RID: 358
		private WXZB.BLL.ZB_BrandInfo bllBrandInfo = new WXZB.BLL.ZB_BrandInfo();

		// Token: 0x04000167 RID: 359
		private WXZB.BLL.ZB_TypeInfo bllTypeInfo = new WXZB.BLL.ZB_TypeInfo();

		// Token: 0x04000168 RID: 360
		private WXZB.BLL.ZB_SiteInfo bllSiteInfo = new WXZB.BLL.ZB_SiteInfo();

		// Token: 0x04000169 RID: 361
		private WXZB.Model.ZB_SiteInfo modelSiteInfo = new WXZB.Model.ZB_SiteInfo();

		// Token: 0x0400016A RID: 362
		private WXZB.Model.ZB_Project model_Project = new WXZB.Model.ZB_Project();

		// Token: 0x0400016B RID: 363
		private WXZB.BLL.ZB_Project bll_Project = new WXZB.BLL.ZB_Project();

		// Token: 0x0400016C RID: 364
		private WXZB.BLL.ZB_Funding_Sources bll_Fun = new WXZB.BLL.ZB_Funding_Sources();

		// Token: 0x0400016D RID: 365
		private WXZB.Model.ZB_Funding_Sources model_Fun = new WXZB.Model.ZB_Funding_Sources();

		// Token: 0x0400016E RID: 366
		private WXZB.Model.ZB_DeviceInfo modelDeviceInfo = new WXZB.Model.ZB_DeviceInfo();

		// Token: 0x0400016F RID: 367
		private WXZB.BLL.ZB_DeviceInfo bllDeviceInfo = new WXZB.BLL.ZB_DeviceInfo();

		// Token: 0x04000170 RID: 368
		protected HtmlForm form1;

		// Token: 0x04000171 RID: 369
		protected HtmlGenericControl container;

		// Token: 0x04000172 RID: 370
		protected TextBox txtProjectNo;

		// Token: 0x04000173 RID: 371
		protected TextBox txtProjectName;

		// Token: 0x04000174 RID: 372
		protected TextBox txtBidDate;

		// Token: 0x04000175 RID: 373
		protected TextBox txtBidMoney;

		// Token: 0x04000176 RID: 374
		protected TextBox txtTenderManner;

		// Token: 0x04000177 RID: 375
		protected TextBox txtSupplier;

		// Token: 0x04000178 RID: 376
		protected DropDownList ddlDeliveryMethod;

		// Token: 0x04000179 RID: 377
		protected DropDownList ddlFundingSource;

		// Token: 0x0400017A RID: 378
		protected TextBox txtGovernmentNo;

		// Token: 0x0400017B RID: 379
		protected TextBox txtGuaranteeMoney;

		// Token: 0x0400017C RID: 380
		protected TextBox txtPledgePeriodBegin;

		// Token: 0x0400017D RID: 381
		protected TextBox txtPledgePeriodEnd;

		// Token: 0x0400017E RID: 382
		protected TextBox txtDownPayment;

		// Token: 0x0400017F RID: 383
		protected TextBox txtDownPaymentDay;

		// Token: 0x04000180 RID: 384
		protected TextBox txtDownPaymentDesc;

		// Token: 0x04000181 RID: 385
		protected TextBox txtStagingRatio;

		// Token: 0x04000182 RID: 386
		protected TextBox txtStagingDesc;

		// Token: 0x04000183 RID: 387
		protected Button btnsubmit;

		// Token: 0x04000184 RID: 388
		protected Button btnCLer;

		// Token: 0x04000185 RID: 389
		protected Label lblHint;

		// Token: 0x04000186 RID: 390
		protected HiddenField HidProjectId;

		// Token: 0x04000187 RID: 391
		protected HtmlGenericControl zb_list;

		// Token: 0x04000188 RID: 392
		protected GridView gvInfo;

		// Token: 0x04000189 RID: 393
		protected AspNetPager AspNetPager1;

		// Token: 0x0400018A RID: 394
		protected Panel Panel1;

		// Token: 0x0400018B RID: 395
		protected HtmlInputButton btnAdd_zb;

		// Token: 0x0400018C RID: 396
		protected FileUpload fuProfessor;

		// Token: 0x0400018D RID: 397
		protected Button btnImport;

		// Token: 0x0400018E RID: 398
		protected Label lblMessage;

		// Token: 0x0400018F RID: 399
		protected Button btnSearch;
	}
}
