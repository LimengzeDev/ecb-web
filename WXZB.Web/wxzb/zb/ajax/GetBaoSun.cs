using System;
using System.Data;
using System.Text;
using System.Web;
using WXZB.BLL;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace WXZB.Web.wxzb.zb.ajax
{
	// Token: 0x02000052 RID: 82
	public class GetBaoSun : IHttpHandler
	{
		// Token: 0x060001E6 RID: 486 RVA: 0x0002185C File Offset: 0x0001FA5C
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			this.EduStageCode = context.Request.QueryString["EduStageCode"];
			this._columnPath = context.Request.QueryString["columnPath"].ToString();
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = text;
				if (text2 != null)
				{
					if (!(text2 == "getSchoolStat"))
					{
						if (!(text2 == "unfold"))
						{
							if (!(text2 == "PackUp"))
							{
								if (text2 == "getAllSchoolStat")
								{
									this.GetAllSchoolStat(context);
								}
							}
							else
							{
								this.GetSchoolStat(context);
							}
						}
						else
						{
							this.unfold(context);
						}
					}
					else
					{
						this.GetSchoolStat(context);
					}
				}
			}
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x0002192C File Offset: 0x0001FB2C
		private void GetSchoolStat(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			DataSet list = this.blltype.GetList(this.GetWhere(context) + " and ParentID=0 and EduStageCode='" + this.EduStageCode + "'");
			if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					int num = 0;
					int num2 = 0;
					DataSet list2 = this.blltype.GetList(" TypePath like '" + dataRow["Id"] + "|%'");
					foreach (object obj2 in list2.Tables[0].Rows)
					{
						DataRow dataRow2 = (DataRow)obj2;
						int recordCount = this.bll_devices.GetRecordCount(string.Concat(new object[]
						{
							" TypeId='",
							dataRow2["Id"],
							"'",
							this.GetStrWhere()
						}));
						num += recordCount;
						int recordCount2 = this.bll_devices.GetRecordCount(string.Concat(new object[]
						{
							" TypeId='",
							dataRow2["Id"],
							"' and DeviceState=4",
							this.GetStrWhere()
						}));
						num2 += recordCount2;
					}
					stringBuilder.Append("<tr>");
					if (list.Tables[0].Rows.Count > 1)
					{
						stringBuilder.Append("<td class=\"scaling\"> </td>");
					}
					else
					{
						stringBuilder.Append("<td class=\"scaling\" style='display:none;'> </td>");
					}
					stringBuilder.Append("<td class=\"typename\">一级类别：" + dataRow["TypeName"].ToString() + "</td>");
					stringBuilder.Append("<td> 原有：" + num.ToString() + "</td>");
					stringBuilder.Append("<td> 已报损：" + num2.ToString() + "</td>");
					stringBuilder.Append("<td></td><td></td><td></td><td></td><td></td><td></td><td></td>");
					stringBuilder.Append("</tr>");
					if (num > 0)
					{
						foreach (object obj3 in list2.Tables[0].Rows)
						{
							DataRow dataRow2 = (DataRow)obj3;
							int recordCount = this.bll_devices.GetRecordCount(string.Concat(new object[]
							{
								" TypeId='",
								dataRow2["Id"],
								"'",
								this.GetStrWhere()
							}));
							int recordCount2 = this.bll_devices.GetRecordCount(string.Concat(new object[]
							{
								" TypeId='",
								dataRow2["Id"],
								"' and DeviceState=4",
								this.GetStrWhere()
							}));
							stringBuilder.Append("<tr>");
							if (recordCount > 0)
							{
								stringBuilder.Append(string.Concat(new string[]
								{
									"<td class=\"scaling\"> <a id='btnscaling' name='",
									dataRow2["Id"].ToString(),
									"' type='unfold' onclick='scaling(",
									dataRow2["Id"].ToString(),
									")'><img src='../css/images/unfold.png' style='height: 30px;display: block;' /></a></td>"
								}));
								stringBuilder.Append("<td class=\"typename\">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;二级类别：" + dataRow2["TypeName"].ToString() + "</td>");
								stringBuilder.Append("<td> 原有：" + recordCount.ToString() + "</td>");
								stringBuilder.Append("<td> 已报损：" + recordCount2.ToString() + "</td>");
								stringBuilder.Append("<td></td><td></td><td></td><td></td><td></td><td></td><td></td>");
								stringBuilder.Append("</tr>");
							}
						}
					}
				}
			}
			else
			{
				stringBuilder.Append("<tr><td colspan=\"10\">未获取到相关信息！</td></tr>");
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x00021E54 File Offset: 0x00020054
		private void unfold(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			DataSet list = this.blltype.GetList(this.GetWhere(context) + " and ParentID=0 and EduStageCode='" + this.EduStageCode + "'");
			if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append("<tr>");
					stringBuilder.Append("<td class=\"scaling\"> </td>");
					stringBuilder.Append("<td class=\"typename\">一级类别：" + dataRow["TypeName"].ToString() + "</td>");
					int num = 0;
					int num2 = 0;
					DataSet list2 = this.blltype.GetList(" TypePath like '" + dataRow["Id"] + "|%'");
					foreach (object obj2 in list2.Tables[0].Rows)
					{
						DataRow dataRow2 = (DataRow)obj2;
						int recordCount = this.bll_devices.GetRecordCount(string.Concat(new object[]
						{
							" TypeId='",
							dataRow2["Id"],
							"'",
							this.GetStrWhere()
						}));
						num += recordCount;
						int recordCount2 = this.bll_devices.GetRecordCount(string.Concat(new object[]
						{
							" TypeId='",
							dataRow2["Id"],
							"' and DeviceState=5",
							this.GetStrWhere()
						}));
						num2 += recordCount2;
					}
					stringBuilder.Append("<td> 原有：" + num.ToString() + "</td>");
					stringBuilder.Append("<td> 已报损：" + num2.ToString() + "</td>");
					stringBuilder.Append("<td></td><td></td><td></td><td></td><td></td><td></td><td></td>");
					stringBuilder.Append("</tr>");
					if (num > 0)
					{
						foreach (object obj3 in list2.Tables[0].Rows)
						{
							DataRow dataRow2 = (DataRow)obj3;
							int recordCount = this.bll_devices.GetRecordCount(string.Concat(new object[]
							{
								" TypeId='",
								dataRow2["Id"],
								"'",
								this.GetStrWhere()
							}));
							int recordCount2 = this.bll_devices.GetRecordCount(string.Concat(new object[]
							{
								" TypeId='",
								dataRow2["Id"],
								"' and DeviceState=4",
								this.GetStrWhere()
							}));
							if (recordCount > 0)
							{
								if (dataRow2["Id"].ToString() == context.Request.QueryString["typeId"].ToString())
								{
									stringBuilder.Append("<tr>");
									stringBuilder.Append(string.Concat(new string[]
									{
										"<td class=\"scaling\"> <a name='",
										dataRow2["Id"].ToString(),
										"' type='PackUp' onclick='scaling(",
										dataRow2["Id"].ToString(),
										")'><img src='../css/images/PackUp.png' id='imgPackUp' style='height: 30px;display: block;' /></a></td>"
									}));
									stringBuilder.Append("<td class=\"typename\">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;二级类别：" + dataRow2["TypeName"].ToString() + "</td>");
									stringBuilder.Append("<td> 原有：" + recordCount.ToString() + "</td>");
									stringBuilder.Append("<td> 已报损：" + recordCount2.ToString() + "</td>");
									stringBuilder.Append("<td></td><td></td><td></td><td></td><td></td><td></td><td></td>");
									stringBuilder.Append("</tr>");
									stringBuilder.Append("<tr style='background-color:#EFF7FF;'>");
									stringBuilder.Append("<td  class=\"scaling\" style='background-color:#fff;'></td><td class=\"typename\">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;装备名称</td><td style='text-align: left;;'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;所属类别</td><td>状态</td><td>设备编号</td><td>品牌</td><td>型号</td><td>单价</td><td>入库时间</td> <td>资金来源</td> <td>维修次数</td>");
									stringBuilder.Append("</tr>");
									DataSet model = GetRecordByPageOrder.GetModel(" ZB_DeviceInfo left JOIN ZB_BrandInfo a ON ModelId=a.Id ", "DeviceName,a.Id as BrandId, BrandName,DeviceCode,DevicePrice,EquipTime,MoneyPlace,MaintenanceNum,case DeviceState when 0 then '正常' when 1 then '停用中' when 2 then '维修中'when 1 then '已修复'when 1 then '已报损'  END as '状态'", " TypeId='" + dataRow2["Id"] + "'", null);
									foreach (object obj4 in model.Tables[0].Rows)
									{
										DataRow dataRow3 = (DataRow)obj4;
										stringBuilder.Append("<tr style='background-color:#EFF7FF; '>");
										stringBuilder.Append("<td  class=\"scaling\" style='background-color:#fff;'></td>");
										stringBuilder.Append("<td class=\"typename\">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + dataRow3["DeviceName"].ToString() + "</td>");
										stringBuilder.Append(string.Concat(new string[]
										{
											"<td class=\"typename\">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;",
											dataRow["TypeName"].ToString(),
											"-",
											dataRow2["TypeName"].ToString(),
											"</td>"
										}));
										stringBuilder.Append("<td>" + dataRow3["状态"].ToString() + "</td>");
										stringBuilder.Append("<td>" + dataRow3["DeviceCode"].ToString() + "</td>");
										string str = "";
										if (!string.IsNullOrEmpty(dataRow3["BrandId"].ToString()) && dataRow3["BrandId"].ToString() != "")
										{
											int num3 = Convert.ToInt32(this.bllbrand.GetModel(Convert.ToInt32(dataRow3["BrandId"].ToString())).ParentID);
											str = this.bllbrand.GetModel("BrandPath='" + num3 + "'").BrandName;
										}
										stringBuilder.Append("<td>" + str + "</td>");
										stringBuilder.Append("<td>" + dataRow3["BrandName"].ToString() + "</td>");
										stringBuilder.Append("<td class=\"money\"> <span>" + dataRow3["DevicePrice"].ToString() + "</span></td>");
										stringBuilder.Append("<td>" + string.Format("{0:D}", dataRow3["EquipTime"]) + "</td> ");
										stringBuilder.Append("<td>" + dataRow3["MoneyPlace"].ToString() + "</td>");
										stringBuilder.Append("<td>" + dataRow3["MaintenanceNum"] + "</td>");
										stringBuilder.Append("</tr>");
									}
								}
								else
								{
									stringBuilder.Append("<tr>");
									stringBuilder.Append(string.Concat(new string[]
									{
										"<td class=\"scaling\"> <a name='",
										dataRow2["Id"].ToString(),
										"' type='unfold' onclick='scaling(",
										dataRow2["Id"].ToString(),
										")'><img src='../css/images/unfold.png' style='height: 30px;display: block;' /></a></td>"
									}));
									stringBuilder.Append("<td class=\"typename\">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;二级类别：<span>" + dataRow2["TypeName"].ToString() + "</span></td>");
									stringBuilder.Append("<td> 原有：" + recordCount.ToString() + "</td>");
									stringBuilder.Append("<td> 已报损：" + recordCount2.ToString() + "</td>");
									stringBuilder.Append("<td></td><td></td><td></td><td></td><td></td><td></td><td></td>");
									stringBuilder.Append("</tr>");
								}
							}
						}
					}
				}
			}
			else
			{
				stringBuilder.Append("<tr><td colspan=\"10\">未获取到相关信息！</td></tr>");
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x000227A8 File Offset: 0x000209A8
		private string GetWhere(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder("1=1");
			if (string.IsNullOrEmpty(this._columnPath) || this._columnPath == "0")
			{
				stringBuilder.Append(" and ColumnPath like '" + this._adminHomePage.modelAreaUser.ColumnPath + "%'");
			}
			else
			{
				stringBuilder.Append(string.Concat(new string[]
				{
					" and ((ColumnId='",
					this._columnPath,
					"' AND IsPublish=0) OR (IsPublish=1 AND ColumnId='",
					this._adminHomePage.modelAreaUser.ColumnPath.Split(new char[]
					{
						'|'
					})[2],
					"'))"
				}));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060001EA RID: 490 RVA: 0x00022880 File Offset: 0x00020A80
		private string GetStrWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("");
			if (string.IsNullOrEmpty(this._columnPath) || this._columnPath == "0")
			{
				stringBuilder.Append(" and ColumnPath like '" + this._adminHomePage.modelAreaUser.ColumnPath + "%'");
			}
			else
			{
				stringBuilder.Append(" and ColumnId=" + this._columnPath);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060001EB RID: 491 RVA: 0x00022910 File Offset: 0x00020B10
		private void GetAllSchoolStat(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			DataSet list = this.blltype.GetList(this.GetWhere(context) + " and ParentID=0 and EduStageCode='" + this.EduStageCode + "'");
			if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					int num = 0;
					int num2 = 0;
					DataSet list2 = this.blltype.GetList(" TypePath like '" + dataRow["Id"] + "|%'");
					foreach (object obj2 in list2.Tables[0].Rows)
					{
						DataRow dataRow2 = (DataRow)obj2;
						int recordCount = this.bll_devices.GetRecordCount(string.Concat(new object[]
						{
							" TypeId='",
							dataRow2["Id"],
							"'",
							this.GetStrWhere()
						}));
						num += recordCount;
						int recordCount2 = this.bll_devices.GetRecordCount(string.Concat(new object[]
						{
							" TypeId='",
							dataRow2["Id"],
							"' and DeviceState=4",
							this.GetStrWhere()
						}));
						num2 += recordCount2;
					}
					stringBuilder.Append("<tr>");
					if (list.Tables[0].Rows.Count > 1)
					{
						stringBuilder.Append("<td class=\"scaling\"> </td>");
					}
					else
					{
						stringBuilder.Append("<td class=\"scaling\" style='display:none;'> </td>");
					}
					stringBuilder.Append("<td class=\"typename\">一级类别：" + dataRow["TypeName"].ToString() + "</td>");
					stringBuilder.Append("<td> 原有：" + num.ToString() + "</td>");
					stringBuilder.Append("<td> 已报损：" + num2.ToString() + "</td>");
					stringBuilder.Append("<td></td><td></td><td></td><td></td><td></td><td></td><td></td>");
					stringBuilder.Append("</tr>");
					if (num > 0)
					{
						foreach (object obj3 in list2.Tables[0].Rows)
						{
							DataRow dataRow2 = (DataRow)obj3;
							int recordCount = this.bll_devices.GetRecordCount(string.Concat(new object[]
							{
								" TypeId='",
								dataRow2["Id"],
								"'",
								this.GetStrWhere()
							}));
							int recordCount2 = this.bll_devices.GetRecordCount(string.Concat(new object[]
							{
								" TypeId='",
								dataRow2["Id"],
								"' and DeviceState=4",
								this.GetStrWhere()
							}));
							stringBuilder.Append("<tr>");
							if (recordCount > 0)
							{
								stringBuilder.Append(string.Concat(new string[]
								{
									"<td class=\"scaling\"> <a name='",
									dataRow2["Id"].ToString(),
									"' onclick='scaling(",
									dataRow2["Id"].ToString(),
									")' type='PackUp' ></a></td>"
								}));
								stringBuilder.Append("<td class=\"typename\">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;二级类别：" + dataRow2["TypeName"].ToString() + "</td>");
								stringBuilder.Append("<td> 原有：" + recordCount.ToString() + "</td>");
								stringBuilder.Append("<td> 已报损：" + recordCount2.ToString() + "</td>");
								stringBuilder.Append("<td></td><td></td><td></td><td></td><td></td><td></td><td></td>");
								stringBuilder.Append("</tr>");
								stringBuilder.Append("<tr style='background-color:#EFF7FF;'>");
								stringBuilder.Append("<td  class=\"scaling\" style='background-color:#fff;'></td><td class=\"typename\">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;装备名称</td><td style='text-align: left;;'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;所属类别</td><td>状态</td><td>设备编号</td><td>品牌</td><td>型号</td><td>单价</td><td>入库时间</td> <td>资金来源</td> <td>维修次数</td>");
								stringBuilder.Append("</tr>");
								DataSet model = GetRecordByPageOrder.GetModel(" ZB_DeviceInfo left JOIN ZB_BrandInfo a ON ModelId=a.Id ", "DeviceName,a.Id as BrandId, BrandName,DeviceCode,DevicePrice,EquipTime,MoneyPlace,MaintenanceNum,case DeviceState when 0 then '正常' when 1 then '停用中' when 2 then '维修中'when 1 then '已修复'when 1 then '已报损'  END as '状态'", " TypeId='" + dataRow2["Id"] + "'", null);
								foreach (object obj4 in model.Tables[0].Rows)
								{
									DataRow dataRow3 = (DataRow)obj4;
									stringBuilder.Append("<tr style='background-color:#EFF7FF; '>");
									stringBuilder.Append("<td  class=\"scaling\" style='background-color:#fff;'></td>");
									stringBuilder.Append("<td class=\"typename\">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + dataRow3["DeviceName"].ToString() + "</td>");
									stringBuilder.Append(string.Concat(new string[]
									{
										"<td class=\"typename\">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;",
										dataRow["TypeName"].ToString(),
										"-",
										dataRow2["TypeName"].ToString(),
										"</td>"
									}));
									stringBuilder.Append("<td>" + dataRow3["状态"].ToString() + "</td>");
									stringBuilder.Append("<td>" + dataRow3["DeviceCode"].ToString() + "</td>");
									string str = "";
									if (!string.IsNullOrEmpty(dataRow3["BrandId"].ToString()) && dataRow3["BrandId"].ToString() != "")
									{
										int num3 = Convert.ToInt32(this.bllbrand.GetModel(Convert.ToInt32(dataRow3["BrandId"].ToString())).ParentID);
										str = this.bllbrand.GetModel("BrandPath='" + num3 + "'").BrandName;
									}
									stringBuilder.Append("<td>" + str + "</td>");
									stringBuilder.Append("<td>" + dataRow3["BrandName"].ToString() + "</td>");
									stringBuilder.Append("<td class=\"money\"> <span>" + dataRow3["DevicePrice"].ToString() + "</span></td>");
									stringBuilder.Append("<td>" + string.Format("{0:D}", dataRow3["EquipTime"]) + "</td> ");
									stringBuilder.Append("<td>" + dataRow3["MoneyPlace"].ToString() + "</td>");
									stringBuilder.Append("<td>" + dataRow3["MaintenanceNum"] + "</td>");
									stringBuilder.Append("</tr>");
								}
							}
						}
					}
				}
			}
			else
			{
				stringBuilder.Append("<tr><td colspan=\"10\">未获取到相关信息！</td></tr>");
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060001EC RID: 492 RVA: 0x00023170 File Offset: 0x00021370
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400048E RID: 1166
		private AdminCommonJC _adminHomePage = new AdminCommonJC();

		// Token: 0x0400048F RID: 1167
		private YunEdu.Model.BM_Areas modelAreas = new YunEdu.Model.BM_Areas();

		// Token: 0x04000490 RID: 1168
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04000491 RID: 1169
		private ZB_DeviceInfo bll_devices = new ZB_DeviceInfo();

		// Token: 0x04000492 RID: 1170
		private ZB_TypeInfo blltype = new ZB_TypeInfo();

		// Token: 0x04000493 RID: 1171
		private ZB_BrandInfo bllbrand = new ZB_BrandInfo();

		// Token: 0x04000494 RID: 1172
		private string EduStageCode;

		// Token: 0x04000495 RID: 1173
		private string _columnPath;
	}
}
