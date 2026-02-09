using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.API.Common;
using ECB.API.Model;

namespace ECB.API.BLL
{
	// Token: 0x02000040 RID: 64
	public class ecb_verify_code
	{
		// Token: 0x06000442 RID: 1090 RVA: 0x000404C8 File Offset: 0x0003E6C8
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_verify_code");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x00040530 File Offset: 0x0003E730
		public bool Add(ecb_verify_code model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_verify_code(");
			stringBuilder.Append("Id,MobilePhone,Code,CreateTime,TimeStamp,UserId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@MobilePhone,@Code,@CreateTime,@TimeStamp,@UserId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@MobilePhone", SqlDbType.NVarChar, 50),
				new SqlParameter("@Code", SqlDbType.NVarChar, 50),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@TimeStamp", SqlDbType.NVarChar, 50),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.MobilePhone;
			array[2].Value = model.Code;
			array[3].Value = model.CreateTime;
			array[4].Value = model.TimeStamp;
			array[5].Value = model.UserId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x00040678 File Offset: 0x0003E878
		public bool Update(ecb_verify_code model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_verify_code set ");
			stringBuilder.Append("MobilePhone=@MobilePhone,");
			stringBuilder.Append("Code=@Code,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("TimeStamp=@TimeStamp,");
			stringBuilder.Append("UserId=@UserId");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MobilePhone", SqlDbType.NVarChar, 50),
				new SqlParameter("@Code", SqlDbType.NVarChar, 50),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@TimeStamp", SqlDbType.NVarChar, 50),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.MobilePhone;
			array[1].Value = model.Code;
			array[2].Value = model.CreateTime;
			array[3].Value = model.TimeStamp;
			array[4].Value = model.UserId;
			array[5].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x000407E4 File Offset: 0x0003E9E4
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_verify_code ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x00040864 File Offset: 0x0003EA64
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_verify_code ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x000408C0 File Offset: 0x0003EAC0
		public ecb_verify_code GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,MobilePhone,Code,CreateTime,TimeStamp,UserId from ecb_verify_code ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ecb_verify_code ecb_verify_code = new ecb_verify_code();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_verify_code result;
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

		// Token: 0x06000448 RID: 1096 RVA: 0x00040978 File Offset: 0x0003EB78
		public ecb_verify_code DataRowToModel(DataRow row)
		{
			ecb_verify_code ecb_verify_code = new ecb_verify_code();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					ecb_verify_code.Id = new Guid(row["Id"].ToString());
				}
				if (row["MobilePhone"] != null)
				{
					ecb_verify_code.MobilePhone = row["MobilePhone"].ToString();
				}
				if (row["Code"] != null)
				{
					ecb_verify_code.Code = row["Code"].ToString();
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					ecb_verify_code.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["TimeStamp"] != null)
				{
					ecb_verify_code.TimeStamp = row["TimeStamp"].ToString();
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					ecb_verify_code.UserId = new Guid(row["UserId"].ToString());
				}
			}
			return ecb_verify_code;
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x00040B14 File Offset: 0x0003ED14
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,MobilePhone,Code,CreateTime,TimeStamp,UserId ");
			stringBuilder.Append(" FROM ecb_verify_code ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x00040B7C File Offset: 0x0003ED7C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,MobilePhone,Code,CreateTime,TimeStamp,UserId ");
			stringBuilder.Append(" FROM ecb_verify_code ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x00040C28 File Offset: 0x0003EE28
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_verify_code ");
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

		// Token: 0x0600044C RID: 1100 RVA: 0x00040C9C File Offset: 0x0003EE9C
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
			stringBuilder.Append(")AS Row, T.*  from ecb_verify_code T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x00040D60 File Offset: 0x0003EF60
		public ecb_verify_code GetModel(string mobilePhone)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,MobilePhone,Code,CreateTime,TimeStamp,UserId from ecb_verify_code ");
			stringBuilder.Append(" where MobilePhone=@MobilePhone order by CreateTime desc");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MobilePhone", SqlDbType.NVarChar, 50)
			};
			array[0].Value = mobilePhone;
			ecb_verify_code ecb_verify_code = new ecb_verify_code();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_verify_code result;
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

		// Token: 0x0600044E RID: 1102 RVA: 0x00040E14 File Offset: 0x0003F014
		public ecb_verify_code GetModel(string mobilePhone, string timeStamp)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,MobilePhone,Code,CreateTime,TimeStamp,UserId from ecb_verify_code ");
			stringBuilder.Append(" where MobilePhone=@MobilePhone and TimeStamp=@TimeStamp");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MobilePhone", SqlDbType.NVarChar, 50),
				new SqlParameter("@TimeStamp", SqlDbType.NVarChar, 50)
			};
			array[0].Value = mobilePhone;
			array[1].Value = timeStamp;
			ecb_verify_code ecb_verify_code = new ecb_verify_code();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_verify_code result;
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

		// Token: 0x0600044F RID: 1103 RVA: 0x00040EE4 File Offset: 0x0003F0E4
		public int GetRecordCount(string mobilePhone, DateTime begin)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select COUNT(1) from ecb_verify_code where MobilePhone=@MobilePhone and CreateTime>=@BeginTime");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MobilePhone", SqlDbType.NVarChar, 50),
				new SqlParameter("@BeginTime", SqlDbType.DateTime)
			};
			array[0].Value = mobilePhone;
			array[1].Value = begin;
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
	}
}
