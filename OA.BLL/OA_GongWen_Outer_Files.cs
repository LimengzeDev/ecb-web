using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x0200001E RID: 30
	public class OA_GongWen_Outer_Files
	{
		// Token: 0x0600016B RID: 363 RVA: 0x0001CD94 File Offset: 0x0001AF94
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_GongWen_Outer_Files");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600016C RID: 364 RVA: 0x0001CDF4 File Offset: 0x0001AFF4
		public bool Add(OA_GongWen_Outer_Files model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_GongWen_Outer_Files(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,GongWenId,FileName,FilePath,CreateTime,CreateUser,Node)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GongWenId,@FileName,@FilePath,@CreateTime,@CreateUser,@Node)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FileName", SqlDbType.NVarChar, 200),
				new SqlParameter("@FilePath", SqlDbType.NVarChar, 500),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Node", SqlDbType.Int, 4)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = Guid.NewGuid();
			array[4].Value = model.FileName;
			array[5].Value = model.FilePath;
			array[6].Value = model.CreateTime;
			array[7].Value = Guid.NewGuid();
			array[8].Value = model.Node;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600016D RID: 365 RVA: 0x0001CF8C File Offset: 0x0001B18C
		public bool Update(OA_GongWen_Outer_Files model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_GongWen_Outer_Files set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("GongWenId=@GongWenId,");
			stringBuilder.Append("FileName=@FileName,");
			stringBuilder.Append("FilePath=@FilePath,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("CreateUser=@CreateUser,");
			stringBuilder.Append("Node=@Node");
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
				new SqlParameter("@Node", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.GongWenId;
			array[3].Value = model.FileName;
			array[4].Value = model.FilePath;
			array[5].Value = model.CreateTime;
			array[6].Value = model.CreateUser;
			array[7].Value = model.Node;
			array[8].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600016E RID: 366 RVA: 0x0001D170 File Offset: 0x0001B370
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_GongWen_Outer_Files ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600016F RID: 367 RVA: 0x0001D1D8 File Offset: 0x0001B3D8
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_GongWen_Outer_Files ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000170 RID: 368 RVA: 0x0001D224 File Offset: 0x0001B424
		public OA_GongWen_Outer_Files GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,GongWenId,FileName,FilePath,CreateTime,CreateUser,Node from OA_GongWen_Outer_Files ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			new OA_GongWen_Outer_Files();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000171 RID: 369 RVA: 0x0001D2C4 File Offset: 0x0001B4C4
		public OA_GongWen_Outer_Files DataRowToModel(DataRow row)
		{
			OA_GongWen_Outer_Files oa_GongWen_Outer_Files = new OA_GongWen_Outer_Files();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					oa_GongWen_Outer_Files.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					oa_GongWen_Outer_Files.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					oa_GongWen_Outer_Files.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["GongWenId"] != null && row["GongWenId"].ToString() != "")
				{
					oa_GongWen_Outer_Files.GongWenId = new Guid(row["GongWenId"].ToString());
				}
				if (row["FileName"] != null)
				{
					oa_GongWen_Outer_Files.FileName = row["FileName"].ToString();
				}
				if (row["FilePath"] != null)
				{
					oa_GongWen_Outer_Files.FilePath = row["FilePath"].ToString();
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					oa_GongWen_Outer_Files.CreateTime = DateTime.Parse(row["CreateTime"].ToString());
				}
				if (row["CreateUser"] != null && row["CreateUser"].ToString() != "")
				{
					oa_GongWen_Outer_Files.CreateUser = new Guid(row["CreateUser"].ToString());
				}
				if (row["Node"] != null && row["Node"].ToString() != "")
				{
					oa_GongWen_Outer_Files.Node = int.Parse(row["Node"].ToString());
				}
			}
			return oa_GongWen_Outer_Files;
		}

		// Token: 0x06000172 RID: 370 RVA: 0x0001D4E0 File Offset: 0x0001B6E0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,GongWenId,FileName,FilePath,CreateTime,CreateUser,Node ");
			stringBuilder.Append(" FROM OA_GongWen_Outer_Files ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000173 RID: 371 RVA: 0x0001D53C File Offset: 0x0001B73C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,GongWenId,FileName,FilePath,CreateTime,CreateUser,Node ");
			stringBuilder.Append(" FROM OA_GongWen_Outer_Files ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0001D5D4 File Offset: 0x0001B7D4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_GongWen_Outer_Files ");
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

		// Token: 0x06000175 RID: 373 RVA: 0x0001D630 File Offset: 0x0001B830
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
			stringBuilder.Append(")AS Row, T.*  from OA_GongWen_Outer_Files T ");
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
