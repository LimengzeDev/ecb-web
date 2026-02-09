using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.DAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x0200007C RID: 124
	public class aspnet_SchemaVersions
	{
		// Token: 0x0600083A RID: 2106 RVA: 0x0001EB5C File Offset: 0x0001DB5C
		public bool Exists(string Feature, string CompatibleSchemaVersion)
		{
			return this.dal.Exists(Feature, CompatibleSchemaVersion);
		}

		// Token: 0x0600083B RID: 2107 RVA: 0x0001EB7B File Offset: 0x0001DB7B
		public void Add(YunEdu.Model.aspnet_SchemaVersions model)
		{
			this.dal.Add(model);
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x0001EB8C File Offset: 0x0001DB8C
		public bool Update(YunEdu.Model.aspnet_SchemaVersions model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x0600083D RID: 2109 RVA: 0x0001EBAC File Offset: 0x0001DBAC
		public bool Delete(string Feature, string CompatibleSchemaVersion)
		{
			return this.dal.Delete(Feature, CompatibleSchemaVersion);
		}

		// Token: 0x0600083E RID: 2110 RVA: 0x0001EBCC File Offset: 0x0001DBCC
		public YunEdu.Model.aspnet_SchemaVersions GetModel(string Feature, string CompatibleSchemaVersion)
		{
			return this.dal.GetModel(Feature, CompatibleSchemaVersion);
		}

		// Token: 0x0600083F RID: 2111 RVA: 0x0001EBEC File Offset: 0x0001DBEC
		public YunEdu.Model.aspnet_SchemaVersions GetModelByCache(string Feature, string CompatibleSchemaVersion)
		{
			string cacheKey = "aspnet_SchemaVersionsModel-" + Feature + CompatibleSchemaVersion;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(Feature, CompatibleSchemaVersion);
					if (obj != null)
					{
						int configInt = ConfigHelper.GetConfigInt("ModelCache");
						DataCache.SetCache(cacheKey, obj, DateTime.Now.AddMinutes((double)configInt), TimeSpan.Zero);
					}
				}
				catch
				{
				}
			}
			return (YunEdu.Model.aspnet_SchemaVersions)obj;
		}

		// Token: 0x06000840 RID: 2112 RVA: 0x0001EC84 File Offset: 0x0001DC84
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x06000841 RID: 2113 RVA: 0x0001ECA4 File Offset: 0x0001DCA4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x0001ECC4 File Offset: 0x0001DCC4
		public List<YunEdu.Model.aspnet_SchemaVersions> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000843 RID: 2115 RVA: 0x0001ECF8 File Offset: 0x0001DCF8
		public List<YunEdu.Model.aspnet_SchemaVersions> DataTableToList(DataTable dt)
		{
			List<YunEdu.Model.aspnet_SchemaVersions> list = new List<YunEdu.Model.aspnet_SchemaVersions>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					YunEdu.Model.aspnet_SchemaVersions aspnet_SchemaVersions = new YunEdu.Model.aspnet_SchemaVersions();
					aspnet_SchemaVersions.Feature = dt.Rows[i]["Feature"].ToString();
					aspnet_SchemaVersions.CompatibleSchemaVersion = dt.Rows[i]["CompatibleSchemaVersion"].ToString();
					if (dt.Rows[i]["IsCurrentVersion"].ToString() != "")
					{
						if (dt.Rows[i]["IsCurrentVersion"].ToString() == "1" || dt.Rows[i]["IsCurrentVersion"].ToString().ToLower() == "true")
						{
							aspnet_SchemaVersions.IsCurrentVersion = true;
						}
						else
						{
							aspnet_SchemaVersions.IsCurrentVersion = false;
						}
					}
					list.Add(aspnet_SchemaVersions);
				}
			}
			return list;
		}

		// Token: 0x06000844 RID: 2116 RVA: 0x0001EE44 File Offset: 0x0001DE44
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0400007B RID: 123
		private readonly YunEdu.DAL.aspnet_SchemaVersions dal = new YunEdu.DAL.aspnet_SchemaVersions();
	}
}
