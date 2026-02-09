using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WXZB.Model;
using YunEdu.DBUtility;

namespace WXZB.BLL
{
	// Token: 0x02000015 RID: 21
	public class ZB_QY_User
	{
		// Token: 0x06000116 RID: 278 RVA: 0x000149BC File Offset: 0x00012BBC
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ZB_QY_User");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00014A24 File Offset: 0x00012C24
		public bool Add(ZB_QY_User model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ZB_QY_User(");
			stringBuilder.Append("Id,CompanyId,UserId,UserName,QQ,Phone,Email,Sex,CreateTime,ColumnPath,ColumnId,CName)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@CompanyId,@UserId,@UserName,@QQ,@Phone,@Email,@Sex,@CreateTime,@ColumnPath,@ColumnId,@CName)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CompanyId", SqlDbType.Int, 4),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50),
				new SqlParameter("@QQ", SqlDbType.NVarChar, 50),
				new SqlParameter("@Phone", SqlDbType.NVarChar, 20),
				new SqlParameter("@Email", SqlDbType.NVarChar, 100),
				new SqlParameter("@Sex", SqlDbType.NVarChar, 5),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@CName", SqlDbType.NVarChar, 50)
			};
			array[0].Value = model.Id;
			array[1].Value = model.CompanyId;
			array[2].Value = model.UserId;
			array[3].Value = model.UserName;
			array[4].Value = model.QQ;
			array[5].Value = model.Phone;
			array[6].Value = model.Email;
			array[7].Value = model.Sex;
			array[8].Value = model.CreateTime;
			array[9].Value = model.ColumnPath;
			array[10].Value = model.ColumnId;
			array[11].Value = model.CName;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00014C40 File Offset: 0x00012E40
		public bool Update(ZB_QY_User model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ZB_QY_User set ");
			stringBuilder.Append("CompanyId=@CompanyId,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("UserName=@UserName,");
			stringBuilder.Append("QQ=@QQ,");
			stringBuilder.Append("Phone=@Phone,");
			stringBuilder.Append("Email=@Email,");
			stringBuilder.Append("Sex=@Sex,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("CName=@CName");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@CompanyId", SqlDbType.Int, 4),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 50),
				new SqlParameter("@QQ", SqlDbType.NVarChar, 50),
				new SqlParameter("@Phone", SqlDbType.NVarChar, 20),
				new SqlParameter("@Email", SqlDbType.NVarChar, 100),
				new SqlParameter("@Sex", SqlDbType.NVarChar, 5),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@CName", SqlDbType.NVarChar, 50),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.CompanyId;
			array[1].Value = model.UserId;
			array[2].Value = model.UserName;
			array[3].Value = model.QQ;
			array[4].Value = model.Phone;
			array[5].Value = model.Email;
			array[6].Value = model.Sex;
			array[7].Value = model.CreateTime;
			array[8].Value = model.ColumnPath;
			array[9].Value = model.ColumnId;
			array[10].Value = model.CName;
			array[11].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00014EC8 File Offset: 0x000130C8
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_QY_User ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00014F48 File Offset: 0x00013148
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_QY_User ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00014FA4 File Offset: 0x000131A4
		public ZB_QY_User GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,CompanyId,UserId,UserName,QQ,Phone,Email,Sex,CreateTime,ColumnPath,ColumnId,CName from ZB_QY_User ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ZB_QY_User zb_QY_User = new ZB_QY_User();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ZB_QY_User result;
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

		// Token: 0x0600011C RID: 284 RVA: 0x0001505C File Offset: 0x0001325C
		public ZB_QY_User DataRowToModel(DataRow row)
		{
			ZB_QY_User zb_QY_User = new ZB_QY_User();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					zb_QY_User.Id = new Guid(row["Id"].ToString());
				}
				if (row["CompanyId"] != null && row["CompanyId"].ToString() != "")
				{
					zb_QY_User.CompanyId = new int?(int.Parse(row["CompanyId"].ToString()));
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					zb_QY_User.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["UserName"] != null)
				{
					zb_QY_User.UserName = row["UserName"].ToString();
				}
				if (row["QQ"] != null)
				{
					zb_QY_User.QQ = row["QQ"].ToString();
				}
				if (row["Phone"] != null)
				{
					zb_QY_User.Phone = row["Phone"].ToString();
				}
				if (row["Email"] != null)
				{
					zb_QY_User.Email = row["Email"].ToString();
				}
				if (row["Sex"] != null)
				{
					zb_QY_User.Sex = row["Sex"].ToString();
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					zb_QY_User.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					zb_QY_User.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					zb_QY_User.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["CName"] != null)
				{
					zb_QY_User.CName = row["CName"].ToString();
				}
			}
			return zb_QY_User;
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00015350 File Offset: 0x00013550
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,CompanyId,UserId,UserName,QQ,Phone,Email,Sex,CreateTime,ColumnPath,ColumnId,CName ");
			stringBuilder.Append(" FROM ZB_QY_User ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600011E RID: 286 RVA: 0x000153B8 File Offset: 0x000135B8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,CompanyId,UserId,UserName,QQ,Phone,Email,Sex,CreateTime,ColumnPath,ColumnId,CName ");
			stringBuilder.Append(" FROM ZB_QY_User ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00015464 File Offset: 0x00013664
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ZB_QY_User ");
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

		// Token: 0x06000120 RID: 288 RVA: 0x000154D8 File Offset: 0x000136D8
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
			stringBuilder.Append(")AS Row, T.*  from ZB_QY_User T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000121 RID: 289 RVA: 0x0001559C File Offset: 0x0001379C
		public ZB_QY_User GetModelByUserId(Guid UserId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,CompanyId,UserId,UserName,QQ,Phone,Email,Sex,CreateTime,ColumnPath,ColumnId,CName from ZB_QY_User ");
			stringBuilder.Append(" where UserId=@UserId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			ZB_QY_User zb_QY_User = new ZB_QY_User();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ZB_QY_User result;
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
