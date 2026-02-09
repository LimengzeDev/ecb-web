using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x0200004D RID: 77
	public class OA_Topic_Type
	{
		// Token: 0x0600040F RID: 1039 RVA: 0x00042C24 File Offset: 0x00040E24
		public bool Exists(int ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_Topic_Type");
			stringBuilder.Append(" where ID=@ID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.Int, 4)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x00042C84 File Offset: 0x00040E84
		public int Add(OA_Topic_Type model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_Topic_Type(");
			stringBuilder.Append("Name,AreaId,AreaPath)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Name,@AreaId,@AreaPath)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Name", SqlDbType.NVarChar, 128),
				new SqlParameter("@AreaId", SqlDbType.Int, 4),
				new SqlParameter("@AreaPath", SqlDbType.VarChar, 50)
			};
			array[0].Value = model.Name;
			array[1].Value = model.AreaId;
			array[2].Value = model.AreaPath;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x00042D58 File Offset: 0x00040F58
		public bool Update(OA_Topic_Type model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_Topic_Type set ");
			stringBuilder.Append("Name=@Name,");
			stringBuilder.Append("AreaId=@AreaId,");
			stringBuilder.Append("AreaPath=@AreaPath");
			stringBuilder.Append(" where ID=@ID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Name", SqlDbType.NVarChar, 128),
				new SqlParameter("@AreaId", SqlDbType.Int, 4),
				new SqlParameter("@AreaPath", SqlDbType.VarChar, 50),
				new SqlParameter("@ID", SqlDbType.Int, 4)
			};
			array[0].Value = model.Name;
			array[1].Value = model.AreaId;
			array[2].Value = model.AreaPath;
			array[3].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x00042E4C File Offset: 0x0004104C
		public bool Delete(int ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Topic_Type ");
			stringBuilder.Append(" where ID=@ID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.Int, 4)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x00042EB4 File Offset: 0x000410B4
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Topic_Type ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x00042F00 File Offset: 0x00041100
		public OA_Topic_Type GetModel(int ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,Name,AreaId,AreaPath from OA_Topic_Type ");
			stringBuilder.Append(" where ID=@ID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.Int, 4)
			};
			array[0].Value = ID;
			new OA_Topic_Type();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x00042FA0 File Offset: 0x000411A0
		public OA_Topic_Type DataRowToModel(DataRow row)
		{
			OA_Topic_Type oa_Topic_Type = new OA_Topic_Type();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					oa_Topic_Type.ID = int.Parse(row["ID"].ToString());
				}
				if (row["Name"] != null)
				{
					oa_Topic_Type.Name = row["Name"].ToString();
				}
				if (row["AreaId"] != null && row["AreaId"].ToString() != "")
				{
					oa_Topic_Type.AreaId = new int?(int.Parse(row["AreaId"].ToString()));
				}
				if (row["AreaPath"] != null)
				{
					oa_Topic_Type.AreaPath = row["AreaPath"].ToString();
				}
			}
			return oa_Topic_Type;
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x00043090 File Offset: 0x00041290
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,Name,AreaId,AreaPath ");
			stringBuilder.Append(" FROM OA_Topic_Type ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x000430EC File Offset: 0x000412EC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,Name,AreaId,AreaPath ");
			stringBuilder.Append(" FROM OA_Topic_Type ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x00043184 File Offset: 0x00041384
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_Topic_Type ");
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

		// Token: 0x06000419 RID: 1049 RVA: 0x000431E0 File Offset: 0x000413E0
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
				stringBuilder.Append("order by T.ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_Topic_Type T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x00043294 File Offset: 0x00041494
		public DataSet GetAllList()
		{
			return this.GetList("");
		}
	}
}
