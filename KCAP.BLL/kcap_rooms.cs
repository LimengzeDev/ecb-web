using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using KCAP.Model;
using YunEdu.DBUtility;

namespace KCAP.BLL
{
	// Token: 0x02000005 RID: 5
	public class kcap_rooms
	{
		// Token: 0x06000034 RID: 52 RVA: 0x00004784 File Offset: 0x00002984
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from kcap_rooms");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000047EC File Offset: 0x000029EC
		public bool Add(kcap_rooms model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into kcap_rooms(");
			stringBuilder.Append("Id,ColumnId,Columnpath,Name,Sort)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@Columnpath,@Name,@Sort)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@Columnpath", SqlDbType.NVarChar, 50),
				new SqlParameter("@Name", SqlDbType.NVarChar, 100),
				new SqlParameter("@Sort", SqlDbType.Int, 4)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.Columnpath;
			array[3].Value = model.Name;
			array[4].Value = model.Sort;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00004910 File Offset: 0x00002B10
		public bool Update(kcap_rooms model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update kcap_rooms set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("Columnpath=@Columnpath,");
			stringBuilder.Append("Name=@Name,");
			stringBuilder.Append("Sort=@Sort");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@Columnpath", SqlDbType.NVarChar, 50),
				new SqlParameter("@Name", SqlDbType.NVarChar, 100),
				new SqlParameter("@Sort", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.Columnpath;
			array[2].Value = model.Name;
			array[3].Value = model.Sort;
			array[4].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00004A50 File Offset: 0x00002C50
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from kcap_rooms ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00004AD0 File Offset: 0x00002CD0
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from kcap_rooms ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00004B2C File Offset: 0x00002D2C
		public kcap_rooms GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,Columnpath,Name,Sort from kcap_rooms ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			kcap_rooms kcap_rooms = new kcap_rooms();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			kcap_rooms result;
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

		// Token: 0x0600003A RID: 58 RVA: 0x00004BE4 File Offset: 0x00002DE4
		public kcap_rooms DataRowToModel(DataRow row)
		{
			kcap_rooms kcap_rooms = new kcap_rooms();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					kcap_rooms.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					kcap_rooms.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["Columnpath"] != null)
				{
					kcap_rooms.Columnpath = row["Columnpath"].ToString();
				}
				if (row["Name"] != null)
				{
					kcap_rooms.Name = row["Name"].ToString();
				}
				if (row["Sort"] != null && row["Sort"].ToString() != "")
				{
					kcap_rooms.Sort = int.Parse(row["Sort"].ToString());
				}
			}
			return kcap_rooms;
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00004D58 File Offset: 0x00002F58
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,Columnpath,Name,Sort ");
			stringBuilder.Append(" FROM kcap_rooms ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00004DC0 File Offset: 0x00002FC0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,Columnpath,Name,Sort ");
			stringBuilder.Append(" FROM kcap_rooms ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00004E6C File Offset: 0x0000306C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM kcap_rooms ");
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

		// Token: 0x0600003E RID: 62 RVA: 0x00004EE0 File Offset: 0x000030E0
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
			stringBuilder.Append(")AS Row, T.*  from kcap_rooms T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00004FA4 File Offset: 0x000031A4
		public bool Exists(Guid Id, string Name, int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from kcap_rooms");
			stringBuilder.Append(" where Id !=@Id and Name=@Name and ColumnId=@ColumnId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Name", SqlDbType.NVarChar, 100),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			array[1].Value = Name;
			array[2].Value = ColumnId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}
	}
}
