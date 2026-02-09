using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using XSDA.Model;
using YunEdu.DBUtility;

namespace XSDA.BLL
{
	// Token: 0x02000014 RID: 20
	public class DA_ZD_CommentItems
	{
		// Token: 0x060000FA RID: 250 RVA: 0x0000EAF0 File Offset: 0x0000CCF0
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_DA_ZD_CommentItems_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060000FB RID: 251 RVA: 0x0000EB3C File Offset: 0x0000CD3C
		public bool Add(DA_ZD_CommentItems model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@CreatorUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@ModifyUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModifyTime", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.Name;
			array[2].Value = model.SchoolColumnId;
			array[3].Value = model.OrderId;
			array[4].Value = model.CreatorUserId;
			array[5].Value = model.CreateTime;
			array[6].Value = model.ModifyUserId;
			array[7].Value = model.ModifyTime;
			int num;
			DbHelperSQL.RunProcedure("UP_DA_ZD_CommentItems_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000FC RID: 252 RVA: 0x0000EC78 File Offset: 0x0000CE78
		public bool Update(DA_ZD_CommentItems model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@CreatorUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@ModifyUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ModifyTime", SqlDbType.DateTime)
			};
			array[0].Value = model.ID;
			array[1].Value = model.Name;
			array[2].Value = model.SchoolColumnId;
			array[3].Value = model.OrderId;
			array[4].Value = model.CreatorUserId;
			array[5].Value = model.CreateTime;
			array[6].Value = model.ModifyUserId;
			array[7].Value = model.ModifyTime;
			DbHelperSQL.RunProcedure("UP_DA_ZD_CommentItems_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000FD RID: 253 RVA: 0x0000EDB8 File Offset: 0x0000CFB8
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_DA_ZD_CommentItems_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060000FE RID: 254 RVA: 0x0000EE08 File Offset: 0x0000D008
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from DA_ZD_CommentItems ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000FF RID: 255 RVA: 0x0000EE54 File Offset: 0x0000D054
		public DA_ZD_CommentItems GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			new DA_ZD_CommentItems();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_DA_ZD_CommentItems_GetModel", array, "ds", null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000100 RID: 256 RVA: 0x0000EEDC File Offset: 0x0000D0DC
		public DA_ZD_CommentItems DataRowToModel(DataRow row)
		{
			DA_ZD_CommentItems da_ZD_CommentItems = new DA_ZD_CommentItems();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					da_ZD_CommentItems.ID = new Guid(row["ID"].ToString());
				}
				if (row["Name"] != null)
				{
					da_ZD_CommentItems.Name = row["Name"].ToString();
				}
				if (row["SchoolColumnId"] != null && row["SchoolColumnId"].ToString() != "")
				{
					da_ZD_CommentItems.SchoolColumnId = new int?(int.Parse(row["SchoolColumnId"].ToString()));
				}
				if (row["OrderId"] != null && row["OrderId"].ToString() != "")
				{
					da_ZD_CommentItems.OrderId = new int?(int.Parse(row["OrderId"].ToString()));
				}
				if (row["CreatorUserId"] != null && row["CreatorUserId"].ToString() != "")
				{
					da_ZD_CommentItems.CreatorUserId = new Guid(row["CreatorUserId"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					da_ZD_CommentItems.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["ModifyUserId"] != null && row["ModifyUserId"].ToString() != "")
				{
					da_ZD_CommentItems.ModifyUserId = new Guid(row["ModifyUserId"].ToString());
				}
				if (row["ModifyTime"] != null && row["ModifyTime"].ToString() != "")
				{
					da_ZD_CommentItems.ModifyTime = new DateTime?(DateTime.Parse(row["ModifyTime"].ToString()));
				}
			}
			return da_ZD_CommentItems;
		}

		// Token: 0x06000101 RID: 257 RVA: 0x0000F10C File Offset: 0x0000D30C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,Name,SchoolColumnId,OrderId,CreatorUserId,CreateTime,ModifyUserId,ModifyTime ");
			stringBuilder.Append(" FROM DA_ZD_CommentItems ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000102 RID: 258 RVA: 0x0000F168 File Offset: 0x0000D368
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,Name,SchoolColumnId,OrderId,CreatorUserId,CreateTime,ModifyUserId,ModifyTime ");
			stringBuilder.Append(" FROM DA_ZD_CommentItems ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000103 RID: 259 RVA: 0x0000F200 File Offset: 0x0000D400
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM DA_ZD_CommentItems ");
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

		// Token: 0x06000104 RID: 260 RVA: 0x0000F25C File Offset: 0x0000D45C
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
			stringBuilder.Append(")AS Row, T.*  from DA_ZD_CommentItems T ");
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
