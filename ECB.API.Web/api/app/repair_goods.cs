using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.app
{
	// Token: 0x02000042 RID: 66
	public class repair_goods : IHttpHandler
	{
		// Token: 0x060002CE RID: 718 RVA: 0x000370BC File Offset: 0x000352BC
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			string text2 = text;
			if (text2 != null)
			{
				if (!(text2 == "getGoodsRepairType"))
				{
					if (!(text2 == "getMaintenanceInfo"))
					{
						if (!(text2 == "getRepairFinish"))
						{
							if (!(text2 == "deleteRepair"))
							{
								if (text2 == "Repair")
								{
									this.RepairGoods(context);
								}
							}
							else
							{
								this.deleteRepair(context);
							}
						}
						else
						{
							this.getRepairFinish(context);
						}
					}
					else
					{
						this.getMaintenanceInfo(context);
					}
				}
				else
				{
					this.getGoodsRepairType(context);
				}
			}
		}

		// Token: 0x060002CF RID: 719 RVA: 0x0003715C File Offset: 0x0003535C
		private void getGoodsRepairType(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnId"];
			string text2 = context.Request.QueryString["goodstypeId"];
			int num;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
			{
				string text3 = "ColumnID='" + num + "'";
				if (!string.IsNullOrEmpty(text2))
				{
					text3 = text3 + " and StyleID=" + text2;
				}
				DataTable dataTable = this.bllreptype.GetList(0, text3, " StyleID, SortID").Tables[0];
				actionResult.data = dataTable;
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					actionResult.code = true;
				}
				else
				{
					actionResult.code = false;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x00037264 File Offset: 0x00035464
		private void getMaintenanceInfo(HttpContext context)
		{
			int num = 10;
			int pageIndex = 1;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["UserId"];
			string text2 = context.Request.QueryString["pageSize"];
			string text3 = context.Request.QueryString["page"];
			if (!string.IsNullOrEmpty(text2) && text2 != "0")
			{
				int.TryParse(text2, out num);
			}
			if (!string.IsNullOrEmpty(text3) && text3 != "0")
			{
				int.TryParse(text3, out pageIndex);
			}
			Guid userId;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out userId))
			{
				this.model_Membership = this.bll_Membership.GetModel(userId);
				if (this.model_Membership != null)
				{
					string strWhere = "1=1 and a.CreateUser='" + this.model_Membership.UserId + "' and RepairTypeID in (SELECT TypeID FROM OA_Goods_RepairType)";
					int num2 = this.bllInterface.GetRecordCount("OA_Goods_Repair a", strWhere);
					num2 = (int)Math.Ceiling((double)num2 / (double)num);
					DataTable dataTable = GetRecordByPageOrder.GetList("OA_Goods_Repair a LEFT JOIN OA_Goods_RepairType b ON b.TypeID=a.RepairTypeID", num, pageIndex, "RepairID,StyleID,RepairNo,RepairName, RepairTypeID,TypeName,Place,PlanTime,RepairMarks,CreatorPhone,a.CreateTime,RepairImg,Status,CASE Status WHEN -1 THEN '已拒绝' WHEN 0 THEN '审核中' WHEN 1 THEN '申请报修中' WHEN 2 THEN '维修结束' WHEN 3 THEN '出库中' WHEN 9 THEN '流程结束' END StatusName", strWhere, " RepairNo DESC", null).Tables[0];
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
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x00037450 File Offset: 0x00035650
		private void getRepairFinish(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			MaintenanceInfo maintenanceInfo = new MaintenanceInfo();
			string text = context.Request.QueryString["id"];
			int repairID;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out repairID))
			{
				this.modelrepair = this.bllrepair.GetModel(repairID);
				if (this.modelrepair != null)
				{
					maintenanceInfo.repairNo = this.modelrepair.RepairNo;
					maintenanceInfo.RepairName = this.modelrepair.RepairName;
					maintenanceInfo.createTime = this.modelrepair.CreateTime.Value.ToShortDateString();
					maintenanceInfo.deptName = this.modelrepair.DeptName;
					maintenanceInfo.baoxiuName = this.modelrepair.UserName;
					maintenanceInfo.jiHuaTime = Convert.ToDateTime(this.modelrepair.PlanTime).ToString("yyyy-MM-dd");
					maintenanceInfo.summary = this.modelrepair.RepairMarks.ToString();
					maintenanceInfo.marks = this.modelrepair.Remark;
					maintenanceInfo.maintenance = this.modelrepair.MaintenanceName;
					maintenanceInfo.phone = this.modelrepair.MaintenancePhone;
					ECB.API.Model.OA_Goods_RepairType model = this.bllreptype.GetModel(this.modelrepair.RepairTypeID.Value);
					if (model != null)
					{
						maintenanceInfo.typeName = model.TypeName;
					}
					if (!string.IsNullOrEmpty(this.modelrepair.RepairImg))
					{
						maintenanceInfo.imgList = this.modelrepair.RepairImg;
					}
					if (this.modelrepair.Status != 1)
					{
						if ((this.modelrepair.Status == 2 && this.modelrepair.IsMaintenance) || this.modelrepair.Status == 9)
						{
							if (this.modelrepair.MaintenanceResult)
							{
								maintenanceInfo.wxResult = "维修成功";
								maintenanceInfo.wxDescTitle = "维修心得";
							}
							else
							{
								maintenanceInfo.wxResult = "维修失败";
								maintenanceInfo.wxDescTitle = "失败原因";
							}
							maintenanceInfo.wxDesc = this.modelrepair.MaintenanceDesc;
							maintenanceInfo.maintenanceTime = Convert.ToDateTime(this.modelrepair.MaintenanceDate).ToString("yyyy-MM-dd");
							maintenanceInfo.confirmMaintenanceTime = Convert.ToDateTime(this.modelrepair.ConfirmMaintenanceTime).ToString("yyyy-MM-dd");
						}
					}
					this.model_Membership = this.bll_Membership.GetModel(this.modelrepair.CheckUser);
					if (this.model_Membership != null)
					{
						maintenanceInfo.checkUser = this.model_Membership.CName;
					}
					maintenanceInfo.repairPlace = this.modelrepair.Place;
					actionResult.data = maintenanceInfo;
					actionResult.code = true;
				}
				else
				{
					actionResult.code = false;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x000377DC File Offset: 0x000359DC
		private void deleteRepair(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			int repairID;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out repairID))
			{
				if (this.bllrepair.Delete(repairID))
				{
					actionResult.code = true;
					actionResult.msg = "删除成功";
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "删除失败";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "未获取到作品信息";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x00037890 File Offset: 0x00035A90
		private void RepairGoods(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.Form["userId"];
			string repairName = context.Request.Form["repairName"];
			string s = context.Request.Form["repairTypeID"];
			string creatorPhone = context.Request.Form["creatorPhone"];
			string s2 = context.Request.Form["planTime"];
			string repairMarks = context.Request.Form["repairMarks"];
			string place = context.Request.Form["repairPlace"];
			string text2 = context.Request.Form["repairID"];
			string text3 = context.Request.Form["imgPath"];
			string text4 = "";
			string[] array = new string[context.Request.Files.Count];
			Guid guid;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out guid))
			{
				try
				{
					Guid guid2 = guid;
					this.model_Membership = this.bll_Membership.GetModel(guid);
					if (this.model_Membership != null)
					{
						if (string.IsNullOrEmpty(text2))
						{
							this.modelrepair = new ECB.API.Model.OA_Goods_Repair();
							string autoNumber = this.bllrepair.GetAutoNumber("RE", "OA_Goods_Repair", "RepairNo");
							this.modelrepair.RepairNo = autoNumber;
							this.modelrepair.CreateUser = guid2;
						}
						else
						{
							this.modelrepair = this.bllrepair.GetModel(int.Parse(text2));
						}
						this.modelrepair.CreateTime = new DateTime?(DateTime.Now);
						this.modelrepair.UserName = this.model_Membership.CName;
						this.modelrepair.CreatorPhone = creatorPhone;
						List<ECB.API.Model.JC_Department> modelByUserId = this.bllDept.GetModelByUserId(guid2);
						if (modelByUserId != null && modelByUserId.Count > 0)
						{
							this.modelrepair.DeptID = new int?(modelByUserId[0].ID);
							this.modelrepair.DeptName = modelByUserId[0].DeptName;
						}
						this.modelrepair.RepairName = repairName;
						this.modelrepair.PlanTime = new DateTime?(DateTime.Parse(s2));
						this.modelrepair.RepairMarks = repairMarks;
						this.modelrepair.Status = new int?(0);
						this.modelrepair.IsCheck = false;
						this.modelrepair.IsMaintenance = false;
						this.modelrepair.RepairTypeID = new int?(int.Parse(s));
						this.modelrepair.AreaId = new int?(this.model_Membership.ColumnID);
						this.modelrepair.AreaPath = this.model_Membership.ColumnPath;
						this.modelrepair.Place = place;
						this.modelrepair.TotalCount = new int?(0);
						this.modelrepair.TotalPrice = new decimal?(0m);
						this.modelrepair.RepairImg = text3;
						if (context.Request.Files.Count > 0)
						{
							string arg = string.Format("/userfiles/{0}/{1}/{2}/{3}/{4}/", new object[]
							{
								CodeTable.FileType.images,
								this.model_Membership.ColumnID,
								guid2,
								DateTime.Now.ToString("yyyy"),
								DateTime.Now.ToString("MM")
							});
							string text5 = string.Format("{0}{1}", ConfigHelper.GetConfigString("UPLOADROOT"), arg);
							for (int i = 0; i < context.Request.Files.Count; i++)
							{
								HttpPostedFile httpPostedFile = context.Request.Files[i];
								if (httpPostedFile != null)
								{
									if (!Directory.Exists(text5))
									{
										Directory.CreateDirectory(text5);
									}
									array[i] = text4;
									httpPostedFile.SaveAs(text5 + httpPostedFile.FileName);
									text4 = text4 + (text5 + httpPostedFile.FileName).Replace(ConfigHelper.GetConfigString("UPLOADROOT"), "") + "|";
								}
							}
							text4 = text4.Substring(0, text4.Length - 1);
							this.modelrepair.RepairImg = text4;
						}
						if (!string.IsNullOrEmpty(text3) && !string.IsNullOrEmpty(text4))
						{
							this.modelrepair.RepairImg = text3 + "|" + text4;
						}
						if (string.IsNullOrEmpty(text2))
						{
							if (this.bllrepair.Add(this.modelrepair) > 0)
							{
								actionResult.code = true;
								actionResult.msg = "保存成功";
							}
							else
							{
								actionResult.code = false;
								actionResult.msg = "保存失败";
							}
						}
						else if (this.bllrepair.Update(this.modelrepair))
						{
							actionResult.code = true;
							actionResult.msg = "保存成功";
						}
						else
						{
							actionResult.code = false;
							actionResult.msg = "保存失败";
						}
					}
				}
				catch (Exception ex)
				{
					actionResult.msg = ex.Message;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060002D4 RID: 724 RVA: 0x00037E78 File Offset: 0x00036078
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000142 RID: 322
		private ECB.API.BLL.JC_ClassInfos bll_ClassInfos = new ECB.API.BLL.JC_ClassInfos();

		// Token: 0x04000143 RID: 323
		private ECB.API.Model.JC_ClassInfos model_ClassInfos = new ECB.API.Model.JC_ClassInfos();

		// Token: 0x04000144 RID: 324
		private ECB.API.BLL.aspnet_Membership bll_Membership = new ECB.API.BLL.aspnet_Membership();

		// Token: 0x04000145 RID: 325
		private ECB.API.Model.aspnet_Membership model_Membership = new ECB.API.Model.aspnet_Membership();

		// Token: 0x04000146 RID: 326
		private ECB.API.BLL.OA_Goods_Repair bllrepair = new ECB.API.BLL.OA_Goods_Repair();

		// Token: 0x04000147 RID: 327
		private ECB.API.Model.OA_Goods_Repair modelrepair = new ECB.API.Model.OA_Goods_Repair();

		// Token: 0x04000148 RID: 328
		private ECB.API.BLL.OA_UserInfo bllUserinfo = new ECB.API.BLL.OA_UserInfo();

		// Token: 0x04000149 RID: 329
		private ECB.API.Model.OA_UserInfo modelOa_Userinfo = new ECB.API.Model.OA_UserInfo();

		// Token: 0x0400014A RID: 330
		private ECB.API.BLL.JC_Department bllDept = new ECB.API.BLL.JC_Department();

		// Token: 0x0400014B RID: 331
		private ECB.API.BLL.OA_Goods_RepairType bllreptype = new ECB.API.BLL.OA_Goods_RepairType();

		// Token: 0x0400014C RID: 332
		private Interface bllInterface = new Interface();
	}
}
