using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x0200004B RID: 75
	public class OA_Topic_Level
	{
		// Token: 0x060003F4 RID: 1012 RVA: 0x000416F0 File Offset: 0x0003F8F0
		public bool Exists(int ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_Topic_Level");
			stringBuilder.Append(" where ID=@ID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.Int, 4)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x00041750 File Offset: 0x0003F950
		public int Add(OA_Topic_Level model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_Topic_Level(");
			stringBuilder.Append("Name,AreaPath,AreaId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Name,@AreaPath,@AreaId)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@AreaPath", SqlDbType.VarChar, 50),
				new SqlParameter("@AreaId", SqlDbType.Int, 4)
			};
			array[0].Value = model.Name;
			array[1].Value = model.AreaPath;
			array[2].Value = model.AreaId;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x00041824 File Offset: 0x0003FA24
		public bool Update(OA_Topic_Level model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_Topic_Level set ");
			stringBuilder.Append("Name=@Name,");
			stringBuilder.Append("AreaPath=@AreaPath,");
			stringBuilder.Append("AreaId=@AreaId");
			stringBuilder.Append(" where ID=@ID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@AreaPath", SqlDbType.VarChar, 50),
				new SqlParameter("@AreaId", SqlDbType.Int, 4),
				new SqlParameter("@ID", SqlDbType.Int, 4)
			};
			array[0].Value = model.Name;
			array[1].Value = model.AreaPath;
			array[2].Value = model.AreaId;
			array[3].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x00041914 File Offset: 0x0003FB14
		public bool Delete(int ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Topic_Level ");
			stringBuilder.Append(" where ID=@ID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.Int, 4)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x0004197C File Offset: 0x0003FB7C
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Topic_Level ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x000419C8 File Offset: 0x0003FBC8
		public OA_Topic_Level GetModel(int ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,Name,AreaPath,AreaId from OA_Topic_Level ");
			stringBuilder.Append(" where ID=@ID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.Int, 4)
			};
			array[0].Value = ID;
			new OA_Topic_Level();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x00041A68 File Offset: 0x0003FC68
		public OA_Topic_Level DataRowToModel(DataRow row)
		{
			OA_Topic_Level oa_Topic_Level = new OA_Topic_Level();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					oa_Topic_Level.ID = int.Parse(row["ID"].ToString());
				}
				if (row["Name"] != null)
				{
					oa_Topic_Level.Name = row["Name"].ToString();
				}
				if (row["AreaPath"] != null)
				{
					oa_Topic_Level.AreaPath = row["AreaPath"].ToString();
				}
				if (row["AreaId"] != null && row["AreaId"].ToString() != "")
				{
					oa_Topic_Level.AreaId = new int?(int.Parse(row["AreaId"].ToString()));
				}
			}
			return oa_Topic_Level;
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x00041B58 File Offset: 0x0003FD58
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,Name,AreaPath,AreaId ");
			stringBuilder.Append(" FROM OA_Topic_Level ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x00041BB4 File Offset: 0x0003FDB4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,Name,AreaPath,AreaId ");
			stringBuilder.Append(" FROM OA_Topic_Level ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x00041C4C File Offset: 0x0003FE4C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_Topic_Level ");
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

		// Token: 0x060003FE RID: 1022 RVA: 0x00041CA8 File Offset: 0x0003FEA8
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
			stringBuilder.Append(")AS Row, T.*  from OA_Topic_Level T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x00041D5C File Offset: 0x0003FF5C
		public DataSet GetAllList()
		{
			return this.GetList("");
		}
	}
}
