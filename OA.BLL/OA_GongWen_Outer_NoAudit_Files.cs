using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000020 RID: 32
	public class OA_GongWen_Outer_NoAudit_Files
	{
		// Token: 0x06000187 RID: 391 RVA: 0x0001F5B8 File Offset: 0x0001D7B8
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_GongWen_Outer_NoAudit_Files");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000188 RID: 392 RVA: 0x0001F618 File Offset: 0x0001D818
		public bool Add(OA_GongWen_Outer_NoAudit_Files model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_GongWen_Outer_NoAudit_Files(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,GongWenId,FileName,FilePath,CreateTime,CreateUser)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GongWenId,@FileName,@FilePath,@CreateTime,@CreateUser)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FileName", SqlDbType.NVarChar, 200),
				new SqlParameter("@FilePath", SqlDbType.NVarChar, 500),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.GongWenId;
			array[4].Value = model.FileName;
			array[5].Value = model.FilePath;
			array[6].Value = model.CreateTime;
			array[7].Value = model.CreateUser;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000189 RID: 393 RVA: 0x0001F790 File Offset: 0x0001D990
		public bool Update(OA_GongWen_Outer_NoAudit_Files model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_GongWen_Outer_NoAudit_Files set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("GongWenId=@GongWenId,");
			stringBuilder.Append("FileName=@FileName,");
			stringBuilder.Append("FilePath=@FilePath,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("CreateUser=@CreateUser");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FileName", SqlDbType.NVarChar, 200),
				new SqlParameter("@FilePath", SqlDbType.NVarChar, 500),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.GongWenId;
			array[3].Value = model.FileName;
			array[4].Value = model.FilePath;
			array[5].Value = model.CreateTime;
			array[6].Value = model.CreateUser;
			array[7].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0001F944 File Offset: 0x0001DB44
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_GongWen_Outer_NoAudit_Files ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600018B RID: 395 RVA: 0x0001F9AC File Offset: 0x0001DBAC
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_GongWen_Outer_NoAudit_Files ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600018C RID: 396 RVA: 0x0001F9F8 File Offset: 0x0001DBF8
		public OA_GongWen_Outer_NoAudit_Files GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,GongWenId,FileName,FilePath,CreateTime,CreateUser from OA_GongWen_Outer_NoAudit_Files ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			new OA_GongWen_Outer_NoAudit_Files();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x0600018D RID: 397 RVA: 0x0001FA98 File Offset: 0x0001DC98
		public OA_GongWen_Outer_NoAudit_Files DataRowToModel(DataRow row)
		{
			OA_GongWen_Outer_NoAudit_Files oa_GongWen_Outer_NoAudit_Files = new OA_GongWen_Outer_NoAudit_Files();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					oa_GongWen_Outer_NoAudit_Files.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					oa_GongWen_Outer_NoAudit_Files.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					oa_GongWen_Outer_NoAudit_Files.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["GongWenId"] != null && row["GongWenId"].ToString() != "")
				{
					oa_GongWen_Outer_NoAudit_Files.GongWenId = new Guid(row["GongWenId"].ToString());
				}
				if (row["FileName"] != null)
				{
					oa_GongWen_Outer_NoAudit_Files.FileName = row["FileName"].ToString();
				}
				if (row["FilePath"] != null)
				{
					oa_GongWen_Outer_NoAudit_Files.FilePath = row["FilePath"].ToString();
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					oa_GongWen_Outer_NoAudit_Files.CreateTime = DateTime.Parse(row["CreateTime"].ToString());
				}
				if (row["CreateUser"] != null && row["CreateUser"].ToString() != "")
				{
					oa_GongWen_Outer_NoAudit_Files.CreateUser = new Guid(row["CreateUser"].ToString());
				}
			}
			return oa_GongWen_Outer_NoAudit_Files;
		}

		// Token: 0x0600018E RID: 398 RVA: 0x0001FC70 File Offset: 0x0001DE70
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,GongWenId,FileName,FilePath,CreateTime,CreateUser ");
			stringBuilder.Append(" FROM OA_GongWen_Outer_NoAudit_Files ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600018F RID: 399 RVA: 0x0001FCCC File Offset: 0x0001DECC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,GongWenId,FileName,FilePath,CreateTime,CreateUser ");
			stringBuilder.Append(" FROM OA_GongWen_Outer_NoAudit_Files ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000190 RID: 400 RVA: 0x0001FD64 File Offset: 0x0001DF64
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_GongWen_Outer_NoAudit_Files ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x06000191 RID: 401 RVA: 0x0001FDC0 File Offset: 0x0001DFC0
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
			stringBuilder.Append(")AS Row, T.*  from OA_GongWen_Outer_NoAudit_Files T ");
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
