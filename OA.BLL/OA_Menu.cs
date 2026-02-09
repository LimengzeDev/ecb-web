using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000055 RID: 85
	public class OA_Menu
	{
		// Token: 0x0600047E RID: 1150 RVA: 0x000497C8 File Offset: 0x000479C8
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("MenuID", "OA_Menu");
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x000497DC File Offset: 0x000479DC
		public bool Exists(int MenuID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_Menu");
			stringBuilder.Append(" where MenuID=@MenuID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MenuID", SqlDbType.Int, 4)
			};
			array[0].Value = MenuID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x0004983C File Offset: 0x00047A3C
		public bool Add(OA_Menu model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_Menu(");
			stringBuilder.Append("MenuID,MenuName,LoweredMenuName,ModuleName,MenuUrl,ActiveMenu,ParentID,MenuDepth,OrderID,IcoCss,IsVisible,IsGlobal,Target)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@MenuID,@MenuName,@LoweredMenuName,@ModuleName,@MenuUrl,@ActiveMenu,@ParentID,@MenuDepth,@OrderID,@IcoCss,@IsVisible,@IsGlobal,@Target)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MenuID", SqlDbType.Int, 4),
				new SqlParameter("@MenuName", SqlDbType.VarChar, 50),
				new SqlParameter("@LoweredMenuName", SqlDbType.VarChar, 50),
				new SqlParameter("@ModuleName", SqlDbType.VarChar, 50),
				new SqlParameter("@MenuUrl", SqlDbType.VarChar, 500),
				new SqlParameter("@ActiveMenu", SqlDbType.VarChar, 50),
				new SqlParameter("@ParentID", SqlDbType.Int, 4),
				new SqlParameter("@MenuDepth", SqlDbType.Int, 4),
				new SqlParameter("@OrderID", SqlDbType.Int, 4),
				new SqlParameter("@IcoCss", SqlDbType.VarChar, 50),
				new SqlParameter("@IsVisible", SqlDbType.Bit, 1),
				new SqlParameter("@IsGlobal", SqlDbType.Bit, 1),
				new SqlParameter("@Target", SqlDbType.VarChar, 50)
			};
			array[0].Value = model.MenuID;
			array[1].Value = model.MenuName;
			array[2].Value = model.LoweredMenuName;
			array[3].Value = model.ModuleName;
			array[4].Value = model.MenuUrl;
			array[5].Value = model.ActiveMenu;
			array[6].Value = model.ParentID;
			array[7].Value = model.MenuDepth;
			array[8].Value = model.OrderID;
			array[9].Value = model.IcoCss;
			array[10].Value = model.IsVisible;
			array[11].Value = model.IsGlobal;
			array[12].Value = model.Target;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x00049A50 File Offset: 0x00047C50
		public bool Update(OA_Menu model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_Menu set ");
			stringBuilder.Append("MenuName=@MenuName,");
			stringBuilder.Append("LoweredMenuName=@LoweredMenuName,");
			stringBuilder.Append("ModuleName=@ModuleName,");
			stringBuilder.Append("MenuUrl=@MenuUrl,");
			stringBuilder.Append("ActiveMenu=@ActiveMenu,");
			stringBuilder.Append("ParentID=@ParentID,");
			stringBuilder.Append("MenuDepth=@MenuDepth,");
			stringBuilder.Append("OrderID=@OrderID,");
			stringBuilder.Append("IcoCss=@IcoCss,");
			stringBuilder.Append("IsVisible=@IsVisible,");
			stringBuilder.Append("IsGlobal=@IsGlobal,");
			stringBuilder.Append("Target=@Target");
			stringBuilder.Append(" where MenuID=@MenuID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MenuName", SqlDbType.VarChar, 50),
				new SqlParameter("@LoweredMenuName", SqlDbType.VarChar, 50),
				new SqlParameter("@ModuleName", SqlDbType.VarChar, 50),
				new SqlParameter("@MenuUrl", SqlDbType.VarChar, 500),
				new SqlParameter("@ActiveMenu", SqlDbType.VarChar, 50),
				new SqlParameter("@ParentID", SqlDbType.Int, 4),
				new SqlParameter("@MenuDepth", SqlDbType.Int, 4),
				new SqlParameter("@OrderID", SqlDbType.Int, 4),
				new SqlParameter("@IcoCss", SqlDbType.VarChar, 50),
				new SqlParameter("@IsVisible", SqlDbType.Bit, 1),
				new SqlParameter("@IsGlobal", SqlDbType.Bit, 1),
				new SqlParameter("@Target", SqlDbType.VarChar, 50),
				new SqlParameter("@MenuID", SqlDbType.Int, 4)
			};
			array[0].Value = model.MenuName;
			array[1].Value = model.LoweredMenuName;
			array[2].Value = model.ModuleName;
			array[3].Value = model.MenuUrl;
			array[4].Value = model.ActiveMenu;
			array[5].Value = model.ParentID;
			array[6].Value = model.MenuDepth;
			array[7].Value = model.OrderID;
			array[8].Value = model.IcoCss;
			array[9].Value = model.IsVisible;
			array[10].Value = model.IsGlobal;
			array[11].Value = model.Target;
			array[12].Value = model.MenuID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x00049CDC File Offset: 0x00047EDC
		public bool Delete(int MenuID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Menu ");
			stringBuilder.Append(" where MenuID=@MenuID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MenuID", SqlDbType.Int, 4)
			};
			array[0].Value = MenuID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x00049D44 File Offset: 0x00047F44
		public bool DeleteList(string MenuIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Menu ");
			stringBuilder.Append(" where MenuID in (" + MenuIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x00049D90 File Offset: 0x00047F90
		public OA_Menu GetModel(int MenuID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 MenuID,MenuName,LoweredMenuName,ModuleName,MenuUrl,ActiveMenu,ParentID,MenuDepth,OrderID,IcoCss,IsVisible,IsGlobal,Target from OA_Menu ");
			stringBuilder.Append(" where MenuID=@MenuID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MenuID", SqlDbType.Int, 4)
			};
			array[0].Value = MenuID;
			new OA_Menu();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x00049E30 File Offset: 0x00048030
		public OA_Menu DataRowToModel(DataRow row)
		{
			OA_Menu oa_Menu = new OA_Menu();
			if (row != null)
			{
				if (row["MenuID"] != null && row["MenuID"].ToString() != "")
				{
					oa_Menu.MenuID = int.Parse(row["MenuID"].ToString());
				}
				if (row["MenuName"] != null)
				{
					oa_Menu.MenuName = row["MenuName"].ToString();
				}
				if (row["LoweredMenuName"] != null)
				{
					oa_Menu.LoweredMenuName = row["LoweredMenuName"].ToString();
				}
				if (row["ModuleName"] != null)
				{
					oa_Menu.ModuleName = row["ModuleName"].ToString();
				}
				if (row["MenuUrl"] != null)
				{
					oa_Menu.MenuUrl = row["MenuUrl"].ToString();
				}
				if (row["ActiveMenu"] != null)
				{
					oa_Menu.ActiveMenu = row["ActiveMenu"].ToString();
				}
				if (row["ParentID"] != null && row["ParentID"].ToString() != "")
				{
					oa_Menu.ParentID = new int?(int.Parse(row["ParentID"].ToString()));
				}
				if (row["MenuDepth"] != null && row["MenuDepth"].ToString() != "")
				{
					oa_Menu.MenuDepth = new int?(int.Parse(row["MenuDepth"].ToString()));
				}
				if (row["OrderID"] != null && row["OrderID"].ToString() != "")
				{
					oa_Menu.OrderID = new int?(int.Parse(row["OrderID"].ToString()));
				}
				if (row["IcoCss"] != null)
				{
					oa_Menu.IcoCss = row["IcoCss"].ToString();
				}
				if (row["IsVisible"] != null && row["IsVisible"].ToString() != "")
				{
					if (row["IsVisible"].ToString() == "1" || row["IsVisible"].ToString().ToLower() == "true")
					{
						oa_Menu.IsVisible = true;
					}
					else
					{
						oa_Menu.IsVisible = false;
					}
				}
				if (row["IsGlobal"] != null && row["IsGlobal"].ToString() != "")
				{
					if (row["IsGlobal"].ToString() == "1" || row["IsGlobal"].ToString().ToLower() == "true")
					{
						oa_Menu.IsGlobal = true;
					}
					else
					{
						oa_Menu.IsGlobal = false;
					}
				}
				if (row["Target"] != null)
				{
					oa_Menu.Target = row["Target"].ToString();
				}
			}
			return oa_Menu;
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x0004A14C File Offset: 0x0004834C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select MenuID,MenuName,LoweredMenuName,ModuleName,MenuUrl,ActiveMenu,ParentID,MenuDepth,OrderID,IcoCss,IsVisible,IsGlobal,Target ");
			stringBuilder.Append(" FROM OA_Menu ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x0004A1A8 File Offset: 0x000483A8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" MenuID,MenuName,LoweredMenuName,ModuleName,MenuUrl,ActiveMenu,ParentID,MenuDepth,OrderID,IcoCss,IsVisible,IsGlobal,Target ");
			stringBuilder.Append(" FROM OA_Menu ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x0004A240 File Offset: 0x00048440
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_Menu ");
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

		// Token: 0x06000489 RID: 1161 RVA: 0x0004A29C File Offset: 0x0004849C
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
				stringBuilder.Append("order by T.MenuID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_Menu T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x0004A350 File Offset: 0x00048550
		public DataSet GetNavListByRoleName(string roleName)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@roleName", SqlDbType.VarChar, 50)
			};
			array[0].Value = roleName;
			return DbHelperSQL.RunProcedure("UP_Authority_GetNavListByRoleID", array, "ds", null);
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x0004A394 File Offset: 0x00048594
		public bool UpdateByRoleName(string roleName, string menus)
		{
			bool result = false;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@roleName", SqlDbType.VarChar, 50),
				new SqlParameter("@menus", SqlDbType.VarChar, 2000)
			};
			array[0].Value = roleName;
			array[1].Value = menus;
			SqlDataReader sqlDataReader = DbHelperSQL.RunProcedure("UP_Authority_UpdateByRoleID", array, null);
			while (sqlDataReader.Read())
			{
				result = true;
			}
			sqlDataReader.Close();
			return result;
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x0004A404 File Offset: 0x00048604
		public bool validataMenu(string ModuleName, string roleName)
		{
			bool result = false;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ModuleName", SqlDbType.NVarChar),
				new SqlParameter("@RoleName", SqlDbType.VarChar, 50)
			};
			array[0].Value = ModuleName;
			array[1].Value = roleName;
			SqlDataReader sqlDataReader = DbHelperSQL.RunProcedure("UP_Authority_validataModule", array, null);
			while (sqlDataReader.Read())
			{
				result = true;
			}
			sqlDataReader.Close();
			return result;
		}
	}
}
