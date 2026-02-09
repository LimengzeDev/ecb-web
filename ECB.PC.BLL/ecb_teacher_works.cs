using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000034 RID: 52
	public class ecb_teacher_works
	{
		// Token: 0x060002B3 RID: 691 RVA: 0x00026E88 File Offset: 0x00025088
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

		// Token: 0x060002B4 RID: 692 RVA: 0x00026EEC File Offset: 0x000250EC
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
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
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

		// Token: 0x060002B5 RID: 693 RVA: 0x00027098 File Offset: 0x00025298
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
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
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

		// Token: 0x060002B6 RID: 694 RVA: 0x0002728C File Offset: 0x0002548C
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

		// Token: 0x060002B7 RID: 695 RVA: 0x00027304 File Offset: 0x00025504
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_teacher_works ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0002735C File Offset: 0x0002555C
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
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_teacher_works result;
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

		// Token: 0x060002B9 RID: 697 RVA: 0x0002740C File Offset: 0x0002560C
		public ecb_teacher_works DataRowToModel(DataRow row)
		{
			ecb_teacher_works ecb_teacher_works = new ecb_teacher_works();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["Id"] != null && row["Id"].ToString() != "";
				if (flag2)
				{
					ecb_teacher_works.Id = new Guid(row["Id"].ToString());
				}
				bool flag3 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag3)
				{
					ecb_teacher_works.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					ecb_teacher_works.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["UserId"] != null && row["UserId"].ToString() != "";
				if (flag5)
				{
					ecb_teacher_works.UserId = new Guid(row["UserId"].ToString());
				}
				bool flag6 = row["UploadTime"] != null && row["UploadTime"].ToString() != "";
				if (flag6)
				{
					ecb_teacher_works.UploadTime = new DateTime?(DateTime.Parse(row["UploadTime"].ToString()));
				}
				bool flag7 = row["UploadFilePath"] != null;
				if (flag7)
				{
					ecb_teacher_works.UploadFilePath = row["UploadFilePath"].ToString();
				}
				bool flag8 = row["WorksDesc"] != null;
				if (flag8)
				{
					ecb_teacher_works.WorksDesc = row["WorksDesc"].ToString();
				}
				bool flag9 = row["Title"] != null;
				if (flag9)
				{
					ecb_teacher_works.Title = row["Title"].ToString();
				}
				bool flag10 = row["UploadFileName"] != null;
				if (flag10)
				{
					ecb_teacher_works.UploadFileName = row["UploadFileName"].ToString();
				}
			}
			return ecb_teacher_works;
		}

		// Token: 0x060002BA RID: 698 RVA: 0x00027654 File Offset: 0x00025854
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,UserId,UploadTime,UploadFilePath,WorksDesc,Title,UploadFileName ");
			stringBuilder.Append(" FROM ecb_teacher_works ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002BB RID: 699 RVA: 0x000276B8 File Offset: 0x000258B8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,UserId,UploadTime,UploadFilePath,WorksDesc,Title,UploadFileName ");
			stringBuilder.Append(" FROM ecb_teacher_works ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002BC RID: 700 RVA: 0x0002775C File Offset: 0x0002595C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_teacher_works ");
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

		// Token: 0x060002BD RID: 701 RVA: 0x000277CC File Offset: 0x000259CC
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
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_teacher_works T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
