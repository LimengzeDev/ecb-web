using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using OA.BLL;
using OA.Common;
using OA.Model;
using OA.Modules.Page;
using YunEdu.Authority;
using YunEdu.Common.DEncrypt;

namespace OA.Web.oa.Ajax
{
	// Token: 0x020000C7 RID: 199
	public class getGoodsUserConfig : IHttpHandler
	{
		// Token: 0x06000463 RID: 1123 RVA: 0x000547F4 File Offset: 0x000529F4
		public void ProcessRequest(HttpContext context)
		{
			if (context.Request.QueryString["tp"] != null)
			{
				this._type = context.Request.QueryString["tp"];
			}
			string type;
			if ((type = this._type) != null)
			{
				if (type == "getalluser")
				{
					this.GetAllUser(context);
					return;
				}
				if (!(type == "delrepair_type"))
				{
					return;
				}
				this.DelRepairType(context);
			}
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x00054868 File Offset: 0x00052A68
		private void DelRepairType(HttpContext context)
		{
			string text = "0";
			AdminHomePage.OperateResult operateResult = new AdminHomePage.OperateResult();
			try
			{
				if (!string.IsNullOrEmpty(context.Request.Form["val"]))
				{
					text = "";
					this._idlist = StringPlus.SQLSafe(context.Request.Form["val"]);
					for (int i = 0; i < this._idlist.Split(new char[]
					{
						','
					}).Length; i++)
					{
						string text2 = this._idlist.Split(new char[]
						{
							','
						})[i];
						if (!string.IsNullOrWhiteSpace(text2))
						{
							this.model_godcfg = this.bll_godcfg.GetModel(new Guid(text2));
							if (this.model_godcfg != null)
							{
								this.bll_godcfg.Delete(this.model_godcfg.Id);
								text += "1";
							}
							else
							{
								text += "2";
							}
						}
					}
				}
				if (text == "0")
				{
					operateResult.Result = "操作失败！请重新尝试或刷新页面。";
					operateResult.rType = "error";
				}
				else if (text.Contains("2"))
				{
					operateResult.Result = "部分操作失败！可能是ID不存在。";
					operateResult.rType = "info";
				}
				else
				{
					operateResult.Result = "操作成功！";
					operateResult.rType = "success";
				}
			}
			catch (Exception ex)
			{
				operateResult.rType = "error";
				operateResult.Result = "删除失败:" + ex.Message;
			}
			context.Response.Write(JsonConvert.SerializeObject(operateResult));
			context.Response.End();
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x00054A28 File Offset: 0x00052C28
		private void GetAllUser(HttpContext context)
		{
			string text = context.Request.QueryString["curMenuId"];
			if (context.Request.QueryString["page"] != null)
			{
				this._page = context.Request.QueryString["page"].ToString();
			}
			if (!string.IsNullOrEmpty(context.Request.Form["s"]))
			{
				int.TryParse(context.Request.Form["s"], out this._pageSize);
			}
			AdminHomePage.ModelList modelList = new AdminHomePage.ModelList();
			this.GetStrWhere1(context);
			string text2 = "  OA_Goods_UserConfig d left join UserInfos c on d.UserId = c.UserID ";
			string fieldShow = " d.Id, c.UserNo,c.TName,c.Sex,c.MobilePhone,d.Type";
			this.sb = new StringBuilder();
			foreach (object obj in GetRecordByPageOrder.GetListByPage(text2, this._pageSize, int.Parse(this._page), fieldShow, this._strWhere, "TName").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				string str = string.Empty;
				if (dataRow["MobilePhone"] != null && !string.IsNullOrEmpty(dataRow["MobilePhone"].ToString()))
				{
					str = DESEncrypt.Decrypt(dataRow["MobilePhone"].ToString());
				}
				string userType = Common.GetUserType(dataRow["Type"].ToString());
				try
				{
					this.sb.Append("<tr>");
					this.sb.Append("<td><input name=\"chkItem1\" type=\"checkbox\" class=\"checkboxes\" value=\"" + dataRow["Id"].ToString() + "\" /></td>");
					this.sb.Append("<td>" + dataRow["UserNo"].ToString() + "</td>");
					this.sb.Append("<td>" + userType + "</td>");
					this.sb.Append("<td>" + dataRow["TName"].ToString() + "</td>");
					this.sb.Append("<td>" + dataRow["Sex"].ToString() + "</td>");
					this.sb.Append("<td>" + str + "</td>");
					this.sb.Append(string.Concat(new string[]
					{
						"<td><a href=\"Goods_User_Config_cu.aspx?ctlId=btnEdit&MenuId=",
						text,
						"&id=",
						dataRow["Id"].ToString(),
						"\">修改</a>"
					}));
					this.sb.Append(" | <a href=\"javascript:delbyid('" + dataRow["Id"].ToString() + "');\">删除</a>");
					this.sb.Append("</td>");
					this.sb.Append("</tr>");
				}
				catch (Exception)
				{
				}
			}
			context.Response.Clear();
			modelList.Content = this.sb.ToString();
			modelList.totalCount = GetRecordByPageOrder.GetCount(text2, this._strWhere);
			modelList.totalPages = (modelList.totalCount + this._pageSize - 1) / this._pageSize;
			if (modelList.totalPages == 0)
			{
				modelList.Content = "<tr><td colspan=\"10\">暂无数据</td></tr>";
				modelList.totalCount = 0;
				modelList.totalPages = 1;
			}
			context.Response.Write(JsonConvert.SerializeObject(modelList));
			context.Response.End();
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x00054E0C File Offset: 0x0005300C
		private void GetStrWhere1(HttpContext context)
		{
			this._strWhere = "d.ColumnID =" + this._ac.modelAreaUser.ColumnID;
			string str = "";
			string str2 = "";
			if (!string.IsNullOrEmpty(context.Request.Form["dropType"]) && context.Request.Form["dropType"] != "0")
			{
				string a;
				if ((a = context.Request.Form["droptype"]) != null)
				{
					if (!(a == "1"))
					{
						if (a == "2")
						{
							str = "2";
						}
					}
					else
					{
						str = "1";
					}
				}
			}
			else
			{
				str = "0";
			}
			string a2;
			if (!string.IsNullOrEmpty(context.Request.Form["dropUser"]) && context.Request.Form["dropUser"] != "0" && (a2 = context.Request.Form["dropUser"]) != null)
			{
				if (!(a2 == "1"))
				{
					if (a2 == "2")
					{
						str2 = "2";
					}
				}
				else
				{
					str2 = "1";
				}
			}
			string key;
			if (!string.IsNullOrEmpty(str + str2) && (key = str + str2) != null)
			{
				if (<PrivateImplementationDetails>{EFF51DEA-D16A-405F-8BB7-F0705AEC0A55}.$$method0x6000455-1 == null)
				{
					<PrivateImplementationDetails>{EFF51DEA-D16A-405F-8BB7-F0705AEC0A55}.$$method0x6000455-1 = new Dictionary<string, int>(9)
					{
						{
							"0",
							0
						},
						{
							"1",
							1
						},
						{
							"2",
							2
						},
						{
							"01",
							3
						},
						{
							"02",
							4
						},
						{
							"11",
							5
						},
						{
							"12",
							6
						},
						{
							"21",
							7
						},
						{
							"22",
							8
						}
					};
				}
				int num;
				if (<PrivateImplementationDetails>{EFF51DEA-D16A-405F-8BB7-F0705AEC0A55}.$$method0x6000455-1.TryGetValue(key, out num))
				{
					switch (num)
					{
					case 0:
						this._strWhere = (this._strWhere ?? "");
						return;
					case 1:
						this._strWhere += " and ( type = 11 or type = 12) ";
						return;
					case 2:
						this._strWhere += " and ( type = 21 or type = 22 ) ";
						return;
					case 3:
						this._strWhere += " and  (type = 11 or type = 21 )";
						return;
					case 4:
						this._strWhere += " and ( type = 22 or type = 12 )";
						return;
					case 5:
						this._strWhere += " and type = 11 ";
						return;
					case 6:
						this._strWhere += " and type = 12 ";
						return;
					case 7:
						this._strWhere += " and type = 21 ";
						return;
					case 8:
						this._strWhere += " and type = 22 ";
						break;
					default:
						return;
					}
				}
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000467 RID: 1127 RVA: 0x00055103 File Offset: 0x00053303
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400098E RID: 2446
		private string _type = "";

		// Token: 0x0400098F RID: 2447
		private string _page = "1";

		// Token: 0x04000990 RID: 2448
		private string _idlist = "";

		// Token: 0x04000991 RID: 2449
		private string _strWhere = "1=1";

		// Token: 0x04000992 RID: 2450
		private int _pageSize = 15;

		// Token: 0x04000993 RID: 2451
		private OA.Model.OA_Goods_UserConfig model_godcfg = new OA.Model.OA_Goods_UserConfig();

		// Token: 0x04000994 RID: 2452
		private OA.BLL.OA_Goods_UserConfig bll_godcfg = new OA.BLL.OA_Goods_UserConfig();

		// Token: 0x04000995 RID: 2453
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x04000996 RID: 2454
		private StringBuilder sb = new StringBuilder();
	}
}
