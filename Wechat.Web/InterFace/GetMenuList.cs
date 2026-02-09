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

namespace Wechat.Web.InterFace
{
	// Token: 0x02000015 RID: 21
	public class GetMenuList : IHttpHandler, IRequiresSessionState
	{
		// Token: 0x06000057 RID: 87 RVA: 0x0000A588 File Offset: 0x00008788
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (context.User.Identity.IsAuthenticated && context.Request.Cookies["UserId"] != null)
			{
				string text = context.Request.Form["type"];
				string text2 = text;
				if (text2 != null)
				{
					if (text2 == "GetMenuList")
					{
						this.GetList(context);
					}
				}
			}
		}

		// Token: 0x06000058 RID: 88 RVA: 0x0000A614 File Offset: 0x00008814
		public void GetList(HttpContext context)
		{
			List<GetMenuList.Menu> list = new List<GetMenuList.Menu>();
			try
			{
				if (context.User.Identity.IsAuthenticated && context.Request.Cookies["UserName"] != null)
				{
					aspnet_Modules_m aspnet_Modules_m = new aspnet_Modules_m();
					string text = context.Request.Form["category"];
					Guid empty = Guid.Empty;
					string str = DESEncrypt.Decrypt(context.Request.Form["authorityStr"]);
					if (text.ToLower().Equals("oa"))
					{
						empty = new Guid("A2C551EA-F770-4CDC-83FF-5B9E6D5C866D");
					}
					else if (text.ToLower().Equals("yun"))
					{
					}
					string strWhere = "IsButton=0 AND ModuleDepth=1 and IsShow=1 and CHARINDEX('|'+ModuleId+'|','" + str + "')>0";
					DataSet listByVW = GetRecordByPageOrder.GetListByVW("aspnet_Modules_m", 0, "ModuleName,ModuleId", strWhere, "SortId", DbHelperSQL.CommonConnection);
					strWhere = "IsButton=0 AND ModuleDepth=2 AND IsShow=1 and CHARINDEX('|'+ModuleId+'|','" + str + "')>0";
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
										string text2 = string.Empty;
										if (dataRow2["ModuleUrl"] != null && !string.IsNullOrEmpty(dataRow2["ModuleUrl"].ToString()))
										{
											text2 = dataRow2["ModuleUrl"].ToString();
											int num = text2.IndexOf("?");
											if (num > 0)
											{
												if (num + 1 == text2.Length)
												{
													text2 = string.Concat(new string[]
													{
														text2,
														"MenuId=",
														DESEncrypt.Encrypt(dataRow2["ModuleId"].ToString()),
														"&category=",
														text
													});
												}
												else
												{
													text2 = string.Concat(new string[]
													{
														text2,
														"&MenuId=",
														DESEncrypt.Encrypt(dataRow2["ModuleId"].ToString()),
														"&category=",
														text
													});
												}
											}
											else
											{
												text2 = string.Concat(new string[]
												{
													text2,
													"?MenuId=",
													DESEncrypt.Encrypt(dataRow2["ModuleId"].ToString()),
													"&category=",
													text
												});
											}
										}
										else
										{
											text2 = "#";
										}
										subMenu.MenuUrl = text2;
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

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000059 RID: 89 RVA: 0x0000AB8C File Offset: 0x00008D8C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x02000016 RID: 22
		protected class Menu
		{
			// Token: 0x1700000C RID: 12
			// (get) Token: 0x0600005B RID: 91 RVA: 0x0000ABA8 File Offset: 0x00008DA8
			// (set) Token: 0x0600005C RID: 92 RVA: 0x0000ABBF File Offset: 0x00008DBF
			public string MenuName { get; set; }

			// Token: 0x1700000D RID: 13
			// (get) Token: 0x0600005D RID: 93 RVA: 0x0000ABC8 File Offset: 0x00008DC8
			// (set) Token: 0x0600005E RID: 94 RVA: 0x0000ABDF File Offset: 0x00008DDF
			public string MenuId { get; set; }

			// Token: 0x04000065 RID: 101
			[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
			public List<GetMenuList.SubMenu> SubMenuList = new List<GetMenuList.SubMenu>();
		}

		// Token: 0x02000017 RID: 23
		protected class SubMenu
		{
			// Token: 0x1700000E RID: 14
			// (get) Token: 0x06000060 RID: 96 RVA: 0x0000ABFC File Offset: 0x00008DFC
			// (set) Token: 0x06000061 RID: 97 RVA: 0x0000AC13 File Offset: 0x00008E13
			public string MenuName { get; set; }

			// Token: 0x1700000F RID: 15
			// (get) Token: 0x06000062 RID: 98 RVA: 0x0000AC1C File Offset: 0x00008E1C
			// (set) Token: 0x06000063 RID: 99 RVA: 0x0000AC33 File Offset: 0x00008E33
			public string MenuId { get; set; }

			// Token: 0x17000010 RID: 16
			// (get) Token: 0x06000064 RID: 100 RVA: 0x0000AC3C File Offset: 0x00008E3C
			// (set) Token: 0x06000065 RID: 101 RVA: 0x0000AC53 File Offset: 0x00008E53
			public string MenuUrl { get; set; }

			// Token: 0x17000011 RID: 17
			// (get) Token: 0x06000066 RID: 102 RVA: 0x0000AC5C File Offset: 0x00008E5C
			// (set) Token: 0x06000067 RID: 103 RVA: 0x0000AC73 File Offset: 0x00008E73
			public string MenuImg { get; set; }

			// Token: 0x17000012 RID: 18
			// (get) Token: 0x06000068 RID: 104 RVA: 0x0000AC7C File Offset: 0x00008E7C
			// (set) Token: 0x06000069 RID: 105 RVA: 0x0000AC93 File Offset: 0x00008E93
			public string MenuColor { get; set; }

			// Token: 0x17000013 RID: 19
			// (get) Token: 0x0600006A RID: 106 RVA: 0x0000AC9C File Offset: 0x00008E9C
			// (set) Token: 0x0600006B RID: 107 RVA: 0x0000ACB3 File Offset: 0x00008EB3
			public string MenuDesc { get; set; }
		}
	}
}
