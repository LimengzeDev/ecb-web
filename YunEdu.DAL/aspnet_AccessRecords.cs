using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.DAL
{
	// Token: 0x02000003 RID: 3
	public class aspnet_AccessRecords
	{
		// Token: 0x0600000E RID: 14 RVA: 0x00003264 File Offset: 0x00002264
		public bool Exists(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from aspnet_AccessRecords");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000032CC File Offset: 0x000022CC
		public bool Add(aspnet_AccessRecords model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into aspnet_AccessRecords(");
			stringBuilder.Append("id,ModuleId,AppId,UserId,AccessTime,AccessType,ColumnId,ColumnPath,RoleLevel,FromIP)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@id,@ModuleId,@AppId,@UserId,@AccessTime,@AccessType,@ColumnId,@ColumnPath,@RoleLevel,@FromIP)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AccessTime", SqlDbType.DateTime),
				new SqlParameter("@AccessType", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@RoleLevel", SqlDbType.NVarChar, 50),
				new SqlParameter("@FromIP", SqlDbType.NVarChar, 50)
			};
			array[0].Value = model.id;
			array[1].Value = model.ModuleId;
			array[2].Value = model.AppId;
			array[3].Value = model.UserId;
			array[4].Value = model.AccessTime;
			array[5].Value = model.AccessType;
			array[6].Value = model.ColumnId;
			array[7].Value = model.ColumnPath;
			array[8].Value = model.RoleLevel;
			array[9].Value = model.FromIP;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000034A8 File Offset: 0x000024A8
		public bool Update(aspnet_AccessRecords model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update aspnet_AccessRecords set ");
			stringBuilder.Append("ModuleId=@ModuleId,");
			stringBuilder.Append("AppId=@AppId,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("AccessTime=@AccessTime,");
			stringBuilder.Append("AccessType=@AccessType,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("RoleLevel=@RoleLevel,");
			stringBuilder.Append("FromIP=@FromIP");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ModuleId", SqlDbType.NVarChar, 50),
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AccessTime", SqlDbType.DateTime),
				new SqlParameter("@AccessType", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoleLevel", SqlDbType.NVarChar, 50),
				new SqlParameter("@FromIP", SqlDbType.NVarChar, 50)
			};
			array[0].Value = model.ModuleId;
			array[1].Value = model.AppId;
			array[2].Value = model.UserId;
			array[3].Value = model.AccessTime;
			array[4].Value = model.AccessType;
			array[5].Value = model.ColumnId;
			array[6].Value = model.ColumnPath;
			array[7].Value = model.id;
			array[8].Value = model.RoleLevel;
			array[9].Value = model.FromIP;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000036D8 File Offset: 0x000026D8
		public bool Delete(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from aspnet_AccessRecords ");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00003758 File Offset: 0x00002758
		public bool DeleteList(string idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from aspnet_AccessRecords ");
			stringBuilder.Append(" where id in (" + idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000037B4 File Offset: 0x000027B4
		public aspnet_AccessRecords GetModel(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 id,ModuleId,AppId,UserId,AccessTime,AccessType,ColumnId,ColumnPath,RoleLevel,FromIP from aspnet_AccessRecords ");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			aspnet_AccessRecords aspnet_AccessRecords = new aspnet_AccessRecords();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			aspnet_AccessRecords result;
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

		// Token: 0x06000014 RID: 20 RVA: 0x0000386C File Offset: 0x0000286C
		public aspnet_AccessRecords DataRowToModel(DataRow row)
		{
			aspnet_AccessRecords aspnet_AccessRecords = new aspnet_AccessRecords();
			if (row != null)
			{
				if (row["id"] != null && row["id"].ToString() != "")
				{
					aspnet_AccessRecords.id = new Guid(row["id"].ToString());
				}
				if (row["ModuleId"] != null)
				{
					aspnet_AccessRecords.ModuleId = row["ModuleId"].ToString();
				}
				if (row["AppId"] != null && row["AppId"].ToString() != "")
				{
					aspnet_AccessRecords.AppId = new Guid(row["AppId"].ToString());
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					aspnet_AccessRecords.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["AccessTime"] != null && row["AccessTime"].ToString() != "")
				{
					aspnet_AccessRecords.AccessTime = new DateTime?(DateTime.Parse(row["AccessTime"].ToString()));
				}
				if (row["AccessType"] != null && row["AccessType"].ToString() != "")
				{
					aspnet_AccessRecords.AccessType = new int?(int.Parse(row["AccessType"].ToString()));
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					aspnet_AccessRecords.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					aspnet_AccessRecords.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["RoleLevel"] != null)
				{
					aspnet_AccessRecords.RoleLevel = row["RoleLevel"].ToString();
				}
				if (row["FromIP"] != null)
				{
					aspnet_AccessRecords.FromIP = row["FromIP"].ToString();
				}
			}
			return aspnet_AccessRecords;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00003B30 File Offset: 0x00002B30
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select id,ModuleId,AppId,UserId,AccessTime,AccessType,ColumnId,ColumnPath,RoleLevel,FromIP ");
			stringBuilder.Append(" FROM aspnet_AccessRecords ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00003B98 File Offset: 0x00002B98
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" id,ModuleId,AppId,UserId,AccessTime,AccessType,ColumnId,ColumnPath,RoleLevel,FromIP ");
			stringBuilder.Append(" FROM aspnet_AccessRecords ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00003C44 File Offset: 0x00002C44
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM aspnet_AccessRecords ");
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

		// Token: 0x06000018 RID: 24 RVA: 0x00003CB8 File Offset: 0x00002CB8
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
			stringBuilder.Append(")AS Row, T.*  from aspnet_AccessRecords T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00003D7C File Offset: 0x00002D7C
		public DataSet GetSystemUsage(string columnPath, bool selfOnly, string beginDate, string endDate)
		{
			if (!string.IsNullOrEmpty(beginDate))
			{
				beginDate = DateTime.Parse(beginDate).AddDays(-1.0).ToString("yyyy-MM-dd 23:59:59");
			}
			if (!string.IsNullOrEmpty(endDate))
			{
				endDate = DateTime.Parse(endDate).AddDays(1.0).ToString("yyyy-MM-dd 00:00:00");
			}
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@SelfOnly", SqlDbType.Bit, 1),
				new SqlParameter("@Begin", SqlDbType.NVarChar, 50),
				new SqlParameter("@End", SqlDbType.NVarChar, 50)
			};
			array[0].Value = columnPath;
			array[1].Value = selfOnly;
			array[2].Value = beginDate;
			array[3].Value = endDate;
			return DbHelperSQL.RunProcedure("UP_System_Usage", array, "ds", null);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00003E88 File Offset: 0x00002E88
		public DataSet GetModuleUsage(Guid appId, string columnPath, bool selfOnly, string beginDate, string endDate)
		{
			if (!string.IsNullOrEmpty(beginDate))
			{
				beginDate = DateTime.Parse(beginDate).AddDays(-1.0).ToString("yyyy-MM-dd 23:59:59");
			}
			if (!string.IsNullOrEmpty(endDate))
			{
				endDate = DateTime.Parse(endDate).AddDays(1.0).ToString("yyyy-MM-dd 00:00:00");
			}
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@AppId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@SelfOnly", SqlDbType.Bit, 1),
				new SqlParameter("@Begin", SqlDbType.NVarChar, 50),
				new SqlParameter("@End", SqlDbType.NVarChar, 50)
			};
			array[0].Value = appId;
			array[1].Value = columnPath;
			array[2].Value = selfOnly;
			array[3].Value = beginDate;
			array[4].Value = endDate;
			return DbHelperSQL.RunProcedure("UP_Module_Usage", array, "ds", null);
		}
	}
}
