using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NPOI.HSSF.UserModel;
using Wuqi.Webdiyer;
using WXZB.BLL;
using WXZB.Common;
using WXZB.Model;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace WXZB.Web.wxzb.zb
{
	// Token: 0x02000078 RID: 120
	public class ZB_ProductsList_list : AdminCommonJC
	{
		// Token: 0x060002C9 RID: 713 RVA: 0x00033CE4 File Offset: 0x00031EE4
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				if (base.RoleLevel.Contains(2.ToString()))
				{
					throw new Exception("只有县区和学校角色拥有本页面权限");
				}
				if (base.modelAreaUser.ColumnDepth > 3)
				{
					this.hidLevel.Value = "School";
				}
				this.Bind();
			}
		}

		// Token: 0x060002CA RID: 714 RVA: 0x00033D74 File Offset: 0x00031F74
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x060002CB RID: 715 RVA: 0x00033D80 File Offset: 0x00031F80
		private void Bind()
		{
			base.CheckIsHistory(false);
			string where = this.GetWhere();
			string text = "ZB_DeviceInfo a left join ZB_BrandInfo b on a.ModelId=b.Id  left join ZB_TypeInfo c on a.TypeId = c.Id  ";
			string showField = "a.*,TypeName,BrandName";
			string orderField = " a.CreateTime desc,a.DeviceCode,a.IsBfPass";
			this.AspNetPager1.PageSize = Convert.ToInt32(this.ddlPageSize.SelectedValue);
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x060002CC RID: 716 RVA: 0x00033E18 File Offset: 0x00032018
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("1=1");
			if (this.ddlStatus.Text != "")
			{
				stringBuilder.Append(" and DeviceState = '" + this.ddlStatus.Text + "'");
			}
			if (!string.IsNullOrEmpty(this.hidBrandId.Value))
			{
				stringBuilder.Append(" and b.BrandPath like '%" + this.hidBrandId.Value + "%'");
			}
			if (!string.IsNullOrEmpty(this.HiddenFieldType.Value))
			{
				stringBuilder.Append(" and c.TypePath LIKE '%" + this.HiddenFieldType.Value + "%'");
			}
			if (!string.IsNullOrEmpty(this.txtSearch.Text))
			{
				stringBuilder.AppendFormat(" and (a.DeviceName like '%{0}%' or a.DevicePrice like '%{0}%')", this.txtSearch.Text);
			}
			if (!string.IsNullOrEmpty(this.txtStartIndate.Text))
			{
				stringBuilder.AppendFormat(" and (a.WaitStorageDate >=   CONVERT(varchar(100), '{0}', 20))", this.txtStartIndate.Text);
			}
			if (!string.IsNullOrEmpty(this.txtEndIndate.Text))
			{
				stringBuilder.AppendFormat(" and (a.WaitStorageDate <= CONVERT(varchar(100), '{0}', 20 ))", this.txtEndIndate.Text);
			}
			if (!string.IsNullOrEmpty(this.ddlQRCode.SelectedValue.Trim()) && this.ddlQRCode.SelectedValue == "1")
			{
				stringBuilder.Append(" and a.QRCodeNo!=''");
			}
			else if (!string.IsNullOrEmpty(this.ddlQRCode.SelectedValue.Trim()) && this.ddlQRCode.SelectedValue == "0")
			{
				stringBuilder.Append(" and (a.QRCodeNo=''or a.QRCodeNo is null)");
			}
			stringBuilder.Append(this.GetPlace());
			return stringBuilder.ToString();
		}

		// Token: 0x060002CD RID: 717 RVA: 0x0003400F File Offset: 0x0003220F
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060002CE RID: 718 RVA: 0x00034019 File Offset: 0x00032219
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060002CF RID: 719 RVA: 0x00034024 File Offset: 0x00032224
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				if (!string.IsNullOrEmpty(this.gvInfo.DataKeys[e.Row.RowIndex][0].ToString()))
				{
					Guid id = new Guid(this.gvInfo.DataKeys[e.Row.RowIndex][0].ToString());
					this.modelDeviceInfo = this.bllDeviceInfo.GetModel(id);
					Label label = (Label)e.Row.FindControl("lblStartTime");
					Label label2 = (Label)e.Row.FindControl("lblEndTime");
					label.Text = Convert.ToDateTime(this.bllDeviceInfo.GetModel(id).EquipTime.ToString()).ToLongDateString();
					label2.Text = Convert.ToDateTime(this.bllDeviceInfo.GetModel(id).GuaranteePeriod.ToString()).ToLongDateString();
					YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
					YunEdu.BLL.Site_DictType site_DictType = new YunEdu.BLL.Site_DictType();
					DataTable dataTable = site_Dictionary.GetList("DictTypeId = 87 and DictValue ='" + this.modelDeviceInfo.DeviceState.ToString() + "'").Tables[0];
					Label label3 = (Label)e.Row.FindControl("lblState");
					if (dataTable.Rows.Count > 0 && !string.IsNullOrEmpty(dataTable.Rows[0]["DictText"].ToString()))
					{
						label3.Text = dataTable.Rows[0]["DictText"].ToString();
					}
					else
					{
						label3.Text = "状态异常";
					}
					Label label4 = (Label)e.Row.FindControl("lblPath");
					if (label4 != null)
					{
						label4.Text = this.bllArea.GetModel(this.modelDeviceInfo.ColumnId.Value).AreaName;
					}
					Label label5 = (Label)e.Row.FindControl("lblSite");
					if (this.modelDeviceInfo.SiteId > 0 && label5 != null)
					{
						int value = this.modelDeviceInfo.SiteId.Value;
						this.modelSiteInfo = this.bllSiteInfo.GetModel(value);
						if (this.modelSiteInfo == null)
						{
							label5.Text = "";
						}
						else
						{
							string siteName = this.modelSiteInfo.SiteName;
							if (this.modelSiteInfo.ParentID.Value != 0)
							{
								string siteName2 = this.bllSiteInfo.GetModel(this.modelSiteInfo.ParentID.Value).SiteName;
								label5.Text = siteName2 + " " + siteName;
							}
							else
							{
								label5.Text = siteName;
							}
						}
					}
					Label label6 = (Label)e.Row.FindControl("lblOwner");
					if (this.modelDeviceInfo != null && label6 != null)
					{
						this.model_Membership = this.bll_Membership.GetModel(this.modelDeviceInfo.Owner);
						if (this.model_Membership != null)
						{
							label6.Text = this.model_Membership.CName;
						}
					}
					Label label7 = (Label)e.Row.FindControl("lblAssignDate");
					if (this.modelDeviceInfo != null && label7 != null)
					{
						label7.Text = string.Format("{0:D}", this.modelDeviceInfo.AssignDate);
					}
					HyperLink hyperLink = (HyperLink)e.Row.FindControl("btnBaoFei");
					if (hyperLink != null)
					{
						if (this.modelDeviceInfo.DeviceState == 5)
						{
							if (this.modelDeviceInfo.IsBfPass == null)
							{
								hyperLink.Text = "等待响应";
								hyperLink.Attributes.Add("style", "color:blue");
							}
							else if (this.modelDeviceInfo.IsBfPass == false)
							{
								hyperLink.Text = "报废失败";
								hyperLink.Attributes.Add("style", "color:red");
								hyperLink.Attributes.Add("javascript", "");
								hyperLink.Attributes.Add("onclick", "javascript:showBaoFei('" + id.ToString() + "','true')");
							}
						}
						else if (this.modelDeviceInfo.DeviceState == 4)
						{
							hyperLink.Text = "恢复使用";
							hyperLink.Attributes.Add("style", "color:green");
						}
						if (this.modelDeviceInfo.DeviceState == 3 || this.modelDeviceInfo.DeviceState == 2 || this.modelDeviceInfo.DeviceState == 1)
						{
							hyperLink.Text = "不可报废";
							hyperLink.Attributes.Add("style", "color:#A9A");
							hyperLink.Attributes.Add("onclick", "");
						}
					}
					HyperLink hyperLink2 = (HyperLink)e.Row.FindControl("btnBindQR");
					LinkButton linkButton = (LinkButton)e.Row.FindControl("btnRelieveQR");
					linkButton.CommandArgument = e.Row.RowIndex.ToString();
					if (this.modelDeviceInfo != null)
					{
						if (!string.IsNullOrEmpty(this.modelDeviceInfo.QRCodeNo))
						{
							linkButton.Visible = true;
						}
						else if (hyperLink2 != null)
						{
							hyperLink2.Visible = true;
						}
					}
					LinkButton linkButton2 = (LinkButton)e.Row.FindControl("btnDelete");
					if (linkButton2 != null)
					{
						linkButton2.CommandArgument = e.Row.RowIndex.ToString();
						linkButton2.Attributes.Add("onclick", "return confirm('该操作不可恢复！是否删除?');");
					}
				}
			}
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x00034778 File Offset: 0x00032978
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "btnDelete")
			{
				int index = Convert.ToInt32(e.CommandArgument);
				string g = this.gvInfo.DataKeys[index][0].ToString();
				if (this.bllDeviceInfo.DeleteAll(new Guid(g)))
				{
					this.Bind();
				}
				else
				{
					MessageBox.Show(this, "删除出错!");
				}
			}
			if (e.CommandName == "btnRelieve")
			{
				Guid id = new Guid(this.gvInfo.DataKeys[int.Parse(e.CommandArgument.ToString())].Value.ToString());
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

		// Token: 0x060002D1 RID: 721 RVA: 0x00034910 File Offset: 0x00032B10
		protected void ddlPageSize_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.hidPinpaiTxt.Value = this.citySel.Value;
			this.hidLeiXinTxt.Value = this.citySelType.Value;
			this.Bind();
			this.citySel.Value = this.hidPinpaiTxt.Value;
			this.citySelType.Value = this.hidLeiXinTxt.Value;
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x00034984 File Offset: 0x00032B84
		protected void btnExport_Click(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			DataTable dataTable = this.bllDeviceInfo.GetExportExcelData(this.GetWhere()).Tables[0];
			HSSFWorkbook hssfworkbook = new HSSFWorkbook();
			HSSFSheet hssfsheet = (HSSFSheet)hssfworkbook.CreateSheet("Sheet1");
			HSSFRow hssfrow = (HSSFRow)hssfsheet.CreateRow(0);
			foreach (object obj in dataTable.Columns)
			{
				DataColumn dataColumn = (DataColumn)obj;
				hssfrow.CreateCell(dataColumn.Ordinal).SetCellValue(dataColumn.ColumnName);
			}
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
				hssfrow = (HSSFRow)hssfsheet.CreateRow(i + 1);
				for (int j = 0; j < dataTable.Columns.Count; j++)
				{
					if (dataTable.Columns[j].ColumnName == "设备状态")
					{
						hssfrow.CreateCell(j).SetCellValue(EnumDescription.GetDescription((CommonEnum.DeviceState)Enum.Parse(typeof(CommonEnum.DeviceState), dataTable.Rows[i][j].ToString())));
					}
					else if (!(dataTable.Columns[j].ColumnName == ""))
					{
						hssfrow.CreateCell(j).SetCellValue(dataTable.Rows[i][j].ToString());
					}
				}
			}
			using (MemoryStream memoryStream = new MemoryStream())
			{
				hssfworkbook.Write(memoryStream);
				base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("设备信息-" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls", Encoding.UTF8));
				base.Response.BinaryWrite(memoryStream.GetBuffer());
				base.Response.Flush();
				base.Response.End();
			}
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x00034C18 File Offset: 0x00032E18
		public static void GridViewToExcel(Control ctrl, string FileType, string FileName)
		{
			HttpContext.Current.Response.Charset = "GB2312";
			HttpContext.Current.Response.ContentEncoding = Encoding.UTF8;
			HttpContext.Current.Response.AppendHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode(FileName, Encoding.UTF8).ToString());
			HttpContext.Current.Response.ContentType = FileType;
			ctrl.Page.EnableViewState = false;
			StringWriter stringWriter = new StringWriter();
			HtmlTextWriter writer = new HtmlTextWriter(stringWriter);
			ctrl.RenderControl(writer);
			HttpContext.Current.Response.Write(stringWriter.ToString());
			HttpContext.Current.Response.End();
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x00034CD8 File Offset: 0x00032ED8
		public override void VerifyRenderingInServerForm(Control control)
		{
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x00034CDC File Offset: 0x00032EDC
		protected void btnImport_Click(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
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
				stringBuilder.Append("<li>" + ex.ToString() + ex.StackTrace + "</li>");
			}
			this.lblMessage.Text = stringBuilder.ToString();
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x00034E3C File Offset: 0x0003303C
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

		// Token: 0x060002D7 RID: 727 RVA: 0x00034F68 File Offset: 0x00033168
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
					string text2 = dt.Rows[i]["设备名称"].ToString();
					if (string.IsNullOrEmpty(text2))
					{
						stringBuilder.Append("<li>excel:第" + num2 + "行,设备名称：不能为空！</li>");
					}
					else
					{
						dataTable.DefaultView.RowFilter = "DictText='" + dt.Rows[i]["设备状态"] + "'";
						DateTime value;
						if (dataTable.DefaultView.Count == 0)
						{
							stringBuilder.Append(string.Concat(new object[]
							{
								"<li>第",
								num2,
								"行,设备：",
								text2,
								",设备状态：数据存在问题！</li>"
							}));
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
										DataTable dataTable5 = this.bllBrandInfo.GetList(1, string.Concat(new object[]
										{
											"ParentID=",
											dataTable2.DefaultView.ToTable().Rows[0]["Id"],
											" AND BrandName='",
											dt.Rows[i]["品牌型号"],
											"'"
										}), "ID").Tables[0];
										if (dataTable5.Rows.Count == 0)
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
												DataTable dataTable6 = this.bllTypeInfo.GetList(1, string.Concat(new object[]
												{
													"ParentID=",
													dataTable4.DefaultView.ToTable().Rows[0]["Id"],
													" AND TypeName='",
													dt.Rows[i]["设备子类型"],
													"'"
												}), "ID").Tables[0];
												if (dataTable6.Rows.Count == 0)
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
													zb_DeviceInfo.ColumnId = new int?(base.modelAreaUser.ColumnID);
													zb_DeviceInfo.ColumnPath = base.modelAreaUser.ColumnPath;
													zb_DeviceInfo.DeviceName = text2;
													zb_DeviceInfo.ModelId = new int?(int.Parse(dataTable5.Rows[0]["Id"].ToString()));
													zb_DeviceInfo.TypeId = new int?(int.Parse(dataTable6.Rows[0]["Id"].ToString()));
													zb_DeviceInfo.EquipTime = new DateTime?(value);
													zb_DeviceInfo.GuaranteeMonth = new int?(num3);
													zb_DeviceInfo.GuaranteePeriod = new DateTime?(value.AddMonths(num3));
													zb_DeviceInfo.DeviceState = new int?(int.Parse(dataTable.DefaultView.ToTable().Rows[0]["DictValue"].ToString()));
													zb_DeviceInfo.MaintenanceNum = new int?(0);
													zb_DeviceInfo.MoneyPlace = dt.Rows[i]["资金来源"].ToString();
													zb_DeviceInfo.DevicePrice = new decimal?(value2);
													zb_DeviceInfo.CreateUser = new Guid(base.UserId);
													zb_DeviceInfo.CreateTime = new DateTime?(DateTime.Now);
													string wlstatus = 0.ToString();
													if (base.RoleLevel.Contains(4.ToString()))
													{
														wlstatus = 3.ToString();
													}
													else if (base.RoleLevel.Contains(3.ToString()))
													{
														wlstatus = 1.ToString();
													}
													zb_DeviceInfo.WLStatus = wlstatus;
													dataTable3.DefaultView.RowFilter = "SiteName='" + dt.Rows[i]["所属楼栋"] + "'";
													DataTable dataTable7;
													if (dataTable3.DefaultView.Count > 0 && !string.IsNullOrEmpty(dt.Rows[i]["所属单元"].ToString()) && (dataTable7 = this.bllSiteInfo.GetList(1, string.Concat(new object[]
													{
														"ParentID=",
														dataTable3.DefaultView.ToTable().Rows[0]["Id"],
														" AND SiteName='",
														dt.Rows[i]["所属单元"],
														"'"
													}), "ID").Tables[0]).Rows.Count > 0)
													{
														zb_DeviceInfo.SiteId = new int?(int.Parse(dataTable7.Rows[0]["Id"].ToString()));
														zb_DeviceInfo.SitePath = dataTable7.Rows[0]["SitePath"].ToString();
													}
													DataTable dataTable8 = this.bllDeviceInfo.GetList(1, "TypeId=" + zb_DeviceInfo.TypeId, "DeviceCode desc").Tables[0];
													if (dataTable8.Rows.Count > 0)
													{
														zb_DeviceInfo.DeviceCode = (long.Parse(dataTable8.Rows[0]["DeviceCode"].ToString()) + 1L).ToString();
													}
													else
													{
														zb_DeviceInfo.DeviceCode = zb_DeviceInfo.TypeId + "00001";
														while (this.bllDeviceInfo.GetRecordCount("DeviceCode='" + zb_DeviceInfo.DeviceCode + "'") > 0)
														{
															zb_DeviceInfo.DeviceCode = (long.Parse(dataTable8.Rows[0]["DeviceCode"].ToString()) + 1L).ToString();
														}
													}
													zb_DeviceInfo.EquipNo = DateTime.Now.ToString("yyyyMMdd") + this.bllDeviceInfo.GetRecordCount("CONVERT(DATE,CreateTime)='" + DateTime.Now.ToString("yyyyMMdd") + "'").ToString("00000");
													while (this.bllDeviceInfo.GetRecordCount("EquipNo='" + zb_DeviceInfo.EquipNo + "'") > 0)
													{
														zb_DeviceInfo.EquipNo = DateTime.Now.ToString("yyyyMMdd") + long.Parse(zb_DeviceInfo.EquipNo.Substring(8, 5) + 1).ToString("00000");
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
			catch (Exception ex)
			{
				stringBuilder.Append(ex.Message + ex.StackTrace);
			}
			stringBuilder.Append("<li>导入设备成功" + num + "条</li>");
			return stringBuilder.ToString();
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x00035BA4 File Offset: 0x00033DA4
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

		// Token: 0x060002D9 RID: 729 RVA: 0x00035C14 File Offset: 0x00033E14
		private string GetPlace()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(this.Area_Basic1.CurrentColumnId.ToString()))
			{
				stringBuilder.AppendFormat("AND a.ColumnId='{0}'", this.Area_Basic1.CurrentColumnId.ToString());
			}
			else
			{
				stringBuilder.AppendFormat("AND a.ColumnId='{0}'", base.modelAreaUser.ColumnID);
			}
			if (base.modelAreaUser.ColumnDepth > 3)
			{
				stringBuilder.AppendFormat(" AND a.WLStatus='{0}'", 3);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060002DA RID: 730 RVA: 0x00035CC4 File Offset: 0x00033EC4
		public string IdToPath(string columnId)
		{
			return this.bllBM.GetList("ColumnId = '" + columnId + "'").Tables[0].Rows[0]["ColumnPath"].ToString();
		}

		// Token: 0x04000676 RID: 1654
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000677 RID: 1655
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000678 RID: 1656
		private WXZB.Model.ZB_DeviceInfo modelDeviceInfo = new WXZB.Model.ZB_DeviceInfo();

		// Token: 0x04000679 RID: 1657
		private WXZB.BLL.ZB_DeviceInfo bllDeviceInfo = new WXZB.BLL.ZB_DeviceInfo();

		// Token: 0x0400067A RID: 1658
		private WXZB.BLL.ZB_BrandInfo bllBrandInfo = new WXZB.BLL.ZB_BrandInfo();

		// Token: 0x0400067B RID: 1659
		private WXZB.BLL.ZB_TypeInfo bllTypeInfo = new WXZB.BLL.ZB_TypeInfo();

		// Token: 0x0400067C RID: 1660
		private WXZB.BLL.ZB_SiteInfo bllSiteInfo = new WXZB.BLL.ZB_SiteInfo();

		// Token: 0x0400067D RID: 1661
		private WXZB.Model.ZB_SiteInfo modelSiteInfo = new WXZB.Model.ZB_SiteInfo();

		// Token: 0x0400067E RID: 1662
		private YunEdu.Model.BM_Areas modelBM = new YunEdu.Model.BM_Areas();

		// Token: 0x0400067F RID: 1663
		private YunEdu.BLL.BM_Areas bllBM = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000680 RID: 1664
		private YunEdu.Model.aspnet_Membership model_Membership = new YunEdu.Model.aspnet_Membership();

		// Token: 0x04000681 RID: 1665
		private YunEdu.BLL.aspnet_Membership bll_Membership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04000682 RID: 1666
		protected HtmlForm form1;

		// Token: 0x04000683 RID: 1667
		protected HtmlGenericControl container;

		// Token: 0x04000684 RID: 1668
		protected Panel pnlButtons;

		// Token: 0x04000685 RID: 1669
		protected Button btnOpen;

		// Token: 0x04000686 RID: 1670
		protected HtmlInputButton btnAdd;

		// Token: 0x04000687 RID: 1671
		protected FileUpload fuProfessor;

		// Token: 0x04000688 RID: 1672
		protected Button btnImport;

		// Token: 0x04000689 RID: 1673
		protected Button btnExport;

		// Token: 0x0400068A RID: 1674
		protected Label lblNoBind;

		// Token: 0x0400068B RID: 1675
		protected Button btnBindQRCode;

		// Token: 0x0400068C RID: 1676
		protected Label lblMessage;

		// Token: 0x0400068D RID: 1677
		protected Panel PnlAdminTop;

		// Token: 0x0400068E RID: 1678
		protected Label Label3;

		// Token: 0x0400068F RID: 1679
		protected DropDownList ddlPageSize;

		// Token: 0x04000690 RID: 1680
		protected Area_Basic Area_Basic1;

		// Token: 0x04000691 RID: 1681
		protected Label Label5;

		// Token: 0x04000692 RID: 1682
		protected HiddenField hidPinpaiTxt;

		// Token: 0x04000693 RID: 1683
		protected HtmlInputText citySel;

		// Token: 0x04000694 RID: 1684
		protected Label LabelType;

		// Token: 0x04000695 RID: 1685
		protected HiddenField hidLeiXinTxt;

		// Token: 0x04000696 RID: 1686
		protected HtmlInputText citySelType;

		// Token: 0x04000697 RID: 1687
		protected Label Label1;

		// Token: 0x04000698 RID: 1688
		protected TextBox txtStartIndate;

		// Token: 0x04000699 RID: 1689
		protected Label Label2;

		// Token: 0x0400069A RID: 1690
		protected TextBox txtEndIndate;

		// Token: 0x0400069B RID: 1691
		protected Label Label4;

		// Token: 0x0400069C RID: 1692
		protected DropDownList ddlStatus;

		// Token: 0x0400069D RID: 1693
		protected Label Label6;

		// Token: 0x0400069E RID: 1694
		protected DropDownList ddlQRCode;

		// Token: 0x0400069F RID: 1695
		protected Label Label7;

		// Token: 0x040006A0 RID: 1696
		protected TextBox txtSearch;

		// Token: 0x040006A1 RID: 1697
		protected Button btnSearch;

		// Token: 0x040006A2 RID: 1698
		protected GridView gvInfo;

		// Token: 0x040006A3 RID: 1699
		protected AspNetPager AspNetPager1;

		// Token: 0x040006A4 RID: 1700
		protected HiddenField hidBrandId;

		// Token: 0x040006A5 RID: 1701
		protected HiddenField HiddenFieldType;

		// Token: 0x040006A6 RID: 1702
		protected HiddenField hidLevel;
	}
}
