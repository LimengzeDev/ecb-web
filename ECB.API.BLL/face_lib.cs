using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000043 RID: 67
	public class face_lib
	{
		// Token: 0x06000469 RID: 1129 RVA: 0x00042658 File Offset: 0x00040858
		public bool Exists(Guid UserId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from face_lib");
			stringBuilder.Append(" where UserId=@UserId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x000426C0 File Offset: 0x000408C0
		public bool Add(face_lib model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into face_lib(");
			stringBuilder.Append("UserId,ColumnId,ColumnPath,PicPath,CreateDate,LastEditDate,timestamp,status)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@UserId,@ColumnId,@ColumnPath,@PicPath,@CreateDate,@LastEditDate,@timestamp,@status)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@PicPath", SqlDbType.NVarChar, -1),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@timestamp", SqlDbType.BigInt, 8),
				new SqlParameter("@status", SqlDbType.Int, 4)
			};
			array[0].Value = model.UserId;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.PicPath;
			array[4].Value = model.CreateDate;
			array[5].Value = model.LastEditDate;
			array[6].Value = model.timestamp;
			array[7].Value = model.status;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x00042854 File Offset: 0x00040A54
		public bool Update(face_lib model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update face_lib set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("PicPath=@PicPath,");
			stringBuilder.Append("CreateDate=@CreateDate,");
			stringBuilder.Append("LastEditDate=@LastEditDate,");
			stringBuilder.Append("timestamp=@timestamp,");
			stringBuilder.Append("status=@status");
			stringBuilder.Append(" where UserId=@UserId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@PicPath", SqlDbType.NVarChar, -1),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@LastEditDate", SqlDbType.DateTime),
				new SqlParameter("@timestamp", SqlDbType.BigInt, 8),
				new SqlParameter("@status", SqlDbType.Int, 4),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.PicPath;
			array[3].Value = model.CreateDate;
			array[4].Value = model.LastEditDate;
			array[5].Value = model.timestamp;
			array[6].Value = model.status;
			array[7].Value = model.UserId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x00042A24 File Offset: 0x00040C24
		public bool Delete(Guid UserId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from face_lib ");
			stringBuilder.Append(" where UserId=@UserId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x00042AA4 File Offset: 0x00040CA4
		public bool DeleteList(string UserIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from face_lib ");
			stringBuilder.Append(" where UserId in (" + UserIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x00042B00 File Offset: 0x00040D00
		public face_lib GetModel(Guid UserId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 UserId,ColumnId,ColumnPath,PicPath,CreateDate,LastEditDate,timestamp,status from face_lib ");
			stringBuilder.Append(" where UserId=@UserId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			face_lib face_lib = new face_lib();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			face_lib result;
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

		// Token: 0x0600046F RID: 1135 RVA: 0x00042BB8 File Offset: 0x00040DB8
		public face_lib DataRowToModel(DataRow row)
		{
			face_lib face_lib = new face_lib();
			if (row != null)
			{
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					face_lib.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					face_lib.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					face_lib.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["PicPath"] != null)
				{
					face_lib.PicPath = row["PicPath"].ToString();
				}
				if (row["CreateDate"] != null && row["CreateDate"].ToString() != "")
				{
					face_lib.CreateDate = new DateTime?(DateTime.Parse(row["CreateDate"].ToString()));
				}
				if (row["LastEditDate"] != null && row["LastEditDate"].ToString() != "")
				{
					face_lib.LastEditDate = new DateTime?(DateTime.Parse(row["LastEditDate"].ToString()));
				}
				if (row["timestamp"] != null && row["timestamp"].ToString() != "")
				{
					face_lib.timestamp = new long?(long.Parse(row["timestamp"].ToString()));
				}
				if (row["status"] != null && row["status"].ToString() != "")
				{
					face_lib.status = new int?(int.Parse(row["status"].ToString()));
				}
			}
			return face_lib;
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x00042E30 File Offset: 0x00041030
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select UserId,ColumnId,ColumnPath,PicPath,CreateDate,LastEditDate,timestamp,status ");
			stringBuilder.Append(" FROM face_lib ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x00042E98 File Offset: 0x00041098
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" UserId,ColumnId,ColumnPath,PicPath,CreateDate,LastEditDate,timestamp,status ");
			stringBuilder.Append(" FROM face_lib ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x00042F44 File Offset: 0x00041144
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM face_lib ");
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

		// Token: 0x06000473 RID: 1139 RVA: 0x00042FB8 File Offset: 0x000411B8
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
				stringBuilder.Append("order by T.UserId desc");
			}
			stringBuilder.Append(")AS Row, T.*  from face_lib T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x0004307C File Offset: 0x0004127C
		public string GetImgPath(string columnID, string status, string type)
		{
			string result = "";
			if (type == "off")
			{
				if (!string.IsNullOrEmpty(status))
				{
					result = string.Format("/userfiles/{0}/{1}/{2}/", CodeTable.FileType.images, columnID, status);
				}
			}
			else
			{
				result = string.Format("/userfiles/{0}/{1}/temporary/", CodeTable.FileType.images, columnID);
			}
			return result;
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x000430E0 File Offset: 0x000412E0
		public DataSet GetList(string fileName, string tabName, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select " + fileName);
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
