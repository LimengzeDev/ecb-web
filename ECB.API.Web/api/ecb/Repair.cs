using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Model;
using Newtonsoft.Json;

namespace ECB.API.Web.api.ecb
{
	// Token: 0x02000075 RID: 117
	public class Repair
	{
		// Token: 0x060004AB RID: 1195 RVA: 0x0006CDAC File Offset: 0x0006AFAC
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			if (text2 != null)
			{
				if (!(text2 == "getGoodsRepairType"))
				{
					if (!(text2 == "getMaintenanceInfo"))
					{
						if (!(text2 == "getRepairFinish"))
						{
							if (!(text2 == "RepairNo"))
							{
								if (text2 == "Repair")
								{
									this.RepairGoods(context);
								}
							}
							else
							{
								this.GetRepairNo(context);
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

		// Token: 0x060004AC RID: 1196 RVA: 0x0006CE4C File Offset: 0x0006B04C
		private void getGoodsRepairType(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			Guid id;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id))
			{
				this.model_ClassInfos = this.bll_ClassInfos.GetModel(id);
				if (this.model_ClassInfos != null)
				{
					string text2 = "ColumnID='" + this.model_ClassInfos.SchoolId + "'";
					if (!string.IsNullOrEmpty(context.Request.QueryString["style"]) && context.Request.QueryString["style"] != "false")
					{
						text2 = text2 + " and StyleID=" + context.Request.QueryString["style"];
					}
					DataTable dataTable = this.bllreptype.GetList(0, text2, " StyleID, SortID").Tables[0];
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
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x0006CFB4 File Offset: 0x0006B1B4
		private void getMaintenanceInfo(HttpContext context)
		{
			int num = 15;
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
					string text4 = context.Request.QueryString["show"];
					string text5;
					if (text4 != null)
					{
						if (text4 == "my")
						{
							text5 = "a.CreateUser='" + this.model_Membership.UserId + "'";
							goto IL_20A;
						}
						if (text4 == "shenhe")
						{
							text5 = string.Concat(new object[]
							{
								"AreaID='",
								this.model_Membership.ColumnID,
								"'  and RepairTypeID IN (SELECT TypeID FROM dbo.OA_Goods_RepairType WHERE StyleID IN(SELECT (CASE WHEN [type]=12 THEN 1  WHEN [type]=22 THEN 2 END) AS StyleID FROM OA_Goods_UserConfig  WHERE UserId='",
								this.model_Membership.UserId,
								"'))"
							});
							goto IL_20A;
						}
						if (text4 == "fix")
						{
							text5 = "MaintenanceUserId='" + this.model_Membership.UserId + "'";
							goto IL_20A;
						}
					}
					text5 = "a.CreateUser='" + this.model_Membership.UserId + "'";
					IL_20A:
					if (!string.IsNullOrEmpty(context.Request.QueryString["style"]) && context.Request.QueryString["style"] != "false")
					{
						text5 = text5 + " and RepairTypeID in (SELECT TypeID FROM OA_Goods_RepairType WHERE StyleID=" + context.Request.QueryString["style"] + ")";
					}
					else
					{
						text5 += " and RepairTypeID in (SELECT TypeID FROM OA_Goods_RepairType)";
					}
					int num2 = this.bllInterface.GetRecordCount("OA_Goods_Repair a", text5);
					num2 = (int)Math.Ceiling((double)num2 / (double)num);
					DataTable dataTable = this.bllInterface.GetListByPage("RepairID,StyleID,RepairNo,RepairName, TypeName ,UserName,DeptName,a.CreateTime,CASE Status WHEN -1 THEN '已拒绝' WHEN 0 THEN '审核中' WHEN 1 THEN '申请报修中' WHEN 2 THEN '维修结束' WHEN 3 THEN '出库中' WHEN 9 THEN '流程结束' END Status", "OA_Goods_Repair a LEFT JOIN OA_Goods_RepairType b ON b.TypeID=a.RepairTypeID", text5, " RepairNo DESC", Convert.ToInt32(Convert.ToInt32(value) - 1) * num + 1, Convert.ToInt32(Convert.ToInt32(value)) * num).Tables[0];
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

		// Token: 0x060004AE RID: 1198 RVA: 0x0006D314 File Offset: 0x0006B514
		private void getRepairFinish(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			MaintenanceInfo maintenanceInfo = new MaintenanceInfo();
			string text = context.Request.QueryString["id"];
			string text2;
			if (string.IsNullOrEmpty(context.Request.QueryString["style"]) || context.Request.QueryString["style"] == "false")
			{
				text2 = "1";
			}
			else
			{
				text2 = context.Request.QueryString["style"];
			}
			int repairID;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out repairID))
			{
				this.modelrepair = this.bllrepair.GetModel(repairID);
				if (this.modelrepair != null)
				{
					string text3 = text2;
					if (text3 != null)
					{
						if (!(text3 == "1"))
						{
							if (text3 == "2")
							{
								maintenanceInfo.title = "装 备 报 修 单";
							}
						}
						else
						{
							maintenanceInfo.title = "物 品 报 修 单";
						}
					}
					maintenanceInfo.repairNo = this.modelrepair.RepairNo;
					maintenanceInfo.RepairName = this.modelrepair.RepairName;
					maintenanceInfo.createTime = this.modelrepair.CreateTime.Value.ToShortDateString();
					maintenanceInfo.deptName = this.modelrepair.DeptName;
					maintenanceInfo.baoxiuName = this.modelrepair.UserName;
					maintenanceInfo.jiHuaTime = this.modelrepair.PlanTime.Value.ToShortDateString();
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
					maintenanceInfo.wxResult = CommonEnums.GetGoodRepairStatus_Description(this.modelrepair.Status.ToString());
					if (this.modelrepair.Status != 1)
					{
						if ((this.modelrepair.Status == 2 && this.modelrepair.IsMaintenance) || this.modelrepair.Status == 9)
						{
							if (this.modelrepair.MaintenanceResult)
							{
								maintenanceInfo.wxDescTitle = "维修心得";
							}
							else
							{
								maintenanceInfo.wxDescTitle = "失败原因";
							}
							maintenanceInfo.wxDesc = this.modelrepair.MaintenanceDesc;
						}
					}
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

		// Token: 0x060004AF RID: 1199 RVA: 0x0006D6B4 File Offset: 0x0006B8B4
		private void GetRepairNo(HttpContext context)
		{
			string autoNumber = this.bllrepair.GetAutoNumber("RE", "OA_Goods_Repair", "RepairNo");
			context.Response.Write(autoNumber);
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x0006D6EC File Offset: 0x0006B8EC
		private void RepairGoods(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.Form["id"];
			string s = "";
			string repairName = context.Request.Form["txtName"];
			string s2 = context.Request.Form["txtWuPin"];
			string text2 = context.Request.Form["txtBxUser"];
			string creatorPhone = context.Request.Form["txtPhone"];
			string text3 = context.Request.Form["txtBxDate"];
			string s3 = context.Request.Form["txtJhDate"];
			string repairMarks = context.Request.Form["txtRemark"];
			string text4 = context.Request.Form["rUser"];
			string place = context.Request.Form["txtPlace"];
			string text5 = context.Request.Form["wupinName"];
			string text6 = context.Request.Form["hidRepairId"];
			string text7 = context.Request.Form["hidImgMediaId"];
			string repairImg = context.Request.Form["hidImgList"];
			Guid guid;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out guid))
			{
				try
				{
					Guid guid2 = guid;
					this.model_Membership = this.bll_Membership.GetModel(guid);
					if (this.model_Membership != null)
					{
						if (string.IsNullOrEmpty(text6))
						{
							this.modelrepair = new ECB.API.Model.OA_Goods_Repair();
							string autoNumber = this.bllrepair.GetAutoNumber("RE", "OA_Goods_Repair", "RepairNo");
							this.modelrepair.RepairNo = autoNumber;
							this.modelrepair.CreateUser = guid2;
						}
						else
						{
							this.modelrepair = this.bllrepair.GetModel(int.Parse(text6));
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
						this.modelrepair.PlanTime = new DateTime?(DateTime.Parse(s3));
						this.modelrepair.RepairMarks = repairMarks;
						this.modelrepair.Status = new int?(0);
						this.modelrepair.IsCheck = false;
						this.modelrepair.IsMaintenance = false;
						this.modelrepair.RepairTypeID = new int?(int.Parse(s2));
						this.modelrepair.AreaId = new int?(this.model_Membership.ColumnID);
						this.modelrepair.AreaPath = this.model_Membership.ColumnPath;
						this.modelrepair.Place = place;
						this.modelrepair.TotalCount = new int?(0);
						this.modelrepair.TotalPrice = new decimal?(0m);
						this.modelrepair.RepairImg = repairImg;
						if (string.IsNullOrEmpty(text6))
						{
							int num = this.bllrepair.Add(this.modelrepair);
							if (num > 0)
							{
								text6 = num.ToString();
							}
						}
						else
						{
							bool flag = this.bllrepair.Update(this.modelrepair);
						}
						s = "success";
					}
				}
				catch (Exception ex)
				{
					s = ex.Message;
				}
			}
			context.Response.Write(s);
		}

		// Token: 0x04000231 RID: 561
		private ECB.API.BLL.JC_ClassInfos bll_ClassInfos = new ECB.API.BLL.JC_ClassInfos();

		// Token: 0x04000232 RID: 562
		private ECB.API.Model.JC_ClassInfos model_ClassInfos = new ECB.API.Model.JC_ClassInfos();

		// Token: 0x04000233 RID: 563
		private ECB.API.BLL.aspnet_Membership bll_Membership = new ECB.API.BLL.aspnet_Membership();

		// Token: 0x04000234 RID: 564
		private ECB.API.Model.aspnet_Membership model_Membership = new ECB.API.Model.aspnet_Membership();

		// Token: 0x04000235 RID: 565
		private ECB.API.BLL.OA_Goods_Repair bllrepair = new ECB.API.BLL.OA_Goods_Repair();

		// Token: 0x04000236 RID: 566
		private ECB.API.Model.OA_Goods_Repair modelrepair = new ECB.API.Model.OA_Goods_Repair();

		// Token: 0x04000237 RID: 567
		private ECB.API.BLL.OA_UserInfo bllUserinfo = new ECB.API.BLL.OA_UserInfo();

		// Token: 0x04000238 RID: 568
		private ECB.API.Model.OA_UserInfo modelOa_Userinfo = new ECB.API.Model.OA_UserInfo();

		// Token: 0x04000239 RID: 569
		private ECB.API.BLL.JC_Department bllDept = new ECB.API.BLL.JC_Department();

		// Token: 0x0400023A RID: 570
		private ECB.API.BLL.OA_Goods_RepairType bllreptype = new ECB.API.BLL.OA_Goods_RepairType();

		// Token: 0x0400023B RID: 571
		private Interface bllInterface = new Interface();
	}
}
