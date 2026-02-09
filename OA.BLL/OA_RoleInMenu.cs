using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000058 RID: 88
	public class OA_RoleInMenu
	{
		// Token: 0x060004AD RID: 1197 RVA: 0x0004BA74 File Offset: 0x00049C74
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("RoleMenuID", "OA_RoleInMenu");
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x0004BA88 File Offset: 0x00049C88
		public bool Exists(int RoleMenuID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_RoleInMenu");
			stringBuilder.Append(" where RoleMenuID=@RoleMenuID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RoleMenuID", SqlDbType.Int, 4)
			};
			array[0].Value = RoleMenuID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x0004BAE8 File Offset: 0x00049CE8
		public int Add(OA_RoleInMenu model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_RoleInMenu(");
			stringBuilder.Append("RoleID,MenuID)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@RoleID,@MenuID)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RoleID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@MenuID", SqlDbType.Int, 4)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.MenuID;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x0004BBA0 File Offset: 0x00049DA0
		public bool Update(OA_RoleInMenu model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_RoleInMenu set ");
			stringBuilder.Append("RoleID=@RoleID,");
			stringBuilder.Append("MenuID=@MenuID");
			stringBuilder.Append(" where RoleMenuID=@RoleMenuID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RoleID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@MenuID", SqlDbType.Int, 4),
				new SqlParameter("@RoleMenuID", SqlDbType.Int, 4)
			};
			array[0].Value = model.RoleID;
			array[1].Value = model.MenuID;
			array[2].Value = model.RoleMenuID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x0004BC6C File Offset: 0x00049E6C
		public bool Delete(int RoleMenuID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_RoleInMenu ");
			stringBuilder.Append(" where RoleMenuID=@RoleMenuID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RoleMenuID", SqlDbType.Int, 4)
			};
			array[0].Value = RoleMenuID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x0004BCD4 File Offset: 0x00049ED4
		public bool DeleteList(string RoleMenuIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_RoleInMenu ");
			stringBuilder.Append(" where RoleMenuID in (" + RoleMenuIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x0004BD20 File Offset: 0x00049F20
		public OA_RoleInMenu GetModel(int RoleMenuID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 RoleMenuID,RoleID,MenuID from OA_RoleInMenu ");
			stringBuilder.Append(" where RoleMenuID=@RoleMenuID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@RoleMenuID", SqlDbType.Int, 4)
			};
			array[0].Value = RoleMenuID;
			new OA_RoleInMenu();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x0004BDC0 File Offset: 0x00049FC0
		public OA_RoleInMenu DataRowToModel(DataRow row)
		{
			OA_RoleInMenu oa_RoleInMenu = new OA_RoleInMenu();
			if (row != null)
			{
				if (row["RoleMenuID"] != null && row["RoleMenuID"].ToString() != "")
				{
					oa_RoleInMenu.RoleMenuID = int.Parse(row["RoleMenuID"].ToString());
				}
				if (row["RoleID"] != null && row["RoleID"].ToString() != "")
				{
					oa_RoleInMenu.RoleID = new Guid(row["RoleID"].ToString());
				}
				if (row["MenuID"] != null && row["MenuID"].ToString() != "")
				{
					oa_RoleInMenu.MenuID = new int?(int.Parse(row["MenuID"].ToString()));
				}
			}
			return oa_RoleInMenu;
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x0004BEAC File Offset: 0x0004A0AC
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select RoleMenuID,RoleID,MenuID ");
			stringBuilder.Append(" FROM OA_RoleInMenu ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x0004BF08 File Offset: 0x0004A108
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" RoleMenuID,RoleID,MenuID ");
			stringBuilder.Append(" FROM OA_RoleInMenu ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x0004BFA0 File Offset: 0x0004A1A0
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_RoleInMenu ");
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

		// Token: 0x060004B8 RID: 1208 RVA: 0x0004BFFC File Offset: 0x0004A1FC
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
				stringBuilder.Append("order by T.RoleMenuID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_RoleInMenu T ");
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
