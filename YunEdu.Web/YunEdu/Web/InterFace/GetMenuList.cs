using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.SessionState;
using Newtonsoft.Json;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.DBUtility;

namespace YunEdu.Web.InterFace
{
	// Token: 0x020000F8 RID: 248
	public class GetMenuList : IHttpHandler, IRequiresSessionState
	{
		// Token: 0x06000692 RID: 1682 RVA: 0x00090544 File Offset: 0x0008E744
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (context.User.Identity.IsAuthenticated && context.Request.Cookies["UserId"] != null)
			{
				string text = context.Request.Form["type"];
				string a;
				if ((a = text) != null)
				{
					if (!(a == "GetMenuList"))
					{
						return;
					}
					this.GetList(context);
				}
			}
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x000905BC File Offset: 0x0008E7BC
		public void GetList(HttpContext context)
		{
			List<GetMenuList.Menu> list = new List<GetMenuList.Menu>();
			try
			{
				if (context.User.Identity.IsAuthenticated && context.Request.Cookies["UserName"] != null)
				{
					new aspnet_Modules_m();
					string text = context.Request.Form["category"];
					Guid empty = Guid.Empty;
					string text2 = DESEncrypt.Decrypt(context.Request.Form["authorityStr"]);
					if (text.ToLower().Equals("oa"))
					{
						empty = new Guid("A2C551EA-F770-4CDC-83FF-5B9E6D5C866D");
					}
					else if (text.ToLower().Equals("yun"))
					{
						empty = new Guid("03E4BBED-C6F0-44A4-8E39-ED055E26A85F");
					}
					string strWhere = string.Concat(new object[]
					{
						"IsButton=0 AND ModuleDepth=1 AND ModuleType=1 and IsShow=1 and AppId='",
						empty,
						"' and CHARINDEX('|'+ModuleId+'|','",
						text2,
						"')>0"
					});
					DataSet listByVW = GetRecordByPageOrder.GetListByVW("aspnet_Modules_m", 0, "ModuleName,ModuleId", strWhere, "SortId", DbHelperSQL.CommonConnection);
					strWhere = string.Concat(new object[]
					{
						"IsButton=0 AND ModuleDepth=2 AND ModuleType=1 and IsShow=1 and AppId='",
						empty,
						"' and CHARINDEX('|'+ModuleId+'|','",
						text2,
						"')>0"
					});
					DataSet listByVW2 = GetRecordByPageOrder.GetListByVW("aspnet_Modules_m", 0, "ModuleName,ModuleId,ParentModuleId,ModuleUrl,HelpImg,ModuleColor,SUBSTRING( HelpContent,0,19) HelpContent", strWhere, "SortId", DbHelperSQL.CommonConnection);
					if (listByVW != null && listByVW.Tables.Count > 0 && listByVW.Tables[0].Rows.Count > 0)
					{
						foreach (object obj in listByVW.Tables[0].Rows)
						{
							DataRow dataRow = (DataRow)obj;
							GetMenuList.Menu menu = new GetMenuList.Menu();
							menu.MenuId = dataRow["ModuleId"].ToString();
							menu.MenuName = dataRow["ModuleName"].ToString();
							if (listByVW2 != null && listByVW2.Tables.Count > 0 && listByVW2.Tables[0].Rows.Count > 0)
							{
								DataRow[] array = listByVW2.Tables[0].Select("ParentModuleId='" + menu.MenuId + "'");
								if (array != null && array.Length > 0)
								{
									foreach (DataRow dataRow2 in array)
									{
										GetMenuList.SubMenu subMenu = new GetMenuList.SubMenu();
										subMenu.MenuId = dataRow2["ModuleId"].ToString();
										subMenu.MenuName = dataRow2["ModuleName"].ToString();
										if (string.IsNullOrEmpty(dataRow2["HelpImg"].ToString()))
										{
											subMenu.MenuImg = "/admin/images/icons/Helps/default.png";
										}
										else
										{
											subMenu.MenuImg = dataRow2["HelpImg"].ToString();
										}
										subMenu.MenuColor = dataRow2["ModuleColor"].ToString();
										subMenu.MenuDesc = dataRow2["HelpContent"].ToString();
										string text3 = string.Empty;
										if (dataRow2["ModuleUrl"] != null && !string.IsNullOrEmpty(dataRow2["ModuleUrl"].ToString()))
										{
											text3 = dataRow2["ModuleUrl"].ToString();
											int num = text3.IndexOf("?");
											if (num > 0)
											{
												if (num + 1 == text3.Length)
												{
													text3 = string.Concat(new string[]
													{
														text3,
														"MenuId=",
														DESEncrypt.Encrypt(dataRow2["ModuleId"].ToString()),
														"&category=",
														text
													});
												}
												else
												{
													text3 = string.Concat(new string[]
													{
														text3,
														"&MenuId=",
														DESEncrypt.Encrypt(dataRow2["ModuleId"].ToString()),
														"&category=",
														text
													});
												}
											}
											else
											{
												text3 = string.Concat(new string[]
												{
													text3,
													"?MenuId=",
													DESEncrypt.Encrypt(dataRow2["ModuleId"].ToString()),
													"&category=",
													text
												});
											}
										}
										else
										{
											text3 = "#";
										}
										subMenu.MenuUrl = text3;
										menu.SubMenuList.Add(subMenu);
									}
								}
							}
							list.Add(menu);
						}
					}
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				string s = JsonConvert.SerializeObject(list);
				context.Response.Write(s);
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000694 RID: 1684 RVA: 0x00090AFC File Offset: 0x0008ECFC
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x020000F9 RID: 249
		protected class Menu
		{
			// Token: 0x17000046 RID: 70
			// (get) Token: 0x06000696 RID: 1686 RVA: 0x00090B07 File Offset: 0x0008ED07
			// (set) Token: 0x06000697 RID: 1687 RVA: 0x00090B0F File Offset: 0x0008ED0F
			public string MenuName { get; set; }

			// Token: 0x17000047 RID: 71
			// (get) Token: 0x06000698 RID: 1688 RVA: 0x00090B18 File Offset: 0x0008ED18
			// (set) Token: 0x06000699 RID: 1689 RVA: 0x00090B20 File Offset: 0x0008ED20
			public string MenuId { get; set; }

			// Token: 0x04000D01 RID: 3329
			[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
			public List<GetMenuList.SubMenu> SubMenuList = new List<GetMenuList.SubMenu>();
		}

		// Token: 0x020000FA RID: 250
		protected class SubMenu
		{
			// Token: 0x17000048 RID: 72
			// (get) Token: 0x0600069B RID: 1691 RVA: 0x00090B3C File Offset: 0x0008ED3C
			// (set) Token: 0x0600069C RID: 1692 RVA: 0x00090B44 File Offset: 0x0008ED44
			public string MenuName { get; set; }

			// Token: 0x17000049 RID: 73
			// (get) Token: 0x0600069D RID: 1693 RVA: 0x00090B4D File Offset: 0x0008ED4D
			// (set) Token: 0x0600069E RID: 1694 RVA: 0x00090B55 File Offset: 0x0008ED55
			public string MenuId { get; set; }

			// Token: 0x1700004A RID: 74
			// (get) Token: 0x0600069F RID: 1695 RVA: 0x00090B5E File Offset: 0x0008ED5E
			// (set) Token: 0x060006A0 RID: 1696 RVA: 0x00090B66 File Offset: 0x0008ED66
			public string MenuUrl { get; set; }

			// Token: 0x1700004B RID: 75
			// (get) Token: 0x060006A1 RID: 1697 RVA: 0x00090B6F File Offset: 0x0008ED6F
			// (set) Token: 0x060006A2 RID: 1698 RVA: 0x00090B77 File Offset: 0x0008ED77
			public string MenuImg { get; set; }

			// Token: 0x1700004C RID: 76
			// (get) Token: 0x060006A3 RID: 1699 RVA: 0x00090B80 File Offset: 0x0008ED80
			// (set) Token: 0x060006A4 RID: 1700 RVA: 0x00090B88 File Offset: 0x0008ED88
			public string MenuColor { get; set; }

			// Token: 0x1700004D RID: 77
			// (get) Token: 0x060006A5 RID: 1701 RVA: 0x00090B91 File Offset: 0x0008ED91
			// (set) Token: 0x060006A6 RID: 1702 RVA: 0x00090B99 File Offset: 0x0008ED99
			public string MenuDesc { get; set; }
		}
	}
}
