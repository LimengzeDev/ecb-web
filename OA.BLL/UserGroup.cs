using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x0200005A RID: 90
	public class UserGroup
	{
		// Token: 0x060004D0 RID: 1232 RVA: 0x0004E504 File Offset: 0x0004C704
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from UserGroup");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x0004E564 File Offset: 0x0004C764
		public bool Add(UserGroup model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into UserGroup(");
			stringBuilder.Append("Id,ColumnID,ColumnPath,GroupName,RoleLevel,Creator,EduTypeCode,IsDefault,OrderId,IsSystem)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnID,@ColumnPath,@GroupName,@RoleLevel,@Creator,@EduTypeCode,@IsDefault,@OrderId,@IsSystem)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@GroupName", SqlDbType.NVarChar, 100),
				new SqlParameter("@RoleLevel", SqlDbType.Int, 4),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@EduTypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@IsDefault", SqlDbType.Bit, 1),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@IsSystem", SqlDbType.Bit, 1)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnID;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.GroupName;
			array[4].Value = model.RoleLevel;
			array[5].Value = model.Creator;
			array[6].Value = model.EduTypeCode;
			array[7].Value = model.IsDefault;
			array[8].Value = model.OrderId;
			array[9].Value = model.IsSystem;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x0004E718 File Offset: 0x0004C918
		public bool Update(UserGroup model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update UserGroup set ");
			stringBuilder.Append("ColumnID=@ColumnID,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("GroupName=@GroupName,");
			stringBuilder.Append("RoleLevel=@RoleLevel,");
			stringBuilder.Append("Creator=@Creator,");
			stringBuilder.Append("EduTypeCode=@EduTypeCode,");
			stringBuilder.Append("IsDefault=@IsDefault,");
			stringBuilder.Append("OrderId=@OrderId,");
			stringBuilder.Append("IsSystem=@IsSystem");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@GroupName", SqlDbType.NVarChar, 100),
				new SqlParameter("@RoleLevel", SqlDbType.Int, 4),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@EduTypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@IsDefault", SqlDbType.Bit, 1),
				new SqlParameter("@OrderId", SqlDbType.Int, 4),
				new SqlParameter("@IsSystem", SqlDbType.Bit, 1),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnID;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.GroupName;
			array[3].Value = model.RoleLevel;
			array[4].Value = model.Creator;
			array[5].Value = model.EduTypeCode;
			array[6].Value = model.IsDefault;
			array[7].Value = model.OrderId;
			array[8].Value = model.IsSystem;
			array[9].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x0004E920 File Offset: 0x0004CB20
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from UserGroup ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x0004E988 File Offset: 0x0004CB88
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from UserGroup ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x0004E9D4 File Offset: 0x0004CBD4
		public UserGroup GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnID,ColumnPath,GroupName,RoleLevel,Creator,EduTypeCode,IsDefault,OrderId,IsSystem from UserGroup ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			new UserGroup();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x0004EA74 File Offset: 0x0004CC74
		public UserGroup DataRowToModel(DataRow row)
		{
			UserGroup userGroup = new UserGroup();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					userGroup.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnID"] != null && row["ColumnID"].ToString() != "")
				{
					userGroup.ColumnID = new int?(int.Parse(row["ColumnID"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					userGroup.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["GroupName"] != null)
				{
					userGroup.GroupName = row["GroupName"].ToString();
				}
				if (row["RoleLevel"] != null && row["RoleLevel"].ToString() != "")
				{
					userGroup.RoleLevel = new int?(int.Parse(row["RoleLevel"].ToString()));
				}
				if (row["Creator"] != null && row["Creator"].ToString() != "")
				{
					userGroup.Creator = new Guid(row["Creator"].ToString());
				}
				if (row["EduTypeCode"] != null)
				{
					userGroup.EduTypeCode = row["EduTypeCode"].ToString();
				}
				if (row["IsDefault"] != null && row["IsDefault"].ToString() != "")
				{
					if (row["IsDefault"].ToString() == "1" || row["IsDefault"].ToString().ToLower() == "true")
					{
						userGroup.IsDefault = true;
					}
					else
					{
						userGroup.IsDefault = false;
					}
				}
				if (row["OrderId"] != null && row["OrderId"].ToString() != "")
				{
					userGroup.OrderId = new int?(int.Parse(row["OrderId"].ToString()));
				}
				if (row["IsSystem"] != null && row["IsSystem"].ToString() != "")
				{
					if (row["IsSystem"].ToString() == "1" || row["IsSystem"].ToString().ToLower() == "true")
					{
						userGroup.IsSystem = true;
					}
					else
					{
						userGroup.IsSystem = false;
					}
				}
			}
			return userGroup;
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x0004ED48 File Offset: 0x0004CF48
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnID,ColumnPath,GroupName,RoleLevel,Creator,EduTypeCode,IsDefault,OrderId,IsSystem ");
			stringBuilder.Append(" FROM UserGroup ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x0004EDA4 File Offset: 0x0004CFA4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnID,ColumnPath,GroupName,RoleLevel,Creator,EduTypeCode,IsDefault,OrderId,IsSystem ");
			stringBuilder.Append(" FROM UserGroup ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x0004EE3C File Offset: 0x0004D03C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM UserGroup ");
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

		// Token: 0x060004DA RID: 1242 RVA: 0x0004EE98 File Offset: 0x0004D098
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
			stringBuilder.Append(")AS Row, T.*  from UserGroup T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x0004EF4C File Offset: 0x0004D14C
		public UserGroup GetModel(string GroupName, string EduTypeCode, int columnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnID,ColumnPath,GroupName,RoleLevel,Creator,EduTypeCode,IsDefault,OrderId,IsSystem from UserGroup ");
			stringBuilder.Append(" where GroupName=@GroupName and EduTypeCode=@EduTypeCode and IsSystem = 1 and ColumnID=@ColumnID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GroupName", SqlDbType.NVarChar, 100),
				new SqlParameter("@EduTypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4)
			};
			array[0].Value = GroupName;
			array[1].Value = EduTypeCode;
			array[2].Value = columnId;
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x0004F018 File Offset: 0x0004D218
		public UserGroup GetModel(string EduTypeCode, int columnId)
		{
			if (string.IsNullOrEmpty(EduTypeCode))
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnID,ColumnPath,GroupName,RoleLevel,Creator,EduTypeCode,IsDefault,OrderId,IsSystem from UserGroup ");
			stringBuilder.Append(" where EduTypeCode=@EduTypeCode and IsSystem = 1 and ColumnID=@ColumnID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@EduTypeCode", SqlDbType.NVarChar, 10),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4)
			};
			array[0].Value = EduTypeCode;
			array[1].Value = columnId;
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}
	}
}
