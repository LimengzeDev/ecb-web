using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using SH.Model;
using YunEdu.DBUtility;

namespace SH.BLL
{
	// Token: 0x02000007 RID: 7
	public class sh_floor
	{
		// Token: 0x0600003A RID: 58 RVA: 0x00004F84 File Offset: 0x00003184
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from sh_floor");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00004FEC File Offset: 0x000031EC
		public bool Add(sh_floor model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into sh_floor(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,BuildingId,Name,RoomCount,OrderId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@BuildingId,@Name,@RoomCount,@OrderId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@BuildingId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Name", SqlDbType.NVarChar, 20),
				new SqlParameter("@RoomCount", SqlDbType.Int, 4),
				new SqlParameter("@OrderId", SqlDbType.Int, 4)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.BuildingId;
			array[4].Value = model.Name;
			array[5].Value = model.RoomCount;
			array[6].Value = model.OrderId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x0000515C File Offset: 0x0000335C
		public bool Update(sh_floor model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update sh_floor set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("BuildingId=@BuildingId,");
			stringBuilder.Append("Name=@Name,");
			stringBuilder.Append("RoomCount=@RoomCount,");
			stringBuilder.Append("OrderId=@OrderId");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@BuildingId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Name", SqlDbType.NVarChar, 20),
				new SqlParameter("@RoomCount", SqlDbType.Int, 4),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.BuildingId;
			array[3].Value = model.Name;
			array[4].Value = model.RoomCount;
			array[5].Value = model.OrderId;
			array[6].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600003D RID: 61 RVA: 0x000052FC File Offset: 0x000034FC
		public bool Delete(Guid Id)
		{
			bool result = false;
			using (SqlConnection sqlConnection = new SqlConnection(DbHelperSQL.Connection[0]))
			{
				sqlConnection.Open();
				using (SqlTransaction sqlTransaction = sqlConnection.BeginTransaction())
				{
					SqlCommand sqlCommand = new SqlCommand();
					try
					{
						SqlParameter[] array = new SqlParameter[]
						{
							new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
						};
						array[0].Value = Id;
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.Append("delete from sh_room where FloorId=@Id");
						Common.PrepareCommand(sqlCommand, sqlConnection, sqlTransaction, stringBuilder.ToString(), array);
						sqlCommand.ExecuteNonQuery();
						stringBuilder.Clear();
						stringBuilder.Append("delete from sh_floor where Id=@Id");
						Common.PrepareCommand(sqlCommand, sqlConnection, sqlTransaction, stringBuilder.ToString(), array);
						sqlCommand.ExecuteNonQuery();
						sqlTransaction.Commit();
						result = true;
					}
					catch (Exception)
					{
						sqlTransaction.Rollback();
						result = false;
					}
				}
			}
			return result;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00005430 File Offset: 0x00003630
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from sh_floor ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600003F RID: 63 RVA: 0x0000548C File Offset: 0x0000368C
		public sh_floor GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,BuildingId,Name,RoomCount,OrderId from sh_floor ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			sh_floor sh_floor = new sh_floor();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			sh_floor result;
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

		// Token: 0x06000040 RID: 64 RVA: 0x00005544 File Offset: 0x00003744
		public sh_floor DataRowToModel(DataRow row)
		{
			sh_floor sh_floor = new sh_floor();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					sh_floor.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					sh_floor.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					sh_floor.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["BuildingId"] != null && row["BuildingId"].ToString() != "")
				{
					sh_floor.BuildingId = new Guid(row["BuildingId"].ToString());
				}
				if (row["Name"] != null)
				{
					sh_floor.Name = row["Name"].ToString();
				}
				if (row["RoomCount"] != null && row["RoomCount"].ToString() != "")
				{
					sh_floor.RoomCount = int.Parse(row["RoomCount"].ToString());
				}
				if (row["OrderId"] != null && row["OrderId"].ToString() != "")
				{
					sh_floor.OrderId = int.Parse(row["OrderId"].ToString());
				}
			}
			return sh_floor;
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00005750 File Offset: 0x00003950
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,BuildingId,Name,RoomCount,OrderId ");
			stringBuilder.Append(" FROM sh_floor ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000057B8 File Offset: 0x000039B8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,BuildingId,Name,RoomCount,OrderId ");
			stringBuilder.Append(" FROM sh_floor ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00005864 File Offset: 0x00003A64
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM sh_floor ");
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

		// Token: 0x06000044 RID: 68 RVA: 0x000058D8 File Offset: 0x00003AD8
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
			stringBuilder.Append(")AS Row, T.*  from sh_floor T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x0000599C File Offset: 0x00003B9C
		public DataSet GetListByBuildingId(Guid buildingId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,BuildingId,Name,RoomCount,OrderId ");
			stringBuilder.Append(" FROM sh_floor where BuildingId=@BuildingId order by OrderId,Name");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@BuildingId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = buildingId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00005A04 File Offset: 0x00003C04
		public int GetRecordCount(Guid buildingId, string name)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM sh_floor ");
			stringBuilder.Append(" where buildingId=@BuildingId and Name=@Name");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@BuildingId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50)
			};
			array[0].Value = buildingId;
			array[1].Value = name;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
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

		// Token: 0x06000047 RID: 71 RVA: 0x00005AA4 File Offset: 0x00003CA4
		public bool Add(sh_floor model, int studentRoomNum, int teacherRoomNum, int roomStart, int roomBed)
		{
			bool result = false;
			using (SqlConnection sqlConnection = new SqlConnection(DbHelperSQL.Connection[0]))
			{
				sqlConnection.Open();
				using (SqlTransaction sqlTransaction = sqlConnection.BeginTransaction())
				{
					SqlCommand sqlCommand = new SqlCommand();
					try
					{
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.Append("insert into sh_floor(");
						stringBuilder.Append("Id,ColumnId,ColumnPath,BuildingId,Name,RoomCount,OrderId)");
						stringBuilder.Append(" values (");
						stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@BuildingId,@Name,@RoomCount,@OrderId)");
						SqlParameter[] array = new SqlParameter[]
						{
							new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
							new SqlParameter("@ColumnId", SqlDbType.Int, 4),
							new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
							new SqlParameter("@BuildingId", SqlDbType.UniqueIdentifier, 16),
							new SqlParameter("@Name", SqlDbType.NVarChar, 20),
							new SqlParameter("@RoomCount", SqlDbType.Int, 4),
							new SqlParameter("@OrderId", SqlDbType.Int, 4)
						};
						array[0].Value = model.Id;
						array[1].Value = model.ColumnId;
						array[2].Value = model.ColumnPath;
						array[3].Value = model.BuildingId;
						array[4].Value = model.Name;
						array[5].Value = model.RoomCount;
						array[6].Value = model.OrderId;
						Common.PrepareCommand(sqlCommand, sqlConnection, sqlTransaction, stringBuilder.ToString(), array);
						sqlCommand.ExecuteNonQuery();
						stringBuilder.Clear();
						int num = studentRoomNum + teacherRoomNum;
						if (num > 0)
						{
							for (int i = 0; i < num; i++)
							{
								stringBuilder.Clear();
								stringBuilder.Append("insert into sh_room(");
								stringBuilder.Append("Id,ColumnId,ColumnPath,BuildingId,FloorId,Name,Chatacter,BedCount,HaveLivedCount,OrderId)");
								stringBuilder.Append(" values (");
								stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@BuildingId,@FloorId,@Name,@Chatacter,@BedCount,@HaveLivedCount,@OrderId)");
								SqlParameter[] array2 = new SqlParameter[]
								{
									new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@ColumnId", SqlDbType.Int, 4),
									new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
									new SqlParameter("@BuildingId", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@FloorId", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@Name", SqlDbType.NVarChar, 20),
									new SqlParameter("@Chatacter", SqlDbType.NVarChar, 1),
									new SqlParameter("@BedCount", SqlDbType.Int, 4),
									new SqlParameter("@HaveLivedCount", SqlDbType.Int, 4),
									new SqlParameter("@OrderId", SqlDbType.Int, 4)
								};
								array2[0].Value = Guid.NewGuid();
								array2[1].Value = model.ColumnId;
								array2[2].Value = model.ColumnPath;
								array2[3].Value = model.BuildingId;
								array2[4].Value = model.Id;
								array2[5].Value = roomStart.ToString();
								array2[6].Value = ((i < studentRoomNum) ? "1" : "2");
								array2[7].Value = roomBed;
								array2[8].Value = 0;
								array2[9].Value = 99;
								Common.PrepareCommand(sqlCommand, sqlConnection, sqlTransaction, stringBuilder.ToString(), array2);
								sqlCommand.ExecuteNonQuery();
								roomStart++;
							}
						}
						sqlTransaction.Commit();
						result = true;
					}
					catch (Exception)
					{
						sqlTransaction.Rollback();
						result = false;
					}
				}
			}
			return result;
		}
	}
}
