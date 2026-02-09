using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using NXWRZ.Model;
using YunEdu.DBUtility;

namespace NXWRZ.BLL
{
	// Token: 0x02000013 RID: 19
	public class nxwrz_StuAttence_Detailed
	{
		// Token: 0x06000104 RID: 260 RVA: 0x0000F598 File Offset: 0x0000D798
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from nxwrz_StuAttence_Detailed");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000105 RID: 261 RVA: 0x0000F600 File Offset: 0x0000D800
		public bool Add(nxwrz_StuAttence_Detailed model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into nxwrz_StuAttence_Detailed(");
			stringBuilder.Append("Id,StuAttenceId,ClassId,StudentId,ColumnId,ColumnPath,CreateUserId,CreateDate)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@StuAttenceId,@ClassId,@StudentId,@ColumnId,@ColumnPath,@CreateUserId,@CreateDate)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StuAttenceId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateDate", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.StuAttenceId;
			array[2].Value = model.ClassId;
			array[3].Value = model.StudentId;
			array[4].Value = model.ColumnId;
			array[5].Value = model.ColumnPath;
			array[6].Value = model.CreateUserId;
			array[7].Value = model.CreateDate;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000106 RID: 262 RVA: 0x0000F79C File Offset: 0x0000D99C
		public bool Update(nxwrz_StuAttence_Detailed model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update nxwrz_StuAttence_Detailed set ");
			stringBuilder.Append("StuAttenceId=@StuAttenceId,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("StudentId=@StudentId,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("CreateUserId=@CreateUserId,");
			stringBuilder.Append("CreateDate=@CreateDate");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StuAttenceId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.StuAttenceId;
			array[1].Value = model.ClassId;
			array[2].Value = model.StudentId;
			array[3].Value = model.ColumnId;
			array[4].Value = model.ColumnPath;
			array[5].Value = model.CreateUserId;
			array[6].Value = model.CreateDate;
			array[7].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000107 RID: 263 RVA: 0x0000F974 File Offset: 0x0000DB74
		public bool DeleteByStuAttence(Guid StuAttenceId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from nxwrz_StuAttence_Detailed ");
			stringBuilder.Append(" where StuAttenceId=@StuAttenceId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StuAttenceId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = StuAttenceId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000108 RID: 264 RVA: 0x0000F9F4 File Offset: 0x0000DBF4
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from nxwrz_StuAttence_Detailed ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000109 RID: 265 RVA: 0x0000FA50 File Offset: 0x0000DC50
		public nxwrz_StuAttence_Detailed GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,StuAttenceId,ClassId,StudentId,ColumnId,ColumnPath,CreateUserId,CreateDate from nxwrz_StuAttence_Detailed ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			nxwrz_StuAttence_Detailed nxwrz_StuAttence_Detailed = new nxwrz_StuAttence_Detailed();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			nxwrz_StuAttence_Detailed result;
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

		// Token: 0x0600010A RID: 266 RVA: 0x0000FB08 File Offset: 0x0000DD08
		public nxwrz_StuAttence_Detailed DataRowToModel(DataRow row)
		{
			nxwrz_StuAttence_Detailed nxwrz_StuAttence_Detailed = new nxwrz_StuAttence_Detailed();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					nxwrz_StuAttence_Detailed.Id = new Guid(row["Id"].ToString());
				}
				if (row["StuAttenceId"] != null && row["StuAttenceId"].ToString() != "")
				{
					nxwrz_StuAttence_Detailed.StuAttenceId = new Guid(row["StuAttenceId"].ToString());
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					nxwrz_StuAttence_Detailed.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["StudentId"] != null && row["StudentId"].ToString() != "")
				{
					nxwrz_StuAttence_Detailed.StudentId = new Guid(row["StudentId"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					nxwrz_StuAttence_Detailed.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					nxwrz_StuAttence_Detailed.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["CreateUserId"] != null && row["CreateUserId"].ToString() != "")
				{
					nxwrz_StuAttence_Detailed.CreateUserId = new Guid(row["CreateUserId"].ToString());
				}
				if (row["CreateDate"] != null && row["CreateDate"].ToString() != "")
				{
					nxwrz_StuAttence_Detailed.CreateDate = DateTime.Parse(row["CreateDate"].ToString());
				}
			}
			return nxwrz_StuAttence_Detailed;
		}

		// Token: 0x0600010B RID: 267 RVA: 0x0000FD8C File Offset: 0x0000DF8C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,StuAttenceId,ClassId,StudentId,ColumnId,ColumnPath,CreateUserId,CreateDate ");
			stringBuilder.Append(" FROM nxwrz_StuAttence_Detailed ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600010C RID: 268 RVA: 0x0000FDF4 File Offset: 0x0000DFF4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,StuAttenceId,ClassId,StudentId,ColumnId,ColumnPath,CreateUserId,CreateDate ");
			stringBuilder.Append(" FROM nxwrz_StuAttence_Detailed ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600010D RID: 269 RVA: 0x0000FEA0 File Offset: 0x0000E0A0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM nxwrz_StuAttence_Detailed ");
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

		// Token: 0x0600010E RID: 270 RVA: 0x0000FF14 File Offset: 0x0000E114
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
			stringBuilder.Append(")AS Row, T.*  from nxwrz_StuAttence_Detailed T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600010F RID: 271 RVA: 0x0000FFD8 File Offset: 0x0000E1D8
		public bool Exists(string _strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from nxwrz_StuAttence_Detailed");
			if (!string.IsNullOrEmpty(_strWhere))
			{
				stringBuilder.Append(" where " + _strWhere);
			}
			return DbHelperSQL.Exists(stringBuilder.ToString(), null);
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00010028 File Offset: 0x0000E228
		public DataSet GetList(string fileName, string tabName, string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select " + fileName);
			stringBuilder.Append(" FROM  " + tabName);
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
