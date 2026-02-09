using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using XSDA.Model;
using YunEdu.DBUtility;

namespace XSDA.BLL
{
	// Token: 0x0200000E RID: 14
	public class DA_XS_EvalClassTeacher
	{
		// Token: 0x060000A9 RID: 169 RVA: 0x0000A0EC File Offset: 0x000082EC
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from DA_XS_EvalClassTeacher");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000AA RID: 170 RVA: 0x0000A14C File Offset: 0x0000834C
		public bool Add(DA_XS_EvalClassTeacher model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into DA_XS_EvalClassTeacher(");
			stringBuilder.Append("ID,SchoolColumnId,SchoolColumnPath,SchoolYear,TermId,EvalId,CreatorUserId,StudentId,CreateTime,ItemCode,ItemName,ItemValue)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@SchoolColumnId,@SchoolColumnPath,@SchoolYear,@TermId,@EvalId,@CreatorUserId,@StudentId,@CreateTime,@ItemCode,@ItemName,@ItemValue)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@EvalId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreatorUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@ItemCode", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ItemName", SqlDbType.NVarChar, 50),
				new SqlParameter("@ItemValue", SqlDbType.Decimal, 5)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SchoolColumnId;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.SchoolYear;
			array[4].Value = model.TermId;
			array[5].Value = model.EvalId;
			array[6].Value = model.CreatorUserId;
			array[7].Value = model.StudentId;
			array[8].Value = model.CreateTime;
			array[9].Value = model.ItemCode;
			array[10].Value = model.ItemName;
			array[11].Value = model.ItemValue;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000AB RID: 171 RVA: 0x0000A350 File Offset: 0x00008550
		public bool Update(DA_XS_EvalClassTeacher model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update DA_XS_EvalClassTeacher set ");
			stringBuilder.Append("SchoolColumnId=@SchoolColumnId,");
			stringBuilder.Append("SchoolColumnPath=@SchoolColumnPath,");
			stringBuilder.Append("SchoolYear=@SchoolYear,");
			stringBuilder.Append("TermId=@TermId,");
			stringBuilder.Append("EvalId=@EvalId,");
			stringBuilder.Append("CreatorUserId=@CreatorUserId,");
			stringBuilder.Append("StudentId=@StudentId,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("ItemCode=@ItemCode,");
			stringBuilder.Append("ItemName=@ItemName,");
			stringBuilder.Append("ItemValue=@ItemValue");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@EvalId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreatorUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@ItemCode", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ItemName", SqlDbType.NVarChar, 50),
				new SqlParameter("@ItemValue", SqlDbType.Decimal, 5),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.SchoolColumnId;
			array[1].Value = model.SchoolColumnPath;
			array[2].Value = model.SchoolYear;
			array[3].Value = model.TermId;
			array[4].Value = model.EvalId;
			array[5].Value = model.CreatorUserId;
			array[6].Value = model.StudentId;
			array[7].Value = model.CreateTime;
			array[8].Value = model.ItemCode;
			array[9].Value = model.ItemName;
			array[10].Value = model.ItemValue;
			array[11].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x0000A5C0 File Offset: 0x000087C0
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from DA_XS_EvalClassTeacher ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000AD RID: 173 RVA: 0x0000A628 File Offset: 0x00008828
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from DA_XS_EvalClassTeacher ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000AE RID: 174 RVA: 0x0000A674 File Offset: 0x00008874
		public DA_XS_EvalClassTeacher GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,SchoolColumnId,SchoolColumnPath,SchoolYear,TermId,EvalId,CreatorUserId,StudentId,CreateTime,ItemCode,ItemName,ItemValue from DA_XS_EvalClassTeacher ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			new DA_XS_EvalClassTeacher();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060000AF RID: 175 RVA: 0x0000A714 File Offset: 0x00008914
		public DA_XS_EvalClassTeacher DataRowToModel(DataRow row)
		{
			DA_XS_EvalClassTeacher da_XS_EvalClassTeacher = new DA_XS_EvalClassTeacher();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					da_XS_EvalClassTeacher.ID = new Guid(row["ID"].ToString());
				}
				if (row["SchoolColumnId"] != null && row["SchoolColumnId"].ToString() != "")
				{
					da_XS_EvalClassTeacher.SchoolColumnId = new int?(int.Parse(row["SchoolColumnId"].ToString()));
				}
				if (row["SchoolColumnPath"] != null)
				{
					da_XS_EvalClassTeacher.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["SchoolYear"] != null)
				{
					da_XS_EvalClassTeacher.SchoolYear = row["SchoolYear"].ToString();
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					da_XS_EvalClassTeacher.TermId = new Guid(row["TermId"].ToString());
				}
				if (row["EvalId"] != null && row["EvalId"].ToString() != "")
				{
					da_XS_EvalClassTeacher.EvalId = new Guid(row["EvalId"].ToString());
				}
				if (row["CreatorUserId"] != null && row["CreatorUserId"].ToString() != "")
				{
					da_XS_EvalClassTeacher.CreatorUserId = new Guid(row["CreatorUserId"].ToString());
				}
				if (row["StudentId"] != null && row["StudentId"].ToString() != "")
				{
					da_XS_EvalClassTeacher.StudentId = new Guid(row["StudentId"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					da_XS_EvalClassTeacher.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["ItemCode"] != null && row["ItemCode"].ToString() != "")
				{
					da_XS_EvalClassTeacher.ItemCode = new Guid(row["ItemCode"].ToString());
				}
				if (row["ItemName"] != null)
				{
					da_XS_EvalClassTeacher.ItemName = row["ItemName"].ToString();
				}
				if (row["ItemValue"] != null && row["ItemValue"].ToString() != "")
				{
					da_XS_EvalClassTeacher.ItemValue = new decimal?(decimal.Parse(row["ItemValue"].ToString()));
				}
			}
			return da_XS_EvalClassTeacher;
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x0000AA0C File Offset: 0x00008C0C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,SchoolColumnId,SchoolColumnPath,SchoolYear,TermId,EvalId,CreatorUserId,StudentId,CreateTime,ItemCode,ItemName,ItemValue ");
			stringBuilder.Append(" FROM DA_XS_EvalClassTeacher ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x0000AA68 File Offset: 0x00008C68
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,SchoolColumnId,SchoolColumnPath,SchoolYear,TermId,EvalId,CreatorUserId,StudentId,CreateTime,ItemCode,ItemName,ItemValue ");
			stringBuilder.Append(" FROM DA_XS_EvalClassTeacher ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x0000AB00 File Offset: 0x00008D00
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM DA_XS_EvalClassTeacher ");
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

		// Token: 0x060000B3 RID: 179 RVA: 0x0000AB5C File Offset: 0x00008D5C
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
			stringBuilder.Append(")AS Row, T.*  from DA_XS_EvalClassTeacher T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x0000AC10 File Offset: 0x00008E10
		public DA_XS_EvalClassTeacher GetModel(Guid studentId, Guid termId, Guid itemId)
		{
			DataSet list = this.GetList(string.Concat(new object[]
			{
				"StudentId='",
				studentId,
				"' and TermId='",
				termId,
				"' and ItemCode='",
				itemId,
				"'"
			}));
			new DA_XS_EvalClassTeacher();
			if (list.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(list.Tables[0].Rows[0]);
			}
			return null;
		}
	}
}
