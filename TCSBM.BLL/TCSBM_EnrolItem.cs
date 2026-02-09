using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using TCSBM.Model;
using YunEdu.DBUtility;

namespace TCSBM.BLL
{
	// Token: 0x02000003 RID: 3
	public class TCSBM_EnrolItem
	{
		// Token: 0x0600000E RID: 14 RVA: 0x0000286C File Offset: 0x00000A6C
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("Id", "TCSBM_EnrolItem");
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002890 File Offset: 0x00000A90
		public bool Exists(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from TCSBM_EnrolItem");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000028F4 File Offset: 0x00000AF4
		public bool Add(TCSBM_EnrolItem model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into TCSBM_EnrolItem(");
			stringBuilder.Append("ColumnId,ColumnPath,Name,Code)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ColumnId,@ColumnPath,@Name,@Code)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.NChar, 10),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@Code", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.Name;
			array[3].Value = model.Code;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000029FC File Offset: 0x00000BFC
		public bool Update(TCSBM_EnrolItem model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update TCSBM_EnrolItem set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("Name=@Name,");
			stringBuilder.Append("Code=@Code");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.NChar, 10),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@Code", SqlDbType.NVarChar, 10),
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.Name;
			array[3].Value = model.Code;
			array[4].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002B34 File Offset: 0x00000D34
		public bool Delete(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from TCSBM_EnrolItem ");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002BB0 File Offset: 0x00000DB0
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from TCSBM_EnrolItem ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002C0C File Offset: 0x00000E0C
		public TCSBM_EnrolItem GetModel(int Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,Name,Code from TCSBM_EnrolItem ");
			stringBuilder.Append(" where Id=@Id");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			TCSBM_EnrolItem tcsbm_EnrolItem = new TCSBM_EnrolItem();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			TCSBM_EnrolItem result;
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

		// Token: 0x06000015 RID: 21 RVA: 0x00002CC4 File Offset: 0x00000EC4
		public TCSBM_EnrolItem DataRowToModel(DataRow row)
		{
			TCSBM_EnrolItem tcsbm_EnrolItem = new TCSBM_EnrolItem();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					tcsbm_EnrolItem.Id = int.Parse(row["Id"].ToString());
				}
				if (row["ColumnId"] != null)
				{
					tcsbm_EnrolItem.ColumnId = row["ColumnId"].ToString();
				}
				if (row["ColumnPath"] != null)
				{
					tcsbm_EnrolItem.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["Name"] != null)
				{
					tcsbm_EnrolItem.Name = row["Name"].ToString();
				}
				if (row["Code"] != null)
				{
					tcsbm_EnrolItem.Code = row["Code"].ToString();
				}
			}
			return tcsbm_EnrolItem;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002DE8 File Offset: 0x00000FE8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,Name,Code ");
			stringBuilder.Append(" FROM TCSBM_EnrolItem ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002E50 File Offset: 0x00001050
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,Name,Code ");
			stringBuilder.Append(" FROM TCSBM_EnrolItem ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002EFC File Offset: 0x000010FC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM TCSBM_EnrolItem ");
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

		// Token: 0x06000019 RID: 25 RVA: 0x00002F70 File Offset: 0x00001170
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
			stringBuilder.Append(")AS Row, T.*  from TCSBM_EnrolItem T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00003034 File Offset: 0x00001234
		public string GetName(string EnrolItem)
		{
			string text = "";
			if (EnrolItem != "")
			{
				string[] value = EnrolItem.Split(new string[]
				{
					"|"
				}, StringSplitOptions.RemoveEmptyEntries);
				DataTable dataTable = DbHelperSQL.Query("SELECT Name FROM TCSBM_EnrolItem WHERE Code IN(" + ("'" + string.Join("','", value) + "'") + ")", null).Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					text = text + dataRow[0] + "|";
				}
				if (text != string.Empty)
				{
					text = text.Remove(text.Length - 1);
				}
			}
			return text;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00003150 File Offset: 0x00001350
		public bool Exists(int ColumnId, string Code)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from TCSBM_EnrolItem");
			stringBuilder.Append(" where ColumnId=@ColumnId AND Code=@Code");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@Code", SqlDbType.NVarChar, 50)
			};
			array[0].Value = ColumnId;
			array[1].Value = Code;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000031D0 File Offset: 0x000013D0
		public bool ExistsInTestItem(int EnrolItemId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from TCSBM_TestItem");
			stringBuilder.Append(" where EnrolItemId=@EnrolItemId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@EnrolItemId", SqlDbType.Int, 4)
			};
			array[0].Value = EnrolItemId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}
	}
}
