using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000044 RID: 68
	public class JK_UserAuthority : IJK_UserAuthority
	{
		// Token: 0x060003D4 RID: 980 RVA: 0x00044310 File Offset: 0x00042510
		public bool Exists(Guid UserId, Guid JK_ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@JK_ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			array[1].Value = JK_ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JK_UserAuthority_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x00044394 File Offset: 0x00042594
		public bool Add(JK_UserAuthority model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@JK_ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50),
				new SqlParameter("@UserPwd", SqlDbType.NVarChar, 100),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.UserId;
			array[1].Value = model.JK_ID;
			array[2].Value = model.UserName;
			array[3].Value = model.UserPwd;
			array[4].Value = model.ColumnId;
			array[5].Value = model.ColumnPath;
			array[6].Value = model.CreateTime;
			array[7].Value = model.CreateUserId;
			int num;
			DbHelperSQL.RunProcedure("UP_JK_UserAuthority_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x000444E8 File Offset: 0x000426E8
		public bool Update(JK_UserAuthority model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@JK_ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50),
				new SqlParameter("@UserPwd", SqlDbType.NVarChar, 100),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100)
			};
			array[0].Value = model.UserId;
			array[1].Value = model.JK_ID;
			array[2].Value = model.UserName;
			array[3].Value = model.UserPwd;
			array[4].Value = model.ColumnId;
			array[5].Value = model.ColumnPath;
			DbHelperSQL.RunProcedure("UP_JK_UserAuthority_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x000445F8 File Offset: 0x000427F8
		public bool Delete(Guid UserId, Guid JK_ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@JK_ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			array[1].Value = JK_ID;
			DbHelperSQL.RunProcedure("UP_JK_UserAuthority_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x00044678 File Offset: 0x00042878
		public JK_UserAuthority GetModel(Guid UserId, Guid JK_ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@JK_ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			array[1].Value = JK_ID;
			JK_UserAuthority jk_UserAuthority = new JK_UserAuthority();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JK_UserAuthority_GetModel", array, "ds", null);
			JK_UserAuthority result;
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

		// Token: 0x060003D9 RID: 985 RVA: 0x00044734 File Offset: 0x00042934
		public JK_UserAuthority DataRowToModel(DataRow row)
		{
			JK_UserAuthority jk_UserAuthority = new JK_UserAuthority();
			if (row != null)
			{
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					jk_UserAuthority.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["JK_ID"] != null && row["JK_ID"].ToString() != "")
				{
					jk_UserAuthority.JK_ID = new Guid(row["JK_ID"].ToString());
				}
				if (row["UserName"] != null)
				{
					jk_UserAuthority.UserName = row["UserName"].ToString();
				}
				if (row["UserPwd"] != null)
				{
					jk_UserAuthority.UserPwd = row["UserPwd"].ToString();
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					jk_UserAuthority.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					jk_UserAuthority.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					jk_UserAuthority.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["CreateUserId"] != null && row["CreateUserId"].ToString() != "")
				{
					jk_UserAuthority.CreateUserId = new Guid(row["CreateUserId"].ToString());
				}
			}
			return jk_UserAuthority;
		}

		// Token: 0x060003DA RID: 986 RVA: 0x00044978 File Offset: 0x00042B78
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select UserId,JK_ID,UserName,UserPwd,ColumnId,ColumnPath,CreateTime,CreateUserId ");
			stringBuilder.Append(" FROM JK_UserAuthority ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003DB RID: 987 RVA: 0x000449E0 File Offset: 0x00042BE0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" UserId,JK_ID,UserName,UserPwd,ColumnId,ColumnPath,CreateTime,CreateUserId ");
			stringBuilder.Append(" FROM JK_UserAuthority ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003DC RID: 988 RVA: 0x00044A8C File Offset: 0x00042C8C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JK_UserAuthority ");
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

		// Token: 0x060003DD RID: 989 RVA: 0x00044B00 File Offset: 0x00042D00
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
				stringBuilder.Append("order by T.JK_ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from JK_UserAuthority T ");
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
