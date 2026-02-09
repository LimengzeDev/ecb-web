using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x0200003A RID: 58
	public class ecb_teacher_works
	{
		// Token: 0x060003E9 RID: 1001 RVA: 0x0003B988 File Offset: 0x00039B88
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_teacher_works");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x0003B9F0 File Offset: 0x00039BF0
		public bool Add(ecb_teacher_works model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_teacher_works(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,UserId,UploadTime,UploadFilePath,WorksDesc,Title,UploadFileName)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@UserId,@UploadTime,@UploadFilePath,@WorksDesc,@Title,@UploadFileName)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UploadTime", SqlDbType.DateTime),
				new SqlParameter("@UploadFilePath", SqlDbType.NVarChar, -1),
				new SqlParameter("@WorksDesc", SqlDbType.NVarChar, 500),
				new SqlParameter("@Title", SqlDbType.NVarChar, 200),
				new SqlParameter("@UploadFileName", SqlDbType.NVarChar, 500)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.UserId;
			array[4].Value = model.UploadTime;
			array[5].Value = model.UploadFilePath;
			array[6].Value = model.WorksDesc;
			array[7].Value = model.Title;
			array[8].Value = model.UploadFileName;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x0003BBA8 File Offset: 0x00039DA8
		public bool Update(ecb_teacher_works model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_teacher_works set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("UploadTime=@UploadTime,");
			stringBuilder.Append("UploadFilePath=@UploadFilePath,");
			stringBuilder.Append("WorksDesc=@WorksDesc,");
			stringBuilder.Append("Title=@Title,");
			stringBuilder.Append("UploadFileName=@UploadFileName");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UploadTime", SqlDbType.DateTime),
				new SqlParameter("@UploadFilePath", SqlDbType.NVarChar, -1),
				new SqlParameter("@WorksDesc", SqlDbType.NVarChar, 500),
				new SqlParameter("@Title", SqlDbType.NVarChar, 200),
				new SqlParameter("@UploadFileName", SqlDbType.NVarChar, 500),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.UserId;
			array[3].Value = model.UploadTime;
			array[4].Value = model.UploadFilePath;
			array[5].Value = model.WorksDesc;
			array[6].Value = model.Title;
			array[7].Value = model.UploadFileName;
			array[8].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x0003BDA8 File Offset: 0x00039FA8
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_teacher_works ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x0003BE28 File Offset: 0x0003A028
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_teacher_works ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x0003BE84 File Offset: 0x0003A084
		public ecb_teacher_works GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,UserId,UploadTime,UploadFilePath,WorksDesc,Title,UploadFileName from ecb_teacher_works ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ecb_teacher_works ecb_teacher_works = new ecb_teacher_works();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_teacher_works result;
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

		// Token: 0x060003EF RID: 1007 RVA: 0x0003BF3C File Offset: 0x0003A13C
		public ecb_teacher_works DataRowToModel(DataRow row)
		{
			ecb_teacher_works ecb_teacher_works = new ecb_teacher_works();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					ecb_teacher_works.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ecb_teacher_works.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					ecb_teacher_works.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					ecb_teacher_works.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["UploadTime"] != null && row["UploadTime"].ToString() != "")
				{
					ecb_teacher_works.UploadTime = new DateTime?(DateTime.Parse(row["UploadTime"].ToString()));
				}
				if (row["UploadFilePath"] != null)
				{
					ecb_teacher_works.UploadFilePath = row["UploadFilePath"].ToString();
				}
				if (row["WorksDesc"] != null)
				{
					ecb_teacher_works.WorksDesc = row["WorksDesc"].ToString();
				}
				if (row["Title"] != null)
				{
					ecb_teacher_works.Title = row["Title"].ToString();
				}
				if (row["UploadFileName"] != null)
				{
					ecb_teacher_works.UploadFileName = row["UploadFileName"].ToString();
				}
			}
			return ecb_teacher_works;
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x0003C184 File Offset: 0x0003A384
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,UserId,UploadTime,UploadFilePath,WorksDesc,Title,UploadFileName ");
			stringBuilder.Append(" FROM ecb_teacher_works ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x0003C1EC File Offset: 0x0003A3EC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,UserId,UploadTime,UploadFilePath,WorksDesc,Title,UploadFileName ");
			stringBuilder.Append(" FROM ecb_teacher_works ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x0003C298 File Offset: 0x0003A498
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_teacher_works ");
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

		// Token: 0x060003F3 RID: 1011 RVA: 0x0003C30C File Offset: 0x0003A50C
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
			stringBuilder.Append(")AS Row, T.*  from ecb_teacher_works T ");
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
