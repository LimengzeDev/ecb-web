using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using SH.Model;
using YunEdu.DBUtility;

namespace SH.BLL
{
	// Token: 0x02000006 RID: 6
	public class sh_building
	{
		// Token: 0x0600002B RID: 43 RVA: 0x0000452C File Offset: 0x0000272C
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from sh_building");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00004594 File Offset: 0x00002794
		public bool Add(sh_building model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into sh_building(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,Name,Character,OrderId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@Name,@Character,@OrderId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@Character", SqlDbType.NVarChar, 1),
				new SqlParameter("@OrderId", SqlDbType.Int, 4)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.Name;
			array[4].Value = model.Character;
			array[5].Value = model.OrderId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x000046DC File Offset: 0x000028DC
		public bool Update(sh_building model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update sh_building set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("Name=@Name,");
			stringBuilder.Append("Character=@Character,");
			stringBuilder.Append("OrderId=@OrderId");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@Character", SqlDbType.NVarChar, 1),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.Name;
			array[3].Value = model.Character;
			array[4].Value = model.OrderId;
			array[5].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00004848 File Offset: 0x00002A48
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from sh_building ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x000048C8 File Offset: 0x00002AC8
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from sh_building ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00004924 File Offset: 0x00002B24
		public sh_building GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,Name,Character,OrderId from sh_building ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			sh_building sh_building = new sh_building();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			sh_building result;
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

		// Token: 0x06000031 RID: 49 RVA: 0x000049DC File Offset: 0x00002BDC
		public sh_building DataRowToModel(DataRow row)
		{
			sh_building sh_building = new sh_building();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					sh_building.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					sh_building.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					sh_building.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["Name"] != null)
				{
					sh_building.Name = row["Name"].ToString();
				}
				if (row["Character"] != null)
				{
					sh_building.Character = row["Character"].ToString();
				}
				if (row["OrderId"] != null && row["OrderId"].ToString() != "")
				{
					sh_building.OrderId = new int?(int.Parse(row["OrderId"].ToString()));
				}
			}
			return sh_building;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00004B78 File Offset: 0x00002D78
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,Name,Character,OrderId ");
			stringBuilder.Append(" FROM sh_building ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00004BE0 File Offset: 0x00002DE0
		public DataSet GetList(int Top, string strWhere, string filedOrder, string filed = "*")
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.AppendFormat(" {0} ", filed);
			stringBuilder.Append(" FROM sh_building ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00004C8C File Offset: 0x00002E8C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM sh_building ");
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

		// Token: 0x06000035 RID: 53 RVA: 0x00004D00 File Offset: 0x00002F00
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
			stringBuilder.Append(")AS Row, T.*  from sh_building T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00004DC4 File Offset: 0x00002FC4
		public DataSet GetTreeData(int columnId)
		{
			string text = "SELECT cast(id as Nvarchar(64)) as 'id',Name name,cast(@ColumnId as nvarchar) pId,'false' isParent,'building' nType FROM dbo.sh_building where ColumnId=@ColumnId order by OrderId,Name";
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = columnId;
			return DbHelperSQL.Query(text.ToString(), array, null);
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00004E10 File Offset: 0x00003010
		public int GetRecordCount(int columnId, string name)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM sh_building ");
			stringBuilder.Append(" where ColumnId=@ColumnId and Name=@Name");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50)
			};
			array[0].Value = columnId;
			array[1].Value = name;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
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

		// Token: 0x06000038 RID: 56 RVA: 0x00004EB0 File Offset: 0x000030B0
		public sh_building GetModel(int columnId, string name)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select top 1 * FROM sh_building ");
			stringBuilder.Append(" where ColumnId=@ColumnId and Name=@Name");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50)
			};
			array[0].Value = columnId;
			array[1].Value = name;
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			sh_building result;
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
	}
}
