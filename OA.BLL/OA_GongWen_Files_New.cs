using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x0200001A RID: 26
	public class OA_GongWen_Files_New
	{
		// Token: 0x0600012C RID: 300 RVA: 0x00013138 File Offset: 0x00011338
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_GongWen_Files_New");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00013198 File Offset: 0x00011398
		public bool Add(OA_GongWen_Files_New model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_GongWen_Files_New(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,GongWenId,FileName,FilePath,TypeCode,CreateTime,CreateUser)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GongWenId,@FileName,@FilePath,@TypeCode,@CreateTime,@CreateUser)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FileName", SqlDbType.NVarChar, 200),
				new SqlParameter("@FilePath", SqlDbType.NVarChar, 500),
				new SqlParameter("@TypeCode", SqlDbType.NVarChar, 1),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.GongWenId;
			array[4].Value = model.FileName;
			array[5].Value = model.FilePath;
			array[6].Value = model.TypeCode;
			array[7].Value = model.CreateTime;
			array[8].Value = model.CreateUser;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600012E RID: 302 RVA: 0x0001332C File Offset: 0x0001152C
		public bool Update(OA_GongWen_Files_New model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_GongWen_Files_New set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("GongWenId=@GongWenId,");
			stringBuilder.Append("FileName=@FileName,");
			stringBuilder.Append("FilePath=@FilePath,");
			stringBuilder.Append("TypeCode=@TypeCode,");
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
				new SqlParameter("@TypeCode", SqlDbType.NVarChar, 1),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.GongWenId;
			array[3].Value = model.FileName;
			array[4].Value = model.FilePath;
			array[5].Value = model.TypeCode;
			array[6].Value = model.CreateTime;
			array[7].Value = model.CreateUser;
			array[8].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600012F RID: 303 RVA: 0x0001350C File Offset: 0x0001170C
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_GongWen_Files_New ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00013574 File Offset: 0x00011774
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_GongWen_Files_New ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000131 RID: 305 RVA: 0x000135C0 File Offset: 0x000117C0
		public OA_GongWen_Files_New GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,GongWenId,FileName,FilePath,CreateTime,CreateUser from OA_GongWen_Files_New ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			new OA_GongWen_Files_New();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00013660 File Offset: 0x00011860
		public OA_GongWen_Files_New DataRowToModel(DataRow row)
		{
			OA_GongWen_Files_New oa_GongWen_Files_New = new OA_GongWen_Files_New();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					oa_GongWen_Files_New.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					oa_GongWen_Files_New.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					oa_GongWen_Files_New.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["GongWenId"] != null && row["GongWenId"].ToString() != "")
				{
					oa_GongWen_Files_New.GongWenId = new Guid(row["GongWenId"].ToString());
				}
				if (row["FileName"] != null)
				{
					oa_GongWen_Files_New.FileName = row["FileName"].ToString();
				}
				if (row["FilePath"] != null)
				{
					oa_GongWen_Files_New.FilePath = row["FilePath"].ToString();
				}
				if (row["TypeCode"] != null)
				{
					oa_GongWen_Files_New.TypeCode = row["TypeCode"].ToString();
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					oa_GongWen_Files_New.CreateTime = DateTime.Parse(row["CreateTime"].ToString());
				}
				if (row["CreateUser"] != null && row["CreateUser"].ToString() != "")
				{
					oa_GongWen_Files_New.CreateUser = new Guid(row["CreateUser"].ToString());
				}
			}
			return oa_GongWen_Files_New;
		}

		// Token: 0x06000133 RID: 307 RVA: 0x0001385C File Offset: 0x00011A5C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,GongWenId,FileName,FilePath,TypeCode,CreateTime,CreateUser ");
			stringBuilder.Append(" FROM OA_GongWen_Files_New ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000134 RID: 308 RVA: 0x000138B8 File Offset: 0x00011AB8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,GongWenId,FileName,FilePath,TypeCode,CreateTime,CreateUser ");
			stringBuilder.Append(" FROM OA_GongWen_Files_New ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00013950 File Offset: 0x00011B50
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_GongWen_Files_New ");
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

		// Token: 0x06000136 RID: 310 RVA: 0x000139AC File Offset: 0x00011BAC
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
			stringBuilder.Append(")AS Row, T.*  from OA_GongWen_Files_New T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00013A60 File Offset: 0x00011C60
		public DataSet GetListdiff(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT DISTINCT(FilePath),FileName ");
			stringBuilder.Append("from OA_GongWen_Files_New  ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
