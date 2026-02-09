using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.app
{
	// Token: 0x02000026 RID: 38
	public class ecb_wpsl : IHttpHandler
	{
		// Token: 0x060001BE RID: 446 RVA: 0x00022F74 File Offset: 0x00021174
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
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
			case "getApplyList":
				this.getApplyList(context);
				break;
			case "submitApply":
				this.submitApply(context);
				break;
			case "getApplyShow":
				this.getApplyShow(context);
				break;
			case "getapplyedit":
				this.getapplyedit(context);
				break;
			case "cancel":
				this.cancelapply(context);
				break;
			case "delapply":
				this.delapply(context);
				break;
			}
		}

		// Token: 0x060001BF RID: 447 RVA: 0x000230C0 File Offset: 0x000212C0
		private void delapply(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["applyno"];
			if (!string.IsNullOrEmpty(text))
			{
				this.model_apply = this.bll_apply.GetModel(text);
				if (this.model_apply != null)
				{
					if (this.model_apply.StatusCode == 2.ToString() || this.model_apply.StatusCode == 9.ToString() || this.model_apply.StatusCode == 6.ToString())
					{
						this.bll_apply.Delete(text);
						actionResult.msg = "删除成功！";
						actionResult.code = true;
					}
					else
					{
						actionResult.msg = "删除失败，该状态下不可删除！";
						actionResult.code = false;
					}
				}
			}
			context.Response.Write(actionResult);
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x000231C0 File Offset: 0x000213C0
		private void cancelapply(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string applyNo = context.Request.QueryString["applyno"];
			string g = context.Request.QueryString["userid"];
			this.model_apply = this.bll_apply.GetModel(applyNo);
			if (this.model_apply != null)
			{
				ECB.API.Model.wpsl_apply_records wpsl_apply_records = new ECB.API.Model.wpsl_apply_records();
				wpsl_apply_records.ColumnId = this.model_apply.ColumnId.Value;
				wpsl_apply_records.ColumnPath = this.model_apply.ColumnPath;
				wpsl_apply_records.ApplyNo = this.model_apply.ApplyNo;
				wpsl_apply_records.Modifier = new Guid(g);
				wpsl_apply_records.ModifTime = new DateTime?(DateTime.Now);
				wpsl_apply_records.FlowCode = "";
				wpsl_apply_records.FlowId = Guid.Empty;
				wpsl_apply_records.StatusCode = 10.ToString();
				if (this.model_apply.StatusCode == 1.ToString() || this.model_apply.StatusCode == 2.ToString() || this.model_apply.StatusCode == 3.ToString())
				{
					this.model_apply.StatusCode = 6.ToString();
					this.bll_apply.UpdateApply(this.model_apply);
					this.bll_goods_record.Add(wpsl_apply_records);
					actionResult.code = true;
				}
				else if (this.model_apply.StatusCode == 9.ToString())
				{
					actionResult.code = false;
					actionResult.msg = "未能撤回，申领单已废弃！";
				}
				else if (this.model_apply.StatusCode == 4.ToString())
				{
					actionResult.code = false;
					actionResult.msg = "未能撤回，申领单处于待领取中！";
				}
				else if (this.model_apply.StatusCode == 5.ToString())
				{
					actionResult.code = false;
					actionResult.msg = "未能撤回，申领物品已领取！";
				}
				else if (this.model_apply.StatusCode == 6.ToString())
				{
					actionResult.code = false;
					actionResult.msg = "未能撤回，申领单已是撤回状态！";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "未能撤回，申领单不存在！";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00023470 File Offset: 0x00021670
		private void getapplyedit(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string applyNo = context.Request.QueryString["applyno"];
			this.model_apply = this.bll_apply.GetModel(applyNo);
			if (this.model_apply != null)
			{
				actionResult.data = this.model_apply;
				actionResult.code = true;
			}
			else
			{
				actionResult.code = false;
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x000234F0 File Offset: 0x000216F0
		private void getGoodTypes(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["ColumnId"];
			int columnID;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out columnID))
			{
				ECB.API.Model.BM_Areas model = new ECB.API.BLL.BM_Areas().GetModel(columnID);
				if (model != null)
				{
					DataTable dataTable = this.bll_goods_type.GetList(0, " ParentId = 0 and ColumnId=" + model.ColumnID, "SortId").Tables[0];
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

		// Token: 0x060001C3 RID: 451 RVA: 0x000235DC File Offset: 0x000217DC
		private void getGoodBrands(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["ColumnId"];
			int columnID;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out columnID))
			{
				ECB.API.Model.BM_Areas model = new ECB.API.BLL.BM_Areas().GetModel(columnID);
				if (model != null)
				{
					DataTable dataTable = this.bll_goods_brand.GetList(0, " ParentId = 0 and ColumnId=" + model.ColumnID, "SortId").Tables[0];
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

		// Token: 0x060001C4 RID: 452 RVA: 0x000236C8 File Offset: 0x000218C8
		private void getGoods(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			ECB.API.BLL.wpsl_goods_type wpsl_goods_type = new ECB.API.BLL.wpsl_goods_type();
			ECB.API.BLL.wpsl_goods_brand wpsl_goods_brand = new ECB.API.BLL.wpsl_goods_brand();
			int num = 0;
			int.TryParse(context.Request.QueryString["PageSize"], out num);
			int num2;
			int.TryParse(context.Request.QueryString["PageIndex"], out num2);
			num = ((num > 0) ? num : 10);
			num2 = ((num2 > 0) ? num2 : 1);
			string text = DataSecurity.FilteSQLStrAll(context.Request.QueryString["keyword"]);
			string text2 = context.Request.QueryString["ColumnId"];
			string text3 = context.Request.QueryString["categoryPath"];
			string text4 = context.Request.QueryString["brandPath"];
			int columnID;
			if (!string.IsNullOrEmpty(text2) && int.TryParse(text2, out columnID))
			{
				ECB.API.Model.BM_Areas model = new ECB.API.BLL.BM_Areas().GetModel(columnID);
				if (model != null)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("a.ColumnId=" + model.ColumnID);
					if (!string.IsNullOrEmpty(text3))
					{
						stringBuilder.Append(" and charindex('|" + text3 + "|','|'+b.TypePath+'|')>0");
					}
					if (!string.IsNullOrEmpty(text4))
					{
						stringBuilder.Append(" and charindex('|" + text4 + "|','|'+c.BrandPath+'|')>0");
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
					string text5 = "dbo.wpsl_goods a LEFT JOIN dbo.wpsl_goods_type b ON a.TypeId=b.Id and a.ColumnId=b.ColumnId LEFT JOIN dbo.wpsl_goods_brand c ON a.BrandId=c.Id and a.ColumnId=c.ColumnId";
					string showField = "a.SerialNo,a.Name,isnull(b.TypeName,'') TypeName,isnull(c.BrandName,'') BrandName,a.Unit";
					string orderField = "a.SerialNo";
					int count = GetRecordByPageOrder.GetCount(text5, stringBuilder.ToString(), null);
					DataSet list = GetRecordByPageOrder.GetList(text5, num, num2, showField, stringBuilder.ToString(), orderField, null);
					if (list.Tables[0].Rows.Count > 0)
					{
						actionResult.code = true;
						int num3 = (int)Math.Ceiling((double)count / (double)num);
						actionResult.data = list.Tables[0];
						actionResult.maxLenght = count;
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

		// Token: 0x060001C5 RID: 453 RVA: 0x00023968 File Offset: 0x00021B68
		private void getApplyList(HttpContext context)
		{
			int num = 10;
			int pageIndex = 1;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["UserId"];
			string text2 = context.Request.QueryString["ColumnId"];
			string text3 = context.Request.QueryString["PageSize"];
			string text4 = context.Request.QueryString["PageIndex"];
			if (!string.IsNullOrEmpty(text3) && text3 != "0")
			{
				int.TryParse(text3, out num);
			}
			if (!string.IsNullOrEmpty(text4) && text4 != "0")
			{
				int.TryParse(text4, out pageIndex);
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(text))
			{
				stringBuilder.Append(string.Concat(new string[]
				{
					" ColumnID =",
					text2,
					" and Applier='",
					text,
					"'"
				}));
			}
			else
			{
				stringBuilder.Append(" ColumnID =" + text2);
			}
			DataTable dataTable = GetRecordByPageOrder.GetList("wpsl_apply", num, pageIndex, "*", stringBuilder.ToString(), "ApplyTime DESC", null).Tables[0];
			List<ecb_wpsl.applylistinfo> list = new List<ecb_wpsl.applylistinfo>();
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					ecb_wpsl.applylistinfo applylistinfo = new ecb_wpsl.applylistinfo();
					applylistinfo.Title = dataRow["Title"].ToString();
					applylistinfo.applyno = dataRow["ApplyNo"].ToString();
					applylistinfo.applydate = DateTime.Parse(dataRow["ApplyTime"].ToString());
					applylistinfo.StatusCode = dataRow["StatusCode"].ToString();
					applylistinfo.StatusText = CommonEnums.GetStatusCode(dataRow["StatusCode"].ToString());
					DataTable dataTable2 = this.bll_apply_goods.GetgoodListbyapplyNo(dataRow["ApplyNo"].ToString()).Tables[0];
					string text5 = "";
					if (dataTable2.Rows.Count > 0)
					{
						foreach (object obj2 in dataTable2.Rows)
						{
							DataRow dataRow2 = (DataRow)obj2;
							text5 = text5 + dataRow2["Name"].ToString() + ",";
						}
					}
					applylistinfo.GoodName = text5.TrimEnd(new char[]
					{
						','
					});
					if (dataRow["StatusCode"].ToString() != Convert.ToString(1))
					{
						applylistinfo.checkitem = "";
						if (dataRow["StatusCode"].ToString() == 4.ToString() || dataRow["StatusCode"].ToString() == 9.ToString() || dataRow["StatusCode"].ToString() == 5.ToString() || dataRow["StatusCode"].ToString() == 2.ToString() || dataRow["StatusCode"].ToString() == 3.ToString())
						{
							DataSet list2 = this.bll_checkrecord.GetList(1, string.Concat(new object[]
							{
								"ColumnId=",
								text2,
								" AND MapNo ='",
								dataRow["ApplyNo"].ToString(),
								"' AND FlowId='",
								dataRow["FlowId"],
								"' AND FlowCode='",
								dataRow["FlowCode"],
								"'"
							}), "CheckTime desc");
							if (list2 != null && list2.Tables.Count > 0 && list2.Tables[0].Rows.Count > 0)
							{
								this.model_Membership = this.bll_Membership.GetModel(new Guid(list2.Tables[0].Rows[0]["Checker"].ToString()));
								if (this.model_Membership != null)
								{
									applylistinfo.checkuser = this.model_Membership.CName;
								}
							}
						}
					}
					else
					{
						this.model_flow_detail = this.bll_flow_detail.GetModelByflowIdCode(new Guid(dataRow["FlowId"].ToString()), dataRow["FlowCode"].ToString());
						if (this.model_flow_detail != null)
						{
							applylistinfo.checkitem = this.model_flow_detail.FlowName;
						}
					}
					list.Add(applylistinfo);
				}
				catch (Exception)
				{
				}
			}
			actionResult.data = list;
			actionResult.pageCount = GetRecordByPageOrder.GetCount("wpsl_apply", stringBuilder.ToString(), null);
			actionResult.maxLenght = (actionResult.pageCount + num - 1) / num;
			if (list != null && list.Count > 0)
			{
				actionResult.code = true;
			}
			else
			{
				actionResult.code = false;
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x00024008 File Offset: 0x00022208
		public void submitApply(HttpContext context)
		{
			bool flag = false;
			ActionResult actionResult = new ActionResult();
			ECB.API.Model.JC_Department jc_Department = new ECB.API.Model.JC_Department();
			ECB.API.BLL.JC_Department jc_Department2 = new ECB.API.BLL.JC_Department();
			List<ecb_wpsl.Goods> list = new List<ecb_wpsl.Goods>();
			string text = context.Request.QueryString["applyno"];
			string text2 = context.Request.QueryString["UserId"];
			string text3 = StringHelper.ToText(context.Request.QueryString["title"]);
			string text4 = StringHelper.ToText(context.Request.QueryString["reason"]);
			string value = context.Request.QueryString["goodsList"];
			string s = context.Request.QueryString["deptId"];
			jc_Department = jc_Department2.GetModel(int.Parse(s));
			if (!string.IsNullOrEmpty(value))
			{
				list = JsonConvert.DeserializeObject<List<ecb_wpsl.Goods>>(value);
			}
			Guid userId;
			if (!string.IsNullOrEmpty(text2) && Guid.TryParse(text2, out userId))
			{
				this.model_Membership = this.bll_Membership.GetModel(userId);
				if (this.model_Membership != null)
				{
					if (text != "")
					{
						this.model_apply = this.bll_apply.GetModel(text);
						if (this.model_apply != null)
						{
							this.model_apply.Applier = this.model_Membership.UserId;
							this.model_apply.ApplyTime = new DateTime?(DateTime.Now);
							this.model_apply.Reason = text4.Trim();
							this.model_apply.Title = text3.Trim();
							foreach (ecb_wpsl.Goods goods in list)
							{
								ECB.API.Model.wpsl_apply_goods wpsl_apply_goods = new ECB.API.Model.wpsl_apply_goods();
								wpsl_apply_goods.ColumnId = this.model_apply.ColumnId;
								wpsl_apply_goods.ColumnPath = this.model_apply.ColumnPath;
								wpsl_apply_goods.SerialNo = goods.SerialNo;
								wpsl_apply_goods.Num = new int?(goods.GoodNum);
								this.model_apply.GoodsList.Add(wpsl_apply_goods);
							}
						}
						flag = this.bll_apply.Update(this.model_apply);
						if (this.model_apply.StatusCode == 2.ToString() || this.model_apply.StatusCode == 6.ToString())
						{
							ECB.API.Model.wpsl_flow_detail flow = this.bll_flow_detail.GetFlow(this.model_Membership.ColumnID, 1.ToString());
							if (flow != null)
							{
								this.model_apply.FlowId = flow.FlowId;
								this.model_apply.FlowCode = flow.FlowCode;
								this.model_apply.StatusCode = 1.ToString();
								flag = this.bll_apply.Update(this.model_apply);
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
								actionResult.msg = "提交失败，未设置申领审核流程！";
							}
						}
						else
						{
							flag = this.bll_apply.Update(this.model_apply);
						}
					}
					else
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
							this.model_apply.Reason = text4;
							this.model_apply.DeptId = new int?(jc_Department.ID);
							this.model_apply.DeptPath = jc_Department.DeptPath;
							this.model_apply.Title = text3;
							this.model_apply.StatusCode = 1.ToString();
							this.model_apply.IsPrint = false;
							if (list.Count > 0)
							{
								foreach (ecb_wpsl.Goods goods in list)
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

		// Token: 0x060001C7 RID: 455 RVA: 0x0002477C File Offset: 0x0002297C
		public void getApplyShow(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			ecb_wpsl.Apply apply = new ecb_wpsl.Apply();
			string text = context.Request.QueryString["id"];
			if (!string.IsNullOrEmpty(text))
			{
				this.model_apply = this.bll_apply.GetModel(text);
				if (this.model_apply != null)
				{
					apply.title = this.model_apply.Title;
					apply.applyno = this.model_apply.ApplyNo;
					apply.deptid = this.model_apply.DeptId.ToString();
					ECB.API.Model.JC_Department model = new ECB.API.BLL.JC_Department().GetModel(Convert.ToInt32(this.model_apply.DeptId));
					if (model != null)
					{
						apply.deptname = model.DeptName;
					}
					apply.reason = this.model_apply.Reason;
					apply.canedit = false;
					apply.cancancel = false;
					if (this.model_apply.StatusCode == 6.ToString() || this.model_apply.StatusCode == 2.ToString())
					{
						apply.canedit = true;
					}
					if (this.model_apply.StatusCode == 1.ToString() || this.model_apply.StatusCode == 2.ToString() || this.model_apply.StatusCode == 3.ToString())
					{
						apply.cancancel = true;
					}
					if (this.model_apply.StatusCode == 9.ToString() || this.model_apply.StatusCode == 2.ToString())
					{
						apply.Ispass = false;
					}
					else if (this.model_apply.StatusCode == 5.ToString() || this.model_apply.StatusCode == 4.ToString() || this.model_apply.StatusCode == 3.ToString())
					{
						apply.Ispass = true;
					}
					string text2 = "";
					List<ecb_wpsl.Goods> list = new List<ecb_wpsl.Goods>();
					ecb_wpsl.Goods goods = new ecb_wpsl.Goods();
					DataTable dataTable = this.bll_apply_goods.GetListbyapplyNo(text).Tables[0];
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						this.model_apply_goods = this.bll_apply_goods.GetModel(new Guid(dataRow["Id"].ToString()));
						if (this.model_apply_goods != null)
						{
							this.model_goods = this.bll_goods.GetModel(this.model_apply_goods.SerialNo);
							if (this.model_goods != null)
							{
								if (this.model_goods.Name.Length < 50)
								{
									text2 = text2 + this.model_goods.Name.Replace(" ", "") + ",";
								}
								else
								{
									text2 = text2 + this.model_goods.Name.Replace(" ", "").Substring(0, 50) + ",";
								}
							}
						}
						goods.GoodNum = int.Parse(dataRow["Num"].ToString());
						goods.SerialNo = dataRow["SerialNo"].ToString();
						list.Add(goods);
					}
					apply.goods = list;
					apply.goodnum = dataTable.Rows[0]["Num"].ToString();
					apply.goodname = text2.TrimEnd(new char[]
					{
						','
					});
					stringBuilder.Append("<div class='mui-card'>");
					DataTable dataTable2 = this.bll_goods_record.GetRecordinfo(text).Tables[0];
					int num = 0;
					foreach (object obj2 in dataTable2.Rows)
					{
						DataRow dataRow = (DataRow)obj2;
						this.model_apply_record = this.bll_goods_record.GetModel(new Guid(dataRow["Id"].ToString()));
						if (this.model_apply_record != null)
						{
							stringBuilder.Append("<div class='mui-card-header  mui-card-media'>");
							string text3 = "";
							string text4 = "";
							string text5 = "";
							string str = "";
							this.model_Membership = this.bll_Membership.GetModel(this.model_apply_record.Modifier);
							if (this.model_Membership != null)
							{
								if (this.model_apply_record.StatusCode == Convert.ToString(2) || this.model_apply_record.StatusCode == Convert.ToString(6))
								{
									text4 = "";
								}
								else
								{
									text4 = this.model_Membership.CName;
								}
								str = this.model_Membership.Photo;
							}
							this.model_flow_detail = new ECB.API.BLL.wpsl_flow_detail().GetModelByflowIdCode(this.model_apply_record.FlowId, this.model_apply_record.FlowCode);
							if (this.model_flow_detail != null)
							{
								text3 = this.model_flow_detail.FlowName;
								if (this.model_apply_record.StatusCode == Convert.ToString(2))
								{
									text5 = "";
								}
								else if (dataRow["CheckId"] != null && !string.IsNullOrEmpty(dataRow["CheckId"].ToString()))
								{
									this.mdoel_checkrecord = this.bll_checkrecord.GetModel(new Guid(dataRow["CheckId"].ToString()));
									if (this.mdoel_checkrecord != null)
									{
										text5 = this.mdoel_checkrecord.Reason;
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
										text3 = this.model_Membership.CName;
									}
								}
							}
							else if (this.model_apply_record.StatusCode == Convert.ToString(1))
							{
								if (num == 0)
								{
									text3 = "申请人";
								}
								else
								{
									text3 = "提交人";
								}
							}
							else if (this.model_apply_record.StatusCode == Convert.ToString(9))
							{
								text3 = "结束";
							}
							else
							{
								text3 = "仓库";
							}
							stringBuilder.Append("<img src='" + str + "' onerror='imgerror(this)' />");
							stringBuilder.Append("<div class='mui-media-body'>");
							stringBuilder.Append(string.Concat(new string[]
							{
								"<span>",
								text4,
								"<span style='color:#999999;'>（",
								text3,
								"）</span> <span style='float: right;'>",
								string.Format("{0:yyyy-MM-dd HH:mm}", this.model_apply_record.ModifTime),
								"</span></span>"
							}));
							if (this.model_apply_record.StatusCode == Convert.ToString(1))
							{
								stringBuilder.Append(string.Concat(new string[]
								{
									"<p style='white-space: nowrap;text - overflow: ellipsis;overflow - x: hidden; '><span style='color: #999999;'>",
									CommonEnums.Getoperationstatu(this.model_apply_record.StatusCode.ToString()),
									"</span> <span>",
									text5,
									"</span></p>"
								}));
							}
							else if (this.model_apply_record.StatusCode == Convert.ToString(2))
							{
								stringBuilder.Append(string.Concat(new string[]
								{
									"<p style='white-space: nowrap;text - overflow: ellipsis;overflow - x: hidden; '><span style='color: #FEAE02;'>",
									CommonEnums.Getoperationstatu(this.model_apply_record.StatusCode.ToString()),
									"</span> <span>",
									text5,
									"</span></p>"
								}));
							}
							else if (this.model_apply_record.StatusCode == Convert.ToString(4) || this.model_apply_record.StatusCode == Convert.ToString(5) || this.model_apply_record.StatusCode == Convert.ToString(10))
							{
								stringBuilder.Append(string.Concat(new string[]
								{
									"<p style='white-space: nowrap;text - overflow: ellipsis;overflow - x: hidden; '><span style='color: #ED4D4C;'>",
									CommonEnums.Getoperationstatu(this.model_apply_record.StatusCode.ToString()),
									"</span> <span>",
									text5,
									"</span></p>"
								}));
							}
							else
							{
								stringBuilder.Append(string.Concat(new string[]
								{
									"<p style='white-space: nowrap;text - overflow: ellipsis;overflow - x: hidden; '><span style='color: #05BD5F;'>",
									CommonEnums.Getoperationstatu(this.model_apply_record.StatusCode.ToString()),
									"</span> <span>",
									text5,
									"</span></p>"
								}));
							}
							stringBuilder.Append("</div></div>");
							if (dataTable2.Rows.IndexOf(dataRow) != dataTable2.Rows.Count - 1)
							{
								stringBuilder.Append("<div class='flowline'></div>");
							}
						}
					}
					stringBuilder.Append("</div>");
					apply.flow = stringBuilder.ToString();
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(apply));
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x0002527C File Offset: 0x0002347C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040000C1 RID: 193
		private ECB.API.BLL.wpsl_goods bll_goods = new ECB.API.BLL.wpsl_goods();

		// Token: 0x040000C2 RID: 194
		private ECB.API.Model.wpsl_goods model_goods = new ECB.API.Model.wpsl_goods();

		// Token: 0x040000C3 RID: 195
		private ECB.API.BLL.wpsl_apply bll_apply = new ECB.API.BLL.wpsl_apply();

		// Token: 0x040000C4 RID: 196
		private ECB.API.BLL.wpsl_apply_goods bll_apply_goods = new ECB.API.BLL.wpsl_apply_goods();

		// Token: 0x040000C5 RID: 197
		private ECB.API.Model.wpsl_apply_goods model_apply_goods = new ECB.API.Model.wpsl_apply_goods();

		// Token: 0x040000C6 RID: 198
		private ECB.API.BLL.wpsl_flow_detail bll_flow_detail = new ECB.API.BLL.wpsl_flow_detail();

		// Token: 0x040000C7 RID: 199
		private ECB.API.BLL.wpsl_goods_stock bll_goods_stock = new ECB.API.BLL.wpsl_goods_stock();

		// Token: 0x040000C8 RID: 200
		private ECB.API.Model.wpsl_apply_records model_apply_record = new ECB.API.Model.wpsl_apply_records();

		// Token: 0x040000C9 RID: 201
		private ECB.API.BLL.wpsl_apply_records bll_goods_record = new ECB.API.BLL.wpsl_apply_records();

		// Token: 0x040000CA RID: 202
		private ECB.API.Model.wpsl_check_records mdoel_checkrecord = new ECB.API.Model.wpsl_check_records();

		// Token: 0x040000CB RID: 203
		private ECB.API.BLL.wpsl_check_records bll_checkrecord = new ECB.API.BLL.wpsl_check_records();

		// Token: 0x040000CC RID: 204
		private ECB.API.Model.wpsl_apply model_apply = new ECB.API.Model.wpsl_apply();

		// Token: 0x040000CD RID: 205
		private ECB.API.Model.wpsl_flow_detail model_flow_detail = new ECB.API.Model.wpsl_flow_detail();

		// Token: 0x040000CE RID: 206
		private ECB.API.BLL.wpsl_goods_type bll_goods_type = new ECB.API.BLL.wpsl_goods_type();

		// Token: 0x040000CF RID: 207
		private ECB.API.BLL.wpsl_goods_brand bll_goods_brand = new ECB.API.BLL.wpsl_goods_brand();

		// Token: 0x040000D0 RID: 208
		private ECB.API.Model.wpsl_delivery_detail model_delivery_detail = new ECB.API.Model.wpsl_delivery_detail();

		// Token: 0x040000D1 RID: 209
		private ECB.API.BLL.wpsl_delivery_detail bll_delivery_detail = new ECB.API.BLL.wpsl_delivery_detail();

		// Token: 0x040000D2 RID: 210
		private ECB.API.BLL.aspnet_Membership bll_Membership = new ECB.API.BLL.aspnet_Membership();

		// Token: 0x040000D3 RID: 211
		private ECB.API.Model.aspnet_Membership model_Membership = new ECB.API.Model.aspnet_Membership();

		// Token: 0x040000D4 RID: 212
		private Interface bllInterface = new Interface();

		// Token: 0x02000027 RID: 39
		public class Apply
		{
			// Token: 0x1700006E RID: 110
			// (get) Token: 0x060001CA RID: 458 RVA: 0x00025380 File Offset: 0x00023580
			// (set) Token: 0x060001CB RID: 459 RVA: 0x00025397 File Offset: 0x00023597
			public string title { get; set; }

			// Token: 0x1700006F RID: 111
			// (get) Token: 0x060001CC RID: 460 RVA: 0x000253A0 File Offset: 0x000235A0
			// (set) Token: 0x060001CD RID: 461 RVA: 0x000253B7 File Offset: 0x000235B7
			public string applyno { get; set; }

			// Token: 0x17000070 RID: 112
			// (get) Token: 0x060001CE RID: 462 RVA: 0x000253C0 File Offset: 0x000235C0
			// (set) Token: 0x060001CF RID: 463 RVA: 0x000253D7 File Offset: 0x000235D7
			public string deptname { get; set; }

			// Token: 0x17000071 RID: 113
			// (get) Token: 0x060001D0 RID: 464 RVA: 0x000253E0 File Offset: 0x000235E0
			// (set) Token: 0x060001D1 RID: 465 RVA: 0x000253F7 File Offset: 0x000235F7
			public string deptid { get; set; }

			// Token: 0x17000072 RID: 114
			// (get) Token: 0x060001D2 RID: 466 RVA: 0x00025400 File Offset: 0x00023600
			// (set) Token: 0x060001D3 RID: 467 RVA: 0x00025417 File Offset: 0x00023617
			public string goodname { get; set; }

			// Token: 0x17000073 RID: 115
			// (get) Token: 0x060001D4 RID: 468 RVA: 0x00025420 File Offset: 0x00023620
			// (set) Token: 0x060001D5 RID: 469 RVA: 0x00025437 File Offset: 0x00023637
			public string goodnum { get; set; }

			// Token: 0x17000074 RID: 116
			// (get) Token: 0x060001D6 RID: 470 RVA: 0x00025440 File Offset: 0x00023640
			// (set) Token: 0x060001D7 RID: 471 RVA: 0x00025457 File Offset: 0x00023657
			public string reason { get; set; }

			// Token: 0x17000075 RID: 117
			// (get) Token: 0x060001D8 RID: 472 RVA: 0x00025460 File Offset: 0x00023660
			// (set) Token: 0x060001D9 RID: 473 RVA: 0x00025477 File Offset: 0x00023677
			public string flow { get; set; }

			// Token: 0x17000076 RID: 118
			// (get) Token: 0x060001DA RID: 474 RVA: 0x00025480 File Offset: 0x00023680
			// (set) Token: 0x060001DB RID: 475 RVA: 0x00025497 File Offset: 0x00023697
			public bool canedit { get; set; }

			// Token: 0x17000077 RID: 119
			// (get) Token: 0x060001DC RID: 476 RVA: 0x000254A0 File Offset: 0x000236A0
			// (set) Token: 0x060001DD RID: 477 RVA: 0x000254B7 File Offset: 0x000236B7
			public bool cancancel { get; set; }

			// Token: 0x17000078 RID: 120
			// (get) Token: 0x060001DE RID: 478 RVA: 0x000254C0 File Offset: 0x000236C0
			// (set) Token: 0x060001DF RID: 479 RVA: 0x000254D7 File Offset: 0x000236D7
			public bool Ispass { get; set; }

			// Token: 0x17000079 RID: 121
			// (get) Token: 0x060001E0 RID: 480 RVA: 0x000254E0 File Offset: 0x000236E0
			// (set) Token: 0x060001E1 RID: 481 RVA: 0x000254F7 File Offset: 0x000236F7
			public List<ecb_wpsl.Goods> goods { get; set; }
		}

		// Token: 0x02000028 RID: 40
		public class applylistinfo
		{
			// Token: 0x1700007A RID: 122
			// (get) Token: 0x060001E3 RID: 483 RVA: 0x00025508 File Offset: 0x00023708
			// (set) Token: 0x060001E4 RID: 484 RVA: 0x0002551F File Offset: 0x0002371F
			public string Title { get; set; }

			// Token: 0x1700007B RID: 123
			// (get) Token: 0x060001E5 RID: 485 RVA: 0x00025528 File Offset: 0x00023728
			// (set) Token: 0x060001E6 RID: 486 RVA: 0x0002553F File Offset: 0x0002373F
			public string applyno { get; set; }

			// Token: 0x1700007C RID: 124
			// (get) Token: 0x060001E7 RID: 487 RVA: 0x00025548 File Offset: 0x00023748
			// (set) Token: 0x060001E8 RID: 488 RVA: 0x0002555F File Offset: 0x0002375F
			public DateTime applydate { get; set; }

			// Token: 0x1700007D RID: 125
			// (get) Token: 0x060001E9 RID: 489 RVA: 0x00025568 File Offset: 0x00023768
			// (set) Token: 0x060001EA RID: 490 RVA: 0x0002557F File Offset: 0x0002377F
			public string StatusCode { get; set; }

			// Token: 0x1700007E RID: 126
			// (get) Token: 0x060001EB RID: 491 RVA: 0x00025588 File Offset: 0x00023788
			// (set) Token: 0x060001EC RID: 492 RVA: 0x0002559F File Offset: 0x0002379F
			public string StatusText { get; set; }

			// Token: 0x1700007F RID: 127
			// (get) Token: 0x060001ED RID: 493 RVA: 0x000255A8 File Offset: 0x000237A8
			// (set) Token: 0x060001EE RID: 494 RVA: 0x000255BF File Offset: 0x000237BF
			public string checkitem { get; set; }

			// Token: 0x17000080 RID: 128
			// (get) Token: 0x060001EF RID: 495 RVA: 0x000255C8 File Offset: 0x000237C8
			// (set) Token: 0x060001F0 RID: 496 RVA: 0x000255DF File Offset: 0x000237DF
			public string checkuser { get; set; }

			// Token: 0x17000081 RID: 129
			// (get) Token: 0x060001F1 RID: 497 RVA: 0x000255E8 File Offset: 0x000237E8
			// (set) Token: 0x060001F2 RID: 498 RVA: 0x000255FF File Offset: 0x000237FF
			public string GoodName { get; set; }
		}

		// Token: 0x02000029 RID: 41
		public class Goods
		{
			// Token: 0x17000082 RID: 130
			// (get) Token: 0x060001F4 RID: 500 RVA: 0x00025610 File Offset: 0x00023810
			// (set) Token: 0x060001F5 RID: 501 RVA: 0x00025627 File Offset: 0x00023827
			public string SerialNo { get; set; }

			// Token: 0x17000083 RID: 131
			// (get) Token: 0x060001F6 RID: 502 RVA: 0x00025630 File Offset: 0x00023830
			// (set) Token: 0x060001F7 RID: 503 RVA: 0x00025647 File Offset: 0x00023847
			public int GoodNum { get; set; }
		}
	}
}
