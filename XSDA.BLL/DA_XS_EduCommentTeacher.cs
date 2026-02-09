using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using XSDA.Model;
using YunEdu.DBUtility;

namespace XSDA.BLL
{
	// Token: 0x0200000B RID: 11
	public class DA_XS_EduCommentTeacher
	{
		// Token: 0x06000081 RID: 129 RVA: 0x0000806C File Offset: 0x0000626C
		public bool Exists(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_DA_XS_EduCommentTeacher_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000082 RID: 130 RVA: 0x000080B8 File Offset: 0x000062B8
		public bool Add(DA_XS_EduCommentTeacher model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@EduRecordId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@ItemCode", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ItemName", SqlDbType.NVarChar, 50),
				new SqlParameter("@ItemValue", SqlDbType.Decimal, 5),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 10)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.SchoolColumnId;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.SchoolYear;
			array[4].Value = model.TermId;
			array[5].Value = model.EduRecordId;
			array[6].Value = model.CreateUserId;
			array[7].Value = model.StudentId;
			array[8].Value = model.CreateTime;
			array[9].Value = model.ItemCode;
			array[10].Value = model.ItemName;
			array[11].Value = model.ItemValue;
			array[12].Value = model.SubjectCode;
			int num;
			DbHelperSQL.RunProcedure("UP_DA_XS_EduCommentTeacher_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000083 RID: 131 RVA: 0x000082A8 File Offset: 0x000064A8
		public bool Update(DA_XS_EduCommentTeacher model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolColumnId", SqlDbType.Int, 4),
				new SqlParameter("@SchoolColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@EduRecordId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@ItemCode", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ItemName", SqlDbType.NVarChar, 50),
				new SqlParameter("@ItemValue", SqlDbType.Decimal, 5),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.ID;
			array[1].Value = model.SchoolColumnId;
			array[2].Value = model.SchoolColumnPath;
			array[3].Value = model.SchoolYear;
			array[4].Value = model.TermId;
			array[5].Value = model.EduRecordId;
			array[6].Value = model.CreateUserId;
			array[7].Value = model.StudentId;
			array[8].Value = model.CreateTime;
			array[9].Value = model.ItemCode;
			array[10].Value = model.ItemName;
			array[11].Value = model.ItemValue;
			array[12].Value = model.SubjectCode;
			DbHelperSQL.RunProcedure("UP_DA_XS_EduCommentTeacher_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00008498 File Offset: 0x00006698
		public bool Delete(Guid ID)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			DbHelperSQL.RunProcedure("UP_DA_XS_EduCommentTeacher_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000085 RID: 133 RVA: 0x000084E8 File Offset: 0x000066E8
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from DA_XS_EduCommentTeacher ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00008534 File Offset: 0x00006734
		public DA_XS_EduCommentTeacher GetModel(Guid ID)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			new DA_XS_EduCommentTeacher();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_DA_XS_EduCommentTeacher_GetModel", array, "ds", null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000087 RID: 135 RVA: 0x000085BC File Offset: 0x000067BC
		public DA_XS_EduCommentTeacher DataRowToModel(DataRow row)
		{
			DA_XS_EduCommentTeacher da_XS_EduCommentTeacher = new DA_XS_EduCommentTeacher();
			if (row != null)
			{
				if (row["ID"] != null && row["ID"].ToString() != "")
				{
					da_XS_EduCommentTeacher.ID = new Guid(row["ID"].ToString());
				}
				if (row["SchoolColumnId"] != null && row["SchoolColumnId"].ToString() != "")
				{
					da_XS_EduCommentTeacher.SchoolColumnId = new int?(int.Parse(row["SchoolColumnId"].ToString()));
				}
				if (row["SchoolColumnPath"] != null)
				{
					da_XS_EduCommentTeacher.SchoolColumnPath = row["SchoolColumnPath"].ToString();
				}
				if (row["SchoolYear"] != null)
				{
					da_XS_EduCommentTeacher.SchoolYear = row["SchoolYear"].ToString();
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					da_XS_EduCommentTeacher.TermId = new Guid(row["TermId"].ToString());
				}
				if (row["EduRecordId"] != null && row["EduRecordId"].ToString() != "")
				{
					da_XS_EduCommentTeacher.EduRecordId = new Guid(row["EduRecordId"].ToString());
				}
				if (row["CreateUserId"] != null && row["CreateUserId"].ToString() != "")
				{
					da_XS_EduCommentTeacher.CreateUserId = new Guid(row["CreateUserId"].ToString());
				}
				if (row["StudentId"] != null && row["StudentId"].ToString() != "")
				{
					da_XS_EduCommentTeacher.StudentId = new Guid(row["StudentId"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					da_XS_EduCommentTeacher.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["ItemCode"] != null && row["ItemCode"].ToString() != "")
				{
					da_XS_EduCommentTeacher.ItemCode = new Guid(row["ItemCode"].ToString());
				}
				if (row["ItemName"] != null)
				{
					da_XS_EduCommentTeacher.ItemName = row["ItemName"].ToString();
				}
				if (row["ItemValue"] != null && row["ItemValue"].ToString() != "")
				{
					da_XS_EduCommentTeacher.ItemValue = new decimal?(decimal.Parse(row["ItemValue"].ToString()));
				}
				if (row["SubjectCode"] != null)
				{
					da_XS_EduCommentTeacher.SubjectCode = row["SubjectCode"].ToString();
				}
			}
			return da_XS_EduCommentTeacher;
		}

		// Token: 0x06000088 RID: 136 RVA: 0x000088D8 File Offset: 0x00006AD8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM DA_XS_EduCommentTeacher ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00008934 File Offset: 0x00006B34
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM DA_XS_EduCommentTeacher ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600008A RID: 138 RVA: 0x000089CC File Offset: 0x00006BCC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM DA_XS_EduCommentTeacher ");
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

		// Token: 0x0600008B RID: 139 RVA: 0x00008A28 File Offset: 0x00006C28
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
			stringBuilder.Append(")AS Row, T.*  from DA_XS_EduCommentTeacher T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00008ADC File Offset: 0x00006CDC
		public DA_XS_EduCommentTeacher GetModel(Guid EduRecordId, Guid StudentId, Guid CreateUserId, Guid ItemCode)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@EduRecordId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ItemCode", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = EduRecordId;
			array[1].Value = StudentId;
			array[2].Value = CreateUserId;
			array[3].Value = ItemCode;
			new DA_XS_EduCommentTeacher();
			DataSet dataSet = DbHelperSQL.Query("select * from DA_XS_EduCommentTeacher where EduRecordId=@EduRecordId and StudentId=@StudentId and CreateUserId=@CreateUserId and ItemCode=@ItemCode", array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00008BBC File Offset: 0x00006DBC
		public bool Delete(Guid EduRecordId, Guid StudentId, Guid CreateUserId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@EduRecordId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@StudentId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = EduRecordId;
			array[1].Value = StudentId;
			array[2].Value = CreateUserId;
			int num = DbHelperSQL.ExecuteSql("DELETE DA_XS_EduCommentTeacher WHERE EduRecordId=@EduRecordId AND StudentId=@StudentId AND CreateUserId=@CreateUserId ", array, null);
			return num > 0;
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00008C48 File Offset: 0x00006E48
		public DataSet GetList(string strWhere, string field)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(field))
			{
				field = "*";
			}
			stringBuilder.Append("select " + field);
			stringBuilder.Append(" FROM DA_XS_EduCommentTeacher ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
