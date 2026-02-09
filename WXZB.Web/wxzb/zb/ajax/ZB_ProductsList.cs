using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using WXZB.BLL;
using WXZB.Common;
using WXZB.Model;
using YunEdu.BLL;
using YunEdu.Model;

namespace WXZB.Web.wxzb.zb.ajax
{
	// Token: 0x02000064 RID: 100
	public class ZB_ProductsList : IHttpHandler
	{
		// Token: 0x06000250 RID: 592 RVA: 0x0002C490 File Offset: 0x0002A690
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			this._type = context.Request.QueryString["type"];
			if (!string.IsNullOrEmpty(this._type))
			{
				this._path = context.Request.QueryString["Path"];
				string type = this._type;
				switch (type)
				{
				case "getBrand":
					this.getBrandData(context);
					break;
				case "getBrandById":
					this.GetBrandById(context);
					break;
				case "getType":
					this.getTypeData(context, "admin");
					break;
				case "getTypeById":
					this.GetTypeById(context);
					break;
				case "getSite":
					this.getSiteData(context);
					break;
				case "getBrandChange":
					this.getBrandChange(context);
					break;
				case "getTypeChange":
					this.getTypeChange(context, "admin");
					break;
				case "getSiteChange":
					this.getSiteChange(context);
					break;
				case "getTypeChangeByProject":
					this.getTypeChange(context, "qy");
					break;
				}
			}
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0002C634 File Offset: 0x0002A834
		private void GetBrandById(HttpContext context)
		{
			int columnID = 0;
			if (int.TryParse(context.Request.QueryString["columnId"], out columnID))
			{
				YunEdu.BLL.BM_Areas bm_Areas = new YunEdu.BLL.BM_Areas();
				YunEdu.Model.BM_Areas model = bm_Areas.GetModel(columnID);
				if (model != null)
				{
					this._path = model.ColumnPath;
					this.getBrandData(context);
				}
			}
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0002C698 File Offset: 0x0002A898
		private void getBrandData(HttpContext context)
		{
			if (!string.IsNullOrEmpty(this._path))
			{
				StringBuilder stringBuilder = new StringBuilder();
				int num = 0;
				List<object> list = new List<object>();
				PorductsListTree porductsListTree = new PorductsListTree();
				this.getTree(porductsListTree, num.ToString(), num.ToString(), "所有品牌", true, "", true);
				list.Add(porductsListTree);
				num++;
				DataTable dataTable = this.bllBrandInfo.GetList("ColumnPath = '" + this._path + "' and ParentID =0").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						PorductsListTree porductsListTree2 = new PorductsListTree();
						this.getTree(porductsListTree2, num.ToString(), porductsListTree.id, dataRow["BrandName"].ToString(), true, dataRow["Id"].ToString(), true);
						list.Add(porductsListTree2);
						num++;
						string str = dataRow["Id"].ToString();
						DataTable dataTable2 = this.bllBrandInfo.GetList("ParentID = '" + str + "'").Tables[0];
						if (dataTable2.Rows.Count > 0)
						{
							foreach (object obj2 in dataTable2.Rows)
							{
								DataRow dataRow2 = (DataRow)obj2;
								PorductsListTree porductsListTree3 = new PorductsListTree();
								this.getTree(porductsListTree3, num.ToString(), porductsListTree2.id, dataRow2["BrandName"].ToString(), false, dataRow2["Id"].ToString(), false);
								list.Add(porductsListTree3);
								num++;
							}
						}
					}
				}
				context.Response.Write(JsonConvert.SerializeObject(list));
			}
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0002C928 File Offset: 0x0002AB28
		private void GetTypeById(HttpContext context)
		{
			int columnID = 0;
			if (int.TryParse(context.Request.QueryString["columnId"], out columnID))
			{
				YunEdu.BLL.BM_Areas bm_Areas = new YunEdu.BLL.BM_Areas();
				YunEdu.Model.BM_Areas model = bm_Areas.GetModel(columnID);
				if (model != null)
				{
					this._path = model.ColumnPath;
					this.getTypeData(context, "admin");
				}
			}
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0002C990 File Offset: 0x0002AB90
		private void getTypeData(HttpContext context, string type)
		{
			if (!string.IsNullOrEmpty(this._path))
			{
				StringBuilder stringBuilder = new StringBuilder();
				int num = 0;
				List<object> list = new List<object>();
				PorductsListTree porductsListTree = new PorductsListTree();
				this.getTree(porductsListTree, num.ToString(), num.ToString(), "所有类型", true, "", true);
				list.Add(porductsListTree);
				num++;
				string[] array = this._path.Split(new string[]
				{
					"|"
				}, StringSplitOptions.RemoveEmptyEntries);
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.Append("1=1");
				if (array.Length == 3)
				{
					if (type == "qy")
					{
						stringBuilder2.Append(" and ColumnId = '" + array[2] + "' and ParentID =0 and IsPublish = '1'");
					}
					else
					{
						stringBuilder2.Append(" and ColumnId = '" + array[2] + "' and ParentID =0 and IsPublish = '0'");
					}
				}
				else if (array.Length > 3)
				{
					stringBuilder2.Append(string.Concat(new string[]
					{
						" and ParentID=0 and  ((ColumnId = '",
						array[2],
						"' and IsPublish = '1') or (ColumnPath = '",
						this._path,
						"'))"
					}));
				}
				if (!string.IsNullOrEmpty(context.Request.QueryString["EduStageCode"]))
				{
					stringBuilder2.Append(" and EduStageCode='" + context.Request.QueryString["EduStageCode"] + "'");
				}
				if (!string.IsNullOrEmpty(array[2]))
				{
					DataTable dataTable = this.bllTypeInfo.GetList(stringBuilder2.ToString()).Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							PorductsListTree porductsListTree2 = new PorductsListTree();
							this.getTree(porductsListTree2, num.ToString(), porductsListTree.id, dataRow["TypeName"].ToString(), true, dataRow["Id"].ToString(), true);
							list.Add(porductsListTree2);
							num++;
							string str = dataRow["Id"].ToString();
							DataTable dataTable2 = this.bllTypeInfo.GetList("ParentID = '" + str + "'").Tables[0];
							if (dataTable2.Rows.Count > 0)
							{
								foreach (object obj2 in dataTable2.Rows)
								{
									DataRow dataRow2 = (DataRow)obj2;
									PorductsListTree porductsListTree3 = new PorductsListTree();
									this.getTree(porductsListTree3, num.ToString(), porductsListTree2.id, dataRow2["TypeName"].ToString(), false, dataRow2["Id"].ToString(), false);
									list.Add(porductsListTree3);
									num++;
								}
							}
						}
					}
				}
				context.Response.Write(JsonConvert.SerializeObject(list));
			}
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0002CD64 File Offset: 0x0002AF64
		private void getBrandChange(HttpContext context)
		{
			YunEdu.BLL.BM_Areas bm_Areas = new YunEdu.BLL.BM_Areas();
			string path = bm_Areas.GetList("ColumnID = '" + this._path + "'").Tables[0].Rows[0]["ColumnPath"].ToString();
			this._path = path;
			this.getBrandData(context);
		}

