using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200001E RID: 30
	public class ecb_FunctionRoom
	{
		// Token: 0x06000204 RID: 516 RVA: 0x00021B18 File Offset: 0x0001FD18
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

		// Token: 0x06000205 RID: 517 RVA: 0x00021B80 File Offset: 0x0001FD80
		public bool Add(ecb_FunctionRoom model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_FunctionRoom(");
			stringBuilder.Append("ID,ColumnId,ColumnPath,RoomName,RoomAddress,ImgUrl,PlaceId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@ColumnId,@ColumnPath,@RoomName,@RoomAddress,@ImgUrl,PlaceId)");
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

		// Token: 0x06000206 RID: 518 RVA: 0x00021CF0 File Offset: 0x0001FEF0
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

		// Token: 0x06000207 RID: 519 RVA: 0x00021E90 File Offset: 0x00020090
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

		// Token: 0x06000208 RID: 520 RVA: 0x00021F10 File Offset: 0x00020110
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_FunctionRoom ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000209 RID: 521 RVA: 0x00021F6C File Offset: 0x0002016C
		public ecb_FunctionRoom GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,ColumnId,ColumnPath,RoomName,RoomAddress,ImgUrl,PlaceId from ecb_FunctionRoom ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			ecb_FunctionRoom ecb_FunctionRoom = new ecb_FunctionRoom();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_FunctionRoom result;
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

		// Token: 0x0600020A RID: 522 RVA: 0x00022024 File Offset: 0x00020224
		public ecb_FunctionRoom DataRowToModel(DataRow row)
		{
			ecb_FunctionRoom ecb_FunctionRoom = new ecb_FunctionRoom();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					ecb_FunctionRoom.ID = new Guid(row["ID"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ecb_FunctionRoom.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					ecb_FunctionRoom.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["RoomName"] != null)
				{
					ecb_FunctionRoom.RoomName = row["RoomName"].ToString();
				}
				if (row["RoomAddress"] != null)
				{
					ecb_FunctionRoom.RoomAddress = row["RoomAddress"].ToString();
				}
				if (row["ImgUrl"] != null)
				{
					ecb_FunctionRoom.ImgUrl = row["ImgUrl"].ToString();
				}
				if (row["PlaceId"] != null && row["PlaceId"].ToString() != "")
				{
					ecb_FunctionRoom.PlaceId = new Guid(row["PlaceId"].ToString());
				}
			}
			return ecb_FunctionRoom;
		}

		// Token: 0x0600020B RID: 523 RVA: 0x000221E8 File Offset: 0x000203E8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ColumnId,ColumnPath,RoomName,RoomAddress,ImgUrl,PlaceId ");
			stringBuilder.Append(" FROM ecb_FunctionRoom ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600020C RID: 524 RVA: 0x00022250 File Offset: 0x00020450
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ColumnId,ColumnPath,RoomName,RoomAddress,ImgUrl,PlaceId ");
			stringBuilder.Append(" FROM ecb_FunctionRoom ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600020D RID: 525 RVA: 0x000222FC File Offset: 0x000204FC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_FunctionRoom ");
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

		// Token: 0x0600020E RID: 526 RVA: 0x00022370 File Offset: 0x00020570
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
				stringBuilder.Append("order by T.ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_FunctionRoom T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600020F RID: 527 RVA: 0x00022434 File Offset: 0x00020634
		public bool Del(Guid ID)
		{
			ArrayList arrayList = new ArrayList();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_FunctionRoom ");
			stringBuilder.Append(" where ID=@ID ");
			arrayList.Add(stringBuilder.ToString());
			arrayList.Add("delete from ecb_FunctionSubject where RoomId=@ID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000210 RID: 528 RVA: 0x000224D4 File Offset: 0x000206D4
		public DataSet GetList(int columnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,RoomName,RoomAddress ");
			stringBuilder.Append(" FROM ecb_FunctionRoom where ColumnId=" + columnId);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000211 RID: 529 RVA: 0x0002251C File Offset: 0x0002071C
		public ecb_FunctionRoom GetModelByPlace(Guid PlaceId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,ColumnId,ColumnPath,RoomName,RoomAddress,ImgUrl,PlaceId from ecb_FunctionRoom ");
			stringBuilder.Append(" where PlaceId=@PlaceId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = PlaceId;
			ecb_FunctionRoom ecb_FunctionRoom = new ecb_FunctionRoom();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_FunctionRoom result;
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
	}
}
