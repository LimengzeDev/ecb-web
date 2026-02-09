using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using TCSBM.Model;
using YunEdu.DBUtility;

namespace TCSBM.BLL
{
	// Token: 0x02000002 RID: 2
	public class TCSBM_Awards
	{
		// Token: 0x06000002 RID: 2 RVA: 0x0000205C File Offset: 0x0000025C
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from TCSBM_Awards");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020C4 File Offset: 0x000002C4
		public bool Add(TCSBM_Awards model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into TCSBM_Awards(");
			stringBuilder.Append("Id,StudentId,AwardsDesc,AwardsImg,CreateTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@StudentId,@AwardsDesc,@AwardsImg,@CreateTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AwardsDesc", SqlDbType.NVarChar, 250),
				new SqlParameter("@AwardsImg", SqlDbType.NVarChar, 256),
				new SqlParameter("@CreateTime", SqlDbType.DateTime)
			};
			array[0].Value = model.Id;
			array[1].Value = model.StudentId;
			array[2].Value = model.AwardsDesc;
			array[3].Value = model.AwardsImg;
			array[4].Value = model.CreateTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000021F0 File Offset: 0x000003F0
		public bool Update(TCSBM_Awards model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update TCSBM_Awards set ");
			stringBuilder.Append("StudentId=@StudentId,");
			stringBuilder.Append("AwardsDesc=@AwardsDesc,");
			stringBuilder.Append("AwardsImg=@AwardsImg,");
			stringBuilder.Append("CreateTime=@CreateTime");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AwardsDesc", SqlDbType.NVarChar, 250),
				new SqlParameter("@AwardsImg", SqlDbType.NVarChar, 256),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime)
			};
			array[0].Value = model.StudentId;
			array[1].Value = model.AwardsDesc;
			array[2].Value = model.AwardsImg;
			array[3].Value = model.Id;
			array[4].Value = model.CreateTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002334 File Offset: 0x00000534
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from TCSBM_Awards ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000023B4 File Offset: 0x000005B4
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from TCSBM_Awards ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002410 File Offset: 0x00000610
		public TCSBM_Awards GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,StudentId,AwardsDesc,AwardsImg,CreateTime from TCSBM_Awards ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			TCSBM_Awards tcsbm_Awards = new TCSBM_Awards();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			TCSBM_Awards result;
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

		// Token: 0x06000008 RID: 8 RVA: 0x000024C8 File Offset: 0x000006C8
		public TCSBM_Awards DataRowToModel(DataRow row)
		{
			TCSBM_Awards tcsbm_Awards = new TCSBM_Awards();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					tcsbm_Awards.Id = new Guid(row["Id"].ToString());
				}
				if (row["StudentId"] != null && row["StudentId"].ToString() != "")
				{
					tcsbm_Awards.StudentId = new Guid(row["StudentId"].ToString());
				}
				if (row["AwardsDesc"] != null)
				{
					tcsbm_Awards.AwardsDesc = row["AwardsDesc"].ToString();
				}
				if (row["AwardsImg"] != null)
				{
					tcsbm_Awards.AwardsImg = row["AwardsImg"].ToString();
				}
				if (row["CreateTime"] != null)
				{
					tcsbm_Awards.CreateTime = Convert.ToDateTime(row["CreateTime"].ToString());
				}
			}
			return tcsbm_Awards;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002614 File Offset: 0x00000814
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,StudentId,AwardsDesc,AwardsImg,CreateTime ");
			stringBuilder.Append(" FROM TCSBM_Awards ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x0000267C File Offset: 0x0000087C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,StudentId,AwardsDesc,AwardsImg,CreateTime ");
			stringBuilder.Append(" FROM TCSBM_Awards ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002728 File Offset: 0x00000928
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM TCSBM_Awards ");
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

		// Token: 0x0600000C RID: 12 RVA: 0x0000279C File Offset: 0x0000099C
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
			stringBuilder.Append(")AS Row, T.*  from TCSBM_Awards T ");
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
