using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using TCSBM.Model;
using YunEdu.DBUtility;

namespace TCSBM.BLL
{
	// Token: 0x02000006 RID: 6
	public class TCSBM_TestItem
	{
		// Token: 0x06000038 RID: 56 RVA: 0x00005F58 File Offset: 0x00004158
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("Id", "TCSBM_TestItem");
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00005F7C File Offset: 0x0000417C
		public bool Exists(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from TCSBM_TestItem");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00005FE0 File Offset: 0x000041E0
		public bool Add(TCSBM_TestItem model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into TCSBM_TestItem(");
			stringBuilder.Append("ColumnId,ColumnPath,EnrolItemId,Name)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ColumnId,@ColumnPath,@EnrolItemId,@Name)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@EnrolItemId", SqlDbType.Int, 4),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.EnrolItemId;
			array[3].Value = model.Name;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600003B RID: 59 RVA: 0x000060EC File Offset: 0x000042EC
		public bool Update(TCSBM_TestItem model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update TCSBM_TestItem set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("EnrolItemId=@EnrolItemId,");
			stringBuilder.Append("Name=@Name");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@EnrolItemId", SqlDbType.Int, 4),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.EnrolItemId;
			array[3].Value = model.Name;
			array[4].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00006228 File Offset: 0x00004428
		public bool Delete(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from TCSBM_TestItem ");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600003D RID: 61 RVA: 0x000062A4 File Offset: 0x000044A4
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from TCSBM_TestItem ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00006300 File Offset: 0x00004500
		public TCSBM_TestItem GetModel(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,EnrolItemId,Name from TCSBM_TestItem ");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			TCSBM_TestItem tcsbm_TestItem = new TCSBM_TestItem();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			TCSBM_TestItem result;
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

		// Token: 0x0600003F RID: 63 RVA: 0x000063B8 File Offset: 0x000045B8
		public TCSBM_TestItem DataRowToModel(DataRow row)
		{
			TCSBM_TestItem tcsbm_TestItem = new TCSBM_TestItem();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					tcsbm_TestItem.Id = int.Parse(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					tcsbm_TestItem.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					tcsbm_TestItem.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["EnrolItemId"] != null && row["EnrolItemId"].ToString() != "")
				{
					tcsbm_TestItem.EnrolItemId = new int?(int.Parse(row["EnrolItemId"].ToString()));
				}
				if (row["Name"] != null)
				{
					tcsbm_TestItem.Name = row["Name"].ToString();
				}
			}
			return tcsbm_TestItem;
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00006530 File Offset: 0x00004730
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,EnrolItemId,Name ");
			stringBuilder.Append(" FROM TCSBM_TestItem ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00006598 File Offset: 0x00004798
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,EnrolItemId,Name ");
			stringBuilder.Append(" FROM TCSBM_TestItem ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00006644 File Offset: 0x00004844
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM TCSBM_TestItem ");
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

		// Token: 0x06000043 RID: 67 RVA: 0x000066B8 File Offset: 0x000048B8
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
			stringBuilder.Append(")AS Row, T.*  from TCSBM_TestItem T ");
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
