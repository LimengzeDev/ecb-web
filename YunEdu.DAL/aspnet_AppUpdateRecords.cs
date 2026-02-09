using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x02000004 RID: 4
	public class aspnet_AppUpdateRecords
	{
		// Token: 0x0600001C RID: 28 RVA: 0x00003FC4 File Offset: 0x00002FC4
		public bool Exists(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from aspnet_AppUpdateRecords");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x0000402C File Offset: 0x0000302C
		public bool Add(aspnet_AppUpdateRecords model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into aspnet_AppUpdateRecords(");
			stringBuilder.Append("id,AppId,VersionNo,UpdateContent,UpdateTime,UpdateTitle)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@id,@AppId,@VersionNo,@UpdateContent,@UpdateTime,@UpdateTitle)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@VersionNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@UpdateContent", SqlDbType.NVarChar, -1),
				new SqlParameter("@UpdateTime", SqlDbType.DateTime),
				new SqlParameter("@UpdateTitle", SqlDbType.NVarChar, 255)
			};
			array[0].Value = model.id;
			array[1].Value = model.AppId;
			array[2].Value = model.VersionNo;
			array[3].Value = model.UpdateContent;
			array[4].Value = model.UpdateTime;
			array[5].Value = model.UpdateTitle;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00004178 File Offset: 0x00003178
		public bool Update(aspnet_AppUpdateRecords model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update aspnet_AppUpdateRecords set ");
			stringBuilder.Append("AppId=@AppId,");
			stringBuilder.Append("VersionNo=@VersionNo,");
			stringBuilder.Append("UpdateContent=@UpdateContent,");
			stringBuilder.Append("UpdateTime=@UpdateTime,");
			stringBuilder.Append("UpdateTitle=@UpdateTitle");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@VersionNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@UpdateContent", SqlDbType.NVarChar, -1),
				new SqlParameter("@UpdateTime", SqlDbType.DateTime),
				new SqlParameter("@UpdateTitle", SqlDbType.NVarChar, 255),
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.AppId;
			array[1].Value = model.VersionNo;
			array[2].Value = model.UpdateContent;
			array[3].Value = model.UpdateTime;
			array[4].Value = model.UpdateTitle;
			array[5].Value = model.id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000042E8 File Offset: 0x000032E8
		public bool Delete(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from aspnet_AppUpdateRecords ");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00004368 File Offset: 0x00003368
		public bool DeleteList(string idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from aspnet_AppUpdateRecords ");
			stringBuilder.Append(" where id in (" + idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000043C4 File Offset: 0x000033C4
		public aspnet_AppUpdateRecords GetModel(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 id,AppId,VersionNo,UpdateContent,UpdateTime,UpdateTitle from aspnet_AppUpdateRecords ");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			aspnet_AppUpdateRecords aspnet_AppUpdateRecords = new aspnet_AppUpdateRecords();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			aspnet_AppUpdateRecords result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x0000447C File Offset: 0x0000347C
		public aspnet_AppUpdateRecords DataRowToModel(DataRow row)
		{
			aspnet_AppUpdateRecords aspnet_AppUpdateRecords = new aspnet_AppUpdateRecords();
			if (row != null)
			{
				if (row["id"] != null && row["id"].ToString() != "")
				{
					aspnet_AppUpdateRecords.id = new Guid(row["id"].ToString());
				}
				if (row["AppId"] != null && row["AppId"].ToString() != "")
				{
					aspnet_AppUpdateRecords.AppId = new Guid(row["AppId"].ToString());
				}
				if (row["VersionNo"] != null)
				{
					aspnet_AppUpdateRecords.VersionNo = row["VersionNo"].ToString();
				}
				if (row["UpdateContent"] != null)
				{
					aspnet_AppUpdateRecords.UpdateContent = row["UpdateContent"].ToString();
				}
				if (row["UpdateTime"] != null && row["UpdateTime"].ToString() != "")
				{
					aspnet_AppUpdateRecords.UpdateTime = DateTime.Parse(row["UpdateTime"].ToString());
				}
				if (row["UpdateTitle"] != null)
				{
					aspnet_AppUpdateRecords.UpdateTitle = row["UpdateTitle"].ToString();
				}
			}
			return aspnet_AppUpdateRecords;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00004614 File Offset: 0x00003614
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select id,AppId,VersionNo,UpdateContent,UpdateTime,UpdateTitle ");
			stringBuilder.Append(" FROM aspnet_AppUpdateRecords ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000024 RID: 36 RVA: 0x0000467C File Offset: 0x0000367C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" id,AppId,VersionNo,UpdateContent,UpdateTime,UpdateTitle ");
			stringBuilder.Append(" FROM aspnet_AppUpdateRecords ");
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

		// Token: 0x06000025 RID: 37 RVA: 0x00004740 File Offset: 0x00003740
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM aspnet_AppUpdateRecords ");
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

		// Token: 0x06000026 RID: 38 RVA: 0x000047B4 File Offset: 0x000037B4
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
				stringBuilder.Append("order by T.id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from aspnet_AppUpdateRecords T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
