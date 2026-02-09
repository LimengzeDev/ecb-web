using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WXZB.Model;
using YunEdu.DBUtility;

namespace WXZB.BLL
{
	// Token: 0x0200000E RID: 14
	public class ZB_DivisionUser
	{
		// Token: 0x060000B9 RID: 185 RVA: 0x0000DC94 File Offset: 0x0000BE94
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ZB_DivisionUser");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000BA RID: 186 RVA: 0x0000DCFC File Offset: 0x0000BEFC
		public bool Add(ZB_DivisionUser model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ZB_DivisionUser(");
			stringBuilder.Append("Id,GroupId,Name,UserId,ColumnId,ColumnPath,CreatorId,CreateDate,UserName)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@GroupId,@Name,@UserId,@ColumnId,@ColumnPath,@CreatorId,@CreateDate,@UserName)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GroupId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@CreatorId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50)
			};
			array[0].Value = model.Id;
			array[1].Value = model.GroupId;
			array[2].Value = model.Name;
			array[3].Value = model.UserId;
			array[4].Value = model.ColumnId;
			array[5].Value = model.ColumnPath;
			array[6].Value = model.CreatorId;
			array[7].Value = model.CreateDate;
			array[8].Value = model.UserName;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000BB RID: 187 RVA: 0x0000DEB4 File Offset: 0x0000C0B4
		public bool Update(ZB_DivisionUser model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ZB_DivisionUser set ");
			stringBuilder.Append("GroupId=@GroupId,");
			stringBuilder.Append("Name=@Name,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("CreatorId=@CreatorId,");
			stringBuilder.Append("CreateDate=@CreateDate");
			stringBuilder.Append("UserName=@UserName");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@GroupId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Name", SqlDbType.NVarChar, 50),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@CreatorId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50)
			};
			array[0].Value = model.Id;
			array[1].Value = model.GroupId;
			array[2].Value = model.Name;
			array[3].Value = model.UserId;
			array[4].Value = model.ColumnId;
			array[5].Value = model.ColumnPath;
			array[6].Value = model.CreatorId;
			array[7].Value = model.CreateDate;
			array[8].Value = model.UserName;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000BC RID: 188 RVA: 0x0000E0A4 File Offset: 0x0000C2A4
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_DivisionUser ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000BD RID: 189 RVA: 0x0000E124 File Offset: 0x0000C324
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_DivisionUser ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000BE RID: 190 RVA: 0x0000E180 File Offset: 0x0000C380
		public ZB_DivisionUser GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,GroupId,Name,UserId,ColumnId,ColumnPath,CreatorId,CreateDate,UserName from ZB_DivisionUser ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ZB_DivisionUser zb_DivisionUser = new ZB_DivisionUser();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ZB_DivisionUser result;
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

		// Token: 0x060000BF RID: 191 RVA: 0x0000E238 File Offset: 0x0000C438
		public ZB_DivisionUser DataRowToModel(DataRow row)
		{
			ZB_DivisionUser zb_DivisionUser = new ZB_DivisionUser();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					zb_DivisionUser.Id = new Guid(row["Id"].ToString());
				}
				if (row["GroupId"] != null && row["GroupId"].ToString() != "")
				{
					zb_DivisionUser.GroupId = new Guid(row["GroupId"].ToString());
				}
				if (row["Name"] != null)
				{
					zb_DivisionUser.Name = row["Name"].ToString();
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					zb_DivisionUser.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					zb_DivisionUser.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					zb_DivisionUser.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["CreatorId"] != null && row["CreatorId"].ToString() != "")
				{
					zb_DivisionUser.CreatorId = new Guid(row["CreatorId"].ToString());
				}
				if (row["CreateDate"] != null && row["CreateDate"].ToString() != "")
				{
					zb_DivisionUser.CreateDate = new DateTime?(DateTime.Parse(row["CreateDate"].ToString()));
				}
				if (row["UserName"] != null)
				{
					zb_DivisionUser.UserName = row["UserName"].ToString();
				}
			}
			return zb_DivisionUser;
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x0000E4C8 File Offset: 0x0000C6C8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select row_number() over(order by CreateDate) as No, Id,GroupId,Name,UserId,ColumnId,ColumnPath,CreatorId,CreateDate,UserName ");
			stringBuilder.Append(" FROM ZB_DivisionUser ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x0000E530 File Offset: 0x0000C730
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,GroupId,Name,UserId,ColumnId,ColumnPath,CreatorId,CreateDate,UserName ");
			stringBuilder.Append(" FROM ZB_DivisionUser ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x0000E5DC File Offset: 0x0000C7DC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ZB_DivisionUser ");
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

		// Token: 0x060000C3 RID: 195 RVA: 0x0000E650 File Offset: 0x0000C850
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
			stringBuilder.Append(")AS Row, T.*  from ZB_DivisionUser T ");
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
