using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000090 RID: 144
	public class xy_app_version
	{
		// Token: 0x06000965 RID: 2405 RVA: 0x0009DFF8 File Offset: 0x0009C1F8
		public bool Exists(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from xy_app_version");
			stringBuilder.Append(" where ");
			stringBuilder.Append(" id = @id  ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x0009E06C File Offset: 0x0009C26C
		public bool Add(xy_app_version model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into xy_app_version(");
			stringBuilder.Append("id,client,appid,version,title,note,url,releaseTime");
			stringBuilder.Append(") values (");
			stringBuilder.Append("@id,@client,@appid,@version,@title,@note,@url,@releaseTime");
			stringBuilder.Append(") ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@client", SqlDbType.NVarChar, 50),
				new SqlParameter("@appid", SqlDbType.NVarChar, 50),
				new SqlParameter("@version", SqlDbType.NVarChar, 50),
				new SqlParameter("@title", SqlDbType.NVarChar, 50),
				new SqlParameter("@note", SqlDbType.NVarChar, -1),
				new SqlParameter("@url", SqlDbType.NVarChar, 500),
				new SqlParameter("@releaseTime", SqlDbType.DateTime)
			};
			array[0].Value = model.id;
			array[1].Value = model.client;
			array[2].Value = model.appid;
			array[3].Value = model.version;
			array[4].Value = model.title;
			array[5].Value = model.note;
			array[6].Value = model.url;
			array[7].Value = model.releaseTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000967 RID: 2407 RVA: 0x0009E200 File Offset: 0x0009C400
		public bool Update(xy_app_version model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update xy_app_version set ");
			stringBuilder.Append(" id = @id , ");
			stringBuilder.Append(" client = @client , ");
			stringBuilder.Append(" appid = @appid , ");
			stringBuilder.Append(" version = @version , ");
			stringBuilder.Append(" title = @title , ");
			stringBuilder.Append(" note = @note , ");
			stringBuilder.Append(" url = @url , ");
			stringBuilder.Append(" releaseTime = @releaseTime  ");
			stringBuilder.Append(" where id=@id  ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@client", SqlDbType.NVarChar, 50),
				new SqlParameter("@appid", SqlDbType.NVarChar, 50),
				new SqlParameter("@version", SqlDbType.NVarChar, 50),
				new SqlParameter("@title", SqlDbType.NVarChar, 50),
				new SqlParameter("@note", SqlDbType.NVarChar, -1),
				new SqlParameter("@url", SqlDbType.NVarChar, 500),
				new SqlParameter("@releaseTime", SqlDbType.DateTime)
			};
			array[0].Value = model.id;
			array[1].Value = model.client;
			array[2].Value = model.appid;
			array[3].Value = model.version;
			array[4].Value = model.title;
			array[5].Value = model.note;
			array[6].Value = model.url;
			array[7].Value = model.releaseTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000968 RID: 2408 RVA: 0x0009E3D0 File Offset: 0x0009C5D0
		public bool Delete(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xy_app_version ");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000969 RID: 2409 RVA: 0x0009E450 File Offset: 0x0009C650
		public xy_app_version GetModel(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select id, client, appid, version, title, note, url, releaseTime  ");
			stringBuilder.Append("  from xy_app_version ");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			xy_app_version xy_app_version = new xy_app_version();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			xy_app_version result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["id"].ToString() != "")
				{
					xy_app_version.id = new Guid(dataSet.Tables[0].Rows[0]["id"].ToString());
				}
				xy_app_version.client = dataSet.Tables[0].Rows[0]["client"].ToString();
				xy_app_version.appid = dataSet.Tables[0].Rows[0]["appid"].ToString();
				xy_app_version.version = dataSet.Tables[0].Rows[0]["version"].ToString();
				xy_app_version.title = dataSet.Tables[0].Rows[0]["title"].ToString();
				xy_app_version.note = dataSet.Tables[0].Rows[0]["note"].ToString();
				xy_app_version.url = dataSet.Tables[0].Rows[0]["url"].ToString();
				if (dataSet.Tables[0].Rows[0]["releaseTime"].ToString() != "")
				{
					xy_app_version.releaseTime = DateTime.Parse(dataSet.Tables[0].Rows[0]["releaseTime"].ToString());
				}
				result = xy_app_version;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x0009E6E4 File Offset: 0x0009C8E4
		public xy_app_version GetModel(string appid, string client, int columnid = 1)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select top 1 id, client, appid, version, title, note, url, releaseTime  ");
			stringBuilder.Append("  from xy_app_version ");
			stringBuilder.Append(" where appid=@appid and client=@client and (select ColumnPath+'|'from BM_Areas where ColumnID=@columnid) like ColumnPath+'%' order by len(ColumnPath) desc");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@appid", SqlDbType.NVarChar, 50),
				new SqlParameter("@client", SqlDbType.NVarChar, 50),
				new SqlParameter("@columnid", SqlDbType.Int)
			};
			array[0].Value = appid;
			array[1].Value = client;
			array[2].Value = columnid;
			xy_app_version xy_app_version = new xy_app_version();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			xy_app_version result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				if (dataSet.Tables[0].Rows[0]["id"].ToString() != "")
				{
					xy_app_version.id = new Guid(dataSet.Tables[0].Rows[0]["id"].ToString());
				}
				xy_app_version.client = dataSet.Tables[0].Rows[0]["client"].ToString();
				xy_app_version.appid = dataSet.Tables[0].Rows[0]["appid"].ToString();
				xy_app_version.version = dataSet.Tables[0].Rows[0]["version"].ToString();
				xy_app_version.title = dataSet.Tables[0].Rows[0]["title"].ToString();
				xy_app_version.note = dataSet.Tables[0].Rows[0]["note"].ToString();
				xy_app_version.url = dataSet.Tables[0].Rows[0]["url"].ToString();
				if (dataSet.Tables[0].Rows[0]["releaseTime"].ToString() != "")
				{
					xy_app_version.releaseTime = DateTime.Parse(dataSet.Tables[0].Rows[0]["releaseTime"].ToString());
				}
				result = xy_app_version;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600096B RID: 2411 RVA: 0x0009E9AC File Offset: 0x0009CBAC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM xy_app_version ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600096C RID: 2412 RVA: 0x0009EA14 File Offset: 0x0009CC14
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM xy_app_version ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			if (filedOrder.Trim() != "")
			{
				stringBuilder.Append(" order by " + filedOrder);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600096D RID: 2413 RVA: 0x0009EAD8 File Offset: 0x0009CCD8
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x0600096E RID: 2414 RVA: 0x0009EAF8 File Offset: 0x0009CCF8
		public xy_app_version GetModelByCache(Guid id)
		{
			string cacheKey = "xy_app_versionModel-" + id;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.GetModel(id);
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
			return (xy_app_version)obj;
		}

		// Token: 0x0600096F RID: 2415 RVA: 0x0009EB90 File Offset: 0x0009CD90
		public List<xy_app_version> GetModelList(string strWhere)
		{
			DataSet list = this.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x0009EBBC File Offset: 0x0009CDBC
		public List<xy_app_version> DataTableToList(DataTable dt)
		{
			List<xy_app_version> list = new List<xy_app_version>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					xy_app_version xy_app_version = new xy_app_version();
					if (dt.Rows[i]["id"].ToString() != "")
					{
						xy_app_version.id = new Guid(dt.Rows[i]["id"].ToString());
					}
					xy_app_version.client = dt.Rows[i]["client"].ToString();
					xy_app_version.appid = dt.Rows[i]["appid"].ToString();
					xy_app_version.version = dt.Rows[i]["version"].ToString();
					xy_app_version.title = dt.Rows[i]["title"].ToString();
					xy_app_version.note = dt.Rows[i]["note"].ToString();
					xy_app_version.url = dt.Rows[i]["url"].ToString();
					if (dt.Rows[i]["releaseTime"].ToString() != "")
					{
						xy_app_version.releaseTime = DateTime.Parse(dt.Rows[i]["releaseTime"].ToString());
					}
					list.Add(xy_app_version);
				}
			}
			return list;
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x0009ED98 File Offset: 0x0009CF98
		public xy_app_version DataRowToModel(DataRow row)
		{
			xy_app_version xy_app_version = new xy_app_version();
			if (row != null)
			{
				if (row["id"] != null && row["id"].ToString() != "")
				{
					xy_app_version.id = new Guid(row["id"].ToString());
				}
				xy_app_version.client = row["client"].ToString();
				xy_app_version.appid = row["appid"].ToString();
				xy_app_version.version = row["version"].ToString();
				xy_app_version.title = row["title"].ToString();
				xy_app_version.note = row["note"].ToString();
				xy_app_version.url = row["url"].ToString();
				if (row["releaseTime"] != null && row["releaseTime"].ToString() != "")
				{
					xy_app_version.releaseTime = DateTime.Parse(row["releaseTime"].ToString());
				}
			}
			return xy_app_version;
		}

		// Token: 0x06000972 RID: 2418 RVA: 0x0009EEE8 File Offset: 0x0009D0E8
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM xy_app_version ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			int result;
			if (single == null)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x06000973 RID: 2419 RVA: 0x0009EF5C File Offset: 0x0009D15C
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			if (!string.IsNullOrEmpty(orderby.Trim()))
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from xy_app_version T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000974 RID: 2420 RVA: 0x0009F020 File Offset: 0x0009D220
		public DataSet GetList(int PageSize, int PageIndex, string strWhere)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@tblName", SqlDbType.VarChar, 255),
				new SqlParameter("@fldName", SqlDbType.VarChar, 255),
				new SqlParameter("@PageSize", SqlDbType.Int),
				new SqlParameter("@PageIndex", SqlDbType.Int),
				new SqlParameter("@IsReCount", SqlDbType.Bit),
				new SqlParameter("@OrderType", SqlDbType.Bit),
				new SqlParameter("@strWhere", SqlDbType.VarChar, 1000)
			};
			array[0].Value = "xy_app_version";
			array[1].Value = "id";
			array[2].Value = PageSize;
			array[3].Value = PageIndex;
			array[4].Value = 0;
			array[5].Value = 0;
			array[6].Value = strWhere;
			return DbHelperSQL.RunProcedure("UP_GetListByPage", array, "ds", null);
		}

		// Token: 0x06000975 RID: 2421 RVA: 0x0009F124 File Offset: 0x0009D324
		public DataSet GetList(int PageSize, int PageIndex, string ShowField, string strWhere, string OrderField)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@tblName", SqlDbType.NVarChar, 4000),
				new SqlParameter("@PageSize", SqlDbType.Int),
				new SqlParameter("@PageIndex", SqlDbType.Int),
				new SqlParameter("@ShowField", SqlDbType.NVarChar, 1000),
				new SqlParameter("@OrderField", SqlDbType.NVarChar, 1000),
				new SqlParameter("@strWhere", SqlDbType.NVarChar, 1000)
			};
			array[0].Value = "xy_app_version";
			array[1].Value = PageSize;
			array[2].Value = PageIndex;
			array[3].Value = ShowField;
			array[4].Value = OrderField;
			array[5].Value = strWhere;
			return DbHelperSQL.RunProcedure("UP_GetListByPage", array, "xy_app_version", 3600, null);
		}

		// Token: 0x06000976 RID: 2422 RVA: 0x0009F210 File Offset: 0x0009D410
		public DataSet GetList(string pkFieldName, int PageSize, int PageIndex, string FieldShow, string strWhere, string orderConditon)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@tbName", SqlDbType.NVarChar, 255),
				new SqlParameter("@FieldKey", SqlDbType.NVarChar, 1000),
				new SqlParameter("@PageSize", SqlDbType.Int),
				new SqlParameter("@PageCurrent", SqlDbType.Int),
				new SqlParameter("@FieldShow", SqlDbType.NVarChar, 1000),
				new SqlParameter("@FieldOrder", SqlDbType.NVarChar, 1000),
				new SqlParameter("@Where", SqlDbType.NVarChar, 1000)
			};
			array[0].Value = "xy_app_version";
			array[1].Value = ((pkFieldName == "") ? "id" : pkFieldName);
			array[2].Value = PageSize;
			array[3].Value = PageIndex;
			array[4].Value = FieldShow;
			array[5].Value = orderConditon;
			array[6].Value = strWhere;
			return DbHelperSQL.RunProcedure("UP_GetRecordByPageOrder", array, "xy_app_version", 3600, null);
		}
	}
}
