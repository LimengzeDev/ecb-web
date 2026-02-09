using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using HYKQ.Model;
using YunEdu.DBUtility;

namespace HYKQ.BLL
{
	// Token: 0x02000006 RID: 6
	public class HY_Room
	{
		// Token: 0x06000038 RID: 56 RVA: 0x00006628 File Offset: 0x00004828
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from HY_Room");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00006690 File Offset: 0x00004890
		public bool Add(HY_Room model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into HY_Room(");
			stringBuilder.Append("Id,RoomName,RoomAddr,ColumnId,ColumnPath,Creator,CreateTime,OrderId,[Desc])");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@RoomName,@RoomAddr,@ColumnId,@ColumnPath,@Creator,@CreateTime,@OrderId,@Desc)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoomName", SqlDbType.NVarChar, 50),
				new SqlParameter("@RoomAddr", SqlDbType.NVarChar, 100),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@Desc", SqlDbType.NVarChar, -1)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.RoomName;
			array[2].Value = model.RoomAddr;
			array[3].Value = model.ColumnId;
			array[4].Value = model.ColumnPath;
			array[5].Value = model.Creator;
			array[6].Value = model.CreateTime;
			array[7].Value = model.OrderId;
			array[8].Value = model.Desc;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00006840 File Offset: 0x00004A40
		public bool Update(HY_Room model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update HY_Room set ");
			stringBuilder.Append("RoomName=@RoomName,");
			stringBuilder.Append("RoomAddr=@RoomAddr,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("Creator=@Creator,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("OrderId=@OrderId,");
			stringBuilder.Append("[Desc]=@Desc");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RoomName", SqlDbType.NVarChar, 50),
				new SqlParameter("@RoomAddr", SqlDbType.NVarChar, 100),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@Desc", SqlDbType.NVarChar, -1),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.RoomName;
			array[1].Value = model.RoomAddr;
			array[2].Value = model.ColumnId;
			array[3].Value = model.ColumnPath;
			array[4].Value = model.Creator;
			array[5].Value = model.CreateTime;
			array[6].Value = model.OrderId;
			array[7].Value = model.Desc;
			array[8].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00006A38 File Offset: 0x00004C38
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from HY_Room ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00006AB8 File Offset: 0x00004CB8
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from HY_Room ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00006B14 File Offset: 0x00004D14
		public HY_Room GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,RoomName,RoomAddr,ColumnId,ColumnPath,Creator,CreateTime,OrderId,[Desc] from HY_Room ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			HY_Room hy_Room = new HY_Room();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			HY_Room result;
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

		// Token: 0x0600003E RID: 62 RVA: 0x00006BCC File Offset: 0x00004DCC
		public HY_Room DataRowToModel(DataRow row)
		{
			HY_Room hy_Room = new HY_Room();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					hy_Room.Id = new Guid(row["Id"].ToString());
				}
				if (row["RoomName"] != null)
				{
					hy_Room.RoomName = row["RoomName"].ToString();
				}
				if (row["RoomAddr"] != null)
				{
					hy_Room.RoomAddr = row["RoomAddr"].ToString();
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					hy_Room.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					hy_Room.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["Creator"] != null && row["Creator"].ToString() != "")
				{
					hy_Room.Creator = new Guid(row["Creator"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					hy_Room.CreateTime = DateTime.Parse(row["CreateTime"].ToString());
				}
				if (row["OrderId"] != null && row["OrderId"].ToString() != "")
				{
					hy_Room.OrderId = int.Parse(row["OrderId"].ToString());
				}
				if (row["Desc"] != null)
				{
					hy_Room.Desc = row["Desc"].ToString();
				}
			}
			return hy_Room;
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00006E30 File Offset: 0x00005030
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,RoomName,RoomAddr,ColumnId,ColumnPath,Creator,CreateTime,OrderId,[Desc] ");
			stringBuilder.Append(" FROM HY_Room ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00006E98 File Offset: 0x00005098
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,RoomName,RoomAddr,ColumnId,ColumnPath,Creator,CreateTime,OrderId,[Desc] ");
			stringBuilder.Append(" FROM HY_Room ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00006F44 File Offset: 0x00005144
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM HY_Room ");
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

		// Token: 0x06000042 RID: 66 RVA: 0x00006FB8 File Offset: 0x000051B8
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
			stringBuilder.Append(")AS Row, T.*  from HY_Room T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x0000707C File Offset: 0x0000527C
		public bool Exists(Guid Id, string RoomName, int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from HY_Room");
			stringBuilder.Append(" where Id!=@Id and RoomName=@RoomName and ColumnId=@ColumnId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@RoomName", SqlDbType.NVarChar, 50),
				new SqlParameter("@ColumnId", SqlDbType.Int)
			};
			array[0].Value = Id;
			array[1].Value = RoomName;
			array[2].Value = ColumnId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000044 RID: 68 RVA: 0x0000711C File Offset: 0x0000531C
		public DataSet GetList(int Top, string fileName, string tabName, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" " + fileName);
			stringBuilder.Append(" FROM  " + tabName);
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
