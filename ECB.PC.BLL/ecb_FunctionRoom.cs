using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000018 RID: 24
	public class ecb_FunctionRoom
	{
		// Token: 0x06000132 RID: 306 RVA: 0x00013510 File Offset: 0x00011710
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_FunctionRoom");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00013574 File Offset: 0x00011774
		public bool Add(ecb_FunctionRoom model, bool isAddPlace)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_FunctionRoom(");
			stringBuilder.Append("ID,ColumnId,ColumnPath,RoomName,RoomAddress,ImgUrl,PlaceId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@ColumnId,@ColumnPath,@RoomName,@RoomAddress,@ImgUrl,@PlaceId)");
			if (isAddPlace)
			{
				stringBuilder.Append(" insert into ecb_place(");
				stringBuilder.Append("Id,ColumnId,ColumnPath,Code,Name,ShortName,Location,CategoryCode,MaxNum)");
				stringBuilder.Append(" values (");
				stringBuilder.Append("@PlaceId,@ColumnId,@ColumnPath,null,@RoomName,'',@RoomAddress,'02',null)");
			}
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@RoomName", SqlDbType.NVarChar, 50),
				new SqlParameter("@RoomAddress", SqlDbType.NVarChar, 500),
				new SqlParameter("@ImgUrl", SqlDbType.NVarChar, -1),
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.RoomName;
			array[4].Value = model.RoomAddress;
			array[5].Value = model.ImgUrl;
			array[6].Value = model.PlaceId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00013710 File Offset: 0x00011910
		public bool Update(ecb_FunctionRoom model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_FunctionRoom set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("RoomName=@RoomName,");
			stringBuilder.Append("RoomAddress=@RoomAddress,");
			stringBuilder.Append("ImgUrl=@ImgUrl,");
			stringBuilder.Append("PlaceId=@PlaceId");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@RoomName", SqlDbType.NVarChar, 50),
				new SqlParameter("@RoomAddress", SqlDbType.NVarChar, 500),
				new SqlParameter("@ImgUrl", SqlDbType.NVarChar, -1),
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.RoomName;
			array[3].Value = model.RoomAddress;
			array[4].Value = model.ImgUrl;
			array[5].Value = model.PlaceId;
			array[6].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000135 RID: 309 RVA: 0x000138A4 File Offset: 0x00011AA4
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_FunctionRoom ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000136 RID: 310 RVA: 0x0001391C File Offset: 0x00011B1C
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_FunctionRoom ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00013974 File Offset: 0x00011B74
		public ecb_FunctionRoom GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from ecb_FunctionRoom ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			ecb_FunctionRoom ecb_FunctionRoom = new ecb_FunctionRoom();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_FunctionRoom result;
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

		// Token: 0x06000138 RID: 312 RVA: 0x00013A24 File Offset: 0x00011C24
		public ecb_FunctionRoom DataRowToModel(DataRow row)
		{
			ecb_FunctionRoom ecb_FunctionRoom = new ecb_FunctionRoom();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["ID"] != null && row["ID"].ToString() != "";
				if (flag2)
				{
					ecb_FunctionRoom.ID = new Guid(row["ID"].ToString());
				}
				bool flag3 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag3)
				{
					ecb_FunctionRoom.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					ecb_FunctionRoom.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["RoomName"] != null;
				if (flag5)
				{
					ecb_FunctionRoom.RoomName = row["RoomName"].ToString();
				}
				bool flag6 = row["RoomAddress"] != null;
				if (flag6)
				{
					ecb_FunctionRoom.RoomAddress = row["RoomAddress"].ToString();
				}
				bool flag7 = row["ImgUrl"] != null;
				if (flag7)
				{
					ecb_FunctionRoom.ImgUrl = row["ImgUrl"].ToString();
				}
				bool flag8 = row["PlaceId"] != null && row["PlaceId"].ToString() != "";
				if (flag8)
				{
					ecb_FunctionRoom.PlaceId = new Guid(row["PlaceId"].ToString());
				}
			}
			return ecb_FunctionRoom;
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00013BE8 File Offset: 0x00011DE8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM ecb_FunctionRoom ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00013C4C File Offset: 0x00011E4C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM ecb_FunctionRoom ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00013CF0 File Offset: 0x00011EF0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_FunctionRoom ");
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

		// Token: 0x0600013C RID: 316 RVA: 0x00013D60 File Offset: 0x00011F60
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
				stringBuilder.Append("order by T.ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_FunctionRoom T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00013E2C File Offset: 0x0001202C
		public ecb_FunctionRoom GetModelByPlace(Guid PlaceId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from ecb_FunctionRoom ");
			stringBuilder.Append(" where PlaceId=@PlaceId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = PlaceId;
			ecb_FunctionRoom ecb_FunctionRoom = new ecb_FunctionRoom();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_FunctionRoom result;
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
	}
}
