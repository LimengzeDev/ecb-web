using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.Common;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000041 RID: 65
	public class face_lib
	{
		// Token: 0x06000371 RID: 881 RVA: 0x00031074 File Offset: 0x0002F274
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

		// Token: 0x06000372 RID: 882 RVA: 0x000310D8 File Offset: 0x0002F2D8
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

		// Token: 0x06000373 RID: 883 RVA: 0x0003125C File Offset: 0x0002F45C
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

		// Token: 0x06000374 RID: 884 RVA: 0x0003141C File Offset: 0x0002F61C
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

		// Token: 0x06000375 RID: 885 RVA: 0x00031494 File Offset: 0x0002F694
		public bool DeleteList(string UserIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from face_lib ");
			stringBuilder.Append(" where UserId in (" + UserIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000376 RID: 886 RVA: 0x000314EC File Offset: 0x0002F6EC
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
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			face_lib result;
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

		// Token: 0x06000377 RID: 887 RVA: 0x0003159C File Offset: 0x0002F79C
		public face_lib DataRowToModel(DataRow row)
		{
			face_lib face_lib = new face_lib();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["UserId"] != null && row["UserId"].ToString() != "";
				if (flag2)
				{
					face_lib.UserId = new Guid(row["UserId"].ToString());
				}
				bool flag3 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag3)
				{
					face_lib.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					face_lib.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["PicPath"] != null;
				if (flag5)
				{
					face_lib.PicPath = row["PicPath"].ToString();
				}
				bool flag6 = row["CreateDate"] != null && row["CreateDate"].ToString() != "";
				if (flag6)
				{
					face_lib.CreateDate = new DateTime?(DateTime.Parse(row["CreateDate"].ToString()));
				}
				bool flag7 = row["LastEditDate"] != null && row["LastEditDate"].ToString() != "";
				if (flag7)
				{
					face_lib.LastEditDate = new DateTime?(DateTime.Parse(row["LastEditDate"].ToString()));
				}
				bool flag8 = row["timestamp"] != null && row["timestamp"].ToString() != "";
				if (flag8)
				{
					face_lib.timestamp = new long?(long.Parse(row["timestamp"].ToString()));
				}
				bool flag9 = row["status"] != null && row["status"].ToString() != "";
				if (flag9)
				{
					face_lib.status = new int?(int.Parse(row["status"].ToString()));
				}
			}
			return face_lib;
		}

		// Token: 0x06000378 RID: 888 RVA: 0x00031808 File Offset: 0x0002FA08
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select UserId,ColumnId,ColumnPath,PicPath,CreateDate,LastEditDate,timestamp,status ");
			stringBuilder.Append(" FROM face_lib ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000379 RID: 889 RVA: 0x0003186C File Offset: 0x0002FA6C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" UserId,ColumnId,ColumnPath,PicPath,CreateDate,LastEditDate,timestamp,status ");
			stringBuilder.Append(" FROM face_lib ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600037A RID: 890 RVA: 0x00031910 File Offset: 0x0002FB10
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM face_lib ");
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

		// Token: 0x0600037B RID: 891 RVA: 0x00031980 File Offset: 0x0002FB80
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
				stringBuilder.Append("order by T.UserId desc");
			}
			stringBuilder.Append(")AS Row, T.*  from face_lib T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600037C RID: 892 RVA: 0x00031A4C File Offset: 0x0002FC4C
		public string GetImgPath(string columnID, string status, string type)
		{
			string result = "";
			bool flag = type == "off";
			if (flag)
			{
				bool flag2 = !string.IsNullOrEmpty(status);
				if (flag2)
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
	}
}
