using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using SH.Model;
using YunEdu.DBUtility;

namespace SH.BLL
{
	// Token: 0x02000008 RID: 8
	public class sh_room
	{
		// Token: 0x06000049 RID: 73 RVA: 0x00005EF8 File Offset: 0x000040F8
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from sh_room");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00005F60 File Offset: 0x00004160
		public bool Add(sh_room model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into sh_room(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,BuildingId,FloorId,Name,Chatacter,BedCount,HaveLivedCount,OrderId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@BuildingId,@FloorId,@Name,@Chatacter,@BedCount,@HaveLivedCount,@OrderId)");
			SqlParameter[] array = new SqlParameter[]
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
			array[0].Value = model.Id;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.BuildingId;
			array[4].Value = model.FloorId;
			array[5].Value = model.Name;
			array[6].Value = model.Chatacter;
			array[7].Value = model.BedCount;
			array[8].Value = model.HaveLivedCount;
			array[9].Value = model.OrderId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600004B RID: 75 RVA: 0x0000613C File Offset: 0x0000433C
		public bool Update(sh_room model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update sh_room set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("BuildingId=@BuildingId,");
			stringBuilder.Append("FloorId=@FloorId,");
			stringBuilder.Append("Name=@Name,");
			stringBuilder.Append("Chatacter=@Chatacter,");
			stringBuilder.Append("BedCount=@BedCount,");
			stringBuilder.Append("HaveLivedCount=@HaveLivedCount,");
			stringBuilder.Append("OrderId=@OrderId");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@BuildingId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FloorId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Name", SqlDbType.NVarChar, 20),
				new SqlParameter("@Chatacter", SqlDbType.NVarChar, 1),
				new SqlParameter("@BedCount", SqlDbType.Int, 4),
				new SqlParameter("@HaveLivedCount", SqlDbType.Int, 4),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.BuildingId;
			array[3].Value = model.FloorId;
			array[4].Value = model.Name;
			array[5].Value = model.Chatacter;
			array[6].Value = model.BedCount;
			array[7].Value = model.HaveLivedCount;
			array[8].Value = model.OrderId;
			array[9].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600004C RID: 76 RVA: 0x0000636C File Offset: 0x0000456C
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
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.Append("delete from sh_users ");
						stringBuilder.Append(" where RoomId=@RoomId ");
						SqlParameter[] array = new SqlParameter[]
						{
							new SqlParameter("@RoomId", SqlDbType.UniqueIdentifier, 16)
						};
						array[0].Value = Id;
						Common.PrepareCommand(sqlCommand, sqlConnection, sqlTransaction, stringBuilder.ToString(), array);
						sqlCommand.ExecuteNonQuery();
						stringBuilder.Clear();
						stringBuilder.Append("delete from sh_room ");
						stringBuilder.Append(" where Id=@Id ");
						SqlParameter[] array2 = new SqlParameter[]
						{
							new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
						};
						array2[0].Value = Id;
						Common.PrepareCommand(sqlCommand, sqlConnection, sqlTransaction, stringBuilder.ToString(), array2);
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

		// Token: 0x0600004D RID: 77 RVA: 0x0000650C File Offset: 0x0000470C
		public sh_room GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,BuildingId,FloorId,Name,Chatacter,BedCount,HaveLivedCount,OrderId from sh_room ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			sh_room sh_room = new sh_room();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			sh_room result;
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

		// Token: 0x0600004E RID: 78 RVA: 0x000065C4 File Offset: 0x000047C4
		public sh_room DataRowToModel(DataRow row)
		{
			sh_room sh_room = new sh_room();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					sh_room.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					sh_room.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					sh_room.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["BuildingId"] != null && row["BuildingId"].ToString() != "")
				{
					sh_room.BuildingId = new Guid(row["BuildingId"].ToString());
				}
				if (row["FloorId"] != null && row["FloorId"].ToString() != "")
				{
					sh_room.FloorId = new Guid(row["FloorId"].ToString());
				}
				if (row["Name"] != null)
				{
					sh_room.Name = row["Name"].ToString();
				}
				if (row["Chatacter"] != null)
				{
					sh_room.Chatacter = row["Chatacter"].ToString();
				}
				if (row["BedCount"] != null && row["BedCount"].ToString() != "")
				{
					sh_room.BedCount = int.Parse(row["BedCount"].ToString());
				}
				if (row["HaveLivedCount"] != null && row["HaveLivedCount"].ToString() != "")
				{
					sh_room.HaveLivedCount = int.Parse(row["HaveLivedCount"].ToString());
				}
				if (row["OrderId"] != null && row["OrderId"].ToString() != "")
				{
					sh_room.OrderId = new int?(int.Parse(row["OrderId"].ToString()));
				}
			}
			return sh_room;
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000068A0 File Offset: 0x00004AA0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,BuildingId,FloorId,Name,Chatacter,BedCount,HaveLivedCount,OrderId ");
			stringBuilder.Append(" FROM sh_room ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00006908 File Offset: 0x00004B08
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,BuildingId,FloorId,Name,Chatacter,BedCount,HaveLivedCount,OrderId ");
			stringBuilder.Append(" FROM sh_room ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x000069B4 File Offset: 0x00004BB4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM sh_room ");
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

		// Token: 0x06000052 RID: 82 RVA: 0x00006A28 File Offset: 0x00004C28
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
			stringBuilder.Append(")AS Row, T.*  from sh_room T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00006AEC File Offset: 0x00004CEC
		public int GetRecordCount(Guid buildingId, string name)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM sh_room ");
			stringBuilder.Append(" where BuildingId=@BuildingId and Name=@Name");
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

		// Token: 0x06000054 RID: 84 RVA: 0x00006B8C File Offset: 0x00004D8C
		public int HasLived(Guid floorId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT COUNT(*) FROM sh_users a LEFT JOIN  dbo.sh_room b ON a.RoomId=b.Id WHERE FloorId=@FloorId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@FloorId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = floorId;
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

		// Token: 0x06000055 RID: 85 RVA: 0x00006C04 File Offset: 0x00004E04
		public sh_room GetModel(Guid buildingId, string name)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select top 1 * FROM sh_room ");
			stringBuilder.Append(" where BuildingId=@BuildingId and Name=@Name");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@BuildingId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50)
			};
			array[0].Value = buildingId;
			array[1].Value = name;
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			sh_room result;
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

		// Token: 0x06000056 RID: 86 RVA: 0x00006EF4 File Offset: 0x000050F4
		public Dictionary<string, object> GetRoomList(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,BuildingId,FloorId,Name,Chatacter,BedCount,HaveLivedCount,OrderId from sh_room ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			sh_room sh_room = new sh_room();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			Dictionary<string, object> result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				sh_room = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
				dictionary.Add("Id", sh_room.Id);
				dictionary.Add("ColumnId", sh_room.ColumnId);
				dictionary.Add("ColumnPath", sh_room.ColumnPath);
				dictionary.Add("BuildingId", sh_room.BuildingId);
				dictionary.Add("FloorId", sh_room.FloorId);
				dictionary.Add("Name", sh_room.Name);
				dictionary.Add("Chatacter", sh_room.Chatacter);
				dictionary.Add("BedCount", sh_room.BedCount);
				dictionary.Add("HaveLivedCount", sh_room.HaveLivedCount);
				dictionary.Add("OrderId", sh_room.OrderId);
				sh_users sh_users = new sh_users();
				DataSet list = sh_users.GetList(sh_room.Chatacter, Id);
				List<object> list2 = new List<object>();
				if (list.Tables[0].Rows.Count > 0)
				{
					foreach (object obj in list.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						list2.Add(new
						{
							CName = dataRow["CName"].ToString(),
							UserId = dataRow["UserId"].ToString(),
							IsLeader = dataRow["IsLeader"].ToString().ToLower(),
							Other = dataRow["other"]
						});
					}
				}
				dictionary.Add("Users", list2);
				result = dictionary;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x000071A0 File Offset: 0x000053A0
		public DataSet GetListByFloorId(Guid floorId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,BuildingId,FloorId,Name,Chatacter,BedCount,HaveLivedCount,OrderId ");
			stringBuilder.Append(" FROM sh_room where FloorId=@FloorId order by OrderId,Name");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@FloorId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = floorId;
			return DbHelperSQL.Query(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00007208 File Offset: 0x00005408
		public List<sh_room> DataTableToList(DataTable dt)
		{
			List<sh_room> list = new List<sh_room>();
			if (dt != null && dt.Rows.Count > 0)
			{
				for (int i = 0; i < dt.Rows.Count; i++)
				{
					DataRow dataRow = dt.Rows[i];
					sh_room sh_room = new sh_room();
					if (dataRow["Id"] != null && dataRow["Id"].ToString() != "")
					{
						sh_room.Id = new Guid(dataRow["Id"].ToString());
					}
					if (dataRow["ColumnId"] != null && dataRow["ColumnId"].ToString() != "")
					{
						sh_room.ColumnId = int.Parse(dataRow["ColumnId"].ToString());
					}
					if (dataRow["ColumnPath"] != null)
					{
						sh_room.ColumnPath = dataRow["ColumnPath"].ToString();
					}
					if (dataRow["BuildingId"] != null && dataRow["BuildingId"].ToString() != "")
					{
						sh_room.BuildingId = new Guid(dataRow["BuildingId"].ToString());
					}
					if (dataRow["FloorId"] != null && dataRow["FloorId"].ToString() != "")
					{
						sh_room.FloorId = new Guid(dataRow["FloorId"].ToString());
					}
					if (dataRow["Name"] != null)
					{
						sh_room.Name = dataRow["Name"].ToString();
					}
					if (dataRow["Chatacter"] != null)
					{
						sh_room.Chatacter = dataRow["Chatacter"].ToString();
					}
					if (dataRow["BedCount"] != null && dataRow["BedCount"].ToString() != "")
					{
						sh_room.BedCount = int.Parse(dataRow["BedCount"].ToString());
					}
					if (dataRow["HaveLivedCount"] != null && dataRow["HaveLivedCount"].ToString() != "")
					{
						sh_room.HaveLivedCount = int.Parse(dataRow["HaveLivedCount"].ToString());
					}
					if (dataRow["OrderId"] != null && dataRow["OrderId"].ToString() != "")
					{
						sh_room.OrderId = new int?(int.Parse(dataRow["OrderId"].ToString()));
					}
					list.Add(sh_room);
				}
			}
			return list;
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00007550 File Offset: 0x00005750
		public bool Add(sh_room room, List<sh_users> sh_users)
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
						stringBuilder.Append("insert into sh_room(");
						stringBuilder.Append("Id,ColumnId,ColumnPath,BuildingId,FloorId,Name,Chatacter,BedCount,HaveLivedCount,OrderId)");
						stringBuilder.Append(" values (");
						stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@BuildingId,@FloorId,@Name,@Chatacter,@BedCount,@HaveLivedCount,@OrderId)");
						SqlParameter[] array = new SqlParameter[]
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
						array[0].Value = room.Id;
						array[1].Value = room.ColumnId;
						array[2].Value = room.ColumnPath;
						array[3].Value = room.BuildingId;
						array[4].Value = room.FloorId;
						array[5].Value = room.Name;
						array[6].Value = room.Chatacter;
						array[7].Value = room.BedCount;
						array[8].Value = room.HaveLivedCount;
						array[9].Value = room.OrderId;
						Common.PrepareCommand(sqlCommand, sqlConnection, sqlTransaction, stringBuilder.ToString(), array);
						sqlCommand.ExecuteNonQuery();
						stringBuilder.Clear();
						if (sh_users.Count > 0)
						{
							foreach (sh_users sh_users2 in sh_users)
							{
								stringBuilder.Clear();
								stringBuilder.Append("insert into sh_users(");
								stringBuilder.Append("Id,ColumnId,ColumnPath,RoomId,UserId,IsLeader)");
								stringBuilder.Append(" values (");
								stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@RoomId,@UserId,@IsLeader)");
								SqlParameter[] array2 = new SqlParameter[]
								{
									new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@ColumnId", SqlDbType.Int, 4),
									new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
									new SqlParameter("@RoomId", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@IsLeader", SqlDbType.Bit, 1)
								};
								array2[0].Value = Guid.NewGuid();
								array2[1].Value = sh_users2.ColumnId;
								array2[2].Value = sh_users2.ColumnPath;
								array2[3].Value = sh_users2.RoomId;
								array2[4].Value = sh_users2.UserId;
								array2[5].Value = sh_users2.IsLeader;
								Common.PrepareCommand(sqlCommand, sqlConnection, sqlTransaction, stringBuilder.ToString(), array2);
								sqlCommand.ExecuteNonQuery();
								if (room.Chatacter == "1")
								{
									stringBuilder.Clear();
									stringBuilder.Append("UPDATE dbo.JC_StudentInfos SET AttendSchoolCode='2' WHERE ID=@UserId");
									SqlParameter[] array3 = new SqlParameter[]
									{
										new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
									};
									array3[0].Value = sh_users2.UserId;
									Common.PrepareCommand(sqlCommand, sqlConnection, sqlTransaction, stringBuilder.ToString(), array3);
									sqlCommand.ExecuteNonQuery();
								}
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

		// Token: 0x0600005A RID: 90 RVA: 0x00007A24 File Offset: 0x00005C24
		public bool Update(sh_room room, List<sh_users> sh_users)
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
						stringBuilder.Append("update sh_room set ");
						stringBuilder.Append("ColumnId=@ColumnId,");
						stringBuilder.Append("ColumnPath=@ColumnPath,");
						stringBuilder.Append("BuildingId=@BuildingId,");
						stringBuilder.Append("FloorId=@FloorId,");
						stringBuilder.Append("Name=@Name,");
						stringBuilder.Append("Chatacter=@Chatacter,");
						stringBuilder.Append("BedCount=@BedCount,");
						stringBuilder.Append("HaveLivedCount=@HaveLivedCount,");
						stringBuilder.Append("OrderId=@OrderId");
						stringBuilder.Append(" where Id=@Id ");
						SqlParameter[] array = new SqlParameter[]
						{
							new SqlParameter("@ColumnId", SqlDbType.Int, 4),
							new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
							new SqlParameter("@BuildingId", SqlDbType.UniqueIdentifier, 16),
							new SqlParameter("@FloorId", SqlDbType.UniqueIdentifier, 16),
							new SqlParameter("@Name", SqlDbType.NVarChar, 20),
							new SqlParameter("@Chatacter", SqlDbType.NVarChar, 1),
							new SqlParameter("@BedCount", SqlDbType.Int, 4),
							new SqlParameter("@HaveLivedCount", SqlDbType.Int, 4),
							new SqlParameter("@OrderId", SqlDbType.Int, 4),
							new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
						};
						array[0].Value = room.ColumnId;
						array[1].Value = room.ColumnPath;
						array[2].Value = room.BuildingId;
						array[3].Value = room.FloorId;
						array[4].Value = room.Name;
						array[5].Value = room.Chatacter;
						array[6].Value = room.BedCount;
						array[7].Value = room.HaveLivedCount;
						array[8].Value = room.OrderId;
						array[9].Value = room.Id;
						Common.PrepareCommand(sqlCommand, sqlConnection, sqlTransaction, stringBuilder.ToString(), array);
						sqlCommand.ExecuteNonQuery();
						SqlParameter[] array2 = new SqlParameter[]
						{
							new SqlParameter("@RoomId", SqlDbType.UniqueIdentifier, 16)
						};
						array2[0].Value = room.Id;
						stringBuilder.Clear();
						stringBuilder.Append("UPDATE dbo.JC_StudentInfos SET AttendSchoolCode='1' WHERE ID IN (SELECT UserId FROM dbo.sh_users WHERE RoomId=@RoomId)");
						Common.PrepareCommand(sqlCommand, sqlConnection, sqlTransaction, stringBuilder.ToString(), array2);
						sqlCommand.ExecuteNonQuery();
						stringBuilder.Clear();
						stringBuilder.Append("delete from sh_users where RoomId=@RoomId");
						Common.PrepareCommand(sqlCommand, sqlConnection, sqlTransaction, stringBuilder.ToString(), array2);
						sqlCommand.ExecuteNonQuery();
						if (sh_users.Count > 0)
						{
							foreach (sh_users sh_users2 in sh_users)
							{
								stringBuilder.Clear();
								stringBuilder.Append("insert into sh_users(");
								stringBuilder.Append("Id,ColumnId,ColumnPath,RoomId,UserId,IsLeader)");
								stringBuilder.Append(" values (");
								stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@RoomId,@UserId,@IsLeader)");
								SqlParameter[] array3 = new SqlParameter[]
								{
									new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@ColumnId", SqlDbType.Int, 4),
									new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
									new SqlParameter("@RoomId", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@IsLeader", SqlDbType.Bit, 1)
								};
								array3[0].Value = Guid.NewGuid();
								array3[1].Value = sh_users2.ColumnId;
								array3[2].Value = sh_users2.ColumnPath;
								array3[3].Value = sh_users2.RoomId;
								array3[4].Value = sh_users2.UserId;
								array3[5].Value = sh_users2.IsLeader;
								Common.PrepareCommand(sqlCommand, sqlConnection, sqlTransaction, stringBuilder.ToString(), array3);
								sqlCommand.ExecuteNonQuery();
								if (room.Chatacter == "1")
								{
									stringBuilder.Clear();
									stringBuilder.Append("UPDATE dbo.JC_StudentInfos SET AttendSchoolCode='2' WHERE ID=@UserId");
									SqlParameter[] array4 = new SqlParameter[]
									{
										new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
									};
									array4[0].Value = sh_users2.UserId;
									Common.PrepareCommand(sqlCommand, sqlConnection, sqlTransaction, stringBuilder.ToString(), array4);
									sqlCommand.ExecuteNonQuery();
								}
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
