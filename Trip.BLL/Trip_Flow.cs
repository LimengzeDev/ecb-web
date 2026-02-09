using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using Trip.Model;
using YunEdu.DBUtility;

namespace Trip.BLL
{
	// Token: 0x02000005 RID: 5
	public class Trip_Flow
	{
		// Token: 0x0600002F RID: 47 RVA: 0x000044CC File Offset: 0x000026CC
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from Trip_Flow");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00004534 File Offset: 0x00002734
		public bool Add(Trip_Flow model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into Trip_Flow(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,Name,IsEnable,CreateTime,LastEditor,LastEditTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@Name,@IsEnable,@CreateTime,@LastEditor,@LastEditTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@Name", SqlDbType.NVarChar, 100),
				new SqlParameter("@IsEnable", SqlDbType.Bit, 1),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@LastEditor", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.Name;
			array[4].Value = model.IsEnable;
			array[5].Value = model.CreateTime;
			array[6].Value = model.LastEditor;
			array[7].Value = model.LastEditTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000046C8 File Offset: 0x000028C8
		public bool Update(Trip_Flow model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update Trip_Flow set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("Name=@Name,");
			stringBuilder.Append("IsEnable=@IsEnable,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("LastEditor=@LastEditor,");
			stringBuilder.Append("LastEditTime=@LastEditTime");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@Name", SqlDbType.NVarChar, 100),
				new SqlParameter("@IsEnable", SqlDbType.Bit, 1),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@LastEditor", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@LastEditTime", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.Name;
			array[3].Value = model.IsEnable;
			array[4].Value = model.CreateTime;
			array[5].Value = model.LastEditor;
			array[6].Value = model.LastEditTime;
			array[7].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00004898 File Offset: 0x00002A98
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Trip_Flow ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00004918 File Offset: 0x00002B18
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from Trip_Flow ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00004974 File Offset: 0x00002B74
		public Trip_Flow GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from Trip_Flow ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			Trip_Flow trip_Flow = new Trip_Flow();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			Trip_Flow result;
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

		// Token: 0x06000035 RID: 53 RVA: 0x00004A2C File Offset: 0x00002C2C
		public Trip_Flow DataRowToModel(DataRow row)
		{
			Trip_Flow trip_Flow = new Trip_Flow();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					trip_Flow.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					trip_Flow.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					trip_Flow.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["Name"] != null)
				{
					trip_Flow.Name = row["Name"].ToString();
				}
				if (row["IsEnable"] != null && row["IsEnable"].ToString() != "")
				{
					if (row["IsEnable"].ToString() == "1" || row["IsEnable"].ToString().ToLower() == "true")
					{
						trip_Flow.IsEnable = true;
					}
					else
					{
						trip_Flow.IsEnable = false;
					}
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					trip_Flow.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["LastEditor"] != null && row["LastEditor"].ToString() != "")
				{
					trip_Flow.LastEditor = new Guid(row["LastEditor"].ToString());
				}
				if (row["LastEditTime"] != null && row["LastEditTime"].ToString() != "")
				{
					trip_Flow.LastEditTime = new DateTime?(DateTime.Parse(row["LastEditTime"].ToString()));
				}
			}
			return trip_Flow;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00004CD8 File Offset: 0x00002ED8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM Trip_Flow ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00004D40 File Offset: 0x00002F40
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM Trip_Flow ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00004DEC File Offset: 0x00002FEC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM Trip_Flow ");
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

		// Token: 0x06000039 RID: 57 RVA: 0x00004E60 File Offset: 0x00003060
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
			stringBuilder.Append(")AS Row, T.*  from Trip_Flow T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00004F24 File Offset: 0x00003124
		public bool DeleteAllByFlowGroup(Guid FlowGroupId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("delete from Trip_Flow where Id=@FlowGroupId;");
			stringBuilder.AppendLine("delete FROM Trip_Flow_list where FlowGroupId=@FlowGroupId;");
			stringBuilder.AppendLine("delete FROM Trip_check_range where FlowGroupId=@FlowGroupId;");
			stringBuilder.AppendLine("delete FROM Trip_check_user where FlowGroupId=@FlowGroupId;");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@FlowGroupId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = FlowGroupId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}
	}
}
