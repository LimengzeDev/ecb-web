using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Model;
using Newtonsoft.Json;

namespace ECB.API.Web.api.ecb
{
	// Token: 0x02000083 RID: 131
	public class WPSL
	{
		// Token: 0x06000506 RID: 1286 RVA: 0x0007A45C File Offset: 0x0007865C
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			switch (text2)
			{
			case "getGoodTypes":
				this.getGoodTypes(context);
				break;
			case "getGoodBrands":
				this.getGoodBrands(context);
				break;
			case "getGoods":
				this.getGoods(context);
				break;
			case "getApply":
				this.getApply(context);
				break;
			case "getPurchase":
				this.getPurchase(context);
				break;
			case "submitApply":
				this.submitApply(context);
				break;
			case "getApplyShow":
				this.getApplyShow(context);
				break;
			case "getPurchaseShow":
				this.getPurchaseShow(context);
				break;
			}
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x0007A588 File Offset: 0x00078788
		private void getGoodTypes(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			int columnID;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out columnID))
			{
				ECB.API.Model.BM_Areas model = new ECB.API.BLL.BM_Areas().GetModel(columnID);
				if (model != null)
				{
					DataTable dataTable = this.bll_goods_type.GetList(0, "ColumnId=" + model.ColumnID, "SortId").Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						actionResult.data = dataTable;
						actionResult.code = true;
					}
					else
					{
						actionResult.code = false;
					}
				}
				else
				{
					actionResult.code = false;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x0007A674 File Offset: 0x00078874
		private void getGoodBrands(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			int columnID;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out columnID))
			{
				ECB.API.Model.BM_Areas model = new ECB.API.BLL.BM_Areas().GetModel(columnID);
				if (model != null)
				{
					DataTable dataTable = this.bll_goods_brand.GetList(0, "ColumnId=" + model.ColumnID, "SortId").Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						actionResult.data = dataTable;
						actionResult.code = true;
					}
					else
					{
						actionResult.code = false;
					}
				}
				else
				{
					actionResult.code = false;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x0007A760 File Offset: 0x00078960
		private void getGoods(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			ECB.API.BLL.wpsl_goods_type wpsl_goods_type = new ECB.API.BLL.wpsl_goods_type();
			ECB.API.BLL.wpsl_goods_brand wpsl_goods_brand = new ECB.API.BLL.wpsl_goods_brand();
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int.TryParse(context.Request.QueryString["typeId"], out num);
			int.TryParse(context.Request.QueryString["brandId"], out num2);
			int.TryParse(context.Request.QueryString["pageSize"], out num3);
			int num4;
			int.TryParse(context.Request.QueryString["currentPageIndex"], out num4);
			num3 = ((num3 > 0) ? num3 : 10);
			num4 = ((num4 > 0) ? num4 : 1);
			string text = DataSecurity.FilteSQLStrAll(context.Request.QueryString["keyword"]);
			string text2 = context.Request.QueryString["id"];
			int columnID;
			if (!string.IsNullOrEmpty(text2) && int.TryParse(text2, out columnID))
			{
				ECB.API.Model.BM_Areas model = new ECB.API.BLL.BM_Areas().GetModel(columnID);
				if (model != null)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("a.ColumnId=" + model.ColumnID);
					if (num > 0)
					{
						ECB.API.Model.wpsl_goods_type model2 = wpsl_goods_type.GetModel(num);
						stringBuilder.Append(" and charindex('|" + model2.TypePath + "|','|'+b.TypePath+'|')>0");
					}
					if (num2 > 0)
					{
						ECB.API.Model.wpsl_goods_brand model3 = wpsl_goods_brand.GetModel(num2);
						stringBuilder.Append(" and charindex('|" + model3.BrandPath + "|','|'+c.BrandPath+'|')>0");
					}
					if (!string.IsNullOrEmpty(text))
					{
						stringBuilder.Append(string.Concat(new string[]
						{
							" and (a.Name like '%",
							text,
							"%' or a.SerialNo='",
							text,
							"')"
						}));
					}
					string text3 = "dbo.wpsl_goods a LEFT JOIN dbo.wpsl_goods_type b ON a.TypeId=b.Id and a.ColumnId=b.ColumnId LEFT JOIN dbo.wpsl_goods_brand c ON a.BrandId=c.Id and a.ColumnId=c.ColumnId";
					string showField = "a.SerialNo,a.Name,isnull(b.TypeName,'') TypeName,isnull(c.BrandName,'') BrandName,a.Unit";
					string orderField = "a.SerialNo";
					int count = GetRecordByPageOrder.GetCount(text3, stringBuilder.ToString(), null);
					DataSet list = GetRecordByPageOrder.GetList(text3, num3, num4, showField, stringBuilder.ToString(), orderField, null);
					if (list.Tables[0].Rows.Count > 0)
					{
						actionResult.code = true;
						int pageCount = (int)Math.Ceiling((double)count / (double)num3);
						actionResult.data = list.Tables[0];
						actionResult.pageCount = pageCount;
					}
					else
					{
						actionResult.code = false;
					}
				}
				else
				{
					actionResult.code = false;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x0007AA30 File Offset: 0x00078C30
		private void getApply(HttpContext context)
		{
			int num = 10;
			int value = 1;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			string text2 = context.Request.QueryString["pageSize"];
			string text3 = context.Request.QueryString["currentPageIndex"];
			if (!string.IsNullOrEmpty(text2) && text2 != "0")
			{
				int.TryParse(text2, out num);
			}
			if (!string.IsNullOrEmpty(text3) && text3 != "0")
			{
				int.TryParse(text3, out value);
			}
			Guid userId;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out userId))
			{
				this.model_Membership = this.bll_Membership.GetModel(userId);
				if (this.model_Membership != null)
				{
					int num2 = this.bllInterface.GetRecordCount("dbo.wpsl_apply a LEFT JOIN dbo.wpsl_flow_detail b ON a.FlowId=b.FlowId AND a.FlowCode=b.FlowCode LEFT JOIN dbo.UserInfos d ON a.Applier=d.UserID LEFT JOIN  dbo.wpsl_apply_goods e ON a.ApplyNo=e.ApplyNo LEFT JOIN wpsl_goods f ON e.SerialNo=f.SerialNo", "a.Applier='" + this.model_Membership.UserId + "'");
					num2 = (int)Math.Ceiling((double)num2 / (double)num);
					DataTable dataTable = this.bllInterface.GetListByPage("a.ApplyNo,Title,a.ApplyTime,d.CName TName,StatusCode, '' Status, a.FlowId,a.FlowCode,b.FlowName,'' CheckName", "dbo.wpsl_apply a LEFT JOIN dbo.wpsl_flow_detail b ON a.FlowId=b.FlowId AND a.FlowCode=b.FlowCode LEFT JOIN dbo.aspnet_Membership d ON a.Applier=d.UserId ", "a.Applier='" + this.model_Membership.UserId + "'", " a.ApplyNo DESC", Convert.ToInt32(Convert.ToInt32(value) - 1) * num + 1, Convert.ToInt32(Convert.ToInt32(value)) * num).Tables[0];
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text4 = "";
						DataTable dataTable2 = this.bllInterface.GetList("TName", "dbo.wpsl_flow_checker a LEFT JOIN dbo.UserInfos b ON a.CheckUserId=b.UserID", string.Concat(new object[]
						{
							"FlowId='",
							dataRow["FlowId"],
							"' AND FlowCode='",
							dataRow["FlowCode"],
							"'"
						}), "TName").Tables[0];
						foreach (object obj2 in dataTable2.Rows)
						{
							DataRow dataRow2 = (DataRow)obj2;
							text4 = text4 + dataRow2["TName"].ToString() + "，";
						}
						if (text4 != "")
						{
							text4 = text4.Substring(0, text4.Length - 1);
							dataRow["CheckName"] = text4;
						}
						dataRow["Status"] = CommonEnums.GetStatusCode(dataRow["StatusCode"].ToString());
					}
					actionResult.data = dataTable;
					actionResult.pageCount = num2;
					if (dataTable != null && dataTable.Rows.Count > 0)
					{
						actionResult.code = true;
					}
					else
					{
						actionResult.code = false;
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x0007ADF8 File Offset: 0x00078FF8
		private void getPurchase(HttpContext context)
		{
			int num = 10;
			int value = 1;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			string text2 = context.Request.QueryString["pageSize"];
			string text3 = context.Request.QueryString["currentPageIndex"];
			if (!string.IsNullOrEmpty(text2) && text2 != "0")
			{
				int.TryParse(text2, out num);
			}
			if (!string.IsNullOrEmpty(text3) && text3 != "0")
			{
				int.TryParse(text3, out value);
			}
			Guid userId;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out userId))
			{
				this.model_Membership = this.bll_Membership.GetModel(userId);
				if (this.model_Membership != null)
				{
					int num2 = this.bllInterface.GetRecordCount("dbo.wpsl_purchase a LEFT JOIN dbo.wpsl_flow_detail b ON a.FlowId=b.FlowId AND a.FlowCode=b.FlowCode LEFT JOIN dbo.aspnet_Membership d ON a.Creator=d.UserId LEFT JOIN wpsl_purchase_detail e ON a.PurchaseNo=e.PurchaseNo LEFT JOIN wpsl_goods f ON e.SerialNo=f.SerialNo", "a.Creator='" + this.model_Membership.UserId + "'");
					num2 = (int)Math.Ceiling((double)num2 / (double)num);
					DataTable dataTable = this.bllInterface.GetListByPage("a.PurchaseNo,Title,a.CreateTime,d.CName,StatusCode, '' Status, a.FlowId,a.FlowCode,b.FlowName,'' CheckName ", "dbo.wpsl_purchase a LEFT JOIN dbo.wpsl_flow_detail b ON a.FlowId=b.FlowId AND a.FlowCode=b.FlowCode LEFT JOIN dbo.aspnet_Membership d ON a.Creator=d.UserId ", "a.Creator='" + this.model_Membership.UserId + "'", " a.CreateTime DESC", Convert.ToInt32(Convert.ToInt32(value) - 1) * num + 1, Convert.ToInt32(Convert.ToInt32(value)) * num).Tables[0];
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text4 = "";
						DataTable dataTable2 = this.bllInterface.GetList("TName", "dbo.wpsl_flow_checker a LEFT JOIN dbo.UserInfos b ON a.CheckUserId=b.UserID", string.Concat(new object[]
						{
							"FlowId='",
							dataRow["FlowId"],
							"' AND FlowCode='",
							dataRow["FlowCode"],
							"'"
						}), "TName").Tables[0];
						foreach (object obj2 in dataTable2.Rows)
						{
							DataRow dataRow2 = (DataRow)obj2;
							text4 = text4 + dataRow2["TName"].ToString() + "，";
						}
						if (text4 != "")
						{
							text4 = text4.Substring(0, text4.Length - 1);
							dataRow["CheckName"] = text4;
						}
						dataRow["Status"] = CommonEnums.GetPurchaseStatus(dataRow["StatusCode"].ToString());
					}
					actionResult.data = dataTable;
					actionResult.pageCount = num2;
					if (dataTable != null && dataTable.Rows.Count > 0)
					{
						actionResult.code = true;
					}
					else
					{
						actionResult.code = false;
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x0007B1C0 File Offset: 0x000793C0
		public void submitApply(HttpContext context)
		{
			bool flag = false;
			ActionResult actionResult = new ActionResult();
			ECB.API.Model.JC_Department jc_Department = new ECB.API.Model.JC_Department();
			ECB.API.BLL.JC_Department jc_Department2 = new ECB.API.BLL.JC_Department();
			List<Goods> list = new List<Goods>();
			string text = context.Request.Form["applyUser"];
			string title = StringHelper.ToText(context.Request.Form["title"]);
			string reason = StringHelper.ToText(context.Request.Form["reason"]);
			string value = context.Request.Form["goodsList"];
			string s = context.Request.Form["deptId"];
			jc_Department = jc_Department2.GetModel(int.Parse(s));
			if (!string.IsNullOrEmpty(value))
			{
				list = JsonConvert.DeserializeObject<List<Goods>>(value);
			}
			Guid userId;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out userId))
			{
				this.model_Membership = this.bll_Membership.GetModel(userId);
				if (this.model_Membership != null)
				{
					this.model_flow_detail = this.bll_flow_detail.GetFlow(this.model_Membership.ColumnID, 1.ToString());
					if (this.model_flow_detail != null)
					{
						this.model_apply.ColumnId = new int?(this.model_Membership.ColumnID);
						this.model_apply.ColumnPath = this.model_Membership.ColumnPath;
						this.model_apply.ApplyTime = new DateTime?(DateTime.Now);
						this.model_apply.Applier = this.model_Membership.UserId;
						this.model_apply.FlowId = this.model_flow_detail.FlowId;
						this.model_apply.FlowCode = this.model_flow_detail.FlowCode;
						this.model_apply.IsPrint = false;
						this.model_apply.Reason = reason;
						this.model_apply.DeptId = new int?(jc_Department.ID);
						this.model_apply.DeptPath = jc_Department.DeptPath;
						this.model_apply.Title = title;
						this.model_apply.StatusCode = 1.ToString();
						this.model_apply.IsPrint = false;
						if (list.Count > 0)
						{
							foreach (Goods goods in list)
							{
								this.model_apply_goods = new ECB.API.Model.wpsl_apply_goods();
								this.model_apply_goods.ColumnId = this.model_apply.ColumnId;
								this.model_apply_goods.ColumnPath = this.model_apply.ColumnPath;
								this.model_apply_goods.SerialNo = goods.SerialNo;
								this.model_apply_goods.Num = new int?(goods.GoodNum);
								this.model_apply.GoodsList.Add(this.model_apply_goods);
							}
						}
						flag = this.bll_apply.Add(this.model_apply);
						this.model_apply_record.ColumnId = this.model_apply.ColumnId.Value;
						this.model_apply_record.ColumnPath = this.model_apply.ColumnPath;
						this.model_apply_record.ApplyNo = this.model_apply.ApplyNo;
						this.model_apply_record.Modifier = this.model_apply.Applier;
						this.model_apply_record.ModifTime = new DateTime?(DateTime.Now);
						this.model_apply_record.FlowCode = "";
						this.model_apply_record.FlowId = Guid.Empty;
						this.model_apply_record.StatusCode = 1.ToString();
						this.bll_goods_record.Add(this.model_apply_record);
					}
					else
					{
						actionResult.msg = "申领失败，未设置申领审核流程！";
					}
				}
			}
			if (flag)
			{
				actionResult.code = true;
				actionResult.msg = "添加成功！";
			}
			else
			{
				actionResult.code = false;
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x0007B618 File Offset: 0x00079818
		public void getApplyShow(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			Apply apply = new Apply();
			string text = context.Request.QueryString["id"];
			if (!string.IsNullOrEmpty(text))
			{
				this.model_apply = this.bll_apply.GetModel(text);
				if (this.model_apply != null)
				{
					apply.title = this.model_apply.Title;
					stringBuilder.Append("<table class='basic'>");
					stringBuilder.Append("<tbody>");
					stringBuilder.Append(string.Concat(new string[]
					{
						"<tr><td>姓名</td><td><span>",
						new ECB.API.BLL.aspnet_Users().GetCName(this.model_apply.Applier),
						"</span></td><td>申购单编号</td><td><span>",
						this.model_apply.ApplyNo,
						"</span></td> </tr>"
					}));
					ECB.API.Model.JC_Department model = new ECB.API.BLL.JC_Department().GetModel(Convert.ToInt32(this.model_apply.DeptId));
					stringBuilder.Append("<tr> <td>部门</td> <td colspan='3' class=''><span>");
					if (model != null)
					{
						stringBuilder.Append(model.DeptName);
					}
					stringBuilder.Append("</span> </td> </tr> ");
					stringBuilder.Append("<tr> <td>申领原由</td> <td colspan='3' class=''><span style='display: block; white-space: normal; word-break: break-all;'>" + this.model_apply.Reason + "</span>  </td> </tr>");
					stringBuilder.Append("</tbody> </table>");
					apply.basic = stringBuilder.ToString();
					stringBuilder.Clear();
					stringBuilder.Append("<table class='detailed'>");
					stringBuilder.Append("<tbody> <tr><th scope='col'>序号</th><th scope='col'>申领物品名称</th><th scope='col'>单位</th><th scope='col'>数量</th></tr>");
					DataTable dataTable = this.bll_apply_goods.GetListbyapplyNo(text).Tables[0];
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						stringBuilder.Append("<tr style='text-align: center;'>");
						stringBuilder.Append("<td>" + dataRow["No"].ToString() + "</td>");
						stringBuilder.Append("\t<td style='text-align: left;'><span class='name'>");
						this.model_apply_goods = this.bll_apply_goods.GetModel(new Guid(dataRow["Id"].ToString()));
						if (this.model_apply_goods != null)
						{
							this.model_goods = this.bll_goods.GetModel(this.model_apply_goods.SerialNo);
							if (this.model_goods != null)
							{
								if (this.model_goods.Name.Length < 50)
								{
									stringBuilder.Append(this.model_goods.Name.Replace(" ", ""));
								}
								else
								{
									stringBuilder.Append(this.model_goods.Name.Replace(" ", "").Substring(0, 50));
								}
							}
						}
						stringBuilder.Append("</span></td>");
						stringBuilder.Append("<td style='text-align: left;'>" + dataRow["Unit"] + "</td>");
						stringBuilder.Append("<td>" + dataRow["Num"] + "</td>");
						stringBuilder.Append("</tr>");
					}
					stringBuilder.Append("</tbody></table>");
					apply.detailed = stringBuilder.ToString();
					stringBuilder.Clear();
					stringBuilder.Append("<table class='output'>");
					stringBuilder.Append("<tbody> <tr><th scope='col'>序号</th><th scope='col'>申领物品名称</th><th scope='col'>单位</th><th scope='col'>数量</th></tr>");
					ECB.API.Model.wpsl_delivery modelbyDeliveryNo = new ECB.API.BLL.wpsl_delivery().GetModelbyDeliveryNo(text);
					if (modelbyDeliveryNo != null)
					{
						DataTable dataTable2 = this.bll_delivery_detail.GetListbyDeliveryNo(modelbyDeliveryNo.DeliveryNo).Tables[0];
						foreach (object obj2 in dataTable2.Rows)
						{
							DataRow dataRow = (DataRow)obj2;
							stringBuilder.Append("<tr style='text-align: center;'>");
							stringBuilder.Append("<td>" + dataRow["No"].ToString() + "</td>");
							stringBuilder.Append("\t<td style='text-align: left;'><span class='name'>");
							if (this.model_goods.Name.Length < 50)
							{
								stringBuilder.Append(dataRow["Name"].ToString());
							}
							else
							{
								stringBuilder.Append(dataRow["Name"].ToString().Substring(0, 50));
							}
							stringBuilder.Append("</span></td>");
							stringBuilder.Append("<td style='text-align: left;'>" + dataRow["Unit"] + "</td>");
							stringBuilder.Append("<td>" + dataRow["Num"] + "</td>");
							stringBuilder.Append("</tr>");
						}
					}
					stringBuilder.Append("</tbody></table>");
					apply.output = stringBuilder.ToString();
					stringBuilder.Clear();
					stringBuilder.Append("<table class='flow'>");
					stringBuilder.Append("<tbody> <tr><th scope='col'>流程节点</th><th scope='col'>操作人</th><th scope='col'>状态</th><th scope='col'>意见</th><th scope='col'>时间</th></tr>");
					DataTable dataTable3 = this.bll_goods_record.GetRecordinfo(text).Tables[0];
					int num = 0;
					foreach (object obj3 in dataTable3.Rows)
					{
						DataRow dataRow = (DataRow)obj3;
						this.model_apply_record = this.bll_goods_record.GetModel(new Guid(dataRow["Id"].ToString()));
						if (this.model_apply_record != null)
						{
							stringBuilder.Append("<tr align='center'>");
							string str = "";
							string str2 = "";
							string str3 = "";
							this.model_Membership = this.bll_Membership.GetModel(this.model_apply_record.Modifier);
							if (this.model_Membership != null)
							{
								if (this.model_apply_record.StatusCode == Convert.ToString(2) || this.model_apply_record.StatusCode == Convert.ToString(6))
								{
									str2 = "";
								}
								else
								{
									str2 = this.model_Membership.CName;
								}
							}
							this.model_flow_detail = new ECB.API.BLL.wpsl_flow_detail().GetModelByflowIdCode(this.model_apply_record.FlowId, this.model_apply_record.FlowCode);
							if (this.model_flow_detail != null)
							{
								str = this.model_flow_detail.FlowName;
								if (this.model_apply_record.StatusCode == Convert.ToString(2))
								{
									str3 = "";
								}
								else if (dataRow["CheckId"] != null && !string.IsNullOrEmpty(dataRow["CheckId"].ToString()))
								{
									this.mdoel_checkrecord = this.bll_checkrecord.GetModel(new Guid(dataRow["CheckId"].ToString()));
									if (this.mdoel_checkrecord != null)
									{
										str3 = this.mdoel_checkrecord.Reason;
									}
								}
							}
							else if (this.model_apply_record.StatusCode == Convert.ToString(8) || (this.model_apply_record.StatusCode == Convert.ToString(10) && this.model_apply.StatusCode != Convert.ToString(3)))
							{
								this.model_apply = this.bll_apply.GetModel(text);
								if (this.model_apply != null)
								{
									this.model_Membership = this.bll_Membership.GetModel(this.model_apply.Applier);
									if (this.model_Membership != null)
									{
										str = this.model_Membership.CName;
									}
								}
							}
							else if (this.model_apply_record.StatusCode == Convert.ToString(1))
							{
								if (num == 0)
								{
									str = "开始";
								}
								else
								{
									str = "提交人";
								}
							}
							else if (this.model_apply_record.StatusCode == Convert.ToString(9))
							{
								str = "结束";
							}
							else
							{
								str = "仓库";
							}
							stringBuilder.Append("<td align='center'><span>" + str + "</span> </td>");
							stringBuilder.Append("<td align='center'><span>" + str2 + "</span> </td>");
							stringBuilder.Append("<td align='center'><span>" + CommonEnums.Getoperationstatu(this.model_apply_record.StatusCode.ToString()) + "</span> </td>");
							stringBuilder.Append("<td align='center'><span style='display:block;white-space: normal;word-break: break-all;'>" + str3 + "</span> </td>");
							stringBuilder.Append("<td align='center'><span>" + string.Format("{0:yyyy-MM-dd HH:mm:ss}", this.model_apply_record.ModifTime) + "</span> </td>");
							stringBuilder.Append(" </tr>");
						}
					}
					stringBuilder.Append("</tbody></table>");
					apply.flow = stringBuilder.ToString();
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(apply));
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x0007C014 File Offset: 0x0007A214
		public void getPurchaseShow(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			Purchase purchase = new Purchase();
			string text = context.Request.QueryString["id"];
			if (!string.IsNullOrEmpty(text))
			{
				ECB.API.BLL.wpsl_purchase wpsl_purchase = new ECB.API.BLL.wpsl_purchase();
				ECB.API.BLL.wpsl_purchase_detail wpsl_purchase_detail = new ECB.API.BLL.wpsl_purchase_detail();
				ECB.API.BLL.wpsl_purchase_records wpsl_purchase_records = new ECB.API.BLL.wpsl_purchase_records();
				ECB.API.Model.wpsl_purchase model = wpsl_purchase.GetModel(text);
				if (model != null)
				{
					purchase.title = model.Title;
					stringBuilder.Append("<table class='basic'>");
					stringBuilder.Append("<tbody>");
					stringBuilder.Append(string.Concat(new string[]
					{
						"<tr><td class='creator'>姓名</td><td><span>",
						new ECB.API.BLL.aspnet_Users().GetCName(model.Creator),
						"</span></td><td>申购单编号</td><td><span>",
						model.PurchaseNo,
						"</span></td> </tr>"
					}));
					stringBuilder.Append("<tr><td>申购原由</td> <td colspan='3' class=''><span style='display: block; white-space: normal; word-break: break-all;'>" + model.Reason + "</span></td></tr>");
					stringBuilder.Append("</tbody></table>");
					purchase.basic = stringBuilder.ToString();
					stringBuilder.Clear();
					stringBuilder.Append("<table class='detailed'>");
					stringBuilder.Append("<tbody><tr><th scope='col' colspan='4'>申购单</th><th scope='col' colspan='2'>采购单</th></tr> <tr><th scope='col'>序号</th><th scope='col'>物品名称</th><th scope='col'>单位</th><th scope='col'>数量</th><th scope='col'>采购数量</th><th scope='col'>采购单价（元）</th></tr>");
					DataTable dataTable = wpsl_purchase_detail.GetPurchaseDetail(text).Tables[0];
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						stringBuilder.Append("<tr style='text-align: center;'>");
						stringBuilder.Append("<td>" + dataRow["No"].ToString() + "</td>");
						stringBuilder.Append("\t<td style='text-align: left;'><span class='name'>");
						string text2 = dataRow["GoodName"].ToString();
						if (!string.IsNullOrEmpty(text2))
						{
							if (text2.Length < 50)
							{
								stringBuilder.Append(text2.Replace(" ", ""));
							}
							else
							{
								stringBuilder.Append(text2.Replace(" ", "").Substring(0, 50));
							}
						}
						stringBuilder.Append("</span></td>");
						stringBuilder.Append("<td style='text-align: left;'>" + dataRow["Unit"] + "</td>");
						stringBuilder.Append("<td>" + dataRow["PreNum"] + "</td>");
						stringBuilder.Append("<td>" + dataRow["Num"] + "</td>");
						stringBuilder.Append("<td>" + dataRow["Price"] + "</td>");
						stringBuilder.Append("</tr>");
					}
					stringBuilder.Append("</tbody></table>");
					purchase.detailed = stringBuilder.ToString();
					stringBuilder.Clear();
					stringBuilder.Append("<table class='flow'>");
					stringBuilder.Append("<tbody> <tr><th scope='col'>流程节点</th><th scope='col'>操作人</th><th scope='col'>状态</th><th scope='col'>意见</th><th scope='col'>时间</th></tr>");
					DataTable dataTable2 = wpsl_purchase_records.GetRecordinfo(text).Tables[0];
					int num = 0;
					foreach (object obj2 in dataTable2.Rows)
					{
						DataRow dataRow = (DataRow)obj2;
						ECB.API.Model.wpsl_purchase_records model2 = wpsl_purchase_records.GetModel(new Guid(dataRow["Id"].ToString()));
						if (model2 != null)
						{
							stringBuilder.Append("<tr align='center'>");
							string str = "";
							string str2 = "";
							string str3 = "";
							this.model_Membership = this.bll_Membership.GetModel(model2.Modifier);
							if (this.model_Membership != null)
							{
								if (model2.StatusCode == Convert.ToString(2))
								{
									str2 = "";
								}
								else
								{
									str2 = this.model_Membership.CName;
								}
							}
							this.model_flow_detail = new ECB.API.BLL.wpsl_flow_detail().GetModelByflowIdCode(model2.FlowId, model2.FlowCode);
							if (this.model_flow_detail != null)
							{
								str = this.model_flow_detail.FlowName;
								if (model2.StatusCode == Convert.ToString(2))
								{
									str3 = "";
								}
								else if (dataRow["CheckId"] != null && !string.IsNullOrEmpty(dataRow["CheckId"].ToString()))
								{
									this.mdoel_checkrecord = this.bll_checkrecord.GetModel(new Guid(dataRow["CheckId"].ToString()));
									if (this.mdoel_checkrecord != null)
									{
										str3 = this.mdoel_checkrecord.Reason;
									}
								}
							}
							else if (model2.StatusCode == Convert.ToString(1))
							{
								if (num == 0)
								{
									str = "开始";
								}
								else
								{
									str = "提交人";
								}
							}
							else if (model2.StatusCode == Convert.ToString(11))
							{
								str = "采购人";
							}
							else if (model2.StatusCode == Convert.ToString(7))
							{
								str = "结束";
							}
							else if (model2.StatusCode == Convert.ToString(8))
							{
								str = "提交人";
							}
							else if (model2.StatusCode != Convert.ToString(6) && model2.StatusCode != Convert.ToString(10))
							{
								str = "仓库";
							}
							stringBuilder.Append("<td align='center'><span>" + str + "</span> </td>");
							stringBuilder.Append("<td align='center'><span>" + str2 + "</span> </td>");
							stringBuilder.Append("<td align='center'><span>" + CommonEnums.Getoperationpurchasestatu(model2.StatusCode.ToString()) + "</span> </td>");
							stringBuilder.Append("<td align='center'><span style='display:block;white-space: normal;word-break: break-all;'>" + str3 + "</span> </td>");
							stringBuilder.Append("<td align='center'><span>" + string.Format("{0:yyyy-MM-dd HH:mm:ss}", model2.ModifTime) + "</span> </td>");
							stringBuilder.Append(" </tr>");
						}
					}
					stringBuilder.Append("</tbody></table>");
					purchase.flow = stringBuilder.ToString();
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(purchase));
		}

		// Token: 0x0400029E RID: 670
		private ECB.API.BLL.wpsl_goods bll_goods = new ECB.API.BLL.wpsl_goods();

		// Token: 0x0400029F RID: 671
		private ECB.API.Model.wpsl_goods model_goods = new ECB.API.Model.wpsl_goods();

		// Token: 0x040002A0 RID: 672
		private ECB.API.BLL.wpsl_apply bll_apply = new ECB.API.BLL.wpsl_apply();

		// Token: 0x040002A1 RID: 673
		private ECB.API.BLL.wpsl_apply_goods bll_apply_goods = new ECB.API.BLL.wpsl_apply_goods();

		// Token: 0x040002A2 RID: 674
		private ECB.API.Model.wpsl_apply_goods model_apply_goods = new ECB.API.Model.wpsl_apply_goods();

		// Token: 0x040002A3 RID: 675
		private ECB.API.BLL.wpsl_flow_detail bll_flow_detail = new ECB.API.BLL.wpsl_flow_detail();

		// Token: 0x040002A4 RID: 676
		private ECB.API.BLL.wpsl_goods_stock bll_goods_stock = new ECB.API.BLL.wpsl_goods_stock();

		// Token: 0x040002A5 RID: 677
		private ECB.API.Model.wpsl_apply_records model_apply_record = new ECB.API.Model.wpsl_apply_records();

		// Token: 0x040002A6 RID: 678
		private ECB.API.BLL.wpsl_apply_records bll_goods_record = new ECB.API.BLL.wpsl_apply_records();

		// Token: 0x040002A7 RID: 679
		private ECB.API.Model.wpsl_check_records mdoel_checkrecord = new ECB.API.Model.wpsl_check_records();

		// Token: 0x040002A8 RID: 680
		private ECB.API.BLL.wpsl_check_records bll_checkrecord = new ECB.API.BLL.wpsl_check_records();

		// Token: 0x040002A9 RID: 681
		private ECB.API.Model.wpsl_apply model_apply = new ECB.API.Model.wpsl_apply();

		// Token: 0x040002AA RID: 682
		private ECB.API.Model.wpsl_flow_detail model_flow_detail = new ECB.API.Model.wpsl_flow_detail();

		// Token: 0x040002AB RID: 683
		private ECB.API.BLL.wpsl_goods_type bll_goods_type = new ECB.API.BLL.wpsl_goods_type();

		// Token: 0x040002AC RID: 684
		private ECB.API.BLL.wpsl_goods_brand bll_goods_brand = new ECB.API.BLL.wpsl_goods_brand();

		// Token: 0x040002AD RID: 685
		private ECB.API.Model.wpsl_delivery_detail model_delivery_detail = new ECB.API.Model.wpsl_delivery_detail();

		// Token: 0x040002AE RID: 686
		private ECB.API.BLL.wpsl_delivery_detail bll_delivery_detail = new ECB.API.BLL.wpsl_delivery_detail();

		// Token: 0x040002AF RID: 687
		private ECB.API.BLL.aspnet_Membership bll_Membership = new ECB.API.BLL.aspnet_Membership();

		// Token: 0x040002B0 RID: 688
		private ECB.API.Model.aspnet_Membership model_Membership = new ECB.API.Model.aspnet_Membership();

		// Token: 0x040002B1 RID: 689
		private Interface bllInterface = new Interface();
	}
}
