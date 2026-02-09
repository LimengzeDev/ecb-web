using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000051 RID: 81
	public class xy_app_version
	{
		// Token: 0x0600045C RID: 1116 RVA: 0x0003EF60 File Offset: 0x0003D160
		public bool Exists(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from xy_app_version");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x0003EFC4 File Offset: 0x0003D1C4
		public bool Add(xy_app_version model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into xy_app_version(");
			stringBuilder.Append("id,client,appid,version,title,note,url,releaseTime,ColumnPath)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@id,@client,@appid,@version,@title,@note,@url,@releaseTime,@ColumnPath)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@client", SqlDbType.NVarChar, 50),
				new SqlParameter("@appid", SqlDbType.NVarChar, 50),
				new SqlParameter("@version", SqlDbType.NVarChar, 50),
				new SqlParameter("@title", SqlDbType.NVarChar, 50),
				new SqlParameter("@note", SqlDbType.NVarChar, -1),
				new SqlParameter("@url", SqlDbType.NVarChar, 500),
				new SqlParameter("@releaseTime", SqlDbType.DateTime),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.client;
			array[2].Value = model.appid;
			array[3].Value = model.version;
			array[4].Value = model.title;
			array[5].Value = model.note;
			array[6].Value = model.url;
			array[7].Value = model.releaseTime;
			array[8].Value = model.ColumnPath;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x0003F160 File Offset: 0x0003D360
		public bool Update(xy_app_version model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update xy_app_version set ");
			stringBuilder.Append("client=@client,");
			stringBuilder.Append("appid=@appid,");
			stringBuilder.Append("version=@version,");
			stringBuilder.Append("title=@title,");
			stringBuilder.Append("note=@note,");
			stringBuilder.Append("url=@url,");
			stringBuilder.Append("releaseTime=@releaseTime,");
			stringBuilder.Append("ColumnPath=@ColumnPath");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@client", SqlDbType.NVarChar, 50),
				new SqlParameter("@appid", SqlDbType.NVarChar, 50),
				new SqlParameter("@version", SqlDbType.NVarChar, 50),
				new SqlParameter("@title", SqlDbType.NVarChar, 50),
				new SqlParameter("@note", SqlDbType.NVarChar, -1),
				new SqlParameter("@url", SqlDbType.NVarChar, 500),
				new SqlParameter("@releaseTime", SqlDbType.DateTime),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.client;
			array[1].Value = model.appid;
			array[2].Value = model.version;
			array[3].Value = model.title;
			array[4].Value = model.note;
			array[5].Value = model.url;
			array[6].Value = model.releaseTime;
			array[7].Value = model.ColumnPath;
			array[8].Value = model.id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x0003F344 File Offset: 0x0003D544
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

		// Token: 0x06000460 RID: 1120 RVA: 0x0003F3BC File Offset: 0x0003D5BC
		public bool DeleteList(string idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from xy_app_version ");
			stringBuilder.Append(" where id in (" + idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x0003F414 File Offset: 0x0003D614
		public xy_app_version GetModel(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 id,client,appid,version,title,note,url,releaseTime,ColumnPath from xy_app_version ");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			xy_app_version xy_app_version = new xy_app_version();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			xy_app_version result;
			if (flag)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x0003F4C4 File Offset: 0x0003D6C4
		public xy_app_version DataRowToModel(DataRow row)
		{
			xy_app_version xy_app_version = new xy_app_version();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["id"] != null && row["id"].ToString() != "";
				if (flag2)
				{
					xy_app_version.id = new Guid(row["id"].ToString());
				}
				bool flag3 = row["client"] != null;
				if (flag3)
				{
					xy_app_version.client = row["client"].ToString();
				}
				bool flag4 = row["appid"] != null;
				if (flag4)
				{
					xy_app_version.appid = row["appid"].ToString();
				}
				bool flag5 = row["version"] != null;
				if (flag5)
				{
					xy_app_version.version = row["version"].ToString();
				}
				bool flag6 = row["title"] != null;
				if (flag6)
				{
					xy_app_version.title = row["title"].ToString();
				}
				bool flag7 = row["note"] != null;
				if (flag7)
				{
					xy_app_version.note = row["note"].ToString();
				}
				bool flag8 = row["url"] != null;
				if (flag8)
				{
					xy_app_version.url = row["url"].ToString();
				}
				bool flag9 = row["releaseTime"] != null && row["releaseTime"].ToString() != "";
				if (flag9)
				{
					xy_app_version.releaseTime = new DateTime?(DateTime.Parse(row["releaseTime"].ToString()));
				}
				bool flag10 = row["ColumnPath"] != null;
				if (flag10)
				{
					xy_app_version.ColumnPath = row["ColumnPath"].ToString();
				}
			}
			return xy_app_version;
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x0003F6C4 File Offset: 0x0003D8C4
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select id,client,appid,version,title,note,url,releaseTime,ColumnPath ");
			stringBuilder.Append(" FROM xy_app_version ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x0003F728 File Offset: 0x0003D928
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" id,client,appid,version,title,note,url,releaseTime,ColumnPath ");
			stringBuilder.Append(" FROM xy_app_version ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x0003F7CC File Offset: 0x0003D9CC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM xy_app_version ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			bool flag2 = single == null;
			int result;
			if (flag2)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x0003F83C File Offset: 0x0003DA3C
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			bool flag = !string.IsNullOrEmpty(orderby.Trim());
			if (flag)
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from xy_app_version T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
