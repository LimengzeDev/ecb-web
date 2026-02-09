using System;
using System.Data;
using System.Web;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Common.DEncrypt;
using ECB.API.Model;
using Newtonsoft.Json;

namespace ECB.API.Web.api.app
{
	// Token: 0x0200000F RID: 15
	public class ecb_auth : IHttpHandler
	{
		// Token: 0x060000C8 RID: 200 RVA: 0x0001245C File Offset: 0x0001065C
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = text;
				if (text2 != null)
				{
					if (!(text2 == "getProjects"))
					{
						if (!(text2 == "getSchools"))
						{
							if (!(text2 == "getAddress"))
							{
								if (!(text2 == "ecbAuth"))
								{
									if (text2 == "validDomain")
									{
										this.ValidDomain(context);
									}
								}
								else
								{
									this.EcbAuth(context);
								}
							}
							else
							{
								this.GetAddress(context);
							}
						}
						else
						{
							this.GetSchools(context);
						}
					}
					else
					{
						this.GetProjects(context);
					}
				}
			}
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00012508 File Offset: 0x00010708
		private void GetProjects(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["userId"];
			Guid userId;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out userId))
			{
				ECB.API.Model.aspnet_Membership model = this.bll_membership.GetModel(userId);
				if (model != null)
				{
					string text2 = this.bll_roles.GetRoleLevel(model.UserId);
					if (text2 == null)
					{
						text2 = "";
					}
					if (text2.Contains(1.ToString()))
					{
						ECB.API.BLL.JC_Config jc_Config = new ECB.API.BLL.JC_Config();
						DataSet projects = jc_Config.GetProjects(model.ColumnPath);
						if (projects != null && projects.Tables.Count > 0 && projects.Tables[0].Rows.Count > 0)
						{
							actionResult.code = true;
							actionResult.data = projects.Tables[0];
						}
						else
						{
							actionResult.code = false;
							actionResult.msg = "未获取到项目列表";
						}
					}
					else
					{
						actionResult.code = false;
						actionResult.msg = "您没有权限";
					}
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "登录信息已失效，请重新登录";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "登录信息已失效，请重新登录";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060000CA RID: 202 RVA: 0x000126A0 File Offset: 0x000108A0
		private void GetSchools(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Guid empty = Guid.Empty;
			string input = context.Request.QueryString["projectId"];
			Guid.TryParse(input, out empty);
			string text = context.Request.QueryString["columnId"];
			string name = DataSecurity.FilteSQLStr(context.Request.QueryString["keyword"]);
			int columnID = 0;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out columnID))
			{
				ECB.API.BLL.BM_Areas bm_Areas = new ECB.API.BLL.BM_Areas();
				ECB.API.Model.BM_Areas model = bm_Areas.GetModel(columnID);
				if (model != null)
				{
					ECB.API.BLL.JC_Config jc_Config = new ECB.API.BLL.JC_Config();
					ECB.API.Model.JC_Config model2 = jc_Config.GetModel(empty);
					string text2 = string.Empty;
					if (model2 != null)
					{
						text2 = model2.SchoolIds;
						if (!string.IsNullOrEmpty(text2))
						{
							text2 += ",";
						}
						text2 += model2.AreaId;
					}
					DataSet areas = bm_Areas.GetAreas(model.ColumnPath, name, text2);
					actionResult.code = true;
					actionResult.data = areas.Tables[0];
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "未获取到数据";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "不正确的参数";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00012824 File Offset: 0x00010A24
		private void GetAddress(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string text = context.Request.QueryString["columnId"];
			string a = context.Request.QueryString["categoryId"];
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out columnId))
			{
				DataSet dataSet = null;
				ECB.API.BLL.ecb_place ecb_place = new ECB.API.BLL.ecb_place();
				if (a == 1.ToString())
				{
					dataSet = ecb_place.GetBindClassList(columnId);
				}
				else if (a == 2.ToString())
				{
					dataSet = ecb_place.GetFunctionRoomList(columnId);
				}
				else if (a == 3.ToString())
				{
					dataSet = ecb_place.GetLouPaiList(columnId);
				}
				if (dataSet != null)
				{
					actionResult.code = true;
					actionResult.data = dataSet.Tables[0];
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "未获取到数据";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "不正确的参数";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00012970 File Offset: 0x00010B70
		private void EcbAuth(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnId"];
			string text2 = context.Request.QueryString["categoryId"];
			string text3 = context.Request.QueryString["addressId"];
			string text4 = context.Request.QueryString["seriaNo"];
			string name = context.Request.QueryString["name"];
			int isTest = 0;
			string s = context.Request.QueryString["isTest"];
			int.TryParse(s, out isTest);
			if (!string.IsNullOrEmpty(text4) && text4 != "null" && !string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text))
			{
				int columnID;
				int.TryParse(text, out columnID);
				ECB.API.BLL.BM_Areas bm_Areas = new ECB.API.BLL.BM_Areas();
				ECB.API.Model.BM_Areas model = bm_Areas.GetModel(columnID);
				if (model != null)
				{
					bool flag = false;
					ECB.API.BLL.ecb_classbrands ecb_classbrands = new ECB.API.BLL.ecb_classbrands();
					ECB.API.Model.ecb_classbrands ecb_classbrands2 = ecb_classbrands.GetModelBySeriaNo(text4);
					if (ecb_classbrands2 != null)
					{
						flag = true;
					}
					else
					{
						ecb_classbrands2 = new ECB.API.Model.ecb_classbrands();
					}
					ecb_classbrands2.ColumnId = new int?(model.ColumnID);
					ecb_classbrands2.ColumnPath = model.ColumnPath;
					ecb_classbrands2.SeriaNo = text4;
					ecb_classbrands2.Name = name;
					ecb_classbrands2.LastEditTime = new DateTime?(DateTime.Now);
					ecb_classbrands2.BrandsType = new int?(int.Parse(text2));
					ecb_classbrands2.IsTest = isTest;
					if (text2 == 1.ToString())
					{
						ecb_classbrands2.PlaceId = (string.IsNullOrEmpty(text3) ? Guid.Empty : new Guid(text3));
						if (ecb_classbrands2.PlaceId != Guid.Empty)
						{
							ECB.API.BLL.JC_ClassInfos jc_ClassInfos = new ECB.API.BLL.JC_ClassInfos();
							ECB.API.Model.JC_ClassInfos classByPlaceId = jc_ClassInfos.GetClassByPlaceId(ecb_classbrands2.PlaceId);
							if (classByPlaceId != null)
							{
								ecb_classbrands2.ClassId = classByPlaceId.ID;
							}
						}
					}
					else if (text2 == 2.ToString() || text2 == 3.ToString())
					{
						ecb_classbrands2.ClassId = Guid.Empty;
						ecb_classbrands2.PlaceId = (string.IsNullOrEmpty(text3) ? Guid.Empty : new Guid(text3));
					}
					if (!flag)
					{
						ecb_classbrands.Add(ecb_classbrands2);
					}
					else
					{
						ecb_classbrands.Update(ecb_classbrands2);
					}
					actionResult.code = true;
					actionResult.msg = "绑定成功";
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "地区信息不正确";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "绑定失败,参数不正确";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00012C6C File Offset: 0x00010E6C
		private void ValidDomain(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			ECB.API.BLL.JC_Config jc_Config = new ECB.API.BLL.JC_Config();
			string text = context.Request.QueryString["domain"];
			text = text.Replace("http://", "").Replace("https://", "");
			if (text.IndexOf("?") >= 0)
			{
				text = text.Substring(0, text.IndexOf("?"));
			}
			if (text.LastIndexOf("/") >= 0)
			{
				text = text.Substring(0, text.IndexOf("/"));
			}
			if (text.IndexOf(":") > -1)
			{
				string text2 = text.Substring(text.IndexOf(":") + 1);
				if (text2.Equals("80"))
				{
					text = text.Substring(0, text.IndexOf(":"));
				}
			}
			text = text.Replace("/", "");
			text = DESEncrypt.Encrypt(text, "Xue@Yun%66");
			ECB.API.Model.JC_Config modelByDomainName = jc_Config.GetModelByDomainName(text);
			if (modelByDomainName != null && modelByDomainName.IsEnabled)
			{
				actionResult.code = true;
			}
			else
			{
				actionResult.code = false;
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000CE RID: 206 RVA: 0x00012DCC File Offset: 0x00010FCC
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000055 RID: 85
		private ECB.API.BLL.aspnet_Membership bll_membership = new ECB.API.BLL.aspnet_Membership();

		// Token: 0x04000056 RID: 86
		private ECB.API.BLL.aspnet_Roles bll_roles = new ECB.API.BLL.aspnet_Roles();
	}
}