		// Token: 0x06000256 RID: 598 RVA: 0x0002CDC8 File Offset: 0x0002AFC8
		private void getSiteChange(HttpContext context)
		{
			YunEdu.BLL.BM_Areas bm_Areas = new YunEdu.BLL.BM_Areas();
			string path = bm_Areas.GetList("ColumnID = '" + this._path + "'").Tables[0].Rows[0]["ColumnPath"].ToString();
			this._path = path;
			this.getSiteData(context);
		}

		// Token: 0x06000257 RID: 599 RVA: 0x0002CE2C File Offset: 0x0002B02C
		private void getTypeChange(HttpContext context, string type)
		{
			YunEdu.BLL.BM_Areas bm_Areas = new YunEdu.BLL.BM_Areas();
			string path = bm_Areas.GetList("ColumnID = '" + this._path + "'").Tables[0].Rows[0]["ColumnPath"].ToString();
			this._path = path;
			this.getTypeData(context, type);
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0002CE94 File Offset: 0x0002B094
		private void getSiteData(HttpContext context)
		{
			if (!string.IsNullOrEmpty(this._path))
			{
				StringBuilder stringBuilder = new StringBuilder();
				int num = 0;
				List<object> list = new List<object>();
				PorductsListTree porductsListTree = new PorductsListTree();
				this.getTree(porductsListTree, num.ToString(), num.ToString(), "所有地点", true, "", true);
				list.Add(porductsListTree);
				num++;
				DataTable dataTable = this.bllSiteInfo.GetList("ColumnPath = '" + this._path + "' and ParentID =0").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						PorductsListTree porductsListTree2 = new PorductsListTree();
						this.getTree(porductsListTree2, num.ToString(), porductsListTree.id, dataRow["SiteName"].ToString(), true, "secound", true);
						list.Add(porductsListTree2);
						num++;
						string str = dataRow["Id"].ToString();
						DataTable dataTable2 = this.bllSiteInfo.GetList("ParentID = '" + str + "'").Tables[0];
						if (dataTable2.Rows.Count > 0)
						{
							foreach (object obj2 in dataTable2.Rows)
							{
								DataRow dataRow2 = (DataRow)obj2;
								PorductsListTree porductsListTree3 = new PorductsListTree();
								this.getTree(porductsListTree3, num.ToString(), porductsListTree2.id, dataRow2["SiteName"].ToString(), false, dataRow2["Id"].ToString(), false);
								list.Add(porductsListTree3);
								num++;
							}
						}
					}
				}
				context.Response.Write(JsonConvert.SerializeObject(list));
			}
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0002D118 File Offset: 0x0002B318
		private void getTree(PorductsListTree tree, string id, string pId, string name, bool isParent, string curType, bool open)
		{
			tree.id = id;
			tree.pId = pId;
			tree.name = name;
			tree.isParent = isParent;
			tree.curType = curType;
			tree.open = open;
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600025A RID: 602 RVA: 0x0002D150 File Offset: 0x0002B350
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000524 RID: 1316
		private WXZB.BLL.ZB_BrandInfo bllBrandInfo = new WXZB.BLL.ZB_BrandInfo();

		// Token: 0x04000525 RID: 1317
		private WXZB.Model.ZB_BrandInfo modelBrandInfo = new WXZB.Model.ZB_BrandInfo();

		// Token: 0x04000526 RID: 1318
		private WXZB.BLL.ZB_TypeInfo bllTypeInfo = new WXZB.BLL.ZB_TypeInfo();

		// Token: 0x04000527 RID: 1319
		private WXZB.Model.ZB_TypeInfo modelTypeInfo = new WXZB.Model.ZB_TypeInfo();

		// Token: 0x04000528 RID: 1320
		private WXZB.BLL.ZB_SiteInfo bllSiteInfo = new WXZB.BLL.ZB_SiteInfo();

		// Token: 0x04000529 RID: 1321
		private WXZB.Model.ZB_SiteInfo modelSiteInfo = new WXZB.Model.ZB_SiteInfo();

		// Token: 0x0400052A RID: 1322
		public string _type;

		// Token: 0x0400052B RID: 1323
		public string _path;
	}
}
